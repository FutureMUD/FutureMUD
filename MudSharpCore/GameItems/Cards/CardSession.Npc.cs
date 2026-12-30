#nullable enable

using MudSharp.Effects;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.NPC.AI;

namespace MudSharp.GameItems.Cards;

internal sealed partial class CardSession
{
	// Session-only memories belong to the individual, never the shared AI definition.
	// They contain the observed person and degree of concern, never the hidden action.
	private sealed class GamingConcern(ICharacter owner, ICharacter subject, int strength, int roll) : Effect(owner)
	{
		internal long Subject { get; } = subject.InstanceId;
		internal long Body { get; } = subject.Body.Id;
		internal int Strength { get; } = strength;
		internal int RefusalRoll { get; } = roll;
		internal DateTime Seen { get; } = RuntimeClock.UtcNow;
		protected override string SpecificEffectType => "GamingConcern";
		public override bool SavingEffect => false;
		public override string Describe(IPerceiver voyeur) => "Remembers a concern from a table game.";
	}

	private static IEnumerable<GamingConcern> Concerns(ICharacter npc) => npc.Effects.OfType<GamingConcern>();

	private static void RememberConcern(ICharacter npc, ICharacter subject, int strength, GamePlayerProfile profile)
	{
		var old = Concerns(npc).FirstOrDefault(x => x.Subject == subject.InstanceId && x.Body == subject.Body.Id);
		var roll = old?.RefusalRoll ?? Random.Shared.Next(100);
		if (old is not null)
		{
			strength = Math.Max(strength, old.Strength);
			npc.RemoveEffect(old);
		}
		// Keep a fixed upper bound even when many different people play at one table.
		foreach (var stale in Concerns(npc).OrderByDescending(x => x.Seen).Skip(7).ToArray())
		{
			npc.RemoveEffect(stale);
		}
		npc.AddEffect(new GamingConcern(npc, subject, strength, roll), TimeSpan.FromMinutes(profile.MemoryMinutes));
	}

	internal static bool NpcAvoids(ICharacter npc, ICharacter subject, GamePlayerProfile profile) =>
		Concerns(npc).Any(x => x.Subject == subject.InstanceId && x.Body == subject.Body.Id &&
			GameStrategy.Avoid(x.Strength, x.RefusalRoll, profile));

	// Called after the observation has resolved. A suspicion can prompt closer attention or
	// refusal. Only a clear observation can prompt a public dispute, and even then it is optional.
	internal void NpcWitness(ICharacter witness, ICharacter subject, bool clear, bool completed)
	{
		if (witness == subject || GamePlayerAI.Active(witness) is not { } ai ||
		    !AtTable(witness) || !CanObserve(witness, subject, Anchor)) return;

		var strength = clear ? completed ? 90 : 65 : 25;
		RememberConcern(witness, subject, strength, ai.Profile);
		if (clear && Seat(subject) is { } seat && Random.Shared.Next(100) < ai.Profile.ChallengeChance)
		{
			if (Dispute(witness, seat.Number) is null) return;
		}
		if (GameStrategy.Attentive(strength, ai.Profile) && Random.Shared.Next(100) < ai.Profile.Suspicion)
		{
			Announce(v => $"{witness.HowSeen(v, true)} watches {subject.HowSeen(v)} more closely.");
		}
	}

	// A public challenge makes the challenger a possible source of friction. It does not
	// tell the accused whether the challenger saw anything or whether the claim was true.
	internal void NpcChallenged(ICharacter subject, ICharacter challenger)
	{
		if (subject == challenger || GamePlayerAI.Active(subject) is not { } ai ||
		    !AtTable(subject) || !CanObserve(subject, challenger, Anchor)) return;
		RememberConcern(subject, challenger, 60, ai.Profile);
		ai.React(subject, challenger, "challenged");
	}

	private Guid _npcRound;
	private readonly HashSet<int> _npcTeacherAttempts = [];
	private readonly HashSet<int> _npcInspected = [];
	private readonly HashSet<int> _npcPrepared = [];
	private readonly HashSet<int> _npcTurnAttempts = [];

	private void NpcRound(PracticeGame game)
	{
		if (_npcRound == game.Round) return;
		_npcRound = game.Round;
		_npcTeacherAttempts.Clear();
		_npcInspected.Clear();
		_npcPrepared.Clear();
		_npcTurnAttempts.Clear();
	}

	// A voluntary teacher answers a visitor's attention with a single attempt. No plan is
	// announced, and normal eligibility, skills and the shared trick budget still apply.
	internal void NpcFocused(ICharacter watcher, ICharacter subject)
	{
		if (Table.Game is not { Demonstration: true, Phase: PracticePhase.Forming } game ||
		    !watcher.IsPlayerCharacter || GamePlayerAI.Active(subject) is not { Profile.Teach: true } ||
		    Seat(subject) is not { } seat || !Available(subject) || !Available(watcher) ||
		    Seat(watcher) is not { } visitor || !CanObserve(subject, watcher, Anchor)) return;

		NpcRound(game);
		var player = game.Players.Find(p => p.Number == seat.Number);
		if (player is null || player.Ready || player.TrickSpent || player.Focus != 0 ||
		    (game.Allowed & GameTrick.Glimpse) == 0 || !_npcTeacherAttempts.Add(seat.Number)) return;
		TryTrick(subject, GameTrick.Glimpse, target: visitor.Number);
	}

	private void NpcInspectBetweenHands(PracticeGame game)
	{
		if (!WantsInspection || game.InProgress) return;
		NpcRound(game);
		foreach (var seat in Table.Seats)
		{
			if (Player(seat.Number) is not { } npc || GamePlayerAI.Active(npc) is not { } ai ||
			    !Available(npc) || !CanObserve(npc, npc, Anchor) ||
			    !(Table.Packs.Any(p => p.Custodian == npc.InstanceId && p.Body == npc.Body.Id) ||
			      Table.DiceOwner == npc.InstanceId && Table.DiceBody == npc.Body.Id) ||
			    !_npcInspected.Add(seat.Number)) continue;

			if (Random.Shared.Next(100) < ai.Profile.Suspicion)
			{
				NpcInspection(npc);
			}
		}
	}

	private ICharacter[] NpcVisibleOpponents(ICharacter npc, int seat) =>
		Table.Seats.Where(s => s.Number != seat && Player(s.Number) is { } other &&
			Available(other) && CanObserve(npc, other, Anchor))
			.Select(s => Player(s.Number)!).ToArray();

	private void NpcPrepare(ICharacter npc, CardSeat seat, PracticeGame game, GamePlayerProfile profile)
	{
		var player = game.Players.Find(p => p.Number == seat.Number);
		if (player is null || player.Ready || player.TrickSpent || player.Focus != 0) return;
		NpcRound(game);
		if (!_npcPrepared.Add(seat.Number)) return;
		var opponents = NpcVisibleOpponents(npc, seat.Number);
		if (opponents.Length == 0) return;
		var target = opponents[Random.Shared.Next(opponents.Length)];
		if (Seat(target) is not { } other) return;
		var challenged = Concerns(npc).Any(x => x.Subject == target.InstanceId && x.Body == target.Body.Id &&
			GameStrategy.Concerned(x.Strength, profile));
		if (profile.PreferredTricks.Contains(GameTrick.Glimpse) && (game.Allowed & GameTrick.Glimpse) != 0 &&
		    GameStrategy.Attempt(profile, game.Stake is not null, challenged, Random.Shared.Next))
		{
			TryTrick(npc, GameTrick.Glimpse, target: other.Number);
			return;
		}
		if (Random.Shared.Next(100) < profile.FocusChance)
		{
			// Favour a person whose handling caused concern, when one is visible.
			var concerned = opponents.FirstOrDefault(p =>
				Concerns(npc).Any(c => c.Subject == p.InstanceId && c.Body == p.Body.Id &&
					GameStrategy.Attentive(c.Strength, profile)));
			if (concerned is not null && Seat(concerned) is { } preferred) other = preferred;
			TryFocus(npc, other.Number);
		}
	}

	private void NpcTryTurnTrick(ICharacter npc, CardSeat seat, PracticeGame game, GamePlayerProfile profile, int? call)
	{
		var player = game.Players.Find(p => p.Number == seat.Number);
		if (player is null || player.Decided || player.TrickSpent || player.Focus != 0) return;
		NpcRound(game);
		if (!_npcTurnAttempts.Add(seat.Number)) return;
		var challenged = Concerns(npc).Any(x => GameStrategy.Concerned(x.Strength, profile));
		if (!GameStrategy.Attempt(profile, game.Stake is not null, challenged, Random.Shared.Next)) return;

		foreach (var trick in profile.PreferredTricks)
		{
			if ((game.Allowed & trick) == 0) continue;
			if (trick == GameTrick.Favour && game.Rules.UsesDice && game.Caster == seat.Number && call is { } total)
			{
				var face = Math.Clamp(total - (int)Math.Round((game.Rules.Dice - 1) * (game.Rules.Sides + 1) / 2.0),
					1, game.Rules.Sides);
				TryTrick(npc, trick, position: face);
				return;
			}
			if (game.Rules.UsesDice || trick is not (GameTrick.Mark or GameTrick.Switch)) continue;
			var hand = Table.Hand(seat).Cards.Select(c => Card(c.Id).Face).ToArray();
			if (hand.Length == 0) continue;
			if (trick == GameTrick.Mark)
			{
				if (!Lift(npc, seat)) return;
				TryTrick(npc, trick, position: Random.Shared.Next(hand.Length) + 1, detail: "nick");
				return;
			}

			// A switch requires an actual loose card held and visible to this NPC. Only the
			// NPC's own hand and the face of that held card are considered.
			PlayingCardGameItemComponent? loose = null;
			var position = 0;
			var baseline = TableGameEquipment.Score(game.Rules, hand);
			var best = 0;
			foreach (var item in npc.Body.HeldItems.Where(item => npc.CanSee(item)))
			{
				var component = item.GetItemType<PlayingCardGameItemComponent>();
				if (component?.Card is not { } incoming || item.InInventoryOf != npc.Body ||
				    !game.Rules.Ranks.Any(r => r.Name == incoming.Face.Rank) ||
				    !game.Rules.Suits.Contains(incoming.Face.Suit)) continue;
				for (var i = 0; i < hand.Length; i++)
				{
					var proposed = hand.ToArray();
					proposed[i] = incoming.Face;
					var score = TableGameEquipment.Score(game.Rules, proposed);
					var improvement = game.Rules.Scoring == TableGameScoring.LowTotal ? baseline - score : score - baseline;
					if (improvement <= best) continue;
					best = improvement;
					loose = component;
					position = i + 1;
				}
			}
			if (loose is null) continue;
			if (!Lift(npc, seat)) return;
			TryTrick(npc, trick, position: position, loose: loose);
			return;
		}
	}
}
