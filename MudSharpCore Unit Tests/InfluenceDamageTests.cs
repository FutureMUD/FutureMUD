#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Health;
using MudSharp.RPG.Influences;
using System.Collections.Generic;
using System.Linq;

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
	[DataRow(1)]
	[DataRow(2)]
	public void Pulse_TargetsBoundedStableSurfacesAndPreservesTheTotal(int count)
	{
		var parts = Enumerable.Range(1, 80).Select(i => Mock.Of<IExternalBodypart>(
			x => x.Id == i && x.RelativeHitChance == i)).ToArray();
		var body = new Mock<IBody>();
		body.SetupGet(x => x.Bodyparts).Returns(parts);
		var hits = new List<IDamage>();
		body.Setup(x => x.PassiveSufferDamage(It.IsAny<IDamage>())).Callback<IDamage>(hits.Add).Returns([]);
		var actor = Mock.Of<ICharacter>(x => x.Body == body.Object && x.Location == Mock.Of<IRoom>());
		var rule = new InfluenceConflict(new(), new(), "warning", Damage: 2, Pain: 4, RecordOnly: false, MaxParts: count);
		InfluenceDamage.Apply(actor, 1, "test", rule);
		InfluenceDamage.Apply(actor, 1, "test", rule);
		Assert.AreEqual(count * 2, hits.Count);
		Assert.AreEqual(count, hits.Select(x => x.Bodypart).Distinct().Count());
		Assert.AreEqual(4.0, hits.Sum(x => x.DamageAmount), 1e-10);
		Assert.AreEqual(8.0, hits.Sum(x => x.PainAmount), 1e-10);
		Assert.AreSame(parts.Last(), hits[0].Bodypart);
	}

	[TestMethod]
	public void Apply_RecordOnly_DoesNotAccessActor()
	{
		var actor = new Mock<ICharacter>(MockBehavior.Strict);
		InfluenceDamage.Apply(actor.Object, 1, "rule", new InfluenceConflict(new(), new(), "warning"));
		actor.VerifyNoOtherCalls();
	}
}
