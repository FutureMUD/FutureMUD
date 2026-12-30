#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.Models;
using MudSharp.NPC.AI;

namespace MudSharp.GameItems.Cards;

/// <summary>
/// Each round is one escrow. Before settlement its value is the sum of the reserves. Afterwards it is
/// the sum of uncollected awards. The component that hosted play never owns any of that money.
/// </summary>
internal static class GameLedger
{
	internal static long Identity(ICharacter actor) => CharacterInstanceIdentityComparer.IdentityId(actor);

	internal static TableGameLicence? Licence(CardTable table, PracticeGame game)
	{
		using (new FMDB())
		{
			return FMDB.Context.TableGameLicences.AsNoTracking().SingleOrDefault(x =>
				x.RoomId == table.Room && x.SurfaceId == table.Surface && x.RulesId == game.Definition &&
				x.Revision == game.Revision);
		}
	}

	internal static bool Admits(TableGameLicence licence, ICharacter actor, decimal unit) =>
		licence.EligibilityProgId is not { } id || actor.Gameworld.FutureProgs.Get(id)?.ExecuteBool(actor, unit) == true;

	internal static bool Covers(TableGameLicence licence, CardTable table, PracticeGame game, StakeTerms terms) =>
		terms.Licensed && licence.Id == terms.Licence && (!licence.InvitationOnly || table.ByInvitation) &&
		licence.RoomId == table.Room && licence.SurfaceId == table.Surface &&
		licence.RulesId == game.Definition && licence.Revision == game.Revision &&
		licence.CurrencyId == terms.Currency && licence.MaximumUnit >= terms.Unit && licence.Keeper == terms.Keeper;

	internal static decimal SmallestCoin(ICurrency currency) =>
		currency.Coins.Where(c => c.UseForChange && c.Value > 0).Select(c => c.Value).DefaultIfEmpty().Min();

	internal static bool WithinBudget(IEnumerable<TableGameWager> recent, decimal lossLimit, decimal maximum) =>
		maximum > 0 && recent.Sum(x => Math.Max(0, x.Reserved - (x.Award ?? 0))) <= lossLimit - maximum;

	internal static bool Budget(FuturemudDatabaseContext db, long character, GamePlayerProfile profile,
		StakeTerms terms, PracticeGame game, DateTime now)
	{
		if (!profile.WillWager(terms.Currency, terms.Unit, terms.Illicit))
		{
			return false;
		}

		var cutoff = now.AddMinutes(-profile.PeriodMinutes);
		var recent = db.TableGameWagers.AsNoTracking()
			.Where(x => x.CharacterId == character && x.CurrencyId == terms.Currency &&
			            (x.SettledAt == null || x.SettledAt >= cutoff))
			.ToList();
		return WithinBudget(recent, profile.LossLimit, terms.Maximum(game));
	}

	internal static bool CanFund(ICharacter actor, PracticeGame game, GamePlayerProfile? profile)
	{
		if (game.Stake is not { } terms)
		{
			return true;
		}

		if (actor.Gameworld.Currencies.Get(terms.Currency) is not { } currency ||
		    SmallestCoin(currency) != terms.Quantum ||
		    GameCoins.Tender(actor, currency, terms.Maximum(game), profile?.Keep ?? 0) is null)
		{
			return false;
		}

		using (new FMDB())
		{
			return actor.IsPlayerCharacter || profile is not null &&
				Budget(FMDB.Context, Identity(actor), profile, terms, game, RuntimeClock.UtcNow);
		}
	}

	internal static List<TableGameWager> Outstanding(ICharacter actor)
	{
		var id = Identity(actor);
		using (new FMDB())
		{
			return FMDB.Context.TableGameWagers.AsNoTracking()
				.Where(x => x.CharacterId == id && x.CollectedAt == null && (x.Award == null || x.Award > 0))
				.OrderBy(x => x.FundedAt).ToList();
		}
	}

	// A locking read after an ambiguous commit waits for the original writer. Never resume spending
	// with a stale in-memory purse while the outcome of a monetary transaction remains unknown.
	internal static bool Verify(Func<FuturemudDatabaseContext, bool> receipt) =>
		LoanService.VerifyCommit(() =>
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			using var transaction = FMDB.Context.Database.BeginTransaction(IsolationLevel.Serializable);
			return receipt(FMDB.Context);
		}, () => System.Threading.Thread.Sleep(TimeSpan.FromSeconds(2)));

	internal static bool Collect(ICharacter actor, TableGameWager claim)
	{
		if (claim.Award is not > 0 || claim.CollectedAt is not null || claim.CharacterId != Identity(actor) ||
		    !actor.State.IsAble() || actor.Gameworld.Currencies.Get(claim.CurrencyId) is not { } currency)
		{
			return false;
		}

		var sent = false;
		var key = Guid.NewGuid().ToString("N");
		GameCoins? delivery = null;
		try
		{
			delivery = GameCoins.Receive(actor, currency, claim.Award.Value);
			if (delivery is null)
			{
				return false;
			}

			actor.Gameworld.SaveManager.Flush();
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			var db = FMDB.Context;
			using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
			var row = db.TableGameWagers.Find(claim.RoundKey, claim.Seat);
			if (row is null || row.SettledAt is null || row.CollectedAt is not null || row.CollectionKey is not null ||
			    row.Award != claim.Award || row.CurrencyId != currency.Id || row.CharacterId != Identity(actor) ||
			    !delivery.Write(db))
			{
				return false;
			}

			row.CollectedAt = RuntimeClock.UtcNow;
			row.CollectionKey = key;
			db.SaveChanges();
			sent = true;
			transaction.Commit();
		}
		catch (Exception e)
		{
			if (!sent || !Verify(db => db.TableGameWagers.Find(claim.RoundKey, claim.Seat)?.CollectionKey == key))
			{
				// A confirmed rollback may also have left a newly held, empty pile to retire.
				sent = false;
				actor.Gameworld.DebugMessage($"Game collection failed for {claim.RoundKey}. {e.GetType().Name}");
				return false;
			}
		}
		finally
		{
			if (!sent)
			{
				delivery?.Finish();
			}
		}

		delivery!.Publish();
		delivery.Finish();
		actor.OutputHandler.Send($"You collect {currency.Describe(claim.Award.Value, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} from the game.");
		return true;
	}

	internal static List<TableGameWager> OpenRounds()
	{
		using (new FMDB())
		{
			return FMDB.Context.TableGameWagers.AsNoTracking().Where(r => r.SettledAt == null)
				.OrderBy(r => r.FundedAt).ThenBy(r => r.Seat).Take(120).ToList();
		}
	}

	// A staff refund can release an orphaned reserve. It can never override a live game or a result.
	internal static bool RefundOrphan(string key, long staff)
	{
		using var scope = FMDB.BeginIndependentScope(requireWrites: true);
		using var database = new FMDB();
		var db = FMDB.Context;
		using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
		var seats = db.TableGameWagers.Where(x => x.RoundKey == key).ToList();
		if (seats.Count < 2 || seats.Any(x => x.Award is not null || x.SettledAt is not null ||
		        x.ComponentId != seats[0].ComponentId || x.CollectedAt is not null))
		{
			return false;
		}

		var component = db.GameItemComponents.Find(seats[0].ComponentId);
		if (component is not null && XElement.Parse(component.Definition).DescendantsAndSelf("Game")
			.Any(x => (Guid?)x.Attribute("round") == Guid.ParseExact(key, "N")))
		{
			return false;
		}

		if (db.GamingRounds.Find(key) is { } round)
		{
			if (round.HouseEarnings is not null) return false;
			if (StakeTerms.Load(XElement.Parse(round.Terms)).Professional) round.HouseEarnings = 0;
		}

		foreach (var seat in seats)
		{
			seat.Award = seat.Reserved;
			seat.SettledAt = RuntimeClock.UtcNow;
			seat.Result = $"Orphan refund by #{staff}";
		}

		db.SaveChanges();
		transaction.Commit();
		return true;
	}
}
