#nullable enable

using System;
using DatabaseSeeder.Seeders;
using ExpressionEngine;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Health;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SeederSeverFormulaTests
{
	[TestMethod]
	public void SeverFormula_RejectsIneligibleTypesEvenAboveTheCertainThreshold()
	{
		var expression = new Expression(SeederBodyUtilities.SeverFormula(5, 15, 20));
		foreach (var type in Enum.GetValues<DamageType>())
		{
			var eligible = type is DamageType.Slashing or DamageType.Chopping or DamageType.Bite or DamageType.Claw
				or DamageType.Shearing or DamageType.Shrapnel or DamageType.Shockwave;
			Assert.AreEqual(eligible, type.CanSever(), $"Threshold check for {type}");
			Assert.AreEqual(eligible ? 1.0 : 0.0, Evaluate(expression, 1000, type), $"Formula for {type}");
		}
	}

	[TestMethod]
	public void SeverFormula_RestrictsTheRandomBranchAndPreservesItsDamageCurve()
	{
		var expression = new Expression(SeederBodyUtilities.SeverFormula(5, 15, 20));
		Assert.AreEqual(0.0, Evaluate(expression, 4, DamageType.Slashing));
		Assert.AreEqual(0.0, Evaluate(expression, 5, DamageType.Slashing));
		// At ten damage even the highest possible roll succeeds on a severable hit.
		Assert.AreEqual(1.0, Evaluate(expression, 10, DamageType.Slashing));
		Assert.AreEqual(0.0, Evaluate(expression, 10, DamageType.Crushing));
		Assert.AreEqual(0.0, Evaluate(expression, 15, DamageType.Crushing));
	}

	private static double Evaluate(IExpression expression, double damage, DamageType type) =>
		expression.EvaluateDoubleWith(("damage", damage), ("damagetype", (int)type));
}
