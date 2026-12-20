#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.RPG.Law;
using System;
using System.Collections.Generic;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
public class LawPolicyTests
{
	[TestMethod]
	public void NamedAccusation_PrefersTheExactLawAndRejectsAmbiguousOrForeignSelections()
	{
		var sale = Mock.Of<ILaw>(x => x.Id == 1 && x.Name == "Sale of grain");
		var permit = Mock.Of<ILaw>(x => x.Id == 2 && x.Name == "Sale of grain without leave");
		ILaw[] laws = [permit, sale];
		Assert.AreSame(sale, CrimeModule.ResolveAccusationLaw(laws, "sale of grain"));
		Assert.AreSame(permit, CrimeModule.ResolveAccusationLaw(laws, "sale of grain w"));
		Assert.AreSame(sale, CrimeModule.ResolveAccusationLaw(laws, "#1"));
		Assert.AreSame(permit, CrimeModule.ResolveAccusationLaw(laws, "2"));
		Assert.IsNull(CrimeModule.ResolveAccusationLaw(laws, "sale"));
		Assert.IsNull(CrimeModule.ResolveAccusationLaw(laws, "3"));
		Assert.IsNull(CrimeModule.ResolveAccusationLaw(laws, ""));
	}

	[TestMethod]
	public void CanLayCharge_EvidenceAndPermission_MustBothApplyEvenWhenLawIsNamed()
	{
		var actor = Mock.Of<ICharacter>();
		var accused = Mock.Of<ICharacter>();
		var victim = Mock.Of<ICharacter>();
		var evidence = Mock.Of<IGameItem>();
		var law = new Mock<ILaw>();
		var office = new Mock<IEnforcementAuthority>();
		law.Setup(x => x.IsCrime(accused, victim, evidence, "manual")).Returns(true);
		Assert.IsFalse(CrimeModule.CanLayCharge(law.Object, office.Object, false, actor, accused, victim, evidence));
		office.Setup(x => x.CanAccuseOfCrime(actor, accused, law.Object)).Returns(true);

		Assert.IsFalse(CrimeModule.CanLayCharge(law.Object, office.Object, false, actor, accused, victim, null!));
		Assert.IsFalse(CrimeModule.CanLayCharge(law.Object, office.Object, true, actor, accused, victim, Mock.Of<IGameItem>()));
		Assert.IsFalse(CrimeModule.CanLayCharge(law.Object, office.Object, false, actor, accused, null!, evidence));
		Assert.IsTrue(CrimeModule.CanLayCharge(law.Object, office.Object, false, actor, accused, victim, evidence));
		law.Setup(x => x.IsCrime(accused, null!, null!, "manual")).Returns(true);
		Assert.IsTrue(CrimeModule.CanLayCharge(law.Object, office.Object, false, actor, accused, null!, null!));
	}

	[TestMethod]
	public void ManualEvidence_AfterItemChanges_RetainsTheOriginalRevisionAndReason()
	{
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Id).Returns(37);
		item.SetupGet(x => x.Name).Returns("book");
		item.SetupGet(x => x.Prototype).Returns(Mock.Of<IGameItemProto>(x => x.Id == 11 && x.RevisionNumber == 3));
		var snapshot = ManualCrimeEvidence.Capture(item.Object, "Proclamation seven");
		item.SetupGet(x => x.Prototype).Returns(Mock.Of<IGameItemProto>(x => x.Id == 24 && x.RevisionNumber == 8));
		var description = ManualCrimeEvidence.Describe(snapshot!, Mock.Of<ICharacter>())!;

		StringAssert.Contains(description, "11r3");
		StringAssert.Contains(description, "Proclamation seven");
		Assert.IsNull(ManualCrimeEvidence.Describe("automatic=death", Mock.Of<ICharacter>()));
		Assert.IsNull(ManualCrimeEvidence.Capture(null, null));
	}

	[TestMethod]
	[DataRow(false, EnforcementStrategy.ArrestAndDetain, false)]
	[DataRow(true, EnforcementStrategy.NoActiveEnforcement, false)]
	[DataRow(false, EnforcementStrategy.LethalForceArrestAndDetain, false)]
	[DataRow(true, EnforcementStrategy.ArrestAndDetain, true)]
	[DataRow(false, EnforcementStrategy.KillOnSight, false)]
	public void Remand_RequiresBothPermissionAndAnArrestStrategy(bool grant, EnforcementStrategy strategy, bool expected)
	{
		var law = Mock.Of<ILaw>(x => x.CanBeArrested == grant && x.EnforcementStrategy == strategy);
		var charge = Mock.Of<ICrime>(x => x.Law == law && x.CriminalIdentityIsKnown);
		var subject = Mock.Of<ICharacter>();
		var court = new Mock<ILegalAuthority>();
		court.Setup(x => x.KnownCrimesForIndividual(subject)).Returns([charge]);
		Assert.AreEqual(expected, charge.CanSupportRemand());
		Assert.AreEqual(expected, EnforcementCustodyHelper.SelectArrestableCrime(court.Object, subject) == charge);
		Assert.AreEqual(strategy == EnforcementStrategy.KillOnSight, law.EffectiveEnforcementStrategy().IsKillable());
	}

	[TestMethod]
	public void Bail_MixedDocket_EvaluatesAndChargesOnlyTheRemandCase()
	{
		var defendant = Mock.Of<ICharacter>();
		var summons = Mock.Of<ICrime>(x => x.Law == Mock.Of<ILaw>());
		var custodyLaw = Mock.Of<ILaw>(x => x.CanBeArrested && x.CanBeOfferedBail &&
			x.EnforcementStrategy == EnforcementStrategy.ArrestAndDetain);
		var custody = Mock.Of<ICrime>(x => x.Law == custodyLaw);
		var closed = Mock.Of<ICrime>(x => x.Law == custodyLaw && x.HasBeenFinalised);
		var bail = new Mock<IFutureProg>();
		bail.Setup(x => x.Execute<decimal?>(defendant, custody)).Returns(125M);
		var authority = new Mock<ILegalAuthority>();
		authority.SetupGet(x => x.BailCalculationProg).Returns(bail.Object);
		authority.Setup(x => x.KnownCrimesForIndividual(defendant)).Returns([summons, custody, closed]);

		var quote = authority.Object.QuoteBail(defendant);
		Assert.AreEqual(1, quote.Count);
		Assert.AreEqual(125M, quote[custody]);
		bail.Verify(x => x.Execute<decimal?>(defendant, summons), Times.Never);
	}

	[TestMethod]
	[DataRow(true, true)]
	[DataRow(false, false)]
	public void Bail_AlreadyPostedOrIneligibleRemandCharge_RejectsWholeQuoteBeforePricing(bool posted, bool allowed)
	{
		var defendant = Mock.Of<ICharacter>();
		var eligible = Mock.Of<ILaw>(x => x.CanBeArrested && x.CanBeOfferedBail &&
			x.EnforcementStrategy == EnforcementStrategy.ArrestAndDetain);
		var other = Mock.Of<ILaw>(x => x.CanBeArrested && x.CanBeOfferedBail == allowed &&
			x.EnforcementStrategy == EnforcementStrategy.ArrestAndDetain);
		var charge = Mock.Of<ICrime>(x => x.Law == eligible);
		var blocked = Mock.Of<ICrime>(x => x.Law == other && x.BailPosted == posted && x.CalculatedBail == 240M);
		var court = new Mock<ILegalAuthority>();
		court.Setup(x => x.KnownCrimesForIndividual(defendant)).Returns([charge, blocked]);

		Assert.AreEqual(0, court.Object.QuoteBail(defendant).Count);
		court.VerifyGet(x => x.BailCalculationProg, Times.Never);
		Assert.AreEqual(240M, blocked.CalculatedBail);
		Assert.AreEqual(posted, blocked.BailPosted);
	}

	[TestMethod]
	public void Bail_FreeReleaseStillRequiresAnEligibleRemandCharge()
	{
		var defendant = Mock.Of<ICharacter>();
		var summons = Mock.Of<ICrime>(x => x.Law == Mock.Of<ILaw>());
		var custody = Mock.Of<ICrime>(x => x.Law == Mock.Of<ILaw>(l => l.CanBeArrested &&
			l.CanBeOfferedBail && l.EnforcementStrategy == EnforcementStrategy.ArrestAndDetain));
		var court = new Mock<ILegalAuthority>();
		court.Setup(x => x.KnownCrimesForIndividual(defendant)).Returns([summons]);
		Assert.AreEqual(0, court.Object.QuoteBail(defendant).Count);
		court.Setup(x => x.KnownCrimesForIndividual(defendant)).Returns([summons, custody]);
		Assert.AreEqual(0M, court.Object.QuoteBail(defendant)[custody]);
	}

	[TestMethod]
	public void Dragging_UnconsciousStrangerOrAlly_LeavesAmbiguousRescueToWitnesses()
	{
		var actor = Mock.Of<ICharacter>();
		var casualty = new Mock<ICharacter>();
		casualty.SetupGet(x => x.State).Returns(CharacterState.Unconscious);
		casualty.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		Assert.IsFalse(ManipulationModule.ShouldCheckAbduction(actor, casualty.Object, false));
		casualty.SetupGet(x => x.State).Returns(CharacterState.Sleeping);
		Assert.IsTrue(ManipulationModule.ShouldCheckAbduction(actor, casualty.Object, false));
		Assert.IsFalse(ManipulationModule.ShouldCheckAbduction(actor, casualty.Object, true));
	}
}
