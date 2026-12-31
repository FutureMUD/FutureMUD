#nullable enable
using System.Globalization;
using MudSharp.Economy;
using MudSharp.Economy.Commerce;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

internal enum SurveySource
{
	Scouted,
	Report,
	Assigned
}

/// <summary>One shared roll across the difficulties. Only successful non-abject outcomes enter the mask.</summary>
internal sealed record MarketAttempt(long From, long Until, string Definition, int Successes)
{
	internal bool ActiveAt(long? now) => From <= now && now < Until;
	internal bool ValidAt(long now, string definition) => ActiveAt(now) && Definition == definition;

	internal bool Passed(Difficulty stage) =>
		stage is >= Difficulty.Automatic and < Difficulty.Impossible && (Successes & (1 << (int)stage)) != 0;

	internal XElement Save(string name) => new(name,
		new XAttribute("from", From), new XAttribute("until", Until),
		new XAttribute("definition", Definition), new XAttribute("passes", Successes));

	internal static MarketAttempt? Load(XElement? xml)
	{
		if (xml is null || !long.TryParse((string?)xml.Attribute("from"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var from) ||
		    !long.TryParse((string?)xml.Attribute("until"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var until) ||
		    from >= until || (string?)xml.Attribute("definition") is not { Length: > 0 } definition ||
		    !int.TryParse((string?)xml.Attribute("passes"), out var successes) || successes is < 0 or >= 1024)
		{
			return null;
		}

		return new MarketAttempt(from, until, definition, successes);
	}
}

internal sealed class KnownMarket(MarketSurvey survey, SurveySource source)
{
	internal MarketSurvey Survey { get; set; } = survey;
	internal SurveySource Source { get; set; } = source;
	internal MarketAttempt? Merchant { get; set; }
	internal MarketAttempt? Outlook { get; set; }

	internal XElement Save(long? now) => new("Market", new XAttribute("source", Source), Survey.ToXml(),
		Merchant?.ActiveAt(now) == true ? Merchant.Save("Merchant") : null,
		Outlook?.ActiveAt(now) == true ? Outlook.Save("Outlook") : null);
}

/// <summary>Incomplete labour belongs to the active assignment. It is never part of a report.</summary>
internal sealed class ScoutingAssignment(long marketId, long projectId, long workerId, int ticks = 0)
{
	internal long MarketId { get; } = marketId;
	internal long ProjectId { get; } = projectId;
	internal long WorkerId { get; } = workerId;
	internal int Ticks { get; private set; } = ticks;

	// On reload or after a missed tick, resume from the actual aged survey.
	private Difficulty? _workingStage;
	internal void Pause() => _workingStage = null;

	internal void Reset()
	{
		Pause();
		Ticks = 0;
	}

	internal Difficulty? Advance(int requirement, Difficulty current)
	{
		requirement = Math.Max(1, requirement);
		if (_workingStage is null || current < _workingStage.Value)
		{
			_workingStage = current;
		}

		Ticks = Math.Min(Ticks, requirement - 1) + 1;
		if (Ticks < requirement)
		{
			return null;
		}

		Ticks = 0;
		return _workingStage = (Difficulty)Math.Max(0, (int)_workingStage.Value - 1);
	}

	internal XElement Save() => new("Scouting", new XAttribute("market", MarketId),
		new XAttribute("project", ProjectId), new XAttribute("worker", WorkerId), new XAttribute("ticks", Ticks));

	internal static ScoutingAssignment? Load(XElement? xml)
	{
		return xml is not null && long.TryParse((string?)xml.Attribute("market"), out var market) && market > 0 &&
		       long.TryParse((string?)xml.Attribute("project"), out var project) && project > 0 &&
		       long.TryParse((string?)xml.Attribute("worker"), out var worker) && worker > 0 &&
		       int.TryParse((string?)xml.Attribute("ticks"), out var count) && count >= 0
			? new ScoutingAssignment(market, project, worker, count)
			: null;
	}
}

/// <summary>One effect on the identity, shared across the character's physical instances.</summary>
public sealed class MarketKnowledgeEffect : Effect
{
	private readonly Dictionary<long, KnownMarket> _markets = [];
	internal IEnumerable<KnownMarket> Markets => _markets.Values;
	internal ScoutingAssignment? Scouting { get; private set; }

	internal MarketKnowledgeEffect(ICharacter owner) : base(owner)
	{
	}

	private MarketKnowledgeEffect(XElement root, IPerceivable owner) : base(root, owner)
	{
		var data = root.Element("Knowledge");
		if ((string?)data?.Attribute("version") != "1")
		{
			return;
		}

		foreach (var item in data!.Elements("Market"))
		{
			if (!MarketSurvey.TryParse(item.Element("Survey"), out var survey) ||
			    !Enum.TryParse<SurveySource>((string?)item.Attribute("source"), out var source) ||
			    !Enum.IsDefined(source) || Gameworld.Markets.Get(survey.MarketId) is not { } market)
			{
				continue;
			}

			var now = AttemptTime(market, survey);
			MarketAttempt? Active(string key) =>
				MarketAttempt.Load(item.Element(key)) is { } roll && roll.ActiveAt(now) ? roll : null;
			_markets.TryAdd(survey.MarketId, new KnownMarket(survey, source)
			{
				Merchant = Active("Merchant"),
				Outlook = Active("Outlook")
			});
		}

		if (ScoutingAssignment.Load(data.Element("Scouting")) is { } job && Gameworld.Markets.Get(job.MarketId) is not null)
		{
			Scouting = job;
		}
	}

	// Saving and loading must not evaluate the owner's merits or execute any player progs.
	private static long? AttemptTime(IMarket market, MarketSurvey survey)
	{
		try
		{
			var time = CommercialTime.From(market.EconomicZone);
			return time.Date.Calendar.Id == survey.CalendarId && time.Date.Clock.Id == survey.ClockId ? time.Now : null;
		}
		catch (Exception e) when (e is CommercialRefusal or ArgumentException or OverflowException)
		{
			return null;
		}
	}

	private IEnumerable<XElement> SaveMarkets()
	{
		foreach (var known in _markets.Values)
		{
			if (Gameworld.Markets.Get(known.Survey.MarketId) is not { } market) continue;
			var now = known.Merchant is null && known.Outlook is null ? null : AttemptTime(market, known.Survey);
			yield return known.Save(now);
		}
	}

	public static void InitialiseEffectType() =>
		RegisterFactory("MarketKnowledge", (root, owner) => new MarketKnowledgeEffect(root, owner));

	protected override string SpecificEffectType => "MarketKnowledge";
	public override bool SavingEffect => true;
	protected override XElement SaveDefinition() => new("Knowledge", new XAttribute("version", 1),
		SaveMarkets(), Scouting?.Save());

	public override string Describe(IPerceiver voyeur) =>
		$"Remembers assessments of {_markets.Count.ToString("N0", voyeur)} markets.";

	internal KnownMarket? Get(long id) => _markets.GetValueOrDefault(id);

	internal void Assign(ScoutingAssignment? assignment)
	{
		Scouting = assignment;
		Changed = true;
	}

	internal void Record(MarketSurvey survey, SurveySource source)
	{
		if (!_markets.TryGetValue(survey.MarketId, out var old) ||
		    old.Survey.CalendarId != survey.CalendarId || old.Survey.ClockId != survey.ClockId)
		{
			_markets[survey.MarketId] = new KnownMarket(survey, source);
		}
		else
		{
			if (old.Survey == survey && source == SurveySource.Assigned)
			{
				return;
			}

			// Reading, scouting or assigning a survey must not give the player a second roll.
			old.Survey = survey;
			old.Source = source;
		}

		if (source == SurveySource.Assigned && Scouting?.MarketId == survey.MarketId)
		{
			Scouting.Reset();
		}

		Changed = true;
	}
}
