#nullable enable

using System.IO;
using MudSharp.Server;

namespace MudSharp.Logging;

/// <summary>
/// Roll long-running writers at the next line boundary. Each segment has its own creation
/// receipt, issued only after that segment closes. Exception reports are already individual files.
/// </summary>
internal sealed class RotatingLogWriter : TextWriter
{
	private readonly EngineLogKind _kind;
	private readonly string _directory;
	private readonly int _limit;
	private RegisteredLogFile _file;
	private long _written;
	private bool _atBoundary;
	private bool _closed;

	internal RotatingLogWriter(EngineLogKind kind, string? directory = null, int limit = 16 * 1024 * 1024)
	{
		_kind = kind;
		_directory = Path.GetFullPath(directory ?? Environment.CurrentDirectory);
		_limit = limit;
		_file = Open();
	}

	internal string Name => _file.Name;
	public override Encoding Encoding => _file.Writer.Encoding;

	private RegisteredLogFile Open()
	{
		var result = new RegisteredLogFile(_kind, _directory);
		result.Writer.AutoFlush = _kind == EngineLogKind.Console;
		return result;
	}

	private void StartLine()
	{
		ObjectDisposedException.ThrowIf(_closed, this);
		if (!_atBoundary || _written < _limit) return;
		_written = 0;
		RegisteredLogFile next;
		try
		{
			next = Open();
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException)
		{
			ExceptionReporter.WriteFallback(null, "Could not start a new log segment. Continuing in the open file.");
			return;
		}

		var previous = _file;
		_file = next;
		previous.Dispose();
		if (_kind == EngineLogKind.Healing) next.Writer.WriteLine(HealingLogger.Columns);
	}

	public override void Write(char value)
	{
		StartLine();
		_file.Writer.Write(value);
		_written++;
		_atBoundary = value == '\n';
	}

	public override void Write(string? value) => Write(value.AsSpan());

	public override void Write(ReadOnlySpan<char> buffer)
	{
		while (!buffer.IsEmpty)
		{
			StartLine();
			var end = buffer.IndexOf('\n');
			var length = end < 0 ? buffer.Length : end + 1;
			_file.Writer.Write(buffer[..length]);
			_written += length;
			_atBoundary = end >= 0;
			buffer = buffer[length..];
		}
	}

	public override void Flush() => _file.Writer.Flush();

	protected override void Dispose(bool disposing)
	{
		if (disposing && !_closed)
		{
			_closed = true;
			_file.Dispose();
		}
		base.Dispose(disposing);
	}
}
