#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.RPG.Influences;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InfluenceDamageTests
{
	[TestMethod]
	public void SourceIdentity_SeparatesScaleSiteAndRule()
	{
		var source = InfluenceDamage.SourceIdentity(1, 2, "rule");
		Assert.AreEqual(source, InfluenceDamage.SourceIdentity(1, 2, "rule"));
		Assert.AreNotEqual(source, InfluenceDamage.SourceIdentity(3, 2, "rule"));
		Assert.AreNotEqual(source, InfluenceDamage.SourceIdentity(1, 3, "rule"));
		Assert.AreNotEqual(source, InfluenceDamage.SourceIdentity(1, 2, "other"));
	}

	[TestMethod]
	public void Apply_RecordOnly_DoesNotAccessActor()
	{
		var actor = new Mock<ICharacter>(MockBehavior.Strict);
		InfluenceDamage.Apply(actor.Object, 1, "rule", new InfluenceConflict(new(), new(), "warning"));
		actor.VerifyNoOtherCalls();
	}
}
