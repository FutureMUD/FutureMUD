#nullable enable

using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using MudSharp.Server;

namespace MudSharp.Logging;

internal enum EngineLogKind { Console, Exception, Skill, Healing }

/// <summary>
/// Only an engine writer which created a fresh file can issue a receipt on close. No directory
/// of ordinary logs is ever searched. A crash or receipt failure leaves an unregistered file.
/// </summary>
internal sealed class RegisteredLogFile : IDisposable
{
	internal const string Registry = ".futuremud-closed-logs";
	private const int PageSize = 25;
	private const long ByteBudget = 256L * 1024 * 1024;
	private readonly string _root;
	private readonly EngineLogKind _kind;
	private readonly Guid _token = Guid.NewGuid();
	private readonly DateTime _opened = DateTime.UtcNow;
	private readonly SHA256 _digest = SHA256.Create();
	private bool _disposed;
	internal string Name { get; }
	internal StreamWriter Writer { get; }

	private sealed record Receipt(EngineLogKind Kind, Guid Token, DateTime Opened, DateTime Closed,
		long Length, DateTime Written, string Digest);

	internal RegisteredLogFile(EngineLogKind kind, string? directory = null)
	{
		_kind = kind;
		_root = Path.GetFullPath(directory ?? Environment.CurrentDirectory);
		Name = FileName(kind, _opened, _token);
		var file = new FileStream(Path.Combine(_root, Name), FileMode.CreateNew, FileAccess.Write, FileShare.Read);
		try
		{
			Writer = new StreamWriter(new CryptoStream(file, _digest, CryptoStreamMode.Write), new UTF8Encoding(false));
		}
		catch
		{
			file.Dispose();
			_digest.Dispose();
			throw;
		}
	}

	private static string FileName(EngineLogKind kind, DateTime opened, Guid token)
	{
		var prefix = kind switch
		{
			EngineLogKind.Console => "Console Log",
			EngineLogKind.Exception => "Fatal Exception",
			EngineLogKind.Skill => "Skill Audit",
			EngineLogKind.Healing => "Healing Audit",
			_ => throw new ArgumentOutOfRangeException(nameof(kind))
		};
		var stamp = opened.ToString("yyyy-MM-dd HH-mm-ss.fffffff", CultureInfo.InvariantCulture);
		return $"{prefix} {stamp} UTC {token:N}.{(kind == EngineLogKind.Healing ? "csv" : "txt")}";
	}

	private static string ReceiptName(DateTime closed, Guid token) =>
		FormattableString.Invariant($"{closed.Ticks:D19}-{token:N}.json");

	private static bool Link(FileSystemInfo info) => (info.Attributes & FileAttributes.ReparsePoint) != 0;

	// The engine indexes receipt names once at startup. The world thread only reads a page
	// of metadata for a preview. A newly closed writer adds its receipt after the flush.
	private sealed class ReceiptIndex(string directory)
	{
		private readonly SortedSet<(long Stamp, Guid Token)> _entries = [];
		public string Directory { get; } = directory;

		public void Load()
		{
			var root = new DirectoryInfo(Directory);
			var registry = new DirectoryInfo(Path.Combine(Directory, Registry));
			if (!registry.Exists || Link(root) || Link(registry)) return;
			foreach (var file in registry.EnumerateFiles("*.json", SearchOption.TopDirectoryOnly))
			{
				var stamp = Stamp(file.Name);
				if (stamp <= 0 || stamp > DateTime.MaxValue.Ticks) continue;
				var token = Guid.ParseExact(file.Name.AsSpan(20, 32), "N");
				if (ReceiptName(new DateTime(stamp, DateTimeKind.Utc), token) == file.Name)
					_entries.Add((stamp, token));
			}
		}

		public void Add(long stamp, Guid token)
		{
			lock (_entries) _entries.Add((stamp, token));
		}

		public void Remove(long stamp, Guid token)
		{
			lock (_entries) _entries.Remove((stamp, token));
		}

		public List<(long Stamp, Guid Token)> Read(long cursor, DateTime cutoff)
		{
			var result = new List<(long, Guid)>(PageSize + 1);
			if (cursor < 0 || cursor >= cutoff.Ticks - 1) return result;
			lock (_entries)
			{
				foreach (var entry in _entries.GetViewBetween((cursor + 1, Guid.Empty), (cutoff.Ticks, Guid.Empty)))
				{
					if (entry.Stamp >= cutoff.Ticks) break;
					result.Add(entry);
					if (result.Count > PageSize) break;
				}
			}
			return result;
		}
	}

	private static readonly object RegistrationLock = new();
	private static ReceiptIndex? _index;
	private static long _lastStamp;

	internal static void PrepareIndex(string directory)
	{
		lock (RegistrationLock)
		{
			var index = new ReceiptIndex(Path.GetFullPath(directory));
			try
			{
				index.Load();
				_index = index;
			}
			catch (Exception error) when (error is IOException or UnauthorizedAccessException)
			{
				ExceptionReporter.WriteFallback(null, "Could not index closed logs. No files have been removed.");
			}
		}
	}

	private static ReceiptIndex IndexFor(string root)
	{
		lock (RegistrationLock)
		{
			if (_index?.Directory == root) return _index;
			// A separately supplied directory does not become the engine's registry.
			var local = new ReceiptIndex(root);
			local.Load();
			return local;
		}
	}

	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		using var digest = _digest;
		Writer.Dispose();
		try
		{
			var log = new FileInfo(Path.Combine(_root, Name));
			if (!log.Exists || Link(log) || Link(new DirectoryInfo(_root))) return;
			var registry = Directory.CreateDirectory(Path.Combine(_root, Registry));
			if (Link(registry)) return;
			lock (RegistrationLock)
			{
				// The persistent cursor is a single timestamp. Even on coarse clocks simultaneous
				// writers must be addressable individually across a page boundary.
				_lastStamp = Math.Max(DateTime.UtcNow.Ticks, _lastStamp + 1);
				var closed = new DateTime(_lastStamp, DateTimeKind.Utc);
				var receipt = new Receipt(_kind, _token, _opened, closed, log.Length, log.LastWriteTimeUtc,
					Convert.ToHexString(digest.Hash!));
				using (var stream = new FileStream(Path.Combine(registry.FullName, ReceiptName(closed, _token)),
					       FileMode.CreateNew, FileAccess.Write, FileShare.None))
				{
					JsonSerializer.Serialize(stream, receipt);
				}
				if (_index?.Directory == _root) _index.Add(_lastStamp, _token);
			}
		}
		catch (Exception error)
		{
			// Registration is optional. Never turn a successful exception report into a second failure.
			ExceptionReporter.WriteFallback(null, $"Closed log registration failed ({error.GetType().Name}). File retained.");
		}
	}

	internal static MaintenanceResult Inspect(string directory, long cursor, DateTime cutoff, bool apply,
		long byteLimit = ByteBudget)
	{
		if (byteLimit is <= 0 or > ByteBudget) throw new ArgumentOutOfRangeException(nameof(byteLimit));
		var root = new DirectoryInfo(directory);
		var registry = new DirectoryInfo(Path.Combine(root.FullName, Registry));
		if (!registry.Exists) return new("No closed log registrations.");
		if (Link(root) || Link(registry)) return new("Linked log directory. All files retained.");

		var index = IndexFor(root.FullName);
		var page = index.Read(cursor, cutoff);
		var count = 0;
		var held = 0;
		var missing = 0;
		var unretired = 0;
		var bytes = 0L;
		var budget = byteLimit;
		var last = 0L;
		var more = false;
		foreach (var (stamp, token) in page)
		{
			if (count + held + missing == PageSize)
			{
				more = true;
				break;
			}

			var file = new FileInfo(Path.Combine(registry.FullName,
				ReceiptName(new DateTime(stamp, DateTimeKind.Utc), token)));
			try
			{
				if (!file.Exists)
				{
					index.Remove(stamp, token);
					continue;
				}

				var receipt = ReadReceipt(file, cutoff);
				if (receipt is null || receipt.Length > byteLimit)
				{
					held++;
					continue;
				}

				// Reconstruct both leaves from typed fields. Never accept paths from a receipt.
				var log = new FileInfo(Path.Combine(root.FullName, FileName(receipt.Kind, receipt.Opened, receipt.Token)));
				var stage = new FileInfo(Path.ChangeExtension(file.FullName, ".checking"));
				var staged = stage.Exists || stage.LinkTarget is not null;
				var candidate = staged ? stage : log;
				if (staged && !Matches(stage, receipt))
				{
					// An interrupted claim might contain a replacement, including a link.
					// Restore the leaf itself without following it or overwriting the original.
					if (apply) RestoreClaim(root, registry, log, stage);
					held++;
					continue;
				}
				if (!candidate.Exists)
				{
					if (IsMissing(log) && IsMissing(stage))
					{
						if (apply) RetireReceipt();
						missing++;
					}
					else held++;
					continue;
				}

				if (!staged && (!Matches(log, receipt) || !IsMissing(stage)))
				{
					held++;
					continue;
				}

				if (receipt.Length > budget)
				{
					more = true;
					break;
				}

				budget -= receipt.Length;
				if (apply)
				{
					if (!VerifyAndRemove(root, registry, log, stage, receipt))
					{
						held++;
						continue;
					}
					RetireReceipt();
				}
				else
				{
					using var check = candidate.Open(FileMode.Open, FileAccess.Read, FileShare.None);
				}
				count++;
				bytes += receipt.Length;

				void RetireReceipt()
				{
					try
					{
						file.Refresh();
						if (file.Exists && Link(file)) { unretired++; return; }
						file.Delete();
						index.Remove(stamp, token);
					}
					catch (Exception error) when (error is IOException or UnauthorizedAccessException)
					{
						// The log itself is already gone. Retry the receipt on the next scan.
						unretired++;
					}
				}
			}
			catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
			{
				held++;
			}
			finally
			{
				if (!more) last = stamp;
			}
		}

		return new($"Closed before {cutoff:u}, {count:N0} {"file".Pluralise(count != 1)} ({bytes:N0} {"byte".Pluralise(bytes != 1)}) " +
			(apply ? "removed." : "eligible for content verification.") +
			$" {held:N0} changed, busy, oversized or invalid. {missing:N0} missing." +
			(unretired > 0 ? $" {unretired:N0} {"receipt".Pluralise(unretired != 1)} could not be retired." : "") +
			(more ? " More registrations remain." : ""), more ? last : 0);
	}

	private static bool IsMissing(FileInfo file)
	{
		try
		{
			File.GetAttributes(file.FullName);
			return false;
		}
		catch (FileNotFoundException)
		{
			return file.LinkTarget is null;
		}
	}

	private static bool VerifyAndRemove(DirectoryInfo root, DirectoryInfo registry, FileInfo log,
		FileInfo stage, Receipt receipt)
	{
		// Move without replacement before hashing. The original name can be reused at any
		// point without making that replacement a deletion target. A crash leaves the
		// receipt and staged file together for the next pass to revalidate.
		if (LinkedDirectory(root, registry)) return false;
		if (!stage.Exists)
		{
			using (log.Open(FileMode.Open, FileAccess.Read, FileShare.None)) { }
			File.Move(log.FullName, stage.FullName);
		}

		try
		{
			stage.Refresh();
			if (!Matches(stage, receipt)) return false;
			using (var stream = stage.Open(FileMode.Open, FileAccess.Read, FileShare.None))
			{
				if (stream.Length != receipt.Length || Convert.ToHexString(SHA256.HashData(stream)) != receipt.Digest)
					return false;
			}
			stage.Refresh();
			if (!Matches(stage, receipt) || LinkedDirectory(root, registry)) return false;
			stage.Delete();
			return true;
		}
		finally
		{
			RestoreClaim(root, registry, log, stage);
		}
	}

	private static void RestoreClaim(DirectoryInfo root, DirectoryInfo registry, FileInfo log, FileInfo stage)
	{
		if (LinkedDirectory(root, registry)) return;
		stage.Refresh();
		if ((stage.Exists || stage.LinkTarget is not null) && IsMissing(log))
			File.Move(stage.FullName, log.FullName);
	}

	private static bool LinkedDirectory(DirectoryInfo root, DirectoryInfo registry)
	{
		root.Refresh();
		registry.Refresh();
		return Link(root) || Link(registry);
	}

	private static bool Matches(FileInfo file, Receipt receipt) =>
		file.Exists && !Link(file) && file.Length == receipt.Length && file.LastWriteTimeUtc == receipt.Written;

	private static long Stamp(string name) =>
		name.Length == 57 && name[19] == '-' && Guid.TryParseExact(name.AsSpan(20, 32), "N", out _) &&
		long.TryParse(name.AsSpan(0, 19), NumberStyles.None, CultureInfo.InvariantCulture, out var stamp) ? stamp : 0;

	private static Receipt? ReadReceipt(FileInfo file, DateTime cutoff)
	{
		if (Link(file) || file.Length is <= 0 or > 2048) return null;
		using var input = file.OpenRead();
		var receipt = JsonSerializer.Deserialize<Receipt>(input);
		if (receipt is null || !Enum.IsDefined(receipt.Kind) || receipt.Token == Guid.Empty ||
		    receipt.Closed.Kind != DateTimeKind.Utc || receipt.Opened.Kind != DateTimeKind.Utc ||
		    receipt.Written.Kind != DateTimeKind.Utc || receipt.Opened > receipt.Closed ||
		    receipt.Closed >= cutoff || receipt.Written >= cutoff || receipt.Length < 0 ||
		    receipt.Digest is not { Length: 64 } || ReceiptName(receipt.Closed, receipt.Token) != file.Name) return null;
		return receipt;
	}
}
