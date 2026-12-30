#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Celestial;
using MudSharp.Character;
using MudSharp.Climate;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Variables;
using MudSharp.Network;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class AmbientEchoTests
{
	private const string Index = "zone|11|30|30|20|20|30|50|World\narea|17|41|North|Pier";
	private const string Common = "1|1|reed|ear|-|Reeds rustle.";
	private const string Regional = "2|1|swell|ear|-|The swell breaks.";
	private const string Local = "3|1|rope|ear|-|The rope creaks.";

	private static Dictionary<string, string> Sources(string general = Common, string region = Regional,
		string local = Local, string index = Index) => new()
	{
		["AmbientEchoes"] = index,
		["AmbientEchoes.World"] = general,
		["AmbientEchoes.North"] = region,
		["AmbientEchoes.Pier"] = local
	};

	private static readonly AmbientSite Day = new(33, 22, RoomOutdoorsType.Outdoors, TimeOfDay.Morning, "summer",
		55, true, true, AmbientSense.Ear | AmbientSense.Eye);

	[TestMethod]
	public void Conditions_AlternativesAreOrAndClausesAreAnd()
	{
		var zone = AmbientEchoCatalogue.Parse(Sources(
			"1|2|sound|ear|wind sky time=morning,dusk season=summer,autumn terrain=22,23 weather=55 room=33|Warm wind."))[11];
		var matches = zone.General.Single().Matches;
		Assert.IsTrue(matches(Day));
		Assert.IsTrue(matches(Day with { Season = "Autumn", Time = TimeOfDay.Dusk, Terrain = 23 }));
		foreach (var changed in new[]
		         {
			         Day with { Exposure = RoomOutdoorsType.IndoorsClimateExposed }, Day with { Sky = false },
			         Day with { Season = null }, Day with { Weather = null }, Day with { Terrain = 99 },
			         Day with { Wind = false }, Day with { Time = TimeOfDay.Night }, Day with { Room = 99 }
		         })
		{
			Assert.IsFalse(matches(changed), changed.ToString());
		}
	}

	[TestMethod]
	[DataRow("1|0|wind|ear|-|Text.")]
	[DataRow("1|1|wind|mouth|-|Text.")]
	[DataRow("3|1|wind|eye|-|Conflicting ID.")]
	[DataRow("1|1|wind|eye|season=|Missing.")]
	[DataRow("1|1|wind|eye|time=87|Unknown.")]
	[DataRow("1|1|wind|eye|room=2 room=3|Duplicate.")]
	[DataRow("1|1|wind|ear|badfilter|Unknown.")]
	[DataRow("1|1|wind|ear|terrain=-2|Invalid.")]
	[DataRow("1|1|wind|ear|-|<bad>")]
	[DataRow("1|1|wind|ear|-|")]
	public void Catalogue_UnsafeOrAmbiguousBank_RejectsEntireChange(string line)
	{
		Assert.ThrowsExactly<FormatException>(() => AmbientEchoCatalogue.Parse(Sources(line)));
	}

	[TestMethod]
	public void Catalogue_RequiresExplicitMembershipAndIntervalBounds()
	{
		foreach (var bad in new[]
		         {
			         Index.Split('\n')[0], Index.Replace("|30|30|", "|10|10|"),
			         Index.Replace("|30|30|", "|60|50|"), Index + "\narea|17|42|North|Pier",
			         Index.Replace("|Pier", "|Missing"), "area|17|1|North|Pier", ""
		         })
		{
			Assert.ThrowsExactly<FormatException>(() => AmbientEchoCatalogue.Parse(Sources(index: bad)));
		}

		Assert.IsEmpty(AmbientEchoCatalogue.Parse(new Dictionary<string, string>()));
		Assert.IsEmpty(AmbientEchoCatalogue.Parse(Sources(index: "off")));
	}

	[TestMethod]
	public void Draw_TierOddsDoNotDependOnPoolSize_AndWeightsAreRelativeWithinABank()
	{
		var general = string.Join('\n', Enumerable.Range(100, 100).Select(i => $"{i}|1|sky|ear|-|General {i}."));
		var zone = AmbientEchoCatalogue.Parse(Sources(general, Regional, Local + "\n4|3|shade|ear|-|Local."))[11];
		var cycle = new AmbientEchoCycle(zone, new Random(39), 100, null);
		var counts = new int[5];
		// No delivery here. Sample the initial draw without advancing listening history.
		for (var n = 0; n < 6000; n++)
		{
			cycle.Begin(cycle.Next);
			var line = cycle.Pick(zone.Areas[17], Day)!;
			counts[line.Id >= 100 ? 1 : line.Id]++;
		}
		Assert.IsTrue(counts[1] is > 1030 and < 1370);
		Assert.IsTrue(counts[2] is > 1600 and < 2000);
		Assert.IsTrue(counts[3] is > 620 and < 880);
		Assert.IsTrue(counts[4] is > 2050 and < 2450);
	}

	[TestMethod]
	public void Cycle_RestartKeepsDeadlineAndHistory_ButSkipsOverdueOccurrences()
	{
		var zone = AmbientEchoCatalogue.Parse(Sources(index: Index.Replace("|30|30|", "|120|240|")))[11];
		var random = new Random(13);
		var cycle = new AmbientEchoCycle(zone, random, 1, null);
		var seen = new HashSet<long>();
		var ids = new HashSet<int>();
		int? prior = null;
		for (var n = 0; n < 120; n++)
		{
			var due = cycle.Next;
			cycle.Begin(due);
			var gap = cycle.Next - due;
			Assert.IsTrue(gap is >= 120 and <= 240);
			seen.Add(gap);
			var line = cycle.Pick(zone.Areas[17], Day)!;
			Assert.AreNotEqual(prior, line.Id);
			cycle.Remember(line);
			ids.Add(line.Id);
			var restarted = new AmbientEchoCycle(zone, random, due + 1, cycle.Save());
			Assert.AreEqual(cycle.Next, restarted.Next);
			cycle = restarted;
			prior = line.Id;
		}
		Assert.HasCount(3, ids);
		Assert.IsTrue(seen.Count > 30);
		foreach (var text in new[] { "bad,1", "0", cycle.Save(), long.MaxValue.ToString() })
		{
			var restarted = new AmbientEchoCycle(zone, random, cycle.Next + 500, text);
			Assert.IsTrue(restarted.Next - cycle.Next is >= 620 and <= 740);
		}
	}

	[TestMethod]
	public void Selection_SamePulseSharesLine_ThenAvoidsRecentLinesAndMotifs()
	{
		var bank = string.Join('\n', Enumerable.Range(50, 16).Select(i => $"{i}|1|theme{i % 4}|ear|-|Wave {i}."));
		var zone = AmbientEchoCatalogue.Parse(Sources(bank, Regional.Replace("|-|", "|cave|"), Local.Replace("|-|", "|cave|")))[11];
		var cycle = new AmbientEchoCycle(zone, new Random(42), 100, null);
		List<AmbientLine> heard = [];
		for (var i = 0; i < 70; i++)
		{
			cycle.Begin(cycle.Next);
			var picked = cycle.Pick(zone.Areas[17], Day)!;
			Assert.IsFalse(heard.TakeLast(8).Any(x => x.Id == picked.Id));
			if (heard.TakeLast(2).Any(x => x.Motif == picked.Motif))
				Assert.IsTrue(zone.General.Except(heard.TakeLast(8)).All(x => heard.TakeLast(2).Any(y => y.Motif == x.Motif)));
			cycle.Remember(picked);
			Assert.AreSame(picked, cycle.Pick(zone.Areas[17], Day with { Room = 44 }));
			Assert.IsNull(cycle.Pick(zone.Areas[17], Day with { Senses = AmbientSense.Eye }));
			heard.Add(picked);
		}
	}

	[TestMethod]
	public void MixedRooms_OnePulseExcludesEveryDeliveredSingletonEvenAfterRestart()
	{
		var zone = AmbientEchoCatalogue.Parse(Sources(local:
			"3|1|rope|ear|room=33|Rope.\n4|1|spar|ear|room=44|Spar."))[11];
		var cycle = new AmbientEchoCycle(zone, new LocalFirst(), 100, null);
		var area = zone.Areas[17];
		var other = Day with { Room = 44 };
		cycle.Begin(cycle.Next);
		var first = cycle.Pick(area, Day)!;
		Assert.AreEqual(3, first.Id);
		cycle.Remember(first);
		var second = cycle.Pick(area, other)!;
		Assert.AreEqual(4, second.Id);
		cycle.Remember(second);
		cycle = new AmbientEchoCycle(zone, new LocalFirst(), cycle.Next - 1, cycle.Save());
		cycle.Begin(cycle.Next);
		var fallback = cycle.Pick(area, Day)!;
		Assert.AreEqual(2, fallback.Id);
		cycle.Remember(fallback);
		Assert.AreSame(fallback, cycle.Pick(area, other));
		cycle.Begin(cycle.Next);
		Assert.AreEqual(3, cycle.Pick(area, Day)!.Id);
		Assert.AreEqual(4, cycle.Pick(area, other)!.Id);
	}

	private sealed class LocalFirst : Random
	{
		public override int Next(int maxValue) => maxValue - 1;
	}

	private sealed class Clock : TimeProvider
	{
		public long Second { get; set; } = 1000;
		public override DateTimeOffset GetUtcNow() => DateTimeOffset.FromUnixTimeSeconds(Second);
	}

	private sealed class World
	{
		internal readonly Mock<IFuturemud> Game = new();
		internal readonly Mock<IHeartbeatManager> Beats = new();
		internal readonly Mock<IWeatherController> Weather = new();
		internal readonly Mock<IRoom> Room = new();
		internal readonly Mock<IRoomOverlay> Overlay = new();
		internal readonly Mock<IVariableRegister> Variables = new();
		internal readonly List<IPlayerConnection> Connections = [];
		internal readonly Clock Time = new();
		internal readonly Dictionary<string, string> Data;
		internal readonly AmbientEchoService Service;
		internal readonly IZone Zone = Mock.Of<IZone>(x => x.Id == 11L);
		internal readonly IArea Area = Mock.Of<IArea>(x => x.Id == 17L);
		internal readonly IArea Second = Mock.Of<IArea>(x => x.Id == 18L);
		internal string? Saved;

		internal World(Dictionary<string, string>? data = null)
		{
			Data = data ?? Sources();
			Weather.SetupGet(x => x.Id).Returns(21);
			Game.SetupGet(x => x.StaticStringNames).Returns(() => Data.Keys);
			Game.Setup(x => x.GetStaticString(It.IsAny<string>())).Returns((string k) => Data[k]);
			Game.SetupGet(x => x.VariableRegister).Returns(Variables.Object);
			Variables.Setup(x => x.GetType(ProgVariableTypes.Zone, "ambientcycle")).Returns(ProgVariableTypes.Text);
			Variables.Setup(x => x.GetValue(Zone, "ambientcycle")).Returns(() => new TextVariable(Saved ?? ""));
			Variables.Setup(x => x.SetValue(Zone, "ambientcycle", It.IsAny<IProgVariable>()))
				.Returns((IProgVariable _, string _, IProgVariable v) => { Saved = (string)v.GetObject; return true; });
			Game.SetupGet(x => x.Zones).Returns(new All<IZone> { Zone });
			Game.SetupGet(x => x.Areas).Returns(new All<IArea> { Area, Second });
			Game.SetupGet(x => x.WeatherControllers).Returns(new All<IWeatherController> { Weather.Object });
			Game.SetupGet(x => x.HeartbeatManager).Returns(Beats.Object);
			Game.SetupGet(x => x.Connections).Returns(Connections);
			Room.SetupGet(x => x.Zone).Returns(Zone);
			Room.SetupGet(x => x.Areas).Returns([Second, Area]);
			Room.SetupGet(x => x.WeatherController).Returns(Weather.Object);
			Room.SetupGet(x => x.CurrentOverlay).Returns(Overlay.Object);
			Room.Setup(x => x.GetOverlayFor(It.IsAny<IPerceiver>())).Returns(Overlay.Object);
			Overlay.SetupGet(x => x.Terrain).Returns(Mock.Of<ITerrain>(x => x.Id == 22));
			Overlay.SetupGet(x => x.Package).Returns(Mock.Of<IRoomOverlayPackage>(x => x.Id == 41));
			Overlay.SetupGet(x => x.OutdoorsType).Returns(RoomOutdoorsType.Outdoors);
			Service = new AmbientEchoService(Game.Object, Time, new Random(8));
			Service.Reload();
		}

		internal Mock<ICharacter> Connect(List<string> log)
		{
			var actor = new Mock<ICharacter>();
			var player = new Mock<IPlayerController>();
			var connection = new Mock<IPlayerConnection>();
			var output = new Mock<IOutputHandler>();
			output.Setup(x => x.Send(It.IsAny<string>(), true, false))
				.Returns((string s, bool _, bool _) => { log.Add(s); return true; });
			connection.SetupGet(x => x.ControlPuppet).Returns(player.Object);
			connection.SetupGet(x => x.State).Returns(ConnectionState.Open);
			player.SetupGet(x => x.Actor).Returns(actor.Object);
			actor.SetupGet(x => x.CharacterController).Returns(player.Object);
			actor.SetupGet(x => x.IsPlayerCharacter).Returns(true);
			actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
			actor.SetupGet(x => x.Location).Returns(Room.Object);
			actor.SetupGet(x => x.Id).Returns(Connections.Count + 100);
			actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
			actor.Setup(x => x.CanHear(Room.Object)).Returns(true);
			actor.Setup(x => x.CanSee(Room.Object, PerceiveIgnoreFlags.None)).Returns(true);
			Connections.Add(connection.Object);
			return actor;
		}

		internal void Advance(int seconds)
		{
			Time.Second += seconds;
			Beats.Raise(x => x.TenSecondHeartbeat += null, Array.Empty<object>());
		}
	}

	[TestMethod]
	public void Heartbeat_NoAudienceOrNoConfig_DoesNotScanRoomsOrWrite()
	{
		var world = new World();
		world.Advance(29);
		world.Game.VerifyGet(x => x.Connections, Times.Never);
		world.Advance(1);
		world.Game.VerifyGet(x => x.Connections, Times.Once);
		world.Game.VerifyGet(x => x.Rooms, Times.Never);
		world.Game.VerifyGet(x => x.Actors, Times.Never);
		Assert.IsNull(world.Saved);
		world.Data["AmbientEchoes"] = "off";
		world.Service.Reload();
		world.Advance(300);
		world.Game.VerifyGet(x => x.Connections, Times.Once);
	}

	[TestMethod]
	public void Heartbeat_PlayersShareOneMessage_DuplicatesAndOtherStatesExcluded()
	{
		var world = new World();
		List<string> first = [], second = [], excluded = [];
		world.Connect(first);
		world.Connections.Add(world.Connections[0]);
		world.Connect(second);
		foreach (var state in new[] { CharacterState.Sleeping, CharacterState.Dead, CharacterState.Unconscious, CharacterState.Stasis })
			world.Connect(excluded).SetupGet(x => x.State).Returns(state);
		world.Connect(excluded).SetupGet(x => x.RoomLayer).Returns(RoomLayer.Underwater);
		world.Connect(excluded).SetupGet(x => x.RoomLayer).Returns(RoomLayer.InAir);
		world.Connect(excluded).SetupGet(x => x.Combat).Returns(Mock.Of<ICombat>());
		world.Connect(excluded).SetupGet(x => x.IsPlayerCharacter).Returns(false);
		world.Connect(excluded).SetupGet(x => x.SubContext).Returns(Mock.Of<IControllable>());
		world.Connect(excluded).Setup(x => x.CanHear(world.Room.Object)).Returns(false);
		world.Connect(excluded);
		Mock.Get(world.Connections[^1]).SetupGet(x => x.State).Returns(ConnectionState.Closing);
		world.Connect(excluded);
		Mock.Get(world.Connections[^1].ControlPuppet).SetupGet(x => x.IsSensitiveInput).Returns(true);
		world.Service.Reload();
		world.Advance(30);
		Assert.HasCount(1, first);
		CollectionAssert.AreEqual(first, second);
		Assert.IsEmpty(excluded);
		Assert.IsFalse(string.IsNullOrEmpty(world.Saved));
		world.Advance(29);
		Assert.HasCount(1, first);
		world.Advance(1);
		Assert.HasCount(2, first);
		Assert.AreNotEqual(first[0], first[1]);
	}

	[TestMethod]
	public void WeatherGap_IsLocal_AndDiscardsRatherThanDefersAMissedPulse()
	{
		var world = new World();
		List<string> suppressed = [], other = [];
		world.Connect(suppressed);
		var different = new Mock<IRoom>();
		different.SetupGet(x => x.Zone).Returns(world.Zone);
		different.SetupGet(x => x.Areas).Returns([world.Area]);
		different.SetupGet(x => x.CurrentOverlay).Returns(world.Overlay.Object);
		different.Setup(x => x.GetOverlayFor(It.IsAny<IPerceiver>())).Returns(world.Overlay.Object);
		var remote = world.Connect(other);
		remote.SetupGet(x => x.Location).Returns(different.Object);
		remote.Setup(x => x.CanHear(different.Object)).Returns(true);
		world.Advance(24);
		world.Weather.Raise(x => x.WeatherEcho += null, world.Weather.Object, "Weather.");
		world.Advance(6);
		Assert.HasCount(1, other);
		Assert.IsEmpty(suppressed);
		world.Advance(15);
		Assert.IsEmpty(suppressed);
		world.Advance(15);
		Assert.HasCount(1, suppressed);
		Assert.HasCount(2, other);
	}

	[TestMethod]
	public void Cave_DoesNotLoseAPulseToWeatherOutside()
	{
		var world = new World();
		world.Overlay.SetupGet(x => x.OutdoorsType).Returns(RoomOutdoorsType.IndoorsNoLight);
		List<string> heard = [];
		world.Connect(heard);
		world.Advance(24);
		world.Weather.Raise(x => x.WeatherEcho += null, world.Weather.Object, "Weather.");
		world.Advance(6);
		Assert.HasCount(1, heard);
	}

	[TestMethod]
	public void Eligibility_OverlayAreaAndSightCheckedAgainstCurrentRoom()
	{
		var world = new World(Sources(Common.Replace("|-|", "|cave|"), Regional.Replace("|-|", "|cave|"),
			Local.Replace("|ear|", "|eye|"), Index + "\narea|18|41|North|North"));
		List<string> seen = [], blocked = [];
		world.Connect(seen);
		world.Connect(blocked).Setup(x => x.CanSee(world.Room.Object, PerceiveIgnoreFlags.None)).Returns(false);
		world.Connect(blocked).Setup(x => x.IlluminationSightDifficulty(world.Room.Object)).Returns(Difficulty.Impossible);
		world.Advance(30);
		CollectionAssert.AreEqual(new[] { "The rope creaks." }, seen);
		Assert.IsEmpty(blocked);
		world.Overlay.SetupGet(x => x.Package).Returns(Mock.Of<IRoomOverlayPackage>(x => x.Id == 42));
		world.Advance(30);
		world.Room.SetupGet(x => x.Areas).Returns([]);
		world.Overlay.SetupGet(x => x.Package).Returns(Mock.Of<IRoomOverlayPackage>(x => x.Id == 41));
		world.Advance(30);
		Assert.HasCount(1, seen);
		Assert.IsEmpty(blocked);
	}

	[TestMethod]
	public void Reload_UsesSavedClockAndHistoryWithoutDuplicatingHeartbeatSubscriptions()
	{
		var world = new World();
		List<string> heard = [];
		world.Connect(heard);
		world.Advance(30);
		var saved = world.Saved;
		Assert.IsNotNull(saved);
		world.Advance(10);
		world.Service.Reload();
		world.Service.Reload();
		world.Advance(19);
		Assert.HasCount(1, heard);
		world.Advance(1);
		Assert.HasCount(2, heard);
		Assert.AreNotEqual(heard[0], heard[1]);
		Assert.AreNotEqual(saved, world.Saved);
		world.Variables.Verify(x => x.SetValue(world.Zone, "ambientcycle", It.IsAny<IProgVariable>()), Times.Exactly(2));
	}

	[TestMethod]
	public void Edit_ChecksTextColumnBytesEvenWhenTheIndexIsDisabled()
	{
		var world = new World(Sources(index: "off"));
		Assert.IsNotNull(AmbientEchoService.CheckEdit(world.Game.Object, "AmbientEchoes.World", new string('é', 33000)));
		Assert.IsNotNull(AmbientEchoService.CheckEdit(world.Game.Object, "AmbientEchoes.World", "\U0001F30D"));
		Assert.IsNull(AmbientEchoService.CheckEdit(world.Game.Object, "AmbientEchoes.World", Common));
	}

	[TestMethod]
	public void Edit_ValidatesBeforeSavingAndRejectsUnregisteredState()
	{
		var world = new World();
		Assert.IsNull(AmbientEchoService.CheckEdit(world.Game.Object, "Help", "not a bank"));
		Assert.IsNull(AmbientEchoService.CheckEdit(world.Game.Object, "AmbientEchoes.World", Common));
		var message = AmbientEchoService.CheckEdit(world.Game.Object, "AmbientEchoes.World", "invalid");
		StringAssert.Contains(message!, "AmbientEchoes.World line 1");
		world.Variables.Setup(x => x.GetType(ProgVariableTypes.Zone, "ambientcycle")).Returns(ProgVariableTypes.Number);
		Assert.IsNotNull(AmbientEchoService.CheckEdit(world.Game.Object, "AmbientEchoes", Index));
	}
}
