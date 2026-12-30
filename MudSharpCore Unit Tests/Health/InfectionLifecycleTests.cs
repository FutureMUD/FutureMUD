#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Commands.Modules;
using MudSharp.Character;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Health;
using MudSharp.Health.Infections;
using MudSharp.Health.Wounds;
using MudSharp.RPG.Checks;
using ConcreteBody = MudSharp.Body.Implementations.Body;
using Row = MudSharp.Models.Infection;

namespace MudSharp_Unit_Tests.Health;

[TestClass]
public class InfectionLifecycleTests
{
	[TestMethod]
	public void LoadInfections_MissingOrConflictingTargets_NeverCreateSystemicEffects()
	{
		var f = new Fixture();
		var wound = f.AddWound(13);
		f.Body.LoadInfections([
			Saved(1, 99), Saved(2, 99, 13), Saved(3, 11, 90), Saved(4, 12, 13),
			Saved(5, null, 90), Saved(6, null, 13), Saved(7, null, null, 500)
		]);

		Assert.IsFalse(f.Body.PartInfections.Any());
		Assert.IsNull(wound.Infection);
		Assert.IsFalse(f.Body.EffectsOfType<InfectionNausea>().Any());
		f.Saves.Verify(x => x.AddInitialisation(It.IsAny<ILateInitialisingItem>()), Times.Never);
	}

	[TestMethod]
	public void LoadInfections_ValidSystemicWoundAndLocalRows_KeepDistinctIdentitiesAndSingleOwners()
	{
		var f = new Fixture();
		var wound = f.AddWound(13);
		f.Body.LoadInfections([Saved(1), Saved(2, 11), Saved(3, 11), Saved(5, 11, 13), Saved(4, 11, 13)]);

		CollectionAssert.AreEqual(new long[] { 1, 2, 3 }, f.Body.PartInfections.Select(x => x.Id).ToArray());
		Assert.IsNotNull(wound.Infection);
		Assert.AreEqual(4L, wound.Infection.Id);
		Assert.AreSame(wound, wound.Infection.Wound);
		Assert.AreSame(f.Part, wound.Infection.Bodypart);
		Assert.AreEqual(1, f.Body.EffectsOfType<InfectionNausea>().Count());
		Assert.IsNull(f.Body.PartInfections.First().Bodypart);
		f.Saves.Verify(x => x.AddInitialisation(It.IsAny<ILateInitialisingItem>()), Times.Never);
	}

	[TestMethod]
	public void LoadInfections_IncompatibleBody_LeavesStoredRowsInert()
	{
		var f = new Fixture(HealthStateModel.Construct);
		using var database = new InMemoryDatabaseTestScope();
		database.Context.Infections.AddRange(Saved(1), Saved(2, 11));
		database.Context.SaveChanges();
		f.Body.LoadInfections(database.Context.Infections.ToList());

		Assert.IsFalse(f.Body.PartInfections.Any());
		Assert.IsFalse(f.Body.EffectsOfType<InfectionNausea>().Any());
		Assert.AreEqual(2, database.Context.Infections.Count());
		f.Saves.Verify(x => x.Abort(It.IsAny<ISaveable>()), Times.Never);
	}

	[TestMethod]
	public void LoadInfections_ReplacementPartWithSamePrototype_DoesNotReviveDetachedInfection()
	{
		var f = new Fixture();
		var detached = Saved(1, 11);
		detached.SeveredItemId = 98;
		f.Body.LoadInfections([detached]);
		Assert.IsFalse(f.Body.PartInfections.Any());
		using var database = new InMemoryDatabaseTestScope();
		var mapping = database.Context.Model.FindEntityType(typeof(Row))!;
		var link = mapping.GetForeignKeys().Single(x => x.Properties.Single().Name == nameof(Row.SeveredItemId));
		Assert.IsFalse(link.IsRequired);
		Assert.AreEqual(typeof(MudSharp.Models.GameItem), link.PrincipalEntityType.ClrType);
		Assert.AreEqual(DeleteBehavior.Cascade, link.DeleteBehavior);
	}

	[TestMethod]
	public void AddInfection_NewCandidate_QueuesOnceOnlyAfterAcceptanceAndHonoursLocalTargets()
	{
		var f = new Fixture();
		var infection = f.Candidate(f.Part);
		var duplicate = f.Candidate(f.Part);
		var absent = f.Candidate(Mock.Of<IBodypart>(x => x.Id == 42));
		var foreign = new Fixture().Candidate(null);
		f.Saves.Verify(x => x.AddInitialisation(It.IsAny<ILateInitialisingItem>()), Times.Never);
		f.Body.AddInfection(infection);
		f.Body.AddInfection(infection);
		f.Body.AddInfection(duplicate);
		f.Body.AddInfection(absent);
		f.Body.AddInfection(foreign);

		Assert.AreSame(infection, f.Body.PartInfections.Single());
		f.Saves.Verify(x => x.AddInitialisation(infection), Times.Once);
		f.Saves.Verify(x => x.AddInitialisation(It.IsAny<ILateInitialisingItem>()), Times.Once);
		f.Saves.Verify(x => x.Flush(), Times.Never);
	}

	[TestMethod]
	public void AddInfection_SystemicCandidate_EffectsFollowAcceptanceAndRemoval()
	{
		var f = new Fixture();
		var infection = f.Candidate(null);
		Assert.IsFalse(f.Body.EffectsOfType<InfectionNausea>().Any());
		f.Body.AddInfection(infection);
		f.Body.AddInfection(infection);
		Assert.AreEqual(1, f.Body.EffectsOfType<InfectionNausea>().Count());
		f.Body.RemoveInfection(infection);
		Assert.IsFalse(f.Body.EffectsOfType<InfectionNausea>().Any());
		f.Body.AddInfection(infection);
		Assert.AreEqual(1, f.Body.EffectsOfType<InfectionNausea>().Count());
		f.Saves.Verify(x => x.AddInitialisation(infection), Times.Once);
		f.Body.RemoveInfection(infection);
		infection.Delete();
		f.Saves.Verify(x => x.Abort(infection), Times.Once);
	}

	[TestMethod]
	public void WoundInfection_AlreadyOccupied_DoesNotReplaceOrRegisterSecondCandidate()
	{
		var f = new Fixture();
		var wound = f.AddWound(13);
		var first = f.Candidate(f.Part, wound);
		var second = f.Candidate(f.Part, wound);
		f.Body.AddInfection(first);
		Assert.IsFalse(f.Body.PartInfections.Any());
		f.Saves.Verify(x => x.AddInitialisation(It.IsAny<ILateInitialisingItem>()), Times.Never);
		wound.Infection = first;
		wound.Infection = first;
		wound.Infection = second;
		Assert.AreSame(first, wound.Infection);
		f.Saves.Verify(x => x.AddInitialisation(first), Times.Once);
		f.Saves.Verify(x => x.AddInitialisation(second), Times.Never);
	}

	[TestMethod]
	public void SpreadFromOrgan_OnlySelfOccupiedAndExcisedSiblings_UsesEligibleParent()
	{
		var f = new Fixture();
		var organ = Mock.Of<IOrganProto>(x => x.Id == 21 && x.RelativeInfectability == 1);
		var sibling = Mock.Of<IOrganProto>(x => x.Id == 22 && x.RelativeInfectability == 1);
		var absent = Mock.Of<IOrganProto>(x => x.Id == 23 && x.RelativeInfectability == 1);
		Mock.Get(organ).Setup(x => x.CountsAs(organ)).Returns(true);
		Mock.Get(f.Part).SetupGet(x => x.OrganInfo).Returns(new Dictionary<IOrganProto, BodypartInternalInfo>
		{
			[organ] = null!, [sibling] = null!, [absent] = null!
		});
		f.Organs.UnionWith([organ, sibling]);
		var infection = f.Candidate(organ);
		f.Body.AddInfection(infection);
		f.Body.AddInfection(f.Candidate(sibling));
		infection.Spread(Outcome.Fail);
		Assert.AreEqual(3, f.Body.PartInfections.Count());
		Assert.AreEqual(1, f.Body.PartInfections.Count(x => x.Bodypart == f.Part));
		f.Saves.Verify(x => x.AddInitialisation(It.IsAny<ILateInitialisingItem>()), Times.Exactly(3));
	}

	[TestMethod]
	public void DetachInfections_ExactItemAndWound_ReattachOnceToRecipientAfterReload()
	{
		using var database = new InMemoryDatabaseTestScope();
		var db = database.Context;
		var f = new Fixture();
		var wound = f.AddWound(13);
		var severed = Mock.Of<IGameItem>(x => x.Id == 51);
		var original = Mock.Of<ISeveredBodypart>(x => x.OriginalBodyId == 8 && x.Parent == severed);
		var other = Mock.Of<ISeveredBodypart>(x => x.OriginalBodyId == 8 && x.Parent == Mock.Of<IGameItem>(y => y.Id == 52));
		var storedWound = new MudSharp.Models.Wound
		{
			Id = 13, BodypartProtoId = 11, GameItemId = 51, WoundType = "SimpleOrganic", ExtraInformation = "<Definition/>"
		};
		db.Wounds.Add(storedWound);
		db.Infections.AddRange(Saved(1, 11), Saved(2, 11), Saved(3, 11, 13), Saved(4, 12), Saved(5));
		db.SaveChanges();
		f.Body.LoadInfections(db.Infections.ToList());
		Assert.IsNotNull(wound.Infection);

		f.Body.DetachInfections(severed, new HashSet<IBodypart> { f.Part }, [wound]);
		Assert.IsNull(wound.Infection);
		CollectionAssert.AreEqual(new long[] { 4, 5 }, f.Body.PartInfections.Select(x => x.Id).ToArray());
		Assert.AreEqual(2, db.Infections.Count(x => x.SeveredItemId == 51));
		Assert.IsNull(db.Infections.Single(x => x.Id == 3).SeveredItemId);
		db.ChangeTracker.Clear();

		var regrown = new Fixture();
		regrown.Body.LoadInfections(db.Infections.ToList());
		CollectionAssert.AreEqual(new long[] { 4, 5 }, regrown.Body.PartInfections.Select(x => x.Id).ToArray());
		var recipient = new Fixture();
		recipient.Body.InitialiseWithoutPersistence(99);
		recipient.Body.RestoreSeveredInfections(other, []);
		Assert.IsFalse(recipient.Body.PartInfections.Any());
		var replanted = recipient.AddWound(13);
		var restoredWound = db.Wounds.Single();
		restoredWound.GameItemId = null;
		restoredWound.BodyId = 99;
		db.SaveChanges();
		recipient.Body.RestoreSeveredInfections(original, [replanted]);
		recipient.Body.RestoreSeveredInfections(original, [replanted]);

		Assert.AreEqual(2, recipient.Body.PartInfections.Count());
		Assert.AreEqual(3L, replanted.Infection?.Id);
		Assert.AreSame(recipient.Body, ((Infection)replanted.Infection!).Owner);
		Assert.AreEqual(3, db.Infections.Count(x => x.OwnerId == 99 && x.SeveredItemId == null));
		Assert.AreEqual(2, db.Infections.Count(x => x.OwnerId == 8));
		var restarted = new Fixture();
		restarted.Body.InitialiseWithoutPersistence(99);
		var restartedWound = restarted.AddWound(13);
		restarted.Body.LoadInfections(db.Infections.ToList());
		CollectionAssert.AreEqual(new long[] { 1, 2 }, restarted.Body.PartInfections.Select(x => x.Id).ToArray());
		Assert.AreEqual(3L, restartedWound.Infection?.Id);
	}

	[TestMethod]
	public void RestoreSeveredInfections_ConflictingOrigin_RefusesToTakeTheInfection()
	{
		using var database = new InMemoryDatabaseTestScope();
		var f = new Fixture();
		var infection = Saved(1, 11);
		infection.SeveredItemId = 51;
		database.Context.Infections.Add(infection);
		database.Context.SaveChanges();
		var item = Mock.Of<IGameItem>(x => x.Id == 51);
		var foreign = Mock.Of<ISeveredBodypart>(x => x.OriginalBodyId == 56 && x.Parent == item);
		Assert.ThrowsExactly<InvalidOperationException>(() => f.Body.RestoreSeveredInfections(foreign, []));
		Assert.AreEqual(51L, database.Context.Infections.Single().SeveredItemId);
		Assert.IsFalse(f.Body.PartInfections.Any());
	}

	[TestMethod]
	public void CureInfections_DeletesActiveBodyRowsWithoutTouchingWoundsOrDetachedItems()
	{
		using var database = new InMemoryDatabaseTestScope();
		var f = new Fixture();
		var wound = f.AddWound(13);
		var detached = Saved(4, 11);
		detached.SeveredItemId = 51;
		database.Context.Infections.AddRange(Saved(1), Saved(2, 11), Saved(3, 11, 13), detached, Saved(5, 999));
		database.Context.SaveChanges();
		f.Body.LoadInfections(database.Context.Infections.ToList());
		var actor = Mock.Get(f.Body.Actor);
		actor.Setup(x => x.IsAdministrator(PermissionLevel.JuniorAdmin)).Returns(true);
		actor.Setup(x => x.Target("self")).Returns(actor.Object);
		actor.SetupGet(x => x.Body).Returns(f.Body);
		typeof(HealthModule).GetMethod("Cure", BindingFlags.Static | BindingFlags.NonPublic)!
			.Invoke(null, [actor.Object, "cure self infections"]);

		Assert.IsFalse(f.Body.PartInfections.Any());
		Assert.IsFalse(f.Body.EffectsOfType<InfectionNausea>().Any());
		Assert.AreEqual(3L, wound.Infection?.Id);
		database.Context.ChangeTracker.Clear();
		CollectionAssert.AreEqual(new long[] { 3, 4, 5 }, database.Context.Infections.OrderBy(x => x.Id).Select(x => x.Id).ToArray());
	}

	[TestMethod]
	public void CombatCopy_PreservesExistingLocalStacksAndMapsWoundOnce()
	{
		var source = new Fixture();
		var from = source.AddWound(13);
		var second = Saved(2, 11);
		second.Intensity = 17;
		second.Immunity = 0.4;
		source.Body.LoadInfections([Saved(1, 11), second, Saved(3, 11, 13)]);
		var copy = new Fixture();
		var to = copy.AddWound(14);
		copy.Body.CopyCombatSimulationInfectionsFrom(source.Body, new Dictionary<IWound, IWound> { [from] = to });

		CollectionAssert.AreEqual(new[] { 1000.0, 17.0 }, copy.Body.PartInfections.Select(x => x.Intensity).ToArray());
		Assert.AreEqual(0.4, copy.Body.PartInfections.Last().Immunity);
		Assert.IsTrue(copy.Body.PartInfections.All(x => x.Bodypart == copy.Part));
		Assert.AreNotSame(source.Body.PartInfections.First(), copy.Body.PartInfections.First());
		Assert.IsNotNull(to.Infection);
		Assert.AreSame(to, to.Infection.Wound);
		Assert.AreSame(copy.Body, ((Infection)to.Infection).Owner);
		Assert.AreNotSame(from.Infection, to.Infection);
		copy.Saves.Verify(x => x.AddInitialisation(It.IsAny<ILateInitialisingItem>()), Times.Exactly(3));
	}

	[TestMethod]
	public void RestoreSeveredInfections_InvalidTargets_RetainAllOriginalClaims()
	{
		using var database = new InMemoryDatabaseTestScope();
		var f = new Fixture();
		f.Body.InitialiseWithoutPersistence(99);
		var item = Mock.Of<IGameItem>(x => x.Id == 51);
		var component = Mock.Of<ISeveredBodypart>(x => x.OriginalBodyId == 8 && x.Parent == item);
		var rows = new[] { Saved(1, 11), Saved(2, 999), Saved(3, 11, 777), Saved(4) };
		foreach (var row in rows)
		{
			row.SeveredItemId = 51;
		}

		database.Context.Infections.AddRange(rows);
		database.Context.SaveChanges();
		for (var i = 1; i <= 3; i++)
		{
			Assert.ThrowsExactly<InvalidOperationException>(() => f.Body.RestoreSeveredInfections(component, []));
			Assert.IsFalse(f.Body.PartInfections.Any());
			Assert.IsTrue(database.Context.Infections.AsEnumerable().All(x => x.SeveredItemId == 51 && x.OwnerId == 8));
			database.Context.Infections.Remove(rows[i]);
			database.Context.SaveChanges();
		}

		var construct = new Fixture(HealthStateModel.Construct);
		Assert.ThrowsExactly<InvalidOperationException>(() => construct.Body.RestoreSeveredInfections(component, []));
		Assert.AreEqual(51L, database.Context.Infections.Single().SeveredItemId);
	}

	private static Row Saved(long id, long? part = null, long? wound = null, long owner = 8) => new()
	{
		Id = id, OwnerId = owner, BodypartId = part, WoundId = wound,
		InfectionType = (int)InfectionType.Simple, Intensity = 1000, VirulenceMultiplier = 1
	};

	private sealed class Fixture
	{
		public ConcreteBody Body { get; } = TestObjectFactory.CreateUninitialized<ConcreteBody>();
		public Mock<ISaveManager> Saves { get; } = new();
		public IBodypart Part { get; } = Mock.Of<IBodypart>(x => x.Id == 11);
		public HashSet<IOrganProto> Organs { get; } = [];
		private readonly List<IWound> _wounds = [];

		public Fixture(HealthStateModel health = HealthStateModel.Organic)
		{
			var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
			world.SetupGet(x => x.SaveManager).Returns(Saves.Object);
			world.Setup(x => x.GetStaticDouble(It.IsAny<string>())).Returns(1.0);
			Body.InitialiseWithoutPersistence(8);
			typeof(ConcreteBody).GetProperty(nameof(Body.Gameworld))!.SetValue(Body, world.Object);
			typeof(PerceivedItem).GetProperty(nameof(Body.EffectHandler))!.SetValue(Body, new EffectHandler(Body));
			Body.Actor = Mock.Of<ICharacter>(x => x.State == CharacterState.Dead);
			Set("_partInfections", new List<IInfection>());
			Set("_healthStrategy", Mock.Of<IHealthStrategy>(x => x.HealthStateModel == health));
			var other = Mock.Of<IBodypart>(x => x.Id == 12);
			Mock.Get(other).SetupGet(x => x.OrganInfo).Returns([]);
			Set("_bodyparts", new HashSet<IBodypart> { Part, other });
			Set("_organs", Organs);
			Set("_bones", new HashSet<IBone>());
			Set("_wounds", _wounds);
			Set("_severedRoots", new HashSet<IBodypart>());
		}

		private void Set(string name, object value) =>
			typeof(ConcreteBody).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(Body, value);

		public SimpleOrganicWound AddWound(long id)
		{
			var wound = TestObjectFactory.CreateUninitialized<SimpleOrganicWound>();
			wound.InitialiseWithoutPersistence(id);
			typeof(SimpleOrganicWound).GetField("_bodypart", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(wound, Part);
			_wounds.Add(wound);
			return wound;
		}

		public SimpleInfection Candidate(IBodypart? part, IWound? wound = null) =>
			new(Difficulty.Normal, 1000, Body, wound!, part!, 1.0);
	}
}
