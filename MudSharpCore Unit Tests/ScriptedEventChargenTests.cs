using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.RPG.ScriptedEvents;
using Models = MudSharp.Models;

#nullable enable
namespace MudSharp_Unit_Tests;

[TestClass]
public class ScriptedEventChargenTests
{
	[TestMethod]
	public void ChargenSetting_RequiresCompletedTemplateAndExplicitOptIn()
	{
		var actor = Actor();
		var world = World();
		var definition = new Models.ScriptedEvent { IsTemplate = true };
		var draft = new ScriptedEvent(definition, world.Object);
		Assert.IsFalse(draft.BuildingCommand(actor.Object, new StringStack("chargen on")));
		Assert.IsFalse(draft.AssignOnChargen);

		definition.FreeTextQuestions.Add(new Models.ScriptedEventFreeTextQuestion { Question = "Who welcomed you?" });
		var template = new ScriptedEvent(definition, world.Object);
		Assert.IsFalse(template.AssignOnChargen);
		Assert.IsTrue(template.BuildingCommand(actor.Object, new StringStack("chargen on")));
		Assert.IsTrue(template.AssignOnChargen);
		Assert.IsTrue(template.BuildingCommand(actor.Object, new StringStack("template")));
		Assert.IsFalse(template.AssignOnChargen);
		Assert.IsFalse(template.BuildingCommand(actor.Object, new StringStack("chargen on")));
	}

	[TestMethod]
	public void MatchesNewCharacter_UsesApprovedCharacterAndSkipsDisabledTemplates()
	{
		var character = Actor();
		var filter = new Mock<IFutureProg>();
		filter.SetupGet(x => x.Id).Returns(7);
		object rejected = false;
		filter.Setup(x => x.ExecuteWithStatus(out rejected, character.Object)).Returns(true);
		var world = World(filter.Object);
		var definition = new Models.ScriptedEvent { IsTemplate = true, AssignOnChargen = true, CharacterFilterProgId = 7 };
		definition.FreeTextQuestions.Add(new Models.ScriptedEventFreeTextQuestion { Question = "What brought you here?" });
		var template = new ScriptedEvent(definition, world.Object);

		Assert.IsTrue(template.AssignOnChargen);
		var approval = DateTime.UtcNow;
		Assert.IsFalse(template.MatchesNewCharacter(character.Object, approval));
		Assert.IsTrue(template.BuildingCommand(character.Object, new StringStack("chargen off")));
		Assert.IsFalse(template.MatchesNewCharacter(character.Object, approval));
		definition.IsTemplate = false;
		Assert.IsFalse(new ScriptedEvent(definition, world.Object).MatchesNewCharacter(character.Object, approval));
		filter.Verify(x => x.ExecuteWithStatus(out rejected, character.Object), Times.Once);
	}

	[TestMethod]
	public void ChargenUntil_ParsesLocalAndRelativeDeadlinesAndClearsThemOnReset()
	{
		var actor = Actor();
		var world = World();
		var definition = new Models.ScriptedEvent { IsTemplate = true };
		definition.FreeTextQuestions.Add(new Models.ScriptedEventFreeTextQuestion { Question = "What did you hear?" });
		var template = new ScriptedEvent(definition, world.Object);
		var zone = TimeZoneInfo.CreateCustomTimeZone("Builder", TimeSpan.FromHours(10), "Builder", "Builder");
		actor.SetupGet(x => x.Account.TimeZone).Returns(zone);
		actor.SetupGet(x => x.Account.Culture).Returns(CultureInfo.InvariantCulture);
		bool Set(string input) => template.BuildingCommand(actor.Object, new StringStack(input));

		Assert.IsTrue(Set("chargen on until 2030-12-10 18:00"));
		var cutoff = new DateTime(2030, 12, 10, 8, 0, 0, DateTimeKind.Utc);
		Assert.AreEqual(cutoff, template.ChargenAssignmentUntilUtc);
		Assert.IsFalse(Set("chargen on until invalid"));
		Assert.IsFalse(Set("chargen on until 4000000 days"));
		Assert.IsFalse(Set("chargen off until tomorrow"));
		Assert.IsFalse(Set("chargen on until"));
		Assert.AreEqual(cutoff, template.ChargenAssignmentUntilUtc);
		Assert.IsTrue(Set("chargen on"));
		Assert.IsNull(template.ChargenAssignmentUntilUtc);

		var before = DateTime.UtcNow.AddDays(14).AddSeconds(-1);
		Assert.IsTrue(Set("chargen on until 14 days"));
		Assert.IsTrue(template.ChargenAssignmentUntilUtc >= before && template.ChargenAssignmentUntilUtc <= DateTime.UtcNow.AddDays(14));
		Assert.IsTrue(Set("chargen off"));
		Assert.IsFalse(template.AssignOnChargen);
		Assert.IsNull(template.ChargenAssignmentUntilUtc);
	}

	[TestMethod]
	public void ChargenUntil_StopsExactlyAtTheStoredUtcCutoffBeforeEvaluatingTheFilter()
	{
		var actor = Actor();
		var filter = new Mock<IFutureProg>();
		filter.SetupGet(x => x.Id).Returns(7);
		object rejected = false;
		filter.Setup(x => x.ExecuteWithStatus(out rejected, actor.Object)).Returns(true);
		var world = World(filter.Object);
		var cutoff = new DateTime(2030, 12, 10, 18, 0, 0, DateTimeKind.Utc);
		var definition = new Models.ScriptedEvent
		{
			IsTemplate = true, AssignOnChargen = true, CharacterFilterProgId = 7,
			ChargenAssignmentUntilUtc = DateTime.SpecifyKind(cutoff, DateTimeKind.Unspecified)
		};
		definition.FreeTextQuestions.Add(new Models.ScriptedEventFreeTextQuestion { Question = "What did you hear?" });
		var template = new ScriptedEvent(definition, world.Object);
		Assert.AreEqual(DateTimeKind.Utc, template.ChargenAssignmentUntilUtc!.Value.Kind);

		// The rejecting filter records whether approval reached the normal audience rules.
		Assert.IsFalse(template.MatchesNewCharacter(actor.Object, cutoff.AddTicks(-1)));
		filter.Verify(x => x.ExecuteWithStatus(out rejected, actor.Object), Times.Once);
		Assert.IsFalse(template.MatchesNewCharacter(actor.Object, cutoff));
		Assert.IsFalse(template.MatchesNewCharacter(actor.Object, cutoff.AddTicks(1)));
		filter.Verify(x => x.ExecuteWithStatus(out rejected, actor.Object), Times.Once);

		definition.IsTemplate = false;
		Assert.IsNull(new ScriptedEvent(definition, world.Object).ChargenAssignmentUntilUtc);
	}

	private static Mock<ICharacter> Actor()
	{
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		actor.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		actor.SetupGet(x => x.Status).Returns(CharacterStatus.Active);
		return actor;
	}

	private static Mock<IFuturemud> World(IFutureProg? filter = null)
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var progs = new All<IFutureProg>();
		if (filter is not null) progs.Add(filter);
		world.SetupGet(x => x.FutureProgs).Returns(progs);
		return world;
	}
}
