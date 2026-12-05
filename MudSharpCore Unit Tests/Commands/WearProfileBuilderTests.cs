#nullable enable

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Commands.Modules;
using MudSharp.Database;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Prototypes;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
public class WearProfileBuilderTests
{
	[TestMethod]
	[DataRow("Direct", true)]
	[DataRow("Shape", true)]
	[DataRow("Direct", false)]
	[DataRow("Shape", false)]
	public void NewAndClone_SelectAndEquipIndependentReloadableProfiles(string type, bool configured)
	{
		using var database = new InMemoryDatabaseTestScope();
		using var scope = new FMDB();
		var world = BuilderWorkflowRegressionTests.World();
		var actor = BuilderWorkflowRegressionTests.Actor(world.Object);
		var profiles = new All<IWearProfile>();
		var components = new RevisableAll<IGameItemComponentProto>();
		var part = Mock.Of<IExternalBodypart>(x => x.Id == 23);
		var body = Mock.Of<IBodyPrototype>(x => x.Id == 2 && x.AllExternalBodyparts == new[] { part });
		var shape = Mock.Of<IBodypartShape>(x => x.Id == 31);
		var bodies = new All<IBodyPrototype>();
		bodies.Add(body);
		var shapes = new All<IBodypartShape>();
		shapes.Add(shape);
		world.SetupGet(x => x.BodyPrototypes).Returns(bodies);
		world.SetupGet(x => x.BodypartShapes).Returns(shapes);
		world.SetupGet(x => x.WearProfiles).Returns(profiles);
		world.SetupGet(x => x.ItemComponentProtos).Returns(components);
		world.SetupGet(x => x.GameItemComponentManager).Returns(new GameItemComponentManager());
		world.Setup(x => x.Add(It.IsAny<IWearProfile>())).Callback<IWearProfile>(x => profiles.Add(x));
		world.Setup(x => x.Add(It.IsAny<IGameItemComponentProto>())).Callback<IGameItemComponentProto>(x => components.Add(x));
		IWearProfile? editing = null;
		actor.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(x => editing = ((BuilderEditingEffect<IWearProfile>)x).EditingItem);

		void Command(string command) => BuilderWorkflowRegressionTests.Invoke(typeof(BuilderModule), "WearProfile", actor.Object, $"wearprofile {command}");
		Command($"new {type} Bracer");
		var original = profiles.Single();
		Assert.AreSame(original, editing);
		Assert.AreSame(original, ((WearableGameItemComponentProto)components.Single()).DefaultProfile);
		var flags = new WearlocProfile(mandatory: true, hidessevered: true);
		if (configured)
		{
			original.BuildingCommand(actor.Object, new StringStack("body 2"));
			if (original is DirectWearProfile direct)
			{
				direct.Locations.Add(part, flags);
			}
			else
			{
				((ShapeWearProfile)original).ShapeCounts.Add(shape, Tuple.Create(2, (IWearlocProfile)flags));
			}
		}

		Command("clone Bracer Guard");
		var copy = profiles.GetByName("Guard");
		Assert.IsNotNull(copy);
		Assert.AreSame(copy, editing);
		var wearable = (WearableGameItemComponentProto)components.Single(x => x.Name == "Wear_Guard");
		Assert.AreSame(copy, wearable.DefaultProfile);
		Assert.AreSame(copy, wearable.Profiles.Single());
		var stored = database.Context.WearProfiles.AsNoTracking().Single(x => x.Id == copy.Id);
		var reloaded = WearProfile.LoadWearProfile(stored, world.Object);
		Assert.AreEqual(type, reloaded.Type);
		Assert.AreSame(configured ? body : null, reloaded.DesignedBody);
		if (configured)
		{
			IWearlocProfile Rule(IWearProfile profile) => profile is DirectWearProfile d
				? d.Locations[part]
				: ((ShapeWearProfile)profile).ShapeCounts[shape].Item2;
			Assert.IsTrue(Rule(reloaded).HidesSeveredBodyparts);
			if (reloaded is ShapeWearProfile s)
			{
				Assert.AreEqual(2, s.ShapeCounts[shape].Item1);
			}

			Rule(copy).Mandatory = false;
			Assert.IsTrue(Rule(original).Mandatory);
			Assert.IsTrue(Rule(reloaded).Mandatory);
		}
	}
}
