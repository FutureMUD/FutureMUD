#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Body.Needs;
using MudSharp.Health;

namespace MudSharp_Unit_Tests.Health;

[TestClass]
public class InfluenceFactDecisionTests
{
	[TestMethod]
	public void SecondaryAssailant_UsesIdentityForSavedOrigin_ExcludesOwnOtherBody()
	{
		var primary = Mock.Of<ICharacter>(x => x.Id == 44);
		var second = Mock.Of<ICharacter>(x => x.Id == 81 && x.Identity == Mock.Of<ICharacterIdentity>(y => y.Id == 44));
		var other = Mock.Of<ICharacter>(x => x.Id == 42);
		Assert.IsTrue(InfluenceInjuryFacts.MatchesActor(second, primary, other));
		Assert.IsFalse(InfluenceInjuryFacts.MatchesActor(second, primary, primary));
		Assert.IsFalse(InfluenceInjuryFacts.MatchesActor(second, other, primary));
	}

	[TestMethod]
	[DataRow(true, 0.1, NeedsResult.Tipsy, NeedsResult.Drunk, true)]
	[DataRow(true, 0.1, NeedsResult.Drunk, NeedsResult.VeryDrunk, false)]
	[DataRow(false, 0.1, NeedsResult.Tipsy, NeedsResult.Drunk, false)]
	[DataRow(true, 0.0, NeedsResult.Tipsy, NeedsResult.Drunk, false)]
	[DataRow(true, 0.1, NeedsResult.Buzzed, NeedsResult.Tipsy, false)]
	[DataRow(true, 0.1, NeedsResult.Tipsy | NeedsResult.Sated, NeedsResult.Paralytic | NeedsResult.Sated, true)]
	public void VoluntaryIntoxicationRequiresActualThresholdCrossing(bool voluntary, double delta,
		NeedsResult before, NeedsResult after, bool expected)
	{
		Assert.AreEqual(expected, ChangingNeedsModelBase.IsVoluntaryIntoxicationTransition(voluntary, delta, before, after));
	}

	[TestMethod]
	[DataRow(NeedsResult.Drunk, NeedsResult.Tipsy, false)]
	[DataRow(NeedsResult.Tipsy, NeedsResult.Buzzed, false)]
	[DataRow(NeedsResult.Buzzed, NeedsResult.Sober, true)]
	[DataRow(NeedsResult.Sober, NeedsResult.Sober, false)]
	public void RearmRequiresFullSobering(NeedsResult before, NeedsResult after, bool expected)
	{
		Assert.AreEqual(expected, ChangingNeedsModelBase.IsSoberTransition(before, after));
	}

	[TestMethod]
	public void DeathAttributionRequiresOneKnownOccurrence()
	{
		Assert.AreEqual("injury:a", InfluenceInjuryFacts.ResolveOccurrence(new[] { "injury:a", "injury:a" }));
		Assert.IsNull(InfluenceInjuryFacts.ResolveOccurrence(new[] { "injury:a", "injury:b" }));
		Assert.IsNull(InfluenceInjuryFacts.ResolveOccurrence(new string?[] { "injury:a", null }));
		Assert.IsNull(InfluenceInjuryFacts.ResolveOccurrence(System.Array.Empty<string>()));
	}
}
