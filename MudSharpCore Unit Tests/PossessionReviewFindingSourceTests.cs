#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System;
using System.IO;
using System.Reflection;
using System.Xml.Linq;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.Magic;
using MudSharp.NPC;
using MudSharp.PerceptionEngine;
using MudSharp_Unit_Tests.Commands;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PossessionReviewFindingSourceTests
{
	private static (Mock<ICharacter> Caster, Mock<ICharacter> Target) PossessionActors()
	{
		var caster = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		caster.SetupGet(x => x.Gameworld).Returns(Mock.Of<IFuturemud>());
		caster.SetupGet(x => x.Identity.PrimaryInstance).Returns(caster.As<ICharacterInstance>().Object);
		caster.SetupGet(x => x.Identity.Id).Returns(11L);
		caster.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		var target = new Mock<ICharacter>();
		target.SetupGet(x => x.Id).Returns(22L);
		target.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		target.SetupGet(x => x.IsEmbodied).Returns(true);
		return (caster, target);
	}

	[TestMethod]
	public void PossessBody_UsesSharedPossessionAnchorCheck()
	{
		var (caster, target) = PossessionActors();
		var messages = BuilderWorkflowImprovementTests.Capture(caster);
		var occupied = Mock.Of<ILiveBodyPossessionEffect>(x => x.AnchorCharacterId == 11L);
		target.Setup(x => x.EffectsOfType<ILiveBodyPossessionEffect>()).Returns([occupied]);
		PossessionEffectIndex.For(caster.Object.Gameworld).RegisterOwner(target.Object);
		var spell = SpellEffectFactory.LoadEffect(new XElement("Effect", new XAttribute("type", "possessbody")), Mock.Of<IMagicSpell>());

		Assert.IsNull(spell.GetOrApplyEffect(caster.Object, target.Object, default, default, null!, []));
		StringAssert.Contains(messages.Single(), "already sustaining");
	}

	[TestMethod]
	public void SeizeBody_RejectsDispelProxyActors()
	{
		var (caster, target) = PossessionActors();
		var messages = BuilderWorkflowImprovementTests.Capture(caster);
		target.Setup(x => x.AffectedBy<IDispelMagicProxyEffect>()).Returns(true);
		var spell = SpellEffectFactory.LoadEffect(new XElement("Effect", new XAttribute("type", "seizebody"),
			new XElement("AllowAdmins", true)), Mock.Of<IMagicSpell>());

		Assert.IsNull(spell.GetOrApplyEffect(caster.Object, target.Object, default, default, null!, []));
		target.Verify(x => x.AffectedBy<IDispelMagicProxyEffect>(), Times.Once);
		StringAssert.Contains(messages.Single(), "already under possession");
	}

	[TestMethod]
	public void AnimatedCorpseDeath_RetiresWithoutCreatingDuplicateRemains()
	{
		var source = File.ReadAllText(GetSourcePath("MudSharpCore", "Character", "ScriptedAiCharacterInstance.cs"));
		var death = source.IndexOf("public override IGameItem? Die()", StringComparison.Ordinal);
		Assert.IsTrue(death >= 0);
		source = source[death..];
		var animatedGuard = source.IndexOf("InstanceKind == CharacterInstanceKind.AnimatedCorpse",
			StringComparison.Ordinal);
		var createRemains = source.IndexOf("CreateNewBodyRemains", StringComparison.Ordinal);

		Assert.IsTrue(animatedGuard >= 0);
		Assert.IsTrue(createRemains > animatedGuard);
		var branch = source[animatedGuard..createRemains];
		StringAssert.Contains(branch, "CharacterInstanceService.Retire(this, out _, deleteTemporaryRows: true, deathRetirement: true)");
		StringAssert.Contains(branch, "return null;");
	}

	[TestMethod]
	public void CommandCommand_AllowsAiControlledCharacters()
	{
		var actor = new Mock<ICharacter>();
		var controlled = new Mock<IArtificialIntelligenceControlledCharacter>();
		actor.Setup(x => x.TargetActor("guide", PerceiveIgnoreFlags.IgnoreConsciousness | PerceiveIgnoreFlags.IgnoreDark))
			.Returns(controlled.Object);
		controlled.Setup(x => x.HandlesEvent(EventType.CommandIssuedToCharacter)).Returns(true);

		typeof(GameModule).GetMethod("Command", BindingFlags.Static | BindingFlags.NonPublic)!
			.Invoke(null, [actor.Object, "command guide lead us home"]);

		controlled.Verify(x => x.HandleEvent(EventType.CommandIssuedToCharacter, controlled.Object, actor.Object,
			"lead us home"), Times.Once);
	}

	[TestMethod]
	public void Quit_ChecksCurrentActorNoQuitBeforeLogoutActor()
	{
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		var primary = new Mock<ICharacterInstance> { DefaultValue = DefaultValue.Mock };
		actor.SetupGet(x => x.Identity.PrimaryInstance).Returns(primary.Object);
		primary.SetupGet(x => x.Location.SafeQuit).Returns(true);
		var messages = BuilderWorkflowImprovementTests.Capture(actor);
		var currentBlock = Mock.Of<INoQuitEffect>(x => x.Applies() && x.NoQuitReason == "Busy here");
		var primaryBlock = Mock.Of<INoQuitEffect>(x => x.Applies() && x.NoQuitReason == "Busy there");
		actor.Setup(x => x.CombinedEffectsOfType<INoQuitEffect>()).Returns([currentBlock]);
		primary.Setup(x => x.CombinedEffectsOfType<INoQuitEffect>()).Returns([primaryBlock]);
		var quit = typeof(GameModule).GetMethod("Quit", BindingFlags.Static | BindingFlags.NonPublic)!;

		quit.Invoke(null, [actor.Object, "quit"]);
		Assert.AreEqual("Busy here", messages.Single());
		actor.Setup(x => x.CombinedEffectsOfType<INoQuitEffect>()).Returns(Array.Empty<INoQuitEffect>());
		messages.Clear();
		quit.Invoke(null, [actor.Object, "quit"]);
		Assert.AreEqual("Busy there", messages.Single());
		primary.Verify(x => x.Quit(It.IsAny<bool>()), Times.Never);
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
