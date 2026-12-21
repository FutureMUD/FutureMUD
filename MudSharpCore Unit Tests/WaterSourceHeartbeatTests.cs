#nullable enable

using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp_Unit_Tests;

[TestClass]
public class WaterSourceHeartbeatTests
{
	private sealed class SourceProto : WaterSourceGameItemComponentProto
	{
		public SourceProto(IFuturemud world, double rate) : base(new MudSharp.Models.GameItemComponentProto
		{
			EditableItem = new MudSharp.Models.EditableItem(), Definition = "", Name = "Test source"
		}, world)
		{
			LiquidCapacity = 10.0;
			DefaultLiquid = Mock.Of<ILiquid>(x => x.Id == 1 && x.Density == 1.0);
			RefillRate = rate;
			UseOnOffForRefill = true;
		}
	}

	private static (WaterSourceGameItemComponent Source, HeartbeatManager Clock) Source(double rate)
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var clock = new HeartbeatManager(world.Object);
		world.SetupGet(x => x.HeartbeatManager).Returns(clock);
		var item = Mock.Of<IGameItem>(x => x.Gameworld == world.Object);
		return (new WaterSourceGameItemComponent(new SourceProto(world.Object, rate), item, true), clock);
	}

	private static void CheckSubscriptions(HeartbeatManager clock, int expected)
	{
		var report = new StringBuilder();
		clock.AppendPerformanceReport(report);
		StringAssert.Contains(report.ToString(), $"Fuzzy Five Second: {expected}{System.Environment.NewLine}");
	}

	[TestMethod]
	public void FiniteCistern_WithdrawAndLogin_NeverSchedulesRefills()
	{
		var (source, clock) = Source(0);
		source.ReduceLiquidQuantity(0.57, null!, "craft");
		source.Quit();
		source.Login();
		CheckSubscriptions(clock, 0);
		clock.ManuallyFireHeartbeat5Second();
		Assert.AreEqual(9.43, source.LiquidVolume, 0.00001);
	}

	[TestMethod]
	public void SlowRefill_RepeatedChecksAndTicks_KeepOneSubscriptionUntilFull()
	{
		var (source, clock) = Source(1);
		source.ReduceLiquidQuantity(3, null!, "craft");
		source.Login();
		source.Login();
		for (var volume = 8; volume <= 10; volume++)
		{
			CheckSubscriptions(clock, 1);
			clock.ManuallyFireHeartbeat5Second();
			Assert.AreEqual(volume, source.LiquidVolume, 0.00001);
		}

		CheckSubscriptions(clock, 0);
		source.ReduceLiquidQuantity(2, null!, "craft");
		CheckSubscriptions(clock, 1);
		source.Quit();
		CheckSubscriptions(clock, 0);
		source.Login();
		CheckSubscriptions(clock, 1);
		source.Delete();
		CheckSubscriptions(clock, 0);
	}

	[TestMethod]
	public void EmptySource_LargeRefill_StopsAtCapacity()
	{
		var (source, clock) = Source(20);
		source.ReduceLiquidQuantity(10, null!, "craft");
		CheckSubscriptions(clock, 1);
		clock.ManuallyFireHeartbeat5Second();
		Assert.AreEqual(10.0, source.LiquidVolume, 0.00001);
		CheckSubscriptions(clock, 0);
	}
}
