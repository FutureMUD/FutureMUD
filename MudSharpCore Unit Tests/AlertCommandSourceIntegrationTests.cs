#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Communication;
using MudSharp.Events;
using MudSharp.Framework;
using System;
using System.IO;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class AlertCommandSourceIntegrationTests
{
	[TestMethod]
	public void StaticDefaults_IncludeAlertEmotes()
	{
		var source = new DummyPerceiver();
		Assert.IsTrue(AlertUtilities.ValidateStoredAlertEmote(
			DefaultStaticSettings.DefaultStaticStrings["DefaultAlertEmote"], source, out var local), local);
		Assert.IsTrue(AlertUtilities.ValidateStoredDistantAlertEmote(
			DefaultStaticSettings.DefaultStaticStrings["DefaultDistantAlertEmote"], source, out var distant), distant);
	}

	[TestMethod]
	public void EventType_CharacterAlertHeard_IsAppendOnlyRegistered()
	{
		Assert.AreEqual(129, (int)EventType.CharacterAlertHeard);
	}

	[TestMethod]
	public void CommunicationModule_ExposesAlertCommandAndCustomisation()
	{
		var source = File.ReadAllText(GetSourcePath("MudSharpCore", "Commands", "Modules",
			"CommunicationsModule.cs"));

		StringAssert.Contains(source, "[PlayerCommand(\"Alert\", \"alert\")]");
		StringAssert.Contains(source, "AlertUtilities.DoAlert(actor);");
		StringAssert.Contains(source, "AlertUtilities.DoAlert(actor, emoteText);");
		StringAssert.Contains(source, "actor.CustomAlertEmote = emoteText;");
		StringAssert.Contains(source, "actor.CustomDistantAlertEmote = emoteText;");
		StringAssert.Contains(source, "AlertUtilities.ValidateStoredDistantAlertEmote(emoteText, actor, out var error)");
		var alertSetStart = source.IndexOf("private static void AlertSet(", StringComparison.Ordinal);
		var alertSetEnd = source.IndexOf("private static void AlertSetDistant(", alertSetStart, StringComparison.Ordinal);
		StringAssert.Contains(source[alertSetStart..alertSetEnd],
			"AlertUtilities.ValidateStoredAlertEmote(emoteText, actor, out var error)");
	}

	[TestMethod]
	public void AlertUtilities_UsesHearingChecksAndFiresHeardEvent()
	{
		var source = File.ReadAllText(GetSourcePath("MudSharpCore", "Communication", "AlertUtilities.cs"));

		StringAssert.Contains(source, "actor.Body.Communications.CanVocalise(actor.Body, AlertVolume)");
		StringAssert.Contains(source, "AudioPerception.CanHear(witness, actor, volume, proximity)");
		StringAssert.Contains(source, "witness.HandleEvent(EventType.CharacterAlertHeard");
		StringAssert.Contains(source, "actor.Location.RoomsInVicinity(AlertRoomRange");
		StringAssert.Contains(source, "npc.AIs.OfType<IOverrideAlertEmote>()");
	}

	[TestMethod]
	public void StoredAlertValidators_RejectValuesTooLongForPersistenceColumns()
	{
		var perceiver = new DummyPerceiver();
		var longLocal = $"@ whistle|whistles {new string('a', AlertUtilities.MaximumStoredAlertEmoteLength)}";
		var longDistant = $"A sharp, loud alert can be heard {{0}} {new string('a', AlertUtilities.MaximumStoredAlertEmoteLength)}";

		Assert.IsFalse(AlertUtilities.ValidateStoredAlertEmote(longLocal, perceiver, out var localError));
		StringAssert.Contains(localError, AlertUtilities.MaximumStoredAlertEmoteLength.ToString("N0"));
		Assert.IsFalse(AlertUtilities.ValidateStoredDistantAlertEmote(longDistant, perceiver, out var distantError));
		StringAssert.Contains(distantError, AlertUtilities.MaximumStoredAlertEmoteLength.ToString("N0"));
	}

	[TestMethod]
	public void DistantAlertValidator_RejectsAlignmentFormatItems()
	{
		var perceiver = new DummyPerceiver();

		Assert.IsFalse(AlertUtilities.ValidateDistantAlertEmote(
			"A sharp alert can be heard {0}{0,9999}.", perceiver, out var error));
		StringAssert.Contains(error, "Use only {0}");
	}

	[TestMethod]
	public void DistantAlertValidator_RejectsExcessiveFormattedOutput()
	{
		var perceiver = new DummyPerceiver();
		var emoteText = string.Concat(Enumerable.Repeat("{0}", 50));

		Assert.IsFalse(AlertUtilities.ValidateDistantAlertEmote(emoteText, perceiver, out var error));
		StringAssert.Contains(error, "1,000");
	}

	[TestMethod]
	public void EnforcerAI_RespondsToAlertAndCombatEvents()
	{
		var source = File.ReadAllText(GetSourcePath("MudSharpCore", "NPC", "AI", "EnforcerAI.cs"));

		StringAssert.Contains(source, "EnforcerAI : ArtificialIntelligenceBase, IOverrideAlertEmote");
		StringAssert.Contains(source, "case EventType.CharacterAlertHeard:");
		StringAssert.Contains(source, "case EventType.EngageInCombat:");
		StringAssert.Contains(source, "case EventType.EngagedInCombat:");
		StringAssert.Contains(source, "AlertUtilities.DoAlert(enforcer, echoFailure: false);");
		StringAssert.Contains(source, "patrolMember is null || patrolMember.Patrol.ActiveEnforcementTarget is not null");
		StringAssert.Contains(source, "enforcer.ColocatedWith(alerter)");
		StringAssert.Contains(source, "PatrolStrategyBase.TryCreatePatrolPath(");
		StringAssert.Contains(source, "PathSearch.PathIncludeUnlockableDoors(enforcer)");
		StringAssert.Contains(source, "AssistNearbyEnforcerInCombat(enforcer, effect)");
	}

	private static string GetSourcePath(params string[] parts)
	{
		return Path.GetFullPath(Path.Combine(
			AppContext.BaseDirectory,
			"..",
			"..",
			"..",
			"..",
			Path.Combine(parts)));
	}
}
