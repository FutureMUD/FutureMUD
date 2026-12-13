#nullable enable

using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Text;
using Discord_Bot;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Framework;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DiscordMapImageTests
{
	[TestMethod]
	public void Render_ConnectedBoxDrawing_HasNoGapsAndIgnoresNoWrapMarkers()
	{
		var map = $"{Telnet.BoldWhite.Colour}╔═╗{Telnet.NoWordWrap}\r\n║ ║{Telnet.NoWordWrap}\r\n╚═╝{Telnet.NoWordWrap}\r\n";
		using var png = DiscordMapImage.Render(map);
		Assert.IsNotNull(png);
		var image = ReadPng(png);
		Assert.AreEqual(40, image.Width);
		Assert.AreEqual(64, image.Height);
		Assert.AreEqual(0x000000u, image.Pixel(0, 0));
		Assert.AreEqual(0x000000u, image.Pixel(20, 32));

		// Spleen's double-stroked vertical walls join across both glyph boundaries.
		for (var y = 24; y <= 40; y++)
		{
			Assert.AreEqual(0xffffffu, image.Pixel(10, y));
			Assert.AreEqual(0xffffffu, image.Pixel(13, y));
		}

		// A horizontal stroke crosses the boundary between the straight glyph and right corner.
		Assert.AreEqual(0xffffffu, image.Pixel(23, 14));
		Assert.AreEqual(0xffffffu, image.Pixel(24, 14));
	}

	[TestMethod]
	public void Render_AnsiForegrounds_PreservesIndexedBoldAndTrueColour()
	{
		var map = $"{Telnet.Red.Colour}█{Telnet.BOLDBLUE}█{Telnet.RESETBOLD}█{Telnet.PINK}█" +
		          "\x1b[38;5;244m█\x1b[38;2;86;156;214m█\x1b[48;2;100;50;30m " +
		          $"{Telnet.RESET}█";
		using var png = DiscordMapImage.Render(map);
		Assert.IsNotNull(png);
		var image = ReadPng(png);

		Assert.AreEqual(0x800000u, image.Pixel(12, 16));
		Assert.AreEqual(0x0000ffu, image.Pixel(20, 16));
		Assert.AreEqual(0x000080u, image.Pixel(28, 16));
		Assert.AreEqual(0xd7afffu, image.Pixel(36, 16));
		Assert.AreEqual(0x808080u, image.Pixel(44, 16));
		Assert.AreEqual(0x569cd6u, image.Pixel(52, 16));
		Assert.AreEqual(0x000000u, image.Pixel(60, 16));
		Assert.AreEqual(0xe8e3dau, image.Pixel(68, 16));
	}

	[TestMethod]
	public void Render_MudClientPalette_MatchesTerrainIndicesAndMarkerColours()
	{
		uint[] palette =
		[
			0x000000, 0x800000, 0x008000, 0x808000, 0x000080, 0x800080, 0x008080, 0xc0c0c0,
			0x808080, 0xff0000, 0x00ff00, 0xffff00, 0x0000ff, 0xff00ff, 0x00ffff, 0xffffff
		];
		var map = new StringBuilder("█").AppendLine();
		for (var index = 0; index < palette.Length; index++)
		{
			map.Append($"\x1b[38;5;{index}m█");
		}

		map.AppendLine();
		for (var index = 0; index < palette.Length; index++)
		{
			var sgr = index < 8 ? 30 + index : 90 + index - 8;
			map.Append($"\x1b[{sgr}m█");
		}

		map.Append("\x1b[39m█");
		using var png = DiscordMapImage.Render(map.ToString());
		Assert.IsNotNull(png);
		var image = ReadPng(png);
		Assert.AreEqual(0xe8e3dau, image.Pixel(12, 16));
		Assert.AreEqual(0xe8e3dau, image.Pixel(12 + palette.Length * 8, 48));
		for (var index = 0; index < palette.Length; index++)
		{
			Assert.AreEqual(palette[index], image.Pixel(12 + index * 8, 32), $"Terrain colour {index}");
			Assert.AreEqual(palette[index], image.Pixel(12 + index * 8, 48), $"ANSI marker colour {index}");
		}
	}

	[TestMethod]
	public void Render_PlainMapBeyondDiscordTextLimit_FitsInOnePng()
	{
		var map = new StringBuilder("Map of the surrounds\n\n");
		for (var row = 0; row < 100; row++)
		{
			map.AppendLine(new string(row % 2 == 0 ? '-' : '|', 251) + Telnet.NoWordWrap);
		}

		map.Append("Legend:\n+ - a non-compass exit");
		using var png = DiscordMapImage.Render(map.ToString());
		Assert.IsNotNull(png);
		var image = ReadPng(png);
		Assert.AreEqual(2024, image.Width);
		Assert.AreEqual(1680, image.Height);
		Assert.IsTrue(png.Length < 256_000);
	}

	[TestMethod]
	public void Render_BoundsAndBlankInput_ReturnNoImage()
	{
		Assert.IsNull(DiscordMapImage.Render(Telnet.NoWordWrap + "  \r\n"));
		Assert.IsNull(DiscordMapImage.Render(new string(' ', 512) + "+"));
		Assert.IsNull(DiscordMapImage.Render(new string('\n', 128) + "+"));
	}

	private static PngPixels ReadPng(Stream png)
	{
		using var input = new BinaryReader(png, Encoding.ASCII, leaveOpen: true);
		CollectionAssert.AreEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, input.ReadBytes(8));
		Assert.AreEqual(13, BinaryPrimitives.ReadInt32BigEndian(input.ReadBytes(4)));
		Assert.AreEqual("IHDR", new string(input.ReadChars(4)));
		var width = BinaryPrimitives.ReadInt32BigEndian(input.ReadBytes(4));
		var height = BinaryPrimitives.ReadInt32BigEndian(input.ReadBytes(4));
		CollectionAssert.AreEqual(new byte[] { 8, 2, 0, 0, 0 }, input.ReadBytes(5));
		input.ReadUInt32(); // IHDR checksum.

		var compressedLength = BinaryPrimitives.ReadInt32BigEndian(input.ReadBytes(4));
		Assert.AreEqual("IDAT", new string(input.ReadChars(4)));
		using var compressed = new MemoryStream(input.ReadBytes(compressedLength));
		input.ReadUInt32(); // IDAT checksum.
		Assert.AreEqual(0, input.ReadInt32());
		Assert.AreEqual("IEND", new string(input.ReadChars(4)));
		Assert.AreEqual(0xae426082u, BinaryPrimitives.ReadUInt32BigEndian(input.ReadBytes(4)));

		var data = new byte[(width * 3 + 1) * height];
		using var zlib = new ZLibStream(compressed, CompressionMode.Decompress);
		zlib.ReadExactly(data);
		Assert.AreEqual(-1, zlib.ReadByte());
		return new PngPixels(width, height, data);
	}

	private sealed record PngPixels(int Width, int Height, byte[] Data)
	{
		public uint Pixel(int x, int y)
		{
			var index = y * (Width * 3 + 1) + 1 + x * 3;
			return (uint)(Data[index] << 16 | Data[index + 1] << 8 | Data[index + 2]);
		}
	}
}
