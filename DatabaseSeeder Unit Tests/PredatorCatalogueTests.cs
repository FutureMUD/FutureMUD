#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Combat;
using MudSharp.Database;
using MudSharp.Models;
using WeaponAttack = MudSharp.Models.WeaponAttack;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PredatorCatalogueTests
{
	[TestMethod]
	[DataRow("Giant Spider", "Beast Skirmisher", true)]
	[DataRow("Giant Spider", "My Custom Spider", false)]
	[DataRow("Leopard", "Beast Skirmisher", true)]
	[DataRow("Leopard", "My Custom Cat", false)]
	[DataRow("Panther", "Beast Skirmisher", true)]
	[DataRow("Panther", "My Custom Cat", false)]
	[DataRow("Eagle", "Beast Dropper", false)]
	[DataRow("Eagle", "My Custom Bird", false)]
	[DataRow("Crocodile", "Beast Drowner", false)]
	[DataRow("Crocodile", "My Custom Reptile", false)]
	[DataRow("Yacumama", "Beast Clincher", true)]
	[DataRow("Yacumama", "My Custom Serpent", false)]
	public void PredatorDefaults_FreshContext_RepairLegacyApproachAndPreserveCustomSetting(string raceName, string original, bool repair)
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options;
		using (var context = new FuturemudDatabaseContext(options))
		{
			context.FutureProgs.AddRange(new FutureProg { Id = 1, FunctionName = "AlwaysTrue" },
				new FutureProg { Id = 2, FunctionName = "IsHumanoid" });
			var race = new Race { Id = 1, Name = raceName, DefaultCombatSetting = new CharacterCombatSetting { Id = 5, Name = original } };
			var fang = new BodypartProto { Id = 1, Name = "rfang" };
			var bite = new WeaponAttack { Id = 1, Name = "Spider Bite", MoveType = (int)BuiltInCombatMoveType.NaturalWeaponAttack };
			context.Races.Add(race);
			context.RacesWeaponAttacks.Add(new RacesWeaponAttacks { Race = race, Bodypart = fang, WeaponAttack = bite });
			context.SaveChanges();
		}
		using var loaded = new FuturemudDatabaseContext(options);
		PredatorCombatSeederHelper.Ensure(loaded);
		var selected = loaded.Races.Single().DefaultCombatSetting;
		Assert.IsNotNull(selected);
		if (repair)
		{
			Assert.AreNotEqual(original, selected.Name);
			Assert.IsTrue(loaded.CharacterCombatSettings.Any(x => x.Id == selected.Id));
			var race = loaded.Races.Single();
			race.DefaultCombatSetting = null;
			loaded.SaveChanges();
			PredatorCombatSeederHelper.Ensure(loaded);
			Assert.AreEqual(selected.Id, race.DefaultCombatSetting.Id, "Repair must converge on the fresh-install strategy.");
		}
		else
		{
			Assert.AreEqual(original, selected.Name);
		}
		var fallbackIds = loaded.CombatMessages.Where(x => x.Priority == -100).OrderBy(x => x.Type).Select(x => x.Id).ToArray();
		Assert.IsTrue(fallbackIds.Length > 0);
		Assert.AreEqual(fallbackIds.Length, fallbackIds.Distinct().Count());
		PredatorCombatSeederHelper.Ensure(loaded);
		CollectionAssert.AreEqual(fallbackIds, loaded.CombatMessages.Where(x => x.Priority == -100).OrderBy(x => x.Type).Select(x => x.Id).ToArray());
		Assert.IsTrue(loaded.CombatMessages.Where(x => x.Priority == -100).All(x => x.Chance == 1 && !string.IsNullOrEmpty(x.FailureMessage)));
	}

	[TestMethod]
	[DataRow("Breathable Atmosphere")]
	[DataRow("breathable atmosphere")]
	public void StockAnimalBreathing_UsesCanonicalAirAndPreservesAuthoredTolerances(string airName)
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options;
		using var context = new FuturemudDatabaseContext(options);
		var wrong = new Gas { Id = 1, Name = "Hydrogen" };
		var air = new Gas { Id = 9, Name = airName };
		var viper = new Race { Id = 1, Name = "Viper", BreathingModel = "simple" };
		var custom = new Race { Id = 2, Name = "Custom Snake", BreathingModel = "simple" };
		context.Gases.AddRange(wrong, air); context.Races.AddRange(viper, custom);
		context.RacesBreathableGases.Add(new RacesBreathableGases { Race = viper, RaceId = 1, Gas = wrong, GasId = 1, Multiplier = .5 });
		context.SaveChanges();
		AnimalSeeder.EnsureStockAirBreathing(context);
		AnimalSeeder.EnsureStockAirBreathing(context);
		Assert.AreEqual(1, context.RacesBreathableGases.Count(x => x.RaceId == 1 && x.GasId == 9));
		Assert.AreEqual(.5, context.RacesBreathableGases.Single(x => x.GasId == 1).Multiplier);
		Assert.IsFalse(context.RacesBreathableGases.Any(x => x.RaceId == 2));
	}

	[TestMethod]
	[DataRow("Viper", false)]
	[DataRow("Cobra", false)]
	[DataRow("Rattlesnake", false)]
	[DataRow("Viper", true)]
	[DataRow("Cobra", true)]
	[DataRow("Rattlesnake", true)]
	public void SerpentVenom_Rerun_AddsProneMeleeAndClinchWithoutChangingSource(string raceName, bool clinchOnly)
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options;
		using var context = new FuturemudDatabaseContext(options);
		var race = new Race { Id = 1, Name = raceName };
		var fang = new BodypartProto { Id = 1, Name = "rfang", BodypartShapeId = 3 };
		var venom = new WeaponAttack { Id = 1, Name = raceName + " Bite", MoveType = (int)(clinchOnly ? BuiltInCombatMoveType.EnvenomingAttackClinch : BuiltInCombatMoveType.EnvenomingAttack),
			RequiredPositionStateIds = "1 16 17 18", BodypartShapeId = 3, AdditionalInfo = "<Data><Liquid>42</Liquid></Data>" };
		context.Races.Add(race); context.BodypartProtos.Add(fang); context.WeaponAttacks.Add(venom);
		context.RacesWeaponAttacks.Add(new RacesWeaponAttacks { Race = race, RaceId = 1, Bodypart = fang, BodypartId = 1, WeaponAttack = venom, WeaponAttackId = 1 });
		context.SaveChanges();
		PredatorCombatSeederHelper.Ensure(context);
		var ids = context.WeaponAttacks.OrderBy(x => x.Id).Select(x => x.Id).ToArray();
		PredatorCombatSeederHelper.Ensure(context);
		CollectionAssert.AreEqual(ids, context.WeaponAttacks.OrderBy(x => x.Id).Select(x => x.Id).ToArray());
		var clones = context.WeaponAttacks.Where(x => x.Name.StartsWith("Wildlife - Serpent")).ToList();
		CollectionAssert.AreEquivalent(new[] { (int)BuiltInCombatMoveType.EnvenomingAttack, (int)BuiltInCombatMoveType.EnvenomingAttackClinch }, clones.Select(x => x.MoveType).ToArray());
		Assert.IsTrue(clones.All(x => x.RequiredPositionStateIds.Split(' ').Contains("6") && x.AdditionalInfo == venom.AdditionalInfo));
		Assert.AreEqual("1 16 17 18", venom.RequiredPositionStateIds);
		CollectionAssert.AreEquivalent(clones.Select(x => x.Id).Append(venom.Id).ToArray(),
			context.RacesWeaponAttacks.Where(x => x.BodypartId == fang.Id).Select(x => x.WeaponAttackId).ToArray());
	}

	[TestMethod]
	[DataRow("Beast Dropper", CombatStrategyMode.Dropper)]
	[DataRow("Beast Drowner", CombatStrategyMode.Drowner)]
	public void PredatorStrategy_LegacyRangeRepair_PreservesDifferentAuthoredApproach(string name, CombatStrategyMode mode)
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options;
		using var context = new FuturemudDatabaseContext(options);
		var setting = new CharacterCombatSetting { Name = name, PreferredMeleeMode = (int)mode, PreferredRangedMode = (int)CombatStrategyMode.StandardRange };
		context.CharacterCombatSettings.Add(setting); context.SaveChanges();
		CombatStrategySeederHelper.EnsureCombatStrategy(context, name);
		Assert.AreEqual((int)mode, setting.PreferredRangedMode);
		setting.PreferredRangedMode = (int)CombatStrategyMode.FullAdvance; context.SaveChanges();
		CombatStrategySeederHelper.EnsureCombatStrategy(context, name);
		Assert.AreEqual((int)CombatStrategyMode.FullAdvance, setting.PreferredRangedMode);
	}

	[TestMethod]
	public void PredatorAttacks_Rerun_KeepsIdentitiesRepairsStockAndPreservesClones()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options;
		using var context = new FuturemudDatabaseContext(options);
		context.FutureProgs.AddRange(new FutureProg { Id = 1, FunctionName = "AlwaysTrue" },
			new FutureProg { Id = 2, FunctionName = "IsHumanoid" });
		var race = new Race { Id = 1, Name = "Leopard" };
		context.TraitExpressions.Add(new TraitExpression { Id = 5, Name = "Animal Claw Damage", Expression = "20" });
		var part = new BodypartProto { Id = 2, Name = "rclaw", BodypartShapeId = 3 };
		var attack = new WeaponAttack { Id = 4, Name = "Claw Swipe", MoveType = (int)BuiltInCombatMoveType.NaturalWeaponAttack,
			RequiredPositionStateIds = "1 16 17", Weighting = 100, DamageExpressionId = 5, PainExpressionId = 5, StunExpressionId = 5, BodypartShapeId = 3 };
		context.Races.Add(race); context.BodypartProtos.Add(part); context.WeaponAttacks.Add(attack);
		context.RacesWeaponAttacks.Add(new RacesWeaponAttacks { Race = race, RaceId = 1, Bodypart = part, BodypartId = 2, WeaponAttack = attack, WeaponAttackId = 4, Quality = 3 });
		context.SaveChanges();
		PredatorCombatSeederHelper.Ensure(context);
		var originalIds = context.WeaponAttacks.OrderBy(x => x.Name).Select(x => x.Id).ToArray();
		var links = context.RacesWeaponAttacks.AsEnumerable()
			.Select(x => (x.RaceId, x.WeaponAttackId, x.BodypartId)).Order().ToArray();
		var climbing = PositionClimbing.Instance.Id.ToString();
		var ambush = context.WeaponAttacks.Single(x => x.MoveType == (int)BuiltInCombatMoveType.AmbushAttack);
		Assert.IsTrue(XElement.Parse(ambush.AdditionalInfo).Element("Seize")!.Value == "true");
		Assert.IsTrue(ambush.RequiredPositionStateIds.Split(' ').Contains(climbing));
		Assert.AreEqual("1 16 17", attack.RequiredPositionStateIds, "The source claw attack keeps its authored postures.");
		var control = context.WeaponAttacks.Where(x => x.MoveType == (int)BuiltInCombatMoveType.InitiateGrapple ||
			x.MoveType == (int)BuiltInCombatMoveType.ExtendGrapple || x.MoveType == (int)BuiltInCombatMoveType.ForcedMovementUnarmed)
			.ToList();
		Assert.IsNotEmpty(control);
		Assert.IsTrue(control.All(x => x.RequiredPositionStateIds.Split(' ').Contains(climbing)), "Control and carrying remain usable after tree extraction.");
		Assert.IsTrue(context.WeaponAttacks.Single(x => x.Name == "Wildlife - Climbing Claw Swipe").RequiredPositionStateIds.Split(' ').Contains(climbing));
		Assert.IsTrue(race.CanClimb);
		Assert.IsNotNull(race.DefaultCombatSetting);
		var stockCost = ambush.StaminaCost;
		ambush.StaminaCost = stockCost + 100;
		var custom = new WeaponAttack { Name = "My custom ambush", MoveType = (int)BuiltInCombatMoveType.AmbushAttack, StaminaCost = 17 };
		context.WeaponAttacks.Add(custom); context.SaveChanges();
		PredatorCombatSeederHelper.Ensure(context);
		CollectionAssert.AreEqual(originalIds, context.WeaponAttacks.Where(x => x.Id != custom.Id).OrderBy(x => x.Name).Select(x => x.Id).ToArray());
		CollectionAssert.AreEqual(links, context.RacesWeaponAttacks.AsEnumerable()
			.Select(x => (x.RaceId, x.WeaponAttackId, x.BodypartId)).Order().ToArray());
		Assert.AreEqual(stockCost, ambush.StaminaCost); Assert.AreEqual(17, custom.StaminaCost);
		Assert.AreEqual(1, context.CombatMessages.Count(x => x.Type == (int)BuiltInCombatMoveType.AmbushAttack));
	}

	[TestMethod]
	public void OrganicCorpses_RerunRepairsMissingStockMaterialsAndPreservesAuthoredMaps()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options;
		using var context = new FuturemudDatabaseContext(options);
		context.Materials.AddRange(new Material { Id = 11, Name = "flesh" }, new Material { Id = 12, Name = "bony flesh" }, new Material { Id = 13, Name = "bone" });
		var animal = new CorpseModel { Id = 1, Name = "Organic Animal Corpse", Type = "Standard", Definition = "<CorpseModel><EdiblePercentage>0.35</EdiblePercentage></CorpseModel>" };
		var human = new CorpseModel { Id = 2, Name = "Organic Human Corpse", Type = "Standard", Definition = "<CorpseModel><CorpseMaterials><CorpseMaterial state='0'>99</CorpseMaterial></CorpseMaterials></CorpseModel>" };
		var custom = new CorpseModel { Id = 3, Name = "Custom Corpse", Type = "Standard", Definition = "<CorpseModel />" };
		context.CorpseModels.AddRange(animal, human, custom); context.SaveChanges();
		var authored = human.Definition;
		var edible = XElement.Parse(animal.Definition).Element("EdiblePercentage")!.Value;
		OrganicCorpseMaterialSeederHelper.EnsureStockModels(context);
		var xml = XElement.Parse(animal.Definition);
		Assert.AreEqual(edible, xml.Element("EdiblePercentage")!.Value);
		Assert.AreEqual(context.Materials.Single(x => x.Name == "flesh").Id.ToString(), xml.Element("CorpseMaterials")!.Elements().Single(x => x.Attribute("state")!.Value == "0").Value);
		Assert.AreEqual(context.Materials.Single(x => x.Name == "bone").Id.ToString(), xml.Element("CorpseMaterials")!.Elements().Single(x => x.Attribute("state")!.Value == "5").Value);
		Assert.AreEqual(xml.Element("CorpseMaterials")!.Elements().Count(), xml.Element("CorpseMaterials")!.Elements().Select(x => x.Attribute("state")!.Value).Distinct().Count());
		var repaired = animal.Definition;
		OrganicCorpseMaterialSeederHelper.EnsureStockModels(context);
		Assert.AreEqual(repaired, animal.Definition); Assert.AreEqual(authored, human.Definition);
		Assert.AreEqual("<CorpseModel />", custom.Definition);
	}
}
