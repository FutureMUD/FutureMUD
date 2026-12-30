using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Arenas;
using MudSharp.RPG.Knowledge;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Decorators;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Character.Name;
using MudSharp.Commands.Modules;
using MudSharp.Community;
using MudSharp.Community.Boards;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Property;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.Movement;
using MudSharp.NPC.AI;
using MudSharp.NPC;
using MudSharp.Commands.Helpers;
using MudSharp.PerceptionEngine;
using MudSharp.Framework.Revision;
using MudSharp.FutureProg;
using MudSharp.Work.Crafts;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Employment;

[TestClass]
[DoNotParallelize]
public class EmploymentWorkerAITests
{
	private delegate bool TryGetBaseCurrencyCallback(string pattern, out decimal amount);

	[TestMethod]
	public void EmploymentWorkerAI_LoadsAndSavesXmlConfiguration()
	{
		var currency = Currency();
		var gameworld = Gameworld(currencies: [currency.Object]);
		var ai = LoadAI(gameworld.Object, """
		                                  <Definition>
		                                    <Currency>1</Currency>
		                                    <ReservationWage>12.5</ReservationWage>
		                                    <MaxPathRange>25</MaxPathRange>
		                                    <SearchEnabled>false</SearchEnabled>
		                                    <UnemployedStasis>true</UnemployedStasis>
		                                    <TaskingEnabled>true</TaskingEnabled>
		                                    <SearchCadenceMinutes>3</SearchCadenceMinutes>
		                                    <MaximumUnpaidOverdueDays>5</MaximumUnpaidOverdueDays>
		                                    <HostTypeFilter>Bank</HostTypeFilter>
		                                    <AcceptedPaymentMethods>
		                                      <Method>Cash</Method>
		                                      <Method>EmployeeBankAccount</Method>
		                                    </AcceptedPaymentMethods>
		                                    <Capabilities>
		                                      <Capability>CanDeliverItems</Capability>
		                                      <Capability>CanUseBankAccount</Capability>
		                                    </Capabilities>
		                                  </Definition>
		                                  """);

		Assert.AreEqual(12.5M, ai.ReservationWage);
		Assert.AreSame(currency.Object, ai.Currency);
		Assert.AreEqual(25u, ai.MaxPathRange);
		Assert.IsFalse(ai.SearchEnabled);
		Assert.IsTrue(ai.UnemployedStasis);
		Assert.IsTrue(ai.TaskingEnabled);
		Assert.AreEqual(TimeSpan.FromMinutes(3), ai.SearchCadence);
		Assert.AreEqual(5, ai.MaximumUnpaidOverdueDays);
		Assert.AreEqual(EmploymentHostType.Bank, ai.HostTypeFilter);
		Assert.IsTrue(ai.AcceptedPaymentMethods.Contains(PaymentMethodKind.EmployeeBankAccount));
		Assert.IsTrue(ai.Capabilities.Contains(EmploymentAICapability.CanUseBankAccount));

		var xml = SaveXml(ai);

		StringAssert.Contains(xml, "<Currency>1</Currency>");
		StringAssert.Contains(xml, "<UnemployedStasis>true</UnemployedStasis>");
		StringAssert.Contains(xml, "EmployeeBankAccount");
		StringAssert.Contains(xml, "CanUseBankAccount");
		StringAssert.Contains(xml, "<MaximumUnpaidOverdueDays>5</MaximumUnpaidOverdueDays>");
		StringAssert.Contains(xml, "<HostTypeFilter>Bank</HostTypeFilter>");
	}

	[TestMethod]
	public void EmploymentWorkerAI_BuilderCommandsValidateEnumPaymentAndCapabilityInput()
	{
		var currency = Currency();
		var gameworld = Gameworld(currencies: [currency.Object]);
		var ai = LoadAI(gameworld.Object);
		var actor = Character(1, "Builder", gameworld.Object, Room(10, "workshop").Object).Object;

		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("currency test dollars")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("wage 15.5")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("payment employeebankaccount")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("capability canusebankaccount")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("host stable")));
		Assert.AreEqual(EmploymentHostType.Stable, ai.HostTypeFilter);
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("host organisation")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("range 12")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("cadence 2")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("arrears 4")));
		Assert.IsFalse(ai.BuildingCommand(actor, new StringStack("capability notarealcapability")));

		Assert.AreEqual(15.5M, ai.ReservationWage);
		Assert.AreSame(currency.Object, ai.Currency);
		Assert.IsTrue(ai.AcceptedPaymentMethods.Contains(PaymentMethodKind.EmployeeBankAccount));
		Assert.IsTrue(ai.Capabilities.Contains(EmploymentAICapability.CanUseBankAccount));
		Assert.AreEqual(EmploymentHostType.Clan, ai.HostTypeFilter);
		Assert.AreEqual(12u, ai.MaxPathRange);
		Assert.AreEqual(TimeSpan.FromMinutes(2), ai.SearchCadence);
		Assert.AreEqual(4, ai.MaximumUnpaidOverdueDays);
	}

	[TestMethod]
	public void EmploymentWorkerAI_HospitalAliasesConfigureDoctorAndOrderlyWorkers()
	{
		var currency = Currency();
		var gameworld = Gameworld(currencies: [currency.Object]);
		var ai = LoadAI(gameworld.Object);
		var actor = Character(118, "Builder", gameworld.Object, Room(118, "clinic").Object).Object;

		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("capability doctor")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("capability orderly")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("host clinic")));

		Assert.IsTrue(ai.Capabilities.Contains(EmploymentAICapability.CanPerformMedicalServices));
		Assert.IsTrue(ai.Capabilities.Contains(EmploymentAICapability.CanPrepareHospitalSupplies));
		Assert.AreEqual(EmploymentHostType.Hospital, ai.HostTypeFilter);
	}

	[TestMethod]
	public void EmploymentWorkerAI_ManagerCapabilityGatesManagerOpeningsAndGoalEvaluation()
	{
		var currency = Currency();
		var workplace = Room(119, "office");
		var host = Shop(119, "managed shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var manager = Character(119, "Manager", gameworld.Object, workplace.Object).Object;
		var employee = Character(120, "Employee", gameworld.Object, workplace.Object).Object;
		var opening = host.State.CreateJobOpening(Opening(currency.Object, 20.0M, role: EmploymentRole.Manager), null);
		var ordinaryProfile = Profile(manager);
		var managerProfile = ordinaryProfile with
		{
			Capabilities = new HashSet<EmploymentAICapability>
			{
				EmploymentAICapability.CanDeliverItems,
				EmploymentAICapability.CanManageEmploymentHost
			}
		};

		Assert.IsFalse(EmploymentCandidateMatcher.IsMatch(opening, ordinaryProfile, out var reason));
		StringAssert.Contains(reason, nameof(EmploymentAICapability.CanManageEmploymentHost));
		Assert.IsTrue(EmploymentCandidateMatcher.IsMatch(opening, managerProfile, out reason), reason);

		host.State.Hire(manager, Offer(currency.Object, EmploymentRole.Manager), null);
		host.State.Hire(employee, Offer(currency.Object, EmploymentRole.Employee), null);
		var managerAi = LoadAI(gameworld.Object, """
		                                     <Definition>
		                                       <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
		                                       <Capabilities><Capability>CanManageEmploymentHost</Capability></Capabilities>
		                                     </Definition>
		                                     """);
		var ordinaryAi = LoadAI(gameworld.Object);

		Assert.IsTrue(managerAi.CanEvaluateManagerGoals(manager, host.Shop.Object));
		Assert.IsFalse(managerAi.CanEvaluateManagerGoals(employee, host.Shop.Object));
		Assert.IsFalse(ordinaryAi.CanEvaluateManagerGoals(manager, host.Shop.Object));

		RegisterWorkers(gameworld, (manager, managerAi));
		Assert.IsTrue(managerAi.CanContinueManagerWork(manager, host.Shop.Object));
		Mock.Get(manager).Setup(x => x.EffectsOfType<IPauseAIEffect>(null)).Returns([new Mock<IPauseAIEffect>().Object]);
		Assert.IsFalse(managerAi.CanContinueManagerWork(manager, host.Shop.Object));
		Mock.Get(manager).Setup(x => x.EffectsOfType<IPauseAIEffect>(null)).Returns([]);
		Mock.Get(manager).Setup(x => x.EffectsOfType<PerformanceClaimEffect>(null))
			.Returns([new PerformanceClaimEffect(manager, Guid.NewGuid())]);
		Assert.IsFalse(managerAi.CanContinueManagerWork(manager, host.Shop.Object));
	}

	[TestMethod]
	public void EmploymentWorkerAI_ManagerBuilderAliasAddsManagerCapability()
	{
		var currency = Currency();
		var gameworld = Gameworld(currencies: [currency.Object]);
		var ai = LoadAI(gameworld.Object);
		var actor = Character(121, "Builder", gameworld.Object, Room(121, "office").Object).Object;

		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("capability manager")));
		Assert.IsTrue(ai.Capabilities.Contains(EmploymentAICapability.CanManageEmploymentHost));
	}

	[TestMethod]
	public void EmploymentWorkerAI_NewBuilderDefaultsCurrencyAndClosesDoors()
	{
		var currency = Currency();
		var gameworld = Gameworld(currencies: [currency.Object]);

		var ai = CreateAI(gameworld.Object);

		Assert.AreSame(currency.Object, ai.Currency);
		Assert.IsTrue(ai.CloseDoorsBehind);
	}

	[TestMethod]
	public void EmploymentWorkerAI_UnemployedNpcAppliesForBestMatchingOpening()
	{
		var currency = Currency();
		var workplace = Room(20, "shopfront");
		var lowHost = Shop(1, "low shop", currency.Object, workplace.Object);
		var highHost = Shop(2, "high shop", currency.Object, workplace.Object);
		lowHost.State.CreateJobOpening(Opening(currency.Object, 5.0M), null);
		highHost.State.CreateJobOpening(Opening(currency.Object, 20.0M), null);
		var gameworld = Gameworld(shops: [lowHost.Shop.Object, highHost.Shop.Object], currencies: [currency.Object]);
		var worker = Character(2, "Worker", gameworld.Object, workplace.Object).Object;
		var ai = LoadAI(gameworld.Object, """
		                                  <Definition>
		                                    <ReservationWage>10</ReservationWage>
		                                    <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
		                                    <Capabilities><Capability>CanDeliverItems</Capability></Capabilities>
		                                  </Definition>
		                                  """);

		RegisterWorkers(gameworld, (worker, ai));
		EmploymentHiringPass.For(gameworld.Object).Run(gameworld.Object);

		Assert.AreEqual(0, lowHost.State.Applications.Count);
		Assert.AreEqual(1, highHost.State.Applications.Count);
		Assert.AreEqual(JobApplicationStatus.Pending, highHost.State.Applications.Single().Status);

	}

	[TestMethod]
	public void EmploymentWorkerAI_UnemployedNpcAppliesForClanOpeningAtHallRoom()
	{
		var currency = Currency();
		var workplace = Room(220, "guild hall");
		var host = Clan(220, "merchant league", currency.Object, workplace.Object);
		host.State.CreateJobOpening(Opening(currency.Object, 12.0M), null);
		var gameworld = Gameworld(clans: [host.Clan.Object], currencies: [currency.Object]);
		host.Clan.As<IHaveFuturemud>().SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		var worker = Character(221, "Worker", gameworld.Object, workplace.Object).Object;
		var ai = LoadAI(gameworld.Object, """
		                                  <Definition>
		                                    <ReservationWage>0</ReservationWage>
		                                    <HostTypeFilter>Clan</HostTypeFilter>
		                                    <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
		                                    <Capabilities><Capability>CanDeliverItems</Capability></Capabilities>
		                                  </Definition>
		                                  """);

		RegisterWorkers(gameworld, (worker, ai));
		EmploymentHiringPass.For(gameworld.Object).Run(gameworld.Object);

		Assert.AreEqual(1, host.State.Applications.Count);
		Assert.AreEqual(JobApplicationStatus.Pending, host.State.Applications.Single().Status);
	}

	[TestMethod]
	public void EmploymentWorkerAI_UnemployedNpcUsesRealSkillKnowledgeAndTagRequirements()
	{
		var currency = Currency();
		var workplace = Room(23, "guild shop");
		var host = Shop(23, "guild shop", currency.Object, workplace.Object);
		var requirements = new JobRequirementSet(
			[new SkillRequirement("haggling", 25.0)],
			[new KnowledgeRequirement("market law")],
			[new AICapabilityRequirement(EmploymentAICapability.CanPurchaseCommodities)],
			[new TagRequirement("trait:haggling")]);
		host.State.CreateJobOpening(Opening(currency.Object, 20.0M, requirements), null);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(23, "Worker", gameworld.Object, workplace.Object);
		worker.SetupGet(x => x.CharacterTraits).Returns([Trait("Haggling", 50.0)]);
		worker.SetupGet(x => x.Knowledges).Returns([Knowledge("Market Law")]);
		var ai = LoadAI(gameworld.Object, """
		                                  <Definition>
		                                    <ReservationWage>10</ReservationWage>
		                                    <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
		                                    <Capabilities><Capability>CanPurchaseCommodities</Capability></Capabilities>
		                                  </Definition>
		                                  """);

		RegisterWorkers(gameworld, (worker.Object, ai));
		EmploymentHiringPass.For(gameworld.Object).Run(gameworld.Object);

		var application = host.State.Applications.Single();
		Assert.AreEqual(JobApplicationStatus.Pending, application.Status);
	}

	[TestMethod]
	public void PlayerOpening_UsesTheSkillsOwnDisplayedLevelAndRetainsNumericThresholds()
	{
		var currency = Currency();
		var room = Room(23, "workshop").Object;
		var host = Shop(23, "workshop", currency.Object, room);
		host.Shop.SetupGet(x => x.EmploymentHostName).Returns("workshop");
		var world = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var manager = Character(3, "Owner", world.Object, room);
		host.State.Hire(manager.Object, Offer(currency.Object, EmploymentRole.Proprietor, EmploymentAuthoritySet.All.Authorities), null);
		var skill = Trait("Metalcraft", 40);
		var ranges = new RankedRange<string>();
		ranges.Add("Apprentice", 0, 30);
		ranges.Add("Journeyman", 30, 60);
		ranges.Add("Grand Master", 60, 100);
		var decorator = new RangeDecorator(ranges, "(", ")", false, false, false);
		Mock.Get(skill.Definition).SetupGet(x => x.Decorator).Returns(decorator);
		Mock.Get(skill.Definition).SetupGet(x => x.Id).Returns(18);
		world.SetupGet(x => x.Traits).Returns(new All<ITraitDefinition> { skill.Definition });

		var service = new EmploymentCommandService();
		void Command(string text) => service.ExecuteForHost(manager.Object, host.Shop.Object,
			new StringStack($"openings {text}"));
		Command("criteria skill Metalcraft");
		Command("create crafter 10 skill Metalcraft Unknown");
		Command("preview crafter 10 skill Metalcraft Journeyman");
		Assert.IsEmpty(host.State.JobOpenings);
		Mock.Get(manager.Object.OutputHandler).Verify(x => x.Send(It.Is<string>(s =>
				s.Contains("Grand Master") && s.Contains("Apprentice")),
			It.IsAny<bool>(), It.IsAny<bool>()), Times.Exactly(2));
		Command("create crafter 10 skill Metalcraft \"Grand Master\"");
		var minimum = host.State.JobOpenings.Single().Requirements.Skills.Single().MinimumValue;
		Assert.AreEqual("(Journeyman)", decorator.Decorate(60.0));
		Assert.AreEqual("(Grand Master)", decorator.Decorate(minimum));
		Assert.AreEqual(60.0, Math.BitDecrement(minimum));
		Assert.IsTrue(EmploymentOpeningCriteria.TryMinimum(manager.Object, "Metalcraft", "30", out var numeric));
		Assert.AreEqual(30.0, numeric);
		Assert.IsTrue(EmploymentOpeningCriteria.TryMinimum(manager.Object, "Metalcraft", "apprentice", out var first));
		Assert.AreEqual(0.0, first);
	}

	[TestMethod]
	[DataRow("skill")]
	[DataRow("knowledge")]
	[DataRow("craft")]
	[DataRow("capability")]
	public void HiringPass_PlayerOpeningChecksCurrentQualificationsBeforeManagerApproval(string revoked)
	{
		var currency = Currency();
		var room = Room(23, "workshop").Object;
		var host = Shop(23, "workshop", currency.Object, room);
		host.Shop.SetupGet(x => x.EmploymentHostName).Returns("workshop");
		var world = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var manager = Character(3, "Owner", world.Object, room);
		host.State.Hire(manager.Object, Offer(currency.Object, EmploymentRole.Proprietor, EmploymentAuthoritySet.All.Authorities), null);
		var worker = Character(23, "Artisan", world.Object, room);
		var skill = Trait("Metalcraft", 38);
		Mock.Get(skill.Definition).SetupGet(x => x.Id).Returns(18);
		world.SetupGet(x => x.Traits).Returns(new All<ITraitDefinition> { skill.Definition });
		manager.SetupGet(x => x.Knowledges).Returns([Knowledge("Iron Working"), Knowledge("Iron Smelting")]);
		worker.SetupGet(x => x.CharacterTraits).Returns([skill]);
		worker.SetupGet(x => x.Knowledges).Returns([Knowledge("Iron Working")]);
		var craft = new Mock<ICraft>();
		craft.SetupGet(x => x.Id).Returns(60);
		craft.SetupGet(x => x.Name).Returns("Forge chisels");
		craft.SetupGet(x => x.CraftIsValid).Returns(true);
		craft.SetupGet(x => x.Status).Returns(RevisionStatus.Current);
		craft.Setup(x => x.AppearInCraftsList(It.IsAny<ICharacter>())).Returns(true);
		var access = new Mock<IFutureProg>();
		access.Setup(x => x.ExecuteBool(worker.Object)).Returns(true);
		craft.SetupGet(x => x.CanUseProg).Returns(access.Object);
		var crafts = new RevisableAll<ICraft>();
		crafts.Add(craft.Object);
		world.SetupGet(x => x.Crafts).Returns(crafts);
		var ai = LoadAI(world.Object, """
			<Definition>
			  <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
			  <Capabilities><Capability>CanCraft</Capability></Capabilities>
			</Definition>
			""");
		RegisterWorkers(world, (worker.Object, ai));
		var service = new EmploymentCommandService();
		void Command(string text) => service.ExecuteForHost(manager.Object, host.Shop.Object,
			new StringStack($"openings {text}"));
		const string terms = "crafter 10 2 skill Metal 38 knowledge \"Iron Working\" craft \"Forge chisels\"";
		Command("create crafter 10 skill Metal -1");
		Command("create crafter 10 skill Metal NaN");
		Command("create crafter 10 knowledge Iron");
		Command("create crafter 10 craft Unknown");
		Command($"create {terms} skill Metalcraft 5");
		Command($"preview {terms}");
		Assert.IsEmpty(host.State.JobOpenings);
		Mock.Get(manager.Object.OutputHandler).Verify(x => x.Send(It.Is<string>(s =>
				s.Contains("Metalcraft") && s.Contains("Forge chisels") && s.Contains("Iron Working")),
			It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
		Command($"create {terms}");
		var opening = host.State.JobOpenings.Single();
		Assert.AreEqual(2, opening.MaxPositions);
		Assert.AreEqual(60L, opening.Requirements.Crafts.Single().CraftId);
		Assert.AreEqual("Metalcraft", opening.Requirements.Skills.Single().SkillName);
		Assert.AreEqual("Iron Working", opening.Requirements.Knowledges.Single().KnowledgeName);
		EmploymentHiringPass.For(world.Object).Run(world.Object);
		var application = host.State.Applications.Single();
		Assert.AreEqual(JobApplicationStatus.Pending, application.Status);
		switch (revoked)
		{
			case "skill": worker.SetupGet(x => x.CharacterTraits).Returns([Trait("Metalcraft", 37)]); break;
			case "knowledge": worker.SetupGet(x => x.Knowledges).Returns([]); break;
			case "craft": access.Setup(x => x.ExecuteBool(worker.Object)).Returns(false); break;
			case "capability": worker.As<INPC>().SetupGet(x => x.AIs).Returns([LoadAI(world.Object)]); break;
		}
		Assert.ThrowsExactly<InvalidOperationException>(() => host.State.AcceptApplication(application, manager.Object));
		Assert.AreEqual(JobApplicationStatus.Pending, application.Status);
		Assert.IsFalse(host.State.EmploymentContracts.Any(x => x.Employee == worker.Object));
		worker.SetupGet(x => x.CharacterTraits).Returns([skill]);
		worker.SetupGet(x => x.Knowledges).Returns([Knowledge("Iron Working")]);
		worker.As<INPC>().SetupGet(x => x.AIs).Returns([ai]);
		access.Setup(x => x.ExecuteBool(worker.Object)).Returns(true);
		host.State.AcceptApplication(application, manager.Object);
		Assert.AreEqual(JobApplicationStatus.Accepted, application.Status);
		Assert.AreSame(worker.Object, host.State.EmploymentContracts.Single(x => x.Employee == worker.Object).Employee);
	}

	[TestMethod]
	public void EmploymentWorkerAI_RanksOpeningsByNormalisedEffectivePay()
	{
		var currency = Currency();
		var workplace = Room(24, "market");
		var hourlyHost = Shop(24, "hourly shop", currency.Object, workplace.Object);
		var weeklyHost = Shop(25, "weekly shop", currency.Object, workplace.Object);
		hourlyHost.State.CreateJobOpening(Opening(currency.Object, 20.0M, cadence: PayCadence.Hourly), null);
		weeklyHost.State.CreateJobOpening(Opening(currency.Object, 400.0M, cadence: PayCadence.Weekly), null);
		var gameworld = Gameworld(shops: [weeklyHost.Shop.Object, hourlyHost.Shop.Object], currencies: [currency.Object]);
		var worker = Character(24, "Worker", gameworld.Object, workplace.Object).Object;
		var ai = LoadAI(gameworld.Object, """
		                                  <Definition>
		                                    <ReservationWage>0</ReservationWage>
		                                    <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
		                                    <Capabilities><Capability>CanDeliverItems</Capability></Capabilities>
		                                  </Definition>
		                                  """);

		RegisterWorkers(gameworld, (worker, ai));
		EmploymentHiringPass.For(gameworld.Object).Run(gameworld.Object);

		Assert.AreEqual(1, hourlyHost.State.Applications.Count);
		Assert.AreEqual(0, weeklyHost.State.Applications.Count);
	}

	[TestMethod]
	public void EmploymentHostState_PendingNpcApplicationEchoesToPresentManagersProprietorsAndAdmins()
	{
		var currency = Currency();
		var gameworld = Gameworld(currencies: [currency.Object]);
		var workplace = Room(22, "stable yard");
		var host = Stable(22, "echo stable", currency.Object, workplace.Object);
		var manager = Character(23, "Manager", gameworld.Object, workplace.Object).Object;
		var proprietor = Character(24, "Proprietor", gameworld.Object, workplace.Object).Object;
		var admin = Character(25, "Admin", gameworld.Object, workplace.Object, administrator: true).Object;
		var outsider = Character(26, "Outsider", gameworld.Object, workplace.Object).Object;
		var applicant = Character(27, "Applicant", gameworld.Object, workplace.Object).Object;
		host.State.Hire(manager, Offer(currency.Object, EmploymentRole.Manager), null);
		host.State.Hire(proprietor, Offer(currency.Object, EmploymentRole.Proprietor), null);
		workplace.SetupGet(x => x.Characters).Returns([manager, proprietor, admin, outsider]);
		var opening = host.State.CreateJobOpening(Opening(currency.Object, 10.0M), null);

		host.State.Apply(opening, Profile(applicant));

		foreach (var observer in new[] { manager, proprietor, admin })
		{
			Mock.Get(observer.OutputHandler).Verify(x => x.Send(
				It.Is<string>(text => text.Contains("has applied for the")),
				It.IsAny<bool>(),
				It.IsAny<bool>()), Times.Once);
		}

		Mock.Get(outsider.OutputHandler).Verify(x => x.Send(
			It.Is<string>(text => text.Contains("has applied for the")),
			It.IsAny<bool>(),
			It.IsAny<bool>()), Times.Never);
		gameworld.Verify(x => x.DebugMessage(It.Is<string>(text => text.Contains("submitted pending application"))),
			Times.AtLeastOnce);
	}

	[TestMethod]
	public void EmploymentWorkerAI_RejectedApplicationToFullOpeningCanApplyToSecondOpeningSameRole()
	{
		var currency = Currency();
		var workplace = Room(21, "stable yard");
		var host = Stable(21, "busy stable", currency.Object, workplace.Object);
		var gameworld = Gameworld(stables: [host.Stable.Object], currencies: [currency.Object]);
		var worker = Character(21, "Amos", gameworld.Object, workplace.Object).Object;
		var hiredWorker = Character(22, "Stryder", gameworld.Object, workplace.Object).Object;
		var manager = Character(23, "Manager", gameworld.Object, workplace.Object).Object;
		host.State.Hire(manager, Offer(currency.Object, EmploymentRole.Manager, EmploymentAuthority.HireEmployees), null);
		var firstOpening = host.State.CreateJobOpening(Opening(currency.Object, 10.0M), null);
		var secondOpening = host.State.CreateJobOpening(Opening(currency.Object, 10.0M), null);
		var rejectedApplication = host.State.Apply(firstOpening, Profile(worker));
		var acceptedApplication = host.State.Apply(firstOpening, Profile(hiredWorker));
		host.State.AcceptApplication(acceptedApplication, manager);
		host.State.RejectApplication(rejectedApplication, manager, "Rejected by a manager.");
		var ai = LoadAI(gameworld.Object);

		RegisterWorkers(gameworld, (worker, ai));
		EmploymentHiringPass.For(gameworld.Object).Run(gameworld.Object);

		Assert.IsFalse(firstOpening.AcceptsApplications);
		Assert.IsTrue(secondOpening.AcceptsApplications);
		Assert.IsTrue(host.State.Applications.Any(x =>
			x.Candidate.Id == worker.Id &&
			x.Opening.Id == secondOpening.Id &&
			x.Status == JobApplicationStatus.Pending));
	}

	[TestMethod]
	public void EmploymentWorkerAI_SearchDoesNotLazyCreatePropertyHotelHosts()
	{
		var currency = Currency();
		var location = Room(25, "road");
		var property = new Mock<IProperty>();
		property.SetupGet(x => x.Id).Returns(25);
		property.SetupGet(x => x.Name).Returns("roadside inn");
		property.SetupGet(x => x.Hotel)
		        .Throws(new AssertFailedException("Worker AI scans must not touch IProperty.Hotel because it lazy-creates hotel roots."));
		var gameworld = Gameworld(properties: [property.Object], currencies: [currency.Object]);
		var worker = Character(25, "Worker", gameworld.Object, location.Object).Object;
		var ai = LoadAI(gameworld.Object);

		RegisterWorkers(gameworld, (worker, ai));
		EmploymentHiringPass.For(gameworld.Object).Run(gameworld.Object);

		property.VerifyGet(x => x.Hotel, Times.Never);
	}

	[TestMethod]
	public void HiringPass_DistributesPendingApplicationsAndRespectsMedicalQualifications()
	{
		var currency = Currency();
		var room = Room(10, "workplace").Object;
		var host = Shop(1, "employer", currency.Object, room);
		var world = Gameworld(shops: [host.Shop.Object]);
		var medical = host.State.CreateJobOpening(Opening(currency.Object, 30, role: EmploymentRole.MedicalWorker), null);
		var higher = host.State.CreateJobOpening(Opening(currency.Object, 20), null);
		var lower = host.State.CreateJobOpening(Opening(currency.Object, 10), null);
		var ai = LoadAI(world.Object);
		var doctorAi = LoadAI(world.Object);
		var first = Character(1, "first", world.Object, room).Object;
		var second = Character(2, "second", world.Object, room).Object;
		var doctor = Character(3, "doctor", world.Object, room).Object;
		doctorAi.BuildingCommand(doctor, new StringStack("capability doctor"));
		RegisterWorkers(world, (first, ai), (second, ai), (doctor, doctorAi));
		Assert.IsFalse(ai.HandleMinuteTick(first));
		Assert.AreEqual(0, host.State.Applications.Count);

		var pass = EmploymentHiringPass.For(world.Object);
		pass.Run(world.Object);
		pass.Run(world.Object);
		Assert.AreEqual(3, host.State.Applications.Count);
		Assert.IsTrue(host.State.Applications.All(x => x.Status == JobApplicationStatus.Pending));
		Assert.AreSame(doctor, host.State.Applications.Single(x => x.Opening == medical).Candidate);
		Assert.IsTrue(host.State.Applications.Any(x => x.Opening == higher));
		Assert.IsTrue(host.State.Applications.Any(x => x.Opening == lower));
		Assert.AreEqual(0, host.State.EmploymentContracts.Count);
	}

	[TestMethod]
	public void HiringPass_DormantNpcCanApplyAndWakesOnlyAfterApproval()
	{
		var currency = Currency();
		var room = Room(10, "yard");
		var host = Shop(1, "employer", currency.Object, room.Object);
		var world = Gameworld(shops: [host.Shop.Object]);
		var ai = LoadAI(world.Object);
		var worker = Character(2, "worker", world.Object, room.Object);
		var manager = Character(3, "admin", world.Object, room.Object, administrator: true).Object;
		Assert.IsFalse(ai.UnemployedStasis);
		Assert.IsTrue(ai.BuildingCommand(manager, new StringStack("stasis")));
		RegisterWorkers(world, (worker.Object, ai));
		worker.SetupGet(x => x.CharacterController).Returns(new NPCController());
		worker.Setup(x => x.Quit(true)).Callback(() =>
		{
			world.SetupGet(x => x.NPCs).Returns(new All<ICharacter>());
			worker.SetupGet(x => x.State).Returns(CharacterState.Awake | CharacterState.Stasis);
		}).Returns(true);
		var pass = EmploymentHiringPass.For(world.Object);
		pass.Run(world.Object);
		worker.Verify(x => x.Quit(true), Times.Once);
		Assert.IsTrue(worker.Object.AffectedBy<EmploymentStasisEffect>());
		host.State.CreateJobOpening(Opening(currency.Object, 20), null);
		pass.Run(world.Object);
		var application = host.State.Applications.Single();
		Assert.AreEqual(JobApplicationStatus.Pending, application.Status);
		room.Verify(x => x.Login(worker.Object), Times.Never);
		host.State.AcceptApplication(application, manager);
		pass.Run(world.Object);
		worker.Verify(x => x.SilentAssumeControl(worker.Object.CharacterController), Times.Once);
		world.Verify(x => x.Add(worker.Object, true), Times.Once);
		room.Verify(x => x.Login(worker.Object), Times.Once);
	}

	[TestMethod]
	public void ContractsAssign_RequiresAdminAndProtectsPaidPermanentWorkerFromArrears()
	{
		var currency = Currency();
		var room = Room(10, "workplace").Object;
		var host = Shop(1, "employer", currency.Object, room);
		var world = Gameworld(shops: [host.Shop.Object]);
		var worker = Character(2, "worker", world.Object, room).Object;
		var admin = Character(3, "admin", world.Object, room, administrator: true).Object;
		var ai = LoadAI(world.Object);
		ai.BuildingCommand(admin, new StringStack("capability doctor"));
		RegisterWorkers(world, (worker, ai));
		host.Shop.Setup(x => x.Hire(It.IsAny<ICharacter>(), It.IsAny<EmploymentOffer>(), It.IsAny<ICharacter?>()))
			.Returns((ICharacter employee, EmploymentOffer offer, ICharacter? issuer) => host.State.Hire(employee, offer, issuer));
		var service = new EmploymentCommandService();
		service.ExecuteForHost(worker, host.Shop.Object, new StringStack("contracts assign #2 MedicalWorker 10"));
		Assert.AreEqual(0, host.State.EmploymentContracts.Count);
		service.ExecuteForHost(admin, host.Shop.Object, new StringStack("contracts assign #2 MedicalWorker 10"));
		var contract = host.State.EmploymentContracts.Single();
		Assert.AreEqual(EmploymentDurationType.Permanent, contract.Duration.DurationType);
		Assert.AreEqual(PayCadence.Hourly, contract.Compensation.Cadence);
		Assert.IsTrue(contract.Authority.Contains(EmploymentAuthority.PerformMedicalServices));
		Assert.AreEqual(0, host.State.Applications.Count);
		AddPayable(host.State, contract, currency.Object, DateTimeOffset.UtcNow.AddDays(-8));
		ai.HandleMinuteTick(worker);
		Assert.AreEqual(EmploymentStatus.Active, contract.Status);
		Assert.IsTrue(host.State.Payroll.OutstandingLiabilitiesFor(worker).Any());
		host.State.Fire(contract, EmploymentTerminationReason.Fired, admin);
		Assert.AreEqual(EmploymentStatus.Ended, contract.Status);
	}

	[TestMethod]
	public void EmploymentWorkerAI_EmployedNpcTicksTowardStableWhenIdle()
	{
		var currency = Currency();
		var current = Room(40, "road");
		var workplace = Room(41, "stable");
		var stable = Stable(40, "task stable", currency.Object, workplace.Object);
		var gameworld = Gameworld(stables: [stable.Stable.Object], currencies: [currency.Object]);
		var worker = Character(40, "Worker", gameworld.Object, current.Object).Object;
		stable.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee), null);
		var ai = LoadAI(gameworld.Object);

		var acted = ai.HandleMinuteTick(worker);

		Assert.IsTrue(acted);
	}

	[TestMethod]
	public void EmploymentWorkerAI_QuitsWhenUnsettledPayrollExceedsOverdueTolerance()
	{
		var currency = Currency();
		var workplace = Room(42, "stable");
		var stable = Stable(42, "arrears stable", currency.Object, workplace.Object);
		var gameworld = Gameworld(stables: [stable.Stable.Object], currencies: [currency.Object]);
		var worker = Character(42, "Worker", gameworld.Object, workplace.Object).Object;
		var contract = stable.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee), null);
		AddPayable(stable.State, contract, currency.Object, DateTimeOffset.UtcNow.AddDays(-8));
		var ai = LoadAI(gameworld.Object, """
		                                  <Definition>
		                                    <MaximumUnpaidOverdueDays>7</MaximumUnpaidOverdueDays>
		                                    <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
		                                    <Capabilities><Capability>CanDeliverItems</Capability></Capabilities>
		                                  </Definition>
		                                  """);

		var acted = ai.HandleMinuteTick(worker);

		Assert.IsTrue(acted);
		Assert.AreEqual(EmploymentStatus.Ended, contract.Status);
		Assert.AreEqual(EmploymentTerminationReason.UnpaidWages, contract.EndReason);
		Assert.IsTrue(stable.State.EmploymentRegister.Entries.Any(x =>
			x.EntryType == EmploymentRegisterEntryType.EmployeeResignedUnpaid));
		gameworld.Verify(x => x.DebugMessage(It.Is<string>(text => text.Contains("unpaid wages"))),
			Times.AtLeastOnce);
	}

	[TestMethod]
	public void EmploymentWorkerAI_DoesNotQuitForAnotherEmployeesOverduePayroll()
	{
		var currency = Currency();
		var workplace = Room(142, "stable");
		var stable = Stable(142, "specific arrears stable", currency.Object, workplace.Object);
		var gameworld = Gameworld(stables: [stable.Stable.Object], currencies: [currency.Object]);
		var worker = Character(142, "Worker", gameworld.Object, workplace.Object).Object;
		var coworker = Character(143, "Coworker", gameworld.Object, workplace.Object).Object;
		var workerContract = stable.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee), null);
		var coworkerContract = stable.State.Hire(coworker, Offer(currency.Object, EmploymentRole.Employee), null);
		AddPayable(stable.State, coworkerContract, currency.Object, DateTimeOffset.UtcNow.AddDays(-8.0));
		var ai = LoadAI(gameworld.Object, """
		                                  <Definition>
		                                    <MaximumUnpaidOverdueDays>7</MaximumUnpaidOverdueDays>
		                                    <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
		                                    <Capabilities><Capability>CanDeliverItems</Capability></Capabilities>
		                                  </Definition>
		                                  """);

		ai.HandleMinuteTick(worker);

		Assert.AreEqual(EmploymentStatus.Active, workerContract.Status);
		Assert.IsNull(workerContract.EndReason);
		Assert.IsFalse(stable.State.EmploymentRegister.Entries.Any(x =>
			x.EntryType == EmploymentRegisterEntryType.EmployeeResignedUnpaid));
	}

	[TestMethod]
	public void EmploymentWorkerAI_MinuteTickDoesNotClaimReadyPayroll()
	{
		var currency = Currency();
		var workplace = Room(43, "stable");
		var stable = Stable(43, "claim stable", currency.Object, workplace.Object);
		var gameworld = Gameworld(stables: [stable.Stable.Object], currencies: [currency.Object]);
		var worker = Character(43, "Worker", gameworld.Object, workplace.Object).Object;
		var contract = stable.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee), null);
		AddPayable(stable.State, contract, currency.Object, DateTimeOffset.UtcNow.AddHours(-1),
			EmploymentPayableStatus.ReadyToClaim, PaymentMethodKind.EmployeeBankAccount);
		var ai = LoadAI(gameworld.Object);

		ai.HandleMinuteTick(worker);

		Assert.AreEqual(EmploymentPayableStatus.ReadyToClaim, stable.State.Payroll.Payables.Single().Status);
		Assert.IsTrue(ai.HandlesEvent(EventType.HourTick));
	}

	[TestMethod]
	public void EmploymentWorkerAI_HourTickClaimsReadyPayrollWhenIdleAtWorkplace()
	{
		var currency = Currency();
		var workplace = Room(44, "stable");
		var stable = Stable(44, "claim stable", currency.Object, workplace.Object);
		var gameworld = Gameworld(stables: [stable.Stable.Object], currencies: [currency.Object]);
		var worker = Character(44, "Worker", gameworld.Object, workplace.Object).Object;
		var contract = stable.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee), null);
		AddPayable(stable.State, contract, currency.Object, DateTimeOffset.UtcNow.AddHours(-1),
			EmploymentPayableStatus.ReadyToClaim, PaymentMethodKind.EmployeeBankAccount);
		var ai = LoadAI(gameworld.Object);

		var acted = ai.HandleEvent(EventType.HourTick, worker);

		Assert.IsTrue(acted);
		Assert.AreEqual(EmploymentPayableStatus.Claimed, stable.State.Payroll.Payables.Single().Status);
		Assert.IsTrue(stable.State.EmploymentRegister.Entries.Any(x =>
			x.EntryType == EmploymentRegisterEntryType.WageClaimed));
		gameworld.Verify(x => x.DebugMessage(It.Is<string>(text => text.Contains("claimed payroll payable"))),
			Times.AtLeastOnce);
	}

	[TestMethod]
	public void EmploymentWorkerAI_DoesNotClaimPayrollWhileAssignedTask()
	{
		var currency = Currency();
		var workplace = Room(45, "stable");
		var stable = Stable(45, "claim stable", currency.Object, workplace.Object);
		var gameworld = Gameworld(stables: [stable.Stable.Object], currencies: [currency.Object]);
		var worker = Character(45, "Worker", gameworld.Object, workplace.Object).Object;
		var contract = stable.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee), null);
		AddPayable(stable.State, contract, currency.Object, DateTimeOffset.UtcNow.AddHours(-1),
			EmploymentPayableStatus.ReadyToClaim, PaymentMethodKind.EmployeeBankAccount);
		var task = stable.State.TaskBoard.CreateActiveTask(
			"Stable task",
			new EmploymentActionPlan(new[] { new DeliverItemsActionStep(workplace.Object) }),
			null);
		((EmploymentActiveTask)task).Assign(worker);
		var ai = LoadAI(gameworld.Object);

		var result = ai.EvaluatePayrollClaim(worker);

		Assert.IsFalse(result.Acted);
		Assert.AreEqual(EmploymentPayableStatus.ReadyToClaim, stable.State.Payroll.Payables.Single().Status);
		StringAssert.Contains(result.Message, "middle of an employment task");
	}

	[TestMethod]
	public void ImpDebugPayrollClaimForcesEmploymentWorkerAiEvaluation()
	{
		var currency = Currency();
		var workplace = Room(46, "stable");
		var stable = Stable(46, "claim stable", currency.Object, workplace.Object);
		var gameworld = Gameworld(stables: [stable.Stable.Object], currencies: [currency.Object]);
		var worker = Character(46, "Worker", gameworld.Object, workplace.Object).Object;
		var admin = Character(47, "Admin", gameworld.Object, workplace.Object, administrator: true).Object;
		var contract = stable.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee), null);
		AddPayable(stable.State, contract, currency.Object, DateTimeOffset.UtcNow.AddHours(-1),
			EmploymentPayableStatus.ReadyToClaim, PaymentMethodKind.EmployeeBankAccount);
		var ai = LoadAI(gameworld.Object);

		var output = ImplementorModule.DebugForceEmploymentWorkerPayrollClaims([(worker, ai)], admin);

		Assert.AreEqual(EmploymentPayableStatus.Claimed, stable.State.Payroll.Payables.Single().Status);
		StringAssert.Contains(output, "Forced EmploymentWorkerAI payroll-claim evaluation");
		StringAssert.Contains(output, "Claimed");
	}

	[TestMethod]
	public void EmploymentWorkerAI_ClaimsAndAdvancesRetrievalDeliveryTaskWithoutBoardPosts()
	{
		var currency = Currency();
		var workplace = Room(30, "stockroom");
		var item = Item(300, "apple");
		var cellItems = new List<IGameItem> { item.Object };
		workplace.SetupGet(x => x.GameItems).Returns(() => cellItems);
		workplace.Setup(x => x.Extract(It.IsAny<IGameItem>()))
		         .Callback<IGameItem>(_ => cellItems.Clear());
		workplace.Setup(x => x.Insert(It.IsAny<IGameItem>(), It.IsAny<bool>()))
		         .Callback<IGameItem, bool>((target, _) => cellItems.Add(target));
		var host = Shop(3, "task shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(3, "Worker", gameworld.Object, workplace.Object).Object;
		host.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.ManageDeliveryRoutes), null);
		var task = host.State.TaskBoard.CreateActiveTask(
			"Move apples",
			new EmploymentActionPlan(new IEmploymentActionStep[]
			{
				new GetItemsByIdActionStep(1, [item.Object.Prototype.Id], [workplace.Object]),
				new DeliverItemsActionStep(workplace.Object)
			}),
			null);
		var ai = LoadAI(gameworld.Object);

		Assert.IsTrue(ai.HandleMinuteTick(worker));
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(EmploymentActionStepStatus.Completed, task.StepStates[0]);
		Assert.AreEqual(EmploymentActionStepStatus.Completed, task.StepStates[1]);
		Assert.AreEqual(1, cellItems.Count);
		Mock.Get(worker.Body).Verify(x => x.Drop(item.Object, 0, false, null, false), Times.Once);
		Assert.IsTrue(host.State.EmploymentRegister.Entries.Any(x =>
			x.EntryType == EmploymentRegisterEntryType.ActiveTaskAssigned));
		Assert.IsTrue(host.State.EmploymentRegister.Entries.Any(x =>
			x.EntryType == EmploymentRegisterEntryType.ActiveTaskCompleted));
		Assert.IsFalse(host.State.EmploymentRegister.Entries.Any(x =>
			x.EntryType == EmploymentRegisterEntryType.BoardPostCreated));
		Assert.AreEqual(0, host.State.Board.Posts.Count());
		gameworld.Verify(x => x.DebugMessage(It.Is<string>(text => text.Contains("claimed employment task"))),
			Times.AtLeastOnce);
		gameworld.Verify(x => x.DebugMessage(It.Is<string>(text => text.Contains("advanced task Move apples"))),
			Times.AtLeastOnce);
	}

	[TestMethod]
	public void EmploymentWorkerAI_FiveSecondTaskTickClaimsAndAdvancesReadyTask()
	{
		var currency = Currency();
		var workplace = Room(330, "stockroom");
		var item = Item(3300, "apple");
		var cellItems = new List<IGameItem> { item.Object };
		workplace.SetupGet(x => x.GameItems).Returns(() => cellItems);
		workplace.Setup(x => x.Extract(It.IsAny<IGameItem>()))
		         .Callback<IGameItem>(target => cellItems.RemoveAll(x => x.Id == target.Id));
		workplace.Setup(x => x.Insert(It.IsAny<IGameItem>(), It.IsAny<bool>()))
		         .Callback<IGameItem, bool>((target, _) => cellItems.Add(target));
		var host = Shop(330, "task shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(330, "Worker", gameworld.Object, workplace.Object).Object;
		host.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.ManageDeliveryRoutes), null);
		var task = host.State.TaskBoard.CreateActiveTask(
			"Move apples",
			new EmploymentActionPlan(new IEmploymentActionStep[]
			{
				new GetItemsByIdActionStep(1, [item.Object.Prototype.Id], [workplace.Object]),
				new DeliverItemsActionStep(workplace.Object)
			}),
			null);
		var ai = LoadAI(gameworld.Object);

		var acted = ai.HandleEvent(EventType.FiveSecondTick, worker);

		Assert.IsTrue(acted);
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(worker.Id, task.AssignedEmployee?.Id);
		Assert.AreEqual(EmploymentActionStepStatus.Completed, task.StepStates[0]);
		Assert.AreEqual(EmploymentActionStepStatus.Completed, task.StepStates[1]);
		Assert.IsTrue(ai.HandlesEvent(EventType.FiveSecondTick));
	}

	[TestMethod]
	public void EmploymentWorkerAI_FreesHandsWithInventoryPlanBeforeCollectingTaskItems()
	{
		var currency = Currency();
		var workplace = Room(33, "stockroom");
		var item = Item(333, "socks");
		var cellItems = new List<IGameItem> { item.Object };
		workplace.SetupGet(x => x.GameItems).Returns(() => cellItems);
		workplace.Setup(x => x.Extract(It.IsAny<IGameItem>()))
		         .Callback<IGameItem>(target => cellItems.RemoveAll(x => x.Id == target.Id));
		var host = Shop(33, "task shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(33, "Worker", gameworld.Object, workplace.Object).Object;
		worker.Body.Get(Item(334, "brush").Object);
		worker.Body.Get(Item(335, "ledger").Object);
		host.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.ManageDeliveryRoutes), null);
		var task = host.State.TaskBoard.CreateActiveTask(
			"Collect socks",
			new EmploymentActionPlan(new IEmploymentActionStep[]
			{
				new GetItemsByIdActionStep(1, [item.Object.Prototype.Id], [workplace.Object])
			}),
			null);
		var ai = LoadAI(gameworld.Object);

		Assert.IsTrue(ai.HandleMinuteTick(worker));

		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status, task.BlockedReason);
		Assert.AreEqual(EmploymentActionStepStatus.Completed, task.StepStates[0]);
		Assert.IsTrue(worker.Inventory.Any(x => x.Id == item.Object.Id));
		Assert.IsFalse(cellItems.Any(x => x.Id == item.Object.Id));
	}

	[TestMethod]
	public void EmploymentWorkerAI_BlocksDeliveryWhenTaskItemIsNoLongerCarried()
	{
		var currency = Currency();
		var workplace = Room(34, "stockroom");
		var item = Item(340, "socks");
		var cellItems = new List<IGameItem> { item.Object };
		workplace.SetupGet(x => x.GameItems).Returns(() => cellItems);
		workplace.Setup(x => x.Extract(It.IsAny<IGameItem>()))
		         .Callback<IGameItem>(target => cellItems.RemoveAll(x => x.Id == target.Id));
		workplace.Setup(x => x.Insert(It.IsAny<IGameItem>(), It.IsAny<bool>()))
		         .Callback<IGameItem, bool>((target, _) => cellItems.Add(target));
		var host = Shop(34, "task shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(34, "Worker", gameworld.Object, workplace.Object).Object;
		host.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.ManageDeliveryRoutes), null);
		var task = host.State.TaskBoard.CreateActiveTask(
			"Move socks",
			new EmploymentActionPlan(new IEmploymentActionStep[]
			{
				new GetItemsByIdActionStep(1, [item.Object.Prototype.Id], [workplace.Object]),
				new DeliverItemsActionStep(workplace.Object)
			}),
			null);
		var dispatcher = new EmploymentTaskDispatcher();
		var context = new EmploymentTaskContext(host.Shop.Object, usePhysicalItemMovement: true);
		var profile = Profile(worker);

		Assert.IsTrue(dispatcher.TryAssignTask(task, [profile], context, out var assignReason), assignReason);
		var collectResult = dispatcher.AdvanceTask(task, context);
		Assert.IsTrue(collectResult.Success, collectResult.Message);
		worker.Body.Take(item.Object);
		var deliverResult = dispatcher.AdvanceTask(task, context);

		Assert.IsFalse(deliverResult.Success);
		Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
		StringAssert.Contains(task.BlockedReason, "no longer carrying");
		Assert.AreEqual(EmploymentActionStepStatus.Blocked, task.StepStates[1]);
		Assert.IsFalse(cellItems.Any(x => x.Id == item.Object.Id));
	}

	[TestMethod]
	public void EmploymentWorkerAI_DoesNotRetryBlockedDeliveryOutsideHostLocations()
	{
		var currency = Currency();
		var workplace = Room(35, "stockroom");
		var destination = Room(36, "public lane");
		var item = Item(350, "socks");
		var cellItems = new List<IGameItem> { item.Object };
		workplace.SetupGet(x => x.GameItems).Returns(() => cellItems);
		workplace.Setup(x => x.Extract(It.IsAny<IGameItem>()))
		         .Callback<IGameItem>(target => cellItems.RemoveAll(x => x.Id == target.Id));
		var host = Shop(35, "task shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(35, "Worker", gameworld.Object, workplace.Object).Object;
		host.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.ManageDeliveryRoutes), null);
		var task = host.State.TaskBoard.CreateActiveTask(
			"Move socks",
			new EmploymentActionPlan(new IEmploymentActionStep[]
			{
				new GetItemsByIdActionStep(1, [item.Object.Prototype.Id], [workplace.Object]),
				new DeliverItemsActionStep(destination.Object)
			}),
			null);
		var dispatcher = new EmploymentTaskDispatcher();
		var context = new EmploymentTaskContext(host.Shop.Object, usePhysicalItemMovement: true);
		var profile = Profile(worker);

		Assert.IsTrue(dispatcher.TryAssignTask(task, [profile], context, out var assignReason), assignReason);
		Assert.IsTrue(dispatcher.AdvanceTask(task, context).Success);
		var blockedResult = dispatcher.AdvanceTask(task, context);

		Assert.IsFalse(blockedResult.Success);
		Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
		Assert.AreEqual(EmploymentActionStepStatus.Blocked, task.StepStates[1]);
		StringAssert.Contains(task.BlockedReason, "assigned work locations");
		Assert.IsTrue(worker.Inventory.Any(x => x.Id == item.Object.Id));
		gameworld.Invocations.Clear();

		var acted = LoadAI(gameworld.Object).HandleMinuteTick(worker);

		Assert.IsFalse(acted);
		Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
		Assert.AreEqual(EmploymentActionStepStatus.Blocked, task.StepStates[1]);
		Assert.IsTrue(worker.Inventory.Any(x => x.Id == item.Object.Id));
		gameworld.Verify(x => x.DebugMessage(It.Is<string>(text => text.Contains("advanced task Move socks"))),
			Times.Never);
	}

	[TestMethod]
	public void EmploymentWorkerAI_SoleProprietorEvaluatesIssuesAndCompletesTheirOwnStockTask()
	{
		var currency = Currency();
		var workplace = Room(132, "workshop");
		var item = Item(1302, "flour sack");
		var items = new List<IGameItem> { item.Object };
		workplace.SetupGet(x => x.GameItems).Returns(() => items);
		workplace.Setup(x => x.Extract(It.IsAny<IGameItem>())).Callback<IGameItem>(_ => items.Clear());
		var host = Shop(132, "bakery", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var owner = Character(132, "Baker", gameworld.Object, workplace.Object).Object;
		var authority = EmploymentAuthority.CreateManagerGoals | EmploymentAuthority.AssignTasks |
		                EmploymentAuthority.ManageStockRules | EmploymentAuthority.ManageDeliveryRoutes;
		host.State.Hire(owner, Offer(currency.Object, EmploymentRole.Proprietor, authority), null);
		var ai = LoadAI(gameworld.Object, """
			<Definition>
			  <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
			  <Capabilities>
			    <Capability>CanManageEmploymentHost</Capability>
			    <Capability>CanDeliverItems</Capability>
			  </Capabilities>
			</Definition>
			""");
		RegisterWorkers(gameworld, (owner, ai));
		var goal = host.State.ManagerGoalBoard.CreateGoal(new ManagerGoalDefinition(
			ManagerGoalType.MaintainMinimumStock,
			EmploymentAuthority.ManageDeliveryRoutes,
			new ManagerGoalConfiguration("Collect flour", new EmploymentActionPlan([
				new GetItemsByIdActionStep(1, [item.Object.Prototype.Id], [workplace.Object])
			])), 1, TimeSpan.FromHours(1)), owner);

		Assert.IsFalse(LoadAI(gameworld.Object).CanEvaluateManagerGoals(owner, host.Shop.Object));
		Assert.IsTrue(ai.CanContinueManagerWork(owner, host.Shop.Object));
		Assert.IsTrue(ai.HandleMinuteTick(owner));
		var task = host.State.TaskBoard.ActiveTasks.Single();
		Assert.AreEqual(goal.Id, task.SourceGoalId);
		Assert.AreEqual(owner.Id, task.AssignedEmployee?.Id);
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(1, host.State.EmploymentContracts.Count());
		Assert.IsEmpty(items);
	}

	[TestMethod]
	public void EmploymentWorkerAI_EvaluatesScheduledRulesBeforeClaimingTasks()
	{
		var currency = Currency();
		var workplace = Room(32, "stockroom");
		var item = Item(302, "crate");
		var cellItems = new List<IGameItem> { item.Object };
		workplace.SetupGet(x => x.GameItems).Returns(() => cellItems);
		workplace.Setup(x => x.Extract(It.IsAny<IGameItem>()))
		         .Callback<IGameItem>(_ => cellItems.Clear());
		var host = Shop(32, "task shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(32, "Worker", gameworld.Object, workplace.Object).Object;
		host.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.ManageDeliveryRoutes), null);
		host.State.TaskBoard.CreateScheduledRule(
			"Move crates",
			"move-crates",
			[],
			new EmploymentActionPlan(new IEmploymentActionStep[]
			{
				new GetItemsByIdActionStep(1, [item.Object.Prototype.Id], [workplace.Object])
			}),
			TimeSpan.FromHours(1),
			null);
		var ai = LoadAI(gameworld.Object);

		Assert.IsTrue(ai.HandleMinuteTick(worker));

		var task = host.State.TaskBoard.ActiveTasks.Single();
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(worker.Id, task.AssignedEmployee?.Id);
		Assert.IsTrue(host.State.EmploymentRegister.Entries.Any(x =>
			x.EntryType == EmploymentRegisterEntryType.ScheduledRuleEvaluated));
		Assert.IsTrue(host.State.EmploymentRegister.Entries.Any(x =>
			x.EntryType == EmploymentRegisterEntryType.ActiveTaskAssigned));
	}

	[TestMethod]
	public void EmploymentWorkerAI_DoesNotBlockTasksWhenThisWorkerIsIneligible()
	{
		var currency = Currency();
		var workplace = Room(31, "stockroom");
		var item = Item(301, "crate");
		var host = Shop(31, "task shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(31, "Worker", gameworld.Object, workplace.Object).Object;
		host.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.ManageDeliveryRoutes), null);
		var task = host.State.TaskBoard.CreateActiveTask(
			"Move crates",
			new EmploymentActionPlan(new IEmploymentActionStep[]
			{
				new GetItemsByIdActionStep(1, [item.Object.Prototype.Id], [workplace.Object])
			}),
			null);
		var ai = LoadAI(gameworld.Object, """
		                                  <Definition>
		                                    <ReservationWage>0</ReservationWage>
		                                    <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
		                                    <Capabilities><Capability>CanPostToBoard</Capability></Capabilities>
		                                  </Definition>
		                                  """);

		var acted = ai.HandleMinuteTick(worker);

		Assert.IsFalse(acted);
		Assert.AreEqual(EmploymentTaskStatus.Pending, task.Status);
		Assert.IsNull(task.AssignedEmployee);
		Assert.IsFalse(host.State.EmploymentRegister.Entries.Any(x =>
			x.EntryType == EmploymentRegisterEntryType.ActiveTaskBlocked));
		gameworld.Verify(x => x.DebugMessage(It.Is<string>(text => text.Contains("missing"))),
			Times.AtLeastOnce);
	}

	[TestMethod]
	public void EmploymentWorkerAI_RestaurantArrivalWaitsForServiceOnlyAtTheAssignedHost()
	{
		var currency = Currency();
		var front = Room(37, "dining room").Object;
		var kitchen = Room(38, "kitchen").Object;
		var inn = new Mock<IRestaurant>();
		inn.SetupGet(x => x.Id).Returns(42);
		inn.SetupGet(x => x.EmploymentHostType).Returns(EmploymentHostType.Shop);
		inn.SetupGet(x => x.ShopfrontRooms).Returns([front]);
		var state = new EmploymentHostState(inn.Object);
		inn.SetupGet(x => x.Employment).Returns(state);
		inn.SetupGet(x => x.TaskBoard).Returns(state.TaskBoard);
		inn.SetupGet(x => x.EmploymentContracts).Returns(() => state.EmploymentContracts);
		var world = Gameworld(shops: [inn.Object], currencies: [currency.Object]);
		var server = Character(39, "Server", world.Object, kitchen);
		state.Hire(server.Object, Offer(currency.Object, EmploymentRole.Server, EmploymentAuthority.ManageDeliveryRoutes), null);
		var ai = LoadAI(world.Object);
		RestaurantServiceTrip? trip = new(server.Object, inn.Object.Id);
		server.Setup(x => x.AffectedBy(It.IsAny<Predicate<RestaurantServiceTrip>>()))
			.Returns((Predicate<RestaurantServiceTrip> matches) => trip is not null && matches(trip));

		Assert.IsNull(ai.ResolvePathTarget(server.Object), "Allow the server to collect a prepared dish before returning.");
		trip = new RestaurantServiceTrip(server.Object, 99);
		Assert.AreSame(front, ai.ResolvePathTarget(server.Object), "A trip at another restaurant cannot block this host.");
		trip = null;
		Assert.AreSame(front, ai.ResolvePathTarget(server.Object), "Once the trip ends the normal workplace applies again.");
	}

	[TestMethod]
	public void EmploymentWorkerAI_LongPlanYieldsAndContinuesWithoutReplayingEarlierSteps()
	{
		var currency = Currency();
		var workplace = Room(37, "office");
		var host = Shop(37, "priority shop", currency.Object, workplace.Object);
		var world = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(37, "Worker", world.Object, workplace.Object).Object;
		host.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.AssignTasks), null);
		var task = host.State.TaskBoard.CreateActiveTask("reports", new EmploymentActionPlan(
			Enumerable.Range(0, 12).Select(i => new CataloguedActionShellStep("report", $"report {i}"))), null);
		var ai = LoadAI(world.Object);

		Assert.IsTrue(ai.HandleTaskTick(worker));
		var first = task.StepStates.Count(x => x == EmploymentActionStepStatus.Completed);
		Assert.IsTrue(first is >= 1 and <= 8);
		Assert.AreEqual(EmploymentTaskStatus.InProgress, task.Status);
		for (var i = 0; i < 12 && task.Status != EmploymentTaskStatus.Completed; i++)
		{
			Assert.IsTrue(ai.HandleTaskTick(worker), task.BlockedReason);
		}

		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(12, host.State.EmploymentRegister.Entries.Count(x =>
			x.EntryType == EmploymentRegisterEntryType.ActionStepCompleted && x.CorrelationId == task.CorrelationId));
	}

	[TestMethod]
	public void EmploymentWorkerAI_ClaimsHighestPriorityPendingTaskBeforeAlphabeticalTask()
	{
		var currency = Currency();
		var workplace = Room(37, "office");
		var host = Shop(37, "priority shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [host.Shop.Object], currencies: [currency.Object]);
		var worker = Character(37, "Worker", gameworld.Object, workplace.Object).Object;
		host.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.AssignTasks), null);
		var low = host.State.TaskBoard.CreateActiveTask(
			"a low priority report",
			new EmploymentActionPlan([new CataloguedActionShellStep("report", "low priority report")]),
			null,
			priority: 1);
		var high = host.State.TaskBoard.CreateActiveTask(
			"z high priority report",
			new EmploymentActionPlan([new CataloguedActionShellStep("report", "high priority report")]),
			null,
			priority: 10);
		var ai = LoadAI(gameworld.Object);

		Assert.IsTrue(ai.HandleMinuteTick(worker));

		Assert.AreEqual(EmploymentTaskStatus.Completed, high.Status, high.BlockedReason);
		Assert.AreEqual(worker.Id, high.AssignedEmployee?.Id);
		Assert.AreEqual(EmploymentTaskStatus.Pending, low.Status, low.BlockedReason);
		Assert.IsNull(low.AssignedEmployee);
	}

	[TestMethod]
	public void EmploymentWorkerAI_UnavailableWatchDoesNotStarveOtherEmployment()
	{
		var currency = Currency();
		var workplace = Room(38, "office");
		var door = Shop(38, "door", currency.Object, workplace.Object);
		var office = Shop(39, "office", currency.Object, workplace.Object);
		var world = Gameworld(shops: [door.Shop.Object, office.Shop.Object], currencies: [currency.Object]);
		var worker = Character(38, "Worker", world.Object, workplace.Object).Object;
		foreach (var employer in new[] { door.State, office.State })
		{
			employer.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.AssignTasks), null);
		}

		var instruction = new WatchInstruction(33, 3, 1894);
		var watch = door.State.TaskBoard.CreateActiveTask("Unavailable watch",
			new EmploymentActionPlan([new StandWatchActionStep(instruction)]), null,
			idempotencyKey: instruction.Key, priority: 50);
		var report = office.State.TaskBoard.CreateActiveTask("Inspection report",
			new EmploymentActionPlan([new CataloguedActionShellStep("report", "inspection report")]), null,
			priority: 1);

		Assert.IsTrue(LoadAI(world.Object).HandleTaskTick(worker));
		Assert.AreEqual(EmploymentTaskStatus.Completed, report.Status, report.BlockedReason);
		Assert.AreEqual(EmploymentTaskStatus.Pending, watch.Status);
		Assert.IsNull(watch.AssignedEmployee);
	}

	[TestMethod]
	public void EmploymentWorkerAI_ChoosesHigherPriorityPendingTaskAcrossActiveHosts()
	{
		var currency = Currency();
		var workplace = Room(38, "office");
		var lowHost = Shop(38, "alpha shop", currency.Object, workplace.Object);
		var highHost = Shop(39, "zeta shop", currency.Object, workplace.Object);
		var gameworld = Gameworld(shops: [lowHost.Shop.Object, highHost.Shop.Object], currencies: [currency.Object]);
		var worker = Character(38, "Worker", gameworld.Object, workplace.Object).Object;
		lowHost.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.AssignTasks), null);
		highHost.State.Hire(worker, Offer(currency.Object, EmploymentRole.Employee, EmploymentAuthority.AssignTasks), null);
		var low = lowHost.State.TaskBoard.CreateActiveTask(
			"a low priority report",
			new EmploymentActionPlan([new CataloguedActionShellStep("report", "low priority report")]),
			null,
			priority: 1);
		var high = highHost.State.TaskBoard.CreateActiveTask(
			"z high priority report",
			new EmploymentActionPlan([new CataloguedActionShellStep("report", "high priority report")]),
			null,
			priority: 10);
		var ai = LoadAI(gameworld.Object);

		Assert.IsTrue(ai.HandleMinuteTick(worker));

		Assert.AreEqual(EmploymentTaskStatus.Completed, high.Status, high.BlockedReason);
		Assert.AreEqual(worker.Id, high.AssignedEmployee?.Id);
		Assert.AreEqual(EmploymentTaskStatus.Pending, low.Status, low.BlockedReason);
		Assert.IsNull(low.AssignedEmployee);
	}

	[TestMethod]
	public void EmploymentWorkerAI_DoesNotExposeLegacyJobApis()
	{
		var forbidden = new[] { typeof(IJobListing), typeof(IActiveJob) };
		var exposedTypes = typeof(EmploymentWorkerAI)
		                   .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		                   .Where(x => !x.IsSpecialName)
		                   .SelectMany(x => x.GetParameters().Select(y => y.ParameterType).Append(x.ReturnType))
		                   .ToList();

		foreach (var type in exposedTypes)
		foreach (var forbiddenType in forbidden)
		{
			Assert.IsFalse(ContainsType(type, forbiddenType), $"{type} unexpectedly exposes {forbiddenType}.");
		}
	}

	private static void RegisterWorkers(Mock<IFuturemud> world, params (ICharacter Worker, EmploymentWorkerAI Ai)[] workers)
	{
		var npcs = new All<ICharacter>();
		foreach (var (worker, ai) in workers)
		{
			Mock.Get(worker).As<INPC>().SetupGet(x => x.AIs).Returns([ai]);
			npcs.Add(worker);
		}
		world.SetupGet(x => x.NPCs).Returns(npcs);
	}

	internal static EmploymentWorkerAI LoadAI(IFuturemud gameworld, string? xml = null)
	{
		var model = new MudSharp.Models.ArtificialIntelligence
		{
			Id = 1,
			Name = "worker",
			Type = "EmploymentWorker",
			Definition = xml ?? """
			                    <Definition>
			                      <ReservationWage>0</ReservationWage>
			                      <AcceptedPaymentMethods><Method>Cash</Method></AcceptedPaymentMethods>
			                      <Capabilities><Capability>CanDeliverItems</Capability></Capabilities>
			                    </Definition>
			                    """
		};
		return (EmploymentWorkerAI)Activator.CreateInstance(
			typeof(EmploymentWorkerAI),
			BindingFlags.Instance | BindingFlags.NonPublic,
			null,
			new object[] { model, gameworld },
			CultureInfo.InvariantCulture)!;
	}

	private static EmploymentWorkerAI CreateAI(IFuturemud gameworld)
	{
		return (EmploymentWorkerAI)Activator.CreateInstance(
			typeof(EmploymentWorkerAI),
			BindingFlags.Instance | BindingFlags.NonPublic,
			null,
			new object[] { gameworld, "worker", false },
			CultureInfo.InvariantCulture)!;
	}

	private static string SaveXml(EmploymentWorkerAI ai)
	{
		return (string)typeof(EmploymentWorkerAI)
		                .GetMethod("SaveToXml", BindingFlags.Instance | BindingFlags.NonPublic)!
		                .Invoke(ai, Array.Empty<object>())!;
	}

	private static (Mock<IShop> Shop, EmploymentHostState State) Shop(long id, string name, ICurrency currency,
		IRoom workplace)
	{
		var shop = new Mock<IShop>();
		var state = new EmploymentHostState(shop.Object);
		shop.SetupGet(x => x.Id).Returns(id);
		shop.SetupGet(x => x.Name).Returns(name);
		shop.SetupGet(x => x.FrameworkItemType).Returns("Shop");
		shop.SetupGet(x => x.Currency).Returns(currency);
		shop.SetupGet(x => x.CurrentLocations).Returns([workplace]);
		shop.SetupGet(x => x.EmploymentHostType).Returns(EmploymentHostType.Shop);
		shop.SetupGet(x => x.Employment).Returns(state);
		shop.SetupGet(x => x.EmploymentContracts).Returns(() => state.EmploymentContracts);
		shop.SetupGet(x => x.JobOpenings).Returns(() => state.JobOpenings);
		shop.SetupGet(x => x.TaskBoard).Returns(() => state.TaskBoard);
		shop.SetupGet(x => x.Payroll).Returns(() => state.Payroll);
		shop.SetupGet(x => x.EmploymentRegister).Returns(() => state.EmploymentRegister);
		shop.SetupGet(x => x.BusinessLedger).Returns(() => state.BusinessLedger);
		shop.SetupGet(x => x.Board).Returns(() => state.Board);
		shop.SetupGet(x => x.ManagerGoalBoard).Returns(() => state.ManagerGoalBoard);
		shop.Setup(x => x.HasAuthority(It.IsAny<ICharacter>(), It.IsAny<EmploymentAuthority>()))
		    .Returns((ICharacter actor, EmploymentAuthority authority) => state.HasAuthority(actor, authority));
		shop.Setup(x => x.Fire(It.IsAny<IEmploymentContract>(), It.IsAny<EmploymentTerminationReason>(),
			    It.IsAny<ICharacter?>()))
		    .Callback<IEmploymentContract, EmploymentTerminationReason, ICharacter?>((contract, reason, authorisedBy) =>
			    state.Fire(contract, reason, authorisedBy));
		return (shop, state);
	}

	private static (Mock<IStable> Stable, EmploymentHostState State) Stable(long id, string name, ICurrency currency,
		IRoom workplace)
	{
		var stable = new Mock<IStable>();
		var state = new EmploymentHostState(stable.Object);
		stable.SetupGet(x => x.Id).Returns(id);
		stable.SetupGet(x => x.Name).Returns(name);
		stable.SetupGet(x => x.FrameworkItemType).Returns("Stable");
		stable.SetupGet(x => x.Currency).Returns(currency);
		stable.SetupGet(x => x.Location).Returns(workplace);
		stable.SetupGet(x => x.EmploymentHostType).Returns(EmploymentHostType.Stable);
		stable.SetupGet(x => x.Employment).Returns(state);
		stable.SetupGet(x => x.EmploymentContracts).Returns(() => state.EmploymentContracts);
		stable.SetupGet(x => x.JobOpenings).Returns(() => state.JobOpenings);
		stable.SetupGet(x => x.TaskBoard).Returns(() => state.TaskBoard);
		stable.SetupGet(x => x.Payroll).Returns(() => state.Payroll);
		stable.SetupGet(x => x.EmploymentRegister).Returns(() => state.EmploymentRegister);
		stable.SetupGet(x => x.BusinessLedger).Returns(() => state.BusinessLedger);
		stable.SetupGet(x => x.Board).Returns(() => state.Board);
		stable.SetupGet(x => x.ManagerGoalBoard).Returns(() => state.ManagerGoalBoard);
		stable.Setup(x => x.HasAuthority(It.IsAny<ICharacter>(), It.IsAny<EmploymentAuthority>()))
		      .Returns((ICharacter actor, EmploymentAuthority authority) => state.HasAuthority(actor, authority));
		stable.Setup(x => x.Fire(It.IsAny<IEmploymentContract>(), It.IsAny<EmploymentTerminationReason>(),
			      It.IsAny<ICharacter?>()))
		      .Callback<IEmploymentContract, EmploymentTerminationReason, ICharacter?>((contract, reason, authorisedBy) =>
			      state.Fire(contract, reason, authorisedBy));
		return (stable, state);
	}

	private static (Mock<IClan> Clan, EmploymentHostState State) Clan(long id, string name, ICurrency currency,
		IRoom workplace)
	{
		var clan = new Mock<IClan>();
		var state = new EmploymentHostState(clan.Object);
		clan.SetupGet(x => x.Id).Returns(id);
		clan.SetupGet(x => x.Name).Returns(name);
		clan.SetupGet(x => x.FullName).Returns(name);
		clan.SetupGet(x => x.Alias).Returns(name);
		clan.SetupGet(x => x.Names).Returns([name]);
		clan.SetupGet(x => x.FrameworkItemType).Returns("Clan");
		clan.SetupGet(x => x.ClanHallRooms).Returns([workplace]);
		clan.SetupGet(x => x.ClanBankAccount).Returns((IBankAccount)null!);
		clan.SetupGet(x => x.EmploymentHostName).Returns(name);
		clan.SetupGet(x => x.EmploymentHostType).Returns(EmploymentHostType.Clan);
		clan.SetupGet(x => x.Employment).Returns(state);
		clan.SetupGet(x => x.EmploymentContracts).Returns(() => state.EmploymentContracts);
		clan.SetupGet(x => x.JobOpenings).Returns(() => state.JobOpenings);
		clan.SetupGet(x => x.TaskBoard).Returns(() => state.TaskBoard);
		clan.SetupGet(x => x.Payroll).Returns(() => state.Payroll);
		clan.SetupGet(x => x.EmploymentRegister).Returns(() => state.EmploymentRegister);
		clan.SetupGet(x => x.BusinessLedger).Returns(() => state.BusinessLedger);
		clan.SetupGet(x => x.Board).Returns(() => state.Board);
		clan.SetupGet(x => x.ManagerGoalBoard).Returns(() => state.ManagerGoalBoard);
		clan.SetupGet(x => x.Market).Returns((IMarket?)null);
		clan.Setup(x => x.HasAuthority(It.IsAny<ICharacter>(), It.IsAny<EmploymentAuthority>()))
		    .Returns((ICharacter actor, EmploymentAuthority authority) => state.HasAuthority(actor, authority));
		clan.Setup(x => x.Fire(It.IsAny<IEmploymentContract>(), It.IsAny<EmploymentTerminationReason>(),
			    It.IsAny<ICharacter?>()))
		    .Callback<IEmploymentContract, EmploymentTerminationReason, ICharacter?>((contract, reason, authorisedBy) =>
			    state.Fire(contract, reason, authorisedBy));
		return (clan, state);
	}

	private static Mock<IFuturemud> Gameworld(IEnumerable<IShop>? shops = null, IEnumerable<IStable>? stables = null,
		IEnumerable<IClan>? clans = null, IEnumerable<IProperty>? properties = null,
		IEnumerable<ICurrency>? currencies = null)
	{
		var gameworld = new Mock<IFuturemud>();
		var shopCollection = new All<IShop>();
		foreach (var shop in shops ?? [])
		{
			shopCollection.Add(shop);
		}

		var stableCollection = new All<IStable>();
		foreach (var stable in stables ?? [])
		{
			stableCollection.Add(stable);
		}

		var clanCollection = new All<IClan>();
		foreach (var clan in clans ?? [])
		{
			clanCollection.Add(clan);
		}

		var propertyCollection = new All<IProperty>();
		foreach (var property in properties ?? [])
		{
			propertyCollection.Add(property);
		}

		var currencyCollection = new All<ICurrency>();
		foreach (var currency in (currencies ?? shopCollection.Select(x => x.Currency).Concat(stableCollection.Select(x => x.Currency)))
		         .Where(x => x is not null)
		         .DistinctBy(x => x.Id))
		{
			currencyCollection.Add(currency);
		}

		gameworld.SetupGet(x => x.Shops).Returns(shopCollection);
		gameworld.SetupGet(x => x.AuctionHouses).Returns(new All<IAuctionHouse>());
		gameworld.SetupGet(x => x.CombatArenas).Returns(new All<ICombatArena>());
		gameworld.SetupGet(x => x.Banks).Returns(new All<IBank>());
		gameworld.SetupGet(x => x.Stables).Returns(stableCollection);
		gameworld.SetupGet(x => x.Clans).Returns(clanCollection);
		gameworld.SetupGet(x => x.Properties).Returns(propertyCollection);
		gameworld.SetupGet(x => x.Currencies).Returns(currencyCollection);
		gameworld.SetupGet(x => x.Tags).Returns(new All<ITag>());
		gameworld.Setup(x => x.GetStaticLong("DefaultCurrencyID"))
		         .Returns(() => currencyCollection.FirstOrDefault()?.Id ?? 0L);
		gameworld.SetupGet(x => x.SaveManager).Returns(new Mock<ISaveManager>().Object);
		return gameworld;
	}

	private static Mock<ICurrency> Currency()
	{
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Id).Returns(1);
		currency.SetupGet(x => x.Name).Returns("test dollars");
		currency.SetupGet(x => x.BaseCurrencyToGlobalBaseCurrencyConversion).Returns(1.0M);
		currency.Setup(x => x.Describe(It.IsAny<decimal>(), It.IsAny<CurrencyDescriptionPatternType>()))
		        .Returns((decimal amount, CurrencyDescriptionPatternType _) => $"{amount:N2} test dollars");
		currency.Setup(x => x.TryGetBaseCurrency(It.IsAny<string>(), out It.Ref<decimal>.IsAny))
		        .Returns(new TryGetBaseCurrencyCallback((string text, out decimal amount) =>
			        decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out amount)));
		return currency;
	}

	private static Mock<IRoom> Room(long id, string name)
	{
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Id).Returns(id);
		room.SetupGet(x => x.Name).Returns(name);
		room.SetupGet(x => x.Location).Returns(room.Object);
		room.SetupGet(x => x.GameItems).Returns(Array.Empty<IGameItem>());
		room.SetupGet(x => x.Characters).Returns(Array.Empty<ICharacter>());
		room.Setup(x => x.LayerGameItems(It.IsAny<RoomLayer>())).Returns((RoomLayer _) => room.Object.GameItems);
		room.Setup(x => x.GetFriendlyReference(It.IsAny<IPerceiver>())).Returns(name);
		return room;
	}

	private static Mock<IGameItem> Item(long id, string name)
	{
		var proto = new Mock<IGameItemProto>();
		proto.SetupGet(x => x.Id).Returns(id);
		proto.SetupGet(x => x.ShortDescription).Returns(name);
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Id).Returns(id);
		item.SetupGet(x => x.Name).Returns(name);
		item.SetupGet(x => x.Prototype).Returns(proto.Object);
		item.SetupGet(x => x.DeepItems).Returns(() => [item.Object]);
		item.SetupGet(x => x.Tags).Returns(Array.Empty<ITag>());
		item.Setup(x => x.Equals(It.IsAny<IGameItem>()))
		    .Returns((IGameItem other) => other is not null && other.Id == id);
		return item;
	}

	private static Mock<ICharacter> Character(long id, string name, IFuturemud gameworld, IRoom location,
		bool administrator = false)
	{
		var personalName = new Mock<IPersonalName>();
		personalName.Setup(x => x.GetName(It.IsAny<NameStyle>())).Returns(name);
		var body = new Mock<IBody>();
		var inventory = new List<IGameItem>();
		var grabOne = new Mock<IGrab>();
		var grabTwo = new Mock<IGrab>();
		var holdLocations = new IGrab[] { grabOne.Object, grabTwo.Object };
		var heldLocationByItem = new Dictionary<IGameItem, IBodypart>();
		void MarkHeld(IGameItem item)
		{
			if (inventory.All(x => x.Id != item.Id))
			{
				inventory.Add(item);
			}

			heldLocationByItem[item] = holdLocations.FirstOrDefault(x => heldLocationByItem.Values.All(y => y != x)) ?? holdLocations[0];
			Mock.Get(item).SetupGet(x => x.InInventoryOf).Returns(body.Object);
			location.Extract(item);
		}

		void MarkNotHeld(IGameItem item)
		{
			inventory.RemoveAll(x => x.Id == item.Id);
			heldLocationByItem.Remove(item);
			Mock.Get(item).SetupGet(x => x.InInventoryOf).Returns((IBody)null!);
		}

		body.SetupGet(x => x.HoldLocs).Returns(holdLocations);
		body.SetupGet(x => x.WieldLocs).Returns([]);
		body.SetupGet(x => x.HeldItems).Returns(() => inventory);
		body.SetupGet(x => x.HeldOrWieldedItems).Returns(() => inventory);
		body.SetupGet(x => x.WieldedItems).Returns([]);
		body.SetupGet(x => x.WornItems).Returns([]);
		body.Setup(x => x.LookText(It.IsAny<IPerceivable>(), It.IsAny<bool>())).Returns(name);
		body.SetupGet(x => x.DirectItems).Returns(() => inventory);
		body.SetupGet(x => x.ExternalItems).Returns(() => inventory);
		body.Setup(x => x.HeldItemsFor(It.IsAny<IBodypart>()))
		    .Returns((IBodypart part) => heldLocationByItem.Where(x => x.Value == part).Select(x => x.Key).ToList());
		body.Setup(x => x.WieldedItemsFor(It.IsAny<IBodypart>())).Returns([]);
		body.Setup(x => x.HoldOrWieldLocFor(It.IsAny<IGameItem>()))
		    .Returns((IGameItem item) => heldLocationByItem.TryGetValue(item, out var part) ? part : null!);
		body.Setup(x => x.CanUseBodypart(It.IsAny<IBodypart>())).Returns(CanUseBodypartResult.CanUse);
		body.Setup(x => x.CanGet(
			        It.IsAny<IGameItem>(),
			        It.IsAny<int>(),
			        It.IsAny<ItemCanGetIgnore>()))
		    .Returns(true);
		body.Setup(x => x.Get(
			        It.IsAny<IGameItem>(),
			        It.IsAny<int>(),
			        null,
			        It.IsAny<bool>(),
			        It.IsAny<ItemCanGetIgnore>()))
		    .Callback<IGameItem, int, IEmote?, bool, ItemCanGetIgnore>((item, _, _, _, _) =>
		    {
			    MarkHeld(item);
		    });
		body.As<IInventory>()
		    .Setup(x => x.Get(
			    It.IsAny<IGameItem>(),
			    It.IsAny<int>(),
			    null,
			    It.IsAny<bool>(),
			    It.IsAny<ItemCanGetIgnore>()))
		    .Callback<IGameItem, int, IEmote?, bool, ItemCanGetIgnore>((item, _, _, _, _) =>
		    {
			    MarkHeld(item);
		    });
		body.Setup(x => x.Take(It.IsAny<IGameItem>()))
		    .Callback<IGameItem>(MarkNotHeld);
		body.Setup(x => x.CanDrop(It.IsAny<IGameItem>(), It.IsAny<int>()))
		    .Returns(true);
		body.Setup(x => x.WhyCannotDrop(It.IsAny<IGameItem>(), It.IsAny<int>()))
		    .Returns("Cannot drop.");
		body.Setup(x => x.Drop(
			        It.IsAny<IGameItem>(),
			        It.IsAny<int>(),
			        It.IsAny<bool>(),
			        It.Is<IEmote?>(_ => true),
			        It.IsAny<bool>()))
		    .Callback<IGameItem, int, bool, IEmote?, bool>((item, _, _, _, _) =>
		    {
			    MarkNotHeld(item);
			    location.Insert(item, true);
		    });
		body.Setup(x => x.CanPut(
			        It.IsAny<IGameItem>(),
			        It.IsAny<IGameItem>(),
			        It.IsAny<ICharacter?>(),
			        It.IsAny<int>(),
			        It.IsAny<bool>()))
		    .Returns(true);
		body.Setup(x => x.WhyCannotPut(
			        It.IsAny<IGameItem>(),
			        It.IsAny<IGameItem>(),
			        It.IsAny<ICharacter?>(),
			        It.IsAny<int>(),
			        It.IsAny<bool>()))
		    .Returns("Cannot put.");
		body.Setup(x => x.Put(
			        It.IsAny<IGameItem>(),
			        It.IsAny<IGameItem>(),
			        It.IsAny<ICharacter?>(),
			        It.IsAny<int>(),
			        It.Is<IEmote?>(_ => true),
			        It.IsAny<bool>(),
			        It.IsAny<bool>()))
		    .Callback<IGameItem, IGameItem, ICharacter?, int, IEmote?, bool, bool>((item, _, _, _, _, _, _) =>
			    MarkNotHeld(item));
		var output = new Mock<IOutputHandler>();
		output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
		var account = new Mock<IAccount>();
		account.SetupGet(x => x.Culture).Returns(CultureInfo.InvariantCulture);
		var effects = new List<IEffect>();
		var character = new Mock<ICharacter>();
		character.As<INPC>();
		character.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		character.SetupGet(x => x.Id).Returns(id);
		character.SetupGet(x => x.Name).Returns(name);
		character.SetupGet(x => x.Gameworld).Returns(gameworld);
		character.SetupGet(x => x.CurrentName).Returns(personalName.Object);
		character.SetupGet(x => x.Body).Returns(body.Object);
		character.SetupGet(x => x.Location).Returns(location);
		character.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		character.SetupGet(x => x.Inventory).Returns(() => inventory);
		character.SetupGet(x => x.OutputHandler).Returns(output.Object);
		character.SetupGet(x => x.Account).Returns(account.Object);
		character.SetupGet(x => x.State).Returns(CharacterState.Awake);
		character.Setup(x => x.CanMove(It.IsAny<CanMoveFlags>())).Returns(CanMoveResponse.True);
		character.SetupGet(x => x.Effects).Returns(effects);
		character.Setup(x => x.AffectedBy<EmploymentStasisEffect>()).Returns(() => effects.OfType<EmploymentStasisEffect>().Any());
		character.Setup(x => x.AddEffect(It.IsAny<IEffect>()))
		         .Callback<IEffect>(effect => effects.Add(effect));
		character.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
		         .Callback<IEffect, TimeSpan>((effect, _) => effects.Add(effect));
		character.Setup(x => x.EffectsOfType<EmploymentWorkerTaskContextEffect>(
					It.IsAny<Predicate<EmploymentWorkerTaskContextEffect>?>()))
		         .Returns((Predicate<EmploymentWorkerTaskContextEffect>? predicate) =>
			         predicate is null
				         ? effects.OfType<EmploymentWorkerTaskContextEffect>()
				         : effects.OfType<EmploymentWorkerTaskContextEffect>().Where(x => predicate(x)));
		character.Setup(x => x.EffectsOfType<EmploymentWorkerHostEvaluationEffect>(
					It.IsAny<Predicate<EmploymentWorkerHostEvaluationEffect>?>()))
		         .Returns((Predicate<EmploymentWorkerHostEvaluationEffect>? predicate) =>
			         predicate is null
				         ? effects.OfType<EmploymentWorkerHostEvaluationEffect>()
				         : effects.OfType<EmploymentWorkerHostEvaluationEffect>().Where(x => predicate(x)));
		character.Setup(x => x.RemoveAllEffects<EmploymentWorkerTaskContextEffect>(
					It.IsAny<Predicate<EmploymentWorkerTaskContextEffect>?>(),
					It.IsAny<bool>()))
		         .Returns((Predicate<EmploymentWorkerTaskContextEffect>? predicate, bool _) =>
		         {
			         var removed = predicate is null
				         ? effects.OfType<EmploymentWorkerTaskContextEffect>().ToList()
				         : effects.OfType<EmploymentWorkerTaskContextEffect>().Where(x => predicate(x)).ToList();
			         foreach (var effect in removed)
			         {
				         effects.Remove(effect);
			         }

			         return removed.Any();
		         });
		character.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(administrator);
		character.Setup(x => x.HowSeen(
				It.IsAny<IPerceiver>(),
				It.IsAny<bool>(),
				It.IsAny<DescriptionType>(),
				It.IsAny<bool>(),
				It.IsAny<PerceiveIgnoreFlags>()))
		         .Returns(name);
		return character;
	}

	private static ITrait Trait(string name, double value, TraitType traitType = TraitType.Skill)
	{
		var definition = new Mock<ITraitDefinition>();
		definition.SetupGet(x => x.Name).Returns(name);
		definition.SetupGet(x => x.TraitType).Returns(traitType);
		definition.SetupGet(x => x.Hidden).Returns(false);
		var trait = new Mock<ITrait>();
		trait.SetupGet(x => x.Definition).Returns(definition.Object);
		trait.SetupGet(x => x.Value).Returns(value);
		trait.SetupGet(x => x.Hidden).Returns(false);
		return trait.Object;
	}

	private static IKnowledge Knowledge(string name)
	{
		var knowledge = new Mock<IKnowledge>();
		knowledge.SetupGet(x => x.Name).Returns(name);
		return knowledge.Object;
	}
	private static JobOpeningDefinition Opening(ICurrency currency, decimal amount,
		JobRequirementSet? requirements = null, PayCadence cadence = PayCadence.Hourly,
		EmploymentRole role = EmploymentRole.Employee)
	{
		return new JobOpeningDefinition(
			role,
			requirements ?? JobRequirementSet.None,
			Pay(currency, amount, cadence),
			WorkSchedule.AnyTime,
			EmploymentDuration.Indefinite,
			1,
			true,
			new PaymentMethod(PaymentMethodKind.Cash),
			EmploymentAuthoritySet.Empty);
	}

	private static EmploymentOffer Offer(ICurrency currency, EmploymentRole role,
		EmploymentAuthority authority = EmploymentAuthority.None)
	{
		return new EmploymentOffer(
			role,
			Pay(currency),
			WorkSchedule.AnyTime,
			EmploymentDuration.Indefinite,
			new PaymentMethod(PaymentMethodKind.Cash),
			authority);
	}

	private static EmploymentCandidateProfile Profile(ICharacter candidate)
	{
		return new EmploymentCandidateProfile(
			candidate,
			0.0M,
			new Dictionary<string, double>(),
			new HashSet<string>(),
			new HashSet<EmploymentAICapability> { EmploymentAICapability.CanDeliverItems },
			new HashSet<string>(),
			[PaymentMethodKind.Cash]);
	}

	private static CompensationTerms Pay(ICurrency currency, decimal amount = 10.0M,
		PayCadence cadence = PayCadence.Hourly)
	{
		return new CompensationTerms(
			new MoneyAmount(currency, amount),
			null,
			cadence,
			new MoneyAmount(currency, amount),
			PaymentSource.HostCash);
	}

	private static void AddPayable(EmploymentHostState state, IEmploymentContract contract, ICurrency currency,
		DateTimeOffset dueAt, EmploymentPayableStatus status = EmploymentPayableStatus.Accrued,
		PaymentMethodKind paymentMethod = PaymentMethodKind.Cash)
	{
		var payables = (List<IEmploymentPayable>)typeof(EmploymentPayroll)
		                                      .GetField("_payables", BindingFlags.Instance | BindingFlags.NonPublic)!
		                                      .GetValue(state.Payroll)!;
		var id = payables.Select(x => x.Id).DefaultIfEmpty().Max() + 1;
		payables.Add(new EmploymentPayable(
			id,
			Guid.NewGuid(),
			state.Host,
			contract.Id,
			contract.Employee.Id,
			contract.Employee.Name,
			contract.Role,
			new MoneyAmount(currency, 10.0M),
			PayCadence.Daily,
			new PaymentMethod(paymentMethod),
			dueAt.AddDays(-1),
			dueAt,
			dueAt,
			dueAt,
			status,
			status == EmploymentPayableStatus.ReadyToClaim ? dueAt : null,
			null,
			null));
	}

	private static bool ContainsType(Type type, Type target)
	{
		if (type == target)
		{
			return true;
		}

		if (type.IsGenericType && type.GetGenericArguments().Any(x => ContainsType(x, target)))
		{
			return true;
		}

		return type.HasElementType && type.GetElementType() is { } elementType && ContainsType(elementType, target);
	}
}
