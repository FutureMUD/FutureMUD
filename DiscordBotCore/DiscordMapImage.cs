#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Discord_Bot;

internal static class DiscordMapImage
{
	private const int GlyphWidth = 8;
	private const int GlyphHeight = 16;
	private const int Padding = 8;
	private const int MaximumColumns = 512;
	private const int MaximumRows = 128;
	// Matches --text-main in the bundled MudClient output theme.
	private const uint DefaultForeground = 0xE8E3DA;
	private static readonly Lazy<Dictionary<int, byte[]>> Font = new(LoadFont);

	// Matches Ansi256SystemColors in MudClient's AnsiMxpParser.
	private static readonly uint[] SystemPalette =
	[
		0x000000, 0x800000, 0x008000, 0x808000, 0x000080, 0x800080, 0x008080, 0xC0C0C0,
		0x808080, 0xFF0000, 0x00FF00, 0xFFFF00, 0x0000FF, 0xFF00FF, 0x00FFFF, 0xFFFFFF
	];

	public static MemoryStream? Render(string map)
	{
		var cells = new List<Cell>();
		var columns = 0;
		var row = 0;
		var column = 0;
		var colour = new Foreground();
		for (var index = 0; index < map.Length;)
		{
			if (map[index] == '\x1b' && TryReadSgr(map.AsSpan(index), ref colour, out var consumed))
			{
				index += consumed;
				continue;
			}

			var glyph = Rune.TryGetRuneAt(map, index, out var rune) ? rune : Rune.ReplacementChar;
			index += glyph.Utf16SequenceLength;
			switch (glyph.Value)
			{
				case '\n':
					row++;
					column = 0;
					continue;
				case '\t':
					column = (column + 8) & ~7;
					continue;
			}

			// Includes the engine's per-line no-wrap marker and carriage returns.
			if (Rune.IsControl(glyph))
			{
				continue;
			}

			if (!Rune.IsWhiteSpace(glyph))
			{
				if (row >= MaximumRows || column >= MaximumColumns)
				{
					return null;
				}

				cells.Add(new Cell(glyph.Value, column, row, colour.Rgb));
				columns = Math.Max(columns, column + 1);
			}

			column++;
		}

		if (cells.Count == 0)
		{
			return null;
		}

		var rows = cells[^1].Row + 1;
		var width = columns * GlyphWidth + 2 * Padding;
		var height = rows * GlyphHeight + 2 * Padding;
		return DiscordMapPng.Encode(width, height, output => WritePixels(output, width, rows, cells));
	}

	private static void WritePixels(Stream output, int width, int rows, List<Cell> cells)
	{
		var font = Font.Value;
		var fallback = font['?'];
		var stride = 1 + width * 3; // One PNG filter byte per scanline.
		var pixels = new byte[stride * GlyphHeight];
		output.Write(pixels.AsSpan(0, stride * Padding));
		var cellIndex = 0;
		for (var row = 0; row < rows; row++)
		{
			Array.Clear(pixels);
			while (cellIndex < cells.Count && cells[cellIndex].Row == row)
			{
				var cell = cells[cellIndex++];
				var bitmap = font.GetValueOrDefault(cell.Glyph, fallback);
				var left = 1 + (Padding + cell.Column * GlyphWidth) * 3;
				for (var y = 0; y < GlyphHeight; y++)
				{
					var bits = bitmap[y];
					var pixel = y * stride + left;
					for (var mask = 0x80; mask > 0 && bits != 0; mask >>= 1, pixel += 3)
					{
						if ((bits & mask) == 0)
						{
							continue;
						}

						pixels[pixel] = (byte)(cell.Rgb >> 16);
						pixels[pixel + 1] = (byte)(cell.Rgb >> 8);
						pixels[pixel + 2] = (byte)cell.Rgb;
						bits ^= (byte)mask;
					}
				}
			}

			output.Write(pixels);
		}

		Array.Clear(pixels);
		output.Write(pixels.AsSpan(0, stride * Padding));
	}

	private static Dictionary<int, byte[]> LoadFont()
	{
		using var resource = typeof(DiscordMapImage).Assembly.GetManifestResourceStream("DiscordMapFont") ??
		                     throw new InvalidOperationException("The embedded Discord map font is missing.");
		using var reader = new StreamReader(resource);
		var font = new Dictionary<int, byte[]>();
		while (reader.ReadLine() is { } line)
		{
			var separator = line.IndexOf(':');
			if (line.StartsWith('#') || separator < 0)
			{
				continue;
			}

			var codepoint = int.Parse(line.AsSpan(0, separator), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			font.Add(codepoint, Convert.FromHexString(line.AsSpan(separator + 1)));
		}

		return font;
	}

	private static bool TryReadSgr(ReadOnlySpan<char> text, ref Foreground colour, out int consumed)
	{
		consumed = 0;
		if (text.Length < 3 || text[1] != '[')
		{
			return false;
		}

		var end = 2;
		while (end < text.Length && (char.IsAsciiDigit(text[end]) || text[end] == ';'))
		{
			end++;
		}

		if (end == text.Length || text[end] != 'm')
		{
			return false;
		}

		consumed = end + 1;
		var parameters = text[2..end];
		do
		{
			switch (ReadSgrParameter(ref parameters, 0))
			{
				case 0:
					colour = new Foreground();
					break;
				case 1:
					colour.Bold = true;
					break;
				case 22:
					colour.Bold = false;
					break;
				case >= 30 and <= 37 and var basic:
					colour.BasicIndex = basic - 30;
					break;
				case 39:
					colour.SetRgb(DefaultForeground);
					break;
				case >= 90 and <= 97 and var bright:
					colour.SetRgb(SystemPalette[bright - 90 + 8]);
					break;
				case (38 or 48 or 58) and var extended:
					var rgb = ReadExtendedColour(ref parameters);
					if (extended == 38 && rgb.HasValue)
					{
						colour.SetRgb(rgb.Value);
					}
					break;
			}
		} while (!parameters.IsEmpty);

		return true;
	}

	private static int ReadSgrParameter(ref ReadOnlySpan<char> parameters, int emptyValue = -1)
	{
		var separator = parameters.IndexOf(';');
		var token = separator < 0 ? parameters : parameters[..separator];
		parameters = separator < 0 ? [] : parameters[(separator + 1)..];
		return token.IsEmpty ? emptyValue :
			int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : -1;
	}

	private static uint? ReadExtendedColour(ref ReadOnlySpan<char> parameters)
	{
		switch (ReadSgrParameter(ref parameters))
		{
			case 2:
				var red = ReadSgrParameter(ref parameters);
				var green = ReadSgrParameter(ref parameters);
				var blue = ReadSgrParameter(ref parameters);
				return (uint)(red | green | blue) <= 255 ? (uint)(red << 16 | green << 8 | blue) : null;
			case 5:
				var index = ReadSgrParameter(ref parameters);
				return (uint)index <= 255 ? IndexedColour(index) : null;
			default:
				return null;
		}
	}

	private static uint IndexedColour(int index)
	{
		if (index < SystemPalette.Length)
		{
			return SystemPalette[index];
		}

		if (index >= 232)
		{
			return (uint)(8 + (index - 232) * 10) * 0x010101u;
		}

		index -= 16;
		return Level(index / 36) << 16 | Level(index / 6 % 6) << 8 | Level(index % 6);

		static uint Level(int value) => value == 0 ? 0 : (uint)(55 + 40 * value);
	}

	private struct Foreground()
	{
		public int BasicIndex = -1;
		public bool Bold;
		private uint _rgb = DefaultForeground;

		public readonly uint Rgb => BasicIndex < 0 ? _rgb : SystemPalette[BasicIndex + (Bold ? 8 : 0)];

		public void SetRgb(uint rgb)
		{
			BasicIndex = -1;
			_rgb = rgb;
		}
	}

	private readonly record struct Cell(int Glyph, int Column, int Row, uint Rgb);
}
