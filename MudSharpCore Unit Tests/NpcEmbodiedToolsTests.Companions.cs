#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Movement;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

public sealed partial class NpcEmbodiedToolsTests
{
	private sealed class WalkClock : TimeProvider
	{
		internal DateTimeOffset Current { get; set; } = DateTimeOffset.UtcNow;
		public override DateTimeOffset GetUtcNow() => Current;
	}

	private sealed class Walk
	{
		internal readonly ActionWorld World = new("move", "offer_to_guide", "join_as_follower", "follow", "end_travel", "inspect");
		internal readonly WalkClock Clock = new();
		internal readonly Mock<IRoomExit> Exit;
		internal readonly List<IEffect> Offers = [];
		internal IMove? Following;
		internal Mock<ICharacter> Actor => World.Npc;
		internal Mock<ICharacter> Visitor => World.Other;
		internal NpcCompanionJourney? Journey => NpcAgentRuntime.JourneyFor(Actor.Object);
		internal NpcEmbodiedTools View(bool routine = false) => World.Observe(routine);

		internal Walk()
		{
			World.Mind.Thinking.Enabled = true;
			World.Mind.Thinking.SetRoute("companion", "reasoning");
			NpcAgentRuntime.For(Actor.Object.Gameworld).Clock = Clock;
			Exit = World.Exit();
			Actor.SetupGet(x => x.QueuedMoveCommands).Returns(new Queue<string>());
			Visitor.SetupGet(x => x.QueuedMoveCommands).Returns(new Queue<string>());
			Visitor.SetupGet(x => x.IsPlayerCharacter).Returns(true);
			Visitor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			Visitor.SetupGet(x => x.Effects).Returns(() => Offers);
			Visitor.Setup(x => x.AddEffect(It.IsAny<Accept>(), TimeSpan.FromMinutes(1)))
				.Callback<IEffect, TimeSpan>((effect, _) => Offers.Add(effect));
			Visitor.Setup(x => x.CanSee(Actor.Object, PerceiveIgnoreFlags.None)).Returns(true);
			Visitor.SetupGet(x => x.Following).Returns(() => Following!);
			Visitor.Setup(x => x.Follow(It.IsAny<IMove>())).Callback<IMove>(who => Following = who);
			Visitor.Setup(x => x.CeaseFollowing()).Callback(() => Following = null);
			Actor.Setup(x => x.CanMove(Exit.Object, CanMoveFlags.None)).Returns(CanMoveResponse.True);
			Actor.Setup(x => x.Move(Exit.Object, null, false)).Returns(false);
		}

		internal Accept Invite(string tool = "offer_to_guide")
		{
			var view = View();
			var result = view.Execute(tool, OnlyChoice(view, tool), "Help this visitor reach the garden");
			Assert.IsTrue(result.Succeeded && result.IsPending && result.EndsTurn, result.Message);
			Assert.IsNull(Following);
			Assert.IsNotNull(Journey);
			Assert.DoesNotContain("move", View().Available);
			return Offers.OfType<Accept>().Single();
		}

		internal (Movement Guide, Movement Player) BeginCrossing()
		{
			Invite().Proposal.Accept("");
			Actor.SetupProperty(x => x.Movement);
			Visitor.SetupProperty(x => x.Movement);
			Visitor.Setup(x => x.CanSee(World.Room.Object, Exit.Object, PerceiveIgnoreFlags.None)).Returns(true);
			World.Room.Setup(x => x.ExitsFor(Visitor.Object, false)).Returns([Exit.Object]);
			Movement WalkFrom(ICharacter who) => new(who, null!, [], [], [who], [], [], [], Exit.Object);
			var guide = WalkFrom(Actor.Object);
			var player = WalkFrom(Visitor.Object);
			Assert.IsFalse(NpcAgentRuntime.PermitFollow(Visitor.Object, Actor.Object, guide));
			Actor.Setup(x => x.Move(Exit.Object, null, false)).Returns(() =>
			{
				Actor.Object.Movement = guide;
				Actor.Raise(x => x.OnStartMove += null, new MoveEventArgs(Actor.Object, guide));
				Assert.IsTrue(NpcAgentRuntime.PermitFollow(Visitor.Object, Actor.Object, guide));
				Visitor.Object.Movement = player;
				Visitor.Raise(x => x.OnStartMove += null, new MoveEventArgs(Visitor.Object, player));
				return true;
			});
			var view = View();
			Assert.IsTrue(view.Execute("move", OnlyChoice(view, "move"), "").Succeeded);
			return (guide, player);
		}

		internal void Depart()
		{
			var movement = new Mock<IMovement>();
			movement.SetupGet(x => x.Exit).Returns(Exit.Object);
			movement.Setup(x => x.ExitFor(Actor.Object)).Returns(Exit.Object);
			var args = new MoveEventArgs(Visitor.Object, movement.Object);
			Visitor.Raise(x => x.OnStartMove += null, args);
			Visitor.SetupGet(x => x.Location).Returns(Exit.Object.Destination);
			World.Room.Setup(x => x.LayerCharacters(RoomLayer.GroundLevel)).Returns([Actor.Object]);
			World.Room.SetupGet(x => x.Characters).Returns([Actor.Object]);
			Mock.Get(Exit.Object.Destination).SetupGet(x => x.Characters).Returns([Visitor.Object]);
			Visitor.Raise(x => x.OnMoved += null, args);
			Clock.Current = Clock.Current.AddSeconds(2);
			Journey!.Check(Clock.Current.UtcDateTime);
		}
	}

	[TestMethod]
	public void Journey_DiscoveryRequiresRouteScopeConsentAndSeparateTierGrants()
	{
		var f = new Walk();
		Assert.Contains("offer_to_guide", f.View().Available);
		Assert.Contains("join_as_follower", f.View().Available);
		Assert.DoesNotContain("follow", f.View().Available);
		Assert.DoesNotContain("end_travel", f.View().Available);
		f.World.Mind.Thinking.SetRoutineTools(["move", "offer_to_guide"]);
		Assert.DoesNotContain("offer_to_guide", f.View(true).Available);
		f.World.Mind.Thinking.SetRoutineTools(["move", "offer_to_guide", "end_travel"]);
		Assert.Contains("offer_to_guide", f.View(true).Available);
		f.World.Mind.Thinking.SetRoute("companion", "off");
		Assert.DoesNotContain("offer_to_guide", f.View().Available);
		f.World.Mind.Thinking.SetRoute("companion", "routine");
		f.World.Tools.Remove("follow");
		Assert.DoesNotContain("join_as_follower", f.View().Available);
		var stale = f.View();
		var handle = OnlyChoice(stale, "offer_to_guide");
		Assert.IsFalse(stale.Execute("offer_to_guide", handle, "\n").Succeeded);
		Assert.IsFalse(stale.Execute("offer_to_guide", handle, new string('a', 121)).Succeeded);
		f.Visitor.Setup(x => x.CanSee(f.Actor.Object, PerceiveIgnoreFlags.None)).Returns(false);
		Assert.IsFalse(stale.Execute("offer_to_guide", handle, "Visit the market").Succeeded);
		Assert.IsEmpty(f.Offers);
	}

	[TestMethod]
	[DataRow("decline")]
	[DataRow("expire")]
	[DataRow("abort")]
	[DataRow("other layer")]
	[DataRow("other plane")]
	[DataRow("busy")]
	[DataRow("lost grant")]
	[DataRow("late")]
	[DataRow("changed controller")]
	public void Journey_RejectsExpiredOrChangedOffersEvenWhenACallbackIsReplayed(string mode)
	{
		var f = new Walk();
		var proposal = f.Invite().Proposal;
		switch (mode)
		{
			case "decline": proposal.Reject(""); break;
			case "expire": proposal.Expire(); break;
			case "abort": f.Offers.Clear(); break;
			case "other layer": f.Visitor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InTrees); break;
			case "other plane": MovePatientToAnotherPlane(f.World); break;
			case "busy": f.Visitor.SetupGet(x => x.Party).Returns(Mock.Of<IParty>()); break;
			case "lost grant": f.World.Tools.Remove("move"); break;
			case "late": f.Clock.Current = f.Clock.Current.AddMinutes(2); break;
			case "changed controller": NpcAgentRuntime.Invalidate(f.Actor.Object); break;
		}
		proposal.Accept("");
		Assert.IsNull(f.Journey);
		Assert.IsNull(NpcAgentRuntime.JourneyFor(f.Visitor.Object));
		f.Visitor.Verify(x => x.Follow(It.IsAny<IMove>()), Times.Never);
	}

	[TestMethod]
	[DataRow("player")]
	[DataRow("follow self")]
	[DataRow("guide")]
	[DataRow("quit")]
	[DataRow("world")]
	[DataRow("timeout")]
	public void Journey_StopReleasesOnlyOurFollowAndRejectsAnInFlightDecision(string mode)
	{
		var f = new Walk();
		var offer = f.Invite().Proposal;
		offer.Accept("");
		offer.Accept("");
		f.Visitor.Verify(x => x.Follow(f.Actor.Object), Times.Once);
		var before = f.View();
		var exit = OnlyChoice(before, "move");
		var shared = JsonSerializer.SerializeToElement(before.View).GetProperty("companion");
		Assert.AreEqual("together", shared.GetProperty("state").GetString());
		Assert.AreEqual("test room", shared.GetProperty("you_are_now_at").GetString());
		Assert.AreEqual("Help this visitor reach the garden", shared.GetProperty("destination_or_stopping_point").GetString());
		Assert.AreEqual(before.CharacterHandle(f.Visitor.Object), shared.GetProperty("companion").GetString());
		Assert.DoesNotContain("offer_to_guide", before.Available);
		// An ordinary room crossing clears conversations, but retains the walk.
		NpcAgentRuntime.Invalidate(f.Actor.Object, moved: true);
		Assert.IsNotNull(f.Journey);
		switch (mode)
		{
			case "player": Assert.IsTrue(NpcAgentRuntime.StopTravel(f.Visitor.Object)); break;
			case "follow self":
				f.Following = null;
				NpcAgentRuntime.StoppedFollowing(f.Visitor.Object, f.Actor.Object);
				break;
			case "guide": Assert.IsTrue(before.Execute("end_travel", "", "").Succeeded); break;
			case "quit": NpcAgentRuntime.Invalidate(f.Visitor.Object); break;
			case "world": NpcAgentRuntime.Invalidate(f.Actor.Object.Gameworld); break;
			case "timeout": f.Journey.Check(f.Clock.Current.UtcDateTime.AddMinutes(11)); break;
		}
		Assert.IsNull(f.Journey);
		Assert.IsNull(f.Following);
		Assert.IsFalse(before.Execute("move", exit, "").Succeeded);
		Assert.IsFalse(NpcAgentRuntime.StopTravel(f.Visitor.Object));
		f.Actor.Verify(x => x.Move(It.IsAny<IRoomExit>(), null, false), Times.Never);
	}

	[TestMethod]
	public void Journey_ClosedTripIsSeenByItsFormerPartnerOnlyAndDoesNotCauseADuplicateGoodbye()
	{
		var f = new Walk();
		f.Invite().Proposal.Accept("");
		var runtime = NpcAgentRuntime.For(f.Actor.Object.Gameworld);
		Assert.IsTrue(NpcAgentRuntime.StopTravel(f.Visitor.Object));
		Assert.IsNull(f.Journey);
		var unrelated = Mock.Of<ICharacter>();
		Assert.IsNull(runtime.CompanionUpdateFor(f.Actor.Object, unrelated));
		Assert.IsFalse(runtime.IncludeCompanionInConversation(f.Actor.Object, unrelated));
		StringAssert.Contains(runtime.CompanionUpdateFor(f.Actor.Object, f.Visitor.Object)!, "arrangement has ended");
		Assert.IsTrue(runtime.IncludeCompanionInConversation(f.Actor.Object, f.Visitor.Object));
		Assert.IsNull(runtime.CompanionUpdateFor(f.Actor.Object, f.Visitor.Object));
		Assert.IsFalse(runtime.IncludeCompanionInConversation(f.Actor.Object, f.Visitor.Object));
		Assert.IsNull(f.Following);
	}

	[TestMethod]
	public void Journey_CannotRemoveAReplacementFollowOrProceedWithoutTheTraveller()
	{
		var f = new Walk();
		f.Invite().Proposal.Accept("");
		var scene = f.View();
		var exit = OnlyChoice(scene, "move");
		f.Visitor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InTrees);
		Assert.IsFalse(scene.Execute("move", exit, "").Succeeded);
		Assert.DoesNotContain("move", f.View().Available);
		f.Following = Mock.Of<IMove>();
		Assert.IsTrue(NpcAgentRuntime.StopTravel(f.Visitor.Object));
		f.Visitor.Verify(x => x.CeaseFollowing(), Times.Never);
	}

	[TestMethod]
	public void Journey_FollowShowsTheStoppingPointAndMarksOnlyTheFreshWitnessedPath()
	{
		var f = new Walk();
		f.Invite("join_as_follower").Proposal.Accept("");
		f.Depart();
		var view = f.View();
		var path = OnlyChoice(view, "follow");
		var scene = JsonSerializer.SerializeToElement(view.View);
		var shared = scene.GetProperty("companion");
		Assert.AreEqual("Help this visitor reach the garden", shared.GetProperty("destination_or_stopping_point").GetString());
		Assert.AreEqual("saw departure", shared.GetProperty("state").GetString());
		var exit = scene.GetProperty("targets").EnumerateArray().Single(t => t.GetProperty("handle").GetString() == path);
		Assert.Contains("saw your guide", exit.GetProperty("context").GetString()!);
		f.Clock.Current = f.Clock.Current.AddMinutes(1);
		var expired = JsonSerializer.SerializeToElement(f.View().View);
		Assert.AreEqual("separated", expired.GetProperty("companion").GetProperty("state").GetString());
		Assert.DoesNotContain("saw your guide", expired.GetProperty("targets").ToString());
	}

	[TestMethod]
	[DataRow("blocked")]
	[DataRow("revoked")]
	[DataRow("hidden exit")]
	[DataRow("trail expired")]
	[DataRow("wrong actor")]
	public void Journey_FollowTakesOnlyAnObservedRecentPermittedStep(string mode)
	{
		var f = new Walk();
		f.Invite("join_as_follower").Proposal.Accept("");
		Assert.IsNull(f.Following);
		Assert.DoesNotContain("move", f.View().Available);
		Assert.DoesNotContain("follow", f.View().Available);
		f.Depart();
		var scene = f.View();
		var handle = OnlyChoice(scene, "follow");
		Assert.DoesNotContain("move", scene.Available);
		Assert.IsNull(scene.CharacterHandle(f.Visitor.Object));
		switch (mode)
		{
			case "revoked": AllowedRoomSet(f.World.Mind).Remove(18); break;
			case "hidden exit": f.Actor.Setup(x => x.CanSee(f.World.Room.Object, f.Exit.Object, PerceiveIgnoreFlags.None)).Returns(false); break;
			case "trail expired": f.Clock.Current = f.Clock.Current.AddSeconds(60); break;
			case "wrong actor": f.Visitor.SetupGet(x => x.Body).Returns(Mock.Of<MudSharp.Body.IBody>()); break;
		}
		Assert.IsFalse(scene.Execute("follow", handle, "").Succeeded);
		f.Actor.Verify(x => x.Move(f.Exit.Object, null, false), mode == "blocked" ? Times.Once() : Times.Never());
		f.Visitor.Verify(x => x.Follow(It.IsAny<IMove>()), Times.Never);
	}

	[TestMethod]
	[DataRow("offer_to_guide")]
	[DataRow("join_as_follower")]
	public void Journey_AnExitRetargetedToAnotherAllowedRoomIsNotTheObservedCrossing(string role)
	{
		var f = new Walk();
		f.Invite(role).Proposal.Accept("");
		if (role == "join_as_follower") f.Depart();
		var view = f.View();
		var tool = role == "offer_to_guide" ? "move" : "follow";
		var handle = OnlyChoice(view, tool);
		AllowedRoomSet(f.World.Mind).Add(19);
		f.Exit.SetupGet(x => x.Destination).Returns(Mock.Of<IRoom>(x => x.Id == 19));
		Assert.IsFalse(view.Execute(tool, handle, "").Succeeded);
		// Refreshing the target handles cannot renew a sighting of the old path.
		if (role == "join_as_follower") Assert.DoesNotContain("follow", f.View().Available);
		f.Actor.Verify(x => x.Move(It.IsAny<IRoomExit>(), null, false), Times.Never);
	}

	[TestMethod]
	public void Journey_OrdinaryAbortReleasesBothSlotsWithoutWaitingForExpiry()
	{
		var f = new Walk();
		f.Invite();
		f.Offers.Clear();
		f.Journey!.Check(f.Clock.Current.UtcDateTime);
		Assert.IsNull(f.Journey);
		Assert.IsNull(NpcAgentRuntime.JourneyFor(f.Visitor.Object));
		Assert.Contains("move", f.View().Available);
		Assert.Contains("offer_to_guide", f.View().Available);
	}

	[TestMethod]
	public void Journey_AnUnseenSecondDepartureDoesNotCancelTheFirstPerceivedStep()
	{
		var f = new Walk();
		f.Invite("join_as_follower").Proposal.Accept("");
		f.Depart();
		var view = f.View();
		var first = OnlyChoice(view, "follow");
		var revision = f.Journey!.Revision;
		// The player can freely queue more travel elsewhere. It reveals no path.
		f.Visitor.Object.QueuedMoveCommands.Enqueue("north");
		var elsewhere = new MoveEventArgs(f.Visitor.Object, Mock.Of<IMovement>());
		f.Visitor.Raise(x => x.OnStartMove += null, elsewhere);
		f.Visitor.Raise(x => x.OnMoved += null, elsewhere);
		Assert.AreEqual(revision, f.Journey.Revision);
		f.Actor.Setup(x => x.Move(f.Exit.Object, null, false)).Returns(() =>
		{
			f.Actor.SetupGet(x => x.Movement).Returns(Mock.Of<IMovement>());
			return true;
		});
		Assert.IsTrue(view.Execute("follow", first, "").Succeeded);
		f.Actor.Verify(x => x.Move(f.Exit.Object, null, false), Times.Once);
	}

	[TestMethod]
	[DataRow("stop")]
	[DataRow("right")]
	[DataRow("scope")]
	[DataRow("sight")]
	[DataRow("expiry")]
	public void Journey_BothNativeMovementsRecheckBeforeActuallyCrossing(string cause)
	{
		var f = new Walk();
		var (guide, player) = f.BeginCrossing();
		switch (cause)
		{
			case "stop": Assert.IsTrue(NpcAgentRuntime.StopTravel(f.Visitor.Object)); break;
			case "right": f.World.Tools.Remove("offer_to_guide"); break;
			case "scope": AllowedRoomSet(f.World.Mind).Remove(18); break;
			case "sight": f.Actor.Setup(x => x.CanSee(f.Visitor.Object, PerceiveIgnoreFlags.None)).Returns(false); break;
			case "expiry": f.Clock.Current = f.Clock.Current.AddMinutes(11); break;
		}
		guide.IntermediateStep();
		player.IntermediateStep();
		Assert.IsTrue(guide.Cancelled);
		Assert.IsTrue(player.Cancelled);
		f.Actor.Verify(x => x.ExecuteMove(It.IsAny<IMovement>(), null!), Times.Never);
		f.Visitor.Verify(x => x.ExecuteMove(It.IsAny<IMovement>(), null!), Times.Never);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void Journey_PartnerSpeechWaitsForBothNativeArrivalDelays(bool guideFirst)
	{
		var f = new Walk();
		var runtime = NpcAgentRuntime.For(f.Actor.Object.Gameworld);
		var (guide, player) = f.BeginCrossing();
		foreach (var movement in new[] { guide, player })
			typeof(Movement).GetProperty(nameof(Movement.Phase))!.SetValue(movement, MovementPhase.NewRoom);
		f.Actor.Raise(x => x.OnMoved += null, new MoveEventArgs(f.Actor.Object, guide));
		f.Visitor.Raise(x => x.OnMoved += null, new MoveEventArgs(f.Visitor.Object, player));
		var first = guideFirst ? f.Actor.Object : f.Visitor.Object;
		var last = guideFirst ? f.Visitor.Object : f.Actor.Object;
		first.Movement = null!;
		Assert.IsFalse(runtime.ReadyForConversation(f.Actor.Object, f.Visitor.Object));
		Assert.IsFalse(runtime.IncludeCompanionInConversation(f.Actor.Object, f.Visitor.Object));
		Assert.IsTrue(runtime.ReadyForConversation(f.Actor.Object, Mock.Of<ICharacter>()));
		last.Movement = null!;
		Assert.IsTrue(runtime.ReadyForConversation(f.Actor.Object, f.Visitor.Object));
		f.Journey!.Check(f.Clock.Current.UtcDateTime.AddSeconds(2));
		Assert.IsTrue(runtime.IncludeCompanionInConversation(f.Actor.Object, f.Visitor.Object));
		Assert.IsFalse(runtime.IncludeCompanionInConversation(f.Actor.Object, f.Visitor.Object));
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void Journey_PartnerConversationConsumesTheArrivalOnlyOnceWithoutEndingTheWalk(bool alreadySettled)
	{
		var f = new Walk();
		var runtime = NpcAgentRuntime.For(f.Actor.Object.Gameworld);
		var (guide, player) = f.BeginCrossing();
		f.Actor.Raise(x => x.OnMoved += null, new MoveEventArgs(f.Actor.Object, guide));
		f.Visitor.Raise(x => x.OnMoved += null, new MoveEventArgs(f.Visitor.Object, player));
		f.Actor.Object.Movement = null!;
		f.Visitor.Object.Movement = null!;
		var trip = f.Journey!;
		if (alreadySettled) trip.Check(f.Clock.Current.UtcDateTime.AddSeconds(2));
		Assert.IsFalse(runtime.IncludeCompanionInConversation(f.Actor.Object, Mock.Of<ICharacter>()));
		Assert.IsTrue(runtime.IncludeCompanionInConversation(f.Actor.Object, f.Visitor.Object));
		var revision = trip.Revision;
		trip.Check(f.Clock.Current.UtcDateTime.AddSeconds(10));
		Assert.AreEqual(revision, trip.Revision, "Arrival was reissued after the partner took a turn.");
		Assert.IsFalse(runtime.IncludeCompanionInConversation(f.Actor.Object, f.Visitor.Object));
		Assert.AreSame(f.Actor.Object, f.Following);
		Assert.Contains("move", f.View().Available, "The next conversation can still continue the walk.");
	}

	[TestMethod]
	public void Journey_OrdinarySpeechUsesFollowupOnlyForAnAgreedVisiblePartner()
	{
		var f = new Walk();
		SetField(f.World.Mind, "<AttendFollowupSpeech>k__BackingField", true);
		f.World.Mind.Thinking.SetRoute("followup", "routine");
		f.World.Mind.Thinking.SetRoute("ambient", "off");
		bool Eligible() => NpcAgentRuntime.ListenEligible(f.Actor.Object, f.Visitor.Object, null);
		var offer = f.Invite();
		Assert.IsFalse(Eligible());
		offer.Proposal.Accept("");
		Assert.IsTrue(Eligible());
		f.Actor.Setup(x => x.CanSee(f.Visitor.Object, PerceiveIgnoreFlags.None)).Returns(false);
		Assert.IsFalse(Eligible());
		f.Actor.Setup(x => x.CanSee(f.Visitor.Object, PerceiveIgnoreFlags.None)).Returns(true);
		Assert.IsTrue(NpcAgentRuntime.StopTravel(f.Visitor.Object));
		Assert.IsFalse(Eligible());
	}

	[TestMethod]
	public void Journey_RecognisesTheReturnThroughTheSamePassageOnlyAfterCrossing()
	{
		var f = new Walk();
		var (guide, _) = f.BeginCrossing();
		var reverse = new Mock<IRoomExit>();
		reverse.SetupGet(x => x.Origin).Returns(f.Exit.Object.Destination);
		reverse.SetupGet(x => x.Destination).Returns(f.Exit.Object.Origin);
		reverse.SetupGet(x => x.Exit).Returns(f.Exit.Object.Exit);
		Assert.IsFalse(f.Journey!.IsWayBack(reverse.Object));
		f.Actor.Raise(x => x.OnMoved += null, new MoveEventArgs(f.Actor.Object, guide));
		Assert.IsTrue(f.Journey.IsWayBack(reverse.Object));
		Assert.IsFalse(f.Journey.IsWayBack(f.Exit.Object));
		reverse.SetupGet(x => x.Exit).Returns(new Mock<IRoomExit> { DefaultValue = DefaultValue.Mock }.Object.Exit);
		Assert.IsFalse(f.Journey.IsWayBack(reverse.Object));
	}

	[TestMethod]
	public void Journey_SuccessfulArrivalCleanupDoesNotReportASecondInterruptedCrossing()
	{
		var f = new Walk();
		var (guide, _) = f.BeginCrossing();
		var args = new MoveEventArgs(f.Actor.Object, guide);
		f.Actor.Raise(x => x.OnMoved += null, args);
		var revision = f.Journey!.Revision;
		typeof(Movement).GetProperty(nameof(Movement.Phase))!.SetValue(guide, MovementPhase.NewRoom);
		f.Actor.Raise(x => x.OnStopMove += null, args);
		Assert.AreEqual(revision, f.Journey.Revision);
		Assert.IsTrue(NpcAgentRuntime.IsGuidedFollower(f.Visitor.Object, f.Actor.Object));
		Assert.IsFalse(NpcAgentRuntime.IsGuidedFollower(f.Actor.Object, f.Visitor.Object));
	}

	[TestMethod]
	public void Journey_HiddenOrOutOfBoundsDeparturesGiveNoDirectionToFollow()
	{
		var f = new Walk();
		f.Invite("join_as_follower").Proposal.Accept("");
		AllowedRoomSet(f.World.Mind).Remove(18);
		f.Depart();
		AllowedRoomSet(f.World.Mind).Add(18);
		var view = f.View();
		Assert.DoesNotContain("follow", view.Available);
		Assert.DoesNotContain("move", view.Available);
		Assert.Contains("separated", JsonSerializer.Serialize(view.View));
	}
}
