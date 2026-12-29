#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Functions;
using MudSharp.FutureProg.Functions.Clan;
using MudSharp.Magic;
using MudSharp.Magic.Powers;
using MudSharp.Models;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Influences;

namespace MudSharp_Unit_Tests;

public partial class MagicEngineV4Tests
{
	[TestMethod]
	[DataRow(false, null, false)]
	[DataRow(true, null, true)]
	[DataRow(false, true, true)]
	[DataRow(true, false, false)]
	public void PowerRoomAccess_DefaultAndOverrideRoundTripForCasterAndTarget(bool psionic, bool? allowed, bool expected)
	{
		var game = CreateGameworld();
		var clear = CreateRoom(1, game.Object, CreateZone(1).Object);
		var blocked = CreateRoom(2, game.Object, CreateZone(1).Object);
		blocked.Setup(x => x.EffectsOfType<IRoomPolicyEffect>(It.IsAny<Predicate<IRoomPolicyEffect>>()))
			.Returns([new RoomPolicyEffect(blocked.Object, RoomRestrictions.Magic)]);
		var actor = CreateCharacter(1, game.Object, clear.Object);
		var model = CreatePowerModel("suggest");
		var xml = XElement.Parse(model.Definition);
		xml.SetElementValue("IsPsionic", psionic);
		xml.SetElementValue("AllowInNoMagicRooms", allowed);
		model.Definition = xml.ToString();
		var power = (MagicPowerBase)MagicPowerFactory.LoadPower(model, game.Object);
		model.Definition = InvokeSaveDefinition(power).ToString();
		power = (MagicPowerBase)MagicPowerFactory.LoadPower(model, game.Object);
		Assert.AreEqual(allowed, power.AllowInNoMagicRooms);
		Assert.AreEqual(psionic, power.IsPsionic);
		Assert.IsTrue(power.CanInvokePower(actor.Object, clear.Object));
		Assert.AreEqual(expected, power.CanInvokePower(actor.Object, blocked.Object));
		actor.SetupGet(x => x.Location).Returns(blocked.Object);
		Assert.AreEqual(expected, RoomPolicyRules.PowerDenial(power, actor.Object, []) is null);
		Assert.AreEqual(expected, power.CanInvokePower(actor.Object, clear.Object));
		Assert.IsNotNull(RoomPolicyRules.MagicDenial(actor.Object, []));
	}

	[TestMethod]
	[DataRow(null, true)]
	[DataRow(false, false)]
	[DataRow(true, true)]
	public void PowerRoomAccess_EnumeratedRecipientsRespectTheirOwnRoom(bool? allowed, bool reachesBlockedRoom)
	{
		var game = CreateGameworld();
		var zone = CreateZone(1);
		var clear = CreateRoom(1, game.Object, zone.Object);
		var blocked = CreateRoom(2, game.Object, zone.Object);
		var actor = CreateCharacter(1, game.Object, clear.Object).Object;
		var neighbour = CreateCharacter(2, game.Object, clear.Object).Object;
		var distant = CreateCharacter(3, game.Object, blocked.Object).Object;
		foreach (var character in new[] { actor, neighbour, distant })
			Mock.Get(character).Setup(x => x.Equals(It.IsAny<ICharacter>())).Returns((ICharacter other) => ReferenceEquals(character, other));
		clear.SetupGet(x => x.Characters).Returns([actor, neighbour]);
		blocked.SetupGet(x => x.Characters).Returns([distant]);
		zone.SetupGet(x => x.Rooms).Returns([clear.Object, blocked.Object]);
		blocked.Setup(x => x.EffectsOfType<IRoomPolicyEffect>(It.IsAny<Predicate<IRoomPolicyEffect>>()))
			.Returns([new RoomPolicyEffect(blocked.Object, RoomRestrictions.Magic)]);
		var row = CreatePowerModel("suggest");
		var xml = XElement.Parse(row.Definition);
		xml.SetElementValue("IsPsionic", true);
		xml.SetElementValue("AllowInNoMagicRooms", allowed);
		row.Definition = xml.ToString();
		var power = (MagicPowerBase)MagicPowerFactory.LoadPower(row, game.Object);
		Assert.IsTrue(power.CanReachTarget(actor, neighbour));
		Assert.AreEqual(reachesBlockedRoom, power.CanReachTarget(actor, distant));
		var targets = power.AcquireAllValidTargets(actor, MagicPowerDistance.SameZoneOnly).ToList();
		Assert.IsFalse(targets.Any(x => ReferenceEquals(x, actor)));
		Assert.IsTrue(targets.Any(x => ReferenceEquals(x, neighbour)));
		Assert.AreEqual(reachesBlockedRoom, targets.Any(x => ReferenceEquals(x, distant)));
	}

	[TestMethod]
	public void PowerVisibility_RevokedSustainExpiresBeforeMoreUpkeepOrBenefits()
	{
		var access = CreateProg(9, true);
		var game = CreateGameworld([CreateProg(0, true).Object, access.Object]);
		game.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<MudSharp.Framework.Scheduling.IHeartbeatManager>());
		var actor = CreateCharacter(1, game.Object);
		var row = CreatePowerModel("dangersense");
		var xml = XElement.Parse(row.Definition);
		xml.SetElementValue("CanSeePowerProg", 9);
		row.Definition = xml.ToString();
		var power = (DangerSensePower)MagicPowerFactory.LoadPower(row, game.Object);
		var effect = new MagicDangerSenseEffect(actor.Object, power);
		actor.Setup(x => x.EffectsOfType<MagicDangerSenseEffect>(It.IsAny<Predicate<MagicDangerSenseEffect>>()))
			.Returns([effect]);
		Assert.IsTrue(power.DoSustainCostsTick(actor.Object));
		actor.Verify(x => x.RemoveEffect(effect, true), Times.Never);
		access.Setup(x => x.Execute<bool?>(It.IsAny<object[]>())).Returns(false);
		Assert.IsFalse(power.DoSustainCostsTick(actor.Object));
		actor.Verify(x => x.RemoveEffect(effect, true), Times.Once);
		effect.ReleaseEvents();
	}

	[TestMethod]
	public void PowerAccess_BuilderOverrideCanBeClearedWithoutChangingPsionicClassification()
	{
		var game = CreateGameworld();
		game.SetupGet(x => x.SaveManager).Returns(Mock.Of<MudSharp.Framework.Save.ISaveManager>());
		var builder = CreateCharacter(1, game.Object);
		builder.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var row = CreatePowerModel("suggest");
		var xml = XElement.Parse(row.Definition);
		xml.SetElementValue("IsPsionic", true);
		xml.SetElementValue("CanSeePowerProg", 999);
		row.Definition = xml.ToString();
		var power = (MagicPowerBase)MagicPowerFactory.LoadPower(row, game.Object);
		bool Edit(string text) => power.BuildingCommand(builder.Object, new StringStack(text));
		Assert.IsFalse(power.IsVisibleTo(builder.Object));
		Assert.IsTrue(Edit("cansee none"));
		Assert.IsTrue(power.IsVisibleTo(builder.Object));
		Assert.IsTrue(Edit("nomagic deny"));
		Assert.IsFalse(power.AllowInNoMagicRooms);
		Assert.IsFalse(Edit("nomagic unknown"));
		Assert.IsFalse(power.AllowInNoMagicRooms);
		Assert.IsTrue(Edit("nomagic allow"));
		Assert.IsTrue(power.AllowInNoMagicRooms);
		Assert.IsTrue(Edit("nomagic default"));
		Assert.IsNull(power.AllowInNoMagicRooms);
		Assert.IsTrue(power.IsPsionic);
		var saved = InvokeSaveDefinition(power);
		Assert.IsNull(saved.Element("AllowInNoMagicRooms"));
		Assert.IsNull(saved.Element("CanSeePowerProg"));
	}

	[TestMethod]
	public void PowerRoomAccess_SpellWrapperExceptionAppliesOnlyToExactActivePair()
	{
		var game = CreateGameworld();
		var room = CreateRoom(1, game.Object, CreateZone(1).Object);
		room.Setup(x => x.EffectsOfType<IRoomPolicyEffect>(It.IsAny<Predicate<IRoomPolicyEffect>>()))
			.Returns([new RoomPolicyEffect(room.Object, RoomRestrictions.Magic)]);
		var actor = CreateCharacter(1, game.Object, room.Object).Object;
		var other = CreateCharacter(2, game.Object, room.Object).Object;
		var spell = Mock.Of<IMagicSpell>();
		var another = Mock.Of<IMagicSpell>();
		var excepted = Mock.Of<IMagicPower>(x => x.AllowInNoMagicRooms == true);
		Assert.IsNotNull(SpellPowerInvocation.RoomDenial(actor, spell, []));
		using (new SpellPowerInvocation(actor, spell, excepted))
		{
			Assert.IsNull(SpellPowerInvocation.RoomDenial(actor, spell, []));
			Assert.IsNotNull(SpellPowerInvocation.RoomDenial(other, spell, []));
			Assert.IsNotNull(SpellPowerInvocation.RoomDenial(actor, another, []));
			using (new SpellPowerInvocation(actor, spell, Mock.Of<IMagicPower>(x => x.IsPsionic)))
				Assert.IsNotNull(SpellPowerInvocation.RoomDenial(actor, spell, []));
			Assert.IsNull(SpellPowerInvocation.RoomDenial(actor, spell, []));
		}
		Assert.IsNotNull(SpellPowerInvocation.RoomDenial(actor, spell, []));
	}

	[TestMethod]
	public void PowerVisibility_ChangingOrMissingConditionHidesAndBlocksWithoutForgetting()
	{
		var access = CreateProg(9, true);
		var game = CreateGameworld([CreateProg(0, true).Object, access.Object]);
		var actor = CreateCharacter(1, game.Object);
		var model = CreatePowerModel("suggest");
		var xml = XElement.Parse(model.Definition);
		xml.SetElementValue("CanSeePowerProg", 9);
		model.Definition = xml.ToString();
		var power = (MagicPowerBase)MagicPowerFactory.LoadPower(model, game.Object);
		Assert.IsTrue(power.IsVisibleTo(actor.Object));
		Assert.IsTrue(power.CanInvokePower(actor.Object));
		access.Setup(x => x.Execute<bool?>(It.IsAny<object[]>())).Returns(false);
		Assert.IsFalse(power.IsVisibleTo(actor.Object));
		Assert.IsFalse(power.CanInvokePower(actor.Object));
		model.Definition = InvokeSaveDefinition(power).ToString();
		var missing = MagicPowerFactory.LoadPower(model, CreateGameworld().Object);
		Assert.IsFalse(missing.IsVisibleTo(actor.Object));
		Assert.AreEqual("9", InvokeSaveDefinition(missing).Element("CanSeePowerProg")?.Value);
	}

	[TestMethod]
	public void PowerVisibility_SecretNameVerbAndHelpNeverResolveWhileHidden()
	{
		var game = CreateGameworld();
		var school = game.Object.MagicSchools.Get(1)!;
		var actor = CreateCharacter(1, game.Object);
		var capability = Mock.Of<IMagicCapability>(x => x.School == school);
		var power = new Mock<IMagicPower>();
		var shown = false;
		power.SetupGet(x => x.School).Returns(school);
		power.SetupGet(x => x.Name).Returns("Covenant");
		power.SetupGet(x => x.Verbs).Returns(["promise"]);
		power.Setup(x => x.IsVisibleTo(actor.Object)).Returns(() => shown);
		power.Setup(x => x.ShowHelp(actor.Object)).Returns("The secret terms");
		actor.SetupGet(x => x.Capabilities).Returns([capability]);
		actor.SetupGet(x => x.Powers).Returns([power.Object]);
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		foreach (var cmd in new[] { "help Covenant", "help promise", "help Cov", "promise", "prom" })
			MagicModule.MagicGeneric(actor.Object, "psi " + cmd);
		power.Verify(x => x.ShowHelp(actor.Object), Times.Never);
		power.Verify(x => x.UseCommand(actor.Object, It.IsAny<string>(), It.IsAny<StringStack>()), Times.Never);
		shown = true;
		MagicModule.MagicGeneric(actor.Object, "psi help promise");
		power.Verify(x => x.ShowHelp(actor.Object), Times.Once);
	}

	[TestMethod]
	public void RankCapabilities_ActiveExactRankChangesApplyWithoutCharacterReload()
	{
		var game = CreateGameworld();
		var actor = CreateCharacter(1, game.Object);
		var member = CreateClanMembership(CreateClan(10).Object);
		var capability = Mock.Of<IMagicCapability>();
		var rank = Mock.Of<IRank>(x => x.Id == 42);
		member.SetupGet(x => x.Rank).Returns(rank);
		actor.SetupGet(x => x.ClanMemberships).Returns([member.Object]);
		game.Setup(x => x.MagicCapabilitiesForRank(42)).Returns([capability]);
		actor.SetupGet(x => x.GetObject).Returns(actor.Object);
		Mock.Get(rank).SetupGet(x => x.GetObject).Returns(rank);
		var check = new HoldsClanRankFunction([new ConstantFunction(actor.Object), new ConstantFunction(rank)]);
		void AssertQualification(bool expected)
		{
			Assert.AreEqual(StatementResult.Normal, check.Execute(Mock.Of<IVariableSpace>()));
			Assert.AreEqual(expected, check.Result.GetObject);
		}

		IEnumerable<IMagicCapability> Grants() => MudSharp.Character.Character.RankCapabilities(actor.Object);
		Assert.AreSame(capability, Grants().Single());
		AssertQualification(true);
		member.SetupGet(x => x.IsArchivedMembership).Returns(true);
		Assert.IsEmpty(Grants());
		AssertQualification(false);
		member.SetupGet(x => x.IsArchivedMembership).Returns(false);
		member.SetupGet(x => x.Rank).Returns(Mock.Of<IRank>(x => x.Id == 41));
		Assert.IsEmpty(Grants());
		AssertQualification(false);
		member.SetupGet(x => x.Rank).Returns(rank);
		Assert.AreSame(capability, Grants().Single());
		AssertQualification(true);
	}

	[TestMethod]
	public void MinistryPower_EchoesRoundTripInTimeOrderAndEditsPreserveQuotedSpeech()
	{
		var game = CreateGameworld();
		game.SetupGet(x => x.SaveManager).Returns(Mock.Of<MudSharp.Framework.Save.ISaveManager>());
		var model = new MagicPower
		{
			Id = 7, MagicSchoolId = 1, PowerModel = "ministry", Name = "Attendance",
			Definition = """
			<Definition><ScaleId>23</ScaleId><Rite>attend</Rite><Verb>aid</Verb>
			<CanInvokePowerProg>0</CanInvokePowerProg><WhyCantInvokePowerProg>0</WhyCantInvokePowerProg>
			<StartEcho>@ approach|approaches $1.</StartEcho>
			<StepEcho seconds="18">@ bow|bows.</StepEcho>
			<StepEcho seconds="8">@ speak|speaks [lang=Common]"Peace &amp; quiet."</StepEcho>
			<EndEcho>@ nod|nods to $1.</EndEcho>
			<CancelEcho>@ fall|falls silent.</CancelEcho></Definition>
			"""
		};
		var power = (MinistryPower)MagicPowerFactory.LoadPower(model, game.Object);
		var before = power.SnapshotEchoes(30);
		CollectionAssert.AreEqual(new[] { 8, 18 }, before.Steps.Select(x => x.Key).ToArray());
		Assert.HasCount(1, power.SnapshotEchoes(18).Steps);
		Assert.AreEqual("@ speak|speaks [lang=Common]\"Peace & quiet.\"", before.Steps[0].Value);
		var actor = CreateCharacter(1, game.Object);
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		bool Set(string command) => power.BuildingCommand(actor.Object, new StringStack(command));
		Assert.IsFalse(Set("startecho @ nod|nods to $2."));
		Assert.IsFalse(Set("startecho @ say|says [lang=Common] \"Too far apart.\""));
		Assert.IsFalse(Set("startecho @ say|says [lang= ]\"Missing language.\""));
		Assert.IsFalse(Set("startecho @ say|says \"Unfinished"));
		Assert.IsFalse(Set("cancelecho @ bow|bows {0}"));
		Assert.IsFalse(Set("stepecho 0 @ wait|waits."));
		Assert.IsFalse(Set("stepecho 7 @ wait|waits."), "An unbound rite has no confirmed duration.");
		Assert.IsTrue(Set("stepecho 18 none"));
		Assert.IsTrue(Set("endecho \"It is done.\""));
		Mock.Get(actor.Object.OutputHandler).Verify(x => x.Send(It.Is<string>(s =>
			s.RawText().TrimEnd().EndsWith("\"It is done.\"", StringComparison.Ordinal)), true, false), Times.Once);
		Assert.IsTrue(Set("cancelecho none"));
		model.Definition = InvokeSaveDefinition(power).ToString();
		var reloaded = (MinistryPower)MagicPowerFactory.LoadPower(model, game.Object);
		var after = reloaded.SnapshotEchoes(30);
		Assert.AreEqual(before.Start, after.Start);
		Assert.AreEqual("\"It is done.\"", after.End);
		Assert.IsNull(after.Cancel);
		Assert.AreEqual(before.Steps[0], after.Steps.Single());
		Assert.HasCount(2, before.Steps);
		Assert.AreEqual("@ fall|falls silent.", before.Cancel);
		model.Definition = model.Definition.Replace("</Definition>", "<StepEcho seconds=\"8\">@ bow|bows.</StepEcho></Definition>");
		Assert.ThrowsExactly<FormatException>(() => MagicPowerFactory.LoadPower(model, game.Object));
	}

	[TestMethod]
	public void MinistryPower_RoundTripPreservesBindingAndNoPrice()
	{
		var game = CreateGameworld();
		var model = new MagicPower
		{
			Id = 7, MagicSchoolId = 1, PowerModel = "ministry", Name = "Attendance",
			Definition = """
			<Definition><ScaleId>23</ScaleId><Rite>attend</Rite><Verb>aid</Verb>
			<CanInvokePowerProg>0</CanInvokePowerProg><WhyCantInvokePowerProg>0</WhyCantInvokePowerProg>
			<AllowInNoMagicRooms>true</AllowInNoMagicRooms></Definition>
			"""
		};
		var power = (MinistryPower)MagicPowerFactory.LoadPower(model, game.Object);
		model.Definition = InvokeSaveDefinition(power).ToString();
		power = (MinistryPower)MagicPowerFactory.LoadPower(model, game.Object);
		Assert.IsTrue(power.Binds(23, "attend"));
		Assert.IsFalse(power.Binds(24, "attend"));
		Assert.AreEqual("aid", power.Verbs.Single());
		Assert.IsNull(power.SnapshotEchoes(30).Start);
		Assert.IsEmpty(power.SnapshotEchoes(30).Steps);
		Assert.IsTrue(power.AllowInNoMagicRooms);
		Assert.IsEmpty(power.InvocationCosts);
		var actor = CreateCharacter(1, game.Object);
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		Assert.IsFalse(power.IsVisibleTo(actor.Object), "An unbound ministry must be unavailable.");

		// A mixed school can still have the legacy "rite <key>" command.
		var original = model.Definition;
		foreach (var reserved in new[] { "cast", "rite" })
		{
			Assert.IsFalse(power.BuildingCommand(actor.Object, new StringStack($"verb {reserved}")));
			Assert.AreEqual("aid", power.Verb);
			model.Definition = original.Replace("<Verb>aid</Verb>", $"<Verb>{reserved}</Verb>");
			Assert.ThrowsExactly<FormatException>(() => MagicPowerFactory.LoadPower(model, game.Object));
		}
	}
}
