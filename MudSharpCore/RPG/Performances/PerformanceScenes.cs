#nullable enable

using MudSharp.Accounts;
using MudSharp.Framework.Diagnostics;
using MudSharp.FutureProg;

namespace MudSharp.RPG.Performances;

public sealed partial class PerformanceService
{
	private readonly object _sceneSync = new();
	internal const int MaxStoryScenesPerEffect = 8;
	private Dictionary<long, string>? _storyScenes;

	private static bool SceneStaff(ICharacter actor) => actor.IsAdministrator() &&
		actor.Account.Authority.Level >= PermissionLevel.JuniorAdmin;

	private static bool SceneProg(IFutureProg? prog, ProgVariableTypes result, params ProgVariableTypes[] parameters) =>
		prog is not null && prog.ReturnType == result && prog.MatchesParameters(parameters) &&
		string.IsNullOrEmpty(prog.CompileError);

	private static bool VisitorOutcome(IFutureProg? prog) => SceneProg(prog, ProgVariableTypes.Void,
		ProgVariableTypes.Number, ProgVariableTypes.Text, ProgVariableTypes.Text, ProgVariableTypes.Character);

	private static bool RunOutcome(IFutureProg? prog) => SceneProg(prog, ProgVariableTypes.Void,
		ProgVariableTypes.Number, ProgVariableTypes.Text, ProgVariableTypes.Text);

	private static bool ValidOutcome(IFutureProg? prog, bool ambient) =>
		SceneProg(prog, ProgVariableTypes.Void, ProgVariableTypes.Number, ProgVariableTypes.Text) ||
		RunOutcome(prog) || !ambient && VisitorOutcome(prog);

	private IFutureProg? SceneProgByName(string name) => long.TryParse(name, out var id)
		? _world.FutureProgs.Get(id) : _world.FutureProgs.FirstOrDefault(x => x.FunctionName.EqualTo(name));

	private static bool ScenePlayer(ICharacter actor) => !actor.IsGuest && PresentPc(actor);

	private bool SceneEligible(PerformancePlan p, ICharacter actor)
	{
		if (p.SceneEligibilityProg == 0) return true;
		var prog = _world.FutureProgs.Get(p.SceneEligibilityProg);
		return SceneProg(prog, ProgVariableTypes.Boolean, ProgVariableTypes.Character) &&
			RunSceneEligibility(prog!, actor);
	}

	private bool RunSceneEligibility(IFutureProg prog, ICharacter actor)
	{
		try
		{
			return WorldProgCallback.TryExecute(_world, RuntimeProgCallback.Recurring, prog, out var result, actor) &&
				result is true;
		}
		catch (Exception exception)
		{
			System.Diagnostics.Trace.TraceError($"NPC scene eligibility prog {prog.Id} failed: {exception}");
			return false;
		}
	}

	private bool SceneReady(PerformancePlan p) => p.SceneArmed && !p.SceneOutcomePending &&
		(!p.SceneUsed || p.SceneCooldownSeconds > 0 && p.SceneNextUtc <= DateTime.UtcNow) &&
		!p.Active && p.State != PerformanceState.Booked && !p.CleanupDueUtc.HasValue &&
		Work(p) is { RestrictedScene: true, StaffAuthored: true, Published: true };

	private string SceneCommand(ICharacter actor, StringStack args)
	{
		lock (_sceneSync)
		{
			var action = args.PopSpeech().ToLowerInvariant();
			if (action == "help" || action.Length == 0)
				return "Use performance reply <code> <key> to answer the current prompt. Use performance scene here, start \"<plan>\", answer \"<plan>\" <run> <cue> <key>, or status \"<plan>\".\n" +
					"Staff can use performance scene arm \"<plan>\" once|repeat|ambient-once|ambient-repeat <seconds> [eligibility|none] [outcome|none], " +
					"or disarm, token and acknowledge followed by the plan name.";
			if (action == "here")
			{
				if (!ScenePlayer(actor)) return "Only a present player character can discover scenes.";
				var names = Plans.Where(p => SceneReady(p) && !p.SceneAmbient &&
					Work(p).Cues.FirstOrDefault() is { } first && At(p, first.Place, actor) &&
					SceneEligible(p, actor)).Select(p => p.Name.ColourName()).ToList();
				return names.Count == 0 ? "There are no available scenes here." : "Available scenes: " + names.ListToString() + ".";
			}
			var name = args.PopSpeech();
			var plan = Named(name);
			if (action is "arm" or "disarm" or "token" or "acknowledge")
			{
				if (!SceneStaff(actor)) return "Only staff may configure scenes.";
				if (plan is null || !Work(plan).RestrictedScene) return "No restricted scene matches that name.";
				return ConfigureScene(actor, plan, action, args);
			}
			if (plan is null || !Work(plan).RestrictedScene)
				return action == "answer" ? "That scene response is no longer available." : "That scene is unavailable.";
			if (action == "start") return TryStartScene(plan, actor, false).Message;
			if (action == "answer")
			{
				var run = args.PopSpeech();
				var cueNumber = args.PopSpeech();
				var key = args.PopSpeech();
				if (!Guid.TryParse(run, out var id) || id != plan.RunId ||
				    !int.TryParse(cueNumber, out var number) || number != plan.Cue + 1)
					return UnavailableReply;
				return AnswerScene(actor, plan, key);
			}
			if (action == "status" && plan.State == PerformanceState.Performing &&
			    plan.Prompted && plan.SceneVisitor == CastMember.From(actor) && ScenePlayer(actor) &&
			    Work(plan).Cues.ElementAtOrDefault(plan.Cue) is { Verb: PerformanceVerb.Ask } question &&
			    At(plan, question.Place, actor) && DateTime.UtcNow < plan.DueUtc)
				return ScenePrompt(plan, question);
			return "That scene action is unavailable.";
		}
	}

	private string ConfigureScene(ICharacter actor, PerformancePlan p, string action, StringStack args)
	{
		if (action == "token") return p.SceneArmed
			? $"Scene trigger token for {p.Id.ToString("0", actor).ColourValue()} is {p.SceneToken.ColourValue()}."
			: "Arm the scene first.";
		if (action == "acknowledge")
		{
			if (p.Active || !p.SceneOutcomePending) return "There is no interrupted outcome to acknowledge.";
			p.SceneOutcomePending = false;
			Save(p);
			return "The interrupted outcome is acknowledged. Review its effects before rearming.";
		}
		if (p.Active || p.CleanupDueUtc.HasValue || p.State == PerformanceState.Booked || p.SceneOutcomePending)
			return "Finish or cancel the run and resolve any pending outcome first.";
		if (action == "disarm")
		{
			p.SceneArmed = false;
			p.SceneToken = "";
			Save(p);
			return "The scene is disarmed.";
		}
		var mode = args.PopSpeech().ToLowerInvariant();
		var secondsText = args.PopSpeech();
		var eligibility = args.PopSpeech();
		var outcome = args.PopSpeech();
		if (mode is not ("once" or "repeat" or "ambient-once" or "ambient-repeat") ||
		    !int.TryParse(secondsText, out var seconds) || seconds < 0 ||
		    (mode.EndsWith("repeat", StringComparison.Ordinal) && seconds < 1) ||
		    (mode.EndsWith("once", StringComparison.Ordinal) && seconds != 0))
			return "Use scene arm \"<plan>\" once|repeat|ambient-once|ambient-repeat <cooldown seconds, 0 for once> [eligibility prog|none] [outcome prog|none].";
		var ambient = mode.StartsWith("ambient", StringComparison.Ordinal);
		var work = Work(p);
		if (!work.Published || !work.StaffAuthored || PerformanceAuthoring.ValidateDefinition(work) is not null ||
		    work.Cues.Count == 0 || string.IsNullOrWhiteSpace(work.Cues[0].Place) ||
		    work.Roles.Any(x => x.Mode != PerformanceMode.Npc) ||
		    p.Cast.Values.Concat(p.Understudies.Values).Any(x => Actor(x) is not { IsPlayerCharacter: false }) ||
		    ambient && work.Cues.Any(x => x.Verb == PerformanceVerb.Ask))
			return "Use a published staff-authored restricted work with NPC-only roles and a bound first cue. Ambient scenes cannot ask questions.";
		if (BindingProblem(actor, p) is { } problem) return problem;
		if (ambient && eligibility.Length > 0 && !eligibility.EqualTo("none"))
			return "Ambient scenes cannot use a player eligibility prog.";
		var gate = eligibility.Length == 0 || eligibility.EqualTo("none") ? null : SceneProgByName(eligibility);
		var effect = outcome.Length == 0 || outcome.EqualTo("none") ? null : SceneProgByName(outcome);
		if (eligibility.Length > 0 && !eligibility.EqualTo("none") && !SceneProg(gate, ProgVariableTypes.Boolean, ProgVariableTypes.Character))
			return "The eligibility prog must return Boolean and take one Character.";
		if (outcome.Length > 0 && !outcome.EqualTo("none") && !ValidOutcome(effect, ambient))
			return "The outcome prog must return Void and take Number plan, Text result, optionally Text run ID and, for interactive scenes, Character visitor.";
		p.BookedBy = Identity(actor);
		p.BookedAsStaff = true;
		p.Repeat = null;
		p.ConditionProgId = 0;
		p.SceneArmed = true;
		p.SceneAmbient = ambient;
		p.SceneUsed = false;
		p.SceneCooldownSeconds = seconds;
		p.SceneNextUtc = null;
		p.SceneEligibilityProg = gate?.Id ?? 0;
		p.SceneOutcomeProg = effect?.Id ?? 0;
		p.SceneVisitor = null;
		p.SceneOutcome = "";
		p.SceneToken = Guid.NewGuid().ToString("N");
		Save(p);
		return $"The scene is armed. Use {"performance scene token".ColourCommand()} with the plan name for a private prog.";
	}

	private (bool Started, string Message) TryStartScene(PerformancePlan p, ICharacter? actor, bool trustedAmbient)
	{
		if (!SceneReady(p) || p.SceneAmbient != trustedAmbient) return (false, "This scene is not available.");
		var work = Work(p);
		var first = work.Cues[0];
		if (AuthorityProblem(p) is not null) return (false, "The scene is unavailable.");
		if (actor is not null && (!ScenePlayer(actor) || !At(p, first.Place, actor) || !SceneEligible(p, actor)))
			return (false, "This scene is not available.");
		if (actor is not null && Plans.Any(x => x.Active && x.SceneVisitor?.Identity == Identity(actor)))
			return (false, "You are already taking part in a scene.");
		if (work.Roles.Any(x => x.Mode != PerformanceMode.Npc) ||
		    p.Cast.Values.Concat(p.Understudies.Values).Any(x => Actor(x) is not { IsPlayerCharacter: false }))
			return (false, "The scene cast is unavailable.");
		if (work.Places.Any(x => Room(p, x) is not { } room || !StageLinks.IsSupported(room) ||
		    !room.Terrain(null).TerrainLayers.Contains(p.Places[x].Layer)))
			return (false, "The scene venue is unavailable.");
		p.ClockRoomId = p.Places[first.Place].Room;
		p.StartInstant = Now(p);
		p.CallLeadSeconds = 0;
		p.GraceSeconds = Math.Max(p.CueGraceSeconds, 30);
		p.ReservedSeconds = (long)Math.Ceiling((work.Cues.Sum(c => (double)c.Seconds + p.CueGraceSeconds + 1) + p.GraceSeconds) *
			(_world.Rooms.Get(p.ClockRoomId)?.DateTime()?.Clock.InGameSecondsPerRealSecond ?? 1));
		if (Conflicts(p, p.StartInstant, out _)) return (false, "The scene cast or stage is busy.");
		p.SceneUsed = true;
		p.SceneNextUtc = p.SceneCooldownSeconds > 0 ? DateTime.UtcNow.AddSeconds(p.SceneCooldownSeconds) : null;
		p.SceneVisitor = actor is null ? null : CastMember.From(actor);
		p.SceneOutcome = "complete";
		OpenCall(p);
		Gather(p);
		if (!p.Active)
		{
			p.SceneUsed = false;
			p.SceneNextUtc = null;
			Save(p);
			return (false, "The scene could not begin.");
		}

		Save(p);
		return (true, "The scene begins.");
	}

	private PerformancePlan? ArmedScene(long planId, string token, bool ambient)
	{
		var plan = Plans.FirstOrDefault(x => x.Id == planId);
		return plan is { SceneArmed: true } && plan.SceneAmbient == ambient && !string.IsNullOrEmpty(token) &&
		       string.Equals(plan.SceneToken, token, StringComparison.Ordinal) ? plan : null;
	}

	internal bool TriggerScene(long planId, string token, ICharacter? actor, bool ambient)
	{
		lock (_sceneSync)
		{
			var plan = ArmedScene(planId, token, ambient);
			return plan is not null && (actor is null) == ambient && TryStartScene(plan, actor, ambient).Started;
		}
	}

	internal bool QueueStoryScene(long planId, string token)
	{
		lock (_sceneSync)
		{
			return _storyScenes is { Count: < MaxStoryScenesPerEffect } &&
			       ArmedScene(planId, token, true) is { } plan && SceneReady(plan) &&
			       _storyScenes.TryAdd(planId, token);
		}
	}

	// The clock has already saved the in-progress step. Keep the requests local to its
	// synchronous effect, then check authority and persist each start before confirmation.
	internal void RunStoryEffect(Action effect)
	{
		lock (_sceneSync)
		{
			if (_storyScenes is not null) throw new InvalidOperationException("A story effect is already running.");
			var requests = new Dictionary<long, string>();
			_storyScenes = requests;
			try
			{
				effect();
			}
			finally
			{
				_storyScenes = null;
			}

			foreach (var (id, token) in requests)
			{
				if (!TriggerScene(id, token, null, true))
				{
					_world.SystemMessage($"Ambient scene #{id:N0} could not start. Check the booking and cast.", true);
				}
			}
		}
	}

	private const string UnavailableReply = "That scene response is no longer available.";

	internal static string SceneReplyCode(PerformancePlan plan) => $"{plan.RunId.ToString("N")[..8]}-{plan.Cue + 1}";

	private string ReplyToScene(ICharacter actor, StringStack args)
	{
		var code = args.PopSpeech();
		var key = args.PopSpeech();
		var visitor = CastMember.From(actor);
		// At most one live interaction per participant. The code is a stale-prompt check, not access.
		var plan = Plans.FirstOrDefault(x => x.Active && x.SceneVisitor == visitor && SceneReplyCode(x).EqualTo(code));
		return plan is null || !args.IsFinished ? UnavailableReply : AnswerScene(actor, plan, key);
	}

	private string AnswerScene(ICharacter actor, PerformancePlan plan, string key)
	{
		if (plan.State != PerformanceState.Performing || !plan.Prompted ||
		    plan.SceneVisitor != CastMember.From(actor) || !ScenePlayer(actor) ||
		    Work(plan).Cues.ElementAtOrDefault(plan.Cue) is not { Verb: PerformanceVerb.Ask } cue ||
		    !At(plan, cue.Place, actor) || DateTime.UtcNow >= plan.DueUtc)
			return UnavailableReply;
		var answer = cue.Answers.FirstOrDefault(x => x.Key.EqualTo(key));
		if (answer is null) return "That is not one of the available choices.";
		if (AuthorityProblem(plan) is not null) return UnavailableReply;
		if (!PrepareCue(plan, Work(plan), cue))
			return "The scene is waiting for a performer or prop. Try again before the question closes.";
		if (DateTime.UtcNow >= plan.DueUtc) return UnavailableReply;
		plan.SceneOutcome = answer.Key;
		MoveSceneCue(plan, answer.NextCue);
		return "You give your answer.";
	}

	private static string ScenePrompt(PerformancePlan p, PerformanceCue cue)
	{
		var code = SceneReplyCode(p);
		return $"{cue.Text}\n" + string.Join("\n", cue.Answers.Select(x =>
			$"  {$"performance reply {code} {x.Key}".ColourCommand()} - {x.Text}"));
	}

	private void MoveSceneCue(PerformancePlan p, int destination)
	{
		p.Cue = destination < 0 ? Work(p).Cues.Count : destination;
		ResetCue(p);
		Save(p);
	}

	private void FinishScene(PerformancePlan p)
	{
		if (p.SceneOutcomePending)
		{
			End(p, false, "The scene outcome needs staff review.");
			return;
		}
		if (p.SceneOutcomeProg == 0)
		{
			End(p, true, "Scene completed.");
			return;
		}
		var prog = _world.FutureProgs.Get(p.SceneOutcomeProg);
		if (!ValidOutcome(prog, p.SceneAmbient))
		{
			End(p, false, "The scene outcome prog is unavailable.");
			return;
		}

		object[] arguments = [(decimal)p.Id, p.SceneOutcome];
		if (!SceneProg(prog, ProgVariableTypes.Void, ProgVariableTypes.Number, ProgVariableTypes.Text))
		{
			var run = p.RunId.ToString("D");
			if (RunOutcome(prog))
			{
				arguments = [(decimal)p.Id, p.SceneOutcome, run];
			}
			else if (Actor(p.SceneVisitor) is { } visitor)
			{
				arguments = [(decimal)p.Id, p.SceneOutcome, run, visitor];
			}
			else
			{
				End(p, false, "The participant is no longer available for the scene outcome.");
				return;
			}
		}
		// Persist before invoking a possibly side-effecting prog. A crash or failure needs staff review.
		p.SceneOutcomePending = true;
		Save(p);
		var completed = false;
		try
		{
			completed = WorldProgCallback.TryExecute(_world, RuntimeProgCallback.Recurring, prog!, out _, arguments);
		}
		catch (Exception exception)
		{
			System.Diagnostics.Trace.TraceError($"NPC scene outcome prog {p.SceneOutcomeProg} failed: {exception}");
		}
		if (!completed)
		{
			End(p, false, "The scene outcome needs staff review.");
			return;
		}
		// End the run before clearing the pending marker so an interrupted save cannot replay the prog.
		End(p, true, "Scene completed.");
		// Outcomes can queue saves even when no borrowed cast or props require cleanup.
		_world.SaveManager.Flush();
		p.SceneOutcomePending = false;
		Save(p);
	}
}
