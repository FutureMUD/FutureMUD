#nullable enable
using System.Runtime.CompilerServices;
using System.Xml;
using MudSharp.Construction;
using MudSharp.Database;

namespace MudSharp.Economy.Appraisal;

internal enum MarketNotice
{
	Shop,
	Room,
	Population,
	Influence
}

internal sealed record MarketPublication(MarketNotice Kind, long Id, bool Local, string Label);

internal sealed record MarketCoverage(long MarketId, bool Enabled, long ZoneId, IReadOnlyList<MarketPublication> Notices)
{
	internal IZone? Zone(IMarket market) =>
		ZoneId == 0 ? market.EconomicZone?.ZoneForTimePurposes : market.Gameworld.Zones.Get(ZoneId);

	internal bool Local(ICharacter actor, IMarket market) =>
		Zone(market) is { } zone && actor.Location?.Zone?.Id == zone.Id;

	internal MarketCoverage Set(MarketNotice kind, long id, MarketPublication? publication)
	{
		var notices = Notices.Where(x => x.Kind != kind || x.Id != id).ToList();
		if (publication is not null)
		{
			notices.Add(publication);
		}

		return this with { Notices = notices };
	}

	internal XElement ToXml() => new("Market", new XAttribute("id", MarketId), new XAttribute("enabled", Enabled),
		new XAttribute("zone", ZoneId),
		Notices.OrderBy(x => x.Kind).ThenBy(x => x.Id).Select(x => new XElement(x.Kind.ToString(),
			new XAttribute("id", x.Id), new XAttribute("local", x.Local), x.Label)));
}

/// <summary>Opt-in publication by stable IDs. A shared clock, room name or currency never grants access.</summary>
internal sealed class MarketKnowledgeRules
{
	private const string Setting = "MarketKnowledgeRules";
	private readonly Dictionary<long, MarketCoverage> _markets = [];
	private static readonly ConditionalWeakTable<IFuturemud, MarketKnowledgeRules> Cache = new();
	private string? _source;
	internal string? Error { get; private set; }

	internal static MarketKnowledgeRules For(IFuturemud world)
	{
		var source = world.GetStaticConfiguration(Setting);
		if (Cache.TryGetValue(world, out var cached) && cached._source == source)
		{
			return cached;
		}

		var rules = Parse(source);
		Cache.AddOrUpdate(world, rules);
		return rules;
	}

	internal static MarketKnowledgeRules Parse(string? source)
	{
		var rules = new MarketKnowledgeRules { _source = source };
		try
		{
			var root = XElement.Parse(source ?? string.Empty);
			if (root.Name != "MarketKnowledge" || (string?)root.Attribute("version") != "1")
			{
				throw new FormatException("Unknown market knowledge configuration version.");
			}

			foreach (var item in root.Elements())
			{
				var id = (long?)item.Attribute("id") ?? 0;
				var zone = (long?)item.Attribute("zone") ?? 0;
				if (item.Name != "Market" || id <= 0 || zone < 0 || rules._markets.ContainsKey(id))
				{
					throw new FormatException("Invalid or duplicate market or zone.");
				}

				var entries = new List<MarketPublication>();
				foreach (var notice in item.Elements())
				{
					var key = (long?)notice.Attribute("id") ?? 0;
					if (key <= 0 || !Enum.TryParse<MarketNotice>(notice.Name.LocalName, out var kind) ||
					    !Enum.IsDefined(kind) || entries.Any(x => x.Kind == kind && x.Id == key) ||
					    kind is MarketNotice.Influence or MarketNotice.Population && string.IsNullOrWhiteSpace(notice.Value))
					{
						throw new FormatException($"Invalid or duplicate publication in market #{id}.");
					}

					entries.Add(new MarketPublication(kind, key, (bool?)notice.Attribute("local") ?? false, notice.Value));
				}

				rules._markets.Add(id, new MarketCoverage(id, (bool?)item.Attribute("enabled") ?? false, zone, entries));
			}

			return rules;
		}
		catch (Exception e) when (e is XmlException or FormatException or OverflowException)
		{
			return new MarketKnowledgeRules { Error = e.Message, _source = source };
		}
	}

	internal MarketCoverage Get(IMarket market) => _markets.GetValueOrDefault(market.Id) ??
		new MarketCoverage(market.Id, false, 0, []);

	internal bool Includes(IMarket market) =>
		_markets.TryGetValue(market.Id, out var coverage) && coverage.Enabled;

	internal IEnumerable<MarketCoverage> Published => _markets.Values.Where(x => x.Enabled);

	internal string With(MarketCoverage replacement) =>
		new XElement("MarketKnowledge", new XAttribute("version", 1),
			_markets.Values.Where(x => x.MarketId != replacement.MarketId).Append(replacement)
				.OrderBy(x => x.MarketId).Select(x => x.ToXml())).ToString(SaveOptions.DisableFormatting);

	internal void Save(IFuturemud world, MarketCoverage replacement)
	{
		if (Error is not null || world.GetStaticConfiguration(Setting) != _source)
		{
			throw new InvalidOperationException("The market knowledge settings are invalid or have changed.");
		}

		var xml = With(replacement);
		using (new FMDB())
		{
			var setting = FMDB.Context.StaticConfigurations.Find(Setting);
			if (setting is null)
			{
				FMDB.Context.StaticConfigurations.Add(new Models.StaticConfiguration { SettingName = Setting, Definition = xml });
			}
			else
			{
				setting.Definition = xml;
			}

			FMDB.Context.SaveChanges();
		}

		world.UpdateStaticConfiguration(Setting, xml);
	}
}

/// <summary>Resolve the small publication list once per command, including conflicting receiving sites.</summary>
internal sealed class MarketPublicationIndex
{
	private readonly Dictionary<long, (long Market, bool Local, IPermanentShop Shop)> _shops = [];
	private readonly Dictionary<long, (long Market, bool Local)> _rooms = [];
	private readonly long? _viewerRoom;
	private readonly HashSet<long> _ambiguous = [];
	internal IEnumerable<long> AmbiguousRooms => _ambiguous;

	internal MarketPublicationIndex(ICharacter viewer, MarketKnowledgeRules rules)
	{
		_viewerRoom = viewer.Location?.Id;
		var world = viewer.Gameworld;
		foreach (var coverage in rules.Published)
		{
			if (world.Markets.Get(coverage.MarketId) is null)
			{
				continue;
			}

			foreach (var notice in coverage.Notices)
			{
				if (notice.Kind == MarketNotice.Room && world.Rooms.Get(notice.Id) is not null)
				{
					MapRoom(notice.Id, coverage.MarketId, notice.Local);
				}

				if (notice.Kind != MarketNotice.Shop || world.Shops.Get(notice.Id) is not IPermanentShop shop ||
				    shop.MarketForPricingPurposes?.Id != coverage.MarketId)
				{
					continue;
				}

				_shops[notice.Id] = (coverage.MarketId, notice.Local, shop);
				foreach (var room in shop.ShopfrontRooms)
				{
					MapRoom(room.Id, coverage.MarketId, notice.Local);
				}
			}
		}
	}

	private void MapRoom(long room, long market, bool local)
	{
		if (_rooms.TryGetValue(room, out var existing))
		{
			if (existing.Market != market)
			{
				_ambiguous.Add(room);
				return;
			}

			local |= existing.Local;
		}

		_rooms[room] = (market, local);
	}

	internal IEnumerable<IPermanentShop> Shops(IReadOnlyDictionary<long, IMarket> selected) =>
		_shops.Values
			.Where(x => selected.ContainsKey(x.Market) &&
			            (!x.Local || x.Shop.ShopfrontRooms.Any(room => room.Id == _viewerRoom)))
			.Select(x => x.Shop)
			.OrderBy(x => x.Id);

	internal bool Room(IMarket market, long id) =>
		!_ambiguous.Contains(id) && _rooms.TryGetValue(id, out var entry) && entry.Market == market.Id &&
		(!entry.Local || _viewerRoom == id);
}
