#nullable enable

using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;

namespace Discord_Bot;

internal static class DiscordMapPng
{
	private static readonly uint[] CrcTable = CreateCrcTable();

	public static MemoryStream Encode(int width, int height, Action<Stream> writePixels)
	{
		using var compressed = new MemoryStream();
		using (var zlib = new ZLibStream(compressed, CompressionLevel.Fastest, leaveOpen: true))
		{
			writePixels(zlib);
		}

		var png = new MemoryStream();
		png.Write([137, 80, 78, 71, 13, 10, 26, 10]);
		Span<byte> header = stackalloc byte[13];
		header.Clear();
		BinaryPrimitives.WriteInt32BigEndian(header, width);
		BinaryPrimitives.WriteInt32BigEndian(header[4..], height);
		header[8] = 8; // Bits per channel.
		header[9] = 2; // Truecolour RGB.
		WriteChunk(png, "IHDR"u8, header);
		WriteChunk(png, "IDAT"u8, compressed.GetBuffer().AsSpan(0, (int)compressed.Length));
		WriteChunk(png, "IEND"u8, []);
		png.Position = 0;
		return png;
	}

	private static void WriteChunk(Stream png, ReadOnlySpan<byte> type, ReadOnlySpan<byte> data)
	{
		Span<byte> word = stackalloc byte[4];
		BinaryPrimitives.WriteInt32BigEndian(word, data.Length);
		png.Write(word);
		png.Write(type);
		png.Write(data);
		var crc = UpdateCrc(UpdateCrc(uint.MaxValue, type), data) ^ uint.MaxValue;
		BinaryPrimitives.WriteUInt32BigEndian(word, crc);
		png.Write(word);
	}

	private static uint UpdateCrc(uint crc, ReadOnlySpan<byte> bytes)
	{
		foreach (var value in bytes)
		{
			crc = CrcTable[(byte)(crc ^ value)] ^ (crc >> 8);
		}

		return crc;
	}

	private static uint[] CreateCrcTable()
	{
		var table = new uint[256];
		for (var index = 0; index < table.Length; index++)
		{
			var crc = (uint)index;
			for (var bit = 0; bit < 8; bit++)
			{
				crc = (crc >> 1) ^ ((crc & 1) == 0 ? 0 : 0xEDB88320u);
			}

			table[index] = crc;
		}

		return table;
	}
}
