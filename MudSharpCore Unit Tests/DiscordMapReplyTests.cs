#nullable enable

using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Discord;
using MudSharp.Framework;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DiscordMapReplyTests
{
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
