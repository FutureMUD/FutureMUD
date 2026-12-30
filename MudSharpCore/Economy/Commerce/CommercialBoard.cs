using System.IO;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;
using MudSharp.Server;
using MudSharp.TimeAndDate;
using ContractRow = MudSharp.Models.CommercialContractRecord;
using JournalRow = MudSharp.Models.CommercialJournalRecord;
using CargoRow = MudSharp.Models.CommercialCargoRecord;
using StandingRow = MudSharp.Models.CommercialRelationshipRecord;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal readonly record struct CommercialTime(long Now, long Minute, long Day, MudDateTime Date)
{
	internal static CommercialTime From(IEconomicZone? zone, CommercialTerms? terms = null)
	{
		if (zone?.FinancialPeriodReferenceCalendar?.CurrentDateTime is not { Date: not null, Clock: { } clock } now ||
		    terms != null && (now.Calendar.Id != terms.CalendarId || clock.Id != terms.ClockId))
			throw new CommercialRefusal("The agreed calendar or clock is unavailable. Ask staff to check the terms.");
		return new(MudInstant.FromMudDateTime(now).Ticks, clock.SecondsPerMinute,
			(long)clock.SecondsPerMinute * clock.MinutesPerHour * clock.HoursPerDay, now);
	}
}

/// <summary>One per game. Game-thread writes publish immutable revisions only after a verified commit.</summary>
internal sealed partial class CommercialBoard
{
	private static readonly ConditionalWeakTable<IFuturemud, CommercialBoard> Boards = new();
	private readonly IFuturemud _world;
	private readonly Dictionary<long, CommercialBook> _live = [];
	private readonly Dictionary<long, long> _cargo = [];

	internal static bool Enabled(IFuturemud world) => world.GetStaticBool("CommercialContractsEnabled");
	internal static CommercialBoard For(IFuturemud world) => Boards.GetValue(world, x => new CommercialBoard(x));
	internal static bool InCustody(IGameItem? item) => item?.Gameworld is { } world &&
		Boards.TryGetValue(world, out var board) && board._cargo.Count > 0 && board._cargo.ContainsKey(item.Id);
	internal const string KeepLot = "Keep a commercial consignment intact until it is delivered, sold or returned.";
	internal static bool Encumbered(IGameItem item) => item.Gameworld is { } world && Boards.TryGetValue(world, out var board) &&
		board._cargo.Count > 0 && (board._cargo.ContainsKey(item.Id) || item.DeepItems.Any(InCustody));
	internal static bool SplitsLot(IGameItem item, int count) => count > 0 && InCustody(item) && !item.DropsWhole(count);
	internal static bool SplitsLot(IGameItem item, double weight) => InCustody(item) && !item.DropsWholeByWeight(weight);
	internal static void Load(IFuturemud world)
	{
		if (Enabled(world)) _ = For(world);
	}

	private CommercialBoard(IFuturemud world)
	{
		_world = world;
		using (new FMDB())
		{
			var db = FMDB.Context;
			foreach (var row in db.CommercialContracts.AsNoTracking().Where(x => !x.Closed))
				_live.Add(row.Id, Read(row));
			foreach (var item in db.CommercialCargo.AsNoTracking())
				_cargo.Add(item.ItemId, item.ContractId);
		}
	}

	internal IEnumerable<CommercialBook> Live => _live.Values;
	internal CommercialBook? Find(long id) => _live.GetValueOrDefault(id);
	internal CommercialTime Clock(CommercialTerms terms) => CommercialTime.From(_world.EconomicZones.Get(terms.ZoneId), terms);
	internal ICurrency Currency(CommercialTerms terms) => _world.Currencies.Get(terms.CurrencyId) ??
		throw new CommercialRefusal("The agreed currency is unavailable.");
	internal IFrameworkItem Principal(CommercialTerms terms) => terms.PrincipalType switch
	{
		CommercialPrincipal.Character => (IFrameworkItem?)_world.TryGetCharacter(terms.PrincipalId, true),
		CommercialPrincipal.Shop => _world.Shops.Get(terms.PrincipalId),
		CommercialPrincipal.Clan => _world.Clans.Get(terms.PrincipalId),
		_ => null
	} ?? throw new CommercialRefusal("The principal is unavailable. Ask staff to review this account.");

	internal IMerchandise? Goods(CommercialTerms terms) => _world.Shops.Get(terms.SupplierId)?.Merchandises
		.FirstOrDefault(x => x.Id == terms.MerchandiseId && x.Shop.Currency.Id == terms.CurrencyId &&
		                     PublicSupply.Specification(x) == terms.Specification);

	private static CommercialBook Read(ContractRow row)
	{
		var book = CommercialDocument.Decode<CommercialBook>(row.Definition);
		if (book.Version != 1 || book.Id != row.Id || book.Revision != row.Revision ||
		    book.Closed != row.Closed || (int)book.Status != row.Status || book.Reference != row.Reference ||
		    book.AgentId != row.AgentId || book.Standing != row.Standing || book.Terms.PrincipalId != row.PrincipalId ||
		    (int)book.Terms.PrincipalType != row.PrincipalType || book.AgreementId != row.AgreementId ||
		    book.AdvanceId != row.AdvanceId)
			throw new InvalidDataException($"Inconsistent commercial contract #{row.Id}.");
		return book;
	}

	internal CommercialBook? History(long id)
	{
		if (Find(id) is { } live) return live;
		using (new FMDB())
			return FMDB.Context.CommercialContracts.AsNoTracking().SingleOrDefault(x => x.Id == id) is { } row
				? Read(row) : null;
	}

	internal static CommercialStanding Relationship(CommercialTerms t, long character)
	{
		using (new FMDB())
		{
			var row = FMDB.Context.CommercialRelationships.AsNoTracking().SingleOrDefault(x =>
				x.PrincipalId == t.PrincipalId && x.PrincipalType == (int)t.PrincipalType &&
				x.CharacterId == character && x.CurrencyId == t.CurrencyId);
			return row == null ? new(character) : CommercialDocument.Decode<CommercialStanding>(row.Definition);
		}
	}

	internal static void Review(CommercialTerms t, long character, Func<CommercialStanding, CommercialStanding> update)
	{
		if (!LoanService.GuardingSettlement) throw new InvalidOperationException("Commercial review outside settlement.");
		using (new FMDB())
		{
			var db = FMDB.Context;
			var row = db.CommercialRelationships.Find((int)t.PrincipalType, t.PrincipalId, character, t.CurrencyId);
			if (row == null)
			{
				row = new StandingRow { CharacterId = character, PrincipalType = (int)t.PrincipalType,
					PrincipalId = t.PrincipalId, CurrencyId = t.CurrencyId };
				db.Add(row);
			}

			var before = row.Revision == 0 ? new CommercialStanding(character) :
				CommercialDocument.Decode<CommercialStanding>(row.Definition);
			row.Definition = CommercialDocument.Encode(update(before));
			row.Revision++;
		}
	}

	private static bool Committed(string stamp)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
		return db.Database.SqlQuery<long>($"""
			SELECT Id FROM CommercialJournal WHERE CommitKey = {stamp} FOR UPDATE
			""").ToList().Count == 1;
	}

	internal sealed class Posting(CommercialBoard board, long actor, string stamp)
	{
		private int _posted;

		internal CommercialBook Save(CommercialBook value, string action, string detail, long now)
		{
			if (!LoanService.GuardingSettlement || value.Escrow < 0 || value.PrincipalDue < 0 ||
			    value.AgentDue < 0 || value.SupplierDue < 0 || value.Items.Intersect(value.Sink).Any() ||
			    value.Items.Distinct().Count() != value.Items.Length || value.Sink.Distinct().Count() != value.Sink.Length)
				throw new InvalidOperationException("Invalid commercial posting.");
			using var handle = new FMDB();
			var db = FMDB.Context;
			CommercialBook? previous = null;
			ContractRow row;
			if (value.Id == 0)
			{
				row = new ContractRow { Reference = value.Reference.Length == 0 ? Guid.NewGuid().ToString("N") : value.Reference,
					Definition = "{}" };
				db.Add(row);
				db.SaveChanges();
			}
			else
			{
				row = db.CommercialContracts.Find(value.Id) ?? throw new CommercialRefusal("That contract is unavailable.");
				if (row.Revision != value.Revision || row.Closed) throw new CommercialRefusal("Those terms have changed. Check them again.");
				previous = Read(row);
			}

			var next = value with { Id = row.Id, Reference = row.Reference, Revision = row.Revision + 1 };
			row.PrincipalType = (int)next.Terms.PrincipalType;
			row.PrincipalId = next.Terms.PrincipalId;
			row.Status = (int)next.Status;
			row.AgentId = next.AgentId;
			row.AgreementId = next.AgreementId;
			row.AdvanceId = next.AdvanceId;
			row.Standing = next.Standing;
			row.Closed = next.Closed;
			row.Revision = next.Revision;
			row.Definition = CommercialDocument.Encode(next);
			var oldIds = previous?.Items.Concat(previous.Sink).ToHashSet() ?? [];
			var newIds = next.Items.Concat(next.Sink).ToHashSet();
			foreach (var id in oldIds.Except(newIds))
			{
				if (db.CommercialCargo.Find(id) is not { } cargo || cargo.ContractId != row.Id)
					throw new CommercialRefusal("Ask staff to check the custody record.");
				db.Remove(cargo);
			}

			foreach (var id in newIds.Except(oldIds))
			{
				if (board._world.Items.Get(id) is not { } item || item.Deleted || item.Destroyed ||
				    db.CommercialCargo.Find(id) != null)
					throw new CommercialRefusal("Those goods are unavailable or already entrusted.");
				db.Add(new CargoRow { ItemId = id, ContractId = row.Id, Quantity = Measure(item, next.Terms) });
			}

			db.CommercialJournal.Add(new JournalRow { ActorId = actor, ContractId = row.Id, Revision = next.Revision,
				GameSeconds = now, Event = action, Balance = next.Escrow, CommitKey = _posted++ == 0 ? stamp : Guid.NewGuid().ToString("N"),
				Detail = CommercialDocument.Encode(new { detail, next.Status, next.AgentId, next.AgreementId, next.TaskId,
					next.AdvanceId, next.ReceiptId, next.LockedPrice, next.PaidFee, next.Expense, next.Proceeds, next.Delivered,
					next.AgentDue, next.PrincipalDue, next.SupplierDue, next.Stockpile, next.Spent, next.Ordered,
					added = newIds.Except(oldIds), released = oldIds.Except(newIds), next.Sink,
					terms = previous?.Terms != next.Terms ? next.Terms : null }) });
			db.SaveChanges();
			LoanService.PublishOnCommit(() =>
			{
				if (next.Closed) board._live.Remove(next.Id);
				else board._live[next.Id] = next;
				foreach (var id in oldIds.Except(newIds)) board._cargo.Remove(id);
				foreach (var id in newIds) board._cargo[id] = next.Id;
			});
			return next;
		}
	}

	internal T Post<T>(ICharacter? actor, Func<Posting, T> operation)
	{
		if (LoanService.GuardingSettlement)
			throw new CommercialRefusal("Finish the current transaction first.");
		var stamp = Guid.NewGuid().ToString("N");
		return LoanService.GuardedTransaction(_world,
			() => operation(new Posting(this, actor == null ? 0 : CharacterInstanceIdentityComparer.IdentityId(actor), stamp)),
			_ => Committed(stamp));
	}

	internal CommercialBook Change(CommercialBook value, ICharacter? actor, string action, string note) =>
		Post(actor, p => p.Save(value, action, note, Clock(value.Terms).Now));

	internal static bool HasRecords(IShop shop)
	{
		using (new FMDB())
		{
			var db = FMDB.Context;
			return db.CommercialContracts.Any(x => x.PrincipalType == (int)CommercialPrincipal.Shop && x.PrincipalId == shop.Id) ||
			       db.CommercialReceipts.Any(x => x.SupplierId == shop.Id) ||
			       Enabled(shop.Gameworld) && For(shop.Gameworld).Live.Any(x => x.Terms.SupplierId == shop.Id);
		}
	}

	internal static double Measure(IGameItem item, CommercialTerms terms) =>
		terms.ByWeight ? item.GetItemType<GameItems.Interfaces.ICommodity>()?.Weight ?? 0.0 : item.Quantity;
}
