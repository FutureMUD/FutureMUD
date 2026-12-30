#nullable enable

using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Models;
using MudSharp.NPC.AI;

namespace MudSharp.GameItems.Cards;

/// <summary>Enlisted by CardEdit only for a funded deal, live decision or terminal transition.</summary>
internal sealed class WagerWrite(CardSession session, long componentId, PracticeGame previous, PracticeGame next)
{
	private readonly StakeTerms _terms = next.Stake!;
	private readonly string _key = next.Round.ToString("N");
	private readonly List<GameCoins> _coins = [];
	private readonly List<TableGameWager> _settled = [];
	private readonly Dictionary<int, (ICharacter Actor, GamePlayerProfile? Profile)> _players = [];
	private long? _eligibility;
	private GamingEvidence? _evidence;

	internal bool Prepare()
	{
		if (previous.Round != next.Round || previous.Stake != _terms ||
		    previous.Phase is PracticePhase.Finished || previous.Players.Count != next.Players.Count)
		{
			return false;
		}

		if (previous.Funded)
		{
			return next.Phase != PracticePhase.Forming;
		}

		if (!next.Funded || session.Anchor.Gameworld.Currencies.Get(_terms.Currency) is not { } currency ||
		    GameLedger.SmallestCoin(currency) != _terms.Quantum)
		{
			return false;
		}

		TableGameLicence? licence = null;
		if (_terms.Licensed)
		{
			licence = GameLedger.Licence(session.Table, next);
			if (licence is null || !Matches(licence)) return false;
			_eligibility = licence.EligibilityProgId;
		}
		else if (!_terms.Illicit || GamingOperations.Refusal(session, next, _terms) is not null)
		{
			return false;
		}

		foreach (var seat in session.Table.Seats)
		{
			var actor = session.Player(seat.Number);
			if (actor is null || !session.Available(actor) || !actor.State.IsAble() || actor.Combat is not null ||
			    actor.Movement is not null || !actor.CanManipulateItem(session.Anchor).Truth ||
			    !CardSession.CanObserve(actor, actor, session.Anchor) ||
			    licence is not null && !GameLedger.Admits(licence, actor, _terms.Unit))
			{
				return false;
			}

			var ai = GamePlayerAI.Active(actor);
			if (!actor.IsPlayerCharacter && (ai is null || !session.Willing(ai, actor, next)))
			{
				return false;
			}

			_players.Add(seat.Number, (actor, ai?.Profile));
		}

		// Finish any earlier custody changes before taking the snapshots used by the transaction.
		session.Anchor.Gameworld.SaveManager.Flush();
		if (!session.Intact || session.Table.Game != previous) return false;
		_evidence = GamingEvidence.Capture(session, next);
		return session.Intact && session.Table.Game == previous && _players.Values.Any(x => x.Actor.IsPlayerCharacter) &&
		       _players.Values.Select(x => GameLedger.Identity(x.Actor)).Distinct().Count() == _players.Count;
	}

	private bool Matches(TableGameLicence licence) => GameLedger.Covers(licence, session.Table, next, _terms);

	private bool Authorised(FuturemudDatabaseContext db)
	{
		if (_terms.Licensed)
		{
			return db.TableGameLicences.Find(_terms.Licence) is { } licence && Matches(licence) &&
			       licence.EligibilityProgId == _eligibility;
		}

		return _terms.Unlicensed is { } offer &&
		       db.GamingOperations.Find(offer.Operation) is { } operation &&
		       GamingOperations.Covers(operation, session.Table, next, _terms) &&
		       !GamingOperations.Reserved(db, session.Table.Surface) &&
		       GamingOperations.OnSchedule(operation, session.Anchor.Gameworld) &&
		       GamingOperations.Keeper(session, offer) is { } keeper &&
		       GameLedger.Identity(keeper) == offer.KeeperId &&
		       (offer.House is { } house
			       ? db.SecuritySites.Find(house.Site) is { Enabled: true } site && site.Version == house.Version &&
			         FacilitySecurity.For(session.Anchor.Gameworld).CurrentEmployer(site) &&
			         GamingOperations.HouseOffer(session, operation) == offer &&
			         _players.Values.All(x => GameLedger.Identity(x.Actor) != offer.KeeperId)
			       : _players.TryGetValue(offer.Seat, out var player) && player.Actor == keeper) &&
		       _evidence?.Round.AuthorityId is { } authority &&
		       GamingOperations.LocalLaw(keeper, offer.Law)?.Authority.Id == authority;
	}

	private bool Fund(FuturemudDatabaseContext db, DateTime now)
	{
		if (next.Demonstration || next.Handling != SupervisedPlay.At(session.Table, next, db) ||
		    _evidence is null || !Authorised(db) || GameVenues.Refusal(session, next, _terms.Unit) is not null ||
		    db.TableGameWagers.Any(x => x.RoundKey == _key))
		{
			return false;
		}

		if (session.Anchor.Gameworld.Currencies.Get(_terms.Currency) is not { } currency ||
		    GameLedger.SmallestCoin(currency) != _terms.Quantum)
		{
			return false;
		}

		foreach (var pair in _players.OrderBy(x => GameLedger.Identity(x.Value.Actor)))
		{
			var (actor, profile) = pair.Value;
			var id = GameLedger.Identity(actor);
			if (id <= 0 || !session.Available(actor) || !actor.State.IsAble() || actor.Combat is not null ||
			    actor.Movement is not null || actor.Body.Id <= 0 || !actor.IsPlayerCharacter &&
			    (profile is null || GamePlayerAI.Active(actor)?.Profile != profile ||
			     !GameLedger.Budget(db, id, profile, _terms, next, now)))
			{
				return false;
			}

			var reserve = _terms.Maximum(next);
			var transfers = GameCoins.Tender(actor, currency, reserve, profile?.Keep ?? 0);
			if (transfers is null)
			{
				return false;
			}

			_coins.AddRange(transfers);
			db.TableGameWagers.Add(new TableGameWager
			{
				RoundKey = _key, Seat = pair.Key, CharacterId = id, BodyId = actor.Body.Id, ComponentId = componentId,
				LicenceId = _terms.Licence, RulesId = next.Definition, Revision = next.Revision,
				CurrencyId = currency.Id, Quantum = _terms.Quantum, Unit = _terms.Unit, Reserved = reserve,
				Committed = next.Rules.Ante * _terms.Unit, FundedAt = now
			});
		}

		_evidence.Write(db, now);
		return _coins.Select(x => x.ComponentId).Distinct().Count() == _coins.Count &&
		       _coins.OrderBy(x => x.ComponentId).All(x => x.Write(db));
	}

	internal bool Write(FuturemudDatabaseContext db)
	{
		var now = RuntimeClock.UtcNow;
		if (!previous.Funded)
		{
			return Fund(db, now);
		}

		var rows = db.TableGameWagers.Where(r => r.RoundKey == _key).ToList();
		// Older licensed saves predate round receipts. Unlicensed escrow always requires a matching receipt.
		if (rows.Count != next.Players.Count ||
		    _terms.Illicit && !GamingEvidence.Matches(db.GamingRounds.Find(_key), session.Table, next, rows))
		{
			return false;
		}

		var awards = next.InProgress ? null : _terms.Awards(next);
		foreach (var row in rows)
		{
			var was = previous.Players.Find(p => p.Number == row.Seat);
			var player = next.Players.Find(p => p.Number == row.Seat);
			if (was is null || player is null || row.ComponentId != componentId || row.LicenceId != _terms.Licence ||
			    row.RulesId != next.Definition || row.Revision != next.Revision || row.CurrencyId != _terms.Currency ||
			    row.Unit != _terms.Unit || row.Quantum != _terms.Quantum || row.Reserved != _terms.Maximum(next) ||
			    row.Committed != Cost(was) || row.Award is not null || row.SettledAt is not null || row.CollectedAt is not null)
			{
				return false;
			}

			row.Committed = Cost(player);
			if (awards is null)
			{
				continue;
			}

			row.Award = awards[row.Seat];
			row.Result = next.Result.ToString();
			row.SettledAt = now;
			_settled.Add(row);
		}

		if (awards is not null && _terms.Unlicensed?.House is { } house)
		{
			var receipt = db.GamingRounds.Find(_key)!;
			var earned = _terms.Earned(next);
			if (rows.Sum(x => x.Reserved) != awards.Values.Sum() + earned) return false;
			receipt.HouseEarnings = earned;
			if (earned > 0)
			{
				VirtualCashLedger.StageReceipt(db, house.OwnerType, house.OwnerId, _terms.Currency,
					earned, "Gaming", "Table fees", _key, receipt.GameTime, now);
			}
		}

		return true;
	}

	private decimal Cost(PracticeSeat seat) =>
		_terms.Unit * (next.Rules.Ante + (seat.AddedBet ? next.Rules.Bet : 0));

	internal void Publish()
	{
		foreach (var pile in _coins)
		{
			pile.Publish();
		}
	}

	internal void Finish()
	{
		foreach (var pile in _coins)
		{
			pile.Finish();
		}

		_evidence?.Publish();
		foreach (var claim in _settled.Where(x => x.Award > 0))
		{
			var actor = session.Player(claim.Seat);
			if (actor is not null && GameLedger.Identity(actor) == claim.CharacterId && session.Available(actor) &&
			    !GameLedger.Collect(actor, claim))
			{
				actor.OutputHandler.Send("Your money is safe. Free a hand and use game collect.");
			}
		}

		if (_terms.Illicit && _settled.Count > 0 && next.Result != PracticeResult.Cancelled)
		{
			GamingEvidence.ConsiderReports(session, next, _settled);
		}
	}
}
