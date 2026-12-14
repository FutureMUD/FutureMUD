#nullable enable
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Movement;
using MudSharp.RPG.Checks;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private SpatialLocation? _fieldSite;
	private static bool HasFieldcraft(AIControlledAI ai, bool routine) =>
		ai.EmbodiedTools.Any(x => (!routine || ai.Thinking.RoutineTools.Contains(x)) &&
			(NpcCapabilityRegistry.Find(x)?.Group == "stealth" || x == "search_tracks"));

	private sealed class Searching(ICharacter actor, Action<IPerceivable> finish)
		: SimpleCharacterAction(actor, finish, "searching for tracks", new[] { "general", "movement" }, "searching for tracks") { }

	// A personal observation, attached only to the physical body that made it. It expires like a short sensory memory.
	private sealed class Reading(ICharacter actor, AIControlledAI mind, SpatialLocation site, string evidence, IRoomExit? exit, bool inbound)
		: Effect(actor)
	{
		protected override string SpecificEffectType => "NpcTrackReading";
		public override string Describe(IPerceiver voyeur) => "Recently searched for tracks.";
		internal bool AppliesHere(AIControlledAI ai, SpatialLocation location) => ReferenceEquals(mind, ai) && site == location;
		internal string DescribeSign() => exit is not null && exit.Origin == actor.Location &&
			mind.AllowedRoomIds.Contains(exit.Destination.Id) && actor.Location.ExitsFor(actor).Contains(exit) && actor.CanSee(exit.Origin, exit)
				? $"{evidence} The trail {(inbound ? "came from" : "led toward")} {Bound(exit.DescribeFor(actor))}."
				: evidence;
	}

	internal static object? StealthView(AIControlledAI ai, ICharacter actor, bool routine = false)
	{
		var grants = ai.EmbodiedTools;
		if (!HasFieldcraft(ai, routine)) return null;
		bool tracking = grants.Contains("search_tracks") && (!routine || ai.Thinking.RoutineTools.Contains("search_tracks"));
		var sneak = actor.EffectsOfType<ISneakEffect>().FirstOrDefault();
		return new
		{
			hiding = actor.AffectedBy<IHideEffect>() ? "hidden" : actor.EffectsOfType<StealthModule.SeekingHidingPlace>().Any() ? "seeking cover" : "exposed",
			sneaking = sneak is not null,
			sneak_mode = sneak is null ? null : sneak.Subtle ? "subtle" : "ordinary",
			tracking = tracking ? new { visual = CanTrackBySight(actor), scent = CanTrackByScent(actor),
				searching = actor.EffectsOfType<Searching>().Any() } : null,
			last_search = tracking ? actor.EffectsOfType<Reading>().FirstOrDefault(x =>
				x.AppliesHere(ai, RouteSpatialService.Instance.GetEffectiveLocation(actor)))?.DescribeSign() : null
		};
	}

	private static bool CanTrackBySight(ICharacter actor) => actor.TrackingAbilityVisual > 0 &&
		actor.VisionPercentage > 0 && actor.IlluminationSightDifficulty() != Difficulty.Impossible &&
		(actor.GetPerception(actor.NaturalPerceptionTypes) & PerceptionTypes.AllVisual) != 0;

	private static bool CanTrackByScent(ICharacter actor) => actor.TrackingAbilityOlfactory > 0 &&
		(actor.GetPerception(actor.NaturalPerceptionTypes) & PerceptionTypes.Smell) != 0;

	private bool CanUseFieldcraft(string tool)
	{
		if (_fieldSite != RouteSpatialService.Instance.GetEffectiveLocation(_npc) ||
			_npc.Movement is not null || _npc.Combat is not null ||
			_npc.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("general"))) return false;
		return tool switch
		{
			"hide" => !_npc.AffectedBy<IHideEffect>() && _npc.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers),
			"unhide" => _npc.AffectedBy<IHideEffect>(),
			"sneak" => !_npc.AffectedBy<ISneakEffect>(),
			"stop_sneaking" => _npc.AffectedBy<ISneakEffect>(),
			"search_tracks" => _npc.Gameworld.GetStaticBool("TrackingEnabled") &&
				(CanTrackBySight(_npc) || CanTrackByScent(_npc)),
			_ => false
		};
	}

	private NpcToolOutcome ExecuteFieldcraft(string tool)
	{
		var site = RouteSpatialService.Instance.GetEffectiveLocation(_npc);
		var permit = new NpcActionPermit(_npc, _ai, _routine);
		bool StillAllowed() => site == RouteSpatialService.Instance.GetEffectiveLocation(_npc) &&
			permit.Allows(tool) && CanUseFieldcraft(tool);
		switch (tool)
		{
			case "hide":
				StealthModule.SeekingHidingPlace? cover = null;
				cover = StealthModule.BeginSelfHide(_npc, StillAllowed,
					() => FinishActivity(cover!, "You settled into cover. Witnesses may have seen you."));
				TrackActivity("hide", cover);
				return NpcToolOutcome.Success("Looking for cover. Hiding takes time and witnesses may see where you settle.");
			case "unhide":
				_npc.ExecuteCommand("unhide");
				return !_npc.AffectedBy<IHideEffect>() ? NpcToolOutcome.Success("Left hiding.") : NpcToolOutcome.Refused("Still hidden.");
			case "sneak":
			case "stop_sneaking":
				// Availability distinguishes the two desired states before the native toggle runs.
				_npc.ExecuteCommand("sneak");
				return _npc.AffectedBy<ISneakEffect>() == (tool == "sneak")
					? NpcToolOutcome.Success(tool == "sneak" ? "Now moving stealthily." : "Resumed ordinary movement.")
					: NpcToolOutcome.Refused("Sneaking state did not change.");
			case "search_tracks":
				var duration = LookingForTracks.GetLookingForTracksTime(_npc);
				_npc.RemoveAllEffects(x => x is Reading);
				_npc.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins searching for tracks.", _npc), flags: OutputFlags.SuppressObscured));
				Searching? search = null;
				search = new Searching(_npc, _ =>
				{
					if (!StillAllowed()) return;
					var sign = LookingForTracks.FindSign(_npc, [], [], CanTrackBySight(_npc), CanTrackByScent(_npc));
					var track = sign?.Track;
					var evidence = DescribeEvidence(sign);
					FinishActivity(search!, sign is null ? "No sign detected." : "Found a sign. Check the local reading.");
					if (track is not null)
					{
						var age = (_npc.Location.DateTime() - track.MudDateTime).Describe(_npc);
						evidence += $" The tracks were left approximately {Bound(age)} ago.";
						if (track.RouteDirection is { } direction && _npc.Location.RouteDefinition is { } route)
							evidence += $" They ran {Bound(direction == RouteRoomDirection.Positive ? route.PositiveDirectionName : route.NegativeDirectionName)} along this route.";
					}
					var exit = track is { TurnedAround: false } ? track.FromRoomExit ?? track.ToRoomExit : null;
					_npc.AddEffect(new Reading(_npc, _ai, site, evidence, exit, track?.FromRoomExit is not null), TimeSpan.FromMinutes(3));
				});
				_npc.AddEffect(search, duration);
				TrackActivity("search_tracks", search);
				return NpcToolOutcome.Success("Searching nearby for one interval. Check last_search on a later wake.");
			default:
				return NpcToolOutcome.Refused("Unknown action.");
		}
	}

	internal static string DescribeEvidence(LookingForTracks.TrackSign? sign)
	{
		if (sign is null) return "No sign detected on this pass.";
		if (sign.Scent is not null) return $"Caught a scent here: {Bound(sign.Scent.SourceDescription)}.";
		var track = sign.Track;
		var sense = sign.Vision.IsPass() ? sign.Smell.IsPass() ? "Saw and smelled" : "Saw" : "Smelled";
		var source = track.Vehicle is not null ? "a vehicle" :
			(sign.Smell.IsPass() || sign.Vision == Outcome.MajorPass ? track.Character?.Race.Name : null)
			?? track.BodyProtoType?.NameForTracking ?? "an unknown source";
		return $"{sense} tracks left by {Bound(source)}." +
			(track.TurnedAround ? " The trail turned back." : "") +
			(track.TrackCircumstances.HasFlag(TrackCircumstances.Bleeding) ? " There were signs of bleeding." : "");
	}
}
