using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Character;
using MudSharp.Models;

#nullable enable
namespace MudSharp_Unit_Tests;

[TestClass]
public class CharacterRoomPresenceRecorderTests
{
	[TestMethod]
	public void ClassifyVisitEvidence_ConfirmedOverlappingVisit_IsPresent()
	{
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var start = now.AddHours(-2);
		var end = now.AddHours(-1);
		var rows = new[]
		{
			new CharacterRoomPresence
			{
				EnteredUtc = start.AddMinutes(10),
				ExitedUtc = start.AddMinutes(20),
				ExitCertain = true
			}
		};

		Assert.AreEqual<bool?>(true, CharacterRoomPresenceRecorder.ClassifyVisitEvidence(start, end,
			start.AddDays(-1), now, false, rows));
	}

	[TestMethod]
	public void ClassifyVisitEvidence_UnknownCrashTail_IsUnknown()
	{
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var start = now.AddHours(-2);
		var end = now.AddHours(-1);
		var rows = new[]
		{
			new CharacterRoomPresence
			{
				EnteredUtc = start.AddMinutes(-10),
				ExitedUtc = start.AddMinutes(20),
				ExitCertain = false
			}
		};

		Assert.IsNull(CharacterRoomPresenceRecorder.ClassifyVisitEvidence(start, end,
			start.AddDays(-1), now, false, rows));
	}

	[TestMethod]
	public void ClassifyVisitEvidence_OutsideRetentionWindow_IsUnknown()
	{
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var start = now.AddDays(-31);

		Assert.IsNull(CharacterRoomPresenceRecorder.ClassifyVisitEvidence(start, now.AddDays(-30),
			now.AddDays(-30), now, false, []));
	}

	[TestMethod]
	public void ClassifyVisitEvidence_NoOverlappingVisitWithinCoverage_IsAbsent()
	{
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var start = now.AddHours(-2);
		var end = now.AddHours(-1);

		Assert.AreEqual<bool?>(false, CharacterRoomPresenceRecorder.ClassifyVisitEvidence(start, end,
			start.AddDays(-1), now, false, []));
	}

	[TestMethod]
	public void ClassifyVisitEvidence_EntryWitnessedBeforeCrash_ProvesPresenceAtEntry()
	{
		var end = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var start = end.AddHours(-1);
		var interrupted = new CharacterRoomPresence { EnteredUtc = start, ExitedUtc = end, ExitCertain = false };
		Assert.AreEqual<bool?>(true, CharacterRoomPresenceRecorder.ClassifyVisitEvidence(start, end, start, end, false, [interrupted]));
		Assert.IsNull(CharacterRoomPresenceRecorder.ClassifyVisitEvidence(start.AddMinutes(1), end, start, end, false, [interrupted]));
	}

	[TestMethod]
	public void ClassifyVisitEvidence_VisitsTouchingOnlyWindowBoundaries_AreAbsent()
	{
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var start = now.AddHours(-2);
		var end = now.AddHours(-1);
		CharacterRoomPresence[] visits =
		[
			new() { EnteredUtc = start.AddMinutes(-5), ExitedUtc = start, ExitCertain = true },
			new() { EnteredUtc = end, ExitedUtc = now, ExitCertain = true }
		];
		Assert.AreEqual<bool?>(false, CharacterRoomPresenceRecorder.ClassifyVisitEvidence(start, end, start, now, false, visits));
	}
}
