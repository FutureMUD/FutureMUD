using System.IO;
using MudSharp.Logging;

namespace MudSharp.Server;

internal class FutureMUDConsoleWriter : IDisposable
{
	private readonly RotatingLogWriter _file;
    private TextWriter doubleWriter;
    private TextWriter oldOut;

    private class DoubleWriter : TextWriter
    {
        private TextWriter one;
        private TextWriter two;

        public DoubleWriter(TextWriter one, TextWriter two)
        {
            this.one = one;
            this.two = two;
        }

        public override Encoding Encoding => one.Encoding;

        public override void Flush()
        {
            one.Flush();
            two.Flush();
        }

		public override void Write(string value)
		{
			one.Write(value);
			two.Write(value);
		}

        public override void Write(char value)
        {
            one.Write(value);
            two.Write(value);
        }
    }

    public FutureMUDConsoleWriter()
    {
        oldOut = Console.Out;

        try
        {
			_file = new RotatingLogWriter(EngineLogKind.Console);
			doubleWriter = new DoubleWriter(_file, oldOut);
        }
        catch (Exception e)
        {
            Console.WriteLine("Cannot open file for writing");
            Console.WriteLine(e.Message);
            return;
        }

        Console.SetOut(doubleWriter);
    }

    public void Dispose()
    {
        Console.SetOut(oldOut);
		_file?.Dispose();
    }
}
