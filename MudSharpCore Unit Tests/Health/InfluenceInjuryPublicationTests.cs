#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.Health;
using MudSharp.Health.Wounds;
using MudSharp.NPC.AI;
using MudSharp.RPG.Influences;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests.Health;

[TestClass]
public class InfluenceInjuryPublicationTests
{
	private sealed class Encounter
	{
		private readonly Mock<IFuturemud> _world = new();
		private readonly Mock<IBody> _body = new();
		internal readonly ICharacter Actor;
		internal readonly ICharacter Victim;
		internal readonly List<InfluenceFact> Facts = [];

		internal Encounter()
		{
			var service = new Mock<IInfluenceService>();
			service.Setup(x => x.Observes(It.IsAny<InfluenceFactKind>())).Returns(true);
			service.Setup(x => x.Report(It.IsAny<InfluenceFact>())).Callback<InfluenceFact>(Facts.Add);
			_world.SetupGet(x => x.Influences).Returns(service.Object);
			_world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			_world.Setup(x => x.BodypartPrototypes.Get(100)).Returns(Mock.Of<IBodypart>(x => x.Id == 100));
			_world.Setup(x => x.GetStaticConfiguration(It.IsAny<string>())).Returns(string.Empty);
			Actor = Mock.Of<ICharacter>(x => x.Id == 12 && x.Gameworld == _world.Object && x.Combat == Mock.Of<ICombat>());
			Victim = Mock.Of<ICharacter>(x => x.Id == 13 && x.Gameworld == _world.Object && x.Body == _body.Object);
			Mock.Get(Victim).Setup(x => x.GetSeverityFor(It.IsAny<IWound>())).Returns(WoundSeverity.Severe);
			_world.Setup(x => x.TryGetCharacter(Actor.Id, true)).Returns(Actor);
			_world.Setup(x => x.TryGetCharacter(Victim.Id, true)).Returns(Victim);
		}

		internal SimpleWound Wound(long? origin = 12, string? extra = null, DateTime? time = null) =>
			new(Victim, new MudSharp.Models.Wound
			{
				Id = 105, ActorOriginId = origin, BodypartProtoId = 100, OriginalDamage = 15, CurrentDamage = 15,
				RealTimeOfWound = time ?? RuntimeClock.UtcNow, ExtraInformation = extra ?? "<Definition />"
			}, _world.Object);

		internal IDisposable Move(bool targetsVictim = true)
		{
			var move = new Mock<ICombatMove>();
			move.SetupGet(x => x.Assailant).Returns(Actor);
			move.SetupGet(x => x.CharacterTargets).Returns(targetsVictim ? [Victim] : Array.Empty<ICharacter>());
			return CommandExecutionScope.EnterMove(move.Object);
		}

		internal void Die(params IWound[] wounds)
		{
			_body.SetupGet(x => x.Wounds).Returns(wounds);
			InfluenceInjuryFacts.Died(Victim);
		}
	}

	[TestMethod]
	public void MultipleWoundsInOneCombat_OneInjuryAndMatchingKilling_EvenAfterReload()
	{
		var f = new Encounter();
		var first = f.Wound();
		var second = f.Wound();
		using (f.Move()) InfluenceInjuryFacts.Wounded(f.Victim, first);
		using (f.Move()) InfluenceInjuryFacts.Wounded(f.Victim, second);
		var fact = f.Facts.Single();
		Assert.AreEqual(InfluenceFactKind.Injury, fact.Kind);
		Assert.AreSame(f.Actor, fact.Actor);
		Assert.AreEqual(f.Victim.Id, fact.TargetId);
		Assert.AreEqual(fact.Occurrence, first.InfluenceOccurrence);
		Assert.AreEqual(first.InfluenceOccurrence, second.InfluenceOccurrence);
		var restored = f.Wound(extra: first.SaveExtras());
		Assert.AreEqual(fact.Occurrence, restored.InfluenceOccurrence);
		using (InfluenceInjuryFacts.EnterResolution(f.Victim, [restored, second])) f.Die(restored, second);
		Assert.AreEqual(2, f.Facts.Count);
		Assert.AreEqual(InfluenceFactKind.Killing, f.Facts.Last().Kind);
		Assert.AreEqual(fact.Occurrence, f.Facts.Last().Occurrence);
	}

	[TestMethod]
	public void HealingFriendlyActionsMissingOriginAndProxyDamage_ProduceNoFinding()
	{
		var f = new Encounter();
		InfluenceInjuryFacts.Wounded(f.Victim, f.Wound());
		using (f.Move(false)) InfluenceInjuryFacts.Wounded(f.Victim, f.Wound());
		using (f.Move())
		{
			InfluenceInjuryFacts.Wounded(f.Victim, f.Wound(f.Victim.Id));
			InfluenceInjuryFacts.Wounded(f.Victim, f.Wound(null));
			InfluenceInjuryFacts.Wounded(f.Victim, f.Wound(extra: "<Definition><IsFriendlyWound>true</IsFriendlyWound></Definition>"));
			Mock.Get(f.Actor.Combat).SetupGet(x => x.Friendly).Returns(true);
			InfluenceInjuryFacts.Wounded(f.Victim, f.Wound());
		}
		Assert.AreEqual(0, f.Facts.Count);
	}

	[TestMethod]
	public void DelayedOrMixedDeath_OnlyReportsDisputedEvidence_StaleWoundsAreExcluded()
	{
		var f = new Encounter();
		var wound = f.Wound();
		using (f.Move()) InfluenceInjuryFacts.Wounded(f.Victim, wound);
		f.Facts.Clear();
		f.Die(wound);
		Assert.AreEqual(InfluenceFactKind.DisputedDeath, f.Facts.Single().Kind);
		Assert.AreEqual(wound.InfluenceOccurrence, f.Facts.Single().Evidence);
		f.Facts.Clear();
		using (InfluenceInjuryFacts.EnterResolution(f.Victim, [wound])) f.Die(wound, f.Wound());
		Assert.AreEqual(InfluenceFactKind.DisputedDeath, f.Facts.Single().Kind);
		f.Facts.Clear();
		f.Die(f.Wound(extra: wound.SaveExtras(), time: RuntimeClock.UtcNow.AddDays(-1)));
		Assert.AreEqual(0, f.Facts.Count);
	}
}
