#nullable enable

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Computers;
using MudSharp.Construction.Grids;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;

namespace MudSharp_Unit_Tests;

public partial class ComputerWorkspaceRuntimeTests
{
	[TestMethod]
	public void WriteMediaFrame_ReachesSubscribedPlatformMonitorOnlyWhileServiceIsEnabled()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Scheduler).Returns(Mock.Of<IScheduler>());
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		world.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		var channel = new MediaChannelService(world.Object);
		world.SetupGet(x => x.MediaChannelService).Returns(channel);
		var media = new ComputerMediaService(world.Object);
		world.SetupGet(x => x.ComputerMediaService).Returns(media);
		var network = new ComputerMediaNetworkService(world.Object);

		// Use the physical interface routing and monitor presentation. Stub the room power and telecom route.
		var dispatch = CreateMediaHost(1);
		var platform = CreateMediaHost(2);
		var enabled = false;
		dispatch.Host.Setup(x => x.IsNetworkServiceEnabled("media")).Returns(() => enabled);
		dispatch.Host.SetupGet(x => x.MediaFeeds).Returns([new MediaFeedConfiguration("running", "media-in", true, [])]);
		world.SetupGet(x => x.Items).Returns(BuildRepository(new[] { dispatch.Item.Object, platform.Item.Object }).Object);
		var route = new ComputerNetworkHostSummary { Host = dispatch.Host.Object, Adapter = Mock.Of<INetworkAdapter>(), Grid = Mock.Of<ITelecommunicationsGrid>() };
		var routing = new Mock<IComputerExecutionService>();
		world.SetupGet(x => x.ComputerExecutionService).Returns(routing.Object);
		routing.Setup(x => x.ResolveReachableHost(platform.Host.Object, "dispatch", null)).Returns(route);
		routing.Setup(x => x.GetReachableHosts(platform.Host.Object, null)).Returns([route]);

		var clerk = CreateOwner(world.Object, 44L);
		PhysicalManipulationTestHelper.SetUpUsableHands(clerk);
		var splitter = new Mock<MediaSplitterGameItemComponent>(Hardware(3), new DisplaySplitterProto(world.Object), Peripheral(3)) { CallBase = true };
		splitter.SetupGet(x => x.MediaAvailable).Returns(true);
		channel.RegisterSink(splitter.Object);
		var monitors = new[] { 4L, 5L }.Select(id =>
		{
			var screen = new Mock<MediaMonitorGameItemComponent>(Hardware(id), new DisplayMonitorProto(world.Object), Peripheral(id)) { CallBase = true };
			screen.SetupGet(x => x.MediaAvailable).Returns(true);
			screen.Object.Connect(clerk.Object, splitter.Object);
			Assert.AreEqual(splitter.Object.MediaEndpoint, screen.Object.SourceBinding);
			channel.RegisterSink(screen.Object);
			return screen.Object;
		}).ToList();
		splitter.Object.Connect(clerk.Object, platform.Port);
		Assert.AreEqual(platform.Port.MediaEndpoint, splitter.Object.SourceBinding);

		Assert.IsFalse(network.SubscribeFeed(platform.Host.Object, "dispatch", "running", "media-out", null, null, null, out _, out _));
		enabled = true;
		Assert.IsTrue(network.SubscribeFeed(platform.Host.Object, "dispatch", "running", "media-out", null, null, null, out _, out var error), error);

		var engine = new ComputerExecutionService(world.Object);
		var owner = new StubComputerOwner(dispatch.Host.Object, "Dispatch") { FileSystemStorage = new ComputerMutableFileSystem(8192) };
		var program = (ComputerRuntimeExecutableBase)engine.CreateExecutable(owner, ComputerExecutableKind.Program, "Broadcast");
		program.ReturnType = ProgVariableTypes.Boolean;
		program.SourceCode = "return writemediaframe(\"media-out\", readfile(\"running.txt\"))";
		engine.SaveExecutable(owner, program);
		var compile = engine.CompileExecutable(program);
		Assert.IsTrue(compile.Success, compile.ErrorMessage);
		bool Emit(string text)
		{
			owner.FileSystemStorage.WriteFile("running.txt", text);
			var result = engine.Execute(clerk.Object, owner, program, Array.Empty<object?>());
			Assert.IsTrue(result.Success, result.ErrorMessage);
			return (bool)result.Process!.Result!;
		}

		Assert.IsTrue(Emit("08:10 Market  —  Boarding"));
		Assert.IsTrue(monitors.All(x => x.LatestFrame == "08:10 Market  —  Boarding"));
		enabled = false;
		Assert.IsTrue(Emit("08:10 Market  —  Departed"));
		Assert.IsTrue(monitors.All(x => x.LatestFrame == "08:10 Market  —  Boarding"));
		enabled = true;
		Assert.IsFalse(Emit("  "));
		Assert.IsFalse(Emit(new string('x', 4097)));
		Assert.IsFalse(Emit("line\u001b[2J"));
		Assert.IsTrue(Emit("08:10 Market  —  Departed"));
		Assert.IsTrue(monitors.All(x => x.LatestFrame == "08:10 Market  —  Departed"));

		IGameItem Peripheral(long id)
		{
			var item = new Mock<IGameItem>();
			item.SetupGet(x => x.Id).Returns(id);
			item.SetupGet(x => x.Gameworld).Returns(world.Object);
			item.Setup(x => x.ColocatedWith(It.IsAny<IPerceivable>())).Returns(true);
			return item.Object;
		}

		(Mock<IComputerMediaConfigurationHost> Host, Mock<IGameItem> Item, ComputerMediaInterfaceGameItemComponent Port) CreateMediaHost(long id)
		{
			var item = new Mock<IGameItem>();
			item.SetupGet(x => x.Id).Returns(id);
			item.SetupGet(x => x.Gameworld).Returns(world.Object);
			var host = new Mock<IComputerMediaConfigurationHost>();
			var component = host.As<IGameItemComponent>();
			host.SetupGet(x => x.OwnerHostItemId).Returns(id);
			host.SetupGet(x => x.Powered).Returns(true);
			var port = new Mock<ComputerMediaInterfaceGameItemComponent>(Hardware(id), new DisplayInterfaceProto(world.Object), item.Object) { CallBase = true };
			port.SetupGet(x => x.MediaAvailable).Returns(true);
			item.SetupGet(x => x.Components).Returns([component.Object, port.Object]);
			item.Setup(x => x.GetItemTypes<IComputerMediaInterface>()).Returns([port.Object]);
			channel.RegisterSink(port.Object);
			return (host, item, port.Object);
		}
	}

	private static MudSharp.Models.GameItemComponent Hardware(long id) => new() { Id = id, Definition = "<Definition/>" };

	private static MudSharp.Models.GameItemComponentProto DisplayPrototype() => new()
	{
		EditableItem = new MudSharp.Models.EditableItem(), Definition = "<Definition/>", Name = "Display hardware"
	};

	private sealed class DisplayInterfaceProto(IFuturemud world) : ComputerMediaInterfaceGameItemComponentProto(DisplayPrototype(), world);
	private sealed class DisplaySplitterProto(IFuturemud world) : MediaSplitterGameItemComponentProto(DisplayPrototype(), world);
	private sealed class DisplayMonitorProto(IFuturemud world) : MediaMonitorGameItemComponentProto(DisplayPrototype(), world);
}
