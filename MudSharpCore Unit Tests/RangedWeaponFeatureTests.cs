#nullable enable

using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Commands.Modules;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class RangedWeaponFeatureTests
{
	[TestMethod]
	[DataRow("unjam", false)]
	[DataRow("unjam \"long gun\"", true)]
	public void Unjam_UsesFirstJammedOrExplicitlyNamedWeapon(string command, bool explicitTarget)
	{
		var actor = new Mock<ICharacter>();
		var clear = new Mock<IJammableWeapon>();
		var jammed = new Mock<IJammableWeapon>();
		jammed.SetupGet(x => x.IsJammed).Returns(true);
		var first = Mock.Of<IGameItem>(x => x.GetItemType<IJammableWeapon>() == clear.Object);
		var second = Mock.Of<IGameItem>(x => x.GetItemType<IJammableWeapon>() == jammed.Object);
		actor.SetupGet(x => x.Body.HeldOrWieldedItems).Returns([first, second]);
		actor.Setup(x => x.TargetHeldItem("long gun")).Returns(first);

		typeof(CombatModule).GetMethod("Unjam", BindingFlags.Static | BindingFlags.NonPublic)!
			.Invoke(null, [actor.Object, command]);

		// An explicit target must be allowed to give its own diagnostic even when another weapon is jammed.
		clear.Verify(x => x.Unjam(actor.Object), explicitTarget ? Times.Once() : Times.Never());
		jammed.Verify(x => x.Unjam(actor.Object), explicitTarget ? Times.Never() : Times.Once());
	}

	[TestMethod]
	[DataRow(CheckType.LoadMusket, false)]
	[DataRow(CheckType.UnjamGun, true)]
	public void FirearmOperation_UsesTheOperatingSkillAndKeepsTheWeaponAsTarget(CheckType operation, bool inMelee)
	{
		var fire = Mock.Of<ITraitDefinition>();
		var operate = Mock.Of<ITraitDefinition>();
		var item = Mock.Of<IGameItem>();
		var weapon = new Mock<IJammableWeapon>();
		weapon.SetupGet(x => x.Parent).Returns(item);
		weapon.SetupGet(x => x.WeaponType.FireTrait).Returns(fire);
		weapon.SetupGet(x => x.WeaponType.OperateTrait).Returns(operate);
		weapon.SetupGet(x => x.Trait).Returns(fire);
		var actor = new Mock<ICharacter>();
		var check = new Mock<ICheck>(MockBehavior.Strict);
		actor.Setup(x => x.Gameworld.GetCheck(operation)).Returns(check.Object);
		if (inMelee)
		{
			actor.SetupGet(x => x.Combat).Returns(Mock.Of<ICombat>());
			actor.SetupGet(x => x.IsEngagedInMelee).Returns(true);
		}

		var expected = inMelee ? Difficulty.Normal.StageUp(4) : Difficulty.Normal;
		check.Setup(x => x.Check(actor.Object, expected, operate, item, 0.0, TraitUseType.Practical,
				It.IsAny<(string, object)[]>()))
			.Returns(new CheckOutcome { Outcome = Outcome.Pass });

		var (result, difficulty) = FirearmOperation.Check(actor.Object, weapon.Object, operation);
		Assert.AreEqual(Outcome.Pass, result.Outcome);
		Assert.AreEqual(expected, difficulty);
		check.VerifyAll();
	}

	[TestMethod]
	public void FireBlowgun_CheckClassification_MatchesRangedAttackChecks()
	{
		Assert.IsTrue(CheckType.FireBlowgun.IsPhysicalActivityCheck());
		Assert.IsTrue(CheckType.FireBlowgun.IsOffensiveCombatAction());
		Assert.IsTrue(CheckType.FireBlowgun.IsTargettedHostileCheck());
		Assert.IsTrue(CheckType.FireBlowgun.IsVisionInfluencedCheck());
		Assert.IsFalse(CheckType.FireBlowgun.IsDefensiveCombatAction());
		Assert.IsGreaterThan((int)RangedWeaponType.Musket, (int)RangedWeaponType.Blowgun);
	}

}
