#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Discord;
using MudSharp.Economy;
using MudSharp.Framework;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DiscordMapReplyTests
{
	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, false)]
	[DataRow(true, true)]
	public void GenerateMap_CentrePlayerMarkerReflectsTheRoomOccupants(bool hasCharacter, bool isPlayerCharacter)
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Banks).Returns(new All<IBank>());
		world.SetupGet(x => x.AuctionHouses).Returns(new All<IAuctionHouse>());
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Gameworld).Returns(world.Object);
		room.SetupGet(x => x.Id).Returns(2);
		room.SetupGet(x => x.Characters).Returns(hasCharacter
			? [Mock.Of<ICharacter>(x => x.IsPlayerCharacter == isPlayerCharacter)] : []);
		room.Setup(x => x.GetFriendlyReference(It.IsAny<IPerceiver>())).Returns("Messhall [#2]");
		room.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(Mock.Of<ITerrain>(x => x.TerrainANSIColour == "15"));

		var map = DiscordConnection.GenerateMap(room.Object, Mock.Of<IAccount>(), 1);
		var legend = map.IndexOf("Legend:", StringComparison.Ordinal);
		Assert.IsTrue(legend > 0);
		Assert.AreEqual(isPlayerCharacter, map[..legend].Contains(Telnet.BoldPink.Colour + "P", StringComparison.Ordinal));
	}

	[TestMethod]
	[DataRow(int.MinValue, 1)]
	[DataRow(80, 5)]
	[DataRow(200, 17)]
	[DataRow(int.MaxValue, 25)]
	public void GetDiscordMapRoomWidth_BoundsAndCentresTheMap(int lineLength, int width)
	{
		Assert.AreEqual(width, DiscordConnection.GetDiscordMapRoomWidth(lineLength));
	}

	[TestMethod]
	public void BuildAnsiMapReply_OversizedUnicodeMap_RendersASmallerCompleteMap()
	{
		var widths = new List<int>();
		var completeMap = Telnet.BoldWhite.Colour + "╔══╗\r\n╚══╝\r\n" + Telnet.RESETALL;
		var reply = DiscordConnection.BuildAnsiMapReply(42, 5, width =>
		{
			widths.Add(width);
			return width == 5 ? new string('═', 24_000) : completeMap;
		});

		CollectionAssert.AreEqual(new[] { 5, 3 }, widths);
		Assert.AreEqual("request 42 mapansi " + completeMap, reply);
		Assert.IsTrue(DiscordBridgeProtocol.EncodeFrame(reply).Length <= DiscordBridgeProtocol.MaximumPayloadBytes + 8);
	}

	[TestMethod]
	public void BuildAnsiMapReply_MinimumMapStillTooLarge_ReturnsAnError()
	{
		Assert.AreEqual("request 42 maptoolarge", DiscordConnection.BuildAnsiMapReply(42, 1,
			_ => new string('x', DiscordBridgeProtocol.MaximumPayloadBytes)));
	}
}
