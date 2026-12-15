#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.PartProtos;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Health.Breathing;
using MudSharp.Planes;
using ConcreteBody = MudSharp.Body.Implementations.Body;

namespace MudSharp_Unit_Tests;

[TestClass]
public class BodyShutdownHealthTests
{
	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Shutdown_ColdDeadSpinalBody_DoesNotManufactureEffectsAndUnregistersOnce(bool archival)
	{
		var f = BuildBody();
		var ten = (HeartbeatManagerDelegate)Delegate.CreateDelegate(typeof(HeartbeatManagerDelegate), f.Body,
			typeof(ConcreteBody).GetMethod("HealthTick_TenSecondHeartbeat", BindingFlags.Instance | BindingFlags.NonPublic)!);
		var minute = (HeartbeatManagerDelegate)Delegate.CreateDelegate(typeof(HeartbeatManagerDelegate), f.Body,
			typeof(ConcreteBody).GetMethod("HealingTick_MinuteHeartbeat", BindingFlags.Instance | BindingFlags.NonPublic)!);
		f.Heartbeats.Object.TenSecondHeartbeat += ten;
		f.Heartbeats.Object.MinuteHeartbeat += minute;
		SetField(f.Body, "_healthTickActive", true);
		Assert.AreEqual(0.0, f.Body.OrganFunction(f.Spine));
		Assert.IsFalse(f.Body.Effects.Any());

		Shutdown();
		Shutdown();

		Assert.IsFalse(f.Body.Effects.Any(), "Unloading a cold dead body must not reevaluate its uninitialized organ cache.");
		f.Heartbeats.VerifyRemove(x => x.TenSecondHeartbeat -= ten, Times.Once);
		f.Heartbeats.VerifyRemove(x => x.MinuteHeartbeat -= minute, Times.Once);
		f.Heartbeats.Raise(x => x.TenSecondHeartbeat += null);
		f.Heartbeats.Raise(x => x.MinuteHeartbeat += null);
		Assert.IsFalse(f.Body.Effects.Any());

		void Shutdown()
		{
			if (archival)
				typeof(ConcreteBody).GetMethod("ReleaseArchivedRuntime", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(f.Body, null);
			else
				f.Body.Quit();
		}
	}

	[TestMethod]
	public void EndHealthTick_ExplicitHealthProcessing_StillCreatesAndRemovesDerivedSpinalEffects()
	{
		var f = BuildBody();
		f.Body.EndHealthTick();
		var effect = f.Body.Effects.OfType<LimbSpinalDamageEffect>().Single();
		Assert.AreSame(f.Limb, effect.Limb);
		Assert.IsFalse(effect.SavingEffect);
		f.Body.EndHealthTick();
		Assert.AreEqual(1, f.Body.Effects.Count());
		((DoubleCounter<IOrganProto>)GetField(f.Body, "_cachedOrganFunctionsByOrgan").GetValue(f.Body)!)[f.Spine] = 1.0;
		f.Body.EndHealthTick();
		Assert.IsFalse(f.Body.Effects.Any());
	}

	[TestMethod]
	[DataRow(true, true)]
	[DataRow(true, false)]
	[DataRow(false, true)]
	public void CureAllWounds_OnlyKeepsTemperatureTicksForResidualLoad(bool pending, bool ticking)
	{
		var f = BuildBody(CharacterState.Awake);
		var health = new Mock<IHealthStrategy>();
		health.As<IThermalLoadStrategy>().Setup(x => x.HasPendingThermalLoad(f.Body)).Returns(pending);
		SetField(f.Body, "_healthStrategy", health.Object);
		SetField(f.Body, "_healthTickActive", ticking);
		Mock.Get(f.Body.Gameworld).Setup(x => x.GetStaticBool(ThermalImbalanceConsequenceModel.EnabledStaticConfiguration))
			.Returns(true);
		Mock.Get(f.Body.Actor).SetupGet(x => x.Culture).Returns(Mock.Of<ICulture>());
		typeof(ConcreteBody).GetProperty(nameof(f.Body.Ethnicity))!.SetValue(f.Body, Mock.Of<IEthnicity>());

		f.Body.CureAllWounds();

		Assert.AreEqual(pending, GetField(f.Body, "_healthTickActive").GetValue(f.Body));
	}

	[TestMethod]
	public void Quit_ExistingRuntimeEffect_IsRetainedForArchivalGuard()
	{
		var f = BuildBody();
		f.Body.EndHealthTick();
		var effect = f.Body.Effects.Single();
		f.Body.Quit();
		Assert.AreSame(effect, f.Body.Effects.Single(), "Shutdown must not discard existing effects to permit archival.");
	}

	[TestMethod]
	public void SimultaneousOrganWounds_RefreshFunctionAfterTheFirstCallbackRemovesSupport()
	{
		var f = BuildBody(CharacterState.Awake);
		var first = new Mock<IOrganProto>();
		var second = new Mock<IOrganProto>();
		first.Setup(x => x.OrganFunctionFactor(f.Body)).Returns(0.2);
		second.Setup(x => x.OrganFunctionFactor(f.Body)).Returns(0.9);
		((HashSet<IOrganProto>)GetField(f.Body, "_organs").GetValue(f.Body)!).UnionWith([first.Object, second.Object]);
		var support = new Mock<IOrganFunctionEffect>();
		support.Setup(x => x.OrganFunctionBonuses(f.Body)).Returns([(first.Object, 0.3), (first.Object, 0.2)]);
		var effects = new List<IOrganFunctionEffect> { support.Object };
		Mock.Get(f.Body.Actor).Setup(x => x.EffectsOfType<IOrganFunctionEffect>(null)).Returns(effects);
		var observed = new List<double>();
		f.Body.OnWounded += (_, _) =>
		{
			observed.Add(f.Body.OrganFunction(first.Object));
			effects.Clear();
		};

		// Isolate callback ordering from the final whole-body health evaluation.
		SetField(f.Body, "_changingItemPresence", true);
		var wounds = new[] { first.Object, second.Object }
			.Select(organ => Mock.Of<IWound>(x => x.Bodypart == organ && x.Parent == f.Body.Actor))
			.ToArray();
		wounds.ProcessPassiveWounds(f.Body, shuffle: false);

		Assert.HasCount(2, observed);
		Assert.AreEqual(0.7, observed[0], 1e-9);
		Assert.AreEqual(0.2, observed[1], 1e-9);
		Assert.AreEqual(0.9, f.Body.OrganFunction(second.Object), 1e-9);
	}

	[TestMethod]
	public void BodyItemPresence_OrganPowerCallbacks_DoNotEvaluatePartialHealthState()
	{
		var f = BuildBody(CharacterState.Awake);
		var powered = false;
		var organ = new Mock<IOrganProto>();
		organ.Setup(x => x.OrganFunctionFactor(f.Body)).Returns(() => powered ? 1.0 : 0.0);
		((HashSet<IOrganProto>)GetField(f.Body, "_organs").GetValue(f.Body)!).Add(organ.Object);
		var item = new Mock<IGameItem>();
		item.Setup(x => x.Login()).Callback(() => ChangePower(true));
		item.Setup(x => x.Quit()).Callback(() => ChangePower(false));
		((List<IGameItem>)GetField(f.Body, "_allItems").GetValue(f.Body)!).Add(item.Object);

		f.Body.LoginBodyItems();
		f.Health.Verify(x => x.EvaluateStatus(f.Body.Actor), Times.Never);
		f.Body.CheckHealthStatus();
		Assert.AreEqual(1.0, f.Body.OrganFunction(organ.Object));
		f.Health.Verify(x => x.EvaluateStatus(f.Body.Actor), Times.Once);

		f.Body.Quit();
		Assert.IsFalse(powered);
		f.Health.Verify(x => x.EvaluateStatus(f.Body.Actor), Times.Once);

		void ChangePower(bool value)
		{
			powered = value;
			f.Body.StartHealthTick();
			f.Body.CheckHealthStatus();
		}
	}

	[TestMethod]
	public void LoginBodyItems_WarmRelogin_RestoresHandCustodyBeforeItemActivation()
	{
		var f = BuildBody(CharacterState.Awake);
		var component = new Mock<IGameItemComponent>();
		var holdable = component.As<IHoldable>();
		holdable.SetupProperty(x => x.HeldBy, f.Body);
		component.Setup(x => x.Login()).Callback(() => Assert.AreSame(f.Body, holdable.Object.HeldBy));
		var componentPrototype = new Mock<IGameItemComponentProto>();
		componentPrototype.Setup(x => x.CreateNew(It.IsAny<IGameItem>(), null, true)).Returns(component.Object);
		var itemPrototype = new Mock<IGameItemProto>();
		itemPrototype.SetupGet(x => x.Components).Returns([componentPrototype.Object]);
		itemPrototype.SetupGet(x => x.Gameworld).Returns(f.Body.Gameworld);
		var item = new GameItem(itemPrototype.Object, null, ItemQuality.Standard, deferSpellInitialisation: true);
		((List<Tuple<IGameItem, IGrab>>)GetField(f.Body, "_heldItems").GetValue(f.Body)!)
			.Add(Tuple.Create<IGameItem, IGrab>(item, Mock.Of<IGrab>()));
		((List<IGameItem>)GetField(f.Body, "_allItems").GetValue(f.Body)!).Add(item);

		f.Body.LoginBodyItems();
		f.Body.Quit();
		Assert.IsNull(holdable.Object.HeldBy);

		f.Body.LoginBodyItems();

		Assert.AreSame(f.Body, holdable.Object.HeldBy);
		component.Verify(x => x.Login(), Times.Exactly(2));
	}

	[TestMethod]
	public void OrganImplant_UseOfSiblingSupply_FollowsItemPresence()
	{
		var body = new Mock<IBody>();
		body.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		var parent = new Mock<IGameItem>();
		var source = new Mock<IProducePower>();
		var replacement = new Mock<IProducePower>();
		var currentSource = source.Object;
		parent.Setup(x => x.GetItemType<IProducePower>()).Returns(() => currentSource);
		var implant = new ImplantOrganGameItemComponent(
			TestObjectFactory.CreateUninitialized<ImplantOrganGameItemComponentProto>(), parent.Object, temporary: true);
		source.Setup(x => x.BeginDrawdown(implant)).Callback(implant.OnPowerCutIn);
		source.Setup(x => x.EndDrawdown(implant)).Callback(implant.OnPowerCutOut);
		replacement.Setup(x => x.BeginDrawdown(implant)).Callback(implant.OnPowerCutIn);

		implant.InstallImplant(body.Object);
		source.Verify(x => x.BeginDrawdown(implant), Times.Never);
		implant.Login();
		implant.Login();
		source.Verify(x => x.BeginDrawdown(implant), Times.Once);
		body.Verify(x => x.CheckHealthStatus(), Times.Once);

		currentSource = replacement.Object;
		implant.Quit();
		implant.Quit();
		source.Verify(x => x.EndDrawdown(implant), Times.Once);
		replacement.Verify(x => x.EndDrawdown(implant), Times.Never);
		body.Verify(x => x.StartHealthTick(false), Times.Exactly(2));
		body.Verify(x => x.CheckHealthStatus(), Times.Exactly(2));

		implant.Login();
		replacement.Verify(x => x.BeginDrawdown(implant), Times.Once);
		body.Verify(x => x.CheckHealthStatus(), Times.Exactly(3));
	}

	private static (ConcreteBody Body, ISpineProto Spine, ILimb Limb, Mock<IHeartbeatManager> Heartbeats,
		Mock<IHealthStrategy> Health) BuildBody(CharacterState state = CharacterState.Dead)
	{
		var body = TestObjectFactory.CreateUninitialized<ConcreteBody>();
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var heartbeats = new Mock<IHeartbeatManager>();
		world.SetupGet(x => x.HeartbeatManager).Returns(heartbeats.Object);
		typeof(ConcreteBody).GetProperty(nameof(body.Gameworld))!.SetValue(body, world.Object);
		typeof(PerceivedItem).GetProperty(nameof(body.EffectHandler))!.SetValue(body, new EffectHandler(body));
		foreach (var name in new[] { "_merits", "_limbs", "_wounds", "_bodyparts", "_bones", "_organs", "_allItems",
			"_cachedEffects", "_cachedOrganFunctionsByOrgan", "_cachedOrganFunctionsByType", "_implants", "_prosthetics",
			"_externalItems", "_heldItems", "_wieldedItems", "_wornItems", "_outerwear", "_partInfections", "_activeDrugDosages" })
		{
			var field = GetField(body, name);
			field.SetValue(body, Activator.CreateInstance(field.FieldType));
		}
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.State).Returns(state);
		actor.SetupGet(x => x.CurrentBody).Returns(body);
		actor.SetupGet(x => x.Body).Returns(body);
		body.Actor = actor.Object;
		var race = new Mock<IRace>();
		race.SetupGet(x => x.DamageToleranceModifier).Returns(1.0);
		var prototype = new Mock<IBodyPrototype>();
		prototype.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
		prototype.Setup(x => x.BodypartsFor(race.Object, Gender.Male)).Returns([]);
		typeof(ConcreteBody).GetProperty(nameof(body.Race))!.SetValue(body, race.Object);
		typeof(ConcreteBody).GetProperty(nameof(body.Prototype))!.SetValue(body, prototype.Object);
		typeof(ConcreteBody).GetProperty(nameof(body.Gender), BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)!
			.SetValue(body, Gendering.Get(Gender.Male));
		var health = new Mock<IHealthStrategy>();
		health.SetupGet(x => x.RequiresSpinalCord).Returns(true);
		health.Setup(x => x.MaxHP(actor.Object)).Returns(100);
		health.Setup(x => x.MaxPain(actor.Object)).Returns(100);
		SetField(body, "_healthStrategy", health.Object);
		SetField(body, "_breathingStrategy", new NonBreather());
		var spine = new Mock<ISpineProto>();
		var limb = new Mock<ILimb>();
		prototype.Setup(x => x.PartsForLimb(limb.Object)).Returns(new HashSet<IBodypart>());
		limb.SetupGet(x => x.SpineProtos).Returns([spine.Object]);
		limb.SetupGet(x => x.LimbType).Returns(LimbType.Arm);
		limb.SetupGet(x => x.LimbDamageThresholdMultiplier).Returns(1);
		limb.SetupGet(x => x.LimbPainThresholdMultiplier).Returns(1);
		((List<ILimb>)GetField(body, "_limbs").GetValue(body)!).Add(limb.Object);
		return (body, spine.Object, limb.Object, heartbeats, health);
	}

	private static void SetField(ConcreteBody body, string name, object value) => GetField(body, name).SetValue(body, value);

	private static FieldInfo GetField(ConcreteBody body, string name)
	{
		for (var type = body.GetType(); type is not null; type = type.BaseType)
		{
			if (type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly) is { } field)
				return field;
		}
		throw new InvalidOperationException($"Missing fixture field {name}.");
	}
}
