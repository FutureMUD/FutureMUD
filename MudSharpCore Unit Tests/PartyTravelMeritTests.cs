#nullable enable

using System;
using System.Globalization;
using System.Linq;
using MudSharp.Character;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.RPG.Merits;
using MudSharp.RPG.Merits.CharacterMerits;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PartyTravelMeritTests
{
	private static PartyTravelMerit Load(params XAttribute[] attributes)
	{
		PartyTravelMerit.RegisterMeritInitialiser();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		world.SetupGet(x => x.FutureProgs).Returns(new All<MudSharp.FutureProg.IFutureProg>());
		var definition = new XElement("Merit", attributes,
			new XElement("DescriptionText", "@ guide|guides companions"),
			new XElement("ChargenBlurb", "Guide"));
		return (PartyTravelMerit)MeritFactory.LoadMerit(new MudSharp.Models.Merit
		{
			Id = 1, Name = "Guide", Type = "Party Travel", MeritScope = (int)MeritScope.Character,
			Definition = definition.ToString()
		}, world.Object);
	}

	[TestMethod]
	public void Load_MissingOrInvalidValues_AreNeutral()
	{
		var merit = Load(new XAttribute("walking", "0"), new XAttribute("climb", "NaN"),
			new XAttribute("footing", "51"), new XAttribute("warning", "1"));
		Assert.AreEqual(1.0, merit.WalkingMultiplier);
		Assert.AreEqual(0.0, merit.ClimbBonus);
		Assert.AreEqual(0.0, merit.FootingBonus);
		Assert.AreEqual(0.0, merit.WarningChance);
		var missing = Load();
		Assert.AreEqual(1.0, missing.WalkingMultiplier);
		Assert.AreEqual(0.0, missing.WarningChance);
	}

	[TestMethod]
	public void Builder_RejectsInvalidValuesAndPreservesSettingsThroughCloneAndReload()
	{
		using var db = new InMemoryDatabaseTestScope();
		PartyTravelMerit.RegisterMeritInitialiser();
		var world = new Mock<IFuturemud>();
		var yes = Mock.Of<IFutureProg>(x => x.Id == 1);
		var no = Mock.Of<IFutureProg>(x => x.Id == 2);
		var progs = new All<IFutureProg> { yes, no };
		world.SetupGet(x => x.FutureProgs).Returns(progs);
		world.SetupGet(x => x.AlwaysTrueProg).Returns(yes);
		world.SetupGet(x => x.AlwaysFalseProg).Returns(no);
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Account.Culture).Returns(CultureInfo.InvariantCulture);
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var merit = (PartyTravelMerit)MeritFactory.LoadMeritFromBuilder(world.Object, "Party Travel", "Guide")!;
		foreach (var input in new[] { "walking 85%", "climb 10", "footing 12", "warning 20%" })
			Assert.IsTrue(merit.BuildingCommand(actor.Object, new StringStack(input)), input);
		foreach (var input in new[] { "walking", "climb", "walking 0", "walking 101%", "climb NaN", "footing -1", "climb 51", "warning 100%", "warning Infinity" })
			Assert.IsFalse(merit.BuildingCommand(actor.Object, new StringStack(input)), input);
		merit.Save();
		db.Context.SaveChanges();
		var clone = (PartyTravelMerit)merit.Clone("Second guide");
		Assert.AreNotEqual(merit.Id, clone.Id);
		db.Context.ChangeTracker.Clear();
		var rows = db.Context.Merits.OrderBy(x => x.Id).ToList();
		Assert.AreEqual(2, rows.Count);
		foreach (var row in rows)
		{
			var loaded = (PartyTravelMerit)MeritFactory.LoadMerit(row, world.Object);
			Assert.AreEqual(0.85, loaded.WalkingMultiplier);
			Assert.AreEqual(10.0, loaded.ClimbBonus);
			Assert.AreEqual(12.0, loaded.FootingBonus);
			Assert.AreEqual(0.2, loaded.WarningChance);
		}
	}
}
