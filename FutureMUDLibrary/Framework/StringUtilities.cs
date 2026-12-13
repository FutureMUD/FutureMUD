using Castle.DynamicProxy.Contributors;
using MudSharp.Accounts;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Communication.Language;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.NPC;
using MudSharp.RPG.Checks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MudSharp.Framework
{
    public static partial class StringUtilities
    {
        public static string HMark = " \x1B[1;33m-\x1B[0;39m ";
        public static string Indent = "   ";

        /// <summary>
        /// Form is #N, e.g. #2, #F, #0
        /// </summary>
        private static readonly Regex _substituteANSIColourRegex = new(@"(?<=(?:##){0,})#([0-9A-O#])", RegexOptions.IgnoreCase);
        /// <summary>
        /// Form is #`r;g;b; for example #`156;220;254;
        /// </summary>
        private static readonly Regex _substituteANSIColourRGBRegex = new(@"(?<=(?:##){0,})#`(?<red>[0-9]+);(?<green>[0-9]+);(?<blue>[0-9]+);", RegexOptions.IgnoreCase);
        private static readonly Regex _stripANSIRegex = new(@"\e\[(.*?)m");
        // Form is: writing{language,script,style=???,colour=???,skill>???|minskill>???}{text if can understand}{optional text if can't understand}
        private static readonly Regex LanguageReplacementRegex = new(@"writing\{(?<details>[a-z0-9 ,><=\.\-]+)\}\{(?<text>[^}]+)\}(?:\{(?<alt>[^}]+)\}){0,1}", RegexOptions.IgnoreCase);
		private static readonly Regex SignedLanguageReplacementRegex = new(@"sign\{(?<details>[a-z0-9 ,><=\.\-]+)\}\{(?<text>[^}]+)\}(?:\{(?<alt>[^}]+)\}){0,1}", RegexOptions.IgnoreCase);
        private static readonly Regex LanguageReplacementAttributeRegex = new(@"(?<attr>[a-z0-9 \-]+)(?<operator>[=><]+)(?<value>[a-z0-9 -]+)", RegexOptions.IgnoreCase);
        private static readonly Regex CheckReplacementRegex = new(@"check\{(?<trait>[^,]+),(?<difficulty>[0-9\.\,]+)\}\{(?<text>[^}]*)\}(?:\{(?<alt>[^}]*)\})?", RegexOptions.IgnoreCase);
        /// <summary>
        /// This function produces an ascii-text table surrounding the supplied data
        /// </summary>
        /// <param name="data">An IEnumerable of rows, each containing an IEnumerable of string column data</param>
        /// <param name="header">An IEnumerable of column heading strings</param>
        /// <param name="voyeur">The person viewing the table</param>
        /// <param name="colour">The ANSIColour to be applied to the ascii table dividers, if colour is being used. Otherwise null.</param>
        /// <param name="truncatableColumnIndex">The index of the column that is preferred to be the one truncated. If not specified, defaults to the longest one.</param>
        /// <param name="denseTable">Get rid of the spaces around values in the table to make it denser</param>
        /// <returns>An ascii text representation of a table containing the specified data</returns>
        public static string GetTextTable(IEnumerable<IEnumerable<string>> data, IEnumerable<string> header, IHaveAccount voyeur,
            ANSIColour colour = null, int truncatableColumnIndex = -1, bool denseTable = false)
        {
            return GetTextTable(data, header, voyeur.Account.LineFormatLength, colour != null, colour,
                truncatableColumnIndex, voyeur.Account.UseUnicode, denseTable);
        }

        /// <summary>
        ///     This function produces an ascii-text table surrounding the supplied data
        /// </summary>
        /// <param name="data">An IEnumerable of rows, each containing an IEnumerable of string column data</param>
        /// <param name="header">An IEnumerable of column heading strings</param>
        /// <param name="maxwidth">The maximum width of the table - if the table width would exceed this, columns will be truncated</param>
        /// <param name="bColourTable">Specifies whether the ascii representing the table dividers is to be coloured</param>
        /// <param name="colour">The ANSIColour to be applied to the ascii table dividers, if colour is being used. Otherwise null.</param>
        /// <param name="truncatableColumnIndex">The index of the column that is preferred to be the one truncated. If not specified, defaults to the longest one.</param>
        /// <param name="unicodeTable">Use unicode table characters instead of ASCII ones</param>
        /// <param name="denseTable">Get rid of the spaces around values in the table to make it denser</param>
        /// <returns>An ascii text representation of a table containing the specified data</returns>
        public static string GetTextTable(IEnumerable<IEnumerable<string>> data, IEnumerable<string> header,
        int maxwidth, bool bColourTable = true, ANSIColour colour = null, int truncatableColumnIndex = -1, bool unicodeTable = false, bool denseTable = false)
        {
            StringBuilder sb = new();

            if (bColourTable && (colour == null))
            {
                colour = Telnet.Green;
            }

            var paddingWidth = denseTable ? 0 : 2;
            List<string> headerList = header.Select(x => x ?? string.Empty).ToList();
            List<int> columnWidths = headerList.Select(x => x.RawTextLength()).ToList();
            List<List<string>> dataList = data
                .Select(row => row?.Select(x => x ?? string.Empty).ToList() ?? new List<string>())
                .ToList();
            int tableCharacterWidth = headerList.Count + 1;
            int truncateLength = -1;

            foreach (List<string> row in dataList)
            {
                for (var i = 0; i < Math.Min(row.Count, columnWidths.Count); i++)
                {
                    columnWidths[i] = Math.Max(row[i].RawTextLength(), columnWidths[i]);
                }
            }

            int tableWidth = columnWidths.Sum(x => x + paddingWidth) + tableCharacterWidth;
            if (tableWidth > maxwidth && columnWidths.Count > 0)
            {
                if (truncatableColumnIndex < 0 || truncatableColumnIndex >= columnWidths.Count)
                {
                    truncatableColumnIndex = columnWidths
                        .Select((width, index) => (Index: index, Width: width))
                        .FirstMax(x => x.Width)
                        .Index;
                }

                truncateLength = columnWidths[truncatableColumnIndex] -
                                 (tableWidth - maxwidth) - 2;
                if (truncateLength < 5)
                {
                    truncateLength = -1;
                }
                else
                {
                    columnWidths[truncatableColumnIndex] = truncateLength;
                }
            }

            string FormatRoom(string value, int columnIndex, int columnWidth)
            {
                if ((truncateLength != -1) && (columnIndex == truncatableColumnIndex) &&
                    (value.RawTextLength() > truncateLength))
                {
                    value = value.StripMXP().RawTextSubstring(0, truncateLength - 3) + "..." + Telnet.RESETALL;
                }

                return value
                    .RawTextPadLeft(value.RawTextLength() + (denseTable ? 0 : 1))
                    .RawTextPadRight(columnWidth + paddingWidth);
            }

            string ulsep = $"{(bColourTable ? colour.ToString() : "")}{(unicodeTable ? "╔" : "+")}";
            string ursep = $"{(unicodeTable ? "╗" : "+")}{(bColourTable ? colour.Reset() : "")}";
            string llsep = $"{(bColourTable ? colour.ToString() : "")}{(unicodeTable ? "╚" : "+")}";
            string lrsep = $"{(unicodeTable ? "╝" : "+")}{(bColourTable ? colour.Reset() : "")}";
            string lmsep = $"{(bColourTable ? colour.ToString() : "")}{(unicodeTable ? "╠" : "+")}";
            string rmsep = $"{(bColourTable ? colour.ToString() : "")}{(unicodeTable ? "╣" : "+")}";
            string topsep = $"{(unicodeTable ? "╦" : "+")}";
            string midsep = $"{(unicodeTable ? "╬" : "+")}";
            string bottomsep = $"{(unicodeTable ? "╩" : "+")}";
            char horizontal = unicodeTable ? '═' : '-';
            string vertical = $"{(bColourTable ? colour.ToString() : "")}{(unicodeTable ? "║" : "|")}{(bColourTable ? colour.Reset() : "")}";

            StringBuilder topseparator = new(ulsep);
            StringBuilder midseparator = new(lmsep);
            StringBuilder bottomseparator = new(llsep);
            StringBuilder headertext = new(vertical);

            for (var colIndex = 0; colIndex < columnWidths.Count; colIndex++)
            {
                int columnWidth = columnWidths[colIndex];
                topseparator.Append(new string(horizontal, columnWidth + paddingWidth));
                topseparator.Append(colIndex == columnWidths.Count - 1 ? ursep : topsep);
                midseparator.Append(new string(horizontal, columnWidth + paddingWidth));
                midseparator.Append(colIndex == columnWidths.Count - 1 ? rmsep : midsep);
                bottomseparator.Append(new string(horizontal, columnWidth + paddingWidth));
                bottomseparator.Append(colIndex == columnWidths.Count - 1 ? lrsep : bottomsep);
                headertext.Append(FormatRoom(headerList[colIndex], colIndex, columnWidth));
                headertext.Append(vertical);
            }

            if (bColourTable)
            {
                topseparator.Append(colour.Reset());
                midseparator.Append(colour.Reset());
                bottomseparator.Append(colour.Reset());
            }

            sb.AppendLine(topseparator.ToString().NoWrap());
            sb.AppendLine(headertext.ToString().NoWrap());
            sb.AppendLine(midseparator.ToString().NoWrap());

            foreach (List<string> row in dataList)
            {
                StringBuilder line = new(vertical.NoWrap());
                for (var colIndex = 0; colIndex < columnWidths.Count; colIndex++)
                {
                    string value = row.Count > colIndex ? row[colIndex] : "";
                    line.Append(FormatRoom(value, colIndex, columnWidths[colIndex]));
                    line.Append(vertical);
                }

                sb.AppendLine(line.ToString());
            }

            if (dataList.Count == 0)
            {
                StringBuilder line = new(vertical.NoWrap());
                for (var colIndex = 0; colIndex < columnWidths.Count; colIndex++)
                {
                    line.Append(FormatRoom("", colIndex, columnWidths[colIndex]));
                    line.Append(vertical);
                }
                sb.AppendLine(line.ToString());
            }

            sb.AppendLine(bottomseparator.ToString().NoWrap());
            return sb.ToString();
        }

        /// <summary>
        ///     Parses the string for colours specified using pound symbols and hexadecimal identifiers (e.g. #5a tall man#0) and
        ///     replaces them with ANSI colour sequences
        /// </summary>
        public static string SubstituteANSIColour(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            input = _substituteANSIColourRGBRegex.Replace(input, match =>
            {
                if (!byte.TryParse(match.Groups["red"].Value, out var red) ||
                    !byte.TryParse(match.Groups["green"].Value, out var green) ||
                    !byte.TryParse(match.Groups["blue"].Value, out var blue))
                {
                    return match.Value;
                }

                return $"\x1b[38;2;{red};{green};{blue}m";
            });

            return _substituteANSIColourRegex.Replace(input, match =>
            {
                switch (match.Groups[1].Value.ToLowerInvariant())
                {
                    case "0":
                        return Telnet.RESETALL;
                    case "1":
                        return Telnet.Red.ToString();
                    case "2":
                        return Telnet.Green.ToString();
                    case "3":
                        return Telnet.Yellow.ToString();
                    case "4":
                        return Telnet.Blue.ToString();
                    case "5":
                        return Telnet.Magenta.ToString();
                    case "6":
                        return Telnet.Cyan.ToString();
                    case "7":
                        return Telnet.BoldBlack.ToString();
                    case "8":
                        return Telnet.Orange.ToString();
                    case "9":
                        return Telnet.Red.Bold;
                    case "a":
                        return Telnet.Green.Bold;
                    case "b":
                        return Telnet.Yellow.Bold;
                    case "c":
                        return Telnet.Blue.Bold;
                    case "d":
                        return Telnet.Magenta.Bold;
                    case "e":
                        return Telnet.Cyan.Bold;
                    case "f":
                        return Telnet.White.Bold;
                    case "g":
                        return Telnet.Orange.Bold;
                    case "h":
                        return Telnet.Pink.Bold;
                    case "i":
                        return Telnet.Pink.ToString();
                    case "j":
                        return Telnet.FunctionYellow.ToString();
                    case "k":
                        return Telnet.VariableGreen.ToString();
                    case "l":
                        return Telnet.KeywordBlue.ToString();
                    case "m":
                        return Telnet.VariableCyan.ToString();
                    case "n":
                        return Telnet.TextRed.ToString();
                    case "o":
                        return Telnet.KeywordPink.ToString();
                    case "#":
                        return "#";
                    default:
                        return match.Groups[1].Value;
                }
            }
            );
        }

        /// <summary>
        /// Removes recognised ANSI colour escape sequences. The conditional overload returns unchanged input when strip is false.
        /// </summary>
        public static string StripANSIColour(this string input)
        {
            return _stripANSIRegex.Replace(input, string.Empty);
        }

        /// <summary>
        /// Removes recognised ANSI colour escape sequences. The conditional overload returns unchanged input when strip is false.
        /// </summary>
        public static string StripANSIColour(this string input, bool strip)
        {
            return strip ? input.StripANSIColour() : input;
        }

        /// <summary>
        /// Parses text looking for patterns like check{trait,minvalue}{you only live once}{something you don't understand}, and shows the appropriate text depending on the value of the trait.
        /// </summary>
        /// <param name="text">The text that is being parsed for pattern matching</param>
        /// <param name="voyeur">The observer for whom the language should be parsed</param>
        /// <param name="gameworld">The Gameworld for the perceiver</param>
        /// <returns>A parsed string with the appropriate marked up text for the voyeur</returns>
        public static string SubstituteCheckTrait(this string text, IPerceiver voyeur, IFuturemud gameworld)
        {
            IPerceivableHaveTraits pht = voyeur as IPerceivableHaveTraits;
            text = CheckReplacementRegex.Replace(text, match =>
            {
                if (pht is null)
                {
                    return match.Groups["text"].Value;
                }

                ITraitDefinition trait = gameworld.Traits.GetByIdOrName(match.Groups["trait"].Value);
                if (trait is null)
                {
                    return match.Groups["text"].Value;
                }

                if (!double.TryParse(match.Groups["difficulty"].Value, out double value))
                {
                    return match.Groups["text"].Value;
                }

                if (pht.TraitValue(trait, TraitBonusContext.None) >= value)
                {
                    return match.Groups["text"].Value;
                }

                return match.Groups["alt"].Value ?? string.Empty;
            });
            return text;
        }

		/// <summary>Renders trait, writing and signing markup for a public room description using only the fallback text.</summary>
		public static string SubstitutePublicRoomDetails(this string text)
		{
			text = CheckReplacementRegex.Replace(text, match => match.Groups["alt"].Value);
			text = LanguageReplacementRegex.Replace(text, match => match.Groups["alt"].Value);
			return SignedLanguageReplacementRegex.Replace(text, match => match.Groups["alt"].Value);
		}

		/// <summary>
		/// Parses visual depictions of signing, for example sign{ASL}{an open hand moves forward}{an unfamiliar hand sign}.
		/// An optional known variety and minskill attribute may follow the language name.
		/// </summary>
		public static string SubstituteSignedLanguage(this string text, IPerceiver voyeur, IFuturemud gameworld)
		{
			var languagePerceiver = voyeur as IHaveLanguage;
			return SignedLanguageReplacementRegex.Replace(text, match =>
			{
				var split = match.Groups["details"].Value
					.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
				if (split.Length == 0 || languagePerceiver is null)
				{
					return match.Groups["alt"].Value.IfNullOrWhiteSpace(match.Groups["text"].Value);
				}

				var language = long.TryParse(split[0], out var id)
					? gameworld.SignedLanguages.Get(id)
					: gameworld.SignedLanguages.GetByName(split[0]);
				if (language is null)
				{
					return match.Groups["text"].Value;
				}

				ISignedLanguageVariety variety = null;
				var requiredSkill = 0.0;
				foreach (var detail in split.Skip(1))
				{
					var attribute = LanguageReplacementAttributeRegex.Match(detail);
					if (attribute.Success && attribute.Groups["attr"].Value.EqualToAny("skill", "minskill"))
					{
						double.TryParse(attribute.Groups["value"].Value, out requiredSkill);
						continue;
					}
					variety ??= language.Varieties.FirstOrDefault(x => x.Name.EqualTo(detail));
				}

				var knownLanguage = languagePerceiver.SignedLanguages.Contains(language)
					? language
					: languagePerceiver.SignedLanguages
						.Where(x => x.MutualIntelligability(language) != Difficulty.Impossible)
						.OrderBy(x => x.MutualIntelligability(language))
						.FirstOrDefault();
				var alternateText = match.Groups["alt"].Value.IfNullOrWhiteSpace("an unfamiliar hand sign");
				if (knownLanguage is null ||
				    (languagePerceiver.GetTrait(knownLanguage.LinkedTrait)?.Value ?? -1.0) < requiredSkill)
				{
					return alternateText.FluentTagMXP("send", "href='look' hint='Signed Language: Unknown'");
				}

				var varietyHint = variety is null
					? string.Empty
					: languagePerceiver.SignedLanguageVarieties.Contains(variety)
						? $", Variety: {variety.Name}"
						: ", Variety: Unfamiliar";
				return match.Groups["text"].Value.FluentTagMXP("send",
					$"href='look' hint='Signed Language: {language.Name}{varietyHint}'");
			});
		}

        /// <summary>
        /// Parses text looking for patterns like writing{english,latin}{you only live once}{something you don't understand}, and interprets them contextually as written language for the perceiver.
        /// </summary>
        /// <param name="text">The text that is being parsed for pattern matching</param>
        /// <param name="voyeur">The observer for whom the language should be parsed</param>
        /// <param name="gameworld">The Gameworld for the perceiver</param>
        /// <returns>A parsed string with the appropriate marked up text for the voyeur</returns>
        public static string SubstituteWrittenLanguage(this string text, IPerceiver voyeur, IFuturemud gameworld)
        {
            IHaveLanguage languagePerceiver = voyeur as IHaveLanguage;

            text = LanguageReplacementRegex.Replace(text, match =>
            {
                string[] split = match.Groups["details"].Value.Split(',');
                if (split.Length < 2 || languagePerceiver == null)
                {
                    return match.Groups["text"].Value;
                }

                ILanguage language = long.TryParse(split[0], out long value) ? gameworld.Languages.Get(value) : gameworld.Languages.GetByName(split[0]);
                if (language == null)
                {
                    return match.Groups["text"].Value;
                }

                IScript script = long.TryParse(split[1], out value) ? gameworld.Scripts.Get(value) : gameworld.Scripts.GetByName(split[1]);
                if (script == null)
                {
                    return match.Groups["text"].Value;
                }

                double requiredSkill = 0.0;
                WritingStyleDescriptors style = (WritingStyleDescriptors)gameworld.GetStaticInt("DefaultWritingStyleInText");
                Form.Colour.IColour colour = gameworld.Colours.Get(gameworld.GetStaticLong("DefaultWritingColourInText"));
                bool defaultStyleChanged = false;
                foreach (string item in split.Skip(2))
                {
                    Match im = LanguageReplacementAttributeRegex.Match(item);
                    if (!im.Success)
                    {
                        continue;
                    }

                    switch (im.Groups["attr"].Value.ToLowerInvariant())
                    {
                        case "skill":
                        case "minskill":
                            double.TryParse(im.Groups["value"].Value, out requiredSkill);
                            continue;
                        case "style":
                            if (!defaultStyleChanged)
                            {
                                style = WritingStyleDescriptors.None;
                                defaultStyleChanged = true;
                            }
                            style ^= WritingStyleDescriptors.None.Parse(im.Groups["value"].Value);
                            continue;
                        case "colour":
                        case "color":
                            colour = long.TryParse(im.Groups["value"].Value, out value) ? gameworld.Colours.Get(value) : gameworld.Colours.GetByName(im.Groups["value"].Value);
                            continue;
                        default:
                            continue;
                    }
                }

                string altText = match.Groups["alt"].Value;
                if (string.IsNullOrWhiteSpace(altText))
                {
                    altText = gameworld.GetStaticString("DefaultAlternateTextValue");
                }
                if (languagePerceiver.Languages.Contains(language) && languagePerceiver.Scripts.Contains(script))
                {
                    if ((languagePerceiver.GetTrait(language.LinkedTrait)?.Value ?? -1.0) >= requiredSkill)
                    {
                        return match.Groups["text"].Value.FluentTagMXP("send", $"href='look' hint='Language: {language.Name}, Script: {script.KnownScriptDescription}, Style: {style.Describe()}, Colour: {colour.Name}'");
                    }

                    return altText.FluentTagMXP("send", $"href='look' hint='Language: {language.Name}, Script: {script.KnownScriptDescription}, Style: {style.Describe()}, Colour: {colour.Name}. Skill not high enough to understand.'");
                }

                if (languagePerceiver.Scripts.Contains(script))
                {
                    return altText.FluentTagMXP("send", $"href='look' hint='Language: Unknown, Script: {script.KnownScriptDescription}, Style: {style.Describe()}, Colour: {colour.Name}'");
                }

                return altText.FluentTagMXP("send", $"href='look' hint='Language: Unknown, Script: {script.UnknownScriptDescription}, Style: {style.Describe()}, Colour: {colour.Name}'");
            });

            return text.SubstituteSignedLanguage(voyeur, gameworld);
        }

        public static string DrawMap(IPerceiver actor, StaffRoomMap map, int maximumDetails = 24)
        {
            StringBuilder sb = new();
            sb.AppendLine($"Map of the surrounds of {map.Centre.GetFriendlyReference(actor)}");
            sb.AppendLine();
            bool unicode = actor.Account.UseUnicode;
            int width = map.Width;
            var clashMarker = (unicode ? "¢" : "!").Colour(Telnet.BoldRed);
            var risingDiagonal = unicode ? '╱' : '/';
            var fallingDiagonal = unicode ? '╲' : '\\';
            var crossedDiagonals = unicode ? '╳' : 'X';
            var banks = map.Centre.Gameworld.Banks.SelectMany(bank => bank.BranchLocations).Select(room => room.Id).ToHashSet();
            var auctionHouses = map.Centre.Gameworld.AuctionHouses.Where(house => house.AuctionHouseRoom is not null)
                .Select(house => house.AuctionHouseRoom.Id).ToHashSet();
            bool showsBank = false, showsAuctionHouse = false, showsShop = false, showsHostiles = false;
            bool showsDiagonals = false, showsDoorway = false;

            static char DoorMarker(IRoomExit exit)
            {
                if (!exit.Exit.AcceptsDoor)
                {
                    return ' ';
                }

                return exit.Exit.Door switch
                {
                    null => '.',
                    { IsOpen: true } => 'O',
                    { IsLocked: true } => 'L',
                    _ => 'C'
                };
            }

            void DrawDoorBadge(char marker)
            {
                showsDoorway |= marker == '.';
                sb.Append(Telnet.RESETALL);
                sb.Append((marker == 'L' ? Telnet.Red : Telnet.Yellow).Colour);
                sb.Append(marker);
                sb.Append(Telnet.BoldWhite.Colour);
            }

            void DrawPassage(IRoomExit exit, string wall, bool horizontal)
            {
                if (exit is null)
                {
                    sb.Append(horizontal ? wall + wall + wall : wall);
                    return;
                }

                var marker = DoorMarker(exit);
                if (marker is ' ' or '.')
                {
                    showsDoorway |= marker == '.';
                    sb.Append(marker, horizontal ? 3 : 1);
                    return;
                }

                if (horizontal)
                {
                    sb.Append(wall);
                }
                DrawDoorBadge(marker);
                if (horizontal)
                {
                    sb.Append(wall);
                }
            }

            bool HasTwoWayExit(int x, int y, CardinalDirection direction) =>
                map.ExitsAcross(x, y, direction) is { Outbound: not null, Inbound: not null };

            void DrawDiagonalBadge(int x, int y, CardinalDirection direction)
            {
                var (outbound, inbound) = map.ExitsAcross(x, y, direction);
                if (outbound is null)
                {
                    sb.Append(' ');
                    return;
                }

                var marker = DoorMarker(outbound);
                if (marker != ' ')
                {
                    showsDiagonals = true;
                    DrawDoorBadge(marker);
                    return;
                }

                if (inbound is null)
                {
                    showsDiagonals = true;
                    sb.Append(Telnet.BoldWhite.Colour);
                    sb.Append(direction is CardinalDirection.NorthEast or CardinalDirection.SouthWest
                        ? risingDiagonal
                        : fallingDiagonal);
                    return;
                }

                sb.Append(' ');
            }

            void DrawTopLine(int x, int y)
            {
                var room = map.RoomAt(x, y);

                bool westernBorder = map.RoomAt(x - 1, y) is null;
                bool northernBorder = map.RoomAt(x, y - 1) is null;
                bool northwestBorder = map.RoomAt(x - 1, y - 1) is null;

                var rises = HasTwoWayExit(x - 1, y, CardinalDirection.NorthEast);
                var falls = HasTwoWayExit(x - 1, y - 1, CardinalDirection.SouthEast);
                if (rises || falls)
                {
                    showsDiagonals = true;
                    sb.Append(Telnet.BoldWhite.Colour);
                    sb.Append(rises && falls ? crossedDiagonals : rises ? risingDiagonal : fallingDiagonal);
                }
                else if (room is null)
                {
                    if (westernBorder && northernBorder && northwestBorder)
                    {
                        sb.Append(" ");
                    }
                    else
                    {
                        sb.Append(Telnet.BoldWhite.Colour);
                        if (unicode)
                        {
                            if (northernBorder && westernBorder)
                            {
                                sb.Append("╝");
                            }
                            else if (northernBorder && northwestBorder)
                            {
                                sb.Append("╗");
                            }
                            else if (westernBorder && northwestBorder)
                            {
                                sb.Append("╚");
                            }
                            else if (westernBorder)
                            {
                                sb.Append("╩");
                            }
                            else if (northernBorder)
                            {
                                sb.Append("╣");
                            }
                            else
                            {
                                sb.Append("╬");
                            }
                        }
                        else
                        {
                            sb.Append("+");
                        }
                    }
                }
                else
                {
                    sb.Append(Telnet.BoldWhite.Colour);
                    if (unicode)
                    {
                        if (northernBorder && northwestBorder && westernBorder)
                        {
                            sb.Append("╔");
                        }
                        else if (northernBorder && northwestBorder)
                        {
                            sb.Append("╦");
                        }
                        else if (westernBorder && northwestBorder)
                        {
                            sb.Append("╠");
                        }
                        else
                        {
                            sb.Append("╬");
                        }
                    }
                    else
                    {
                        sb.Append("+");
                    }
                }

                if (room is null && northernBorder)
                {
                    sb.Append("         ");
                    return;
                }

                var wall = unicode ? "═" : "-";
                sb.Append(wall[0], 3);
                DrawPassage(map.ExitAcross(x, y, CardinalDirection.North), wall, horizontal: true);
                sb.Append(wall[0], 3);
            }

            void Draw2ndLine(int x, int y)
            {
                var room = map.RoomAt(x, y);
                bool drawWest =
                    room is not null || map.RoomAt(x - 1, y) is not null;
                sb.Append(Telnet.BoldWhite.Colour);
                if (drawWest)
                {
                    if (unicode)
                    {
                        sb.Append("║");
                    }
                    else
                    {
                        sb.Append("|");
                    }
                }
                else
                {
                    sb.Append(" ");
                }

                if (room is null)
                {
                    sb.Append("         ");
                    return;
                }

                DrawDiagonalBadge(x, y, CardinalDirection.NorthWest);
                sb.Append("  ");
                sb.Append(Telnet.BoldYellow.Colour);
                if (auctionHouses.Contains(room.Id))
                {
                    showsAuctionHouse = true;
                    sb.Append("A");
                }
                else
                {
                    sb.Append(" ");
                }
                if (banks.Contains(room.Id))
                {
                    showsBank = true;
                    sb.Append("B");
                }
                else
                {
                    sb.Append(" ");
                }
                if (room.Shop is not null)
                {
                    showsShop = true;
                    sb.Append("S");
                }
                else
                {
                    sb.Append(" ");
                }

                sb.Append("  ");
                DrawDiagonalBadge(x, y, CardinalDirection.NorthEast);
            }

            void Draw3rdLine(int x, int y)
            {
                var room = map.RoomAt(x, y);
                bool drawWest =
                    room is not null || map.RoomAt(x - 1, y) is not null;
                sb.Append(Telnet.BoldWhite.Colour);
                if (drawWest)
                {
                    DrawPassage(map.ExitAcross(x, y, CardinalDirection.West), unicode ? "║" : "|", horizontal: false);
                }
                else
                {
                    sb.Append(' ');
                }

                if (room is null)
                {
                    sb.Append("         ");
                    return;
                }

                sb.Append("  ");
                ITerrain terrain = room.Terrain(actor);
                sb.Append(room.Id.ToString("00000", actor).ColourForegroundCustom(terrain.TerrainANSIColour));
                sb.Append("  ");
                sb.Append(Telnet.BoldWhite.Colour);
            }

            void Draw4thLine(int x, int y)
            {
                var room = map.RoomAt(x, y);
                bool drawWest =
                    room is not null || map.RoomAt(x - 1, y) is not null;
                sb.Append(Telnet.BoldWhite.Colour);
                if (drawWest)
                {
                    if (unicode)
                    {
                        sb.Append("║");
                    }
                    else
                    {
                        sb.Append("|");
                    }
                }
                else
                {
                    sb.Append(" ");
                }

                if (room is null)
                {
                    sb.Append("         ");
                    return;
                }

                sb.Append(Telnet.BoldWhite.Colour);
                DrawDiagonalBadge(x, y, CardinalDirection.SouthWest);
                sb.Append(' ');
                sb.Append(room.Id == map.Centre.Id ? "@".Colour(Telnet.BoldCyan) : " ");
                sb.Append(map.HasLinks(room) ? "+".Colour(Telnet.BoldBlue) : " ");

                var hasPlayers = room.Characters.Any(character => character.IsPlayerCharacter);
                var hasHostiles = room.Characters.Any(character => character is INPC npc &&
                    !npc.AffectedBy<IPauseAIEffect>() && npc.AIs.Any(ai => ai.CountsAsAggressive));
                showsHostiles |= hasHostiles;
                if (hasPlayers && hasHostiles)
                {
                    sb.Append("*".Colour(Telnet.BoldOrange));
                }
                else if (hasPlayers)
                {
                    sb.Append("P".Colour(Telnet.BoldPink));
                }
                else
                {
                    sb.Append(hasHostiles ? "H".Colour(Telnet.BoldRed) : " ");
                }

                sb.Append(map.HasConflict(x, y) ? clashMarker : " ");
                sb.Append("  ");
                DrawDiagonalBadge(x, y, CardinalDirection.SouthEast);
            }

            var gridStart = sb.Length;
            for (int j = 0; j <= width; j++)
            {
                sb.Append(Telnet.NoWordWrap);
                for (int i = 0; i <= width; i++)
                {
                    DrawTopLine(i, j);
                }
                sb.AppendLine();
                sb.Append(Telnet.NoWordWrap);
                for (int i = 0; i <= width; i++)
                {
                    Draw2ndLine(i, j);
                }
                sb.AppendLine();
                sb.Append(Telnet.NoWordWrap);
                for (int i = 0; i <= width; i++)
                {
                    Draw3rdLine(i, j);
                }
                sb.AppendLine();
                sb.Append(Telnet.NoWordWrap);
                for (int i = 0; i <= width; i++)
                {
                    Draw4thLine(i, j);

                }
                sb.AppendLine();
            }

            IReadOnlyList<IRoomExit> bridgeContinuations = [];
            var showsBridges = false;
            if (map.Bridges.Count > 0)
            {
                var bridges = StaffMapBridgeRenderer.Draw(sb.ToString(gridStart, sb.Length - gridStart), map, unicode, DoorMarker);
                sb.Length = gridStart;
                sb.Append(bridges.Grid);
                bridgeContinuations = bridges.Continuations;
                showsBridges = bridges.HasDrawn;
                if (showsBridges)
                {
                    showsDoorway |= map.Bridges.Any(bridge => DoorMarker(bridge.Exit) == '.');
                }
            }

            sb.Append(Telnet.RESETALL);
            sb.AppendLine();
            sb.AppendLine("Legend:");
            sb.AppendLine($"{"@".Colour(Telnet.BoldCyan)} - map centre");
            sb.AppendLine($"{"P".Colour(Telnet.BoldPink)} - a player is in this room");
            sb.AppendLine($"{"O".Colour(Telnet.Yellow)} - an open door");
            sb.AppendLine($"{"C".Colour(Telnet.Yellow)} - a closed door");
            sb.AppendLine($"{"L".Colour(Telnet.Red)} - a closed and locked door");
            if (showsDoorway)
            {
                sb.AppendLine(". - a doorway with room for a door");
            }
            if (showsDiagonals)
            {
                sb.AppendLine($"{risingDiagonal} {fallingDiagonal} {crossedDiagonals} - shared diagonal links, inset marks show outgoing exits or doors");
            }
            if (showsBridges)
            {
                sb.AppendLine(unicode ? "─ │ - a single exit spanning a gap" : "- | - a single exit spanning a gap");
            }
            if (showsHostiles)
            {
                sb.AppendLine($"{"H".Colour(Telnet.BoldRed)} - hostile NPCs are in this room");
                sb.AppendLine($"{"*".Colour(Telnet.BoldOrange)} - hostile NPCs and a player are in this room");
            }
            if (showsAuctionHouse)
            {
                sb.AppendLine($"{"A".Colour(Telnet.BoldYellow)} - this room is an auction house");
            }
            if (showsBank)
            {
                sb.AppendLine($"{"B".Colour(Telnet.BoldYellow)} - this room is a bank branch");
            }
            if (showsShop)
            {
                sb.AppendLine($"{"S".Colour(Telnet.BoldYellow)} - this room is a shop");
            }
            if (map.Links.Count > 0)
            {
                sb.AppendLine($"{"+".Colour(Telnet.BoldBlue)} - named or vertical exit");
            }
            if (map.Conflicts.Count > 0)
            {
                sb.AppendLine($"{clashMarker} - conflicting compass room placement");
            }

            string DescribeExit(IRoomExit exit)
            {
                var command = exit is INonCardinalRoomExit named
                    ? $"{named.Verb} {named.PrimaryKeyword}".Trim()
                    : exit.OutboundDirection.DescribeEnum().ToLowerInvariant();
                command = command.RawText().ReplaceLineEndings(" ").Trim();
                if (command.Length > 60)
                {
                    var length = char.IsHighSurrogate(command[59]) ? 59 : 60;
                    command = command[..length] + "...";
                }

                return $"#{exit.Origin.Id.ToString(actor)} {command.ColourCommand()} to #{exit.Destination.Id.ToString(actor)}";
            }

            void AppendDetails<T>(string title, IReadOnlyList<T> items, int count, Func<T, string> describe)
            {
                if (items.Count == 0)
                {
                    return;
                }

                sb.AppendLine(count < items.Count
                    ? $"{title} (showing {count.ToString(actor)} of {items.Count.ToString(actor)})"
                    : title);
                foreach (var item in items.Take(count))
                {
                    sb.Append("  ");
                    sb.AppendLine(describe(item));
                }
            }

            var conflictCount = Math.Min(map.Conflicts.Count, maximumDetails / 2);
            var continuationCount = Math.Min(bridgeContinuations.Count, maximumDetails - conflictCount);
            var linkCount = Math.Min(map.Links.Count, maximumDetails - conflictCount - continuationCount);
            conflictCount = Math.Min(map.Conflicts.Count, maximumDetails - linkCount - continuationCount);

            string DescribeDoorLink(IRoomExit exit) => DescribeExit(exit) + (DoorMarker(exit) switch
            {
                'O' => " (open door)",
                'L' => " (locked door)",
                'C' => " (closed door)",
                '.' => " (doorway)",
                _ => ""
            });

            AppendDetails("Exit links", map.Links, linkCount, DescribeDoorLink);
            AppendDetails("Bridge continuations", bridgeContinuations, continuationCount, DescribeDoorLink);
            AppendDetails("Layout conflicts", map.Conflicts, conflictCount, conflict =>
            {
                var description = DescribeExit(conflict.Exit);
                if (conflict.Occupant is not null)
                {
                    description += $" overlaps #{conflict.Occupant.Id.ToString(actor)}";
                }
                return conflict.DestinationAlreadyPlaced ? description + " (destination mapped elsewhere)" : description;
            });
            return sb.ToString().RemoveBlankLines();
        }

        /// <summary>
        /// Validates composite-format syntax and argument indexes, including aligned and escaped-brace placeholders. Required indexes must occur; overloads without a mask require every index. Null, negative counts and undersized masks return false.
        /// </summary>
        public static bool IsValidFormatString(this string formatString, int expectedParameterCount)
        {
            if (expectedParameterCount < 0)
            {
                return false;
            }

            Span<bool> mandatory = expectedParameterCount <= 256
                ? stackalloc bool[expectedParameterCount]
                : new bool[expectedParameterCount];
            mandatory.Fill(true);
            return formatString.IsValidFormatString(expectedParameterCount, mandatory);
        }

        /// <summary>
        /// Validates composite-format syntax and argument indexes, including aligned and escaped-brace placeholders. Required indexes must occur; overloads without a mask require every index. Null, negative counts and undersized masks return false.
        /// </summary>
        public static bool IsValidFormatString(this string formatString, ReadOnlySpan<bool> mandatoryMask)
        {
            return formatString.IsValidFormatString(mandatoryMask.Length, mandatoryMask);
        }

        /// <summary>
        /// Validates composite-format syntax and argument indexes, including aligned and escaped-brace placeholders. Required indexes must occur; overloads without a mask require every index. Null, negative counts and undersized masks return false.
        /// </summary>
        public static bool IsValidFormatString(this string formatString, int expectedParameterCount, ReadOnlySpan<bool> mandatoryMask)
        {
			if (formatString is null || expectedParameterCount < 0 || mandatoryMask.Length < expectedParameterCount)
				return false;
			try
			{
				// Keep the runtime parser as the authority on composite-format syntax and index bounds.
				if (CompositeFormat.Parse(formatString).MinimumArgumentCount > expectedParameterCount) return false;
			}
			catch (FormatException)
			{
				return false;
			}
            Span<bool> placeholdersPresent = expectedParameterCount <= 256
                ? stackalloc bool[expectedParameterCount]
                : new bool[expectedParameterCount];
            placeholdersPresent.Clear();

            // Syntax is already validated. Skip escaped braces, then read each real argument index.
            // Alignment and empty format specifiers do not change whether an argument is present.
            for (var position = 0; position < formatString.Length; position++)
            {
                if (formatString[position] != '{')
                {
                    continue;
                }

                if (formatString[position + 1] == '{')
                {
                    position++;
                    continue;
                }

                var index = 0;
                while (char.IsAsciiDigit(formatString[++position]))
                {
                    index = index * 10 + formatString[position] - '0';
                }

                placeholdersPresent[index] = true;
            }

            // Verify all expected placeholders are present
            for (int i = 0; i < placeholdersPresent.Length; i++)
            {
                if (!placeholdersPresent[i] && mandatoryMask[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
