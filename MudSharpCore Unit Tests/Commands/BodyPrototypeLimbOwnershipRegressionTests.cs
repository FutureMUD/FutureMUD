#nullable enable

using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Implementations;
using MudSharp.Body.PartProtos;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Models;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
[DoNotParallelize]
public class BodyPrototypeLimbOwnershipRegressionTests
{
	[TestMethod]
	public void UpstreamEditor_ReparentingRefreshesInferredMembershipAndPersistsOnlyTheEditedEdge()
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, bodies, parts, limbs) = World();
		var actor = CreateBody(database, world, bodies, "Body");
		var body = (BodyPrototype)bodies.Single();
		var rows = new[]
		{
			new BodypartProto { Id = 100, BodyId = body.Id, BodypartType = (int)BodypartTypeEnum.Wear, Name = "elbow", Description = "an elbow" },
			new BodypartProto { Id = 101, BodyId = body.Id, BodypartType = (int)BodypartTypeEnum.Wear, Name = "wrist", Description = "a wrist" },
			new BodypartProto { Id = 102, BodyId = body.Id, BodypartType = (int)BodypartTypeEnum.Wear, Name = "fingers", Description = "fingers" },
			new BodypartProto { Id = 103, BodyId = body.Id, BodypartType = (int)BodypartTypeEnum.Wear, Name = "shoulder", Description = "a shoulder" }
		};
		database.Context.BodypartProtos.AddRange(rows);
		database.Context.BodypartProtoBodypartProtoUpstream.AddRange(
			new BodypartProtoBodypartProtoUpstream { Child = 101, Parent = 100 },
			new BodypartProtoBodypartProtoUpstream { Child = 102, Parent = 101 });
		database.Context.SaveChanges();
		var prototypes = rows.Select(row => (ExternalBodypartProto)new DrapeableBodypartProto(row, world.Object)).ToArray();
		foreach (var part in prototypes)
		{
			part.SetBodyProto(body);
			parts.Add(part);
			body.UpdateBodypartRole(part, BodypartRole.Core);
		}
		prototypes[1].LinkUpstream(prototypes[0]);
		prototypes[2].LinkUpstream(prototypes[1]);
		var elbowLimb = body.CreateLimb("elbow limb", LimbType.Arm, prototypes[0], [prototypes[0]], [], 1, 1, out var error);
		Assert.IsNotNull(elbowLimb, error);
		Assert.IsTrue(body.PartsForLimb(elbowLimb).Contains(prototypes[1]));
		Assert.IsTrue(body.PartsForLimb(elbowLimb).Contains(prototypes[2]));

		Assert.IsTrue(prototypes[1].BuildingCommand(actor, new StringStack("upstream none")));
		Assert.IsFalse(body.PartsForLimb(elbowLimb).Contains(prototypes[1]));
		Assert.IsFalse(body.PartsForLimb(elbowLimb).Contains(prototypes[2]));

		Assert.IsTrue(prototypes[1].BuildingCommand(actor, new StringStack("upstream shoulder")));
		var shoulderLimb = body.CreateLimb("shoulder limb", LimbType.Arm, prototypes[3], [prototypes[3]], [], 1, 1, out error);
		Assert.IsNotNull(shoulderLimb, error);
		Assert.IsTrue(body.PartsForLimb(shoulderLimb).Contains(prototypes[1]));
		Assert.IsTrue(body.PartsForLimb(shoulderLimb).Contains(prototypes[2]));
		Assert.IsFalse(body.PartsForLimb(elbowLimb).Contains(prototypes[1]));

		var connections = database.Context.BodypartProtoBodypartProtoUpstream.OrderBy(x => x.Child).ToArray();
		Assert.AreEqual(2, connections.Length);
		Assert.AreEqual((101L, 103L), (connections[0].Child, connections[0].Parent));
		Assert.AreEqual((102L, 101L), (connections[1].Child, connections[1].Parent));
		database.Context.ChangeTracker.Clear();
		var reloadedWristConnection = database.Context.BodypartProtoBodypartProtoUpstream
			.Include(x => x.ChildNavigation)
			.Single(x => x.Child == 101);
		Assert.AreEqual(101L, reloadedWristConnection.ChildNavigation.Id);
		Assert.AreEqual(103L, reloadedWristConnection.Parent);
		Assert.IsTrue(body.PartsForLimb(shoulderLimb).Contains(prototypes[2]));
	}

	[TestMethod]
	public void PartsForLimb_IsScopedToEachPrototypeAndIncludesChildAdditions()
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, bodies, parts, limbs) = World();
		var actor = CreateBody(database, world, bodies, "Parent");
		BuilderWorkflowRegressionTests.Invoke(typeof(BuilderModule), "BodyPrototypeClone", actor, new StringStack("Parent as Child"));
		BuilderWorkflowRegressionTests.Invoke(typeof(BuilderModule), "BodyPrototypeClone", actor, new StringStack("Parent as Sibling"));
		var parent = (BodyPrototype)bodies.Single(x => x.Name == "Parent");
		var child = (BodyPrototype)bodies.Single(x => x.Name == "Child");
		var sibling = (BodyPrototype)bodies.Single(x => x.Name == "Sibling");

		var arm = AddPart(database, world, parts, parent, 200, "arm", null);
		var inheritedHand = AddPart(database, world, parts, parent, 201, "hand", arm.Object);
		var createdParentLimb = parent.CreateLimb("parent arm", LimbType.Arm, arm.Object, [arm.Object], [], 1, 1, out var error);
		Assert.IsNotNull(createdParentLimb, error);
		ILimb parentLimb = createdParentLimb!;

		var childLimb = child.CreateLimb("child hand", LimbType.Appendage, inheritedHand.Object,
			[inheritedHand.Object], [], 1, 1, out error);
		Assert.IsNotNull(childLimb, error);
		var persistedChildHand = AddPart(database, world, parts, child, 202, "legacy child hand", arm.Object);
		var inferredChildHand = AddPart(database, world, parts, child, 203, "new child hand", arm.Object);
		var limbRow = database.Context.Limbs.Include(x => x.LimbsBodypartProto).Single(x => x.Id == parentLimb.Id);
		limbRow.LimbsBodypartProto.Add(new LimbBodypartProto
			{ LimbId = parentLimb.Id, BodypartProtoId = persistedChildHand.Object.Id });
		database.Context.SaveChanges();
		database.Context.ChangeTracker.Clear();
		var reloadedLimbRow = database.Context.Limbs
			.Include(x => x.LimbsBodypartProto)
			.Single(x => x.Id == parentLimb.Id);
		LimbsClearAndReplace(limbs, parentLimb, new MudSharp.Body.PartProtos.Limb(reloadedLimbRow, world.Object));
		parent.RefreshLimbMemberships();
		var persistedLimb = world.Object.Limbs.Get(parentLimb.Id)!;

		Assert.IsTrue(parent.PartsForLimb(persistedLimb).Contains(inheritedHand.Object));
		Assert.IsTrue(sibling.PartsForLimb(persistedLimb).Contains(inheritedHand.Object));
		Assert.IsFalse(child.PartsForLimb(persistedLimb).Contains(inheritedHand.Object));
		Assert.IsTrue(child.PartsForLimb(childLimb).Contains(inheritedHand.Object));
		Assert.IsTrue(child.PartsForLimb(persistedLimb).Contains(persistedChildHand.Object));
		Assert.IsTrue(child.PartsForLimb(persistedLimb).Contains(inferredChildHand.Object));
		Assert.IsFalse(parent.PartsForLimb(persistedLimb).Contains(persistedChildHand.Object));
		Assert.IsFalse(sibling.PartsForLimb(persistedLimb).Contains(persistedChildHand.Object));
		Assert.IsFalse(parent.PartsForLimb(persistedLimb).Contains(inferredChildHand.Object));
		Assert.IsFalse(sibling.PartsForLimb(persistedLimb).Contains(inferredChildHand.Object));
		Assert.AreEqual(1, database.Context.LimbsBodypartProto.Count(x => x.BodypartProtoId == persistedChildHand.Object.Id));
	}

	[TestMethod]
	public void CreateLimb_RejectsDuplicateExplicitMembershipOnOneInheritancePath()
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, bodies, parts, _) = World();
		CreateBody(database, world, bodies, "Body");
		var body = (BodyPrototype)bodies.Single();
		var arm = AddPart(database, world, parts, body, 300, "arm", null);
		var first = body.CreateLimb("left arm", LimbType.Arm, arm.Object, [arm.Object], [], 1, 1, out var error);
		Assert.IsNotNull(first, error);

		Assert.IsNull(body.CreateLimb("duplicate arm", LimbType.Arm, arm.Object, [arm.Object], [], 1, 1, out error));
		StringAssert.Contains(error, "left arm");
		Assert.AreEqual(1, database.Context.Limbs.Count());
	}

	private static (Mock<IFuturemud> World, All<IBodyPrototype> Bodies, All<IBodypart> Parts, All<ILimb> Limbs) World()
	{
		var (world, bodies, parts) = BodyPrototypeEditorTests.World();
		var limbs = new All<ILimb>();
		world.SetupGet(x => x.Limbs).Returns(limbs);
		world.SetupGet(x => x.BodypartShapes).Returns(new All<IBodypartShape>());
		world.SetupGet(x => x.Materials).Returns(new All<MudSharp.Form.Material.ISolid>());
		world.SetupGet(x => x.ArmourTypes).Returns(new All<MudSharp.Combat.IArmourType>());
		world.Setup(x => x.Add(It.IsAny<IBodypart>())).Callback<IBodypart>(x => parts.Add(x));
		world.Setup(x => x.Add(It.IsAny<ILimb>())).Callback<ILimb>(x => limbs.Add(x));
		return (world, bodies, parts, limbs);
	}

	private static void LimbsClearAndReplace(All<ILimb> limbs, ILimb oldLimb, ILimb newLimb)
	{
		limbs.Remove(oldLimb);
		limbs.Add(newLimb);
	}

	private static ICharacter CreateBody(InMemoryDatabaseTestScope database, Mock<IFuturemud> world,
		All<IBodyPrototype> bodies, string name)
	{
		database.Context.WearableSizeParameterRule.Add(BodyPrototypeEditorTests.WearRules());
		database.Context.SaveChanges();
		var actor = BuilderWorkflowRegressionTests.Actor(world.Object).Object;
		BuilderWorkflowRegressionTests.Invoke(typeof(BuilderModule), "BodyPrototypeCreate", actor,
			new StringStack($"{name} size 1"));
		return actor;
	}

	private static Mock<IExternalBodypart> AddPart(InMemoryDatabaseTestScope database, Mock<IFuturemud> world,
		All<IBodypart> parts, BodyPrototype owner, long id, string name, IBodypart? upstream)
	{
		var row = new BodypartProto
		{
			Id = id,
			BodyId = owner.Id,
			BodypartType = (int)BodypartTypeEnum.Wear,
			Name = name,
			Description = name,
			IsCore = true
		};
		database.Context.BodypartProtos.Add(row);
		database.Context.SaveChanges();
		var part = new Mock<IExternalBodypart>();
		part.SetupGet(x => x.Id).Returns(id);
		part.SetupGet(x => x.IdHasBeenRegistered).Returns(true);
		part.SetupGet(x => x.Name).Returns(name);
		part.SetupGet(x => x.Body).Returns(owner);
		part.SetupGet(x => x.UpstreamConnection).Returns(() => upstream!);
		part.Setup(x => x.DownstreamOfPart(It.IsAny<IBodypart>()))
			.Returns((IBodypart ancestor) =>
			{
				for (var current = upstream; current is not null; current = current.UpstreamConnection)
				{
					if (ReferenceEquals(current, ancestor)) return true;
				}
				return false;
			});
		parts.Add(part.Object);
		owner.UpdateBodypartRole(part.Object, BodypartRole.Core);
		return part;
	}
}
