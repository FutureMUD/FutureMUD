#nullable enable

using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Logging;

namespace MudSharp_Unit_Tests;

[TestClass]
public class RegisteredLogFileTests
{
	private sealed class LogDirectory : IDisposable
	{
		private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("futuremud-logtests-");
		public string Root => _root.FullName;
		public string Registry => Path.Combine(Root, RegisteredLogFile.Registry);
		public string Receipt => Directory.GetFiles(Registry, "*.json").Single();
		public string Stage => Path.Combine(Registry, Path.GetFileNameWithoutExtension(Receipt) + ".checking");
		public string Write(EngineLogKind kind = EngineLogKind.Console, string value = "original")
		{
			using var log = new RegisteredLogFile(kind, Root);
			log.Writer.Write(value);
			return Path.Combine(Root, log.Name);
		}

		public void Dispose() => _root.Delete(true);
	}

	private static DateTime Future => DateTime.UtcNow.AddDays(1);

	[TestMethod]
	public void RegisteredFiles_DisposeIsRequired_AndNeverInfersOwnership()
	{
		using var dir = new LogDirectory();
		var originals = new[] { "Console Log 2020.txt", "Fatal Exception 2020.txt", "Healing Audit 2020.csv" };
		foreach (var name in originals) File.WriteAllText(Path.Combine(dir.Root, name), "other");
		var external = Path.Combine(dir.Root, "nested");
		Directory.CreateDirectory(external);
		using (var log = new RegisteredLogFile(EngineLogKind.Exception, external))
		{
			log.Writer.Write("unrelated");
		}
		using var active = new RegisteredLogFile(EngineLogKind.Console, dir.Root);
		active.Writer.Write("open");
		active.Writer.Flush();
		var closed = Enum.GetValues<EngineLogKind>().Select(kind => dir.Write(kind)).ToArray();
		var lookalike = Path.Combine(dir.Root, Path.GetFileName(closed[0])
			.Replace(Path.GetFileNameWithoutExtension(closed[0])[^32..], Guid.NewGuid().ToString("N")));
		File.Copy(closed[0], lookalike);

		RegisteredLogFile.Inspect(dir.Root, 0, DateTime.UtcNow.AddDays(-1), true);
		Assert.IsTrue(closed.All(File.Exists));
		StringAssert.Contains(RegisteredLogFile.Inspect(dir.Root, 0, Future, false).Summary, "4 files");
		Assert.IsTrue(closed.All(File.Exists));
		StringAssert.Contains(RegisteredLogFile.Inspect(dir.Root, 0, Future, true).Summary, "4 files");
		Assert.IsFalse(closed.Any(File.Exists));
		Assert.IsTrue(originals.All(name => File.Exists(Path.Combine(dir.Root, name))));
		Assert.IsTrue(File.Exists(lookalike));
		Assert.IsTrue(File.Exists(Path.Combine(dir.Root, active.Name)));
		Assert.AreEqual(1, Directory.GetFiles(external, "*.txt").Length);
		Assert.IsEmpty(Directory.GetFiles(dir.Registry));
	}

	[TestMethod]
	public void RegisteredFiles_RechecksContent_AndRestoresChangedFileEvenIfMetadataMatches()
	{
		using var dir = new LogDirectory();
		var path = dir.Write();
		var written = File.GetLastWriteTimeUtc(path);
		File.WriteAllText(path, "replaced");
		File.SetLastWriteTimeUtc(path, written);
		StringAssert.Contains(RegisteredLogFile.Inspect(dir.Root, 0, Future, true).Summary, "1 changed");
		Assert.AreEqual("replaced", File.ReadAllText(path));
		Assert.IsFalse(File.Exists(dir.Stage));
		var receipt = dir.Receipt;
		File.WriteAllText(receipt, "{");
		RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.AreEqual("replaced", File.ReadAllText(path));
		Assert.IsTrue(File.Exists(receipt));
	}

	[TestMethod]
	public void RegisteredFiles_InterruptedVerificationDoesNotDeleteAReplacementAtTheOriginalPath()
	{
		using var dir = new LogDirectory();
		var original = dir.Write();
		var staged = dir.Stage;
		var receipt = dir.Receipt;
		File.Move(original, staged);
		File.WriteAllText(original, "replacement left at the old pathname");
		RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.AreEqual("replacement left at the old pathname", File.ReadAllText(original));
		Assert.IsFalse(File.Exists(staged));
		Assert.IsFalse(File.Exists(receipt));
		RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.IsTrue(File.Exists(original));
	}

	[TestMethod]
	public void RegisteredFiles_InterruptedMismatchedStageNeverOverwritesTheOriginal()
	{
		using var dir = new LogDirectory();
		var path = dir.Write();
		File.WriteAllText(dir.Stage, "different");
		RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.AreEqual("original", File.ReadAllText(path));
		Assert.AreEqual("different", File.ReadAllText(dir.Stage));
	}

	[TestMethod]
	public void RegisteredFiles_InterruptedClaimRestoresAChangedLeafOnlyOnApply()
	{
		using var dir = new LogDirectory();
		var original = dir.Write();
		var stage = dir.Stage;
		File.Move(original, stage);
		File.WriteAllText(stage, "replacement under review");
		RegisteredLogFile.Inspect(dir.Root, 0, Future, false);
		Assert.IsFalse(File.Exists(original));
		Assert.IsTrue(File.Exists(stage));
		StringAssert.Contains(RegisteredLogFile.Inspect(dir.Root, 0, Future, true).Summary, "1 changed");
		Assert.IsFalse(File.Exists(stage));
		Assert.IsTrue(File.Exists(dir.Receipt));
		Assert.AreEqual("replacement under review", File.ReadAllText(original));
	}

	[TestMethod]
	public void RegisteredFiles_InterruptedClaimRestoresLinkWithoutOpeningItsTarget()
	{
		using var dir = new LogDirectory();
		var original = dir.Write();
		var stage = dir.Stage;
		var target = Path.Combine(dir.Root, "elsewhere.txt");
		File.Move(original, target);
		try
		{
			File.CreateSymbolicLink(stage, target);
		}
		catch (Exception error) when (OperatingSystem.IsWindows() &&
		                              (error is UnauthorizedAccessException || (error.HResult & 0xffff) == 1314))
		{
			Assert.Inconclusive("This Windows account cannot create a test symlink.");
		}

		using (File.Open(target, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
		{
			RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
			Assert.AreEqual(target, new FileInfo(original).LinkTarget);
			Assert.IsFalse(File.Exists(stage));
			Assert.IsTrue(File.Exists(dir.Receipt));
		}
		RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.AreEqual(target, new FileInfo(original).LinkTarget);
		Assert.AreEqual("original", File.ReadAllText(target));
	}

	[TestMethod]
	public void RegisteredFiles_MissingFilesOnlyRetireTheirOwnReceiptOnApply()
	{
		using var dir = new LogDirectory();
		var path = dir.Write();
		var receipt = dir.Receipt;
		File.Delete(path);
		RegisteredLogFile.Inspect(dir.Root, 0, Future, false);
		Assert.IsTrue(File.Exists(receipt));
		StringAssert.Contains(RegisteredLogFile.Inspect(dir.Root, 0, Future, true).Summary, "1 missing");
		Assert.IsFalse(File.Exists(receipt));
	}

	[TestMethod]
	public void RegisteredFiles_CursorMakesProgressPastInvalidReceiptsAndStopsAtPageLimit()
	{
		using var dir = new LogDirectory();
		var bad = dir.Write();
		File.WriteAllText(dir.Receipt, "not a receipt");
		var files = Enumerable.Range(0, 28).Select(_ => dir.Write()).ToArray();
		var first = RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.IsGreaterThan(0L, first.Cursor);
		Assert.AreEqual(4, files.Count(File.Exists));
		var second = RegisteredLogFile.Inspect(dir.Root, first.Cursor, Future, true);
		Assert.AreEqual(0L, second.Cursor);
		Assert.IsFalse(files.Any(File.Exists));
		Assert.IsTrue(File.Exists(bad));
	}

	[TestMethod]
	public void RegisteredFiles_ExclusiveAccessAndInjectedWritersAreRespected()
	{
		using var dir = new LogDirectory();
		var path = dir.Write();
		var other = Path.Combine(dir.Root, "custom.csv");
		using var logger = new HealingLogger { FileName = other };
		logger.SaveLog();
		using (var opened = File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
		{
			RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
			Assert.IsTrue(File.Exists(path));
		}
		RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.IsFalse(File.Exists(path));
		Assert.IsTrue(File.Exists(other));
	}

	[TestMethod]
	public void RegisteredFiles_PreviewAndApplyUseTheStartupIndexIncludingLaterCloses()
	{
		using var dir = new LogDirectory();
		var first = dir.Write();
		RegisteredLogFile.PrepareIndex(dir.Root);
		var second = dir.Write();
		StringAssert.Contains(RegisteredLogFile.Inspect(dir.Root, 0, Future, false).Summary, "2 files");
		RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.IsFalse(File.Exists(first));
		Assert.IsFalse(File.Exists(second));
		Assert.IsEmpty(Directory.GetFiles(dir.Registry));
	}

	[TestMethod]
	public void RegisteredFiles_RefuseOversizedReceiptsWithoutHashing()
	{
		using var dir = new LogDirectory();
		var log = dir.Write();
		var second = dir.Write(value: "short");
		var result = RegisteredLogFile.Inspect(dir.Root, 0, Future, true, byteLimit: 6);
		StringAssert.Contains(result.Summary, "1 changed");
		Assert.IsTrue(File.Exists(log));
		Assert.IsFalse(File.Exists(second));
		Assert.AreEqual(0L, result.Cursor);
	}

	[TestMethod]
	public void RegisteredFiles_FailedContentCheckStillChargesTheVerificationBudget()
	{
		using var dir = new LogDirectory();
		var first = dir.Write();
		var second = dir.Write();
		var stamp = File.GetLastWriteTimeUtc(first);
		File.WriteAllText(first, "replaced");
		File.SetLastWriteTimeUtc(first, stamp);

		var page = RegisteredLogFile.Inspect(dir.Root, 0, Future, true, byteLimit: 8);
		Assert.IsGreaterThan(0L, page.Cursor);
		StringAssert.Contains(page.Summary, "1 changed");
		Assert.IsTrue(File.Exists(second));
		var next = RegisteredLogFile.Inspect(dir.Root, page.Cursor, Future, true, byteLimit: 8);
		Assert.IsFalse(File.Exists(second));
		Assert.AreEqual(0L, next.Cursor);
		Assert.AreEqual("replaced", File.ReadAllText(first));
	}

	[TestMethod]
	public void RegisteredFiles_ReceiptRemovalFailureDoesNotMisreportADeletedLog()
	{
		using var dir = new LogDirectory();
		var log = dir.Write();
		var receipt = dir.Receipt;
		File.SetAttributes(receipt, FileAttributes.ReadOnly);
		try
		{
			var result = RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
			StringAssert.Contains(result.Summary, "1 file");
			Assert.IsFalse(File.Exists(log));
			if (File.Exists(receipt)) StringAssert.Contains(result.Summary, "1 receipt");
		}
		finally
		{
			if (File.Exists(receipt)) File.SetAttributes(receipt, FileAttributes.Normal);
		}
		RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.IsFalse(File.Exists(receipt));
	}

	[TestMethod]
	public void RegisteredFiles_RotationKeepsActiveSegmentAndCsvHeaders()
	{
		using var dir = new LogDirectory();
		using var writer = new RotatingLogWriter(EngineLogKind.Healing, dir.Root, 5);
		writer.WriteLine(HealingLogger.Columns);
		writer.WriteLine("row one");
		writer.WriteLine("row two");
		writer.Flush();
		var current = Path.Combine(dir.Root, writer.Name);
		var paths = Directory.GetFiles(dir.Root, "*.csv");
		Assert.IsGreaterThan(1, paths.Length);
		Assert.IsTrue(paths.Where(path => path != current).All(path => File.ReadLines(path).First() == HealingLogger.Columns));
		RegisteredLogFile.Inspect(dir.Root, 0, Future, true);
		Assert.IsTrue(File.Exists(current));
		Assert.AreEqual(1, Directory.GetFiles(dir.Root, "*.csv").Length);
		writer.Dispose();
		CollectionAssert.AreEqual(new[] { HealingLogger.Columns, "row two" }, File.ReadAllLines(current));
	}
}
