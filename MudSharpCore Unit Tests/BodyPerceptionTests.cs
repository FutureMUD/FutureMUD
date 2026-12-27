#nullable enable

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Implementations;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.CharacterCreation;
using MudSharp.Construction;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Law;

namespace MudSharp_Unit_Tests;

[TestClass]
public class BodyPerceptionTests
{
	[TestMethod]
	[DataRow("dog", "Quadruped Base")]
	[DataRow("pigeon", "Avian")]
	public void LookText_UnequippedAnimal_OmitsEmptyInventory(string species, string family)
	{
		var (observer, target, _) = LookTarget(species, family);

		var look = observer.LookText(target, fromLookCommand: true);

		StringAssert.Contains(look, $"A {species}.");
		Assert.IsFalse(look.Contains("completely naked", StringComparison.Ordinal));
		Assert.IsFalse(look.Contains("too dark", StringComparison.Ordinal));
	}

	[TestMethod]
	public void LookText_UnequippedHuman_KeepsEmptyDescription()
	{
		var (observer, target, _) = LookTarget("woman", "Humanoid");

		var look = observer.LookText(target, fromLookCommand: true);

		StringAssert.Contains(look, "She is completely naked, and is not holding or wielding anything.");
	}

	[TestMethod]
	[DataRow(true, true)]
	[DataRow(false, true)]
	[DataRow(true, false)]
	public void LookText_AnimalWithCollar_RespectsItemVisibility(bool canSee, bool displayWhenWorn)
	{
		var (observer, target, viewer) = LookTarget("dog", "Quadruped Base");
		Wear(target, viewer, "<around the neck> ", "a studded leather collar", canSee, displayWhenWorn);

		var look = observer.LookText(target, fromLookCommand: true);

		Assert.IsFalse(look.Contains("completely naked", StringComparison.Ordinal));
		Assert.AreEqual(canSee && displayWhenWorn, look.Contains("a studded leather collar", StringComparison.Ordinal));
	}

	[TestMethod]
	public void LookText_EquippedHorse_ShowsSaddleAndBridleWithWearLocations()
	{
		var (observer, target, viewer) = LookTarget("horse", "Ungulate");
		Wear(target, viewer, "<on the back> ", "a leather saddle");
		Wear(target, viewer, "<on the head> ", "a rawhide bridle");

		var look = observer.LookText(target, fromLookCommand: true);

		StringAssert.Contains(look, "<on the back> a leather saddle");
		StringAssert.Contains(look, "<on the head> a rawhide bridle");
		Assert.IsFalse(look.Contains("completely naked", StringComparison.Ordinal));
	}

	private static void Wear(ICharacter target, Mock<ICharacter> viewer, string position, string description,
		bool canSee = true, bool displayWhenWorn = true)
	{
		var item = new Mock<IGameItem>();
		item.Setup(x => x.IsItemType<IWearable>()).Returns(true);
		item.Setup(x => x.GetItemType<IWearable>())
			.Returns(Mock.Of<IWearable>(x => x.DisplayInventoryWhenWorn == displayWhenWorn));
		item.Setup(x => x.GetItemType<IHoldable>())
			.Returns(Mock.Of<IHoldable>(x => x.CurrentInventoryDescription == position));
		item.Setup(x => x.HowSeen(viewer.Object, false, DescriptionType.Short, true, PerceiveIgnoreFlags.None))
			.Returns(description);
		viewer.Setup(x => x.CanSee(item.Object, PerceiveIgnoreFlags.None)).Returns(canSee);
		var body = Mock.Get(target.Body);
		var worn = target.Body.WornItems.Append(item.Object).ToArray();
		body.SetupGet(x => x.WornItems).Returns(worn);
		body.SetupGet(x => x.OrderedWornItems).Returns(worn);
		body.Setup(x => x.CoverInformation(item.Object))
			.Returns(new[] { Tuple.Create(WearableItemCoverStatus.Uncovered, item.Object) });
	}

	private static (Body Observer, ICharacter Target, Mock<ICharacter> Viewer) LookTarget(string species, string familyName)
	{
		var family = Mock.Of<IBodyPrototype>(x => x.Id == 1 && x.Name == familyName);
		var prototype = new Mock<IBodyPrototype>();
		prototype.SetupGet(x => x.Name).Returns(species);
		prototype.Setup(x => x.CountsAs(family)).Returns(true);
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		world.SetupGet(x => x.BodyPrototypes).Returns(new All<IBodyPrototype> { family });
		world.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority>());
		var viewer = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		viewer.SetupGet(x => x.Gameworld).Returns(world.Object);
		viewer.SetupGet(x => x.InnerLineFormatLength).Returns(100);
		viewer.SetupGet(x => x.Dubs).Returns(Array.Empty<IDub>());
		viewer.Setup(x => x.IsAdministrator(PermissionLevel.JuniorAdmin)).Returns(true);
		var template = new Mock<ICharacterTemplate> { DefaultValue = DefaultValue.Mock };
		var observer = new Body(world.Object, viewer.Object, template.Object, deferInitialisation: true);
		var body = new Mock<IBody>();
		body.Setup(x => x.ApparentGender(viewer.Object)).Returns(Gendering.Get(Gender.Female));
		var target = new Mock<ICharacter>();
		target.SetupGet(x => x.Gameworld).Returns(world.Object);
		target.SetupGet(x => x.Race).Returns(Mock.Of<IRace>(x => x.BaseBody == prototype.Object));
		target.SetupGet(x => x.Body).Returns(body.Object);
		target.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		target.Setup(x => x.ApparentGender(viewer.Object)).Returns(Gendering.Get(Gender.Female));
		target.Setup(x => x.HowSeen(viewer.Object, true, DescriptionType.Full, true, PerceiveIgnoreFlags.None))
			.Returns($"A {species}.");
		target.Setup(x => x.HowSeen(viewer.Object, true, DescriptionType.Short, true, PerceiveIgnoreFlags.IgnoreSelf))
			.Returns($"The {species}");
		return (observer, target.Object, viewer);
	}
}
