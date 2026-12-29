#nullable enable

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;

namespace MudSharp_Unit_Tests;

[TestClass]
public class OssuaryTests
{
	[TestMethod]
	public void OccupiedShelves_RestoreExactBones_RejectTransfersAndDestruction_AndCopyEmpty()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var bones = Mock.Of<IGameItem>(x => x.Id == 31 && x.Gameworld == world.Object);
		world.Setup(x => x.TryGetItem(31, true)).Returns(bones);
		var definition = new GameItemComponentManager().GetProto(new MudSharp.Models.GameItemComponentProto
		{
			Id = 45, Type = "Ossuary", Name = "Ossuary", Definition = "<Definition/>",
			EditableItem = new() { RevisionStatus = 2 }
		}, world.Object)!;
		var component = new Mock<IGameItemComponentProto>();
		component.Setup(x => x.CreateNew(It.IsAny<IGameItem>(), It.IsAny<ICharacter>(), It.IsAny<bool>()))
			.Returns((IGameItem parent, ICharacter _, bool _) => definition.LoadComponent(
				new MudSharp.Models.GameItemComponent { Id = 48, Definition = "<Definition><Contained>31</Contained></Definition>" },
				parent));
		var proto = new Mock<IGameItemProto> { DefaultValue = DefaultValue.Mock };
		proto.SetupGet(x => x.Id).Returns(12);
		proto.SetupGet(x => x.Name).Returns("shelves");
		proto.SetupGet(x => x.Gameworld).Returns(world.Object);
		proto.SetupGet(x => x.Components).Returns([component.Object]);
		world.Setup(x => x.ItemProtos.Get(12, It.IsAny<int>())).Returns(proto.Object);
		var rack = new GameItem(proto.Object);
		var shelves = rack.GetItemType<OssuaryGameItemComponent>()!;
		Assert.AreSame(bones, shelves.Contents.Single());
		Mock.Get(bones).Verify(x => x.LoadTimeSetContainedIn(rack), Times.Once);
		Assert.IsTrue(rack.IsInProtectedCustody);
		Assert.IsFalse(shelves.CanPut(bones));
		Assert.IsFalse(shelves.CanTake(Mock.Of<ICharacter>(), bones, 0));
		Assert.IsFalse(shelves.Take(bones));
		Assert.IsEmpty(((IContainer)shelves.Copy(rack, true)).Contents);
		Assert.ThrowsExactly<InvalidOperationException>(() => shelves.HandleDieOrMorph(rack, Mock.Of<IRoom>()));
		Assert.ThrowsExactly<InvalidOperationException>(shelves.Delete);
		rack.Delete();
		Assert.AreSame(rack, rack.Die());
		Assert.IsFalse(rack.Deleted || rack.Destroyed);
		Assert.AreSame(bones, shelves.Contents.Single());
		Mock.Get(bones).Verify(x => x.Delete(), Times.Never);
	}
}
