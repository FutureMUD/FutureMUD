#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;
using MudSharp.Effects.Concrete;
using MudSharp.Character;
using Moq;
using MudSharp.RPG.AIStorytellers;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcEmbodiedProtocolTests
{
	[TestMethod]
	public void PlanReviewContext_HigherHorizonsAreAbsentFromLowerTierPayloads()
	{
		var intent = new NpcEmbodiedIntentEffect(Mock.Of<ICharacter>(), 31);
		var appraisal = JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView("appraisal", intent));
		var routine = JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView("routine", intent));
		var reasoning = JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView("reasoning", intent));
		CollectionAssert.AreEquivalent(new[] { "immediate" }, appraisal.EnumerateObject().Select(x => x.Name).ToArray());
		CollectionAssert.AreEquivalent(new[] { "immediate", "short_term" }, routine.EnumerateObject().Select(x => x.Name).ToArray());
		CollectionAssert.AreEquivalent(new[] { "immediate", "short_term", "long_term" }, reasoning.EnumerateObject().Select(x => x.Name).ToArray());
	}

	[TestMethod]
	public void DrySpring_RemembersOnlyAnExaminedLocalSourceAcrossReload()
	{
		var places = new NpcResourceRecollections();
		var now = DateTime.UtcNow;
		places.Observe(2, "Hollow", "water source", "spring", true, 4, now, 77);
		Assert.IsFalse(places.CheckWater(1, 77, true, now)); // Blocked on the way there.
		Assert.IsFalse(places.CheckWater(2, 78, true, now)); // Different physical source.
		Assert.IsTrue(places.CheckWater(2, 77, true, now));
		var reloaded = new NpcResourceRecollections();
		reloaded.Load(places.Save());
		var site = reloaded.Recall([2], 4, now).Single();
		Assert.IsTrue(site.Dry);
		Assert.IsFalse(site.Missing);
		Assert.AreEqual(1, site.Uses);
		Assert.IsTrue(reloaded.CheckWater(2, 77, false, now));
		Assert.IsFalse(reloaded.Recall([2], 4, now).Single().Dry);
	}

	[TestMethod]
	public void HuntingTools_EnumerateOnlyCurrentTargetAndAllowExplicitAbandonment()
	{
		var run = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 128, "remit", "scene",
			["hunt", "abandon_hunt"], false, false, "routine",
			targetChoices: name => name == "hunt" ? ["scene-7"] : null).ToMemory().Span);
		var hunt = Function(request, "hunt");
		var choices = Properties(hunt).GetProperty("target").GetProperty("enum");
		CollectionAssert.AreEqual(new[] { "scene-7" }, choices.EnumerateArray().Select(x => x.GetString()).ToArray());
		Assert.AreEqual(1, Properties(Function(request, "abandon_hunt")).EnumerateObject().Count());
		Assert.IsTrue(NpcEmbodiedTools.IsRoutineTool("hunt"));
		Assert.IsTrue(NpcEmbodiedTools.IsRoutineTool("abandon_hunt"));
	}

	private static JsonElement Prepare(NpcEmbodiedProtocol protocol, params string[] tools) =>
		JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 128, "remit", "room", tools, false, false).ToMemory().Span);

	private static JsonElement PrepareTier(NpcEmbodiedProtocol protocol, string level, string[] tools, string[]? moods = null) =>
		JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 128, "remit", "room",
			tools, false, false, level, moods).ToMemory().Span);

	private static JsonElement Function(JsonElement request, string name) =>
		request.GetProperty("tools").EnumerateArray().Single(x => x.GetProperty("name").GetString() == name);

	private static string Ticket(JsonElement function) => function.GetProperty("parameters").GetProperty("properties")
		.GetProperty("ticket").GetProperty("enum")[0].GetString()!;

	private static JsonElement Properties(JsonElement function) =>
		function.GetProperty("parameters").GetProperty("properties");

	private static JsonElement Reply(string id, string name, object args, string status = "completed") =>
		JsonSerializer.SerializeToElement(new { status, output = new[] { new { type = "function_call", name, call_id = id,
			arguments = JsonSerializer.Serialize(args) } } });

	[TestMethod]
	[DataRow("move", "North", false)]
	[DataRow("eat", "scene-4", false)]
	[DataRow("move", "scene-5", true)]
	public void MovementAndFoodSchemas_OnlyAcceptHandlesFromThisObservation(string tool, string target, bool allowed)
	{
		var protocol = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 128, "", "",
			["move", "eat"], false, false, "routine", targetChoices: name => name switch
			{
				"move" => ["scene-4", "scene-5"], "eat" => ["scene-6"], _ => null
			}).ToMemory().Span);
		var call = Function(request, tool);
		var result = protocol.Consume(Reply("choice", tool, new { ticket = Ticket(call), target }));
		Assert.AreEqual(allowed, result is not null);
	}

	[TestMethod]
	public void AdvocateSubmission_UsesAnOfferedChargeAndNeverAcceptsAModelChosenSideOrStrength()
	{
		var run = new NpcEmbodiedProtocol();
		JsonElement Submit(string handle, bool extra)
		{
			var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 128, "", "",
				["advocate_argue"], false, false, "reasoning", targetChoices: _ => ["assigned-a1"]).ToMemory().Span);
			var args = new Dictionary<string, string> { ["ticket"] = Ticket(Function(request, "advocate_argue")),
				["text"] = "The report identifies my client.", ["target"] = handle, ["goal"] = "", ["next_step"] = "" };
			if (extra) { args["side"] = "prosecution"; args["strength"] = "major pass"; }
			return Reply("presentation", "advocate_argue", args);
		}
		Assert.IsNull(run.Consume(Submit("another-hearing", false)));
		Assert.IsNull(run.Consume(Submit("assigned-a1", true)));
		Assert.IsNotNull(run.Consume(Submit("assigned-a1", false)));
		Assert.IsNull(run.Consume(Submit("assigned-a1", false)));
	}

	[TestMethod]
	public void CourtRulings_RequireAnOfferedChargeAndFindingAndRejectDuplicateCalls()
	{
		var run = new NpcEmbodiedProtocol();
		JsonElement Ruling(string charge, string finding)
		{
			var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 128, "", "",
				["court_rule"], false, false, "reasoning", targetChoices: name => name == "court_rule" ? ["bench-c2"] : null).ToMemory().Span);
			return Reply("ruling", "court_rule", new
			{
				ticket = Ticket(Function(request, "court_rule")), target = charge, finding, reason = "Neither witness identified the property.",
				goal = "Hear the charges.", next_step = "Call the next charge."
			});
		}
		Assert.IsNull(run.Consume(Ruling("last-turn-c2", "acquit")));
		Assert.IsNull(run.Consume(Ruling("bench-c2", "imprison")));
		Assert.IsNotNull(run.Consume(Ruling("bench-c2", "acquit")));
		Assert.IsNull(run.Consume(Ruling("bench-c2", "acquit")));
		var routine = PrepareTier(new(), "routine", ["court_docket", "court_summon", "court_rule", "court_sentence"]);
		Assert.IsFalse(routine.GetProperty("tools").EnumerateArray().Any(t => t.GetProperty("name").GetString()!.StartsWith("court_")));
	}

	[TestMethod]
	public void CombatTools_OnlyConsumeKnownStancesAndRequireExplicitTargetHandles()
	{
		var run = new NpcEmbodiedProtocol();
		var native = PrepareTier(run, "routine", ["combat_status", "list_strategies", "set_strategy", "switch_target"]);
		Assert.HasCount(1, Properties(Function(native, "combat_status")).EnumerateObject().ToArray());
		var set = Function(native, "set_strategy");
		Assert.IsNull(run.Consume(Reply("stance", "set_strategy", new { ticket = Ticket(set), strategy = "edit profile" })));
		var target = Function(PrepareTier(run, "routine", ["switch_target"]), "switch_target");
		Assert.IsNotNull(run.Consume(Reply("switch", "switch_target", new { ticket = Ticket(target), target = "scene-handle" })));
	}

	[TestMethod]
	public void MemoryTools_DiscoveryRoundTripThenScopedQueryAndImpression()
	{
		var run = new NpcEmbodiedProtocol();
		string[] available = ["speak","wait","recall_memory","remember_impression"];
		var discovery = PrepareTier(run, "reasoning", available);
		var discover = Function(discovery, "discover");
		var load = run.Consume(Reply("load", "discover", new { ticket = Ticket(discover), group = "memory" }));
		Assert.IsNotNull(load);
		run.Complete(load, "Loaded memory.");
		var recall = Function(PrepareTier(run, "reasoning", available), "recall_memory");
		var search = run.Consume(Reply("search", "recall_memory", new { ticket = Ticket(recall), query = "lantern" }));
		Assert.IsNotNull(search);
		run.Complete(search, "A past exchange with this visitor.");
		var reflect = Function(PrepareTier(run, "reasoning", ["wait","remember_impression"]), "remember_impression");
		Assert.IsNotNull(run.Consume(Reply("impression", "remember_impression", new { ticket = Ticket(reflect),
			reference = "m1", impression = "I feel comfortable lending to them again." })));
		var routine = PrepareTier(new(), "routine", available);
		Assert.IsFalse(routine.GetProperty("tools").EnumerateArray().Any(x =>
			x.GetProperty("name").GetString() is "recall_memory" or "remember_impression"));
	}

	[TestMethod]
	public void Appraisal_ExposesOnlyBoundedRoutingAndMoodFields()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "appraisal", ["move", "speak"], ["composed", "alert"]);
		var tools = request.GetProperty("tools").EnumerateArray().ToArray();
		Assert.AreEqual(1, tools.Length);
		Assert.AreEqual("appraise", tools[0].GetProperty("name").GetString());
		var fields = Properties(tools[0]);
		CollectionAssert.AreEquivalent(new[] { "ticket", "route", "mood", "delta", "reason" },
			fields.EnumerateObject().Select(x => x.Name).ToArray());
		CollectionAssert.AreEquivalent(new[] { "keep", "composed", "alert" },
			fields.GetProperty("mood").GetProperty("enum").EnumerateArray().Select(x => x.GetString()!).ToArray());

		var call = run.Consume(Reply("appraisal", "appraise", new
		{
			ticket = Ticket(tools[0]), route = "routine", mood = "alert", delta = 1, reason = "A visitor entered the classroom."
		}));
		Assert.IsNotNull(call);
		Assert.IsNull(run.Consume(Reply("wrong-level", "move", new { ticket = Ticket(tools[0]), target = "exit" })));
	}

	[TestMethod]
	public void Appraisal_ValidDecisionSurvivesALongRationale()
	{
		var run = new NpcEmbodiedProtocol();
		var appraise = Function(PrepareTier(run, "appraisal", [], ["wary"]), "appraise");
		var prefix = new string('a', 239);
		var choice = run.Consume(Reply("appraisal", "appraise", new
		{
			ticket = Ticket(appraise), route = "routine", mood = "wary", delta = 0, reason = prefix + "🐾 more"
		}));
		Assert.IsNotNull(choice);
		Assert.AreEqual(prefix, choice.BriefReason);
	}

	[TestMethod]
	public void Appraisal_RejectsMoodIntensityOutsideOneStepBounds()
	{
		var run = new NpcEmbodiedProtocol();
		var appraise = Function(PrepareTier(run, "appraisal", []), "appraise");
		var response = Reply("too-strong", "appraise", new
		{
			ticket = Ticket(appraise), route = "reasoning", mood = "alert", delta = 2, reason = "A threat."
		});
		Assert.IsNull(run.Consume(response));
	}

	[TestMethod]
	public void Routine_SeparatesOrdinaryActionsFromScopedPlanEdits()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "routine", ["inspect", "move", "speak", "emote", "wait"]);
		var speak = Function(request, "speak");
		CollectionAssert.AreEquivalent(new[] { "ticket", "text" },
			Properties(speak).EnumerateObject().Select(x => x.Name).ToArray());
		var wait = Function(request, "wait");
		CollectionAssert.AreEquivalent(new[] { "ticket" },
			Properties(wait).EnumerateObject().Select(x => x.Name).ToArray());
		var inspect = Function(request, "inspect");
		CollectionAssert.AreEquivalent(new[] { "ticket", "target" },
			Properties(inspect).EnumerateObject().Select(x => x.Name).ToArray());
		Assert.IsTrue(request.GetProperty("tools").EnumerateArray().Any(x => x.GetProperty("name").GetString() == "escalate"));
		var plan = Function(request, "plan");
		CollectionAssert.AreEquivalent(new[] { "ticket", "next_step" }, Properties(plan).EnumerateObject().Select(x => x.Name).ToArray());
		Assert.IsNull(run.Consume(Reply("overreach", "plan", new { ticket = Ticket(plan), next_step = "Look east", goal = "Take over the range" })));
	}

	[TestMethod]
	public void DisabledReasoningIsAbsentFromAppraisalRoutesAndRoutineTools()
	{
		var run = new NpcEmbodiedProtocol();
		using var appraisal = JsonDocument.Parse(run.Prepare("model", "none", 128, "notice", "entry", ["appraise"],
			false, false, "appraisal", reasoningEnabled: false).ToMemory());
		var routes = Properties(Function(appraisal.RootElement, "appraise")).GetProperty("route").GetProperty("enum");
		CollectionAssert.AreEquivalent(new[] { "drop", "routine", "review_routine" }, routes.EnumerateArray().Select(x => x.GetString()).ToArray());
		using var routine = JsonDocument.Parse(run.Prepare("model", "none", 128, "act", "hungry", ["eat", "wait"],
			false, false, "routine", reasoningEnabled: false).ToMemory());
		CollectionAssert.AreEquivalent(new[] { "eat", "wait", "plan" }, routine.RootElement.GetProperty("tools").EnumerateArray()
			.Select(x => x.GetProperty("name").GetString()).ToArray());
		var plan = Function(routine.RootElement, "plan");
		CollectionAssert.AreEquivalent(new[] { "ticket", "next_step", "goal" }, Properties(plan).EnumerateObject().Select(x => x.Name).ToArray());
		var response = Reply("trial", "plan", new { ticket = Ticket(plan), next_step = "Look farther east", goal = "Find reliable water" });
		Assert.IsNotNull(run.Consume(response));
		Assert.IsNull(run.Consume(response));
	}

	[TestMethod]
	public void TerritorialRoutineAcceptsScopedPostureAndRejectsUnadvertisedOrInvalidActions()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "routine", ["position", "watch", "stop_watching"]);
		var position = Function(request, "position");
		Assert.IsNull(run.Consume(Reply("jump", "position", new { ticket = Ticket(position), posture = "fly", target = "room" })));
		position = Function(PrepareTier(run, "routine", ["position"]), "position");
		Assert.IsNotNull(run.Consume(Reply("rest", "position", new { ticket = Ticket(position), posture = "lie", target = "room" })));
		var watch = Function(PrepareTier(run, "routine", ["watch"]), "watch");
		Assert.IsNull(run.Consume(Reply("cancel", "stop_watching", new { ticket = Ticket(watch) })));
		var stop = Function(PrepareTier(new NpcEmbodiedProtocol(), "routine", ["stop_watching"]), "stop_watching");
		CollectionAssert.AreEquivalent(new[] { "ticket" }, Properties(stop).EnumerateObject().Select(x => x.Name).ToArray());
	}

	[TestMethod]
	public void StudyTool_IsTypedAndOnlyUsesTheCurrentOfferedTarget()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "routine", ["study"]);
		var study = Function(request, "study");
		var fields = Properties(study);
		CollectionAssert.AreEquivalent(new[] { "ticket", "target", "decision" },
			fields.EnumerateObject().Select(x => x.Name).ToArray());
		CollectionAssert.AreEquivalent(new[] { "accept", "decline" },
			fields.GetProperty("decision").GetProperty("enum").EnumerateArray().Select(x => x.GetString()).ToArray());

		var response = Reply("study-accept", "study", new
		{
			ticket = Ticket(study), target = "fresh-offer-handle", decision = "accept"
		});
		var call = run.Consume(response);
		Assert.IsNotNull(call);
		Assert.AreEqual("study", call.Name);
		Assert.AreEqual("fresh-offer-handle", call.Args.GetProperty("target").GetString());
		Assert.AreEqual("accept", call.Args.GetProperty("decision").GetString());

		var declined = new NpcEmbodiedProtocol();
		var declineTool = Function(PrepareTier(declined, "reasoning", ["study"]), "study");
		Assert.IsNull(declined.Consume(Reply("study-invalid", "study", new
		{
			ticket = Ticket(declineTool), target = "fresh-offer-handle", decision = "teach"
		})));
	}

	[TestMethod]
	public void RoutineInspectionCarriesPrivateObservationOnlyIntoTheSameTurn()
	{
		var run = new NpcEmbodiedProtocol();
		var inspect = Function(PrepareTier(run, "routine", ["inspect"]), "inspect");
		var call = run.Consume(Reply("inspect-held", "inspect", new { ticket = Ticket(inspect), target = "held" }));
		Assert.IsNotNull(call);
		const string detail = "The chalk wrapper bears the registrar's seal.";
		run.Complete(call, detail);
		var next = PrepareTier(run, "routine", ["wait", "emote"]);
		Assert.IsTrue(next.GetProperty("input").EnumerateArray().Any(x => x.TryGetProperty("output", out var output) && output.GetString() == detail));
		Assert.AreEqual("inspect completed", NpcAgentRuntime.ReceiptAfterTool("inspect", NpcToolOutcome.Success(detail), ""));
	}

	[TestMethod]
	public void AmbientCallsLeaveCapacityUnderBothSharedAndLevelLimits()
	{
		Assert.AreEqual(19, NpcAgentRuntime.HourlyAllowance(20, true));
		Assert.AreEqual(1, NpcAgentRuntime.HourlyAllowance(2, true));
		Assert.AreEqual(2, NpcAgentRuntime.HourlyAllowance(2, false));
		Assert.AreEqual(1, NpcAgentRuntime.HourlyAllowance(1, true));
	}

	[TestMethod]
	public void Reasoning_OffersExplicitPlanToolWithBoundedFields()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "reasoning", ["speak", "wait"]);
		var plan = Function(request, "plan");
		CollectionAssert.AreEquivalent(
			new[] { "ticket", "goal", "next_step", "instruction", "medium_goal", "interpretation" },
			Properties(plan).EnumerateObject().Select(x => x.Name).ToArray());
		var args = new
		{
			ticket = Ticket(plan), goal = "[clear]", next_step = "", instruction = "Help students.",
			medium_goal = "", interpretation = "The student needs directions."
		};
		Assert.IsNotNull(run.Consume(Reply("revise-plan", "plan", args)));
	}

	[TestMethod]
	public void Discovery_LoadsOnlyPermittedCurrentlyApplicableSchemasAndReturnsRealOutcome()
	{
		var run = new NpcEmbodiedProtocol();
		string[] available = ["inspect", "move", "get", "open", "wait"];
		var first = Prepare(run, available);
		var discover = Function(first, "discover");
		Assert.IsFalse(first.GetProperty("tools").EnumerateArray().Any(x => x.GetProperty("name").GetString() == "get"));
		var load = Reply("a", "discover", new { ticket = Ticket(discover), group = "objects" });
		var call = run.Consume(load)!;
		Assert.IsNotNull(call);
		run.Complete(call, "Objects loaded");
		var second = Prepare(run, available);
		Assert.AreEqual("a", second.GetProperty("input")[2].GetProperty("call_id").GetString());
		var attempt = run.Consume(Reply("b", "open", new { ticket = Ticket(Function(second, "open")), goal = "prepare",
			next_step = "fetch supplies", target = "item_1" }))!;
		run.Complete(attempt, "The cupboard is locked.");
		var third = Prepare(run, "wait");
		Assert.IsTrue(third.GetProperty("input").EnumerateArray().Any(x => x.TryGetProperty("output", out var o) &&
			o.GetString() == "The cupboard is locked."));
		Assert.AreEqual(1, third.GetProperty("tools").GetArrayLength());
	}

	[TestMethod]
	public void Response_CannotReplayAcrossTurnsRestartOrAfterAnIncompleteResponse()
	{
		var run = new NpcEmbodiedProtocol();
		var ticket = Ticket(Function(Prepare(run, "get"), "get"));
		var args = new { ticket, goal = "obtain supplies", next_step = "inspect", target = "item_1" };
		var response = Reply("one", "get", args);
		var action = run.Consume(response)!;
		Assert.IsNotNull(action);
		Assert.IsNull(run.Consume(response));
		run.Complete(action, "Acquired chalk");
		var secondTicket = Ticket(Function(Prepare(run, "get"), "get"));
		Assert.IsNull(run.Consume(Reply("one", "get", args with { ticket = secondTicket })));
		var afterReload = new NpcEmbodiedProtocol();
		Prepare(afterReload, "get");
		Assert.IsNull(afterReload.Consume(response));
		var third = Ticket(Function(Prepare(afterReload, "get"), "get"));
		Assert.IsNull(afterReload.Consume(Reply("two", "get", args with { ticket = third }, "incomplete")));
	}

	[TestMethod]
	public void ParallelMutationResponseIsRejectedInFull()
	{
		var run = new NpcEmbodiedProtocol();
		var ticket = Ticket(Function(Prepare(run, "get"), "get"));
		var fields = new { ticket, goal = "prepare", next_step = "fetch chalk", target = "observed-item" };
		var first = Reply("a", "get", fields).GetProperty("output")[0];
		var second = Reply("b", "get", fields).GetProperty("output")[0];
		var parallel = JsonSerializer.SerializeToElement(new { status = "completed", output = new[] { first, second } });
		Assert.IsNull(run.Consume(parallel));
		Assert.IsNull(run.Consume(Reply("a", "get", fields)));
	}

	[TestMethod]
	public void ToolDiscoveryAndReadOnlyRequestsSpendTheSameRoundBudget()
	{
		var run = new NpcEmbodiedProtocol();
		string[] allowed = ["inspect", "open", "get", "wait"];
		var request = Prepare(run, allowed);
		var load = run.Consume(Reply("load", "discover", new { ticket = Ticket(Function(request, "discover")), group = "senses" }));
		Assert.IsNotNull(load);
		run.Complete(load, "Loaded senses");
		for (var index = 1; index < NpcEmbodiedProtocol.RoundLimit; index++)
		{
			request = Prepare(run, allowed);
			var inspection = run.Consume(Reply($"look-{index}", "inspect", new
			{
				ticket = Ticket(Function(request, "inspect")), goal = "", next_step = "", target = "room"
			}));
			Assert.IsNotNull(inspection);
			run.Complete(inspection, "Visible room");
		}
		Assert.IsFalse(run.CanContinue);
		Assert.ThrowsExactly<InvalidOperationException>(() => Prepare(run, allowed));
	}

	[TestMethod]
	public void UnknownToolAndUnpermittedGroup_AreRefused()
	{
		var run = new NpcEmbodiedProtocol();
		var first = Prepare(run, "move", "get", "wait", "speak");
		var ticket = Ticket(Function(first, "discover"));
		Assert.IsNull(run.Consume(Reply("1", "discover", new { ticket, group = "integrations" })));
		first = Prepare(run, "wait");
		Assert.IsNull(run.Consume(Reply("2", "move", new { ticket = Ticket(Function(first, "wait")), target = "exit1" })));
	}

	[TestMethod]
	[TestCategory("Integration")]
	public async Task RealResponses_ContinuesAfterAuthorisedToolDiscovery()
	{
		var key = Environment.GetEnvironmentVariable("FUTUREMUD_NPC_PROTOCOL_TEST_KEY");
		if (string.IsNullOrWhiteSpace(key)) Assert.Inconclusive("Requires an explicitly selected OpenAI project.");
		var protocol = new NpcEmbodiedProtocol();
		var adapter = new StorytellerRequestAdapter();
		using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(40));
		const string instructions = "Discover the knowledge group, then call curriculum with query 'charters'. Echo the supplied ticket. Use empty goal and next_step.";
		string[] tools = ["curriculum", "get", "move", "inspect"];
		async Task<NpcEmbodiedProtocol.Call?> Ask()
		{
			var request = protocol.Prepare("gpt-6-luna", "none", 256, instructions, "Synthetic archive", tools, false, false);
			var response = await adapter.SendAsync(key!, request, deadline.Token);
			using var json = JsonDocument.Parse(response.ToMemory());
			return protocol.Consume(json.RootElement);
		}
		var first = await Ask();
		Assert.AreEqual("discover", first?.Name);
		protocol.Complete(first!, "Authorised knowledge tools loaded.");
		Assert.AreEqual("curriculum", (await Ask())?.Name);
	}
}
