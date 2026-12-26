#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.RPG.Law.PatrolStrategies;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PatrolEnforcementPolicyTests
{
	[TestMethod]
	[DataRow(false, false, true, false, false, false, false, true)]
	[DataRow(false, true, true, false, false, false, false, false)]
	[DataRow(false, false, false, false, false, false, false, false)]
	[DataRow(false, false, true, true, false, false, false, false)]
	[DataRow(false, false, true, false, true, false, false, false)]
	[DataRow(false, false, true, false, false, true, false, false)]
	[DataRow(false, false, true, false, false, false, true, false)]
	public void CanConsiderCandidate_EnforcesCustodyVisibilityAndLifecycleRules(bool isSelfOrMember,
		bool unavailable, bool visible, bool inCustody, bool warned, bool draggedByAnother, bool onTrial,
		bool expected)
	{
		Assert.AreEqual(expected, PatrolEnforcementPolicy.CanConsiderCandidate(
			isSelfOrMember, unavailable, visible, inCustody, warned, draggedByAnother, onTrial));
	}

	[TestMethod]
	public void CanConsiderCandidate_SelfOrPatrolMember_DoesNotEvaluatePerceptionOrEffects()
	{
		var result = PatrolEnforcementPolicy.CanConsiderCandidate(
			true,
			false,
			() => throw new AssertFailedException("Visibility should not be evaluated."),
			() => throw new AssertFailedException("Custody should not be evaluated."),
			() => throw new AssertFailedException("Warnings should not be evaluated."),
			() => throw new AssertFailedException("Dragging should not be evaluated."),
			() => throw new AssertFailedException("Trial state should not be evaluated."));

		Assert.IsFalse(result);
	}
	[TestMethod]
	[DataRow(false, false, (int)PatrolCandidateAction.None)]
	[DataRow(true, false, (int)PatrolCandidateAction.None)]
	[DataRow(false, true, (int)PatrolCandidateAction.IssueWarning)]
	[DataRow(true, true, (int)PatrolCandidateAction.ResumeCustody)]
	public void SelectCandidateAction_ResumesExistingCustodyOrWarns(bool beingDragged, bool hasCrime,
		int expected)
	{
		Assert.AreEqual(expected, (int)PatrolEnforcementPolicy.SelectCandidateAction(beingDragged, hasCrime));
	}

	[TestMethod]
	[DataRow(false, false, false)]
	[DataRow(false, true, false)]
	[DataRow(true, false, false)]
	[DataRow(true, true, true)]
	public void ShouldBeginCustody_RequiresArrestableCrimeAndHelplessTarget(bool arrestable, bool helpless,
		bool expected)
	{
		Assert.AreEqual(expected, PatrolEnforcementPolicy.ShouldBeginCustody(arrestable, helpless));
	}

	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, true)]
	public void ShouldWaitForSurrender_TracksWarningState(bool warned, bool expected)
	{
		Assert.AreEqual(expected, PatrolEnforcementPolicy.ShouldWaitForSurrender(warned));
	}
}
