#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.Movement;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PathToLocationDestinationTests
{
	private sealed class TestWalker(IFuturemud game, string options)
		: PathToLocationAI(new MudSharp.Models.ArtificialIntelligence
		{
			Id = 1,
			Name = "Walker",
			Type = "PathToLocation",
			Definition = $"<Definition>{options}</Definition>"
		}, game)
	{
		public (IRoom? Target, IEnumerable<IRoomExit> Exits) Plan(ICharacter actor) => GetPath(actor);
		public XElement Definition() => XElement.Parse(SaveToXml());
		public Func<IRoomExit, bool> Relaxed(ICharacter actor) => GetSuitabilityFunction(actor, false);
		public ISpatialPath? SpatialPlan(ICharacter actor) => SelectPath(actor).Spatial;
	}

	private sealed class Fixture
	{
		public readonly Mock<ICharacter> Actor = new();
		public readonly Mock<IFutureProg> Primary = new();
		public readonly Mock<IFutureProg> Fallback = new();
		public readonly Mock<IFutureProg> Waypoints = new();
		public readonly Mock<IFutureProg> Rule = new();
		public readonly Mock<ISpatialPathfinder> Spatial = new();
		public readonly IRoom Here = Room();
		public readonly IRoom Near = Room();
		public readonly IRoom Far = Room();
		public readonly IRoomExit Exit;
		public readonly TestWalker Walker;

		private static IRoom Room()
		{
			var room = new Mock<IRoom>();
			room.SetupGet(x => x.Location).Returns(room.Object);
			return room.Object;
		}

		public Fixture(string options = "")
		{
			var game = new Mock<IFuturemud>();
			var progs = new Mock<IUneditableAll<IFutureProg>>();
			Rule.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(true);
			progs.Setup(x => x.Get(65)).Returns(Rule.Object);
			game.SetupGet(x => x.FutureProgs).Returns(progs.Object);
			var manager = new Mock<IExitManager>();
			manager.SetupGet(x => x.SpatialPathfinder).Returns(Spatial.Object);
			game.SetupGet(x => x.ExitManager).Returns(manager.Object);
			Actor.SetupGet(x => x.Gameworld).Returns(game.Object);
			Walker = new TestWalker(game.Object, options)
			{
				TargetLocationProg = Primary.Object,
				FallbackLocationProg = Fallback.Object,
				WayPointsProg = Waypoints.Object
			};
			Actor.SetupGet(x => x.Location).Returns(Here);
			Actor.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(Here, RoomLayer.GroundLevel));
			Exit = Mock.Of<IRoomExit>(x => x.Destination == Near && x.Exit == Mock.Of<IExit>());
			Mock.Get(Here).Setup(x => x.ExitsFor(null!, true)).Returns([Exit]);
			Actor.Setup(x => x.CanCross(Exit)).Returns((true, null!));
			Actor.Setup(x => x.CanMoveForPathPlanning(Exit, CanMoveFlags.None))
				.Returns(new CanMoveResponse { Result = true, ErrorMessage = "" });
			Primary.Setup(x => x.Execute<IRoom>(Actor.Object)).Returns(Far);
			Fallback.Setup(x => x.Execute<IRoom>(Actor.Object)).Returns(Near);
			Waypoints.Setup(x => x.ExecuteCollection<IRoom>(Actor.Object)).Returns([Near]);
		}

		public ISpatialPath LinearPathTo(IRoom destination, double cost = 1.0)
		{
			var definition = Mock.Of<IRouteRoomDefinition>(x =>
				x.LengthMetres == 200.0 && x.DefaultPositionMetres == 100.0);
			Mock.Get(destination).SetupGet(x => x.RouteDefinition).Returns(definition);
			if (destination == Here)
			{
				Actor.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(Here, RoomLayer.GroundLevel, 0.0));
			}

			var origin = Actor.Object.SpatialLocation;
			var end = new SpatialLocation(destination, RoomLayer.GroundLevel, 100.0);
			var path = new Mock<ISpatialPath>();
			path.SetupGet(x => x.Origin).Returns(origin);
			path.SetupGet(x => x.Destination).Returns(end);
			path.SetupGet(x => x.RoomEquivalentCost).Returns(cost);
			path.SetupGet(x => x.Steps).Returns([Mock.Of<ILinearRoutePathStep>()]);
			ISpatialPath? result = path.Object;
			Spatial.Setup(x => x.TryFindPath(origin, end, It.IsAny<Func<IRoomExit, bool>>(), false, 12.0, out result))
				.Returns(true);
			return path.Object;
		}

		public void AssertArrives()
		{
			var (target, exits) = Walker.Plan(Actor.Object);
			Assert.AreSame(Near, target);
			Assert.AreSame(Exit, exits.Single());
		}
	}

	[TestMethod]
	public void SelectPath_PrefersHybridPrimaryOverOrdinaryFallback()
	{
		var f = new Fixture();
		var path = new Mock<ISpatialPath>();
		path.SetupGet(x => x.Origin).Returns(new SpatialLocation(f.Here, RoomLayer.GroundLevel));
		path.SetupGet(x => x.Destination).Returns(new SpatialLocation(f.Far, RoomLayer.GroundLevel));
		path.SetupGet(x => x.Steps).Returns([Mock.Of<ILinearRoutePathStep>()]);
		ISpatialPath? result = path.Object;
		f.Spatial.Setup(x => x.TryFindPath(It.IsAny<SpatialLocation>(), It.Is<SpatialLocation>(l => l.Room == f.Far),
			It.IsAny<Func<IRoomExit, bool>>(), false, 12.0, out result)).Returns(true);
		Assert.AreSame(result, f.Walker.SpatialPlan(f.Actor.Object));
		f.Primary.Verify(x => x.Execute<IRoom>(f.Actor.Object), Times.Once);
		f.Fallback.Verify(x => x.Execute<IRoom>(f.Actor.Object), Times.Never);
	}

	[TestMethod]
	[DataRow(98)]
	[DataRow(65)]
	public void PathRoom_RejectsSameRoomLinearTravelWhenRuleMissingOrFalse(int rule)
	{
		var f = new Fixture($"<PathRoomProg>{rule}</PathRoomProg>");
		f.LinearPathTo(f.Here);
		f.Primary.Setup(x => x.Execute<IRoom>(f.Actor.Object)).Returns(f.Here);
		Assert.IsNull(f.Walker.SpatialPlan(f.Actor.Object));
		f.Spatial.VerifyNoOtherCalls();
	}

	[TestMethod]
	public void SelectPath_FallbackInCurrentRouteRoom_WalksToDefaultCoordinate()
	{
		var f = new Fixture();
		var path = f.LinearPathTo(f.Here);
		f.Fallback.Setup(x => x.Execute<IRoom>(f.Actor.Object)).Returns(f.Here);
		Assert.AreSame(path, f.Walker.SpatialPlan(f.Actor.Object));
		f.Waypoints.Verify(x => x.ExecuteCollection<IRoom>(f.Actor.Object), Times.Never);
	}

	[TestMethod]
	[DataRow(0.5, true)]
	[DataRow(1.0, false)]
	[DataRow(2.0, false)]
	public void SelectPath_WeighsLinearAndOrdinaryWaypointsTogether(double cost, bool preferLinear)
	{
		var f = new Fixture();
		var linear = Mock.Of<IRoom>();
		f.LinearPathTo(linear, cost);
		f.Fallback.Setup(x => x.Execute<IRoom>(f.Actor.Object)).Returns((IRoom)null!);
		f.Waypoints.Setup(x => x.ExecuteCollection<IRoom>(f.Actor.Object)).Returns([linear, f.Near]);
		Assert.AreSame(preferLinear ? linear : f.Near, f.Walker.Plan(f.Actor.Object).Target);
	}

	[TestMethod]
	public void SelectPath_OrdinaryWaypointWithFasterHybridShortcut_WinsOverLinearWaypoint()
	{
		var f = new Fixture();
		var linear = Mock.Of<IRoom>();
		f.LinearPathTo(linear, 0.75);
		var shortcut = new Mock<ISpatialPath>();
		shortcut.SetupGet(x => x.Origin).Returns(f.Actor.Object.SpatialLocation);
		shortcut.SetupGet(x => x.Destination).Returns(new SpatialLocation(f.Near, RoomLayer.GroundLevel));
		shortcut.SetupGet(x => x.Steps).Returns([Mock.Of<ILinearRoutePathStep>()]);
		shortcut.SetupGet(x => x.RoomEquivalentCost).Returns(0.5);
		ISpatialPath? result = shortcut.Object;
		f.Spatial.Setup(x => x.TryFindPath(f.Actor.Object.SpatialLocation, shortcut.Object.Destination,
			It.IsAny<Func<IRoomExit, bool>>(), false, 12.0, out result)).Returns(true);
		f.Fallback.Setup(x => x.Execute<IRoom>(f.Actor.Object)).Returns((IRoom)null!);
		f.Waypoints.Setup(x => x.ExecuteCollection<IRoom>(f.Actor.Object)).Returns([linear, f.Near]);
		Assert.AreSame(shortcut.Object, f.Walker.SpatialPlan(f.Actor.Object));
	}

	[TestMethod]
	public void PathRoom_ChangedSignatureFailsClosedBeforeCallingRule()
	{
		var f = new Fixture("<PathRoomProg>65</PathRoomProg>");
		f.Rule.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(false);
		f.Rule.Setup(x => x.ExecuteBool(false, f.Actor.Object, f.Near)).Returns(true);
		Assert.IsNull(f.Walker.Plan(f.Actor.Object).Target);
		f.Rule.Verify(x => x.ExecuteBool(false, f.Actor.Object, f.Near), Times.Never);
	}

	[TestMethod]
	public void PathRoom_RejectsFallbackAndWaypoint_EvenWithForceMove_RefreshesAtNextSearch()
	{
		var f = new Fixture("<PathRoomProg>65</PathRoomProg><MoveEvenIfObstructionInWay>true</MoveEvenIfObstructionInWay>");
		Assert.IsNull(f.Walker.Plan(f.Actor.Object).Target);
		Assert.IsFalse(f.Walker.Relaxed(f.Actor.Object)(f.Exit));
		f.Rule.Setup(x => x.ExecuteBool(false, f.Actor.Object, f.Near)).Returns(true);
		f.AssertArrives();
	}

	[TestMethod]
	[DataRow(1, false, false)]
	[DataRow(2, false, true)]
	[DataRow(2, true, false)]
	public void PathRoom_SearchHonoursRangeAndIntermediateRoom(int range, bool denyMiddle, bool reachable)
	{
		var f = new Fixture($"<PathRoomProg>65</PathRoomProg><SearchDistance>{range}</SearchDistance>");
		var second = Mock.Of<IRoomExit>(x => x.Destination == f.Far && x.Exit == Mock.Of<IExit>());
		Mock.Get(f.Near).Setup(x => x.ExitsFor(null!, true)).Returns([second]);
		f.Actor.Setup(x => x.CanCross(second)).Returns((true, null!));
		f.Actor.Setup(x => x.CanMoveForPathPlanning(second, CanMoveFlags.None))
			.Returns(new CanMoveResponse { Result = true, ErrorMessage = "" });
		f.Rule.Setup(x => x.ExecuteBool(false, f.Actor.Object, f.Near)).Returns(!denyMiddle);
		f.Rule.Setup(x => x.ExecuteBool(false, f.Actor.Object, f.Far)).Returns(true);
		f.Fallback.Setup(x => x.Execute<IRoom>(f.Actor.Object)).Returns((IRoom)null!);
		f.Waypoints.Setup(x => x.ExecuteCollection<IRoom>(f.Actor.Object)).Returns([]);
		var (target, exits) = f.Walker.Plan(f.Actor.Object);
		Assert.AreSame(reachable ? f.Far : null, target);
		Assert.AreEqual(reachable ? 2 : 0, exits.Count());
	}

	[TestMethod]
	public void PathRoom_MissingRuleStaysClosedAndSurvivesSave()
	{
		var f = new Fixture("<PathRoomProg>98</PathRoomProg><SearchDistance>24</SearchDistance>");
		Assert.IsNull(f.Walker.Plan(f.Actor.Object).Target);
		var xml = f.Walker.Definition();
		Assert.AreEqual("98", xml.Element("PathRoomProg")?.Value);
		Assert.AreEqual("24", xml.Element("SearchDistance")?.Value);
	}

	[TestMethod]
	[DataRow("")]
	[DataRow("<SearchDistance>5000</SearchDistance>")]
	[DataRow("<SearchDistance>0</SearchDistance>")]
	public void PathRoom_LegacyAndInvalidRangesUseTwelveExits(string options)
	{
		var f = new Fixture(options);
		f.AssertArrives();
		Assert.AreEqual("12", f.Walker.Definition().Element("SearchDistance")?.Value);
	}

	[TestMethod]
	public void GetPath_ReachablePrimary_DoesNotEvaluateAlternatives()
	{
		var f = new Fixture();
		f.Primary.Setup(x => x.Execute<IRoom>(f.Actor.Object)).Returns(f.Near);
		f.AssertArrives();
		f.Fallback.Verify(x => x.Execute<IRoom>(f.Actor.Object), Times.Never);
		f.Waypoints.Verify(x => x.ExecuteCollection<IRoom>(f.Actor.Object), Times.Never);
	}

	[TestMethod]
	public void GetPath_UnreachablePrimary_FollowsReturnedFallback()
	{
		var f = new Fixture();
		f.AssertArrives();
		f.Fallback.Verify(x => x.Execute<IRoom>(f.Actor.Object), Times.Once);
		f.Waypoints.Verify(x => x.ExecuteCollection<IRoom>(f.Actor.Object), Times.Never);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void GetPath_AbsentOrUnreachableFallback_ReportsActualWaypoint(bool noFallback)
	{
		var f = new Fixture();
		f.Fallback.Setup(x => x.Execute<IRoom>(f.Actor.Object)).Returns(noFallback ? null! : f.Far);
		f.AssertArrives();
		f.Waypoints.Verify(x => x.ExecuteCollection<IRoom>(f.Actor.Object), Times.Once);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void GetPath_NullOrCurrentPrimary_StaysPut(bool missing)
	{
		var f = new Fixture();
		f.Primary.Setup(x => x.Execute<IRoom>(f.Actor.Object)).Returns(missing ? null! : f.Here);
		var (target, exits) = f.Walker.Plan(f.Actor.Object);
		Assert.IsNull(target);
		Assert.IsEmpty(exits);
		f.Fallback.Verify(x => x.Execute<IRoom>(f.Actor.Object), Times.Never);
		f.Waypoints.Verify(x => x.ExecuteCollection<IRoom>(f.Actor.Object), Times.Never);
	}

	[TestMethod]
	public void GetPath_AlreadyAtFallback_DoesNotWanderAway()
	{
		var f = new Fixture();
		f.Fallback.Setup(x => x.Execute<IRoom>(f.Actor.Object)).Returns(f.Here);
		var (target, exits) = f.Walker.Plan(f.Actor.Object);
		Assert.IsNull(target);
		Assert.IsEmpty(exits);
		f.Waypoints.Verify(x => x.ExecuteCollection<IRoom>(f.Actor.Object), Times.Never);
	}

	[TestMethod]
	public void GetPath_UnusableExit_BlocksFallbackAndWaypoint()
	{
		var f = new Fixture();
		f.Actor.Setup(x => x.CanCross(f.Exit)).Returns((false, null!));
		var (target, exits) = f.Walker.Plan(f.Actor.Object);
		Assert.IsNull(target);
		Assert.IsEmpty(exits);
	}
}
