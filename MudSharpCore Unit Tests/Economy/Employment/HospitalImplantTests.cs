#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Health.Surgery;
using MudSharp.NPC;
using MudSharp.RPG.Checks;
using Menu = MudSharp.Commands.Modules.EconomyModule.ImplantMenu;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class ImplantVisit : IDisposable
	{
		public HospitalConsentFixture Desk { get; }
		public SurgicalVisit Surgery { get; } = new(tools: false);
		public Mock<ICharacter> Patient => Desk.Requester;
		public Mock<INPC> Doctor { get; }
		public List<IImplant> Installed { get; } = [];
		public List<IGameItem> Held { get; } = [];
		public List<IGameItem> Created { get; } = [];
		public Action<Mock<IGameItem>>? OnCreate { get; set; }
		public List<SurgicalProcedureEffect> Actions { get; } = [];
		public List<IHospitalService> Services { get; } = [];
		public Mock<IGameItemProto> Plant { get; }
		public Mock<IGameItemProto> Hub { get; }
		public Mock<IGameItemProto> Radio { get; }
		public Menu? Draft { get; private set; }

		public ImplantVisit(bool useCurrentDatabase = false)
		{
			Desk = new HospitalConsentFixture(useCurrentDatabase);
			var world = Mock.Get(Desk.Hospital.Object.Gameworld);
			var body = Surgery.PatientBody;
			var drug = new Mock<IDrug>();
			drug.SetupGet(x => x.Id).Returns(35L);
			drug.SetupGet(x => x.DrugTypes).Returns([DrugType.Anesthesia]);
			drug.SetupGet(x => x.DrugVectors).Returns(DrugVector.Injected);
			drug.Setup(x => x.IntensityForType(DrugType.Anesthesia)).Returns(1.0);
			world.SetupGet(x => x.Drugs).Returns(new All<IDrug> { drug.Object });
			world.SetupGet(x => x.UnitManager).Returns(Mock.Of<IUnitManager>(x => x.BaseWeightToKilograms == 0.001));
			Patient.SetupGet(x => x.Body).Returns(body.Object);
			Patient.SetupGet(x => x.Account).Returns(Mock.Of<MudSharp.Accounts.IAccount>(x => x.LineFormatLength == 100));
			Patient.SetupGet(x => x.LineFormatLength).Returns(100);
			Patient.SetupGet(x => x.InnerLineFormatLength).Returns(98);
			body.SetupGet(x => x.Weight).Returns(80000.0);
			body.SetupGet(x => x.Implants).Returns(Installed);
			body.SetupGet(x => x.Actor).Returns(Patient.Object);
			body.SetupGet(x => x.Gameworld).Returns(world.Object);
			Mock.Get(Surgery.Site).SetupGet(x => x.ImplantSpace).Returns(6.0);
			Mock.Get(Surgery.Site).SetupGet(x => x.OrganInfo).Returns([]);
			Desk.Hospital.SetupGet(x => x.OperatingTheatres).Returns([Surgery.Theatre.Object]);
			Desk.Hospital.SetupGet(x => x.Locations).Returns([Desk.Reception.Object, Surgery.Theatre.Object]);
			Desk.Hospital.SetupGet(x => x.Services).Returns(Services);
			Desk.Hospital.SetupGet(x => x.ActiveServices).Returns(() => Services.Where(x => x.IsActive));
			Desk.Hospital.SetupGet(x => x.ServiceRequests).Returns(Desk.Requests);
			Desk.Hospital.Setup(x => x.DebtAccountFor(Patient.Object, It.IsAny<bool>())).Returns(Desk.Account.Object);
			Patient.Setup(x => x.AddEffect(It.IsAny<Menu>())).Callback<IEffect>(e => Draft = (Menu)e);
			Patient.Setup(x => x.RemoveEffect(It.IsAny<Menu>(), false)).Callback(() => Draft = null);
			Patient.Setup(x => x.EffectsOfType<Menu>()).Returns(() => Draft is null ? [] : [Draft]);
			Patient.Setup(x => x.EffectsOfType<ISurgeryFinalisationRequiredEffect>()).Returns(Surgery.OpenSites);
			Patient.Setup(x => x.EffectsOfType<SurgeryFinalisationRequired>()).Returns(Surgery.OpenSites);
			Patient.Setup(x => x.CombinedEffectsOfType<SurgeryFinalisationRequired>()).Returns(Surgery.OpenSites);
			Patient.Setup(x => x.AddEffect(It.IsAny<SurgeryFinalisationRequired>(), It.IsAny<TimeSpan>()))
				.Callback<IEffect, TimeSpan>((effect, _) => Surgery.OpenSites.Add((SurgeryFinalisationRequired)effect));
			Doctor = Mock.Get((INPC)Desk.Hospital.Object.EmploymentContracts.Single().Employee);
			Doctor.SetupGet(x => x.Body).Returns(Surgery.DoctorBody.Object);
			Doctor.SetupGet(x => x.Gameworld).Returns(world.Object);
			Doctor.SetupGet(x => x.Knowledges).Returns([Surgery.Knowledge]);
			Doctor.Setup(x => x.ColocatedWith(Patient.Object)).Returns(true);
			Doctor.Setup(x => x.CombinedEffectsOfType<SurgicalProcedureEffect>()).Returns(Actions);
			Doctor.Setup(x => x.AddEffect(It.IsAny<SurgicalProcedureEffect>(), It.IsAny<TimeSpan>()))
				.Callback<IEffect, TimeSpan>((effect, _) => Actions.Add((SurgicalProcedureEffect)effect));
			world.Setup(x => x.TryGetCharacter(Doctor.Object.Id, true)).Returns(Doctor.Object);
			Surgery.DoctorBody.SetupGet(x => x.FunctioningFreeHands).Returns([Mock.Of<IGrab>()]);
			Surgery.DoctorBody.SetupGet(x => x.HeldItems).Returns(Held);
			Surgery.DoctorBody.Setup(x => x.Get(It.IsAny<IGameItem>(), 0, null, true, ItemCanGetIgnore.IgnoreWeight))
				.Callback<IGameItem, int, MudSharp.PerceptionEngine.IEmote?, bool, ItemCanGetIgnore>(
					(item, _, _, _, _) => Held.Add(item));
			Surgery.DoctorBody.Setup(x => x.Get(It.IsAny<IGameItem>(), 0, null, false, ItemCanGetIgnore.None))
				.Callback<IGameItem, int, MudSharp.PerceptionEngine.IEmote?, bool, ItemCanGetIgnore>(
					(item, _, _, _, _) => Held.Add(item));
			Surgery.DoctorBody.Setup(x => x.CanDrop(It.IsAny<IGameItem>(), 0)).Returns(true);
			Surgery.DoctorBody.Setup(x => x.Drop(It.IsAny<IGameItem>(), 0, true, null, true))
				.Callback<IGameItem, int, bool, MudSharp.PerceptionEngine.IEmote?, bool>((item, _, _, _, _) =>
				{
					if (Held.Remove(item)) Surgery.Stock.Add(item);
				});
			Surgery.DoctorBody.Setup(x => x.Take(It.IsAny<IGameItem>())).Callback<IGameItem>(item => Held.Remove(item));
			body.Setup(x => x.InstallImplant(It.IsAny<IImplant>())).Callback<IImplant>(implant =>
			{
				Installed.Add(implant);
				Mock.Get(implant).SetupGet(x => x.InstalledBody).Returns(body.Object);
			});
			body.Setup(x => x.RemoveImplant(It.IsAny<IImplant>())).Callback<IImplant>(implant =>
			{
				Installed.Remove(implant);
				Mock.Get(implant).SetupGet(x => x.InstalledBody).Returns((IBody)null!);
			});

			MudSharp.Models.SurgicalProcedure Model(int id, string name)
			{
				var model = new MudSharp.Models.SurgicalProcedure
				{
					Id = id, Name = name, ProcedureName = name,
					KnowledgeRequiredId = Surgery.Knowledge.Id, TargetBodyTypeId = body.Object.Prototype.Id,
					ProcedureBeginEmote = "@ begin|begins treating $1.", ProcedureGerund = "treating",
					Definition = """<Definition><Parts forbidden="true" /></Definition>"""
				};
				model.SurgicalProcedurePhases.Add(new MudSharp.Models.SurgicalProcedurePhase
				{
					PhaseNumber = 1, PhaseEmote = "@ finish|finishes treating $1.", BaseLengthInSeconds = 5
				});
				return model;
			}

			var install = new InstallImplantProcedure(Model(21, "Insert implant"), Surgery.World.Object);
			var power = new ConfigureImplantPowerProcedure(Model(22, "Connect power"), Surgery.World.Object);
			var link = new ConfigureImplantInterfaceProcedure(Model(23, "Link interface"), Surgery.World.Object);
			var remove = new RemoveImplantProcedure(Model(24, "Extract implant"), Surgery.World.Object);
			world.SetupGet(x => x.SurgicalProcedures).Returns(new All<ISurgicalProcedure> { install, power, link, remove });

			Mock<IHospitalService> Add(string name, decimal price, HospitalServiceType kind,
				ISurgicalProcedure procedure, IGameItemProto? prototype = null)
			{
				var service = new Mock<IHospitalService>();
				var id = Services.Count + 1;
				service.SetupGet(x => x.Id).Returns(id);
				service.SetupGet(x => x.SortOrder).Returns(id);
				service.SetupGet(x => x.Name).Returns(name);
				service.SetupGet(x => x.Price).Returns(price);
				service.SetupGet(x => x.IsActive).Returns(true);
				service.SetupGet(x => x.AllowDebt).Returns(true);
				service.SetupGet(x => x.PreferOperatingTheatre).Returns(true);
				service.SetupGet(x => x.Hospital).Returns(Desk.Hospital.Object);
				service.SetupGet(x => x.ServiceType).Returns(kind);
				service.SetupGet(x => x.SurgicalProcedure).Returns(procedure);
				service.SetupGet(x => x.ImplantItemPrototype).Returns(prototype);
				service.SetupGet(x => x.AnesthesiaDrug).Returns(drug.Object);
				service.SetupGet(x => x.AnesthesiaIntensity).Returns(1.25);
				service.SetupGet(x => x.RequiredEquipment).Returns([]);
				Services.Add(service.Object);
				return service;
			}

			Plant = Prototype(31, "generator", plant: true);
			Hub = Prototype(32, "hub", hub: true);
			Radio = Prototype(33, "radio");
			Add("Plant", 10M, HospitalServiceType.InstallImplant, install, Plant.Object);
			Add("Hub", 11M, HospitalServiceType.InstallImplant, install, Hub.Object);
			Add("Radio", 12M, HospitalServiceType.InstallImplant, install, Radio.Object);
			Add("Power", 2M, HospitalServiceType.ConfigureImplantPower, power);
			Add("Link", 3M, HospitalServiceType.ConfigureImplantInterface, link);
			Add("Removal", 4M, HospitalServiceType.RemoveImplant, remove);
			var bundle = Add("Complete radio", 16M, HospitalServiceType.ImplantProcedure, install, Radio.Object);
			bundle.SetupGet(x => x.ImplantPowerProcedure).Returns(power);
			bundle.SetupGet(x => x.ImplantInterfaceProcedure).Returns(link);
		}

		private Mock<IGameItemProto> Prototype(long id, string name, bool plant = false, bool hub = false)
		{
			var proto = new Mock<IGameItemProto>();
			var component = new Mock<IImplantPrototype>();
			var placement = component.As<IImplantPlacement>();
			placement.SetupGet(x => x.TargetBody).Returns(Surgery.PatientBody.Object.Prototype);
			placement.SetupGet(x => x.TargetBodypart).Returns(Surgery.Site);
			placement.SetupGet(x => x.ImplantSpaceOccupied).Returns(1.0);
			if (plant) component.As<IImplantPowerPlantPrototype>();
			if (hub) component.As<IImplantNeuralLinkPrototype>();
			var components = new List<IGameItemComponentProto> { component.Object, Mock.Of<IHoldablePrototype>() };
			if (!plant && !hub) components.Add(Mock.Of<IImplantPowerSupplyPrototype>());
			proto.SetupGet(x => x.Components).Returns(components);
			proto.SetupGet(x => x.Id).Returns(id);
			proto.SetupGet(x => x.Name).Returns(name);
			proto.SetupGet(x => x.RevisionNumber).Returns(1);
			proto.SetupGet(x => x.Status).Returns(RevisionStatus.Current);
			proto.Setup(x => x.CreateNew(It.IsAny<ICharacter>())).Returns(() =>
			{
				var item = Item(1000 + Created.Count, name);
				item.SetupGet(x => x.Prototype).Returns(proto.Object);
				item.SetupGet(x => x.InInventoryOf).Returns(() => Held.Contains(item.Object) ? Doctor.Object.Body : null!);
				item.SetupGet(x => x.Location).Returns(() => Surgery.Stock.Contains(item.Object) ? Surgery.Theatre.Object : null!);
			item.SetupProperty(x => x.ContainedIn);
			item.Setup(x => x.Get(null!)).Returns(() =>
			{
				Surgery.Stock.Remove(item.Object);
				return item.Object;
			});
				item.Setup(x => x.Equals(It.IsAny<IGameItem>())).Returns((IGameItem other) => ReferenceEquals(other, item.Object));
				item.SetupGet(x => x.Gameworld).Returns(Patient.Object.Gameworld);
				var implant = new Mock<IImplant>();
				implant.SetupGet(x => x.Parent).Returns(item.Object);
				implant.SetupGet(x => x.TargetBody).Returns(Surgery.PatientBody.Object.Prototype);
				implant.SetupProperty(x => x.TargetBodypart, placement.Object.TargetBodypart!);
				implant.SetupGet(x => x.ImplantSpaceOccupied).Returns(1.0);
				if (plant) implant.As<IImplantPowerPlant>();
				if (hub) implant.As<IImplantNeuralLink>();
				item.Setup(x => x.GetItemType<IImplant>()).Returns(implant.Object);
				item.Setup(x => x.GetItemType<IImplantPowerPlant>()).Returns((IImplantPowerPlant)null!);
				item.Setup(x => x.GetItemType<IImplantNeuralLink>()).Returns((IImplantNeuralLink)null!);
				if (plant)
				{
					var source = implant.As<IImplantPowerPlant>();
					item.Setup(x => x.GetItemType<IImplantPowerPlant>()).Returns(source.Object);
				}
				else if (hub)
				{
					var bus = implant.As<IImplantNeuralLink>();
					var links = new List<IImplant>();
				bus.SetupGet(x => x.LinkedImplants).Returns(links);
					bus.Setup(x => x.IsLinkedTo(It.IsAny<IImplant>())).Returns((IImplant x) => links.Contains(x));
					bus.Setup(x => x.AddLink(It.IsAny<IImplant>())).Callback<IImplant>(links.Add);
					bus.Setup(x => x.RemoveLink(It.IsAny<IImplant>())).Callback<IImplant>(x => links.Remove(x));
					item.Setup(x => x.GetItemType<IImplantNeuralLink>()).Returns(bus.Object);
				}
				else
				{
					var supply = new Mock<IImplantPowerSupply>();
					supply.SetupProperty(x => x.PowerPlant);
					item.Setup(x => x.GetItemType<IImplantPowerSupply>()).Returns(supply.Object);
				}

				OnCreate?.Invoke(item);
				Created.Add(item.Object);
				return item.Object;
			});
			return proto;
		}

		public string Input(string command)
		{
			Desk.PayerOutput.Clear();
			Desk.Command($"hospital i {command}".TrimEnd());
			return string.Join("\n", Desk.PayerOutput);
		}

		public void Choose(params string[] inputs)
		{
			foreach (var input in inputs) Input(input);
		}

		public EmploymentTaskContext? Context { get; private set; }

		public IHospitalServiceRequest Start(bool expectSuccess = true)
		{
			var request = Desk.Requests.Single();
			var task = (EmploymentActiveTask)Desk.Hospital.Object.TaskBoard.ActiveTasks.Single();
			var index = task.ActionPlan.Steps.Count - 1;
			Context = new EmploymentTaskContext(Desk.Hospital.Object);
			Context.HydrateTaskState(task, index);
			Doctor.SetupGet(x => x.Location).Returns(Surgery.Theatre.Object);
			Patient.SetupGet(x => x.Location).Returns(Surgery.Theatre.Object);
			Patient.SetupGet(x => x.IsHelpless).Returns(true);
			var result = HospitalMedicalServiceRunner.ExecuteServiceRequest(Context, Doctor.Object,
				Desk.Hospital.Object, request);
			Assert.AreEqual(expectSuccess, result.Success, result.Message);
			if (!expectSuccess) return request;
			Assert.IsFalse(result.Completed);
			task.MarkStep(index, EmploymentActionStepStatus.InProgress, result.OperationalState);
			Context.HydrateTaskState(task, index);
			return request;
		}

		public void Finish()
		{
			var effect = Actions.Single();
			Actions.Clear();
			Assert.IsNull(effect.HospitalPhaseFailure!());
			var check = CheckOutcome.SimpleOutcome(effect.Procedure.Check, Outcome.Pass);
			effect.Procedure.CompleteProcedure(Doctor.Object, Patient.Object, check, effect.AdditionalArguments);
			effect.OnProcedureResolved!(effect, true, check);
		}

		public HospitalServiceRequest Reload(IHospitalServiceRequest request)
		{
			var row = new MudSharp.Models.HospitalServiceRequest
			{
				Id = request.Id, HospitalId = request.Hospital.Id, HospitalServiceId = request.Service.Id,
				PatientId = request.PatientId, RequesterId = request.RequesterId, Status = (int)request.Status,
				PaymentMethod = (int)request.PaymentMethod, Price = request.Price, DebtCharged = request.DebtCharged,
				EmploymentTaskId = request.EmploymentTaskId?.ToString("D"), AssignedEmployeeId = request.AssignedEmployeeId,
				OperatingTheatreRoomId = request.OperatingTheatreRoomId, ProcedureParameters = request.ProcedureParameters,
				OperationalNotes = request.OperationalNotes
			};
			return new HospitalServiceRequest(row, Desk.Hospital.Object);
		}

		public void Dispose() => Desk.Dispose();
	}

	[TestMethod]
	public void HospitalImplants_MenuReviewsRepeatedModelsAndOneCombinedDebitWithoutCreatingItems()
	{
		using var visit = new ImplantVisit();
		StringAssert.Contains(visit.Input(""), "Implant planner");
		visit.Choose("1", "1", "2", "1", "3", "1", "3", "1", "4", "2");
		var menu = visit.Draft!;
		Assert.HasCount(5, menu.Queue);
		Assert.AreEqual(4, menu.Queue.Last().Device.Source);
		Assert.AreEqual(1, menu.Queue.Last().Other!.Source);
		var quote = visit.Input("checkout debt");
		StringAssert.Contains(quote, "Review implant surgery");
		StringAssert.Contains(quote, "47");
		StringAssert.Contains(quote, "line 4");
		visit.Desk.AssertNoBooking();
		var receipt = visit.Input("confirm");
		Assert.HasCount(1, visit.Desk.Requests, receipt);
		var request = visit.Desk.Requests.Single();
		Assert.AreEqual(47M, request.Price);
		Assert.AreEqual(47M, request.DebtCharged);
		Assert.AreEqual(0M, request.AmountPaid);
		Assert.AreEqual(visit.Desk.Hospital.Object.TaskBoard.ActiveTasks.Single().Id, request.EmploymentTaskId);
		Assert.AreEqual(visit.Surgery.Theatre.Object.Id, request.OperatingTheatreRoomId);
		Assert.IsEmpty(visit.Created);
		Assert.IsNull(visit.Draft);
		visit.Input("confirm");
		visit.Desk.Account.Verify(x => x.Charge(47M, It.IsAny<string>()), Times.Once);
		StringAssert.Contains(visit.Input("status"), "line 4");
	}

	[TestMethod]
	public void HospitalImplants_BundledConnectionsAreChosenExplicitlyAndIncludedExactlyOnce()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "2", "1", "7", "1");
		Assert.HasCount(3, visit.Draft!.Queue);
		StringAssert.Contains(visit.Input("checkout debt"), "Finish selecting");
		visit.Desk.AssertNoBooking();
		visit.Choose("1", "1");
		var quote = visit.Input("checkout debt");
		StringAssert.Contains(quote, "Review implant surgery");
		Assert.HasCount(5, visit.Draft.Queue);
		Assert.IsTrue(visit.Draft.Queue.Skip(3).All(x => x.Offer.Included && x.Offer.Price == 0M));
		Assert.AreEqual(1, visit.Draft.Queue[3].Other!.Source);
		Assert.AreEqual(2, visit.Draft.Queue[4].Other!.Source);
		Assert.AreEqual(37M, visit.Draft.Quote!.Value.Service.Price);
		visit.Choose("back", "undo", "confirm");
		Assert.HasCount(2, visit.Draft.Queue);
		visit.Desk.AssertNoBooking();
		visit.Choose("clear", "quit");
		Assert.IsNull(visit.Draft);
		Assert.IsEmpty(visit.Created);
	}

	[TestMethod]
	[DataRow("price")]
	[DataRow("revision")]
	[DataRow("inactive")]
	[DataRow("debt")]
	[DataRow("capacity")]
	[DataRow("surgical staff")]
	[DataRow("anaesthesia")]
	[DataRow("equipment")]
	public void HospitalImplants_ChangedLaterLineOrUnavailableResourcesRefuseWholeQuote(string fault)
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "2", "1", "3", "1", "checkout debt");
		Assert.IsNotNull(visit.Draft!.Quote);
		var later = Mock.Get(visit.Services[2]);
		switch (fault)
		{
			case "price": later.SetupGet(x => x.Price).Returns(13M); break;
			case "revision": visit.Radio.SetupGet(x => x.RevisionNumber).Returns(2); break;
			case "inactive": later.SetupGet(x => x.IsActive).Returns(false); break;
			case "debt": later.SetupGet(x => x.AllowDebt).Returns(false); break;
			case "capacity": Mock.Get(visit.Surgery.Site).SetupGet(x => x.ImplantSpace).Returns(2.5); break;
			case "surgical staff": visit.Doctor.SetupGet(x => x.Knowledges).Returns([]); break;
			case "anaesthesia": later.SetupGet(x => x.AnesthesiaIntensity).Returns(1.5); break;
			case "equipment": later.SetupGet(x => x.RequiredEquipment)
				.Returns([new HospitalServiceEquipmentRequirement(1, EmploymentItemSelector.ForItemId(3000))]); break;
		}

		visit.Input("confirm");
		visit.Desk.AssertNoBooking();
		Assert.IsEmpty(visit.Created);
		Assert.IsNull(visit.Draft.Quote);
	}

	[TestMethod]
	public void HospitalImplants_PreviewReservesSpaceIncludingOrgansAndRejectsClosedOrMissingPairs()
	{
		using var visit = new ImplantVisit();
		var organ = Mock.Of<IOrganProto>(x => x.ImplantSpaceOccupied == 4.5);
		visit.Surgery.PatientBody.SetupGet(x => x.Organs).Returns([organ]);
		Mock.Get(visit.Surgery.Site).SetupGet(x => x.OrganInfo)
			.Returns(new Dictionary<IOrganProto, BodypartInternalInfo> { [organ] = new(1.0, true, "") });
		visit.Choose("", "4");
		Assert.IsEmpty(visit.Draft!.Choices);
		visit.Choose("back", "1", "1");
		StringAssert.Contains(visit.Input("3"), "enough free implant space");
		Assert.HasCount(1, visit.Draft.Queue);
		Assert.IsEmpty(visit.Created);
		visit.Desk.AssertNoBooking();
	}

	[TestMethod]
	public void HospitalImplants_NativeQueueUsesOnlyChosenModelsAndWiresEachEndpointExactlyOnce()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "1", "1", "2", "1", "3", "1", "3", "1", "4", "4", "5", "4", "checkout debt");
		var draft = visit.Draft!;
		Assert.IsNotNull(draft.Quote, string.Join("\n", visit.Desk.PayerOutput));
		var expected = draft.Queue.ToArray();
		Assert.AreEqual(5, expected[5].Device.Source);
		Assert.AreEqual(2, expected[5].Other!.Source);
		Assert.AreEqual(5, expected[6].Device.Source);
		Assert.AreEqual(3, expected[6].Other!.Source);
		visit.Input("confirm");
		var request = visit.Start();
		var plan = HospitalImplantPlan.For(request)!;
		for (var i = 0; i < expected.Length; i++)
		{
			Assert.AreEqual(HospitalServiceRequestStatus.InProgress, request.Status, request.OperationalNotes);
			Assert.AreEqual(i + 1, plan.Started);
			Assert.AreEqual(i, plan.Completed);
			Assert.HasCount(Math.Min(5, i + 1), visit.Created);
			Assert.HasCount(1, visit.Actions);
			var current = visit.Actions.Single();
			Assert.AreEqual(expected[i].Offer.Kind, current.Procedure.Procedure);
			Assert.AreSame(visit.Created[expected[i].Device.Source - 1], current.AdditionalArguments[0]);
			if (expected[i].Other is { } other) Assert.AreSame(visit.Created[other.Source - 1], current.AdditionalArguments[2]);
			visit.Finish();
		}

		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status, request.OperationalNotes);
		Assert.AreEqual(7, plan.Completed);
		Assert.HasCount(5, visit.Installed);
		foreach (var item in visit.Created)
		{
			Mock.Get(item).Verify(x => x.HandleEvent(EventType.ItemFinishedLoading, item), Times.Once);
			Mock.Get(item).Verify(x => x.Login(), Times.Once);
		}
		Assert.HasCount(1, visit.Surgery.OpenSites, "A single site should need one closure.");
		Assert.IsEmpty(visit.Actions);
		Assert.IsEmpty(visit.Held);
		Assert.AreSame(visit.Installed[1], visit.Created[4].GetItemType<IImplantPowerSupply>()!.PowerPlant);
		Assert.IsNull(visit.Created[3].GetItemType<IImplantPowerSupply>()!.PowerPlant);
		var bus = visit.Created[2].GetItemType<IImplantNeuralLink>()!;
		Assert.IsTrue(bus.IsLinkedTo(visit.Installed[4]));
		Assert.IsFalse(bus.IsLinkedTo(visit.Installed[3]));
		visit.Desk.Account.Verify(x => x.Charge(60M, It.IsAny<string>()), Times.Once);
		var read = HospitalImplantPlan.Read(request.ProcedureParameters, request.Hospital.Id, request.PatientId,
			request.Service.Id, request.Price)!;
		Assert.AreEqual(7, read.Completed);
		CollectionAssert.AreEqual(expected, read.Steps);
		Assert.AreEqual(visit.Created[4].Id, read.Supplied[5]);
	}

	[TestMethod]
	public void HospitalImplants_SameModelAtTwoSitesKeepsTheSelectedDeviceAndBothConnectionSites()
	{
		using var visit = new ImplantVisit();
		var chest = visit.Surgery.Site;
		var abdomen = visit.Surgery.Other;
		Mock.Get(chest).SetupGet(x => x.ImplantSpace).Returns(3.0);
		Mock.Get(abdomen).SetupGet(x => x.ImplantSpace).Returns(1.0);
		Mock.Get(abdomen).SetupGet(x => x.OrganInfo).Returns([]);
		Mock.Get(visit.Surgery.Limb).SetupGet(x => x.OrganInfo).Returns([]);
		Mock.Get(visit.Radio.Object.Components.OfType<IImplantPlacement>().Single())
			.SetupGet(x => x.TargetBodypart).Returns((IBodypart?)null);

		// The third chest installation leaves room for a second radio only in the abdomen.
		visit.Choose("", "1", "1", "2", "1", "3");
		var menu = visit.Draft!;
		CollectionAssert.AreEqual(new[] { abdomen.Id, chest.Id }, menu.Choices.Select(x => x.Device.SiteId).ToArray());
		visit.Choose("2", "3");
		Assert.AreEqual(abdomen.Id, menu.Choices.Single().Device.SiteId);
		visit.Choose("1", "4", "2", "5", "3", "checkout debt");
		Assert.IsNotNull(menu.Quote, string.Join(" ", visit.Desk.PayerOutput));
		Assert.IsTrue(menu.Queue.Skip(4).All(x => x.Device.Source == 4 && x.Other!.SiteId == chest.Id));
		visit.Input("confirm");

		var request = visit.Start();
		for (var i = 0; i < 4; i++) visit.Finish();
		foreach (var partner in new[] { visit.Created[0], visit.Created[1] })
		{
			var args = visit.Actions.Single().AdditionalArguments;
			Assert.AreSame(visit.Created[3], args[0]);
			Assert.AreSame(abdomen, args[1]);
			Assert.AreSame(partner, args[2]);
			Assert.AreSame(chest, args[3]);
			visit.Finish();
		}

		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status, request.OperationalNotes);
		var plan = HospitalImplantPlan.For(visit.Reload(request))!;
		Assert.AreEqual(6, plan.Completed);
		Assert.AreEqual(visit.Created[3].Id, plan.Supplied[4]);
		Assert.AreSame(visit.Installed[0], visit.Created[3].GetItemType<IImplantPowerSupply>()!.PowerPlant);
		Assert.IsNull(visit.Created[2].GetItemType<IImplantPowerSupply>()!.PowerPlant);
		var hub = visit.Created[1].GetItemType<IImplantNeuralLink>()!;
		Assert.IsTrue(hub.IsLinkedTo(visit.Installed[3]));
		Assert.IsFalse(hub.IsLinkedTo(visit.Installed[2]));
		CollectionAssert.AreEquivalent(new[] { chest, abdomen }, visit.Surgery.OpenSites.Select(x => x.Bodypart).ToArray());
		visit.Desk.Account.Verify(x => x.Charge(50M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	[DataRow("abort")]
	[DataRow("missing")]
	[DataRow("restart")]
	[DataRow("moved")]
	public void HospitalImplants_StoppedSecondInstallNeverIssuesTheThirdOrReplaysTheFirst(string fault)
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "2", "1", "3", "1", "checkout debt", "confirm");
		var request = visit.Start();
		visit.Finish();
		Assert.HasCount(1, visit.Installed);
		Assert.HasCount(2, visit.Created);
		var second = visit.Actions.Single();
		var pending = visit.Created[1];
		switch (fault)
		{
			case "abort":
				visit.Actions.Clear();
				second.OnProcedureResolved!(second, false, CheckOutcome.NotTested(second.Procedure.Check));
				break;
			case "missing":
				visit.Actions.Clear();
				second.OnProcedureResolved!(second, true, CheckOutcome.NotTested(second.Procedure.Check));
				break;
			case "moved":
				visit.Held.Clear();
				Assert.IsNotNull(second.HospitalPhaseFailure!());
				second.AbortPhase("Implant moved", null);
				break;
			case "restart":
				visit.Actions.Clear();
				request = visit.Reload(request);
				var result = HospitalMedicalServiceRunner.ExecuteServiceRequest(visit.Context!, visit.Doctor.Object,
					visit.Desk.Hospital.Object, request);
				Assert.IsFalse(result.Success);
				break;
		}

		Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status, request.OperationalNotes);
		Assert.AreEqual(1, HospitalImplantPlan.For(request)!.Completed);
		Assert.HasCount(2, visit.Created);
		Assert.AreSame(visit.Created[0], visit.Installed.Single().Parent);
		Mock.Get(visit.Created[0]).Verify(x => x.Delete(), Times.Never);
		Mock.Get(pending).Verify(x => x.Delete(), fault == "moved" ? Times.Never() : Times.Once());
		visit.Desk.Account.Verify(x => x.Charge(33M, It.IsAny<string>()), Times.Once);
		Assert.AreEqual(33M, request.DebtCharged);
		StringAssert.Contains(request.OperationalNotes, "Completed 1 of 3");
	}

	[TestMethod]
	public void HospitalImplants_BookedPlanCannotBeInjectedIntoARegularRequestOrReboundOnReload()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "2", "1", "checkout debt", "confirm");
		var request = visit.Desk.Requests.Single();
		var parameters = request.ProcedureParameters;
		var plan = HospitalImplantPlan.For(request)!;
		var availability = HospitalServiceAvailability.Evaluate(request.Hospital, visit.Services[0],
			visit.Patient.Object, visit.Patient.Object, parameters);
		Assert.IsFalse(availability.Available);
		Assert.IsNull(HospitalImplantPlan.Read(parameters, request.Hospital.Id, 999, request.Service.Id, 21M));
		Assert.IsNull(HospitalImplantPlan.Read(parameters, request.Hospital.Id, request.PatientId, request.Service.Id, 10M));
		Assert.IsNull(HospitalImplantPlan.Read(parameters, request.Hospital.Id, request.PatientId, 3, 21M));
		plan.Completed = 2;
		Assert.IsNull(HospitalImplantPlan.Read(plan.Save(), request.Hospital.Id, request.PatientId, 1, 21M));
		plan.Started = 2;
		Assert.IsNull(HospitalImplantPlan.Read(plan.Save(), request.Hospital.Id, request.PatientId, 1, 21M));
	}

	[TestMethod]
	public void HospitalImplants_SingleServiceConsentNamesTheSiteAndBindsTheSamePhysicalSelection()
	{
		using var visit = new ImplantVisit();
		var service = visit.Services[2];
		visit.Desk.Hospital.Setup(x => x.ServiceByIdOrName("Radio")).Returns(service);
		visit.Desk.Patient.SetupGet(x => x.Body).Returns(visit.Surgery.PatientBody.Object);
		visit.Desk.Command("hospital request Radio target chest for patient debt");
		Assert.HasCount(1, visit.Desk.Offers, string.Join("\n", visit.Desk.PayerOutput));
		var proposal = visit.Desk.Offers.Single().Proposal;
		StringAssert.Contains(proposal.Describe(visit.Desk.Patient.Object).StripANSIColour(), "chest");
		visit.Desk.AssertNoBooking();
		proposal.Accept();
		Assert.HasCount(1, visit.Desk.Requests, string.Join("\n", visit.Desk.PayerOutput));
		var request = visit.Desk.Requests.Single();
		var plan = HospitalImplantPlan.For(request)!;
		Assert.AreEqual(visit.Surgery.Site.Id, plan.Steps.Single().Device.SiteId);
		Assert.AreEqual(visit.Radio.Object.Id, plan.Steps.Single().Device.PrototypeId);
		visit.Desk.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
		Assert.IsEmpty(visit.Created);
	}

	[TestMethod]
	public void HospitalImplants_AmbiguousSingleRequestDoesNotChooseTheFirstPlant()
	{
		using var visit = new ImplantVisit();
		var body = visit.Surgery.PatientBody.Object;
		body.InstallImplant(visit.Plant.Object.CreateNew().GetItemType<IImplant>()!);
		body.InstallImplant(visit.Plant.Object.CreateNew().GetItemType<IImplant>()!);
		body.InstallImplant(visit.Hub.Object.CreateNew().GetItemType<IImplant>()!);
		visit.Desk.Hospital.Setup(x => x.ServiceByIdOrName("Bundle")).Returns(visit.Services[6]);
		visit.Desk.Command("hospital request Bundle target chest debt");
		visit.Desk.AssertNoBooking();
		StringAssert.Contains(visit.Desk.PayerOutput.Last(), "More than one implant selection");
		visit.Choose("", "7", "1", "2", "1", "checkout debt", "confirm");
		var request = visit.Start();
		visit.Finish();
		visit.Finish();
		visit.Finish();
		Assert.AreSame(visit.Installed[1], visit.Created.Last().GetItemType<IImplantPowerSupply>()!.PowerPlant);
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status);
		Assert.AreEqual(16M, request.DebtCharged);
	}

	[TestMethod]
	public void HospitalImplants_RemovalCanFreeSpaceButCannotTargetAnUnopenedSiteOrRemoveTwice()
	{
		using var visit = new ImplantVisit();
		var radio = visit.Radio.Object.CreateNew();
		visit.Surgery.PatientBody.Object.InstallImplant(radio.GetItemType<IImplant>()!);
		Mock.Get(visit.Surgery.Site).SetupGet(x => x.ImplantSpace).Returns(1.0);
		visit.Choose("", "6");
		Assert.IsEmpty(visit.Draft!.Choices);
		visit.Surgery.OpenSites.Add(new SurgeryFinalisationRequired(visit.Patient.Object, visit.Surgery.Site, Difficulty.Normal));
		visit.Choose("back", "6", "1", "6");
		Assert.IsEmpty(visit.Draft.Choices);
		visit.Choose("back", "3", "1", "checkout debt", "confirm");
		var request = visit.Start();
		visit.Finish();
		Assert.IsEmpty(visit.Installed);
		visit.Finish();
		Assert.AreNotSame(radio, visit.Installed.Single().Parent);
		Assert.AreEqual(radio.Id, HospitalPatientFlow.StagedPatientBelongingsItemId(request));
		Assert.Contains(radio, visit.Surgery.Stock);
		Assert.IsEmpty(visit.Held);
		Mock.Get(radio).Verify(x => x.SetOwner(visit.Patient.Object), Times.Once);
		Mock.Get(radio).Verify(x => x.Delete(), Times.Never);
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status);
		Assert.AreEqual(16M, request.DebtCharged);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(3)]
	public void HospitalImplants_ExtractionDisconnectsOnlyTheRemovedEndpoint(int remove)
	{
		using var visit = new ImplantVisit();
		var source = visit.Plant.Object.CreateNew().GetItemType<IImplantPowerPlant>()!;
		var hub = visit.Hub.Object.CreateNew().GetItemType<IImplantNeuralLink>()!;
		var first = visit.Radio.Object.CreateNew().GetItemType<IImplant>()!;
		var second = visit.Radio.Object.CreateNew().GetItemType<IImplant>()!;
		var other = visit.Plant.Object.CreateNew().GetItemType<IImplantPowerPlant>()!;
		foreach (var implant in new IImplant[] { source, hub, first, second, other })
		{
			visit.Patient.Object.Body.InstallImplant(implant);
		}

		var supply = first.Parent.GetItemType<IImplantPowerSupply>()!;
		var unrelated = second.Parent.GetItemType<IImplantPowerSupply>()!;
		supply.PowerPlant = source;
		unrelated.PowerPlant = other;
		hub.AddLink(first);
		hub.AddLink(second);
		visit.Surgery.OpenSites.Add(new SurgeryFinalisationRequired(visit.Patient.Object, visit.Surgery.Site, Difficulty.Normal));
		var target = visit.Installed[remove - 1];
		visit.Choose("", "6", remove.ToString(), "checkout debt", "confirm");
		var request = visit.Start();
		Assert.IsTrue(hub.IsLinkedTo(first));
		Assert.AreSame(source, supply.PowerPlant);
		visit.Finish();
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status, request.OperationalNotes);
		Assert.IsFalse(visit.Installed.Contains(target));
		Assert.AreEqual(remove == 1, hub.IsLinkedTo(first));
		Assert.AreEqual(remove != 2, hub.IsLinkedTo(second));
		Assert.AreSame(remove == 2 ? source : null, supply.PowerPlant);
		Assert.AreSame(other, unrelated.PowerPlant);
		Assert.HasCount(1, visit.Surgery.OpenSites);
	}

	[TestMethod]
	public void HospitalImplants_ChangedAccessDuringConnectionStopsWithTheOriginalItemsIntact()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "3", "1", "4", "1", "checkout debt", "confirm");
		var request = visit.Start();
		visit.Finish();
		visit.Finish();
		var pending = visit.Actions.Single();
		visit.Surgery.OpenSites.Clear();
		Assert.IsNotNull(pending.HospitalPhaseFailure!());
		pending.AbortPhase("The site was closed", null);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status);
		Assert.AreEqual(2, HospitalImplantPlan.For(request)!.Completed);
		Assert.HasCount(2, visit.Installed);
		Assert.IsNull(visit.Created[1].GetItemType<IImplantPowerSupply>()!.PowerPlant);
		visit.Desk.Account.Verify(x => x.Charge(24M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	public void HospitalImplants_DropAServiceWithoutRetargetingADependentLineOrReusingItsOldQuote()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "2", "1", "3", "1", "3", "1", "4", "2", "checkout debt");
		var menu = visit.Draft!;
		Assert.IsNotNull(menu.Quote);
		StringAssert.Contains(visit.Input("remove 4"), "Line 5 still uses that device");
		Assert.HasCount(5, menu.Queue);
		visit.Input("remove 2");
		Assert.HasCount(4, menu.Queue);
		Assert.IsNull(menu.Quote);
		Assert.AreEqual(3, menu.Queue.Last().Device.Source);
		Assert.AreEqual(1, menu.Queue.Last().Other!.Source);
		visit.Input("confirm");
		visit.Desk.AssertNoBooking();
		visit.Choose("review debt", "confirm");
		var request = visit.Start();
		for (var i = 0; i < 4; i++) visit.Finish();
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status);
		Assert.IsNull(visit.Created[1].GetItemType<IImplantPowerSupply>()!.PowerPlant);
		Assert.AreSame(visit.Installed[0], visit.Created[2].GetItemType<IImplantPowerSupply>()!.PowerPlant);
		Assert.AreEqual(36M, request.DebtCharged);
	}

	[TestMethod]
	public void HospitalImplants_RemovingABundleCannotLeaveFreeConnections()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "2", "1", "7", "1", "1", "1");
		var draft = visit.Draft!;
		Assert.HasCount(5, draft.Queue);
		StringAssert.Contains(visit.Input("remove 5"), "part of the installation");
		Assert.HasCount(5, draft.Queue);
		visit.Input("remove 3");
		Assert.HasCount(2, draft.Queue);
		Assert.AreEqual(21M, draft.Plan(visit.Patient.Object).Total);
		visit.Desk.AssertNoBooking();
	}

	[TestMethod]
	public void HospitalImplants_WaiverIsRecheckedAndReceiptsArePrivate()
	{
		using var visit = new ImplantVisit();
		var desk = visit.Desk;
		desk.Hospital.Setup(x => x.IsManager(visit.Patient.Object)).Returns(true);
		visit.Choose("", "3", "1", "checkout waive");
		Assert.IsNotNull(visit.Draft!.Quote);
		desk.Hospital.Setup(x => x.IsManager(visit.Patient.Object)).Returns(false);
		StringAssert.Contains(visit.Input("confirm"), "can no longer waive");
		desk.AssertNoBooking();
		visit.Choose("checkout debt", "confirm");
		var request = desk.Requests.Single();
		request.MarkStatus(request.Status, "Private audit note");
		desk.Hospital.Setup(x => x.RequestById("123")).Returns(request);
		var own = visit.Input("status 123");
		StringAssert.Contains(own, "Implant booking");
		Assert.IsFalse(own.Contains("Private audit note", StringComparison.Ordinal));
		var stranger = new Mock<IHospitalServiceRequest>();
		stranger.SetupGet(x => x.PatientId).Returns(desk.Patient.Object.Id);
		stranger.SetupGet(x => x.Service).Returns(request.Service);
		desk.Hospital.Setup(x => x.RequestById("124")).Returns(stranger.Object);
		StringAssert.Contains(visit.Input("status 124"), "no matching implant booking");
	}

	[TestMethod]
	public void HospitalImplants_SuitabilityIsRecheckedBeforeDosingWithoutMakingAnItem()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "3", "1", "4", "1", "checkout debt", "confirm");
		var request = visit.Desk.Requests.Single();
		var plan = HospitalImplantPlan.For(request)!;
		var procedures = plan.Steps.Select(x => request.Hospital.Gameworld.SurgicalProcedures.Get(x.Offer.ProcedureId)!).ToArray();
		var last = new Mock<ISurgicalProcedure>();
		last.SetupGet(x => x.RequiresTargetBodypartExposure).Returns(true);
		procedures[^1] = last.Object;
		visit.Surgery.PatientBody.SetupGet(x => x.ExposedBodyparts).Returns([visit.Surgery.Site]);
		visit.Surgery.PatientBody.SetupGet(x => x.VisiblySeveredBodyparts).Returns([]);
		visit.Surgery.PatientBody.SetupGet(x => x.WornItemsFullInfo).Returns([]);
		var pair = plan.Steps.Last();
		plan.Steps[^1] = pair with { Other = pair.Other! with { SiteId = visit.Surgery.Other.Id } };
		Assert.IsFalse(HospitalMedicalServiceRunner.TryPrepareImplantSites(visit.Doctor.Object, visit.Patient.Object,
			request, plan, procedures, out var reason));
		StringAssert.Contains(reason, "not exposed");
		Assert.IsEmpty(visit.Created);
	}

	[TestMethod]
	public void HospitalImplants_CancellingTheLastIncludedActionPreservesThePaymentAndExistingConnections()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "2", "1", "7", "1", "1", "1", "checkout debt", "confirm");
		var task = visit.Desk.Hospital.Object.TaskBoard.ActiveTasks.Single();
		var request = visit.Start();
		for (var i = 0; i < 4; i++) visit.Finish();
		var current = visit.Actions.Single();
		Assert.AreEqual(SurgicalProcedureType.ConfigureImplantInterface, current.Procedure.Procedure);
		visit.Doctor.Setup(x => x.RemoveEffect(current, true)).Callback(() => visit.Actions.Remove(current));
		Assert.IsTrue(EconomyModule.TryCancelHospitalRequest(visit.Patient.Object, request.Hospital, request,
			out var message), message);
		Assert.AreEqual(HospitalServiceRequestStatus.Cancelled, request.Status);
		Assert.AreEqual(EmploymentTaskStatus.Cancelled, task.Status);
		Assert.IsNull(current.OnProcedureResolved);
		Assert.IsEmpty(visit.Actions);
		var reload = visit.Reload(request);
		var plan = HospitalImplantPlan.For(reload)!;
		Assert.AreEqual(4, plan.Completed);
		Assert.AreEqual(5, plan.Started);
		StringAssert.Contains(plan.Describe(request.Hospital, visit.Patient.Object, request.Status), "interrupted");
		Assert.HasCount(3, visit.Installed);
		Assert.AreSame(visit.Installed[0], visit.Created[2].GetItemType<IImplantPowerSupply>()!.PowerPlant);
		Assert.IsFalse(visit.Created[1].GetItemType<IImplantNeuralLink>()!.IsLinkedTo(visit.Installed[2]));
		foreach (var item in visit.Created) Mock.Get(item).Verify(x => x.Delete(), Times.Never);
		Assert.IsFalse(EconomyModule.TryCancelHospitalRequest(visit.Patient.Object, request.Hospital, request, out _));
		Assert.AreEqual(37M, reload.DebtCharged);
		visit.Desk.Account.Verify(x => x.Charge(37M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	public void HospitalImplants_OneSupplyRunUsesEachConsumableButSharesTheReusableInstrument()
	{
		using var visit = new ImplantVisit();
		var reusable = new HospitalServiceEquipmentRequirement(1, EmploymentItemSelector.ForPrototype(42));
		var pack = new HospitalServiceEquipmentRequirement(1, EmploymentItemSelector.ForPrototype(65),
			HospitalServiceSupplyItemType.Consumable);
		Mock.Get(visit.Services[0]).SetupGet(x => x.RequiredEquipment).Returns([reusable, pack]);
		Mock.Get(visit.Services[1]).SetupGet(x => x.RequiredEquipment).Returns([reusable with { Quantity = 2 }, pack]);
		Mock.Get(visit.Services[6]).SetupGet(x => x.RequiredEquipment).Returns([reusable, pack, pack]);
		visit.Choose("", "1", "1", "2", "1", "7", "1", "1", "1");
		var plan = visit.Draft!.Plan(visit.Patient.Object);
		var original = new HospitalService(visit.Desk.Hospital.Object, plan);
		var reloaded = HospitalImplantPlan.Read(plan.Save(), plan.HospitalId, plan.PatientId, original.Id, 37M);
		Assert.IsNotNull(reloaded);
		foreach (var visitService in new[] { original, new HospitalService(visit.Desk.Hospital.Object, reloaded) })
		{
			Assert.HasCount(2, visitService.RequiredEquipment);
			Assert.Contains(reusable with { Quantity = 2 }, visitService.RequiredEquipment);
			Assert.Contains(pack with { Quantity = 4 }, visitService.RequiredEquipment);
		}

		visit.Desk.AssertNoBooking();
		Assert.IsEmpty(visit.Created);
	}

	[TestMethod]
	public void HospitalImplants_PaidPricesStandButChangedLaterDeviceStopsBeforeIssuingTheWrongItem()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "2", "1", "3", "1", "checkout debt", "confirm");
		Mock.Get(visit.Services[0]).SetupGet(x => x.Price).Returns(70M);
		Mock.Get(visit.Services[1]).SetupGet(x => x.AllowDebt).Returns(false);
		var request = visit.Start();
		visit.Finish();
		visit.Radio.SetupGet(x => x.RevisionNumber).Returns(2);
		visit.Finish();
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status);
		Assert.AreEqual(2, HospitalImplantPlan.For(request)!.Completed);
		Assert.HasCount(2, visit.Installed);
		Assert.HasCount(2, visit.Created);
		Assert.IsEmpty(visit.Actions);
		Assert.AreEqual(33M, request.Price);
		visit.Desk.Account.Verify(x => x.Charge(33M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	public void HospitalImplants_PendingSerialCannotBeReboundToAnotherLineDuringReload()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "3", "1", "4", "1", "checkout debt", "confirm");
		var request = visit.Start();
		visit.Finish();
		var plan = HospitalImplantPlan.For(request)!;
		HospitalImplantPlan? Read() => HospitalImplantPlan.Read(plan.Save(), request.Hospital.Id,
			request.PatientId, request.Service.Id, request.Price);
		Assert.IsNotNull(Read());
		plan.Supplied[2] = plan.Supplied[1];
		Assert.IsNull(Read());
		plan.Supplied.Remove(2);
		Assert.IsNull(Read());
		plan.Supplied.Add(2, visit.Created[1].Id);
		plan.Supplied.Add(3, 700L);
		Assert.IsNull(Read());
	}

	[TestMethod]
	public void HospitalImplants_HandoverIsRecordedBeforeTheFirstItemIdentityCanFlush()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "3", "1", "checkout debt", "confirm");
		var request = visit.Desk.Requests.Single();
		HospitalServiceRequest? interrupted = null;
		Mock.Get(request.Hospital.Gameworld.SaveManager).Setup(x => x.Flush()).Callback(() =>
		{
			if (HospitalImplantPlan.For(request)!.Issuing && visit.Created.Count == 0)
				interrupted = visit.Reload(request);
		});

		visit.Start();
		Assert.IsNotNull(interrupted);
		var checkpoint = HospitalImplantPlan.For(interrupted)!;
		Assert.IsTrue(checkpoint.Issuing);
		Assert.AreEqual(0, checkpoint.Started);
		Assert.IsEmpty(checkpoint.Supplied);
		visit.Actions.Clear();
		var result = HospitalMedicalServiceRunner.ExecuteServiceRequest(new EmploymentTaskContext(request.Hospital),
			visit.Doctor.Object, request.Hospital, interrupted);
		Assert.IsFalse(result.Success);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, interrupted.Status);
		StringAssert.Contains(interrupted.OperationalNotes, "before its ID was recorded");
		Assert.HasCount(1, visit.Created);
		Assert.AreSame(visit.Created.Single(), visit.Held.Single());
		Mock.Get(visit.Held[0]).Verify(x => x.Delete(), Times.Never);
		Assert.IsEmpty(visit.Actions);
		visit.Desk.Account.Verify(x => x.Charge(22M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	public void HospitalImplants_TwoExtractionsLeaveRoomInHandAndBothDevicesTravelWithBelongings()
	{
		using var visit = new ImplantVisit();
		var first = visit.Radio.Object.CreateNew();
		var second = visit.Radio.Object.CreateNew();
		var surgery = visit.Surgery;
		surgery.PatientBody.Object.InstallImplant(first.GetItemType<IImplant>()!);
		surgery.PatientBody.Object.InstallImplant(second.GetItemType<IImplant>()!);
		surgery.OpenSites.Add(new SurgeryFinalisationRequired(visit.Patient.Object, surgery.Site, Difficulty.Normal));
		surgery.DoctorBody.Setup(x => x.CanGet(It.IsAny<IGameItem>(), 0, It.IsAny<ItemCanGetIgnore>()))
			.Returns(() => visit.Held.Count < 2);
		surgery.Theatre.Setup(x => x.Extract(It.IsAny<IGameItem>())).Callback<IGameItem>(item => surgery.Stock.Remove(item));
		visit.Choose("", "6", "1", "6", "1", "3", "1", "checkout debt", "confirm");
		var request = visit.Desk.Requests.Single();
		var belongings = Item(1150, "belongings", [surgery.Theatre.Object]);
		belongings.SetupGet(x => x.Gameworld).Returns(request.Hospital.Gameworld);
		belongings.SetupGet(x => x.Location).Returns(surgery.Theatre.Object);
		belongings.Setup(x => x.IsOwnedBy(visit.Patient.Object)).Returns(true);
		var bundle = new PileGameItemComponent(
			(PileGameItemComponentProto)null!, belongings.Object, temporary: true);
		belongings.Setup(x => x.GetItemType<PileGameItemComponent>()).Returns(bundle);
		surgery.Stock.Add(belongings.Object);
		HospitalPatientFlow.StagePatientBelongings(request, visit.Patient.Object, surgery.Theatre.Object, [belongings.Object]);
		visit.Start();
		visit.Finish();
		Assert.IsEmpty(visit.Held);
		visit.Finish();
		Assert.AreSame(visit.Created[2], visit.Held.Single());
		visit.Finish();
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status, request.OperationalNotes);
		Assert.AreEqual(20M, request.DebtCharged);
		Assert.AreEqual(belongings.Object.Id, HospitalPatientFlow.StagedPatientBelongingsItemId(request));
		CollectionAssert.AreEqual(new[] { first, second }, bundle.Contents.ToArray());
		Assert.AreSame(visit.Created[2], visit.Installed.Single().Parent);
		Assert.IsEmpty(visit.Held);
	}

	[TestMethod]
	public void HospitalImplants_ManagersCannotAttachIncludedConnectionsToUnrelatedServices()
	{
		using var visit = new ImplantVisit();
		var hospital = visit.Desk.Hospital;
		hospital.Setup(x => x.IsManager(visit.Patient.Object)).Returns(true);
		var remove = visit.Services[5];
		var bundle = visit.Services[6];
		hospital.Setup(x => x.ServiceByIdOrName("Removal")).Returns(remove);
		hospital.Setup(x => x.ServiceByIdOrName("Bundle")).Returns(bundle);
		visit.Desk.Command("hospital service set Removal implantpower 22");
		Mock.Get(remove).VerifySet(x => x.ImplantPowerProcedure = It.IsAny<ISurgicalProcedure>(), Times.Never);
		StringAssert.Contains(visit.Desk.PayerOutput.Last(), "installation service");
		visit.Desk.Command("hospital service set Bundle procedure 24");
		Mock.Get(bundle).VerifySet(x => x.SurgicalProcedure = It.IsAny<ISurgicalProcedure>(), Times.Never);
		StringAssert.Contains(visit.Desk.PayerOutput.Last(), "Clear the supplied implant");
		Mock.Get(bundle).SetupGet(x => x.ImplantItemPrototype).Returns((IGameItemProto)null!);
		var invalid = HospitalServiceAvailability.Evaluate(hospital.Object, bundle, visit.Patient.Object, visit.Patient.Object);
		Assert.IsFalse(invalid.Available);
		StringAssert.Contains(invalid.Reason, "supplied implant");
		visit.Desk.AssertNoBooking();
	}

	[TestMethod]
	public void HospitalImplants_GenericSurgeryCanOfferAnUnambiguousSuppliedInstallation()
	{
		using var visit = new ImplantVisit();
		var radio = Mock.Get(visit.Services[2]);
		radio.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.SurgicalProcedure);
		radio.SetupGet(x => x.SurgicalProcedure).Returns((ISurgicalProcedure)null!);
		visit.Choose("", "3", "1", "checkout debt", "confirm");
		var request = visit.Start();
		visit.Finish();
		Assert.AreEqual(HospitalServiceRequestStatus.Completed, request.Status);
		Assert.AreEqual(12M, request.DebtCharged);
		Assert.AreSame(visit.Radio.Object, visit.Installed.Single().Parent.Prototype);
	}

	[TestMethod]
	public void HospitalImplants_ExcessiveCombinedConsumablesAreRefusedBeforePayment()
	{
		using var visit = new ImplantVisit();
		var pack = new HospitalServiceEquipmentRequirement(int.MaxValue, EmploymentItemSelector.ForPrototype(65),
			HospitalServiceSupplyItemType.Consumable);
		Mock.Get(visit.Services[2]).SetupGet(x => x.RequiredEquipment).Returns([pack]);
		visit.Choose("", "3", "1", "3", "1");
		StringAssert.Contains(visit.Input("checkout cash"), "equipment quantity is too large");
		visit.Desk.AssertNoBooking();
		Assert.IsEmpty(visit.Created);
	}

	[TestMethod]
	public void HospitalImplants_RefusedSupplyCheckpointCannotCreateAnItem()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "3", "1", "checkout debt", "confirm");
		Mock.Get(visit.Desk.Hospital.Object.Gameworld.SaveManager).Setup(x => x.Flush()).Throws<TimeoutException>();
		var request = visit.Start(expectSuccess: false);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status);
		StringAssert.Contains(request.OperationalNotes, "No implant was issued");
		Assert.IsFalse(HospitalImplantPlan.For(request)!.Issuing);
		Assert.IsEmpty(visit.Created);
		Assert.IsEmpty(visit.Actions);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalImplants_FailedOrDivertedHandoverNeverActivatesOrStealsAnItem(bool diverted)
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "3", "1", "checkout debt", "confirm");
		if (diverted)
		{
			visit.OnCreate = item => item.Setup(x => x.HandleEvent(EventType.ItemFinishedLoading, item.Object))
				.Callback(() =>
				{
					visit.Held.Clear();
					visit.Surgery.Stock.Add(item.Object);
				});
		}
		else
		{
			visit.Surgery.DoctorBody.Setup(x => x.Get(It.IsAny<IGameItem>(), 0, null, true, ItemCanGetIgnore.IgnoreWeight));
		}

		var request = visit.Start(expectSuccess: false);
		Assert.AreEqual(HospitalServiceRequestStatus.Failed, request.Status);
		Assert.IsEmpty(visit.Actions);
		Assert.IsEmpty(visit.Installed);
		var item = visit.Created.Single();
		Mock.Get(item).Verify(x => x.Delete(), diverted ? Times.Never() : Times.Once());
		Mock.Get(item).Verify(x => x.Login(), Times.Never);
		if (diverted) Assert.Contains(item, visit.Surgery.Stock);
	}

	[TestMethod]
	public void HospitalImplants_AlreadyEquippedInPlaceVisitDoesNotWaitForAnOrderly()
	{
		using var visit = new ImplantVisit();
		var desk = visit.Desk;
		var reusable = new HospitalServiceEquipmentRequirement(1, EmploymentItemSelector.ForPrototype(42));
		foreach (var service in visit.Services.Take(2))
		{
			Mock.Get(service).SetupGet(x => x.PreferOperatingTheatre).Returns(false);
			Mock.Get(service).SetupGet(x => x.RequiredEquipment).Returns([reusable]);
		}

		// Each room has a copy of the same instrument. The local one suffices for both operations.
		desk.Reception.SetupGet(x => x.GameItems).Returns([Item(1301, "tool", prototypeId: 42).Object]);
		var stores = Room(111, "Stores");
		stores.SetupGet(x => x.GameItems).Returns([Item(1302, "tool", prototypeId: 42).Object]);
		desk.Hospital.SetupGet(x => x.SupplyRooms).Returns([stores.Object]);
		visit.Choose("", "1", "1", "2", "1", "checkout debt", "confirm");
		Assert.HasCount(1, desk.Requests, string.Join(" ", desk.PayerOutput));
		Assert.AreEqual(desk.Reception.Object.Id, desk.Requests.Single().OperatingTheatreRoomId);
		var task = (EmploymentActiveTask)desk.Hospital.Object.TaskBoard.ActiveTasks.Single();
		Assert.HasCount(1, task.ActionPlan.Steps);
		Assert.IsInstanceOfType<HospitalServiceActionStep>(task.ActionPlan.Steps.Single());
		desk.Account.Verify(x => x.Charge(21M, It.IsAny<string>()), Times.Once);
	}

	private static GameItem NativeLooseRadio()
	{
		var proto = new Mock<IGameItemProto> { DefaultValue = DefaultValue.Mock };
		proto.SetupGet(x => x.Gameworld).Returns(new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object);
		proto.SetupGet(x => x.Name).Returns("radio");
		return new GameItem(proto.Object);
	}

	[TestMethod]
	public void HospitalImplants_PackingFailureRestoresOnlyTheStillDetachedItem()
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "checkout debt", "confirm");
		var request = visit.Desk.Requests.Single();
		var theatre = visit.Surgery.Theatre;
		var stock = visit.Surgery.Stock;
		theatre.Setup(x => x.Extract(It.IsAny<IGameItem>())).Callback<IGameItem>(item => stock.Remove(item));
		theatre.Setup(x => x.Insert(It.IsAny<IGameItem>(), true)).Callback<IGameItem, bool>((item, _) =>
		{
			item.Drop(theatre.Object);
			stock.Add(item);
		});

		var apron = Item(1151, "apron");
		apron.SetupGet(x => x.Location).Returns(theatre.Object);
		apron.Setup(x => x.IsOwnedBy(visit.Patient.Object)).Returns(true);
		stock.Add(apron.Object);
		Assert.IsTrue(HospitalPatientFlow.StagePatientBelongings(request, visit.Patient.Object, theatre.Object, [apron.Object]));
		var radio = NativeLooseRadio();
		radio.Drop(theatre.Object);
		stock.Add(radio);
		radio.OnRemovedFromLocation += _ =>
		{
			stock.Remove(apron.Object);
			apron.SetupGet(x => x.Location).Returns(visit.Desk.Reception.Object);
		};

		Assert.IsFalse(HospitalPatientFlow.StagePatientBelongings(request, visit.Patient.Object, theatre.Object, [radio]));
		Assert.AreSame(theatre.Object, radio.DirectLocation);
		Assert.IsNull(radio.ContainedIn);
		Assert.AreSame(radio, stock.Single(x => x.Id == radio.Id));
		Assert.DoesNotContain(apron.Object, stock);
		Assert.AreSame(visit.Desk.Reception.Object, apron.Object.Location);
		apron.Verify(x => x.Get(It.IsAny<IBody>()), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalImplants_BundledItemsFollowRecoveryUnlessPickupChangedCustody(bool diverted)
	{
		using var visit = new ImplantVisit();
		visit.Choose("", "1", "1", "checkout debt", "confirm");
		var request = visit.Desk.Requests.Single();
		var theatre = visit.Surgery.Theatre;
		var stock = visit.Surgery.Stock;
		theatre.Setup(x => x.Extract(It.IsAny<IGameItem>())).Callback<IGameItem>(item => stock.Remove(item));
		var recovery = Room(2045, "Recovery").Object;
		var belongings = Item(1150, "belongings");
		belongings.SetupGet(x => x.Gameworld).Returns(request.Hospital.Gameworld);
		belongings.SetupGet(x => x.Location).Returns(theatre.Object);
		belongings.Setup(x => x.IsOwnedBy(visit.Patient.Object)).Returns(true);
		var pile = new PileGameItemComponent((PileGameItemComponentProto)null!, belongings.Object, temporary: true);
		belongings.Setup(x => x.GetItemType<PileGameItemComponent>()).Returns(pile);
		stock.Add(belongings.Object);
		HospitalPatientFlow.StagePatientBelongings(request, visit.Patient.Object, theatre.Object, [belongings.Object]);

		// Room.Extract removes a list entry. A real item also has a direct spatial location.
		var radio = NativeLooseRadio();
		radio.Drop(theatre.Object);
		stock.Add(radio);
		if (diverted) radio.OnRemovedFromLocation += _ => radio.Drop(visit.Desk.Reception.Object);
		Assert.AreEqual(!diverted, HospitalPatientFlow.StagePatientBelongings(request, visit.Patient.Object, theatre.Object, [radio]));
		Assert.DoesNotContain(radio, stock);
		if (diverted)
		{
			Assert.IsNull(radio.ContainedIn);
			Assert.AreSame(visit.Desk.Reception.Object, radio.DirectLocation);
			Assert.IsEmpty(pile.Contents);
			return;
		}

		Assert.AreSame(belongings.Object, radio.ContainedIn);
		Assert.IsNull(radio.DirectLocation);
		Assert.AreSame(radio, pile.Contents.Single());
		belongings.SetupGet(x => x.Location).Returns(recovery);
		belongings.SetupGet(x => x.TrueLocations).Returns([recovery]);
		Assert.AreSame(recovery, radio.Location);
		Assert.AreSame(recovery, radio.TrueLocations.Single());
	}
}
