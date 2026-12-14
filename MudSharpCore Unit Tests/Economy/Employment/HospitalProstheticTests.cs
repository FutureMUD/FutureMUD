#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Health;
using MudSharp.Health.Surgery;
using MudSharp.NPC;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class FittingVisit : IDisposable
	{
		public HospitalConsentFixture Desk { get; }
		public SurgicalVisit Surgery { get; } = new(tools: false);
		public Mock<ICharacter> Patient { get; }
		public Mock<INPC> Fitter { get; }
		public InstallProstheticProcedure Procedure { get; }
		public Mock<IGameItem> Hand { get; }
		public Mock<IProsthetic> Device => Mock.Get(Hand.Object.GetItemType<IProsthetic>()!);
		public List<IGameItem> Held { get; } = [];
		public List<IProsthetic> Worn { get; } = [];
		public List<SurgicalProcedureEffect> Actions { get; } = [];
		public Mock<ICheck> Check { get; } = new();
		public EmploymentTaskContext Context { get; }
		public IHospital Hospital => Desk.Hospital.Object;
		public const string Order = "hospital request \"Carved hand fitting\" params carved";

		public FittingVisit(bool gift = false, bool useCurrentDatabase = false)
		{
			Desk = new HospitalConsentFixture(useCurrentDatabase);
			Patient = gift ? Desk.Patient : Desk.Requester;
			var world = Mock.Get(Hospital.Gameworld);
			var body = Surgery.PatientBody;
			Patient.SetupGet(x => x.Body).Returns(body.Object);
			Patient.SetupGet(x => x.Gender).Returns(Gendering.Get("male"));
			body.SetupGet(x => x.Id).Returns(51);
			body.SetupGet(x => x.Actor).Returns(Patient.Object);
			body.SetupGet(x => x.Bodyparts).Returns([Surgery.Site, Surgery.Other]);
			body.SetupGet(x => x.ExposedBodyparts).Returns([Surgery.Site, Surgery.Other]);
			body.SetupGet(x => x.SeveredRoots).Returns([Surgery.Limb]);
			body.SetupGet(x => x.VisiblySeveredBodyparts).Returns([Surgery.Limb]);
			body.SetupGet(x => x.Prosthetics).Returns(Worn);
			body.Setup(x => x.InstallProsthetic(It.IsAny<IProsthetic>())).Callback<IProsthetic>(device =>
			{
				Worn.Add(device);
				Mock.Get(device).SetupGet(x => x.InstalledBody).Returns(body.Object);
			});

			Desk.Hospital.SetupGet(x => x.Name).Returns("Hedge Witch");
			Desk.Hospital.SetupGet(x => x.OperatingTheatres).Returns([Surgery.Theatre.Object]);
			Desk.Hospital.SetupGet(x => x.RecoveryRooms).Returns([Surgery.Theatre.Object]);
			Desk.Hospital.SetupGet(x => x.Locations).Returns([Desk.Reception.Object, Surgery.Theatre.Object]);
			Desk.Hospital.SetupGet(x => x.ServiceRequests).Returns(Desk.Requests);
			Desk.Hospital.Setup(x => x.ServiceByIdOrName("Carved hand fitting")).Returns(Desk.Service.Object);
			Desk.Hospital.Setup(x => x.DebtAccountFor(Patient.Object, It.IsAny<bool>())).Returns(Desk.Account.Object);
			Fitter = Mock.Get((INPC)Hospital.EmploymentContracts.Single().Employee);
			Fitter.SetupGet(x => x.Body).Returns(Surgery.DoctorBody.Object);
			Fitter.SetupGet(x => x.Gameworld).Returns(world.Object);
			Fitter.SetupGet(x => x.Knowledges).Returns([Surgery.Knowledge]);
			Fitter.Setup(x => x.ColocatedWith(Patient.Object)).Returns(true);
			Fitter.Setup(x => x.TargetHeldItem("carved")).Returns(() => Held.FirstOrDefault());
			Fitter.Setup(x => x.CombinedEffectsOfType<SurgicalProcedureEffect>()).Returns(Actions);
			Fitter.Setup(x => x.AddEffect(It.IsAny<SurgicalProcedureEffect>(), It.IsAny<TimeSpan>()))
				.Callback<IEffect, TimeSpan>((effect, _) => Actions.Add((SurgicalProcedureEffect)effect));
			Fitter.Setup(x => x.RemoveEffect(It.IsAny<SurgicalProcedureEffect>(), It.IsAny<bool>()))
				.Callback<IEffect, bool>((effect, remove) =>
				{
					if (Actions.Remove((SurgicalProcedureEffect)effect) && remove) effect.RemovalEffect();
				});
			world.Setup(x => x.TryGetCharacter(Fitter.Object.Id, true)).Returns(Fitter.Object);
			Surgery.DoctorBody.SetupGet(x => x.FunctioningFreeHands).Returns(Surgery.DoctorBody.Object.HoldLocs);
			Surgery.DoctorBody.SetupGet(x => x.HeldItems).Returns(Held);
			Surgery.DoctorBody.SetupGet(x => x.HeldOrWieldedItems).Returns(Held);
			Surgery.DoctorBody.Setup(x => x.Take(It.IsAny<IGameItem>()))
				.Callback<IGameItem>(item => Held.Remove(item));
			foreach (var supply in Surgery.Stock)
			{
				var tool = Mock.Get(supply);
				tool.Setup(x => x.Equals(It.IsAny<IGameItem>())).Returns((IGameItem other) => ReferenceEquals(other, supply));
				tool.SetupGet(x => x.InInventoryOf).Returns(() => Held.Contains(supply) ? Surgery.DoctorBody.Object : null!);
				tool.Setup(x => x.IsInInventory(Surgery.DoctorBody.Object)).Returns(() => Held.Contains(supply));
				Surgery.Theatre.Setup(x => x.CanGet(supply, Fitter.Object)).Returns(true);
			}

			Surgery.DoctorBody.Setup(x => x.Get(It.IsAny<IGameItem>(), 1, null, false, ItemCanGetIgnore.IgnoreInventoryPlans))
				.Callback<IGameItem, int, MudSharp.PerceptionEngine.IEmote?, bool, ItemCanGetIgnore>((item, _, _, _, _) =>
				{
					Surgery.Stock.Remove(item);
					Held.Add(item);
				});
			Hand = CarvedHand(640);
			Held.Add(Hand.Object);
			var model = new MudSharp.Models.SurgicalProcedure
			{
				Id = 31, Name = "Woodwork", ProcedureName = "Hedge Hand Fitting",
				KnowledgeRequiredId = Surgery.Knowledge.Id, TargetBodyTypeId = body.Object.Prototype.Id,
				ProcedureBeginEmote = "@ begin|begins fitting $2 to $1.", ProcedureGerund = "fitting",
				Definition = """<Definition><Parts forbidden="true" /></Definition>"""
			};
			for (var phase = 1; phase <= 2; phase++)
			{
				model.SurgicalProcedurePhases.Add(new MudSharp.Models.SurgicalProcedurePhase
				{
					PhaseNumber = phase, PhaseEmote = "@ check|checks the fit for $1.", BaseLengthInSeconds = 15,
					InventoryActionPlan = """<Plan><Action state="held" tag="101" quantity="1" /></Plan>"""
				});
			}

			Procedure = new InstallProstheticProcedure(model, Surgery.World.Object);
			Check.SetReturnsDefault(CheckOutcome.SimpleOutcome(Procedure.Check, Outcome.Pass));
			world.Setup(x => x.GetCheck(Procedure.Check)).Returns(Check.Object);
			Surgery.World.Setup(x => x.GetCheck(Procedure.Check)).Returns(Check.Object);
			world.SetupGet(x => x.SurgicalProcedures).Returns(new All<ISurgicalProcedure> { Procedure });
			Desk.Service.SetupGet(x => x.SurgicalProcedure).Returns(Procedure);
			Desk.Service.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.InstallProsthetic);
			Desk.Service.SetupGet(x => x.PreferOperatingTheatre).Returns(true);
			Desk.Service.SetupGet(x => x.RequiresRecovery).Returns(true);
			Desk.Service.SetupGet(x => x.Name).Returns("Carved hand fitting");
			Context = new EmploymentTaskContext(Hospital);
		}

		public Mock<IGameItem> CarvedHand(long id)
		{
			var item = Item(id, "a carved wooden hand", prototypeId: 36);
			item.Setup(x => x.Equals(It.IsAny<IGameItem>())).Returns((IGameItem other) => ReferenceEquals(other, item.Object));
			var hold = new Mock<IHoldable>();
			hold.SetupGet(x => x.IsHoldable).Returns(true);
			hold.SetupGet(x => x.HeldBy).Returns(() => Held.Contains(item.Object) ? Surgery.DoctorBody.Object : null!);
			var device = new Mock<IProsthetic>();
			device.SetupGet(x => x.Parent).Returns(item.Object);
			device.SetupGet(x => x.Functional).Returns(true);
			device.SetupGet(x => x.TargetBody).Returns(Surgery.PatientBody.Object.Prototype);
			device.SetupGet(x => x.TargetBodypart).Returns(Surgery.Limb);
			item.SetupGet(x => x.InInventoryOf).Returns(() => hold.Object.HeldBy ?? device.Object.InstalledBody);
			item.Setup(x => x.GetItemType<IProsthetic>()).Returns(device.Object);
			item.Setup(x => x.GetItemType<IHoldable>()).Returns(hold.Object);
			item.Setup(x => x.IsInInventory(Surgery.DoctorBody.Object)).Returns(() => Held.Contains(item.Object));
			return item;
		}

		public IHospitalServiceRequest Book()
		{
			Desk.Command(Order + " debt");
			Assert.HasCount(1, Desk.Requests, string.Join("\n", Desk.PayerOutput));
			return Desk.Requests.Single();
		}

		public EmploymentActionStepResult Execute(IHospitalServiceRequest request)
		{
			var task = Hospital.TaskBoard.ActiveTasks.Single();
			Context.HydrateTaskState(task, task.ActionPlan.Steps.Count - 1);
			Fitter.SetupGet(x => x.Location).Returns(Surgery.Theatre.Object);
			Patient.SetupGet(x => x.Location).Returns(Surgery.Theatre.Object);
			return HospitalMedicalServiceRunner.ExecuteServiceRequest(Context, Fitter.Object, Hospital, request);
		}

		public SurgicalProcedureEffect Start(IHospitalServiceRequest request)
		{
			var result = Execute(request);
			Assert.IsTrue(result.Success, result.Message);
			Assert.IsFalse(result.Completed);
			return Actions.Single();
		}

		public List<IEmote> CapturePhaseEmotes()
		{
			var output = new Mock<IOutputHandler>();
			output.SetupGet(x => x.Perceiver).Returns(Fitter.Object);
			Fitter.SetupGet(x => x.OutputHandler).Returns(output.Object);
			var messages = new List<IEmote>();
			Surgery.Theatre.Setup(x => x.HandleRoomEcho(It.IsAny<IEmoteOutput>(), It.IsAny<RoomLayer?>()))
				.Callback<IEmoteOutput, RoomLayer?>((echo, _) => messages.Add(echo.DefaultEmote));
			return messages;
		}

		public HospitalServiceRequest Reload(IHospitalServiceRequest request)
		{
			using (new FMDB())
			{
				request.Save();
				FMDB.Context.SaveChanges();
				FMDB.Context.ChangeTracker.Clear();
				var row = FMDB.Context.HospitalServiceRequests.Single(x => x.Id == request.Id);
				return new HospitalServiceRequest(row, Hospital);
			}
		}

		public void Dispose() => Desk.Dispose();
	}

	[TestMethod]
	public void HospitalProsthetic_CounterPinsTheActualDeviceFitterAndSeverAndChargesOnlyOnce()
	{
		using var visit = new FittingVisit();
		var request = visit.Book();
		var plan = HospitalProstheticPlan.For(request)!;
		Assert.AreEqual(visit.Hand.Object.Id, plan.ItemId);
		Assert.AreEqual(visit.Fitter.Object.Id, plan.FitterId);
		Assert.AreEqual(visit.Surgery.Limb.Id, plan.SeverId);
		Assert.AreEqual(visit.Surgery.Theatre.Object.Id, request.OperatingTheatreRoomId);
		Assert.AreEqual(12M, request.DebtCharged);
		Assert.IsFalse(plan.Started);
		Assert.HasCount(1, visit.Hospital.TaskBoard.ActiveTasks);
		Assert.AreSame(visit.Hand.Object, visit.Held.Single());
		Assert.IsEmpty(visit.Worn);
		var receipt = string.Join(" ", visit.Desk.PayerOutput);
		StringAssert.Contains(receipt, "a carved wooden hand");
		StringAssert.Contains(receipt, "item #640");
		Assert.IsFalse(receipt.Contains("hospital-prosthetic-"));
		visit.Desk.Command(FittingVisit.Order + " debt");
		Assert.HasCount(1, visit.Desk.Requests);
		visit.Desk.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	public void HospitalProsthetic_NativeSuccessTransfersTheOneObjectAndRecoversInPlace()
	{
		using var visit = new FittingVisit();
		var request = visit.Book();
		var effect = visit.Start(request);
		Assert.AreSame(visit.Hand.Object, effect.AdditionalArguments[0]);
		Assert.IsTrue(HospitalProstheticPlan.For(request)!.Started);
		Assert.IsNull(effect.HospitalPhaseFailure!());
		Assert.IsFalse(visit.Execute(request).Completed);
		Assert.HasCount(1, visit.Actions);
		effect.CurrentCount = effect.FireOnCount;
		effect.RemovalEffect();
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status, request.OperationalNotes);
		Assert.AreSame(visit.Device.Object, visit.Worn.Single());
		Assert.AreSame(visit.Patient.Object.Body, visit.Hand.Object.InInventoryOf);
		Assert.IsFalse(visit.Held.Contains(visit.Hand.Object));
		Assert.AreEqual(visit.Surgery.Theatre.Object.Id, request.RecoveryRoomId);
		StringAssert.Contains(string.Join(" ", visit.Desk.PayerOutput), "remain here for recovery");
		Assert.IsEmpty(visit.Surgery.OpenSites);
		visit.Surgery.PatientBody.Verify(x => x.InstallProsthetic(visit.Device.Object), Times.Once);
		visit.Desk.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	[DataRow("intact")]
	[DataRow("wrong sever")]
	[DataRow("concealed")]
	[DataRow("wrong body")]
	[DataRow("already fitted")]
	[DataRow("unknown procedure")]
	[DataRow("missing tool")]
	[DataRow("tool at counter")]
	[DataRow("no free hand")]
	[DataRow("device as tool")]
	[DataRow("not holding")]
	[DataRow("unsaved item")]
	[DataRow("unsaved body")]
	[DataRow("deleted")]
	[DataRow("other custodian")]
	[DataRow("device in container")]
	[DataRow("stack")]
	[DataRow("invalid keyword")]
	[DataRow("internal payload")]
	public void HospitalProsthetic_RejectsUnsuitableFittingBeforeItCreatesOrChargesAnOrder(string problem)
	{
		using var visit = new FittingVisit();
		var surgery = visit.Surgery;
		var command = FittingVisit.Order;
		switch (problem)
		{
			case "intact": surgery.PatientBody.SetupGet(x => x.SeveredRoots).Returns([]); break;
			case "wrong sever": visit.Device.SetupGet(x => x.TargetBodypart).Returns(surgery.Other); break;
			case "concealed": surgery.PatientBody.SetupGet(x => x.VisiblySeveredBodyparts).Returns([]); break;
			case "wrong body":
				var wrong = Mock.Of<IBodyPrototype>();
				Mock.Get(surgery.PatientBody.Object.Prototype).Setup(x => x.CountsAs(wrong)).Returns(false);
				visit.Device.SetupGet(x => x.TargetBody).Returns(wrong);
				break;
			case "already fitted":
				visit.Worn.Add(Mock.Of<IProsthetic>(x => x.TargetBodypart == surgery.Limb));
				break;
			case "unknown procedure": visit.Fitter.SetupGet(x => x.Knowledges).Returns([]); break;
			case "missing tool": surgery.Stock.Clear(); break;
			case "tool at counter":
				surgery.Stock.Clear();
				visit.Desk.Reception.SetupGet(x => x.GameItems).Returns([surgery.Instrument]);
				Mock.Get(surgery.Instrument).SetupGet(x => x.Location).Returns(visit.Desk.Reception.Object);
				break;
			case "no free hand": surgery.DoctorBody.SetupGet(x => x.FunctioningFreeHands).Returns([]); break;
			case "device as tool":
				visit.Hand.Setup(x => x.IsA(It.IsAny<ITag>())).Returns(true);
				surgery.Stock.Clear();
				break;
			case "not holding": visit.Held.Clear(); break;
			case "unsaved item": visit.Hand.SetupGet(x => x.Id).Returns(0L); break;
			case "unsaved body": surgery.PatientBody.SetupGet(x => x.Id).Returns(0L); break;
			case "deleted": visit.Hand.SetupGet(x => x.Deleted).Returns(true); break;
			case "other custodian": visit.Hand.SetupGet(x => x.InInventoryOf).Returns(surgery.PatientBody.Object); break;
			case "device in container": visit.Hand.SetupGet(x => x.ContainedIn).Returns(surgery.Pack); break;
			case "stack": visit.Hand.Setup(x => x.GetItemType<IStackable>()).Returns(Mock.Of<IStackable>(x => x.Quantity == 2)); break;
			case "invalid keyword": command += "missing"; break;
			case "internal payload": command = command.Replace("carved", "hospital-prosthetic-v1:malformed"); break;
			default: Assert.Fail(problem); break;
		}

		visit.Desk.Command(command + " debt");
		visit.Desk.AssertNoBooking();
		Assert.IsEmpty(visit.Actions);
		StringAssert.Contains(visit.Desk.PayerOutput.Last(), "unavailable");
		surgery.DoctorBody.Verify(x => x.Take(It.IsAny<IGameItem>()), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalProsthetic_CashOfferIdentifiesTheDeviceAndRefusesAnIdenticalSubstitute(bool swap)
	{
		using var visit = new FittingVisit(gift: true);
		var pile = visit.Desk.GiveCash(12M);
		visit.Desk.Command(FittingVisit.Order + " for patient cash");
		Assert.HasCount(1, visit.Desk.Offers, string.Join(" ", visit.Desk.PayerOutput));
		var proposal = visit.Desk.Offers.Single().Proposal;
		var terms = proposal.Describe(visit.Patient.Object).StripANSIColour();
		StringAssert.Contains(terms, "a carved wooden hand");
		StringAssert.Contains(terms, "item #640");
		StringAssert.Contains(terms, "at the hand");
		StringAssert.Contains(terms, "one attempt");
		visit.Desk.AssertNoBooking();
		Assert.AreEqual(12M, pile.TotalValue);
		if (swap) visit.Held[0] = visit.CarvedHand(641).Object;
		proposal.Accept();
		proposal.Accept();
		if (swap)
		{
			visit.Desk.AssertNoBooking();
			Assert.AreEqual(12M, pile.TotalValue);
			StringAssert.Contains(visit.Desk.PayerOutput.Last(), "changed");
			return;
		}

		var request = visit.Desk.Requests.Single();
		Assert.AreEqual(visit.Patient.Object.Id, request.PatientId);
		Assert.AreEqual(12M, request.AmountPaid);
		Assert.AreEqual(0M, pile.TotalValue);
		Assert.AreEqual(12M, VirtualCashLedger.Balance(visit.Hospital, visit.Desk.Currency.Object));
	}

	[TestMethod]
	[DataRow("same keyword")]
	[DataRow("revision")]
	[DataRow("site")]
	[DataRow("function")]
	[DataRow("tool lost")]
	[DataRow("room")]
	[DataRow("invalid record")]
	[DataRow("unbound legacy request")]
	public void HospitalProsthetic_PaidFittingNeverFallsBackToAConvenientReplacement(string change)
	{
		using var visit = new FittingVisit();
		var request = visit.Book();
		switch (change)
		{
			case "same keyword": visit.Held[0] = visit.CarvedHand(641).Object; break;
			case "revision": Mock.Get(visit.Hand.Object.Prototype).SetupGet(x => x.RevisionNumber).Returns(2); break;
			case "site": visit.Surgery.PatientBody.SetupGet(x => x.SeveredRoots).Returns([]); break;
			case "function": visit.Device.SetupGet(x => x.Functional).Returns(false); break;
			case "tool lost": visit.Surgery.Stock.Clear(); break;
			case "room": request.OperatingTheatreRoomId++; break;
			case "invalid record": request.ProcedureParameters = "hospital-prosthetic-v1:{"; break;
			case "unbound legacy request": request.ProcedureParameters = "carved"; break;
			default: Assert.Fail(change); break;
		}

		var result = visit.Execute(request);
		Assert.IsFalse(result.Success, result.Message);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status);
		Assert.IsEmpty(visit.Actions);
		Assert.IsEmpty(visit.Worn);
		Assert.HasCount(1, visit.Held);
		visit.Hand.Verify(x => x.Delete(), Times.Never);
		visit.Desk.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	[DataRow("failed check")]
	[DataRow("no check")]
	[DataRow("cancel")]
	[DataRow("phase interruption")]
	[DataRow("site concealed")]
	[DataRow("take failed")]
	[DataRow("moved during take")]
	public void HospitalProsthetic_AnUnfinishedFitDoesNotClaimSuccessOrASecondFee(string interruption)
	{
		using var visit = new FittingVisit();
		var request = visit.Book();
		var effect = visit.Start(request);
		var task = visit.Hospital.TaskBoard.ActiveTasks.Single();
		switch (interruption)
		{
			case "failed check":
			case "no check":
				visit.Check.SetReturnsDefault(interruption == "no check"
					? CheckOutcome.NotTested(visit.Procedure.Check)
					: CheckOutcome.SimpleOutcome(visit.Procedure.Check, Outcome.Fail));
				effect.CurrentCount = effect.FireOnCount;
				effect.RemovalEffect();
				StringAssert.Contains(request.OperationalNotes, "not secure");
				break;
			case "cancel":
				Assert.IsTrue(EconomyModule.TryCancelHospitalRequest(visit.Patient.Object, visit.Hospital, request,
					out var message), message);
				Assert.AreEqual(EmploymentTaskStatus.Cancelled, task.Status);
				Assert.IsNull(effect.OnProcedureResolved);
				Assert.IsEmpty(visit.Actions);
				break;
			case "phase interruption":
				visit.Surgery.Stock.Clear();
				effect.Action(visit.Fitter.Object);
				StringAssert.Contains(request.OperationalNotes, "supplies");
				break;
			case "site concealed":
				visit.Surgery.PatientBody.SetupGet(x => x.VisiblySeveredBodyparts).Returns([]);
				effect.Action(visit.Fitter.Object);
				StringAssert.Contains(request.OperationalNotes, "changed during treatment");
				break;
			case "take failed":
				visit.Surgery.DoctorBody.Setup(x => x.Take(visit.Hand.Object));
				effect.CurrentCount = effect.FireOnCount;
				effect.RemovalEffect();
				break;
			case "moved during take":
				visit.Surgery.DoctorBody.Setup(x => x.Take(visit.Hand.Object)).Callback(() =>
				{
					visit.Held.Clear();
					visit.Hand.SetupGet(x => x.ContainedIn).Returns(visit.Surgery.Pack);
				});
				effect.CurrentCount = effect.FireOnCount;
				effect.RemovalEffect();
				break;
			default: Assert.Fail(interruption); break;
		}

		effect.CurrentCount = effect.FireOnCount;
		effect.RemovalEffect();
		Assert.AreEqual(interruption == "cancel" ? HospitalServiceRequestStatus.Cancelled : HospitalServiceRequestStatus.Failed,
			request.Status, request.OperationalNotes);
		Assert.AreEqual(visit.Surgery.Theatre.Object.Id, request.RecoveryRoomId);
		Assert.IsEmpty(visit.Worn);
		if (interruption == "moved during take") Assert.AreSame(visit.Surgery.Pack, visit.Hand.Object.ContainedIn);
		else Assert.AreSame(visit.Hand.Object, visit.Held.Single());
		visit.Hand.Verify(x => x.Delete(), Times.Never);
		Assert.AreEqual(12M, request.DebtCharged);
		visit.Desk.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalProsthetic_ReloadOfPaidRequestStartsOnlyAnUnstartedFitting(bool started)
	{
		using var visit = new FittingVisit();
		var original = visit.Book();
		if (started)
		{
			visit.Start(original);
			visit.Actions.Clear();
		}

		var request = visit.Reload(original);
		Assert.AreEqual(HospitalProstheticPlan.For(original), HospitalProstheticPlan.For(request));
		Assert.AreEqual(12M, request.DebtCharged);
		visit.Fitter.Setup(x => x.TargetHeldItem("carved")).Returns((IGameItem?)null);
		var result = visit.Execute(request);
		Assert.AreEqual(!started, result.Success, result.Message);
		if (started)
		{
			Assert.IsEmpty(visit.Actions);
			Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status);
			StringAssert.Contains(request.OperationalNotes, "interrupted");
		}
		else
		{
			Assert.AreSame(visit.Hand.Object, visit.Actions.Single().AdditionalArguments[0]);
		}

		Assert.IsEmpty(visit.Worn);
		Assert.AreSame(visit.Hand.Object, visit.Held.Single());
		visit.Desk.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalProsthetic_BothTimedPhasesKeepTheSeparateToolAndOriginalDevice(bool alreadyHeld)
	{
		using var visit = new FittingVisit();
		var surgery = visit.Surgery;
		if (alreadyHeld)
		{
			surgery.Stock.Remove(surgery.Instrument);
			visit.Held.Add(surgery.Instrument);
			surgery.DoctorBody.SetupGet(x => x.FunctioningFreeHands).Returns([]);
		}

		var request = visit.Book();
		var effect = visit.Start(request);
		for (var i = 0; i < 2; i++)
		{
			effect.Action(visit.Fitter.Object);
			Assert.AreEqual(HospitalServiceRequestStatus.InProgress, request.Status, request.OperationalNotes);
			Assert.AreSame(visit.Hand.Object, visit.Held[0]);
			Assert.AreSame(surgery.Instrument, visit.Held[1]);
			Assert.IsEmpty(visit.Worn);
			effect.CurrentCount++;
		}

		effect.RemovalEffect();
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status, request.OperationalNotes);
		Assert.AreSame(visit.Hand.Object, visit.Worn.Single().Parent);
		Assert.AreSame(surgery.Instrument, visit.Held.Single());
		Mock.Get(surgery.Instrument).Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalProsthetic_FamilyAndGeneralSurgeryUseTheSamePhysicalBooking(bool general)
	{
		using var visit = new FittingVisit();
		if (general) visit.Desk.Service.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.SurgicalProcedure);
		else visit.Desk.Service.SetupGet(x => x.SurgicalProcedure).Returns((ISurgicalProcedure?)null);
		visit.Device.SetupGet(x => x.Functional).Returns(false);
		visit.Desk.Service.SetupGet(x => x.ProcedureParameters).Returns("carved");
		visit.Desk.Command("hospital request \"Carved hand fitting\" debt");
		Assert.HasCount(1, visit.Desk.Requests, string.Join(" ", visit.Desk.PayerOutput));
		var request = visit.Desk.Requests.Single();
		Assert.IsFalse(HospitalProstheticPlan.For(request)!.Functional);
		var effect = visit.Start(request);
		Assert.AreSame(visit.Procedure, effect.Procedure);
		Assert.AreSame(visit.Hand.Object, effect.AdditionalArguments[0]);
		StringAssert.Contains(string.Join(" ", visit.Desk.PayerOutput), "cosmetic");
	}

	[TestMethod]
	public void HospitalProsthetic_AnActiveOrderReservesTheDeviceAcrossTreatmentRooms()
	{
		using var visit = new FittingVisit();
		var request = visit.Book();
		visit.Desk.Hospital.SetupGet(x => x.OperatingTheatres).Returns([visit.Desk.Ward.Object]);
		visit.Desk.Ward.SetupGet(x => x.GameItems).Returns(visit.Surgery.Stock);
		var availability = HospitalServiceAvailability.Evaluate(visit.Hospital, request.Service,
			visit.Desk.Patient.Object, visit.Desk.Patient.Object, "carved");
		Assert.IsFalse(availability.Available);
		StringAssert.Contains(availability.Reason, "unreserved");
		visit.Desk.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	public void HospitalProsthetic_PhaseEmotesNumberTheAuthoredActionsEvenWhenThePlanExecutesThemOutOfOrder()
	{
		using var visit = new FittingVisit();
		var phase = visit.Procedure.Phases.First();
		phase.InventoryPlanTemplate = new InventoryPlanTemplate(XElement.Parse("""
			<Plan>
				<Action state="retained" tag="102" quantity="1" />
				<Action state="held" tag="101" quantity="1" />
			</Plan>
			"""), visit.Surgery.World.Object);
		phase.PhaseEmote = "@ check|checks $i1 with $i2 for $1.";
		var request = visit.Book();
		var effect = visit.Start(request);
		var messages = visit.CapturePhaseEmotes();
		effect.Action(visit.Fitter.Object);

		Assert.AreEqual(HospitalServiceRequestStatus.InProgress, request.Status, request.OperationalNotes);
		Assert.AreSame(visit.Surgery.Instrument, visit.Held.Last());
		Assert.Contains(visit.Surgery.Pack, visit.Surgery.Stock);
		CollectionAssert.AreEqual(new[] { visit.Surgery.Pack, visit.Surgery.Instrument },
			messages.Single().Targets.OfType<IGameItem>().ToArray());
	}

	[TestMethod]
	public void HospitalProsthetic_SecondPhaseMayPutDownThePreviousToolButNeverTheDevice()
	{
		using var visit = new FittingVisit();
		var surgery = visit.Surgery;
		foreach (var phase in visit.Procedure.Phases)
		{
			phase.PhaseEmote = "@ check|checks the fit for $1 using $i1.";
		}

		visit.Procedure.Phases.Last().InventoryPlanTemplate = new InventoryPlanTemplate(
			XElement.Parse("""<Plan><Action state="held" tag="102" quantity="1" /></Plan>"""), surgery.World.Object);
		var body = surgery.DoctorBody;
		var hand = body.Object.HoldLocs.Single();
		var other = Mock.Of<IGrab>();
		body.SetupGet(x => x.HoldLocs).Returns([hand, other]);
		body.Setup(x => x.CanUseBodypart(other)).Returns(CanUseBodypartResult.CanUse);
		body.SetupGet(x => x.FunctioningFreeHands).Returns(() => visit.Held.Count == 1 ? [other] : []);
		body.Setup(x => x.HeldItemsFor(hand)).Returns([visit.Hand.Object]);
		body.Setup(x => x.HeldItemsFor(other)).Returns(() => visit.Held.Skip(1));
		body.Setup(x => x.HoldOrWieldLocFor(visit.Hand.Object)).Returns(hand);
		body.Setup(x => x.HoldOrWieldLocFor(surgery.Instrument)).Returns(other);
		body.Setup(x => x.CanDrop(surgery.Instrument, 0)).Returns(true);
		body.SetupGet(x => x.DirectItems).Returns(visit.Held);
		body.Setup(x => x.Drop(surgery.Instrument, 0, true, null, false)).Callback(() =>
		{
			visit.Held.Remove(surgery.Instrument);
			surgery.Stock.Add(surgery.Instrument);
		});

		var request = visit.Book();
		var effect = visit.Start(request);
		var messages = visit.CapturePhaseEmotes();
		effect.Action(visit.Fitter.Object);
		effect.CurrentCount++;
		Assert.AreSame(surgery.Instrument, visit.Held.Last());
		Assert.AreSame(surgery.Instrument, messages.Single().Targets.OfType<IGameItem>().Single());
		messages.Clear();
		Assert.IsEmpty(body.Object.FunctioningFreeHands);
		effect.Action(visit.Fitter.Object);
		effect.CurrentCount++;
		Assert.AreEqual(HospitalServiceRequestStatus.InProgress, request.Status, request.OperationalNotes);
		Assert.AreSame(visit.Hand.Object, visit.Held.First());
		Assert.AreSame(surgery.Pack, visit.Held.Last());
		Assert.Contains(surgery.Instrument, surgery.Stock);
		Assert.AreSame(surgery.Pack, messages.Single().Targets.OfType<IGameItem>().Single(),
			"$i1 must name the new tool. Setting down the previous tool is incidental to the phase.");
		effect.RemovalEffect();
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status, request.OperationalNotes);
		Assert.AreSame(visit.Hand.Object, visit.Worn.Single().Parent);
		body.Verify(x => x.Drop(visit.Hand.Object, 0, true, null, false), Times.Never);
	}

	[TestMethod]
	[DataRow("move patient")]
	[DataRow("remove patient")]
	[DataRow("change function")]
	[DataRow("change revision")]
	[DataRow("move device")]
	[DataRow("change during transfer")]
	public void HospitalProsthetic_CompletionHooksCannotFitAChangedOrder(string change)
	{
		using var visit = new FittingVisit();
		var request = visit.Book();
		var effect = visit.Start(request);
		var prog = new Mock<IFutureProg>();
		visit.Procedure.CompletionProg = prog.Object;
		prog.Setup(x => x.Execute(It.IsAny<object[]>())).Callback(() =>
		{
			switch (change)
			{
				case "move patient": visit.Patient.SetupGet(x => x.Location).Returns(visit.Desk.Reception.Object); break;
				case "remove patient": visit.Patient.SetupGet(x => x.State).Returns(CharacterState.Dead); break;
				case "change function": visit.Device.SetupGet(x => x.Functional).Returns(false); break;
				case "change revision": Mock.Get(visit.Hand.Object.Prototype).SetupGet(x => x.RevisionNumber).Returns(4); break;
				case "move device":
					visit.Held.Clear();
					visit.Hand.SetupGet(x => x.ContainedIn).Returns(visit.Surgery.Pack);
					break;
				case "change during transfer":
					visit.Surgery.DoctorBody.Setup(x => x.Take(visit.Hand.Object)).Callback(() =>
					{
						visit.Held.Clear();
						visit.Device.SetupGet(x => x.Functional).Returns(false);
					});
					break;
				default: Assert.Fail(change); break;
			}
		});

		effect.CurrentCount = effect.FireOnCount;
		effect.RemovalEffect();
		prog.Verify(x => x.Execute(It.IsAny<object[]>()), Times.Once);
		Assert.IsEmpty(visit.Worn);
		Assert.IsNull(visit.Device.Object.InstalledBody);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status, request.OperationalNotes);
		if (change == "move device") Assert.AreSame(visit.Surgery.Pack, visit.Hand.Object.ContainedIn);
		else if (change == "change during transfer") visit.Surgery.Theatre.Verify(x => x.Insert(visit.Hand.Object, true), Times.Once);
		else Assert.AreSame(visit.Hand.Object, visit.Held.Single());
		visit.Desk.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalProsthetic_DispatchSelectsTheEmployeeHoldingTheDeviceForBothHandovers(bool escort)
	{
		using var visit = new FittingVisit();
		var alternative = NpcCharacter(7909, "Fitter", [EmploymentWorkerAi(EmploymentAICapability.CanPerformMedicalServices)]);
		alternative.SetupGet(x => x.Gameworld).Returns(visit.Hospital.Gameworld);
		alternative.SetupGet(x => x.Location).Returns(visit.Desk.Reception.Object);
		alternative.SetupGet(x => x.Knowledges).Returns([visit.Surgery.Knowledge]);
		alternative.SetupGet(x => x.Body).Returns(visit.Surgery.DoctorBody.Object);
		alternative.Setup(x => x.TargetHeldItem("carved")).Returns(visit.Hand.Object);
		visit.Hospital.Employment.Hire(alternative.Object,
			Offer(Currency().Object, EmploymentRole.MedicalWorker, EmploymentAuthority.PerformMedicalServices), null);
		visit.Fitter.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		visit.Fitter.Setup(x => x.TargetHeldItem("carved")).Returns((IGameItem?)null);
		visit.Fitter.Setup(x => x.ColocatedWith(visit.Patient.Object)).Returns(false);
		var request = visit.Book();
		Assert.AreEqual(alternative.Object.Id, HospitalProstheticPlan.For(request)!.FitterId);
		if (!escort)
		{
			request.MarkStatus(HospitalServiceRequestStatus.Assigned, "Patient escorted.");
			request.ReturnRoomId = visit.Desk.Reception.Object.Id;
			visit.Patient.SetupGet(x => x.Location).Returns(visit.Surgery.Theatre.Object);
			visit.Fitter.SetupGet(x => x.Location).Returns(visit.Surgery.Theatre.Object);
			alternative.SetupGet(x => x.Location).Returns(visit.Surgery.Theatre.Object);
		}

		IEmploymentActionStep step = escort ? new HospitalPatientPreparationActionStep(visit.Hospital, request)
			: new HospitalServiceActionStep(visit.Hospital, request);
		var task = new EmploymentActiveTask(visit.Hospital, "Fitting", new EmploymentActionPlan([step]), Guid.NewGuid());
		var caps = Caps(EmploymentAICapability.CanPerformMedicalServices);
		var assigned = new EmploymentTaskDispatcher().TryAssignTask(task,
			[Profile(visit.Fitter.Object, 1M, PaymentMethodKind.Cash, caps),
			 Profile(alternative.Object, 1M, PaymentMethodKind.Cash, caps)], visit.Context, out var reason);
		Assert.IsTrue(assigned, reason);
		Assert.AreSame(alternative.Object, task.AssignedEmployee);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalProsthetic_LostDeviceClosesTheOrderWithOneReceiptWithoutTakingItBack(bool escorted)
	{
		using var visit = new FittingVisit();
		var request = visit.Book();
		if (escorted)
		{
			request.MarkStatus(HospitalServiceRequestStatus.Assigned, "Patient escorted.");
			request.ReturnRoomId = visit.Desk.Reception.Object.Id;
			visit.Patient.SetupGet(x => x.Location).Returns(visit.Surgery.Theatre.Object);
			visit.Fitter.SetupGet(x => x.Location).Returns(visit.Surgery.Theatre.Object);
		}

		visit.Held.Clear();
		visit.Hand.SetupGet(x => x.ContainedIn).Returns(visit.Surgery.Pack);
		visit.Desk.PayerOutput.Clear();
		IEmploymentActionStep step = escorted ? new HospitalServiceActionStep(visit.Hospital, request)
			: new HospitalPatientPreparationActionStep(visit.Hospital, request);
		Assert.IsTrue(step.CanExecute(visit.Context, visit.Fitter.Object, out var reason), reason);
		var result = step.Execute(visit.Context, visit.Fitter.Object);
		Assert.IsFalse(result.Success);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status, request.OperationalNotes);
		Assert.AreEqual(escorted ? visit.Surgery.Theatre.Object.Id : (long?)null, request.RecoveryRoomId);
		var receipt = string.Join(" ", visit.Desk.PayerOutput);
		StringAssert.Contains(receipt, "original prosthetic");
		StringAssert.Contains(receipt, "12");
		Assert.AreSame(visit.Surgery.Pack, visit.Hand.Object.ContainedIn);
		Assert.IsEmpty(visit.Actions);
		Assert.IsEmpty(visit.Worn);
		visit.Desk.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
	}
}
