#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Functions;
using MudSharp.FutureProg.Functions.Characters;
using MudSharp.FutureProg.Functions.Crime;
using MudSharp.FutureProg.Variables;
using MudSharp.Health;
using MudSharp.RPG.Law;

namespace MudSharp_Unit_Tests.RPG.Law;

[TestClass]
public sealed class PatrolDutyProgTests
{
	private readonly Mock<ILegalAuthority> _authority = new();
	private readonly Mock<IPatrolRoute> _route = new();
	private readonly Mock<ICharacter> _character = new();

	public PatrolDutyProgTests()
	{
		_authority.SetupGet(x => x.GetObject).Returns(_authority.Object);
		_authority.SetupGet(x => x.PatrolRoutes).Returns([_route.Object]);
		_route.SetupGet(x => x.Id).Returns(73);
		_character.SetupGet(x => x.GetObject).Returns(_character.Object);
		_character.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
	}

	private static bool Evaluate(IFunction function)
	{
		Assert.AreEqual(StatementResult.Normal, function.Execute(Mock.Of<IVariableSpace>()));
		return function.Result.GetObject is true;
	}

	[TestMethod]
	public void SetPatrolReady_RequiresExactRouteWithinAuthority()
	{
		bool Set(decimal id) => Evaluate(new PatrolDutyFunction([new ConstantFunction(_authority.Object),
			new ConstantFunction(new NumberVariable(id)), new ConstantFunction(new BooleanVariable(false))],
			"setpatrolready"));

		Assert.IsFalse(Set(99));
		Assert.IsFalse(Set(73.1m));
		Assert.IsTrue(Set(73));
		_route.Verify(x => x.SetReady(false), Times.Once);
		_route.SetupGet(x => x.IsReady).Returns(true);
		Assert.IsTrue(Evaluate(new PatrolDutyFunction([new ConstantFunction(_authority.Object),
			new ConstantFunction(new NumberVariable(73))], "patrolready")));
	}

	[TestMethod]
	public void IsEnforcerMode_DutyStateIsScopedToAuthority()
	{
		_character.Setup(x => x.AffectedBy<EnforcerEffect>(_authority.Object)).Returns(true);
		bool Active(IProgVariable authority) => Evaluate(new PatrolDutyFunction([new ConstantFunction(_character.Object),
			new ConstantFunction(authority)], "isenforcermode"));
		Assert.IsTrue(Active(_authority.Object));
		Assert.IsFalse(Active(new NullVariable(ProgVariableTypes.LegalAuthority)));
	}

	[TestMethod]
	public void CharacterStatusChecks_ReadCurrentConditionWithoutChangingIt()
	{
		bool Check(string status) => Evaluate(new CharacterStatusQueryFunction([new ConstantFunction(_character.Object)],
			status));
		Assert.IsFalse(Check("haswounds"));
		Assert.IsFalse(Check("isdoorguard"));
		Assert.IsFalse(Check("isdragging"));
		Assert.IsFalse(Check("isonpatrol"));

		_character.SetupGet(x => x.Wounds).Returns([Mock.Of<IWound>()]);
		_character.Setup(x => x.AffectedBy<IDoorguardModeEffect>()).Returns(true);
		_character.Setup(x => x.AffectedBy<Dragging.DragHelper>()).Returns(true);
		var assignment = new PatrolMemberEffect(_character.Object, Mock.Of<IPatrol>());
		_character.Setup(x => x.EffectsOfType<PatrolMemberEffect>(null)).Returns([assignment]);
		Assert.IsTrue(Check("haswounds"));
		Assert.IsTrue(Check("isdoorguard"));
		Assert.IsTrue(Check("isdragging"));
		Assert.IsTrue(Check("isonpatrol"));
	}
}
