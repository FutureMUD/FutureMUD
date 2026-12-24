#nullable enable

using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class TakedownAttackTests
{
	private static TakedownAttack Load(string? data)
	{
		PositionState.SetupPositions();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		world.SetupGet(x => x.TraitExpressions).Returns(new All<ITraitExpression>());
		world.SetupGet(x => x.BodypartShapes).Returns(new All<IBodypartShape>());
		return (TakedownAttack)WeaponAttack.LoadWeaponAttack(new MudSharp.Models.WeaponAttack
		{
			Id = 50, Name = "Test throw", MoveType = (int)BuiltInCombatMoveType.TakedownMove,
			RequiredPositionStateIds = PositionStanding.Instance.Id.ToString(),
			Intentions = (long)(CombatMoveIntentions.Grapple | CombatMoveIntentions.Trip),
			AdditionalInfo = data!
		}, world.Object);
	}

	[TestMethod]
	[DataRow(null, Outcome.Pass, true)]
	[DataRow("", Outcome.MajorPass, true)]
	[DataRow("unrecognised", Outcome.Pass, true)]
	[DataRow("Standing", Outcome.Fail, true)]
	[DataRow("Standing", Outcome.NotTested, true)]
	[DataRow("Standing", Outcome.MinorPass, false)]
	[DataRow("Standing", Outcome.MajorPass, false)]
	public void OnlyExplicitSuccessfulStandingFinishesKeepFooting(string? data, Outcome roll, bool follows)
	{
		Assert.AreEqual(follows, TakedownMove.FollowsTargetDown(Load(data), roll));
	}

	[TestMethod]
	[DataRow("SaveAttackSpecificData")]
	[DataRow("AddAttackSpecificCloneData")]
	public void BuilderStandingOption_RoundTripsBothValues(string method)
	{
		var attack = Load(null);
		var copy = new MudSharp.Models.WeaponAttack();
		var actor = Mock.Of<ICharacter>(x => x.OutputHandler == Mock.Of<IOutputHandler>());
		var save = typeof(TakedownAttack).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!;
		foreach (var standing in new[] { true, false })
		{
			Assert.IsTrue(attack.BuildingCommand(actor, new StringStack("standing")));
			Assert.IsTrue(attack.Changed);
			Assert.AreEqual(standing, attack.StandingFinish);
			save.Invoke(attack, [copy]);
			Assert.AreEqual(standing, Load(copy.AdditionalInfo).StandingFinish);
		}
	}
}
