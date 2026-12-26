#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Network;
using MudSharp.PerceptionEngine;
using MudSharp.PerceptionEngine.Handlers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NetworkWorkflowTests
{
	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public async Task AttemptCommand_FailureClosesOnlyOffendingConnectionEvenIfLoggingFails(bool loggingFails)
	{
		var failedTransport = new TestConnectionTransport();
		var logs = new List<string>();
		using var failed = new PlayerConnection(failedTransport, TimeProvider.System, new TestNetworkTelemetry(), log =>
		{
			logs.Add(log);
			if (loggingFails) throw new System.IO.IOException("fixture log failure");
		});
		var failedContext = CreateControlContext(new List<string>());
		var failedOutput = new Mock<IOutputHandler>();
		failedOutput.SetupGet(x => x.HasBufferedOutput).Returns(true);
		failedContext.SetupGet(x => x.OutputHandler).Returns(failedOutput.Object);
		failedContext.Setup(x => x.CuePrompt()).Throws(new InvalidOperationException("fixture failed prompt"));
		failedContext.Setup(x => x.HandleCommand("get empty-stack"))
			.Throws(new InvalidOperationException("fixture command failure"));
		failed.Bind(failedContext.Object);
		failed.StartTransport();
		var healthyTransport = new TestConnectionTransport();
		using var healthy = new PlayerConnection(healthyTransport, TimeProvider.System, new TestNetworkTelemetry());
		var healthyCommands = new List<string>();
		healthy.Bind(CreateControlContext(healthyCommands).Object);
		healthy.StartTransport();
		failedTransport.QueueInput("get empty-stack\rqueued-command\r");
		healthyTransport.QueueInput("look\r");
		await WaitUntil(() => failed.HasIncomingCommands && healthy.HasIncomingCommands);

		failed.AttemptCommand();
		failed.AttemptCommand();
		failed.PrepareOutgoing();
		healthy.AttemptCommand();

		Assert.AreEqual(ConnectionState.Closing, failed.State);
		Assert.IsTrue(failed.IsReadyForDisposal);
		failedContext.Verify(x => x.HandleCommand("get empty-stack"), Times.Once);
		failedContext.Verify(x => x.HandleCommand("queued-command"), Times.Never);
		failedContext.Verify(x => x.CuePrompt(), Times.Never);
		failedContext.Verify(x => x.UpdateObservers(), Times.Never);
		Assert.AreEqual(1, logs.Count);
		StringAssert.Contains(logs[0], "get empty-stack");
		StringAssert.Contains(logs[0], "fixture command failure");
		StringAssert.Contains(logs[0], "Engine version:");
		StringAssert.Contains(logs[0], "Process terminating: False");
		CollectionAssert.AreEqual(new[] { "look" }, healthyCommands);
		Assert.AreEqual(ConnectionState.Open, healthy.State);
		await failed.TransportCompletion.WaitAsync(TimeSpan.FromSeconds(2));
	}

	[TestMethod]
	public async Task AttemptCommand_BrokenDiagnosticContext_PreservesExceptionAndInput()
	{
		var transport = new TestConnectionTransport();
		var reports = new List<string>();
		using var connection = new PlayerConnection(transport, TimeProvider.System, new TestNetworkTelemetry(), reports.Add);
		var context = CreateControlContext(new List<string>());
		context.Setup(x => x.HandleCommand("look"))
			.Callback(() => context.SetupGet(x => x.Actor).Throws(new InvalidOperationException("diagnostic failure")))
			.Throws(new InvalidOperationException("original command failure"));
		connection.Bind(context.Object);
		connection.StartTransport();
		transport.QueueInput("look\r");
		await WaitUntil(() => connection.HasIncomingCommands);

		connection.AttemptCommand();

		Assert.AreEqual(1, reports.Count);
		StringAssert.Contains(reports[0], "original command failure");
		StringAssert.Contains(reports[0], "Input: look");
		StringAssert.Contains(reports[0], "Character ID: unavailable");
		Assert.AreEqual(ConnectionState.Closing, connection.State);
		await connection.TransportCompletion.WaitAsync(TimeSpan.FromSeconds(2));
	}

	[TestMethod]
	public async Task PlayerConnection_DoesNotEnqueuePartialCommandBeforeLineEnding()
	{
		var fixture = await CreateConnectionFixture();
		try
		{
			WriteClientBytes(fixture.Client, Encoding.ASCII.GetBytes("loo"));
			await WaitUntil(() => fixture.Transport.ProcessedBytes >= 3);

			Assert.IsFalse(fixture.Connection.HasIncomingCommands);

			WriteClientBytes(fixture.Client, Encoding.ASCII.GetBytes("k\r"));
			await WaitUntil(() => fixture.Transport.ProcessedBytes >= 5);

			Assert.IsTrue(fixture.Connection.HasIncomingCommands);
			fixture.Connection.AttemptCommand();
			CollectionAssert.AreEqual(new[] { "look" }, fixture.Commands);
		}
		finally
		{
			fixture.Dispose();
		}
	}

	[TestMethod]
	public async Task PlayerConnection_DisconnectsWhenPartialCommandExceedsBufferLimit()
	{
		var fixture = await CreateConnectionFixture();
		try
		{
			var bytes = Enumerable.Repeat((byte)'x', Constants.PlayerConnectionBufferSize + 1).ToArray();
			WriteClientBytes(fixture.Client, bytes);

			await PumpIncomingUntilClosing(fixture.Connection);

			Assert.AreEqual(ConnectionState.Closing, fixture.Connection.State);
			Assert.IsFalse(fixture.Connection.HasIncomingCommands);
		}
		finally
		{
			fixture.Dispose();
		}
	}

	[TestMethod]
	public async Task PlayerConnection_DisconnectsWhenTelnetSubcommandExceedsBufferLimit()
	{
		var fixture = await CreateConnectionFixture();
		try
		{
			var bytes = new[] { Telnet.IAC, Telnet.SB }
				.Concat(Enumerable.Repeat((byte)'x', Constants.PlayerConnectionBufferSize))
				.ToArray();
			WriteClientBytes(fixture.Client, bytes);

			await PumpIncomingUntilClosing(fixture.Connection);

			Assert.AreEqual(ConnectionState.Closing, fixture.Connection.State);
			Assert.IsFalse(fixture.Connection.HasIncomingCommands);
		}
		finally
		{
			fixture.Dispose();
		}
	}

	[TestMethod]
	public async Task PlayerConnection_PreservesSplitTelnetNegotiationAndUsesEorPrompt()
	{
		var fixture = await CreateConnectionFixture();
		try
		{
			WriteClientBytes(fixture.Client, [Telnet.IAC, Telnet.DO]);
			await WaitUntil(() => fixture.Transport.ProcessedBytes >= 2);

			Assert.IsFalse(fixture.Connection.HasIncomingCommands);

			WriteClientBytes(fixture.Client, [Telnet.TELOPT_EOR]);
			await WaitUntil(() => fixture.Transport.ProcessedBytes >= 3);

			fixture.Connection.AddOutgoing("hello");
			fixture.Connection.SendOutgoing();

			var eorPrompt = new[] { Telnet.IAC, Telnet.EOR };
			var bytes = await ReadUntilSuffix(fixture.Client, eorPrompt);
			Assert.IsTrue(bytes.Length >= 2, "Expected output bytes from server.");
			CollectionAssert.AreEqual(eorPrompt, bytes[^2..]);
		}
		finally
		{
			fixture.Dispose();
		}
	}

	[TestMethod]
	public async Task PlayerConnection_DoesNotWarnWhenTimeoutDisabled()
	{
		var fixture = await CreateConnectionFixture(timeout: 0);
		try
		{
			fixture.Connection.WarnTimeout();

			Assert.IsFalse(fixture.Connection.HasOutgoingCommands);
		}
		finally
		{
			fixture.Dispose();
		}
	}

	[TestMethod]
	public void TcpServer_FloodWindowExpiresEvenAfterThreshold()
	{
		var server = new TCPServer(IPAddress.Loopback, 0);
		var address = IPAddress.Loopback;
		var now = DateTime.UtcNow;

		for (var i = 0; i < 30; i++)
		{
			Assert.IsFalse(server.RecordConnectionAttempt(address, now));
		}

		Assert.IsTrue(server.RecordConnectionAttempt(address, now));

		var later = now + server.IpFloodKeepAlive + TimeSpan.FromSeconds(1);
		Assert.IsFalse(server.RecordConnectionAttempt(address, later));
		Assert.AreEqual(1, server.ConnectionDictionary[address].NumberOfConnections);
	}

	[TestMethod]
	public async Task TcpServer_AdmitsAcceptedConnectionOnProcessingThread()
	{
		var connections = new List<IPlayerConnection>();
		var context = CreateControlContext(new List<string>());
		var callbackThread = 0;
		var server = new TCPServer(IPAddress.Loopback, 0);
		server.Bind(connections, connection =>
		{
			callbackThread = Environment.CurrentManagedThreadId;
			connection.Bind(context.Object);
			connections.Add(connection);
		});

		await server.StartAsync();
		using var client = new TcpClient();
		await client.ConnectAsync(IPAddress.Loopback, server.BoundPort);
		await WaitUntil(() => server.GetNetworkPerformanceSnapshot().AcceptedConnections == 1);

		var processingThread = Environment.CurrentManagedThreadId;
		server.ProcessPendingConnections();

		Assert.AreEqual(processingThread, callbackThread);
		Assert.AreEqual(1, connections.Count);
		await server.StopAsync();
		connections[0].Dispose();
	}

	[TestMethod]
	public async Task TcpServer_TrustedProxyHeaderUsesForwardedAddressForAdmissionAndConnection()
	{
		var connections = new List<IPlayerConnection>();
		var context = CreateControlContext(new List<string>());
		var server = new TCPServer(IPAddress.Loopback, 0);
		server.Bind(connections, connection =>
		{
			connection.Bind(context.Object);
			connections.Add(connection);
		});

		await server.StartAsync();
		using var client = new TcpClient();
		await client.ConnectAsync(IPAddress.Loopback, server.BoundPort);
		await client.GetStream().WriteAsync(
			"PROXY TCP4 203.0.113.42 127.0.0.1 43210 4000\r\n"u8.ToArray());
		await WaitUntil(() => server.GetNetworkPerformanceSnapshot().AcceptedConnections == 1);
		server.ProcessPendingConnections();

		Assert.AreEqual("203.0.113.42", connections.Single().IP);
		Assert.IsTrue(server.ConnectionDictionary.ContainsKey(IPAddress.Parse("203.0.113.42")));

		client.Dispose();
		await server.StopAsync();
		connections[0].Dispose();
	}

	[TestMethod]
	public async Task TcpServer_DirectClientInitialBytesArePreservedDuringProxyDetection()
	{
		var connections = new List<IPlayerConnection>();
		var commands = new List<string>();
		var context = CreateControlContext(commands);
		var server = new TCPServer(IPAddress.Loopback, 0);
		server.Bind(connections, connection =>
		{
			connection.Bind(context.Object);
			connections.Add(connection);
		});

		await server.StartAsync();
		using var client = new TcpClient();
		await client.ConnectAsync(IPAddress.Loopback, server.BoundPort);
		await client.GetStream().WriteAsync("look\r"u8.ToArray());
		await WaitUntil(() => server.GetNetworkPerformanceSnapshot().AcceptedConnections == 1);
		server.ProcessPendingConnections();
		await WaitUntil(() => connections.Single().HasIncomingCommands);
		connections[0].AttemptCommand();

		CollectionAssert.AreEqual(new[] { "look" }, commands);

		client.Dispose();
		await server.StopAsync();
		connections[0].Dispose();
	}

	[TestMethod]
	public void ProxyProtocolV1_RejectsAddressFamilyMismatch()
	{
		Assert.IsFalse(ProxyProtocolV1.TryParseHeader(
			"PROXY TCP4 2001:db8::1 :: 1234 4000\r\n"u8,
			out _));
	}

	[TestMethod]
	public async Task TcpServer_DuplicateStartThrowsAndRepeatedStopIsSafe()
	{
		var server = new TCPServer(IPAddress.Loopback, 0);
		server.Bind(new List<IPlayerConnection>(), _ => { });
		await server.StartAsync();

		await Assert.ThrowsExactlyAsync<ApplicationException>(async () => await server.StartAsync());
		await server.StopAsync();
		await server.StopAsync();

		Assert.IsFalse(server.IsListeningAndResponding);
	}

	[TestMethod]
	public async Task PlayerConnection_InputBackpressurePreservesEveryCommandInOrder()
	{
		var fixture = await CreateConnectionFixture();
		try
		{
			var expected = Enumerable.Range(0, 24).Select(x => $"command{x}").ToArray();
			var context = Mock.Get(fixture.Connection.ControlPuppet as IFuturemudControlContext ?? throw new AssertFailedException("Expected a connection controller."));
			context.SetupGet(x => x.AwaitingAccountSecurityWork).Returns(true);
			var payload = Encoding.ASCII.GetBytes(string.Join("\r", expected) + "\r");
			await fixture.Client.GetStream().WriteAsync(payload);
			await WaitUntil(() => fixture.Connection.HasIncomingCommands);
			fixture.Connection.AttemptCommand();
			Assert.AreEqual(0, fixture.Commands.Count, "Credential work must defer input without consuming it.");
			Assert.IsTrue(fixture.Connection.HasIncomingCommands);
			context.SetupGet(x => x.AwaitingAccountSecurityWork).Returns(false);

			await WaitUntil(() =>
			{
				while (fixture.Connection.HasIncomingCommands)
				{
					var delivered = fixture.Commands.Count;
					fixture.Connection.AttemptCommand();
					// The queue count includes a producer waiting to publish. Let
					// that producer resume before attempting to consume again.
					if (fixture.Commands.Count == delivered) break;
				}

				return fixture.Commands.Count == expected.Length;
			});

			CollectionAssert.AreEqual(expected, fixture.Commands);
		}
		finally
		{
			fixture.Dispose();
		}
	}

	[TestMethod]
	public async Task PlayerConnection_CharsetAccountMutationWaitsForGameThreadProcessing()
	{
		var fixture = await CreateConnectionFixture();
		try
		{
			var acknowledgement = new byte[] { Telnet.IAC, Telnet.SB, Telnet.CHARSET, Telnet.ACCEPTED }
				.Concat(Encoding.ASCII.GetBytes("UTF-8"))
				.Concat(new byte[] { Telnet.IAC, Telnet.SE })
				.ToArray();
			await fixture.Client.GetStream().WriteAsync(acknowledgement);
			await WaitUntil(() => fixture.Transport.ProcessedBytes >= acknowledgement.Length);

			Assert.IsFalse(fixture.Account.Object.UseUnicode);
			fixture.Connection.ProcessPendingTransportEvents();
			Assert.IsTrue(fixture.Account.Object.UseUnicode);
		}
		finally
		{
			fixture.Dispose();
		}
	}

	[TestMethod]
	public async Task CF16_PlayerConnection_NormalizesCompleteLatin1TextBeforeEncoding()
	{
		var transport = new TestConnectionTransport(maximumWriteSize: 2);
		using var connection = new PlayerConnection(transport, TimeProvider.System, new TestNetworkTelemetry());
		connection.Bind(CreateControlContext(new List<string>()).Object);
		connection.StartTransport();
		connection.AddOutgoing("\u001b[32me\u0301 Łódź Œuvre\u001b[0m");
		connection.SendOutgoing();
		connection.RequestClose(ConnectionCloseMode.Drain);
		await connection.TransportCompletion.WaitAsync(TimeSpan.FromSeconds(2));
		StringAssert.Contains(Encoding.Latin1.GetString(transport.Output), "\u001b[32mé Lódz OEuvre\u001b[0m");
	}

	[TestMethod]
	public async Task PlayerConnection_PartialWritesDrainInOrderBeforeGracefulClose()
	{
		var transport = new TestConnectionTransport(maximumWriteSize: 2);
		var telemetry = new TestNetworkTelemetry();
		var connection = new PlayerConnection(transport, TimeProvider.System, telemetry);
		var context = CreateControlContext(new List<string>());
		connection.Bind(context.Object);
		connection.StartTransport();
		connection.AddOutgoing("hello");
		connection.SendOutgoing();
		Assert.IsFalse(connection.HasOutgoingCommands, "Committed frames must not be re-enqueued every game tick.");
		connection.RequestClose(ConnectionCloseMode.Drain);

		await connection.TransportCompletion.WaitAsync(TimeSpan.FromSeconds(2));

		var output = transport.Output;
		CollectionAssert.AreEqual(new byte[] { Telnet.IAC, Telnet.WILL, Telnet.TELOPT_MXP }, output[..3]);
		StringAssert.Contains(Encoding.ASCII.GetString(output), "hello");
		CollectionAssert.AreEqual(new byte[] { Telnet.IAC, Telnet.GA }, output[^2..]);
		Assert.IsTrue(connection.IsReadyForDisposal);
		Assert.IsTrue(telemetry.WriteOperations > 1);
		connection.Dispose();
	}

	[TestMethod]
	public async Task PlayerConnection_StagedOutputLimitDisconnectsSlowClient()
	{
		var transport = new TestConnectionTransport();
		var telemetry = new TestNetworkTelemetry();
		var connection = new PlayerConnection(transport, TimeProvider.System, telemetry);
		connection.Bind(CreateControlContext(new List<string>()).Object);
		connection.StartTransport();

		connection.AddOutgoing(new string('x', 1_048_577));

		Assert.AreEqual(ConnectionState.Closing, connection.State);
		Assert.AreEqual(1, telemetry.SlowClientDisconnects);
		await connection.TransportCompletion.WaitAsync(TimeSpan.FromSeconds(2));
		connection.Dispose();
	}

	[TestMethod]
	public void PlayerOutputHandler_PaginatesAfterWrappingLongLines()
	{
		var handler = CreatePlayerOutputHandler(pageLength: 10, lineLength: 20);
		var text = string.Join(" ", Enumerable.Repeat("word", 100));

		handler.Send(text);

		StringAssert.Contains(handler.BufferedOutput, "Type more");
	}

	[TestMethod]
	public void PlayerOutputHandler_MoreDoesNotPromptWhenFinalPageExactlyFits()
	{
		var handler = CreatePlayerOutputHandler(pageLength: 10, lineLength: 80);
		var text = string.Join("\n", Enumerable.Range(1, 20).Select(x => $"line {x}"));

		handler.Send(text);
		handler.Flush();
		handler.More();

		Assert.IsFalse(handler.BufferedOutput.Contains("Type more", StringComparison.Ordinal));
	}

	private static async Task PumpIncomingUntilClosing(PlayerConnection connection)
	{
		for (var i = 0; i < 10 && connection.State != ConnectionState.Closing; i++)
		{
			await Task.Delay(25);
		}
	}

	private static PlayerOutputHandler CreatePlayerOutputHandler(int pageLength, int lineLength)
	{
		var account = new Mock<IAccount>();
		account.SetupGet(x => x.PageLength).Returns(pageLength);
		account.SetupGet(x => x.LineFormatLength).Returns(lineLength);
		account.SetupGet(x => x.AppendNewlinesBetweenMultipleEchoesPerPrompt).Returns(false);

		var character = new Mock<ICharacter>();
		character.SetupGet(x => x.Account).Returns(account.Object);

		return new PlayerOutputHandler(new StringBuilder(), character.Object);
	}

	private static async Task<ConnectionFixture> CreateConnectionFixture(int timeout = 60000)
	{
		var listener = new TcpListener(IPAddress.Loopback, 0);
		listener.Start();
		var endpoint = (IPEndPoint)listener.LocalEndpoint;
		var client = new TcpClient();
		var connectTask = client.ConnectAsync(endpoint.Address, endpoint.Port);
		var serverClient = await listener.AcceptTcpClientAsync();
		await connectTask;

		var commands = new List<string>();
		var account = new Mock<IAccount>();
		account.SetupProperty(x => x.UseUnicode, false);
		account.SetupGet(x => x.LineFormatLength).Returns(80);
		account.SetupGet(x => x.PageLength).Returns(50);

		var context = new Mock<IFuturemudControlContext>();
		context.SetupGet(x => x.Account).Returns(account.Object);
		context.SetupGet(x => x.Timeout).Returns(timeout);
		context.SetupGet(x => x.OutputHandler).Returns(new NonPlayerOutputHandler());
		context.SetupGet(x => x.Closing).Returns(false);
		context.Setup(x => x.HandleCommand(It.IsAny<string>()))
		       .Callback<string>(commands.Add);

		var transport = new ObservedTransport(new SocketConnectionTransport(serverClient));
		var connection = new PlayerConnection(transport, TimeProvider.System, new TestNetworkTelemetry());
		connection.Bind(context.Object);
		connection.StartTransport();
		await ReadAvailableBytes(client);

		return new ConnectionFixture(listener, client, connection, commands, account, transport);
	}

	private static Mock<IFuturemudControlContext> CreateControlContext(List<string> commands, int timeout = 60000)
	{
		var account = new Mock<IAccount>();
		account.SetupProperty(x => x.UseUnicode, false);
		account.SetupGet(x => x.LineFormatLength).Returns(80);
		account.SetupGet(x => x.PageLength).Returns(50);

		var context = new Mock<IFuturemudControlContext>();
		context.SetupGet(x => x.Account).Returns(account.Object);
		context.SetupGet(x => x.Timeout).Returns(timeout);
		context.SetupGet(x => x.OutputHandler).Returns(new NonPlayerOutputHandler());
		context.SetupGet(x => x.Closing).Returns(false);
		context.Setup(x => x.HandleCommand(It.IsAny<string>())).Callback<string>(commands.Add);
		return context;
	}

	private static async Task WaitUntil(Func<bool> predicate)
	{
		var stopwatch = Stopwatch.StartNew();
		while (!predicate() && stopwatch.Elapsed < TimeSpan.FromSeconds(2))
		{
			await Task.Delay(10);
		}

		Assert.IsTrue(predicate(), "Timed out waiting for the asynchronous network condition.");
	}

	private static void WriteClientBytes(TcpClient client, byte[] bytes)
	{
		client.GetStream().Write(bytes, 0, bytes.Length);
	}

	private static async Task<byte[]> ReadAvailableBytes(TcpClient client, int minimumBytes = 0)
	{
		var bytes = new List<byte>();
		var buffer = new byte[1024];
		var stopwatch = Stopwatch.StartNew();
		while (stopwatch.ElapsedMilliseconds < 1000)
		{
			while (client.Available > 0)
			{
				var count = client.GetStream().Read(buffer, 0, Math.Min(buffer.Length, client.Available));
				bytes.AddRange(buffer.Take(count));
			}

			if (minimumBytes == 0 || bytes.Count >= minimumBytes)
			{
				break;
			}

			await Task.Delay(10);
		}

		return bytes.ToArray();
	}

	private static async Task<byte[]> ReadUntilSuffix(TcpClient client, byte[] suffix)
	{
		var bytes = new List<byte>();
		var buffer = new byte[1024];
		var stopwatch = Stopwatch.StartNew();
		while (stopwatch.ElapsedMilliseconds < 1000)
		{
			while (client.Available > 0)
			{
				var count = client.GetStream().Read(buffer, 0, Math.Min(buffer.Length, client.Available));
				bytes.AddRange(buffer.Take(count));
			}

			if (bytes.Count >= suffix.Length && bytes.Skip(bytes.Count - suffix.Length).SequenceEqual(suffix))
			{
				break;
			}

			await Task.Delay(10);
		}

		return bytes.ToArray();
	}

	private sealed record ConnectionFixture(
		TcpListener Listener,
		TcpClient Client,
		PlayerConnection Connection,
		List<string> Commands,
		Mock<IAccount> Account,
		ObservedTransport Transport) : IDisposable
	{
		public void Dispose()
		{
			Connection.Dispose();
			Client.Dispose();
			Listener.Stop();
		}
	}

	private sealed class ObservedTransport(IConnectionTransport inner) : IConnectionTransport
	{
		private int _received;
		private int _processed;
		public int ProcessedBytes => Volatile.Read(ref _processed);
		public string IP => inner.IP;
		public EndPoint? RemoteEndPoint => inner.RemoteEndPoint;

		public async ValueTask<int> ReceiveAsync(Memory<byte> buffer, CancellationToken cancellationToken)
		{
			// The serial pump requests another read only after parsing the preceding bytes.
			Volatile.Write(ref _processed, _received);
			var count = await inner.ReceiveAsync(buffer, cancellationToken);
			_received += count;
			return count;
		}

		public ValueTask<int> SendAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken) =>
			inner.SendAsync(buffer, cancellationToken);
		public void Close() => inner.Close();
		public void Dispose() => inner.Dispose();
	}

	private sealed class TestConnectionTransport(int maximumWriteSize = int.MaxValue) : IConnectionTransport
	{
		private readonly List<byte> _output = [];
		private readonly Channel<byte[]> _input = Channel.CreateUnbounded<byte[]>();

		public void QueueInput(string text) => _input.Writer.TryWrite(Encoding.ASCII.GetBytes(text));

		public string IP => IPAddress.Loopback.ToString();
		public EndPoint RemoteEndPoint => new IPEndPoint(IPAddress.Loopback, 4000);
		public byte[] Output
		{
			get
			{
				lock (_output)
				{
					return _output.ToArray();
				}
			}
		}

		public async ValueTask<int> ReceiveAsync(Memory<byte> buffer, CancellationToken cancellationToken)
		{
			var input = await _input.Reader.ReadAsync(cancellationToken);
			input.AsMemory().CopyTo(buffer);
			return input.Length;
		}

		public ValueTask<int> SendAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken)
		{
			var count = Math.Min(maximumWriteSize, buffer.Length);
			lock (_output)
			{
				_output.AddRange(buffer.Span[..count].ToArray());
			}

			return ValueTask.FromResult(count);
		}

		public void Close() { }
		public void Dispose() { }
	}

	private sealed class TestNetworkTelemetry : INetworkTelemetrySink
	{
		public int WriteOperations { get; private set; }
		public int SlowClientDisconnects { get; private set; }
		public void RecordRead(int bytes) { }
		public void RecordWrite(int bytes) => WriteOperations++;
		public void RecordInputQueueDepth(int depth) { }
		public void RecordOutputQueueBytes(long bytes) { }
		public void RecordSlowClientDisconnect() => SlowClientDisconnects++;
		public void RecordReadError() { }
		public void RecordWriteError() { }
	}
}
