#nullable enable

using MudSharp.Commands.Modules;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.GameItems.Cards;

internal sealed partial class CardSession
{
	internal sealed record Attempt(ICharacter Subject, IGameItem Item, GameTrick Kind, GamingTrickRecord Audit,
		StealthModule.HandlingResult Outcome)
	{
		internal List<(ICharacter Person, GamingWitness Statement)> Witnesses { get; } = [];
		internal string? PrivateMessage { get; set; }
		internal Action? OnSuccess { get; set; }
		internal bool Completed => Outcome.Result == TrickResult.Completed;
	}

	private ILaw? Fraud(PracticeGame game, ICharacter actor)
	{
		if (game.Stake is null || game.Demonstration || game.Handling.FraudLaw <= 0 ||
		    actor.Gameworld.Laws.Get(game.Handling.FraudLaw) is not { } law ||
		    !law.Authority.EnforcementZones.Contains(actor.Location.Zone)) return null;
		return Table.Seats.Any(x => Player(x.Number) is { } other && other != actor &&
			GameLedger.Identity(other) != GameLedger.Identity(actor) && GamingFraud.Applicable(law, actor, other))
			? law : null;
	}

	private static string? PhysicalAct(GameTrick kind) => kind switch
	{
		GameTrick.Mark => "mark",
		GameTrick.Switch => "switch",
		GameTrick.Favour => "favour",
		GameTrick.SecondDeal => "second",
		GameTrick.FalseShuffle => "shuffle",
		GameTrick.Palm => "stock",
		_ => null
	};

	internal static string Observation(GameTrick kind, bool clear, TrickResult result)
	{
		if (!clear) return "make a quick, furtive movement at the table";
		var act = kind switch
		{
			GameTrick.Glimpse => "look at another player's card during the deal",
			GameTrick.Mark => "mark the back of a card",
			GameTrick.Switch => "exchange a card with a concealed one",
			GameTrick.Favour => "control a die as it leaves the cup",
			GameTrick.Signal => "signal covertly to another player",
			GameTrick.FalseShuffle => "preserve the order through a false shuffle",
			GameTrick.SecondDeal => "deal from beneath the top card",
			GameTrick.Palm => "slip a card away from the stock",
			_ => throw new ArgumentOutOfRangeException(nameof(kind))
		};
		return result switch
		{
			TrickResult.Completed => act,
			TrickResult.Stopped => $"try to {act} before a watcher intervened",
			_ => $"try and fail to {act}"
		};
	}

	private bool Watching(ICharacter watcher, ICharacter actor, int seat, IGameItem item)
	{
		if (!AtTable(watcher) || !Connected(watcher) || watcher.Movement is not null || watcher.Combat is not null ||
		    !CanObserve(watcher, actor, item) || !watcher.CanManipulateItem(item).Truth) return false;
		return Seat(watcher) is { } observer
			? Available(watcher) && Table.Game?.At(observer.Number)?.Focus == seat
			: FacilitySecurity.Watching(this, watcher, actor);
	}

	private Attempt Resolve(CardEdit edit, PracticeSeat player, ICharacter actor, ICharacter? target,
		IGameItem item, bool theft = false, bool lost = false)
	{
		var game = edit.Layout.Game!;
		var plan = player.Trick!;
		var subjectId = GameLedger.Identity(actor);
		bool Eligible(ICharacter person) => person != actor && GameLedger.Identity(person) != subjectId &&
			Connected(person) && AtTable(person) && CanObserve(person, actor, item);
		var result = lost
			? new StealthModule.HandlingResult(TrickResult.Lost, 0, [], [], null)
			: StealthModule.ObserveHandling(actor, target, item, plan.Kind, game.Handling.Intervene,
				theft, Eligible, witness => Watching(witness, actor, player.Number, item));
		player.Trick = plan with { Result = result.Result };
		var attempt = new Attempt(actor, item, plan.Kind, new GamingTrickRecord
		{
			RoundKey = game.Round.ToString("N"), SubjectId = subjectId, BodyId = actor.Body.Id,
			RoomId = Table.Room, EquipmentId = item.Id, Seat = player.Number,
			Act = plan.Kind.ToString(), Result = result.Result.ToString()
		}, result);
		edit.Record(attempt);

		var law = attempt.Completed ? Fraud(game, actor) : null;
		var date = actor.Location.DateTime();
		foreach (var witness in result.Noticers.DistinctBy(GameLedger.Identity))
		{
			var id = GameLedger.Identity(witness);
			if (id <= 0) continue;
			var clear = result.Clear.Contains(witness);
			var description = actor.HowSeen(witness).StripANSIColour();
			var account = $"I saw {description} {Observation(plan.Kind, clear, result.Result)} " +
			              $"at {actor.Location.Name} on {date.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short)}.";
			attempt.Witnesses.Add((witness, new GamingWitness
			{
				RoundKey = attempt.Audit.RoundKey, SubjectId = subjectId, WitnessId = id,
				LawId = clear ? law?.Id : null, AuthorityId = clear ? law?.Authority.Id : null,
				RoomId = Table.Room, GameTime = date.GetDateTimeString(), Account = account,
				Recognised = GamingEvidence.Recognises(witness, actor, subjectId), Completed = clear && attempt.Completed
			}));
		}

		return attempt;
	}

	internal sealed partial class CardEdit
	{
		private readonly List<Attempt> _attempts = [];
		internal void Record(Attempt attempt) => _attempts.Add(attempt);

		private void WriteAttempts(FuturemudDatabaseContext db)
		{
			var now = RuntimeClock.UtcNow;
			foreach (var attempt in _attempts)
			{
				attempt.Audit.ResolvedAt = now;
				db.GamingTrickRecords.Add(attempt.Audit);
				foreach (var (_, statement) in attempt.Witnesses)
				{
					statement.ObservedAt = now;
					db.GamingWitnesses.Add(statement);
				}
			}
		}

		private void PublishAttempts()
		{
			foreach (var attempt in _attempts)
			{
				var actor = attempt.Subject;
				var result = attempt.Outcome;
				actor.OutputHandler.Send(result.Result switch
				{
					TrickResult.Stopped => "A watcher interrupts you before you can finish.",
					TrickResult.Missed => "You fumble the attempt. The opportunity passes.",
					TrickResult.Lost => "The opportunity has passed.",
					_ => attempt.PrivateMessage ?? "You carry out the manoeuvre."
				});
				if (attempt.Completed)
				{
					attempt.OnSuccess?.Invoke();
					result.Report?.Invoke();
				}

				foreach (var (person, statement) in attempt.Witnesses)
				{
					var detail = Observation(attempt.Kind, result.Clear.Contains(person), result.Result);
					person.OutputHandler.Send($"You see {actor.HowSeen(person)} {detail}." +
						(statement.LawId is null ? "" : " You may choose to give an account with " +
						 "report gaming fraud".ColourCommand() + "."));
				}

				if (attempt.Completed && PhysicalAct(attempt.Kind) is { } action)
					FacilitySecurity.ObserveCards(actor, attempt.Item, result.Clear, action, alreadyNotified: true);
				foreach (var (person, statement) in attempt.Witnesses)
					_owner.NpcWitness(person, actor, result.Clear.Contains(person), statement.Completed);
			}
		}
	}
}
