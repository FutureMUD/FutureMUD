#nullable enable

using System;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Traits;
using MudSharp.Body.Position;
using MudSharp.Character;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Variables;
using MudSharp.Magic;
using MudSharp.Magic.SpellEffects;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class WaterBreathingStockTests
{
	[TestMethod]
	public void StockEligibility_CompilesEditableStandingFilter()
	{
		FutureProgTestBootstrap.EnsureInitialised();
		var prog = new FutureProg(FutureProgTestBootstrap.Gameworld, "water_stock_standing_filter", ProgVariableTypes.Boolean,
			[Tuple.Create(ProgVariableTypes.Character, "target"), Tuple.Create(ProgVariableTypes.Character, "caster")],
			ArmageddonWaterBreathingStock.EligibilitySource);
		Assert.IsTrue(prog.Compile(), "Normal stock construction requires its compiled Standing filter: " + prog.CompileError);
	}

	[TestMethod]
	[DataRow("standing", true), DataRow("standing attention", true), DataRow("flying", true),
	 DataRow("swimming", true), DataRow("riding", true), DataRow("sitting", false), DataRow("prone", false)]
	public void StockMinimumPosition_AdmitsStandingVariantsAndActiveMovementWithoutOrderingIds(string position, bool allowed)
	{
		PositionState.SetupPositions();
		var caster = new Mock<ICharacter>();
		caster.SetupGet(x => x.Type).Returns(ProgVariableTypes.Character);
		caster.SetupGet(x => x.GetObject).Returns(caster.Object);
		caster.SetupGet(x => x.PositionState).Returns(position switch
		{
			"standing" => MudSharp.Body.Position.PositionStates.PositionStanding.Instance,
			"standing attention" => MudSharp.Body.Position.PositionStates.PositionStandingAttention.Instance,
			"flying" => MudSharp.Body.Position.PositionStates.PositionFlying.Instance,
			"swimming" => MudSharp.Body.Position.PositionStates.PositionSwimming.Instance,
			"riding" => MudSharp.Body.Position.PositionStates.PositionRiding.Instance,
			"sitting" => MudSharp.Body.Position.PositionStates.PositionSitting.Instance,
			"prone" => MudSharp.Body.Position.PositionStates.PositionProne.Instance,
			_ => throw new ArgumentOutOfRangeException(nameof(position))
		});
		caster.Setup(x => x.GetProperty("incombat")).Returns(new BooleanVariable(false));
		var prog = StockEligibility();
		Assert.AreEqual(allowed, prog.ExecuteBool(caster.Object, caster.Object), prog.CompileError);
		caster.VerifyGet(x => x.PositionState, Times.Once);
	}

	[TestMethod]
	public void StockMinimumPosition_CombatAndMissingPositionRefuseWhileTargetPostureIsIndependent()
	{
		PositionState.SetupPositions();
		var caster = new Mock<ICharacter>();
		caster.SetupGet(x => x.Type).Returns(ProgVariableTypes.Character);
		caster.SetupGet(x => x.GetObject).Returns(caster.Object);
		caster.SetupGet(x => x.PositionState).Returns(PositionState.GetState(18));
		caster.Setup(x => x.GetProperty("incombat")).Returns(new BooleanVariable(true));
		var prog = StockEligibility();
		Assert.IsFalse(prog.ExecuteBool(Mock.Of<ICharacter>(), caster.Object));
		caster.Setup(x => x.GetProperty("incombat")).Returns(new BooleanVariable(false));
		Assert.IsTrue(prog.ExecuteBool(Mock.Of<ICharacter>(), caster.Object));
		caster.SetupGet(x => x.PositionState).Returns((IPositionState)null!);
		Assert.IsFalse(prog.ExecuteBool(Mock.Of<ICharacter>(), caster.Object));
	}

	private static FutureProg StockEligibility()
	{
		FutureProgTestBootstrap.EnsureInitialised();
		var prog = new FutureProg(FutureProgTestBootstrap.Gameworld, "stock_minimum_position", ProgVariableTypes.Boolean,
			[Tuple.Create(ProgVariableTypes.Character, "target"), Tuple.Create(ProgVariableTypes.Character, "caster")],
			ArmageddonWaterBreathingStock.EligibilitySource);
		Assert.IsTrue(prog.Compile(), prog.CompileError);
		return prog;
	}

	[TestMethod]
	public void StockDefinition_ReloadsEditableSourceProfileScopeAndLifetime()
	{
		var f = new MagicCastingFixture();
		var water = Mock.Of<ILiquid>(x => x.Id == 51 && x.Name == "Fresh water");
		var salt = Mock.Of<ILiquid>(x => x.Id == 52 && x.Name == "Salt water");
		f.World.SetupGet(x => x.Liquids).Returns(MagicCastingFixture.Collection(() => new[] { water, salt }));
		f.Expressions.RemoveAll(x => x.Id == 2);
		f.Expressions.Add(new TraitExpression(new MudSharp.Models.TraitExpression { Id = 2, Name = "Source placeholder", Expression = "0" }, f.World.Object));
		var model = Snapshot(f.Spell);
		model.AppliedEffectsAreExclusive = true;
		model.Definition = ArmageddonWaterBreathingStock.Definition(10, 1, 1, [51, 52]).ToString();
		var spell = new MagicSpell(model, f.World.Object);
		Assert.AreEqual(ArmageddonWaterBreathingStock.Key, spell.StockIdentity);
		Assert.IsNotNull(spell.GradeProfile?.Efficiency);
		Assert.IsTrue(spell.GradeProfile.Practice!.Enabled);
		Assert.IsFalse(spell.ScrollInscriptionAllowed);
		Assert.IsInstanceOfType(spell.SpellEffects.Single(), typeof(SourceWaterBreathingEffect));
		Assert.IsInstanceOfType(spell.SpellEffects.Single(), typeof(IMagicSpellEffectOperation));
		Assert.IsNull(spell.LifetimeConfigurationError, spell.LifetimeConfigurationError);
		var lifetime = ((IMagicSpellEffectLifetimePolicy)spell.SpellEffects.Single()).LifetimePolicy;
		Assert.IsNotNull(lifetime);
		Assert.AreEqual(ArmageddonWaterBreathingStock.LifetimeGroup, lifetime!.Group);
		Assert.IsTrue(spell.BuildingCommand(f.Actor.Object, new StringStack("effect 1 water remove 52")));
		Assert.IsTrue(spell.BuildingCommand(f.Actor.Object, new StringStack("grades practice difficulty easy")));
		var clone = spell.SpellEffects.Single().Clone();
		Assert.IsTrue(XNode.DeepEquals(spell.SpellEffects.Single().SaveToXml(), clone.SaveToXml()));
		var reload = new MagicSpell(Snapshot(spell), f.World.Object);
		Assert.AreEqual(spell.StockIdentity, reload.StockIdentity);
		Assert.AreEqual(Difficulty.Easy, reload.GradeProfile!.Practice!.Difficulty);
		Assert.IsTrue(XNode.DeepEquals(spell.SpellEffects.Single().SaveToXml(), reload.SpellEffects.Single().SaveToXml()));
		Assert.AreEqual(water.Id, (long)reload.SpellEffects.Single().SaveToXml().Element("WaterScope")!.Elements().Single().Attribute("id")!);
		Assert.AreEqual(lifetime, ((IMagicSpellEffectLifetimePolicy)reload.SpellEffects.Single()).LifetimePolicy);
	}

	[TestMethod, DataRow("empty"), DataRow("duplicate"), DataRow("unavailable"), DataRow("replacement")]
	public void StockConstruction_InvalidExplicitMappingsRefuseBeforeDatabaseWrites(string scenario)
	{
		var f = new MagicCastingFixture();
		var water = Mock.Of<ILiquid>(x => x.Id == 51);
		f.World.SetupGet(x => x.Liquids).Returns(MagicCastingFixture.Collection(() => new[] { water }));
		ILiquid[] selected = scenario switch
		{
			"empty" => [], "duplicate" => [water, water], "unavailable" => [Mock.Of<ILiquid>(x => x.Id == 52)],
			_ => [Mock.Of<ILiquid>(x => x.Id == 51)]
		};
		Assert.ThrowsExactly<InvalidOperationException>(() => ArmageddonWaterBreathingStock.Create(f.World.Object,
			f.School, f.Traits[0], f.Resources[0], selected));
		Assert.AreEqual(1, f.Spells.Count);
		Assert.AreEqual(0, f.Store.Writes);
	}

	private static MudSharp.Models.MagicSpell Snapshot(MagicSpell spell) =>
		(MudSharp.Models.MagicSpell)typeof(MagicSpell).GetMethod("SnapshotModel", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(spell, [])!;
}
