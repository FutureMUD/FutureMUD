#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using MudSharp.Testing.EnvironmentalMagic;

namespace MudSharp_Unit_Tests;

[TestClass]
public class LandmarkEffectTests
{
	[TestMethod]
	public void MissingSavedFilter_StaysPrivateAcrossSaveUntilExplicitlyCleared()
	{
		var room = GetRoom();
		Mock.Get(room.Object.Gameworld).SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var landmark = new LandmarkEffect(room.Object, false, "");
		landmark.LandmarkDescriptionTexts.Add((91, "Restricted detail"));
		var saved = landmark.SaveToXml(new());
		saved.Element("ApplicabilityProg")!.Value = "42";
		LandmarkEffect.InitialiseEffectType();
		var loaded = (LandmarkEffect)Effect.LoadEffect(saved, room.Object);
		Assert.IsFalse(loaded.IsPublicOnDiscord());
		var resaved = loaded.SaveToXml(new());
		Assert.AreEqual("42", resaved.Element("ApplicabilityProg")!.Value);
		var extra = resaved.Descendants("ExtraText").Single();
		Assert.AreEqual("91", extra.Attribute("prog")!.Value);
		Assert.AreEqual("Restricted detail", extra.Value);
		loaded.ApplicabilityProg = null;
		Assert.IsTrue(loaded.IsPublicOnDiscord());
	}

	[TestMethod]
	public void LandmarkFilters_RequireSuccessfulTrueForReaderAndPublicAccess()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var filter = new Mock<IFutureProg>();
		filter.SetupGet(x => x.Id).Returns(71);
		filter.SetupGet(x => x.FunctionName).Returns("Known");
		filter.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
		filter.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(true);
		world.Progs.Add(filter.Object);
		var effect = new LandmarkEffect(room, false, "", filter.Object);
		object allowed = true;
		filter.Setup(x => x.ExecuteWithStatus(out allowed, It.IsAny<object[]>())).Returns(false);
		Assert.IsFalse(effect.IsVisibleTo(world.Builder));
		Assert.IsFalse(effect.IsPublicOnDiscord());
		filter.Setup(x => x.ExecuteWithStatus(out allowed, It.IsAny<object[]>())).Throws(new InvalidOperationException("private detail"));
		Assert.IsFalse(effect.IsVisibleTo(world.Builder));
		Assert.IsFalse(effect.IsPublicOnDiscord());
		Assert.AreEqual(1, world.Messages.Count);
		Assert.IsFalse(world.Messages.Single().Contains("private detail"));
		filter.Setup(x => x.ExecuteWithStatus(out allowed, It.Is<object[]>(args =>
			args.Length == 2 && args[0] == room && args[1] == world.Builder))).Returns(true);
		Assert.IsTrue(effect.IsVisibleTo(world.Builder));
		Assert.IsFalse(effect.IsPublicOnDiscord());
	}

	[TestMethod]
	public void PlayerCommands_ReloadedMeetingFiltersFailClosedBeforeRenderingAndRecoverById()
	{
		using var world = new EnvironmentalMagicTestWorld(3);
		var reader = world.Builder;
		var secret = world.Rooms.At(0);
		var open = world.Rooms.At(1);
		var otherSphere = world.Rooms.At(2);
		var filter = RoomProgMarkupTests.Compile(world, "Permitted", ProgVariableTypes.Boolean, "return true");
		var sphere = new Mock<IFutureProg>();
		sphere.SetupGet(x => x.Id).Returns(40);
		sphere.Setup(x => x.ExecuteString(It.IsAny<object[]>())).Returns("Here");
		world.Progs.Add(sphere.Object);
		world.World.Setup(x => x.GetStaticLong("CharacterSphereProgId")).Returns(40);
		world.World.Setup(x => x.GetStaticString("WhoText")).Returns("People {0} {3}");
		world.World.Setup(x => x.GetStaticString("WhoTextMeetingPlaceOnePerson")).Returns("At {1}");
		world.World.SetupGet(x => x.Characters).Returns(new All<ICharacter>
		{
			Mock.Of<ICharacter>(x => x.Id == 10 && x.Location == secret),
			Mock.Of<ICharacter>(x => x.Id == 11 && x.Location == open),
			Mock.Of<ICharacter>(x => x.Id == 12 && x.Location == otherSphere)
		});
		world.World.SetupGet(x => x.NPCs).Returns(new All<ICharacter>());
		world.World.SetupGet(x => x.GameStatistics).Returns(Mock.Of<IGameStatistics>());
		((IEditableRoomOverlay)secret.CurrentOverlay).RoomName = "prog{Missing}{bad}{Veiled Court}";
		((IEditableRoomOverlay)open.CurrentOverlay).RoomName = "Town Hall";
		((IEditableRoomOverlay)otherSphere.CurrentOverlay).RoomName = "prog{Missing}{bad}{Distant Court}";
		LandmarkEffect.InitialiseEffectType();
		var saved = new LandmarkEffect(secret, true, "Here", filter).SaveToXml(new());
		world.Progs.Remove(filter.Id);
		secret.AddEffect(Effect.LoadEffect(saved, secret));
		open.AddEffect(Effect.LoadEffect(new LandmarkEffect(open, true, "Here").SaveToXml(new()), open));
		otherSphere.AddEffect(new LandmarkEffect(otherSphere, true, "Away"));
		var run = Commands(reader);
		void CheckVisibility(bool visible)
		{
			foreach (var output in new[] { run("landmarks"), run("who") })
			{
				StringAssert.Contains(output, "Town Hall");
				Assert.AreEqual(visible, output.Contains("Veiled Court"), output);
				Assert.IsFalse(output.Contains("Distant Court"));
			}

			Assert.AreEqual(visible, run("landmarks veiled").Contains("Known Landmark"));
		}

		CheckVisibility(false);
		Assert.AreEqual(0, world.Messages.Count);
		world.Progs.Add(filter);
		CheckVisibility(true);
		Assert.AreEqual(1, world.Messages.Count);
		filter.FunctionText = "return false";
		Assert.IsTrue(filter.Compile());
		CheckVisibility(false);
		filter.FunctionText = "return null(\"boolean\")";
		Assert.IsTrue(filter.Compile());
		CheckVisibility(false);
		filter.FunctionText = "return invalid source";
		Assert.IsFalse(filter.Compile());
		CheckVisibility(false);
		filter.FunctionText = "return true";
		Assert.IsTrue(filter.Compile());
		CheckVisibility(true);
		world.Progs.Remove(filter.Id);
		CheckVisibility(false);
	}

	[TestMethod]
	public void Lookup_MatchesOnlyDisplayedPlainTitleWithExactThenPrefixThenSubstringPriority()
	{
		using var world = new EnvironmentalMagicTestWorld(3);
		var first = world.Builder;
		var second = new Mock<ICharacter>();
		second.SetupGet(x => x.Account).Returns(first.Account);
		second.SetupGet(x => x.Gameworld).Returns(world.World.Object);
		second.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var reader = Commands(first);
		var stranger = Commands(second.Object);
		var hidden = new Mock<IFutureProg>();
		hidden.SetupGet(x => x.Id).Returns(7);
		hidden.SetupGet(x => x.FunctionName).Returns("CanRead");
		hidden.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
		hidden.SetupGet(x => x.Parameters).Returns([ProgVariableTypes.Location, ProgVariableTypes.Character]);
		var crossing = world.Rooms.At(0);
		object yes = true, no = false;
		hidden.Setup(x => x.ExecuteWithStatus(out yes, It.Is<object[]>(a => a.Length == 2 && a[0] == crossing && a[1] == first))).Returns(true);
		hidden.Setup(x => x.ExecuteWithStatus(out no, It.Is<object[]>(a => a.Length == 2 && a[0] == crossing && a[1] == second.Object))).Returns(true);
		world.Progs.Add(hidden.Object);
		foreach (var room in world.Rooms) room.AddEffect(new LandmarkEffect(room, false, ""));
		((IEditableRoomOverlay)crossing.CurrentOverlay).RoomName = "#2The Old Crossing#0prog{CanRead}{ (Heron's Ford)}{ (Rubble)}";
		((IEditableRoomOverlay)world.Rooms.At(1).CurrentOverlay).RoomName = "Ford Road";
		((IEditableRoomOverlay)world.Rooms.At(2).CurrentOverlay).RoomName = "Ford";
		StringAssert.Contains(reader("landmarks ford"), "Location: Ford\n");
		hidden.Verify(x => x.ExecuteWithStatus(out It.Ref<object>.IsAny, It.IsAny<object[]>()), Times.Once);
		StringAssert.Contains(reader("landmarks for"), "Location: Ford Road");
		StringAssert.Contains(reader("landmarks old crossing"), "The Old Crossing (Heron's Ford)");
		StringAssert.Contains(reader("landmarks Heron's Ford"), "Known Landmark");
		hidden.Verify(x => x.ExecuteWithStatus(out It.Ref<object>.IsAny, It.IsAny<object[]>()), Times.Exactly(4));
		StringAssert.Contains(reader("landmarks Rubble"), "not aware");
		StringAssert.Contains(reader("landmarks CanRead"), "not aware");
		StringAssert.Contains(stranger("landmarks Heron's Ford"), "not aware");
		StringAssert.Contains(stranger("landmarks Rubble"), "Known Landmark");
		StringAssert.Contains(reader("landmarks Heron's Ford"), "Known Landmark");
	}

	private static Func<string, string> Commands(ICharacter reader)
	{
		RoomProgMarkupTests.SetUpReader(reader, reader.Gameworld);
		Mock.Get(reader).SetupGet(x => x.State).Returns(CharacterState.Awake);
		Mock.Get(reader).SetupGet(x => x.InnerLineFormatLength).Returns(120);
		Mock.Get(reader.Account).SetupGet(x => x.LineFormatLength).Returns(120);
		var messages = new List<string>();
		Mock.Get(reader.OutputHandler).Setup(x => x.Send(It.IsAny<string>(), true, false))
			.Callback<string, bool, bool>((text, _, _) => messages.Add(text.RawText().ReplaceLineEndings("\n")));
		return input =>
		{
			messages.Clear();
			var command = GameModule.Instance.Commands.TCommands[input.Split(' ')[0]];
			Assert.IsTrue(command.Execute(reader, input, reader.State, PermissionLevel.Player));
			return string.Join('\n', messages);
		};
	}

	private static Mock<IRoom> GetRoom()
	{
		var gameworld = new Mock<IFuturemud>();
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		return room;
	}
}
