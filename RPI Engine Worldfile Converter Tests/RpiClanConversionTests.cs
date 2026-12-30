#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Community;
using RPI_Engine_Worldfile_Converter;

namespace RPI_Engine_Worldfile_Converter_Tests;

[TestClass]
public class RpiClanConversionTests
{
	[TestMethod]
	public void ClanSourceParser_ReadsFixtureSource_AndExtractsAliasMetadata()
	{
		var parser = new RpiClanSourceParser();
		var source = parser.Parse(GetClanSourcePath());

		Assert.IsFalse(source.ParseWarnings.Any());
		Assert.IsTrue(source.AliasSources.ContainsKey("gothakra"));
		Assert.IsTrue(source.AliasSources.ContainsKey("seekers"));
		Assert.IsTrue(source.AliasSources.ContainsKey("mordor_char"));

		CollectionAssert.AreEquivalent(
			new[] { "Snaga Uruk", "Snaga" },
			source.AliasSources["gothakra"].DisplayNamesBySlot[RpiClanRankSlot.Recruit].ToArray());
		CollectionAssert.AreEquivalent(
			new[] { "Zuruk", "Puruk" },
			source.AliasSources["gothakra"].DisplayNamesBySlot[RpiClanRankSlot.Corporal].ToArray());
		CollectionAssert.Contains(
			source.AliasSources["gothakra"].SynonymsBySlot[RpiClanRankSlot.Corporal].ToList(),
			"puruk");
		CollectionAssert.Contains(
			source.AliasSources["seekers"].SynonymsBySlot[RpiClanRankSlot.Recruit].ToList(),
			"squire");
		CollectionAssert.Contains(
			source.AliasSources["mordor_char"].DisplayNamesBySlot[RpiClanRankSlot.Membership].ToList(),
			"Freeman");
	}

	[TestMethod]
	public void ClanTransformer_MapsFixtureCorpus_ToExpectedClansAndPrivileges()
	{
		var sourceParser = new RpiClanSourceParser();
		var source = sourceParser.Parse(GetClanSourcePath());
		var scanner = new RpiClanRegionReferenceScanner();
		var references = scanner.Scan(GetClanRegionsDirectory(), source);
		var transformer = new FutureMudClanTransformer();
		var conversion = transformer.Convert(source, references);
		var converted = conversion.ConvertedClans.ToDictionary(x => x.CanonicalAlias, StringComparer.OrdinalIgnoreCase);

		Assert.IsFalse(conversion.UnresolvedAliasCounts.ContainsKey("com-priests"));

		var ithilien = converted["ithilien_battalion"];
		Assert.IsTrue(ithilien.Ranks.Any(x => x.Slot == RpiClanRankSlot.Captain));
		Assert.IsFalse(ithilien.Ranks.Any(x => x.Slot == RpiClanRankSlot.General));

		var gothakra = converted["gothakra"];
		Assert.IsFalse(gothakra.Ranks.Any(x => x.Slot == RpiClanRankSlot.Captain));
		CollectionAssert.Contains(
			gothakra.Ranks.Single(x => x.Slot == RpiClanRankSlot.Corporal).AlternateNames.ToList(),
			"Puruk");

		var mordor = converted["mordor_char"];
		CollectionAssert.Contains(converted["hawk_dove_2"].LegacyAliases.ToList(), "hawk_and_dove");
		var sergeant = ithilien.Ranks.Single(x => x.Slot == RpiClanRankSlot.Sergeant);
		var captain = ithilien.Ranks.Single(x => x.Slot == RpiClanRankSlot.Captain);
		var membership = mordor.Ranks.Single(x => x.Slot == RpiClanRankSlot.Membership);
		var leadership = mordor.Ranks.Single(x => x.Slot == RpiClanRankSlot.Leadership);
		var master = mordor.Ranks.Single(x => x.Slot == RpiClanRankSlot.Master);

		Assert.IsTrue(((ClanPrivilegeType)sergeant.Privileges).HasFlag(ClanPrivilegeType.CanInduct));
		Assert.IsTrue(((ClanPrivilegeType)sergeant.Privileges).HasFlag(ClanPrivilegeType.CanPromote));
		Assert.IsTrue(((ClanPrivilegeType)sergeant.Privileges).HasFlag(ClanPrivilegeType.CanDemote));
		Assert.AreEqual((long)ClanPrivilegeType.All, captain.Privileges);
		Assert.AreNotEqual((long)ClanPrivilegeType.All, membership.Privileges);
		Assert.AreEqual((long)ClanPrivilegeType.All, leadership.Privileges);
		Assert.AreEqual((long)ClanPrivilegeType.All, master.Privileges);

		var validation = FutureMudClanValidation.Validate(
			new FutureMudClanBaselineCatalog
			{
				CalendarId = 1,
				PayIntervalReferenceDate = "1/1/2000",
				PayIntervalReferenceTime = "Primary 0:0:0",
			},
			conversion.ConvertedClans);
		Assert.IsFalse(validation.Any(x => x.Severity.Equals("error", StringComparison.OrdinalIgnoreCase)));
	}

	[TestMethod]
	public void ClanTransformer_CollapsesAliasPunctuationVariants()
	{
		var source = new RpiClanSourceDocument(
			"synthetic",
			[
				new RpiClanHeaderEntry(1, "Black Watch", "black-watch"),
				new RpiClanHeaderEntry(2, "Black Watch", "black_watch")
			],
			new Dictionary<string, RpiClanAliasSource>(StringComparer.OrdinalIgnoreCase),
			Array.Empty<string>());
		var references = new RpiClanReferenceIndex(
			new Dictionary<string, RpiClanReferenceRecord>(StringComparer.OrdinalIgnoreCase)
			{
				["blackwatch"] = new(
					"blackwatch",
					3,
					[RpiClanRankSlot.Membership],
					Array.Empty<string>())
			});

		var conversion = new FutureMudClanTransformer().Convert(source, references);
		var blackWatch = conversion.ConvertedClans.Single(x => x.CanonicalAlias.Equals("blackwatch", StringComparison.OrdinalIgnoreCase));

		Assert.AreEqual("blackwatch", blackWatch.CanonicalAlias);
		Assert.AreEqual("Black Watch", blackWatch.FullName);
		CollectionAssert.AreEquivalent(
			new[] { "black-watch", "black_watch" },
			blackWatch.LegacyAliases.Where(x => !x.Equals("blackwatch", StringComparison.OrdinalIgnoreCase)).ToArray());
		CollectionAssert.AreEquivalent(
			new[] { RpiClanRankSlot.Membership, RpiClanRankSlot.Leadership },
			blackWatch.Ranks.Select(x => x.Slot).ToArray());
	}

	[TestMethod]
	public void ClanTransformer_UsesKnownAliasRepairRules_ForBuilderTypos()
	{
		var source = new RpiClanSourceDocument(
			"synthetic",
			Array.Empty<RpiClanHeaderEntry>(),
			new Dictionary<string, RpiClanAliasSource>(StringComparer.OrdinalIgnoreCase),
			Array.Empty<string>());
		var references = new RpiClanReferenceIndex(
			new Dictionary<string, RpiClanReferenceRecord>(StringComparer.OrdinalIgnoreCase)
			{
				["tecouncil"] = new("tecouncil", 11, Array.Empty<RpiClanRankSlot>(), Array.Empty<string>()),
				["metalsmithsfellow"] = new("metalsmithsfellow", 6, Array.Empty<RpiClanRankSlot>(), Array.Empty<string>()),
				["mm_slaves"] = new("mm_slaves", 2, Array.Empty<RpiClanRankSlot>(), Array.Empty<string>()),
				["mt_ratcatchers"] = new("mt_ratcatchers", 2, Array.Empty<RpiClanRankSlot>(), Array.Empty<string>()),
				["osgi_ratcatchers"] = new("osgi_ratcatchers", 2, Array.Empty<RpiClanRankSlot>(), Array.Empty<string>()),
				["witchking_horse"] = new("witchking_horse", 1, [RpiClanRankSlot.Membership], Array.Empty<string>()),
				["withchking_horde"] = new("withchking_horde", 1, [RpiClanRankSlot.Membership], Array.Empty<string>()),
				["pel_pelenor"] = new("pel_pelenor", 1, [RpiClanRankSlot.Membership], Array.Empty<string>()),
				["osgi_citizensmember"] = new("osgi_citizensmember", 1, [RpiClanRankSlot.Membership], Array.Empty<string>()),
				["jewellers"] = new("jewellers", 1, [RpiClanRankSlot.Master], Array.Empty<string>()),
				["jewelers"] = new("jewelers", 1, [RpiClanRankSlot.Apprentice], Array.Empty<string>()),
				["mt_theatre"] = new("mt_theatre", 1, [RpiClanRankSlot.Membership], Array.Empty<string>()),
				["mt_theater"] = new("mt_theater", 1, [RpiClanRankSlot.Apprentice], Array.Empty<string>()),
				["gothraka"] = new("gothraka", 1, [RpiClanRankSlot.Private], Array.Empty<string>()),
				["wardog"] = new("wardog", 1, [RpiClanRankSlot.Membership], Array.Empty<string>()),
				["wardogs"] = new("wardogs", 1, [RpiClanRankSlot.Membership], Array.Empty<string>())
			});

		var conversion = new FutureMudClanTransformer().Convert(source, references);
		var converted = conversion.ConvertedClans.ToDictionary(x => x.CanonicalAlias, StringComparer.OrdinalIgnoreCase);

		// Repaired aliases must remain usable by later references.
		CollectionAssert.Contains(converted["witchkings_horde"].LegacyAliases.ToList(), "witchking_horse");
		CollectionAssert.Contains(converted["jewelers"].LegacyAliases.ToList(), "jewellers");
		CollectionAssert.Contains(converted["mt_theatre"].LegacyAliases.ToList(), "mt_theater");
		CollectionAssert.Contains(converted["gothakra"].LegacyAliases.ToList(), "gothraka");
		CollectionAssert.Contains(converted["wardogs"].LegacyAliases.ToList(), "wardog");
		Assert.IsFalse(conversion.UnresolvedAliasCounts.Any());

		foreach (var clan in converted
			         .Where(x => x.Value.LegacyAliases
			                      .Append(x.Value.CanonicalAlias)
			                      .Any(alias =>
				                      references.ReferencesByAlias.TryGetValue(alias, out var reference) &&
				                      (reference.ObservedSlots.Count == 0 ||
				                       reference.ObservedSlots.Contains(RpiClanRankSlot.Membership))))
			         .Select(x => x.Value))
		{
			Assert.IsTrue(clan.Ranks.Any(x => x.Slot == RpiClanRankSlot.Membership));
			Assert.IsTrue(clan.Ranks.Any(x => x.Slot == RpiClanRankSlot.Leadership));
		}
	}

	private static string GetClanSourcePath()
	{
		var candidates = new[]
		{
			Path.Combine(AppContext.BaseDirectory, "Fixtures", "Clans", "clan.cpp"),
			Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Fixtures", "Clans", "clan.cpp")),
			Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "RPI Engine Worldfile Converter Tests", "Fixtures", "Clans", "clan.cpp")),
		};

		return candidates.First(File.Exists);
	}

	private static string GetClanRegionsDirectory()
	{
		var candidates = new[]
		{
			Path.Combine(AppContext.BaseDirectory, "Fixtures", "Clans", "regions"),
			Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Fixtures", "Clans", "regions")),
			Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "RPI Engine Worldfile Converter Tests", "Fixtures", "Clans", "regions")),
		};

		return candidates.First(Directory.Exists);
	}
}
