using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate.Time;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Crafts.Tools;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class WorkshopHost : FrameworkItem, IEmploymentHost, IHaveFuturemud, IHaveCurrency
	{
		public WorkshopHost(IFuturemud world, ICurrency currency, long id = 1)
		{
			_id = id;
			_name = "Workshop";
			Gameworld = world;
			Currency = currency;
			Employment = new EmploymentHostState(this);
		}

		public override string FrameworkItemType => "Workshop";
		public IFuturemud Gameworld { get; }
		public ICurrency Currency { get; set; }
		public EmploymentHostType EmploymentHostType => EmploymentHostType.Other;
		public IMarket? Market => null;
		public IEmploymentHostState Employment { get; }
	}

	private sealed class EquipmentFixture
	{
		public Mock<IFuturemud> World { get; } = new() { DefaultValue = DefaultValue.Mock };
		public IEmploymentHost Host { get; }
		public IRoom Room { get; } = UnifiedEmploymentDispatchTests.Room(21, "Workshop").Object;
		public Mock<ICharacter> Worker { get; }
		public Mock<IBody> Body { get; } = new();
		public Mock<IGameItem> Gear { get; }
		public EquipmentRequirement Rule { get; }
		public EmploymentEquipmentRegister Register => (EmploymentEquipmentRegister)Host.Equipment;
		public RegisteredEquipment Entry => Register.Find(85)!;
		public EquipmentCondition Condition => new(Rule.Key, Rule.ApprovalVersion, Rule.Purchase);
		public EmploymentTaskContext Context => new(Host);

		public EquipmentFixture(bool installed = false, bool register = true)
		{
			var currency = Currency().Object;
			Host = new WorkshopHost(World.Object, currency);
			World.Setup(x => x.Rooms.Get(21)).Returns(Room);
			Worker = Character(45, "Alba", gameworld: World.Object);
			Worker.SetupGet(x => x.Location).Returns(Room);
			Worker.SetupGet(x => x.Body).Returns(Body.Object);
			Body.SetupGet(x => x.Actor).Returns(Worker.Object);
			Host.Hire(Worker.Object, Offer(currency, EmploymentRole.Proprietor,
				EmploymentAuthority.ManageCraftRules | EmploymentAuthority.ManageStockRules |
				EmploymentAuthority.AssignTasks), null);
			Gear = NewTool(85);
			var requirement = new EquipmentRequirement("tools", 71, null, 1, 0, Room.Id,
				Function: EquipmentFunction.Tool, Installed: installed, ServiceCrafts: [42]);
			Assert.IsTrue(Register.TryConfigure(requirement, Worker.Object, out var why), why);
			Rule = Register.Requirement(requirement.Key)!;
			if (register) Assert.IsTrue(Register.TryRegister(Rule, Gear.Object, Worker.Object, out why), why);
		}

		public Mock<IGameItem> NewTool(long id)
		{
			var item = Item(id, "a pair of iron tongs", prototypeId: 71);
			item.SetupGet(x => x.Gameworld).Returns(World.Object);
			item.SetupGet(x => x.Quality).Returns(ItemQuality.Standard);
			item.SetupProperty(x => x.Condition, 1.0);
			item.SetupGet(x => x.DamageCondition).Returns(1);
			item.SetupGet(x => x.Location).Returns(Room);
			item.SetupGet(x => x.HasOwner).Returns(true);
			item.SetupGet(x => x.Owner).Returns(Host);
			item.Setup(x => x.IsOwnedBy(Host)).Returns(true);
			item.Setup(x => x.GetItemType<IToolItem>()).Returns(Mock.Of<IToolItem>());
			World.Setup(x => x.Items.Get(id)).Returns(item.Object);
			return item;
		}

		public void Hold()
		{
			Gear.SetupGet(x => x.InInventoryOf).Returns(Body.Object);
			Gear.SetupGet(x => x.Location).Returns((IRoom)null!);
		}

		public void PutBack()
		{
			Gear.SetupGet(x => x.InInventoryOf).Returns((IBody)null!);
			Gear.SetupGet(x => x.Location).Returns(Room);
		}

		public Mock<IEmploymentActiveTask> Service()
		{
			var task = new Mock<IEmploymentActiveTask>();
			task.SetupGet(x => x.Id).Returns(Guid.NewGuid());
			task.SetupGet(x => x.Employer).Returns(Host);
			task.SetupGet(x => x.AssignedEmployee).Returns(Worker.Object);
			task.SetupGet(x => x.Status).Returns(EmploymentTaskStatus.InProgress);
			task.SetupGet(x => x.ActionPlan).Returns(new EmploymentActionPlan([
				new EquipmentActionStep(new EquipmentInstruction("tools", Rule.ApprovalVersion, EquipmentOperation.Service, 85, 21)),
				new CraftTriggerActionStep("42"),
				new EquipmentActionStep(new EquipmentInstruction("tools", Rule.ApprovalVersion, EquipmentOperation.Return, 85, 21))
			]));
			return task;
		}

		public ConditionRepairInput Repair()
		{
			var tag = new Mock<ITag>();
			tag.SetupGet(x => x.Id).Returns(4);
			tag.Setup(x => x.IsA(tag.Object)).Returns(true);
			World.Setup(x => x.Tags.Get(4)).Returns(tag.Object);
			Gear.SetupGet(x => x.Tags).Returns([tag.Object]);
			return (ConditionRepairInput)CraftInputFactory.Factory.LoadInput(new MudSharp.Models.CraftInput
			{
				Id = 1, InputType = "ConditionRepair",
				Definition = "<Definition><TargetTagId>4</TargetTagId><TargetItemId>71</TargetItemId><RepairAmount>0.75</RepairAmount></Definition>"
			}, Mock.Of<ICraft>(), World.Object);
		}
	}

	[TestMethod]
	public void Equipment_ElapsedTimeSurvivesSignedCalendarRestartAndRejectsClockChanges()
	{
		var (shop, _) = ShopHost(93, "Workshop", Currency().Object, null);
		var zone = ManagerZone("1/january/1300");
		var clock = zone.FinancialPeriodReferenceClock;
		shop.SetupGet(x => x.EconomicZone).Returns(zone);
		clock.SetTime(MudTime.CreatePrimaryTime(0, 5, 9, clock.PrimaryTimezone, clock));
		var start = EmploymentEquipmentRegister.CurrentTime(shop.Object);
		Assert.IsLessThan(0L, start.Seconds);
		var loan = new RegisteredEquipment("hammer", 23, IssuedAt: start, MissingSince: start);
		var restored = JsonSerializer.Deserialize<RegisteredEquipment>(JsonSerializer.Serialize(loan))!;
		clock.SetTime(MudTime.CreatePrimaryTime(0, 7, 9, clock.PrimaryTimezone, clock));
		var now = EmploymentEquipmentRegister.CurrentTime(shop.Object);
		Assert.AreEqual(TimeSpan.FromMinutes(2), now.Since(restored.MissingSince!.Value));
		Assert.AreEqual(TimeSpan.FromMinutes(2), now.Since(restored.IssuedAt!.Value));
		Assert.IsNull(start.Since(now));
		Assert.IsNull(now.Since(start with { ClockId = -1 }));
		Assert.AreEqual(TimeSpan.FromSeconds(2), (now with { Seconds = 1 }).Since(start with { Seconds = -1 }));
	}

	[TestMethod]
	public void Equipment_ManualServiceSeparatesTheRepairTargetFromAnOrdinaryLoan()
	{
		var f = new EquipmentFixture();
		var repair = f.Repair();
		var tool = Mock.Of<ICraftTool>();
		f.Gear.Object.Condition = 0.42;
		f.Hold();
		Assert.IsTrue(f.Register.TryIssue(85, f.Worker.Object, out var why), why);
		Assert.IsFalse(CraftEmploymentSelection.PermitsInput(f.Worker.Object, repair, f.Gear.Object, null));
		Assert.IsTrue(CraftEmploymentSelection.PermitsTool(f.Worker.Object, tool, 1, f.Gear.Object, null));
		Assert.IsTrue(f.Register.TryIssue(85, f.Worker.Object, out why, service: true), why);
		Assert.IsTrue(CraftEmploymentSelection.PermitsInput(f.Worker.Object, repair, f.Gear.Object, null));
		Assert.IsFalse(CraftEmploymentSelection.PermitsTool(f.Worker.Object, tool, 1, f.Gear.Object, null));
		Assert.IsFalse(f.Register.TryIssue(85, f.Worker.Object, out _));
		var personal = f.NewTool(83);
		personal.SetupGet(x => x.Tags).Returns(f.Gear.Object.Tags);
		personal.Object.Condition = 0.10;
		f.Worker.SetupGet(x => x.DeepContextualItems).Returns([personal.Object, f.Gear.Object]);
		Assert.AreSame(f.Gear.Object, CraftEmploymentSelection.ScoutInputs(f.Worker.Object, repair, null).Single());
		var spare = f.NewTool(86);
		Assert.IsTrue(f.Register.TryRegister(f.Rule, spare.Object, f.Worker.Object, out why), why);
		Assert.IsFalse(f.Register.TryIssue(86, f.Worker.Object, out why, service: true));
		StringAssert.Contains(why, "already signed out");
		repair.CompleteInput(f.Gear.Object, repair.ReserveInput(f.Gear.Object));
		f.PutBack();
		Assert.IsTrue(f.Register.TryReturn(85, f.Worker.Object, out why), why);
		Assert.AreEqual(1, f.Entry.Services);
		Assert.IsNull(f.Entry.ServiceStartCondition);
		Assert.AreEqual(EquipmentAvailability.Ready, f.Register.Status(f.Entry));
	}

	[TestMethod]
	public void Equipment_FailedServiceRequiresInspectionOfTheArticleAndPreservesTheGoal()
	{
		var f = new EquipmentFixture(installed: true);
		var job = f.Service();
		f.Gear.Object.Condition = 0.18;
		Assert.IsTrue(f.Register.TryIssue(85, f.Worker.Object, out var why, true, job.Object.Id), why);
		job.SetupGet(x => x.Status).Returns(EmploymentTaskStatus.Failed);
		job.SetupGet(x => x.StepStates).Returns([EmploymentActionStepStatus.Failed, EmploymentActionStepStatus.Pending]);
		Assert.IsFalse(EmploymentEquipmentRegister.HasServiceInspectionGate(job.Object));
		job.SetupGet(x => x.StepStates).Returns([EmploymentActionStepStatus.Completed, EmploymentActionStepStatus.Failed,
			EmploymentActionStepStatus.Pending]);
		Assert.IsTrue(EmploymentEquipmentRegister.HasServiceInspectionGate(job.Object));
		f.Register.FinishTask(job.Object);
		Assert.AreEqual(EquipmentAvailability.Review, f.Register.Status(f.Entry));
		StringAssert.Contains(f.Entry.ServiceHold!, "failed");
		Assert.IsTrue(f.Register.TryReview(85, f.Worker.Object, out why), why);
		Assert.AreEqual(EquipmentAvailability.Withdrawn, f.Register.Status(f.Entry));
	}

	[TestMethod]
	public void Equipment_InRoomPhaseRetainsTheManualLoanUntilWorkStops()
	{
		var f = new EquipmentFixture();
		f.Hold();
		Assert.IsTrue(f.Register.TryIssue(85, f.Worker.Object, out _));
		f.PutBack();
		Mock.Get(f.Room).SetupGet(x => x.Characters).Returns([f.Worker.Object]);
		f.Worker.Setup(x => x.EffectsOfType<IActiveCraftEffect>()).Returns([Mock.Of<IActiveCraftEffect>()]);
		Assert.AreEqual(EquipmentAvailability.Busy, f.Register.Status(f.Entry));
		Assert.IsFalse(f.Condition.IsSatisfied(f.Context, DateTimeOffset.UtcNow, out _));
		Assert.IsFalse(f.Register.TryReturn(85, f.Worker.Object, out _));
		Assert.AreEqual(45L, f.Entry.CustodianId);
		f.Worker.Setup(x => x.EffectsOfType<IActiveCraftEffect>()).Returns([]);
		Assert.AreEqual(EquipmentAvailability.Recover, f.Register.Status(f.Entry));
		Assert.IsTrue(f.Register.TryReturn(85, f.Worker.Object, out _));
	}

	[TestMethod]
	public void Equipment_RejectsCustomerPropertyAndSaleContainersAndRequiresOneOwner()
	{
		var f = new EquipmentFixture(register: false);
		f.Gear.Setup(x => x.IsOwnedBy(f.Host)).Returns(false);
		Assert.IsFalse(f.Register.TryRegister(f.Rule, f.Gear.Object, f.Worker.Object, out _));
		Assert.IsFalse(EmploymentEquipmentRegister.Registered(f.Gear.Object));
		f.Gear.Setup(x => x.IsOwnedBy(f.Host)).Returns(true);
		Assert.IsTrue(f.Register.TryRegister(f.Rule, f.Gear.Object, f.Worker.Object, out var why), why);
		var other = new EmploymentEquipmentRegister(new WorkshopHost(f.World.Object, Currency().Object, 2));
		Assert.IsFalse(other.TryRegister(f.Rule, f.Gear.Object, f.Worker.Object, out _));
		var chest = Item(86, "a chest");
		chest.SetupGet(x => x.DeepItems).Returns([chest.Object, f.Gear.Object]);
		Assert.IsTrue(EmploymentEquipmentRegister.ContainsRegistered(chest.Object));
		Assert.IsFalse(CraftEmploymentSelection.PermitsInput(f.Worker.Object, Mock.Of<ICraftInput>(), chest.Object, null));
		Assert.IsTrue(f.Register.TryRelease(f.Entry, f.Worker.Object, out _));
		Assert.IsFalse(EmploymentEquipmentRegister.ContainsRegistered(chest.Object));
	}

	[TestMethod]
	public void Equipment_HealthyLoanSatisfiesTargetAndWithdrawalRemainsVisibleUntilReturn()
	{
		var f = new EquipmentFixture();
		f.Hold();
		Assert.IsTrue(f.Register.TryIssue(85, f.Worker.Object, out var why), why);
		Assert.AreEqual(45L, f.Entry.CustodianId);
		Assert.AreEqual(EquipmentAvailability.Issued, f.Register.Status(f.Entry));
		Assert.IsFalse(f.Condition.IsSatisfied(f.Context, DateTimeOffset.UtcNow, out _));
		Assert.IsFalse(f.Register.TryConfirmLoss(f.Entry, f.Worker.Object, out _));
		var overdue = f.Entry with { IssuedAt = f.Entry.IssuedAt!.Value with { Seconds = f.Entry.IssuedAt.Value.Seconds - 172800 } };
		Assert.AreEqual(EquipmentAvailability.Overdue, f.Register.Status(overdue));
		f.Gear.Object.Condition = 0.50;
		Assert.IsTrue(f.Condition.IsSatisfied(f.Context, DateTimeOffset.UtcNow, out _));
		Assert.AreEqual(EquipmentAvailability.ServiceDue, f.Register.Status(f.Entry));
		f.Gear.Object.Condition = 0.20;
		Assert.AreEqual(EquipmentAvailability.Withdrawn, f.Register.Status(f.Entry));
		Assert.IsFalse(f.Register.TryIssue(85, f.Worker.Object, out _));
		Assert.IsFalse(f.Register.TryIssue(85, Character(77, "Giulia", true).Object, out _, true));
		f.PutBack();
		Assert.IsTrue(f.Register.TryReturn(85, f.Worker.Object, out why), why);
		Assert.IsNull(f.Entry.CustodianId);
		Assert.AreEqual(EquipmentAvailability.Withdrawn, f.Register.Status(f.Entry));
		f.Gear.SetupGet(x => x.DamageCondition).Returns(0.12);
		f.Gear.Object.Condition = 1;
		Assert.AreEqual(EquipmentAvailability.Damaged, f.Register.Status(f.Entry));
		Assert.IsFalse(EmploymentEquipmentRegister.Usable(f.Rule, f.Gear.Object));
	}

	[TestMethod]
	public void Equipment_CapacityIsTotalAndDoesNotAcceptAPlainItemOrTheWrongComponent()
	{
		var f = new EquipmentFixture();
		var bin = new Mock<IContainer>();
		var load = Item(93, "wool");
		load.SetupGet(x => x.Weight).Returns(400);
		bin.SetupGet(x => x.RemainingContentsWeight).Returns(600);
		bin.SetupGet(x => x.Contents).Returns([load.Object]);
		var bins = f.Rule with { Function = EquipmentFunction.Container, MinimumCapacity = 1000 };
		Assert.IsFalse(EmploymentEquipmentRegister.Matches(bins, f.Gear.Object));
		f.Gear.Setup(x => x.GetItemType<IContainer>()).Returns(bin.Object);
		Assert.IsTrue(EmploymentEquipmentRegister.Matches(bins, f.Gear.Object));
		Assert.IsFalse(EmploymentEquipmentRegister.Matches(bins with { MinimumCapacity = 1001 }, f.Gear.Object));
		var buckets = bins with { Function = EquipmentFunction.LiquidContainer, MinimumCapacity = 10 };
		Assert.IsFalse(EmploymentEquipmentRegister.Matches(buckets, f.Gear.Object));
		var bucket = new Mock<ILiquidContainer>();
		bucket.SetupGet(x => x.OwnsLiquidMixture).Returns(true);
		bucket.SetupGet(x => x.LiquidCapacity).Returns(10);
		f.Gear.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(bucket.Object);
		Assert.IsTrue(EmploymentEquipmentRegister.Matches(buckets, f.Gear.Object));
		Assert.IsFalse(EmploymentEquipmentRegister.Matches(buckets with { MinimumCapacity = 11 }, f.Gear.Object));
		Assert.IsFalse(EmploymentEquipmentRegister.CanSource(bins, f.Gear.Object));
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void Equipment_MaintenanceUsesTheOriginalAndSurvivesReloadAndInterveningInspection(bool installed)
	{
		var f = new EquipmentFixture(installed);
		var task = f.Service().Object;
		var selection = new CraftEmploymentSelection(task, 1, null);
		var input = f.Repair();
		Assert.IsTrue(input.RefersToItemProto(71));
		f.Gear.Object.Condition = 0.4;
		if (!installed) f.Hold();
		Assert.IsTrue(f.Register.TryIssue(85, f.Worker.Object, out var why, true, task.Id), why);
		var spare = f.NewTool(86);
		Assert.IsTrue(f.Register.TryRegister(f.Rule, spare.Object, f.Worker.Object, out why), why);
		Assert.IsTrue(CraftEmploymentSelection.PermitsInput(f.Worker.Object, input, f.Gear.Object, selection));
		Assert.IsFalse(CraftEmploymentSelection.PermitsInput(f.Worker.Object, input, spare.Object, selection));
		Assert.IsTrue(CraftEmploymentSelection.PermitsTool(f.Worker.Object, Mock.Of<ICraftTool>(), 1, spare.Object, selection));
		Assert.IsFalse(CraftEmploymentSelection.PermitsTool(f.Worker.Object, Mock.Of<ICraftTool>(), 1, f.Gear.Object, selection));
		var reserved = input.ReserveInput(f.Gear.Object);
		var xml = XElement.Parse(reserved.SaveToXml().ToString());
		reserved.Quit();
		var loaded = (ConditionRepairInput.EquipmentRepairData)input.LoadDataFromXml(xml, f.World.Object);
		Assert.IsTrue(loaded.Available(f.Worker.Object, input, selection));
		f.Gear.Setup(x => x.IsOwnedBy(f.Host)).Returns(false);
		Assert.IsFalse(loaded.Available(f.Worker.Object, input, selection));
		f.Gear.Setup(x => x.IsOwnedBy(f.Host)).Returns(true);
		input.CompleteInput(f.Gear.Object, loaded);
		Assert.AreEqual(1.0, f.Gear.Object.Condition);
		f.Register.Inspect(f.Entry, EmploymentEquipmentRegister.CurrentTime(f.Host));
		Assert.IsTrue(f.Register.VerifyService(task, f.Worker.Object, out why), why);
		Assert.IsTrue(f.Register.VerifyService(task, f.Worker.Object, out why), why);
		Assert.AreEqual(1, f.Entry.Services);
		Assert.AreEqual(1.0, spare.Object.Condition);
		f.Gear.Object.Condition = 0.9;
		input.CompleteInput(f.Gear.Object, input.LoadDataFromXml(loaded.SaveToXml(), f.World.Object));
		Assert.AreEqual(0.9, f.Gear.Object.Condition);
		f.PutBack();
		Assert.IsTrue(f.Register.TryReturn(85, f.Worker.Object, out why, task.Id), why);
		Assert.AreEqual(EquipmentAvailability.Ready, f.Register.Status(f.Entry));
		Assert.IsNull(f.Entry.TaskId);
		f.Gear.Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	public void Equipment_CancelledMaintenanceOnRestartPreservesTheOriginalCustodyAndReviewHold()
	{
		var f = new EquipmentFixture();
		f.Gear.Object.Condition = 0.18;
		f.Hold();
		var job = f.Service();
		Assert.IsTrue(f.Register.TryIssue(85, f.Worker.Object, out var why, true, job.Object.Id), why);
		var data = f.Repair().ReserveInput(f.Gear.Object);
		data.Delete();
		f.Gear.Verify(x => x.Delete(), Times.Never);
		var register = new EmploymentEquipmentRegister(f.Host);
		register.Load(JsonSerializer.Deserialize<EquipmentRequirement>(JsonSerializer.Serialize(f.Rule))!);
		register.Load(JsonSerializer.Deserialize<RegisteredEquipment>(JsonSerializer.Serialize(f.Entry))!);
		register.ReconcileClaims([job.Object]);
		Assert.AreEqual(job.Object.Id, register.Find(85)!.TaskId);
		job.SetupGet(x => x.Status).Returns(EmploymentTaskStatus.Cancelled);
		register.ReconcileClaims([job.Object]);
		var recovered = register.Find(85)!;
		Assert.IsNull(recovered.TaskId);
		Assert.AreEqual(45L, recovered.CustodianId);
		Assert.AreEqual(EquipmentAvailability.Review, register.Status(recovered));
		Assert.AreEqual(0.18, f.Gear.Object.Condition);
		f.PutBack();
		Assert.IsTrue(register.TryReturn(85, f.Worker.Object, out why), why);
		Assert.IsTrue(register.TryReview(85, f.Worker.Object, out why), why);
		Assert.AreEqual(EquipmentAvailability.Withdrawn, register.Status(register.Find(85)!));
	}

	[TestMethod]
	public void Equipment_OnlyConfirmedLossCreatesAShortageAndEditsRevokeOldApproval()
	{
		var f = new EquipmentFixture();
		var approval = f.Condition;
		Assert.AreEqual(approval, EquipmentCondition.FromRecord(approval.StorageKey));
		Assert.IsNull(EquipmentCondition.FromRecord("tools:0:1").Approved(f.Host));
		f.Gear.SetupGet(x => x.Location).Returns((IRoom)null!);
		Assert.IsTrue(approval.IsSatisfied(f.Context, DateTimeOffset.UtcNow, out _));
		Assert.AreEqual(EquipmentAvailability.Missing, f.Register.Status(f.Entry));
		Assert.IsFalse(f.Register.TryConfirmLoss(f.Entry, f.Worker.Object, out _));
		f.Register.Load(f.Entry with { MissingSince = EmploymentEquipmentRegister.CurrentTime(f.Host) with { Seconds = 0 } });
		Assert.IsTrue(f.Register.TryConfirmLoss(f.Entry, f.Worker.Object, out _));
		Assert.IsTrue(f.Entry.Lost);
		Assert.IsFalse(f.Register.TryConfirmLoss(f.Entry, f.Worker.Object, out _));
		Assert.IsFalse(f.Register.TryConfigure(f.Rule with { Purchase = true }, f.Worker.Object, out _));
		var source = f.Rule with { Purchase = true, SupplierId = 8, SupplierLineId = 99, MaximumPrice = 11 };
		Assert.IsTrue(f.Register.TryConfigure(source, f.Worker.Object, out var why), why);
		Assert.IsNull(approval.Approved(f.Host));
		Assert.IsFalse(EmploymentEquipmentRegister.Valid(source with { MaximumPrice = 0 }));
		Assert.IsFalse(EmploymentEquipmentRegister.Valid(source with { Installed = true }));
		Assert.IsFalse(EmploymentEquipmentRegister.Valid(source with { WithdrawAt = 0.80 }));
		Assert.IsFalse(EmploymentEquipmentRegister.Valid(source with { MinimumCapacity = double.NaN }));
		f.PutBack();
		Assert.IsTrue(f.Register.TryReview(85, f.Worker.Object, out why), why);
		Assert.IsFalse(f.Entry.Lost);
	}

	[TestMethod]
	public void Equipment_ClaimExcludesOtherWorkersAndUnsignedIdenticalTools()
	{
		var f = new EquipmentFixture();
		var job = f.Service();
		job.SetupGet(x => x.ActionPlan).Returns(new EmploymentActionPlan([new CraftTriggerActionStep("42")]));
		var other = f.Service();
		other.SetupGet(x => x.ActionPlan).Returns(job.Object.ActionPlan);
		Assert.IsTrue(f.Register.TryClaimTools(job.Object, [85, 85], out _));
		Assert.IsFalse(f.Register.TryClaimTools(other.Object, [85], out _));
		var tool = Mock.Of<ICraftTool>();
		var current = new CraftEmploymentSelection(job.Object, 0, null);
		Assert.IsTrue(CraftEmploymentSelection.PermitsTool(f.Worker.Object, tool, 1, f.Gear.Object, current));
		Assert.IsFalse(CraftEmploymentSelection.PermitsTool(f.Worker.Object, tool, 1, f.Gear.Object,
			new CraftEmploymentSelection(other.Object, 0, null)));
		Assert.IsFalse(CraftEmploymentSelection.PermitsTool(f.Worker.Object, tool, 1, f.NewTool(89).Object, current));
		f.Gear.Object.Condition = 0.15;
		Assert.IsFalse(CraftEmploymentSelection.PermitsTool(f.Worker.Object, tool, 1, f.Gear.Object, current));
		Assert.IsTrue(f.Register.ReturnCraftTools(job.Object, f.Worker.Object, false, out _));
		Assert.IsNull(f.Entry.TaskId);
		Assert.AreEqual(0.15, f.Entry.Condition);
	}

	[TestMethod]
	public void Equipment_CraftPutsDownBinnedTool_ReturnRequiresPickupAndAvailableBin()
	{
		var f = new EquipmentFixture();
		var job = f.Service();
		job.SetupGet(x => x.ActionPlan).Returns(new EmploymentActionPlan([new CraftTriggerActionStep("42")]));
		var bin = f.NewTool(86).Object;
		var gear = f.Gear.Object;
		f.Register.Load(f.Rule with { BinId = bin.Id });
		f.Worker.Setup(x => x.CanSee(gear)).Returns(true);
		f.Worker.Setup(x => x.CanSee(bin)).Returns(true);
		f.Body.Setup(x => x.Get(gear)).Callback(f.Hold);
		f.Body.Setup(x => x.Put(gear, bin, null, 0, null, false, false)).Callback(() =>
		{
			f.Gear.SetupGet(x => x.InInventoryOf).Returns((IBody)null!);
			f.Gear.SetupGet(x => x.ContainedIn).Returns(bin);
		});

		Assert.IsTrue(f.Register.TryClaimTools(job.Object, [gear.Id], out _));
		Assert.IsFalse(f.Register.ReturnCraftTools(job.Object, f.Worker.Object, false, out var reason));
		StringAssert.Contains(reason, "free hands");
		Assert.AreEqual(job.Object.Id, f.Entry.TaskId);
		f.Body.Verify(x => x.Get(gear), Times.Never);
		f.Body.Setup(x => x.CanGet(gear, 0)).Returns(true);
		Assert.IsFalse(f.Register.ReturnCraftTools(job.Object, f.Worker.Object, false, out reason));
		StringAssert.Contains(reason, "return bin");
		Assert.AreSame(f.Body.Object, gear.InInventoryOf);
		Assert.AreEqual(job.Object.Id, f.Entry.TaskId);

		f.Body.Setup(x => x.CanPut(gear, bin, null, 0, false)).Returns(true);
		Assert.IsTrue(f.Register.ReturnCraftTools(job.Object, f.Worker.Object, false, out reason), reason);
		Assert.AreSame(bin, gear.ContainedIn);
		Assert.IsNull(f.Entry.TaskId);
		Assert.IsNull(f.Entry.CustodianId);
		f.Body.Verify(x => x.Get(gear), Times.Once);
		f.Body.Verify(x => x.Put(gear, bin, null, 0, null, false, false), Times.Once);
	}

	[TestMethod]
	public void Equipment_CraftPreservesPersonalSignOutEvenIfToolWasPutDown()
	{
		var f = new EquipmentFixture();
		var job = f.Service();
		job.SetupGet(x => x.ActionPlan).Returns(new EmploymentActionPlan([new CraftTriggerActionStep("42")]));
		f.Register.Load(f.Rule with { BinId = 86 });
		f.Register.Load(f.Entry with { CustodianId = f.Worker.Object.Id });
		Assert.IsTrue(f.Register.TryClaimTools(job.Object, [85], out _));
		Assert.IsTrue(f.Register.ReturnCraftTools(job.Object, f.Worker.Object, false, out var reason), reason);
		Assert.AreEqual(f.Worker.Object.Id, f.Entry.CustodianId);
		Assert.IsNull(f.Entry.TaskId);
		f.Body.Verify(x => x.Get(f.Gear.Object), Times.Never);
	}

	[TestMethod]
	public void Equipment_LiquidCanBeDrawnWithoutConsumingOrSharingAClaimedVessel()
	{
		var f = new EquipmentFixture();
		var vessel = new Mock<ILiquidContainer>();
		vessel.SetupGet(x => x.OwnsLiquidMixture).Returns(true);
		vessel.SetupGet(x => x.LiquidCapacity).Returns(5);
		vessel.SetupGet(x => x.LiquidVolume).Returns(3);
		f.Gear.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(vessel.Object);
		f.Register.Load(f.Rule with { Function = EquipmentFunction.LiquidContainer, MinimumCapacity = 5 });
		var liquid = new Mock<ICraftInput>();
		liquid.As<ICraftInputConsumeLiquid>();
		Assert.IsTrue(CraftEmploymentSelection.PermitsInput(f.Worker.Object, liquid.Object, f.Gear.Object, null));
		Assert.IsFalse(CraftEmploymentSelection.PermitsInput(f.Worker.Object, Mock.Of<ICraftInput>(), f.Gear.Object, null));
		var task = f.Service();
		task.SetupGet(x => x.ActionPlan).Returns(new EmploymentActionPlan([new CraftTriggerActionStep("42")]));
		Assert.IsTrue(f.Register.TryClaimTools(task.Object, [85], out _));
		Assert.IsFalse(CraftEmploymentSelection.PermitsInput(f.Worker.Object, liquid.Object, f.Gear.Object, null));
		Assert.IsTrue(CraftEmploymentSelection.PermitsInput(f.Worker.Object, liquid.Object, f.Gear.Object,
			new CraftEmploymentSelection(task.Object, 0, null)));
		Assert.IsTrue(f.Register.ReturnCraftTools(task.Object, f.Worker.Object, false, out _));
		Assert.IsNull(f.Entry.TaskId);
	}

	private sealed class DurationTool(IFuturemud world, bool use) : SimpleTool(new MudSharp.Models.CraftTool
	{
		Id = 1, Definition = "<Definition><TargetItemId>71</TargetItemId></Definition>", UseToolDuration = use
	}, Mock.Of<ICraft>(), world);

	[TestMethod]
	public void Equipment_CraftWearIsAccumulativeAndPreflightNeverSpendsDurability()
	{
		var f = new EquipmentFixture();
		var tool = new DurationTool(f.World.Object, true);
		var gear = f.Gear.Object;
		var native = Mock.Get(gear.GetItemType<IToolItem>());
		native.Setup(x => x.CanUseTool(null!, It.IsAny<TimeSpan>()))
		      .Returns((ITag? _, TimeSpan use) => use.TotalSeconds <= 8);
		var spent = new Dictionary<IGameItem, TimeSpan>(ReferenceEqualityComparer.Instance);
		Assert.IsTrue(Craft.CheckToolUsage([(gear, tool)], TimeSpan.FromSeconds(4), spent, out _));
		Assert.IsTrue(Craft.CheckToolUsage([(gear, tool)], TimeSpan.FromSeconds(4), spent, out _));
		Assert.IsFalse(Craft.CheckToolUsage([(gear, tool)], TimeSpan.FromSeconds(1), spent, out var exhausted));
		Assert.AreSame(gear, exhausted);
		Assert.IsTrue(Craft.CheckToolUsage([(gear, new DurationTool(f.World.Object, false))],
			TimeSpan.FromDays(1), spent, out _));
		Assert.AreEqual(TimeSpan.FromSeconds(8), spent[gear]);
		native.Verify(x => x.UseTool(It.IsAny<ITag>(), It.IsAny<TimeSpan>()), Times.Never);
	}

	[TestMethod]
	public void Equipment_ColdHostLoadPreservesRuleApprovalCustodyAndUniqueRegistration()
	{
		var initial = CaptureFMDBState();
		using var database = BuildContext();
		try
		{
			PrimeFMDB(database);
			var currency = Currency().Object;
			var actor = Character(33, "Keeper", true);
			var room = Room(21, "Stores").Object;
			var body = Mock.Of<IBody>(x => x.Actor == actor.Object);
			var world = Gameworld(currency, new Dictionary<long, ICharacter> { [33] = actor.Object }, [room]);
			var item = Item(625, "a saw", prototypeId: 71);
			item.SetupGet(x => x.Gameworld).Returns(world.Object);
			item.SetupGet(x => x.Quality).Returns(ItemQuality.Standard);
			item.SetupGet(x => x.Location).Returns(room);
			item.SetupGet(x => x.Condition).Returns(0.76);
			item.SetupGet(x => x.DamageCondition).Returns(1);
			item.Setup(x => x.IsOwnedBy(It.IsAny<IFrameworkItem>())).Returns(true);
			world.SetupGet(x => x.Items).Returns(new All<IGameItem> { item.Object });
			actor.SetupGet(x => x.Location).Returns(room);
			actor.SetupGet(x => x.Body).Returns(body);
			actor.SetupGet(x => x.Gameworld).Returns(world.Object);
			IEmploymentHost host = new PersistedEmploymentHost(81, "Stores", world.Object, currency);
			var register = EmploymentEquipmentRegister.For(host)!;
			Assert.IsTrue(register.TryConfigure(new EquipmentRequirement("saw", 71, null, 1, 1, 21,
				ServiceCrafts: [15, 16], SupplierId: 3, SupplierLineId: 42, MaximumPrice: 75, Purchase: true),
				actor.Object, out var why), why);
			var rule = register.Requirement("saw")!;
			Assert.IsTrue(register.TryRegister(rule, item.Object, actor.Object, out why), why);
			item.SetupGet(x => x.Location).Returns((IRoom)null!);
			item.SetupGet(x => x.InInventoryOf).Returns(body);
			Assert.IsTrue(register.TryIssue(625, actor.Object, out why), why);
			database.ChangeTracker.Clear();
			EmploymentEquipmentRegister.LoadIndex(world.Object);
			Assert.IsTrue(EmploymentEquipmentRegister.Registered(item.Object));
			IEmploymentHost reloaded = new PersistedEmploymentHost(81, "Stores", world.Object, currency);
			var configuration = reloaded.Equipment.Requirement("saw")!;
			Assert.AreEqual(rule.ApprovalVersion, configuration.ApprovalVersion);
			Assert.AreEqual(75m, configuration.MaximumPrice);
			CollectionAssert.AreEqual(new long[] { 15, 16 }, configuration.ServiceCrafts!);
			var record = reloaded.Equipment.Items.Single();
			Assert.AreEqual(625L, record.ItemId);
			Assert.AreEqual(33L, record.CustodianId);
			Assert.AreEqual(0.76, record.Condition);
			Assert.AreEqual(1, database.EmploymentEquipmentItems.Count());
		}
		finally
		{
			RestoreFMDBState(initial);
		}
	}
}
