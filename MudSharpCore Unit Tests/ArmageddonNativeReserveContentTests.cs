#nullable enable

using System;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Magic;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ArmageddonNativeReserveContentTests
{
	[TestMethod]
	public void Contributions_LockedMinimumsExactModesAndTypedReserve_ExcludeCasterCreditOrAlternateVariants()
	{
		var all = ArmageddonNativeReserveSpellContent.Create(new(1234));
		Assert.IsNotEmpty(all);
		Assert.IsTrue(all.Any(x => x.Content.Key == ArmageddonNativeReserveSpellContent.EmptyAuraKey));
		Assert.IsTrue(all.Any(x => x.Content.Key == ArmageddonNativeReserveSpellContent.SecondBreathKey));
		foreach (var entry in all)
		{
			Assert.IsTrue(entry.Content.MinimumEnergy > 0);
			Assert.IsFalse(string.IsNullOrWhiteSpace(entry.NativeCapabilityKey));
			var xml = entry.Content.BuildDefinition(10, 11, 0);
			Assert.AreEqual("character", xml.Element("Trigger")!.Attribute("type")!.Value);
			Assert.AreEqual(0, xml.Element("CasterEffects")!.Elements().Count());
			Assert.IsNull(xml.Element("Area")); Assert.IsNull(xml.Element("Quiet"));
			var effect = xml.Element("Effects")!.Elements().Single();
			var formula = new ExpressionEngine.Expression(effect.Element("Formula")!.Value);
			foreach (var grade in new[] { 1, 7 })
			{
				Assert.IsTrue(formula.TryEvaluateDoubleWith(new System.Collections.Generic.Dictionary<string, object>
					{ ["grade"] = grade }, out var amount, out var error), error);
				Assert.AreEqual(ArmageddonNativeReserveSpellContent.AmountForGrade(grade), Math.Abs(amount));
				Assert.AreEqual(entry.Content.Key == ArmageddonNativeReserveSpellContent.SecondBreathKey, amount > 0);
			}
			if (entry.Content.Key == ArmageddonNativeReserveSpellContent.EmptyAuraKey)
			{
				Assert.AreEqual("1234", effect.Element("Resource")!.Value);
				Assert.AreEqual(true, (bool)effect.Element("ExactResourceDepletion")!);
			}
			else
			{
				Assert.AreEqual(true, (bool)effect.Element("DirectStaminaAdjustment")!);
			}
		}
	}
	[TestMethod]
	[DataRow(1)]
	[DataRow(7)]
	public void ExternalGrade_Boundaries_ProduceFiniteApprovedBudgets(int grade)
	{
		var amount = ArmageddonNativeReserveSpellContent.AmountForGrade(grade);
		Assert.IsTrue(double.IsFinite(amount) && amount > 0);
		var adjacent = ArmageddonNativeReserveSpellContent.AmountForGrade(grade == 1 ? 2 : 6);
		Assert.IsTrue(grade == 1 ? amount < adjacent : amount > adjacent);
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(8)]
	[DataRow(int.MaxValue)]
	public void ExternalGrade_InvalidIndices_RejectInsteadOfInventingPower(int grade) =>
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ArmageddonNativeReserveSpellContent.AmountForGrade(grade));
	[TestMethod]
	public void NativeBindings_MissingOrUnresolvedIds_RejectBeforeProducingDefinitions()
	{
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ArmageddonNativeReserveSpellContent.Create(new(0)));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ArmageddonNativeReserveSpellContent.EmptyAura(-1));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ArmageddonNativeReserveSpellContent.SecondBreath().Content.BuildDefinition(0, 11, 0));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ArmageddonNativeReserveSpellContent.StealBreath().Content.BuildDefinition(10, 0, 0));
	}
}
