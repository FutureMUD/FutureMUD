#nullable enable

using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Framework;
using MudSharp.Form.Shape;
using MudSharp.Models;
using ModelBodypartGroupDescriber = MudSharp.Models.BodypartGroupDescriber;
using ModelBodypartShape = MudSharp.Models.BodypartShape;
using RuntimeBodypartGroupDescriber = MudSharp.Body.Grouping.BodypartGroupDescriber;
using RuntimeShapeDescriber = MudSharp.Body.Grouping.BodypartGroupShapeDescriber;

namespace MudSharp_Unit_Tests;

[TestClass]
[DoNotParallelize]
public class BodypartGroupPersistenceTests
{
	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void DirectDescriber_LoadAndSaveLegacyOwner_PersistsOwnerAndRetainsMembershipRow(bool mandatory)
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, bodies, parts) = MudSharp_Unit_Tests.Commands.BodyPrototypeEditorTests.World();
		var runtimeParts = new[] { CreateRuntimePart(23), CreateRuntimePart(24), CreateRuntimePart(25) };
		var owner = new Mock<IBodyPrototype>();
		owner.SetupGet(x => x.Id).Returns(42);
		owner.SetupGet(x => x.AllBodyparts).Returns(runtimeParts);
		bodies.Add(owner.Object);
		foreach (var part in runtimeParts)
		{
			parts.Add(part);
		}

		var body = CreateBody();
		var bodypart = new BodypartProto { Id = 23, Name = "arm", Description = "an arm", BodyId = 42 };
		var describer = new ModelBodypartGroupDescriber
		{
			Id = 7,
			Type = "bodypart",
			DescribedAs = "arms",
			Comment = "legacy owner stored in link",
			BodyProtoId = null
		};
		var membership = new BodypartGroupDescribersBodypartProtos
		{
			BodypartGroupDescriberId = describer.Id,
			BodypartProtoId = bodypart.Id,
			Mandatory = mandatory
		};
		describer.BodypartGroupDescribersBodypartProtos.Add(membership);
		describer.BodypartGroupDescribersBodypartProtos.Add(new BodypartGroupDescribersBodypartProtos
		{
			BodypartGroupDescriberId = describer.Id,
			BodypartProtoId = 24,
			Mandatory = true
		});
		describer.BodypartGroupDescribersBodyProtos.Add(new BodypartGroupDescribersBodyProtos
		{
			BodypartGroupDescriberId = describer.Id,
			BodyProtoId = body.Id
		});
		database.Context.BodyProtos.Add(body);
		database.Context.BodypartProtos.AddRange(bodypart,
			new BodypartProto { Id = 24, Name = "hand", Description = "a hand", BodyId = body.Id },
			new BodypartProto { Id = 25, Name = "foot", Description = "a foot", BodyId = body.Id });
		database.Context.BodypartGroupDescribers.Add(describer);
		database.Context.SaveChanges();
		database.Context.ChangeTracker.Clear();

		var loaded = database.Context.BodypartGroupDescribers
			.AsNoTracking()
			.Include(x => x.BodypartGroupDescribersBodyProtos)
			.Include(x => x.BodypartGroupDescribersBodypartProtos)
			.Single(x => x.Id == describer.Id);
		var trackedMembership = database.Context.BodypartGroupDescribersBodypartProtos.Single(x => x.BodypartProtoId == 23);
		var rule = RuntimeBodypartGroupDescriber.LoadDescriber(loaded, world.Object);
		rule.FinaliseLoad(loaded, world.Object);
		Assert.IsTrue(rule.Changed);
		rule.Save();
		Assert.AreEqual(EntityState.Unchanged, database.Context.Entry(trackedMembership).State);
		database.Context.SaveChanges();

		Assert.AreEqual(body.Id, database.Context.BodypartGroupDescribers.Single(x => x.Id == describer.Id).BodyProtoId);
		Assert.AreSame(trackedMembership, database.Context.BodypartGroupDescribersBodypartProtos.Single(x => x.BodypartProtoId == 23));
		Assert.AreEqual(bodypart.Id, trackedMembership.BodypartProtoId);
		Assert.AreEqual(mandatory, trackedMembership.Mandatory);

		var builder = MudSharp_Unit_Tests.Commands.BuilderWorkflowRegressionTests.Actor(world.Object).Object;
		Assert.IsTrue(rule.BuildingCommand(builder, new StringStack(mandatory ? "part 23 optional" : "part 23 mandatory")));
		Assert.IsTrue(rule.BuildingCommand(builder, new StringStack("part 24")));
		Assert.IsTrue(rule.BuildingCommand(builder, new StringStack("part 25 optional")));
		rule.Save();
		database.Context.SaveChanges();
		database.Context.ChangeTracker.Clear();
		CollectionAssert.AreEqual(new[] { (23L, !mandatory), (25L, false) },
			database.Context.BodypartGroupDescribersBodypartProtos.OrderBy(x => x.BodypartProtoId)
				.AsEnumerable().Select(x => (x.BodypartProtoId, x.Mandatory)).ToArray());
	}

	[TestMethod]
	public void ShapeDescriber_LoadAndSaveLegacyOwner_PersistsOwnerAndRetainsShapeRule()
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, bodies, _) = MudSharp_Unit_Tests.Commands.BodyPrototypeEditorTests.World();
		var owner = Mock.Of<IBodyPrototype>(x => x.Id == 42);
		bodies.Add(owner);
		var shape = Mock.Of<IBodypartShape>(x => x.Id == 9);
		var removedShape = Mock.Of<IBodypartShape>(x => x.Id == 10);
		var addedShape = Mock.Of<IBodypartShape>(x => x.Id == 11);
		var shapes = new All<IBodypartShape> { shape, removedShape, addedShape };
		world.SetupGet(x => x.BodypartShapes).Returns(shapes);

		var body = CreateBody();
		var describer = new ModelBodypartGroupDescriber
		{
			Id = 8,
			Type = "shape",
			DescribedAs = "feet",
			Comment = "legacy owner stored in link",
			BodyProtoId = null
		};
		var shapeRule = new BodypartGroupDescribersShapeCount
		{
			BodypartGroupDescriptionRuleId = describer.Id,
			TargetId = 9,
			MinCount = 2,
			MaxCount = 4
		};
		describer.BodypartGroupDescribersShapeCount.Add(shapeRule);
		describer.BodypartGroupDescribersShapeCount.Add(new BodypartGroupDescribersShapeCount
		{
			BodypartGroupDescriptionRuleId = describer.Id,
			TargetId = 10,
			MinCount = 0,
			MaxCount = 1
		});
		describer.BodypartGroupDescribersBodyProtos.Add(new BodypartGroupDescribersBodyProtos
		{
			BodypartGroupDescriberId = describer.Id,
			BodyProtoId = body.Id
		});
		database.Context.BodyProtos.Add(body);
		database.Context.BodypartShapes.AddRange(
			new ModelBodypartShape { Id = 9, Name = "Foot" },
			new ModelBodypartShape { Id = 10, Name = "Claw" },
			new ModelBodypartShape { Id = 11, Name = "Hoof" });
		database.Context.BodypartGroupDescribers.Add(describer);
		database.Context.SaveChanges();
		database.Context.ChangeTracker.Clear();

		var loaded = database.Context.BodypartGroupDescribers
			.AsNoTracking()
			.Include(x => x.BodypartGroupDescribersBodyProtos)
			.Include(x => x.BodypartGroupDescribersShapeCount)
			.Single(x => x.Id == describer.Id);
		var trackedShapeRule = database.Context.BodypartGroupDescribersShapeCount.Single(x => x.TargetId == 9);
		var rule = (RuntimeShapeDescriber)RuntimeBodypartGroupDescriber.LoadDescriber(loaded, world.Object);
		rule.FinaliseLoad(loaded, world.Object);
		Assert.IsTrue(rule.Changed);
		rule.Save();
		Assert.AreEqual(EntityState.Unchanged, database.Context.Entry(trackedShapeRule).State);
		database.Context.SaveChanges();

		Assert.AreEqual(body.Id, database.Context.BodypartGroupDescribers.Single(x => x.Id == describer.Id).BodyProtoId);
		Assert.AreSame(trackedShapeRule, database.Context.BodypartGroupDescribersShapeCount.Single(x => x.TargetId == 9));
		Assert.AreEqual(2, trackedShapeRule.MinCount);
		Assert.AreEqual(4, trackedShapeRule.MaxCount);

		rule.ShapeCount[shape] = (3, 5);
		rule.ShapeCount.Remove(removedShape);
		rule.ShapeCount.Add(addedShape, (1, 2));
		rule.Save();
		database.Context.SaveChanges();
		database.Context.ChangeTracker.Clear();
		CollectionAssert.AreEqual(new[] { (9L, 3, 5), (11L, 1, 2) },
			database.Context.BodypartGroupDescribersShapeCount.OrderBy(x => x.TargetId)
				.AsEnumerable().Select(x => (x.TargetId, x.MinCount, x.MaxCount)).ToArray());
	}

	private static IBodypart CreateRuntimePart(long id) => Mock.Of<IBodypart>(x => x.Id == id && x.IdHasBeenRegistered);

	private static BodyProto CreateBody() => new()
	{
		Id = 42,
		Name = "Test body",
		ConsiderString = "test body",
		LegDescriptionSingular = "leg",
		LegDescriptionPlural = "legs",
		WielderDescriptionSingle = "hand",
		WielderDescriptionPlural = "hands"
	};
}
