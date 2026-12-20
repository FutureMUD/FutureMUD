#nullable enable

using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
public class CustodyReleaseTests
{
	[TestMethod]
	[DataRow(true, false)]
	[DataRow(false, false)]
	[DataRow(true, true)]
	public void ReleaseCharacterToFreedom_MovesOnlyThePrisonersBundleBeforeCheckingReach(bool canCarry, bool sameRoom)
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		world.SetupGet(x => x.Rooms).Returns(new All<IRoom>());
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var storage = new Mock<IRoom>();
		var release = sameRoom ? storage : new Mock<IRoom>();
		var authority = new LegalAuthority(new MudSharp.Models.LegalAuthority { Id = 1, Name = "Court" }, world.Object)
		{
			PrisonReleaseLocation = release.Object,
			PrisonerBelongingsStorageLocation = storage.Object
		};
		var actor = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		actor.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		actor.SetupGet(x => x.Body).Returns(body.Object);
		var bundle = new Mock<IGameItem>();
		bundle.Setup(x => x.AffectedBy<PrisonerBelongings>(actor.Object)).Returns(true);
		var other = Mock.Of<IGameItem>();
		var store = new List<IGameItem> { other, bundle.Object };
		var floor = sameRoom ? store : new List<IGameItem>();
		storage.SetupGet(x => x.GameItems).Returns(store);
		storage.Setup(x => x.Extract(bundle.Object)).Callback(() => store.RemoveAll(x => ReferenceEquals(x, bundle.Object)));
		release.Setup(x => x.Insert(bundle.Object, true)).Callback(() => floor.Add(bundle.Object));
		body.Setup(x => x.CanGet(bundle.Object, 0, ItemCanGetIgnore.None))
			.Returns(() => canCarry && floor.Exists(x => ReferenceEquals(x, bundle.Object)));
		body.Setup(x => x.Get(bundle.Object, 0, null, true, ItemCanGetIgnore.None))
			.Callback(() => floor.RemoveAll(x => ReferenceEquals(x, bundle.Object)));

		authority.ReleaseCharacterToFreedom(actor.Object);

		CollectionAssert.AreEqual(new[] { other }, store);
		if (!sameRoom)
		{
			CollectionAssert.AreEqual(canCarry ? Array.Empty<IGameItem>() : new[] { bundle.Object }, floor);
		}

		storage.Verify(x => x.Extract(bundle.Object), sameRoom ? Times.Never() : Times.Once());
		release.Verify(x => x.Insert(bundle.Object, true), sameRoom ? Times.Never() : Times.Once());
		body.Verify(x => x.Get(bundle.Object, 0, null, true, ItemCanGetIgnore.None), canCarry ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow(false, false)]
	[DataRow(false, true)]
	[DataRow(true, true)]
	public void BailOut_AbsentOrAlreadyBailedDefendant_CannotPostAnotherDeposit(bool inCell, bool onBail)
	{
		var actor = new Mock<ICharacter>();
		var output = new Mock<IOutputHandler>();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		var authority = new Mock<ILegalAuthority>();
		var cell = Mock.Of<IRoom>();
		authority.SetupGet(x => x.RoomLocations).Returns([cell]);
		actor.SetupGet(x => x.Location).Returns(inCell ? cell : Mock.Of<IRoom>());
		actor.Setup(x => x.EffectsOfType<AwaitingSentencing>(It.IsAny<Predicate<AwaitingSentencing>>()))
			.Returns([new AwaitingSentencing(actor.Object, authority.Object, MudDateTime.Never)]);
		actor.Setup(x => x.AffectedBy<OnBail>(authority.Object)).Returns(onBail);

		typeof(CrimeModule).GetMethod("BailOut", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, [actor.Object, "bailout me"]);

		authority.Verify(x => x.KnownCrimesForIndividual(actor.Object), Times.Never());
		output.Verify(x => x.Send(It.Is<string>(s => s.Contains("on remand")), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once());
	}

	[TestMethod]
	public void Get_UnknownKeywordInReturnedBundle_ReportsMissingItemWithoutCallingBodyGet()
	{
		var actor = new Mock<ICharacter>();
		var output = new Mock<IOutputHandler>();
		var body = new Mock<IBody>();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		actor.SetupGet(x => x.Body).Returns(body.Object);
		var bundle = new Mock<IGameItem>();
		var contents = new Mock<IContainer>();
		contents.SetupGet(x => x.Contents).Returns(Array.Empty<IGameItem>());
		bundle.Setup(x => x.GetItemType<IContainer>()).Returns(contents.Object);
		actor.Setup(x => x.TargetItem("bundle")).Returns(bundle.Object);
		actor.Setup(x => x.CanManipulateItem(bundle.Object)).Returns((true, string.Empty));

		typeof(InventoryModule).GetMethod("Get", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, [actor.Object, "get all bundle"]);

		output.Verify(x => x.Send(It.Is<string>(s => s.Contains("do not see anything like that")), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once());
		body.VerifyNoOtherCalls();
	}
}
