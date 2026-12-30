#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Magic;
using MudSharp.Magic.Powers;
using MudSharp.Models;

namespace DatabaseSeeder_Unit_Tests;

[TestClass]
public class PsionicCombatSeederTests
{
	private static MagicCapability Capability(FuturemudDatabaseContext context, string school)
	{
		var id = context.MagicSchools.Single(x => x.Name == school).Id;
		return context.MagicCapabilities.Single(x => x.MagicSchoolId == id);
	}

	private static FuturemudDatabaseContext Context()
	{
		var context = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false))
			.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning)).Options);
		context.TraitDefinitions.Add(new TraitDefinition { Name = "Example Skill", Type = 0, DecoratorId = 1, ImproverId = 1 });
		context.Races.Add(new Race { Name = "Human" });
		context.SaveChanges();
		return context;
	}

	[TestMethod]
	[TestCategory("Integration")]
	public void Install_AdvancedSuiteCoversAllMechanics_WithoutBasicAccess()
	{
		using var context = Context(); new PsionicsSeeder().SeedData(context, new Dictionary<string, string> { ["install-psionics"] = "yes" });
		var advanced = XElement.Parse(Capability(context, "Advanced Psionics").Definition);
		var basic = XElement.Parse(Capability(context, "Basic Psionics").Definition);
		foreach (var stock in PsionicStockContent.CombatPowers)
		{
			var power = context.MagicPowers.Single(x => x.Name == stock.Name);
			var xml = XElement.Parse(power.Definition);
			Assert.AreEqual(stock.Defense.HasValue ? "magicdefense" : "magicattack", power.PowerModel);
			var entry = advanced
				.Elements("Power").Single(x => (long?)x.Attribute("power") == power.Id);
			Assert.AreEqual(stock.Band, (int)entry.Attribute("minvalue")!);
			Assert.IsFalse(basic
				.Elements("Power").Any(x => (long?)x.Attribute("power") == power.Id));
			if (!stock.Defense.HasValue) Assert.IsNotNull(context.WeaponAttacks.Find((long)xml.Element("WeaponAttack")!));
			Assert.IsTrue(stock.Cost > 0 && stock.Cost <= PsionicStockContent.FocusCap);
		}
		CollectionAssert.AreEquivalent(Enum.GetValues<MagicAttackEffectType>(), PsionicStockContent.CombatPowers.Where(x => x.Rider.HasValue).Select(x => x.Rider!.Value).ToArray());
		CollectionAssert.AreEquivalent(Enum.GetValues<MagicDefenseMode>(), PsionicStockContent.CombatPowers.Where(x => x.Defense.HasValue).Select(x => x.Defense!.Value).ToArray());
		Assert.IsFalse(context.CharacterTraits.Any());
		Assert.IsFalse(context.PerceiverMerits.Any());
		Assert.IsTrue(context.MagicPowers.Any(x => x.PowerModel == "psychicbolt"));
	}

	[TestMethod]
	[TestCategory("Integration")]
	public void Rerun_PreservesEditedPowerAttackAndUnlock_AndAddsMissingCombatPower()
	{
		using var context = Context(); var seeder = new PsionicsSeeder(); var answers = new Dictionary<string, string> { ["install-psionics"] = "yes" };
		seeder.SeedData(context, answers);
		var power = context.MagicPowers.Single(x => x.Name == "Force Lance");
		var definition = XElement.Parse(power.Definition); definition.SetElementValue("RangeInRooms", 7); power.Definition = definition.ToString();
		var attack = context.WeaponAttacks.Find((long)definition.Element("WeaponAttack")!)!; attack.BaseDelay = 17;
		var capability = Capability(context, "Advanced Psionics");
		var cap = XElement.Parse(capability.Definition); cap.Elements("Power").Single(x => (long?)x.Attribute("power") == power.Id).SetAttributeValue("minvalue", 73);
		var removed = context.MagicPowers.Single(x => x.Name == "Kinetic Parry");
		cap.Elements("Power").Single(x => (long?)x.Attribute("power") == removed.Id).Remove(); capability.Definition = cap.ToString();
		context.MagicPowers.Remove(removed); context.SaveChanges();
		var retained = context.MagicPowers.Select(x => x.Id).ToArray(); seeder.SeedData(context, answers); seeder.SeedData(context, answers);
		CollectionAssert.AreEquivalent(retained, context.MagicPowers.Where(x => x.Name != removed.Name).Select(x => x.Id).ToArray());
		Assert.IsNotNull(context.WeaponAttacks.Find(attack.Id));
		Assert.AreEqual("7", XElement.Parse(power.Definition).Element("RangeInRooms")!.Value); Assert.AreEqual(17, attack.BaseDelay);
		Assert.AreEqual("73", XElement.Parse(capability.Definition).Elements("Power").Single(x => (long?)x.Attribute("power") == power.Id).Attribute("minvalue")!.Value);
		var newPower = context.MagicPowers.Single(x => x.Name == removed.Name);
		Assert.AreEqual(1, XElement.Parse(capability.Definition).Elements("Power").Count(x => (long?)x.Attribute("power") == newPower.Id));
	}

	[TestMethod]
	[TestCategory("Integration")]
	public void Rerun_ConflictingPowerTypeIsReportedRatherThanOverwritten()
	{
		using var context = Context(); var seeder = new PsionicsSeeder(); var answers = new Dictionary<string, string> { ["install-psionics"] = "yes" };
		seeder.SeedData(context, answers);
		var power = context.MagicPowers.Single(x => x.Name == "Kinetic Barrier"); power.PowerModel = "mindbarrier"; context.SaveChanges();
		Assert.ThrowsExactly<InvalidOperationException>(() => seeder.SeedData(context, answers)); Assert.AreEqual("mindbarrier", power.PowerModel);
	}

	[TestMethod]
	[TestCategory("Integration")]
	public void Rerun_RepairsLegacyPresentationAndPreservesRenamedCombatPower()
	{
		using var context = Context();
		var seeder = new PsionicsSeeder();
		var answers = new Dictionary<string, string> { ["install-psionics"] = "yes" };
		seeder.SeedData(context, answers);
		var power = context.MagicPowers.Single(x => x.Name == "Force Lance");
		var originalHelp = power.ShowHelp;
		var id = power.Id;
		var identities = context.MagicPowers.Select(x => x.Id).OrderBy(x => x).ToArray();
		power.Name = "Advanced Psionics: Force Lance";
		power.ShowHelp = "Use forcelance <visible target> to queue Force Lance. Automatic use follows the psychic combat channel.";
		var definition = XElement.Parse(power.Definition);
		definition.Element("SeededIdentity")!.Remove();
		power.Definition = definition.ToString();
		context.SaveChanges();
		seeder.SeedData(context, answers);
		Assert.AreEqual(PsionicStockContent.CombatPowers.Single(x => x.Verb == "forcelance").Name, power.Name);
		Assert.AreEqual(originalHelp, power.ShowHelp);
		power.Name = "Custom Lance";
		power.ShowHelp = "Custom instructions";
		context.SaveChanges();
		seeder.SeedData(context, answers);
		CollectionAssert.AreEqual(identities, context.MagicPowers.Select(x => x.Id).OrderBy(x => x).ToArray());
		Assert.AreEqual(id, power.Id);
		Assert.AreEqual("Custom Lance", power.Name);
		Assert.AreEqual("Custom instructions", power.ShowHelp);
	}
}
