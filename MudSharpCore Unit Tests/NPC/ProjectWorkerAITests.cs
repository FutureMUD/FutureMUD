using System.Collections.Generic;
using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine.Handlers;
using MudSharp.RPG.Merits;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.ConcreteTypes;
using MudSharp.Work.Projects.Impacts;
using ActiveProjectModel = MudSharp.Models.ActiveProject;

#nullable enable

namespace MudSharp_Unit_Tests.NPC;

[TestClass]
[DoNotParallelize]
public class ProjectWorkerAITests
{
	private delegate bool TryGetBaseCurrencyCallback(string pattern, out decimal amount);

	[TestInitialize]
	public void Setup()
	{
		VirtualCashLedger.ClearInMemoryForTests();
		ProjectPaymentService.ClearInMemoryForTests();
	}

	[TestCleanup]
	public void Cleanup()
	{
		VirtualCashLedger.ClearInMemoryForTests();
		ProjectPaymentService.ClearInMemoryForTests();
	}

	[TestMethod]
	public void ProjectWorkerAI_LoadsAndSavesXmlConfiguration()
	{
		var currency = Currency(1, "test dollars");
		var gameworld = Gameworld(currency.Object);
		var ai = LoadAI(gameworld.Object, """
		                                  <Definition>
		                                    <Currency>1</Currency>
		                                    <MinimumHourlyPay>12.5</MinimumHourlyPay>
		                                    <MaxPathRange>25</MaxPathRange>
		                                    <SearchEnabled>false</SearchEnabled>
		                                    <ClaimPayments>false</ClaimPayments>
		                                    <DepositToBank>true</DepositToBank>
		                                    <SearchCadenceMinutes>3</SearchCadenceMinutes>
		                                    <BankAccountType>9</BankAccountType>
		                                  </Definition>
		                                  """);

		Assert.AreEqual(12.5M, ai.MinimumHourlyPay);
		Assert.AreSame(currency.Object, ai.Currency);
		Assert.AreEqual(25u, ai.MaxPathRange);
		Assert.IsFalse(ai.SearchEnabled);
		Assert.IsFalse(ai.ClaimPayments);
		Assert.IsTrue(ai.DepositToBank);
		Assert.AreEqual(TimeSpan.FromMinutes(3), ai.SearchCadence);
		Assert.AreEqual(9L, ai.BankAccountTypeId);

		var xml = SaveXml(ai);

		StringAssert.Contains(xml, "<Currency>1</Currency>");
		StringAssert.Contains(xml, "<MinimumHourlyPay>12.5</MinimumHourlyPay>");
		StringAssert.Contains(xml, "<DepositToBank>true</DepositToBank>");
		StringAssert.Contains(xml, "<BankAccountType>9</BankAccountType>");
	}

	[TestMethod]
	public void ProjectPayout_RejectsPartialCoinPileBeforeIssuingAClaim()
	{
		var currency = new Mock<ICurrency>();
		var exact = false;
		currency.Setup(x => x.FindCoinsForAmount(10.5m, out exact))
			.Returns(new Dictionary<ICoin, int> { [Mock.Of<ICoin>(x => x.Value == 1M)] = 10 });
		Assert.IsFalse(ProjectPaymentService.CanCreateCash(currency.Object, 10.5m, out _));
		Assert.IsFalse(ProjectPaymentService.TryGiveCash(Mock.Of<ICharacter>(), currency.Object, 10.5m, out _));
	}

	[TestMethod]
	public void ProjectPaymentService_CreatesInMemoryLabourPayables()
	{
		var currency = Currency(3, "crowns");
		var owner = Character(10, "Owner");
		var worker = Character(20, "Worker");
		worker.Setup(x => x.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName)).Returns("Worker");
		var labour = Labour(50, "Masonry");
		var projectDefinition = new Mock<IProject>();
		projectDefinition.SetupGet(x => x.Id).Returns(100);
		projectDefinition.SetupGet(x => x.RevisionNumber).Returns(2);
		var project = new Mock<IActiveProject>();
		project.SetupGet(x => x.Id).Returns(200);
		project.SetupGet(x => x.Name).Returns("Build a Wall");
		project.SetupGet(x => x.CharacterOwner).Returns(owner.Object);
		project.SetupGet(x => x.ProjectDefinition).Returns(projectDefinition.Object);

		project.SetupGet(x => x.FrameworkItemType).Returns("ActiveProject");
		VirtualCashLedger.Credit(project.Object, currency.Object, 10.0M, null, null, "Commission", "Test wage reserve");

		Assert.IsTrue(ProjectPaymentService.TryReserveLabourPayment(project.Object, worker.Object, labour.Object,
			currency.Object, 7.5M));
		Assert.AreEqual(2.5M, VirtualCashLedger.Balance(project.Object, currency.Object));

		var payables = ProjectPaymentService.OutstandingPayablesFor(worker.Object).ToList();
		Assert.AreEqual(1, payables.Count);
		Assert.AreEqual(200, payables.Single().ActiveProjectId);
		Assert.AreEqual(100, payables.Single().ProjectDefinitionId);
		Assert.AreEqual(2, payables.Single().ProjectRevisionNumber);
		Assert.AreEqual("Build a Wall", payables.Single().ProjectName);
		Assert.AreEqual(10, payables.Single().ProjectOwnerCharacterId);
		Assert.AreEqual(20, payables.Single().CharacterId);
		Assert.AreEqual(3, payables.Single().CurrencyId);
		Assert.AreEqual(7.5M, payables.Single().Amount);
		Assert.AreEqual((int)ProjectPayableType.Labour, payables.Single().PayableType);
		Assert.AreEqual(50, payables.Single().ProjectLabourRequirementId);
		Assert.AreEqual("Masonry", payables.Single().RequirementName);
	}

	[TestMethod]
	public void ActiveProjectTick_UnfundedPaidLabourStopsWithoutProgressOrPayable()
	{
		var currency = Currency(1, "crowns");
		var gameworld = Gameworld(currency.Object);
		gameworld.Setup(x => x.GetStaticDouble("ProjectProgressMultiplier")).Returns(0.25);
		var labour = Labour(5, "Masonry");
		labour.Setup(x => x.HourlyProgress(It.IsAny<ICharacter>(), It.IsAny<bool>())).Returns(4.0);
		labour.Setup(x => x.ProgressMultiplierForOtherLabourPerPercentageComplete(It.IsAny<IProjectLabourRequirement>(), It.IsAny<IActiveProject>())).Returns(1.0);
		labour.SetupGet(x => x.LabourImpacts).Returns(Array.Empty<ILabourImpact>());
		var phase = new Mock<IProjectPhase>();
		phase.SetupGet(x => x.LabourRequirements).Returns([labour.Object]);
		phase.SetupGet(x => x.MaterialRequirements).Returns(Array.Empty<IProjectMaterialRequirement>());
		phase.SetupGet(x => x.CompletionActions).Returns(Array.Empty<IProjectAction>());
		var definition = new Mock<IProject>();
		definition.SetupGet(x => x.Id).Returns(100);
		definition.SetupGet(x => x.RevisionNumber).Returns(1);
		definition.SetupGet(x => x.Name).Returns("Paid Wall");
		definition.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		definition.SetupGet(x => x.Phases).Returns([phase.Object]);
		var worker = Character(20, "Worker");
		var project = new TestActiveProject(definition.Object, worker.Object, 200);
		project.SetPaymentCurrency(currency.Object);
		project.SetLabourPaymentRate(labour.Object, 100.0M);
		project.Join(worker.Object, labour.Object);

		project.DoProjectsTick();

		Assert.AreEqual(0, project.FulfilLabourCalls);
		Assert.IsNull(worker.Object.CurrentProject.Project);
		Assert.IsFalse(ProjectPaymentService.OutstandingPayablesFor(worker.Object).Any());
	}

	[TestMethod]
	public void LocalShift_ContinuesWorkAndPayAwayFromSiteUntilWorkerQuits()
	{
		var currency = Currency(1, "crowns");
		var world = Gameworld(currency.Object);
		world.Setup(x => x.GetStaticDouble("ProjectProgressMultiplier")).Returns(0.25);
		var role = Labour(5, "Porter");
		role.SetupGet(x => x.TotalProgressRequired).Returns(8.0);
		role.Setup(x => x.HourlyProgress(It.IsAny<ICharacter>(), false)).Returns(4.0);
		role.Setup(x => x.ProgressMultiplierForOtherLabourPerPercentageComplete(role.Object, It.IsAny<IActiveProject>())).Returns(1.0);
		var definition = ShiftDefinition(world.Object, role.Object);
		var site = new Mock<IRoom>();
		var elsewhere = new Mock<IRoom>();
		var worker = Character(20, "Porter", world.Object);
		worker.SetupGet(x => x.Location).Returns(site.Object);
		worker.SetupProperty(x => x.CurrentProjectHours);
		worker.SetupProperty(x => x.CurrentProjectProjectHours);
		worker.Setup(x => x.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName)).Returns("Porter");
		var project = new TestActiveLocalProject(definition, worker.Object);
		project.SetIDFromDatabase(new ActiveProjectModel { Id = 200 });
		project.SetPaymentCurrency(currency.Object);
		project.SetLabourPaymentRate(role.Object, 8.0M);
		VirtualCashLedger.Credit(project, currency.Object, 10.0M, null, null, "Commission", "Shift budget");
		Assert.IsTrue(project.TryJoinLabour(worker.Object, role.Object, true, out _));

		worker.SetupGet(x => x.Location).Returns(elsewhere.Object);
		project.DoProjectsTick();
		Assert.AreSame(project, worker.Object.CurrentProject.Project);
		Assert.AreEqual(1.0, project.LabourProgress[role.Object]);
		Assert.AreEqual(0.25, worker.Object.CurrentProjectHours);
		Assert.AreEqual(0.25, worker.Object.CurrentProjectProjectHours);
		Assert.AreEqual(8.0M, project.CashBalance);
		Assert.AreEqual(2.0M, ProjectPaymentService.OutstandingPayablesFor(worker.Object).Single().Amount);
		worker.Verify(x => x.RecordQueuedProjectLabour(project, 0.25), Times.Once);
		worker.Verify(x => x.ReleaseQueuedProjectLabourClaim(project), Times.Never);

		var module = typeof(ProjectWorkerAI).Assembly.GetType("MudSharp.Commands.Modules.CraftModule")!;
		module.GetMethod("ProjectLeave", BindingFlags.Static | BindingFlags.NonPublic)!
			.Invoke(null, [worker.Object, new StringStack("200")]);
		Assert.IsNull(worker.Object.CurrentProject.Project);
		Assert.IsFalse(project.TryJoinLabour(worker.Object, role.Object, true, out _));
		project.DoProjectsTick();
		Assert.AreEqual(8.0M, project.CashBalance);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void ChangingRoles_UpdatesAssignmentDirectlyAndClearsOldRosterEntry(bool local)
	{
		var world = Gameworld(Currency(1, "crowns").Object);
		var oldRole = Labour(5, "Porter").Object;
		var newRole = Labour(6, "Joiner").Object;
		var worker = Character(20, "Worker", world.Object);
		worker.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		var definition = ShiftDefinition(world.Object, oldRole, newRole);
		ActiveProject project = local ? new TestActiveLocalProject(definition, worker.Object)
			: new ActivePersonalProject(definition, worker.Object);
		var character = TestObjectFactory.CreateUninitialized<MudSharp.Character.Character>();
		typeof(LateKeywordedInitialisingItem).GetProperty(nameof(character.Gameworld))!.SetValue(character, world.Object);
		worker.SetupSet(x => x.CurrentProject = It.IsAny<(IActiveProject, IProjectLabourRequirement)>())
			.Callback<(IActiveProject, IProjectLabourRequirement)>(assignment => character.CurrentProject = assignment);
		worker.SetupGet(x => x.CurrentProject).Returns(() => character.CurrentProject);

		Assert.IsTrue(project.TryJoinLabour(worker.Object, oldRole, true, out _));
		character.CurrentProjectHours = 2;
		character.CurrentProjectProjectHours = 5;
		Assert.IsTrue(project.TryJoinLabour(worker.Object, newRole, true, out _));
		Assert.AreEqual(0.0, character.CurrentProjectHours);
		Assert.AreEqual(5.0, character.CurrentProjectProjectHours);
		Assert.AreSame(newRole, project.ActiveLabour.Single().Labour);
		project.Leave(worker.Object);
		Assert.AreEqual(0.0, character.CurrentProjectProjectHours);
	}

	[TestMethod]
	[DataRow("Labour")]
	[DataRow("Project")]
	public void ProjectTick_CreditsJobEffortStartingOnTheTickThatReachesTheChosenThreshold(string scope)
	{
		var world = Gameworld(Currency(1, "crowns").Object);
		world.Setup(x => x.GetStaticDouble("ProjectProgressMultiplier")).Returns(0.25);
		var impact = new JobEffortImpact(new MudSharp.Models.ProjectLabourImpact
		{
			MinimumHoursForImpactToKickIn = 1.0,
			Definition = $"<Impact><HoursReference>{scope}</HoursReference><Expression>8</Expression></Impact>"
		}, world.Object);
		var role = Labour(5, "Diligent");
		role.SetupGet(x => x.LabourImpacts).Returns([impact]);
		var worker = Character(20, "Worker", world.Object);
		worker.SetupProperty(x => x.CurrentProjectHours, scope == "Labour" ? 0.5 : 0);
		worker.SetupProperty(x => x.CurrentProjectProjectHours, scope == "Project" ? 0.5 : 2);
		var project = new TestActiveProject(ShiftDefinition(world.Object, role.Object), worker.Object, 200);
		var job = new Mock<IActiveJob>();
		job.SetupGet(x => x.ActiveProject).Returns(project);
		job.SetupProperty(x => x.CurrentPerformance);
		worker.SetupGet(x => x.ActiveJobs).Returns([job.Object]);
		project.Join(worker.Object, role.Object);
		project.DoProjectsTick();
		Assert.AreEqual(0.0, job.Object.CurrentPerformance);
		project.DoProjectsTick();
		Assert.AreEqual(8.0, job.Object.CurrentPerformance);
		project.DoProjectsTick();
		Assert.AreEqual(16.0, job.Object.CurrentPerformance);
	}

	private static IProject ShiftDefinition(IFuturemud world, params IProjectLabourRequirement[] roles)
	{
		var phase = new Mock<IProjectPhase>();
		phase.SetupGet(x => x.LabourRequirements).Returns(roles);
		var definition = new Mock<IProject>();
		definition.SetupGet(x => x.Id).Returns(100);
		definition.SetupGet(x => x.Name).Returns("Work Shift");
		definition.SetupGet(x => x.Gameworld).Returns(world);
		definition.SetupGet(x => x.Phases).Returns([phase.Object]);
		return definition.Object;
	}

	[TestMethod]
	public void ActiveProjectTick_DurationQueueAdvanceDoesNotCreditTheNextAssignment()
	{
		var currency = Currency(1, "crowns");
		var gameworld = Gameworld(currency.Object);
		gameworld.Setup(x => x.GetStaticDouble("ProjectProgressMultiplier")).Returns(0.25);
		var labour = Labour(5, "Masonry");
		var nextLabour = Labour(6, "Carpentry");
		labour.Setup(x => x.HourlyProgress(It.IsAny<ICharacter>(), It.IsAny<bool>())).Returns(4.0);
		labour.Setup(x => x.ProgressMultiplierForOtherLabourPerPercentageComplete(It.IsAny<IProjectLabourRequirement>(), It.IsAny<IActiveProject>()))
			.Returns(1.0);
		labour.SetupGet(x => x.LabourImpacts).Returns(Array.Empty<ILabourImpact>());
		nextLabour.SetupGet(x => x.LabourImpacts).Returns(Array.Empty<ILabourImpact>());
		var completionAction = new Mock<IProjectAction>();
		var phase = new Mock<IProjectPhase>();
		phase.SetupGet(x => x.LabourRequirements).Returns([labour.Object, nextLabour.Object]);
		phase.SetupGet(x => x.MaterialRequirements).Returns(Array.Empty<IProjectMaterialRequirement>());
		phase.SetupGet(x => x.CompletionActions).Returns([completionAction.Object]);
		var definition = new Mock<IProject>();
		definition.SetupGet(x => x.Id).Returns(100);
		definition.SetupGet(x => x.RevisionNumber).Returns(1);
		definition.SetupGet(x => x.Name).Returns("Duration Wall");
		definition.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		definition.SetupGet(x => x.Phases).Returns([phase.Object]);
		var worker = Character(20, "Worker", gameworld.Object);
		worker.SetupGet(x => x.Merits).Returns(Array.Empty<IMerit>());
		worker.SetupProperty(x => x.CurrentProjectHours);
		worker.SetupProperty(x => x.CurrentProjectProjectHours);
		var project = new TestActiveProject(definition.Object, worker.Object, 200);
		project.Join(worker.Object, labour.Object);
		worker.Setup(x => x.CompleteQueuedDurationIfReached(project)).Returns(true);
		worker.Setup(x => x.TryJoinQueuedProjectLabour())
			.Callback(() =>
			{
				worker.Object.CurrentProjectHours = 0.0;
				worker.Object.CurrentProjectProjectHours = 0.0;
				project.Join(worker.Object, nextLabour.Object);
			});

		project.DoProjectsTick();

		Assert.AreSame(nextLabour.Object, worker.Object.CurrentProject.Labour);
		Assert.AreEqual(0.0, worker.Object.CurrentProjectHours, 0.0001);
		Assert.AreEqual(0.0, worker.Object.CurrentProjectProjectHours, 0.0001);
	}

	[TestMethod]
	public void ActiveProjectMaterialPreflight_RejectsPaidContributionWhenUnfunded()
	{
		var currency = Currency(1, "crowns");
		var gameworld = Gameworld(currency.Object);
		var phase = new Mock<IProjectPhase>();
		phase.SetupGet(x => x.LabourRequirements).Returns(Array.Empty<IProjectLabourRequirement>());
		phase.SetupGet(x => x.MaterialRequirements).Returns(Array.Empty<IProjectMaterialRequirement>());
		phase.SetupGet(x => x.CompletionActions).Returns(Array.Empty<IProjectAction>());
		var definition = new Mock<IProject>();
		definition.SetupGet(x => x.Id).Returns(100);
		definition.SetupGet(x => x.RevisionNumber).Returns(1);
		definition.SetupGet(x => x.Name).Returns("Paid Wall");
		definition.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		definition.SetupGet(x => x.Phases).Returns([phase.Object]);
		var owner = Character(10, "Owner");
		var material = new Mock<IProjectMaterialRequirement>();
		material.SetupGet(x => x.Id).Returns(30);
		material.SetupGet(x => x.Name).Returns("Stone");
		var project = new TestActiveProject(definition.Object, owner.Object, 201);
		project.SetPaymentCurrency(currency.Object);
		project.SetMaterialPaymentRate(material.Object, 5.0M);

		var canPay = project.CanPayMaterialContribution(material.Object, 2.0, out var error);

		Assert.IsFalse(canPay);
		StringAssert.Contains(error, "only has");
	}

	[TestMethod]
	public void ActiveLocalProject_DatabaseInsertPersistsCreatorAndRoom()
	{
		var currency = Currency(1, "crowns");
		var gameworld = Gameworld(currency.Object);
		var phase = new Mock<IProjectPhase>();
		phase.SetupGet(x => x.LabourRequirements).Returns(Array.Empty<IProjectLabourRequirement>());
		phase.SetupGet(x => x.MaterialRequirements).Returns(Array.Empty<IProjectMaterialRequirement>());
		phase.SetupGet(x => x.CompletionActions).Returns(Array.Empty<IProjectAction>());
		var definition = new Mock<IProject>();
		definition.SetupGet(x => x.Id).Returns(100);
		definition.SetupGet(x => x.RevisionNumber).Returns(1);
		definition.SetupGet(x => x.Name).Returns("Paid Wall");
		definition.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		definition.SetupGet(x => x.Phases).Returns([phase.Object]);
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Id).Returns(300);
		var owner = Character(10, "Owner", gameworld.Object);
		owner.SetupGet(x => x.Location).Returns(room.Object);
		var active = new TestActiveLocalProject(definition.Object, owner.Object);
		var model = new ActiveProjectModel();

		active.PopulateDatabaseModel(model);

		Assert.AreEqual(10, model.CharacterId);
		Assert.AreEqual(300, model.RoomId);
	}

	[TestMethod]
	public void ActiveProject_EnsurePaymentCurrencyMarksProjectChanged()
	{
		var currency = Currency(1, "crowns");
		var activeProjects = new All<IActiveProject>();
		var gameworld = Gameworld(currency.Object, activeProjects);
		var owner = Character(10, "Owner", gameworld.Object);
		var labour = Labour(5, "Masonry");
		var project = ProjectWithLabour(gameworld.Object, owner.Object, labour.Object, activeProjects);
		project.Changed = false;

		InvokeEnsurePaymentCurrency(project);

		Assert.IsTrue(project.Changed);
		Assert.AreEqual(1L, PaymentCurrencyId(project));
	}

	[TestMethod]
	public void ProjectPayLabour_LoweringPayWithActiveWorkersRequiresAccept()
	{
		var currency = Currency(1, "crowns");
		var activeProjects = new All<IActiveProject>();
		var gameworld = Gameworld(currency.Object, activeProjects);
		var owner = Character(10, "Owner", gameworld.Object);
		var worker = Character(20, "Worker", gameworld.Object);
		var labour = Labour(5, "Masonry");
		var project = ProjectWithLabour(gameworld.Object, owner.Object, labour.Object, activeProjects);
		project.SetPaymentCurrency(currency.Object);
		project.SetLabourPaymentRate(labour.Object, 20.0M);
		project.Join(worker.Object, labour.Object);
		Accept? capturedAccept = null;
		owner.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
		     .Callback<IEffect, TimeSpan>((effect, _) => capturedAccept = effect as Accept);

		InvokeProjectPayLabour(owner.Object, project, "Masonry 10");

		Assert.IsNotNull(capturedAccept);
		Assert.AreEqual(20.0M, project.LabourPaymentRateFor(labour.Object));
		Assert.AreSame(project, worker.Object.CurrentProject.Project);
	}

	[TestMethod]
	public void ProjectPayLabour_AcceptingLowerPayRemovesWorkersAndAppliesRate()
	{
		var currency = Currency(1, "crowns");
		var activeProjects = new All<IActiveProject>();
		var gameworld = Gameworld(currency.Object, activeProjects);
		var owner = Character(10, "Owner", gameworld.Object);
		var worker = Character(20, "Worker", gameworld.Object);
		var labour = Labour(5, "Masonry");
		var project = ProjectWithLabour(gameworld.Object, owner.Object, labour.Object, activeProjects);
		project.SetPaymentCurrency(currency.Object);
		project.SetLabourPaymentRate(labour.Object, 20.0M);
		project.Join(worker.Object, labour.Object);
		Accept? capturedAccept = null;
		owner.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
		     .Callback<IEffect, TimeSpan>((effect, _) => capturedAccept = effect as Accept);

		InvokeProjectPayLabour(owner.Object, project, "Masonry 5");
		capturedAccept!.Proposal.Accept();

		Assert.AreEqual(5.0M, project.LabourPaymentRateFor(labour.Object));
		Assert.IsNull(worker.Object.CurrentProject.Project);
		Assert.IsFalse(project.ActiveLabour.Any());
		Assert.AreEqual(0, project.LeaveCalls);
	}

	[TestMethod]
	public void ProjectPayLabour_IncreasingPayWithActiveWorkersAppliesImmediately()
	{
		var currency = Currency(1, "crowns");
		var activeProjects = new All<IActiveProject>();
		var gameworld = Gameworld(currency.Object, activeProjects);
		var owner = Character(10, "Owner", gameworld.Object);
		var worker = Character(20, "Worker", gameworld.Object);
		var labour = Labour(5, "Masonry");
		var project = ProjectWithLabour(gameworld.Object, owner.Object, labour.Object, activeProjects);
		project.SetPaymentCurrency(currency.Object);
		project.SetLabourPaymentRate(labour.Object, 20.0M);
		project.Join(worker.Object, labour.Object);

		InvokeProjectPayLabour(owner.Object, project, "Masonry 25");

		Assert.AreEqual(25.0M, project.LabourPaymentRateFor(labour.Object));
		Assert.AreSame(project, worker.Object.CurrentProject.Project);
		owner.Verify(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()), Times.Never);
	}

	[TestMethod]
	public void ActiveProjectTryJoinLabour_PlayerDisplacesNpcWhenSlotFull()
	{
		var currency = Currency(1, "crowns");
		var activeProjects = new All<IActiveProject>();
		var gameworld = Gameworld(currency.Object, activeProjects);
		var owner = Character(10, "Owner", gameworld.Object);
		var player = Character(20, "Player", gameworld.Object);
		var npc = Character(30, "Worker NPC", gameworld.Object, isPlayerCharacter: false);
		var labour = Labour(5, "Masonry");
		var project = ProjectWithLabour(gameworld.Object, owner.Object, labour.Object, activeProjects);
		project.Join(npc.Object, labour.Object);

		var joined = project.TryJoinLabour(player.Object, labour.Object, true, out var displacedWorker);

		Assert.IsTrue(joined);
		Assert.AreSame(npc.Object, displacedWorker);
		Assert.AreSame(project, player.Object.CurrentProject.Project);
		Assert.AreSame(labour.Object, player.Object.CurrentProject.Labour);
		Assert.IsNull(npc.Object.CurrentProject.Project);
		Assert.AreEqual(1, project.ActiveLabour.Count());
		Assert.AreSame(player.Object, project.ActiveLabour.Single().Character);
	}

	[TestMethod]
	public void ActiveProjectTryJoinLabour_NpcCannotDisplaceNpcWhenSlotFull()
	{
		var currency = Currency(1, "crowns");
		var activeProjects = new All<IActiveProject>();
		var gameworld = Gameworld(currency.Object, activeProjects);
		var owner = Character(10, "Owner", gameworld.Object);
		var firstNpc = Character(30, "Worker NPC", gameworld.Object, isPlayerCharacter: false);
		var secondNpc = Character(31, "Other NPC", gameworld.Object, isPlayerCharacter: false);
		var labour = Labour(5, "Masonry");
		var project = ProjectWithLabour(gameworld.Object, owner.Object, labour.Object, activeProjects);
		project.Join(firstNpc.Object, labour.Object);

		var joined = project.TryJoinLabour(secondNpc.Object, labour.Object, true, out var displacedWorker);

		Assert.IsFalse(joined);
		Assert.IsNull(displacedWorker);
		Assert.AreSame(project, firstNpc.Object.CurrentProject.Project);
		Assert.IsNull(secondNpc.Object.CurrentProject.Project);
		Assert.AreEqual(1, project.ActiveLabour.Count());
		Assert.AreSame(firstNpc.Object, project.ActiveLabour.Single().Character);
	}

	[TestMethod]
	public void ProjectLabourQueueEntry_PlayerCanBeReadyWhenNpcSlotIsDisplaceable()
	{
		var currency = Currency(1, "crowns");
		var activeProjects = new All<IActiveProject>();
		var gameworld = Gameworld(currency.Object, activeProjects);
		var owner = Character(10, "Owner", gameworld.Object);
		var player = Character(20, "Player", gameworld.Object);
		var npc = Character(30, "Worker NPC", gameworld.Object, isPlayerCharacter: false);
		var labour = Labour(5, "Masonry");
		var project = ProjectWithLabour(gameworld.Object, owner.Object, labour.Object, activeProjects);
		project.Join(npc.Object, labour.Object);
		var entry = new ProjectLabourQueueEntry(player.Object, project, labour.Object, 1);

		Assert.AreEqual(ProjectLabourQueueStatus.Ready, entry.StatusFor(player.Object));
	}

	[TestMethod]
	public void ProjectLabourQueueEntry_NpcStillWaitsWhenNpcSlotIsFull()
	{
		var currency = Currency(1, "crowns");
		var activeProjects = new All<IActiveProject>();
		var gameworld = Gameworld(currency.Object, activeProjects);
		var owner = Character(10, "Owner", gameworld.Object);
		var firstNpc = Character(30, "Worker NPC", gameworld.Object, isPlayerCharacter: false);
		var secondNpc = Character(31, "Other NPC", gameworld.Object, isPlayerCharacter: false);
		var labour = Labour(5, "Masonry");
		var project = ProjectWithLabour(gameworld.Object, owner.Object, labour.Object, activeProjects);
		project.Join(firstNpc.Object, labour.Object);
		var entry = new ProjectLabourQueueEntry(secondNpc.Object, project, labour.Object, 1);

		Assert.AreEqual(ProjectLabourQueueStatus.WaitingForSlot, entry.StatusFor(secondNpc.Object));
	}

	private static void InvokeProjectPayLabour(ICharacter actor, IActiveProject project, string command)
	{
		var moduleType = typeof(ProjectWorkerAI).Assembly.GetType("MudSharp.Commands.Modules.CraftModule");
		Assert.IsNotNull(moduleType);
		var method = moduleType.GetMethod("ProjectPayLabour", BindingFlags.Static | BindingFlags.NonPublic);
		Assert.IsNotNull(method);
		method.Invoke(null, new object[] { actor, project, new StringStack(command) });
	}

	private static void InvokeEnsurePaymentCurrency(ActiveProject project)
	{
		typeof(ActiveProject)
			.GetMethod("EnsurePaymentCurrency", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(project, Array.Empty<object>());
	}

	private static long? PaymentCurrencyId(ActiveProject project)
	{
		return (long?)typeof(ActiveProject)
		              .GetField("_paymentCurrencyId", BindingFlags.Instance | BindingFlags.NonPublic)!
		              .GetValue(project);
	}

	private static TestActiveProject ProjectWithLabour(IFuturemud gameworld, ICharacter owner,
		IProjectLabourRequirement labour, All<IActiveProject> activeProjects)
	{
		var phase = new Mock<IProjectPhase>();
		phase.SetupGet(x => x.LabourRequirements).Returns([labour]);
		phase.SetupGet(x => x.MaterialRequirements).Returns(Array.Empty<IProjectMaterialRequirement>());
		phase.SetupGet(x => x.CompletionActions).Returns(Array.Empty<IProjectAction>());
		var definition = new Mock<IProject>();
		definition.SetupGet(x => x.Id).Returns(100);
		definition.SetupGet(x => x.RevisionNumber).Returns(1);
		definition.SetupGet(x => x.Name).Returns("Paid Wall");
		definition.SetupGet(x => x.Gameworld).Returns(gameworld);
		definition.SetupGet(x => x.Phases).Returns([phase.Object]);
		var project = new TestActiveProject(definition.Object, owner, 200);
		activeProjects.Add(project);
		return project;
	}

	private static ProjectWorkerAI LoadAI(IFuturemud gameworld, string xml)
	{
		var model = new MudSharp.Models.ArtificialIntelligence
		{
			Id = 1,
			Name = "project worker",
			Type = "ProjectWorker",
			Definition = xml
		};
		return (ProjectWorkerAI)Activator.CreateInstance(
			typeof(ProjectWorkerAI),
			BindingFlags.Instance | BindingFlags.NonPublic,
			null,
			new object[] { model, gameworld },
			CultureInfo.InvariantCulture)!;
	}

	private static string SaveXml(ProjectWorkerAI ai)
	{
		return (string)typeof(ProjectWorkerAI)
		                .GetMethod("SaveToXml", BindingFlags.Instance | BindingFlags.NonPublic)!
		                .Invoke(ai, Array.Empty<object>())!;
	}

	private static Mock<IFuturemud> Gameworld(ICurrency currency, All<IActiveProject>? activeProjects = null)
	{
		var currencies = new All<ICurrency>();
		currencies.Add(currency);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.Currencies).Returns(currencies);
		gameworld.SetupGet(x => x.ActiveProjects).Returns(activeProjects ?? new All<IActiveProject>());
		gameworld.SetupGet(x => x.SaveManager).Returns(new Mock<ISaveManager>().Object);
		gameworld.Setup(x => x.GetStaticLong("DefaultCurrencyID")).Returns(currency.Id);
		return gameworld;
	}

	private static Mock<ICurrency> Currency(long id, string name)
	{
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Id).Returns(id);
		currency.SetupGet(x => x.Name).Returns(name);
		currency.SetupGet(x => x.BaseCurrencyToGlobalBaseCurrencyConversion).Returns(1.0M);
		currency.Setup(x => x.Describe(It.IsAny<decimal>(), It.IsAny<CurrencyDescriptionPatternType>()))
		        .Returns((decimal amount, CurrencyDescriptionPatternType _) => $"{amount:N2} {name}");
		currency.Setup(x => x.TryGetBaseCurrency(It.IsAny<string>(), out It.Ref<decimal>.IsAny))
		        .Returns(new TryGetBaseCurrencyCallback((string text, out decimal amount) =>
			        decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out amount)));
		return currency;
	}

	private static Mock<ICharacter> Character(long id, string name, IFuturemud? gameworld = null,
		bool isPlayerCharacter = true)
	{
		var character = new Mock<ICharacter>();
		character.SetupGet(x => x.Id).Returns(id);
		character.SetupGet(x => x.Name).Returns(name);
		character.SetupGet(x => x.IsPlayerCharacter).Returns(isPlayerCharacter);
		character.SetupGet(x => x.OutputHandler).Returns(new NonPlayerOutputHandler());
		if (gameworld is not null)
		{
			character.SetupGet(x => x.Gameworld).Returns(gameworld);
		}

		character.SetupProperty(x => x.CurrentProject);
		return character;
	}

	private static Mock<IProjectLabourRequirement> Labour(long id, string name)
	{
		var labour = new Mock<IProjectLabourRequirement>();
		labour.SetupGet(x => x.Id).Returns(id);
		labour.SetupGet(x => x.Name).Returns(name);
		labour.SetupGet(x => x.MaximumSimultaneousWorkers).Returns(1);
		labour.Setup(x => x.CharacterIsQualified(It.IsAny<ICharacter>())).Returns(true);
		return labour;
	}

	private sealed class TestActiveProject : ActiveProject
	{
		public TestActiveProject(IProject project, ICharacter owner, long id) : base(project)
		{
			_characterOwner = owner;
			_characterOwnerId = owner.Id;
			SetIDFromDatabase(new ActiveProjectModel { Id = id });
			IdInitialised = true;
		}

		public int FulfilLabourCalls { get; private set; }
		public int LeaveCalls { get; private set; }

		public override void Cancel(ICharacter actor)
		{
		}

		public override bool FulfilLabour(IProjectLabourRequirement labour, double progress)
		{
			FulfilLabourCalls++;
			_labourProgress[labour] += progress;
			return false;
		}

		public override void FulfilMaterial(IProjectMaterialRequirement material, double progress)
		{
			_materialProgress[material] += progress;
		}

		public override void Join(ICharacter actor, IProjectLabourRequirement labour)
		{
			_activeLabour.Add((actor, labour));
			actor.CurrentProject = (this, labour);
		}

		public override void Leave(ICharacter actor)
		{
			LeaveCalls++;
			_activeLabour.RemoveAll(x => x.Character == actor);
			actor.CurrentProject = (null, null);
		}

		public override string ProjectsCommandOutput(ICharacter actor)
		{
			return Name;
		}

		protected override void DatabaseInsert(ActiveProjectModel project)
		{
		}
	}

	private sealed class TestActiveLocalProject : ActiveLocalProject
	{
		public TestActiveLocalProject(IProject project, ICharacter owner) : base(project, owner)
		{
		}

		public void PopulateDatabaseModel(ActiveProjectModel project)
		{
			base.DatabaseInsert(project);
		}
	}
}
