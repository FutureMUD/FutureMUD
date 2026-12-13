#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.CharacterCreation;
using MudSharp.CharacterCreation.Roles;
using MudSharp.CharacterCreation.Screens;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Effects;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.Menus;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PendingRoleCurrencyTests
{
	[TestMethod]
	public void Approval_SnapshotsGrantsOncePerRoleAndCurrency_AndRestoresThemFromSavedXml()
	{
		using var database = new InMemoryDatabaseTestScope(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options);
		using var scope = new FMDB();
		database.Context.Characters.Add(new MudSharp.Models.Character { Id = 7 });
		database.Context.SaveChanges();
		var copper = Mock.Of<ICurrency>(c => c.Id == 1);
		var silver = Mock.Of<ICurrency>(c => c.Id == 2);
		var town = Mock.Of<IChargenRole>(r => r.Id == 91 && r.StartingCurrency == new Dictionary<ICurrency,decimal>());
		var guild = Mock.Of<IChargenRole>(r => r.Id == 92 && r.StartingCurrency == new Dictionary<ICurrency,decimal>());
		town.StartingCurrency.Add(copper, 20);
		guild.StartingCurrency.Add(copper, 10);
		guild.StartingCurrency.Add(silver, 5);
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		actor.SetupGet(x => x.Id).Returns(7);
		actor.SetupGet(x => x.Roles).Returns([town, guild, town]);
		IEffect? captured = null;
		actor.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(e => captured = e);
		actor.Setup(x => x.SaveEffects()).Returns(() => new XElement("Effects", captured!.SaveToXml([])));
		PendingRoleCurrency.RegisterAtApproval(actor.Object);
		database.Context.SaveChanges();
		town.StartingCurrency[copper] = 1000;
		database.Context.ChangeTracker.Clear();
		var xml = XElement.Parse(database.Context.Characters.Find(7L)!.EffectData);
		PendingRoleCurrency.InitialiseEffectType();
		var saved = Effect.LoadEffect(xml.Element("Effect"), actor.Object);
		var grants = saved.SaveToXml([]).Descendants("RoleCurrencyGrant").ToDictionary(x => (long)x.Attribute("currency")!, x => (decimal)x);
		Assert.AreEqual(30m, grants[1]);
		Assert.AreEqual(5m, grants[2]);
	}

	[TestMethod]
	public void FirstEntry_RunsSelectedCommencementBeforeGrantLookup_AndSkipsProgOnReturn()
	{
		using var database = new InMemoryDatabaseTestScope(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options);
		using var scope = new FMDB();
		database.Context.Characters.Add(new MudSharp.Models.Character { Id = 7 });
		database.Context.SaveChanges();
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		actor.SetupGet(x => x.Id).Returns(7);
		var role = Mock.Of<IChargenRole>();
		actor.SetupGet(x => x.Roles).Returns([role]);
		var calls = new List<string>();
		var prog = new Mock<IFutureProg>();
		prog.Setup(p => p.Execute(actor.Object)).Callback(() => calls.Add("outfit"));
		var picker = TestObjectFactory.CreateUninitialized<StartingLocationPickerScreenStoryboard>();
		typeof(StartingLocationPickerScreenStoryboard).GetField("<Locations>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(picker, new List<StartingLocation> { new() { Role = role, OnCommenceProg = prog.Object } });
		actor.SetupGet(x => x.Gameworld.ChargenStoryboard.StageScreenMap).Returns(new Dictionary<ChargenStage,IChargenScreenStoryboard>
			{ [ChargenStage.SelectStartingLocation] = picker });
		actor.Setup(a => a.EffectsOfType<PendingRoleCurrency>(null)).Returns(() => { calls.Add("allowance"); return []; });
		CharacterLoginMenu.CompleteFirstEntry(actor.Object);
		CharacterLoginMenu.CompleteFirstEntry(actor.Object);
		CollectionAssert.AreEqual(new[] { "outfit", "allowance", "allowance" }, calls);
	}
}
