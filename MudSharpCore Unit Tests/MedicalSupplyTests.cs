#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Appraisal;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Health.Wounds;
using MudSharp.PerceptionEngine;
using MudSharp.Planes;
using MudSharp.RPG.Checks;
using TreatmentRow = MudSharp.Models.BedsideTreatment;
using ComponentRow = MudSharp.Models.GameItemComponent;
using WoundRow = MudSharp.Models.Wound;
using RuntimeBody = MudSharp.Body.Implementations.Body;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MedicalSupplyTests
{
	private sealed class SupplyProto(IFuturemud world, string xml, long id = 40) :
		TreatmentGameItemComponentProto(new MudSharp.Models.GameItemComponentProto
		{
			Id = id, Name = "Dressing", Type = "Treatment", Definition = xml,
			EditableItem = new MudSharp.Models.EditableItem { RevisionNumber = 1, RevisionStatus = 4 }
		}, world)
	{
		internal string SaveDefinition() => SaveToXml();
	}

	private sealed class Journal(FuturemudDatabaseContext? db = null) : ITreatmentJournal
	{
		internal readonly List<TreatmentRow> Recorded = [];
		internal bool FailBeforeCommit { get; set; }
		internal bool StopAfterCommit { get; set; }
		internal int FailedConfirmationReads { get; set; }
		internal int ConfirmationReads { get; private set; }
		internal int Waits { get; private set; }

		public TreatmentClaim Claim(BedsideTreatmentStep step)
		{
			if (db is null)
			{
				var previous = Recorded.SingleOrDefault(x => x.ActionId == step.Record.ActionId && x.Step == step.Record.Step);
				return previous is null ? TreatmentClaim.New : BedsideTreatmentJournal.Recover(step.Record, previous);
			}

			db.ChangeTracker.Clear();
			var claim = BedsideTreatmentJournal.StageClaim(db, step.Record, step.Supply as TreatmentGameItemComponent);
			if (claim == TreatmentClaim.New) db.SaveChanges();
			db.ChangeTracker.Clear();
			return claim;
		}

		public bool Commit(BedsideTreatmentStep step)
		{
			if (db is not null)
			{
				db.ChangeTracker.Clear();
				if (!BedsideTreatmentJournal.StageResult(db, step)) return false;
				if (!FailBeforeCommit) db.SaveChanges();
				db.ChangeTracker.Clear();
				if (FailedConfirmationReads > 0 && !BedsideTreatmentJournal.VerifyResult(step.Record, () =>
				    {
					    if (++ConfirmationReads <= FailedConfirmationReads) throw new TimeoutException("Lost reply");
					    return db.BedsideTreatments.Find(step.Record.ActionId, step.Record.Step);
				    }, () => Waits++)) return false;
			}

			if (FailBeforeCommit) return false;
			if (StopAfterCommit) throw new InvalidOperationException("Simulated restart before publication");
			Recorded.Add(step.Record);
			return true;
		}
	}

	private sealed class Trial
	{
		internal readonly Mock<IFuturemud> World = new();
		internal readonly Mock<ICharacter> Actor = new();
		internal readonly Mock<IBody> Body = new();
		internal readonly Mock<IDrug> Drug = new();
		internal readonly Mock<ICheck> Check = new();
		internal readonly List<IGameItem> Held = [];
		internal readonly List<IWound> Wounds = [];
		internal readonly Journal Journal;
		internal readonly List<Difficulty> Rolls = [];
		internal Action? OnRoll;
		internal Outcome Result = Outcome.Pass;
		private readonly IGrab _hand = Mock.Of<IGrab>(x => x.Id == 8 && x.IdHasBeenRegistered);
		private readonly FuturemudDatabaseContext? _db;

		internal Trial(FuturemudDatabaseContext? db = null)
		{
			_db = db;
			Journal = new Journal(db);
			Drug.SetupGet(x => x.Id).Returns(36);
			Drug.SetupGet(x => x.Name).Returns("Moonleaf");
			Drug.SetupGet(x => x.DrugVectors).Returns(DrugVector.Touched);
			World.SetupGet(x => x.Drugs).Returns(new All<IDrug> { Drug.Object });
			World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			World.SetupGet(x => x.BodypartPrototypes).Returns(new All<IBodypart> { _hand });
			World.Setup(x => x.GetStaticConfiguration(It.IsAny<string>())).Returns("1d1");
			World.Setup(x => x.GetCheck(It.IsAny<CheckType>())).Returns(Check.Object);
			Actor.SetupGet(x => x.Id).Returns(3);
			Actor.SetupGet(x => x.Gameworld).Returns(World.Object);
			Actor.SetupGet(x => x.Body).Returns(Body.Object);
			Actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
			Actor.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
			Actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			Actor.Setup(x => x.GetSeverityFor(It.IsAny<IWound>())).Returns(WoundSeverity.VerySevere);
			Actor.Setup(x => x.CanManipulateItem(It.IsAny<IGameItem>())).Returns((true, ""));
			Actor.Setup(x => x.VisibleWounds(Actor.Object, WoundExaminationType.Examination)).Returns(() => Wounds);
			Body.SetupGet(x => x.Id).Returns(4);
			Body.SetupGet(x => x.Actor).Returns(Actor.Object);
			Body.SetupGet(x => x.Gameworld).Returns(World.Object);
			Body.SetupGet(x => x.Bodyparts).Returns([_hand]);
			Body.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
			Body.SetupGet(x => x.HoldLocs).Returns([_hand]);
			Body.Setup(x => x.CanUseBodypart(_hand)).Returns(CanUseBodypartResult.CanUse);
			Body.Setup(x => x.WornItemsProfilesFor(_hand)).Returns([]);
			Body.SetupGet(x => x.HeldOrWieldedItems).Returns(() => Held);
			Body.SetupGet(x => x.HeldItems).Returns(() => Held);
			Body.SetupGet(x => x.ItemsInHands).Returns(() => Held);
			Check.Setup(x => x.Check(It.IsAny<IPerceivableHaveTraits>(), It.IsAny<Difficulty>(), (IPerceivable?)null, null,
					0.0, TraitUseType.Practical, It.IsAny<(string, object)[]>()))
				.Callback(new InvocationAction(call =>
				{
					Rolls.Add((Difficulty)call.Arguments[1]!);
					OnRoll?.Invoke();
				})).Returns(() => CheckOutcome.SimpleOutcome(CheckType.BindWoundCheck, Result));
			if (db is null) return;
			db.Bodies.Add(new MudSharp.Models.Body
			{
				Id = 4, ShortDescription = "patient", FullDescription = "a patient",
				EffectData = "<Effects/>", Scars = "<Scars/>", Tattoos = "<Tattoos/>"
			});
			db.SaveChanges();
		}

		internal Mock<ICharacter> Clinician(IGameItem supply)
		{
			var medic = new Mock<ICharacter>();
			var body = new Mock<IBody>();
			medic.SetupGet(x => x.Id).Returns(91);
			medic.SetupGet(x => x.Body).Returns(body.Object);
			medic.SetupGet(x => x.State).Returns(CharacterState.Awake);
			medic.SetupGet(x => x.Gameworld).Returns(World.Object);
			medic.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			medic.SetupGet(x => x.Location).Returns(Actor.Object.Location);
			medic.Setup(x => x.ColocatedWith(Actor.Object)).Returns(true);
			medic.Setup(x => x.CanManipulateItem(supply)).Returns((true, ""));
			Actor.Setup(x => x.VisibleWounds(medic.Object, WoundExaminationType.Examination)).Returns(() => Wounds);
			body.SetupGet(x => x.Id).Returns(92);
			body.SetupGet(x => x.Actor).Returns(medic.Object);
			body.SetupGet(x => x.Gameworld).Returns(World.Object);
			body.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
			body.SetupGet(x => x.HoldLocs).Returns([_hand]);
			body.Setup(x => x.CanUseBodypart(_hand)).Returns(CanUseBodypartResult.CanUse);
			body.SetupGet(x => x.HeldOrWieldedItems).Returns([supply]);
			body.SetupGet(x => x.ItemsInHands).Returns([supply]);
			Held.Remove(supply);
			return medic;
		}

		internal SimpleOrganicWound Wound(BleedStatus status = BleedStatus.Bleeding, long id = 11, double pain = 0.0)
		{
			var row = new WoundRow
			{
				Id = id, BodyId = 4, BodypartProtoId = 8, CurrentPain = pain, CurrentDamage = 10, OriginalDamage = 10,
				DamageType = (int)DamageType.Burning, WoundType = "SimpleOrganic",
				ExtraInformation = $"<Definition><DamageDescription>burn</DamageDescription><BleedStatus>{(int)status}</BleedStatus></Definition>"
			};
			_db?.Wounds.Add(row);
			_db?.SaveChanges();
			var wound = LoadWound(row);
			Wounds.Add(wound);
			return wound;
		}

		internal SimpleOrganicWound LoadWound(WoundRow row) => new(Actor.Object, row, World.Object, Body.Object);

		internal SupplyProto Prototype(TreatmentType type, int stages = 0, int uses = 2, bool linked = false,
			bool refillable = false, TreatmentType? other = null)
		{
			var xml = new XElement("Definition", new XElement("MaximumUses", uses),
				new XElement("DifficultyStages", stages), new XElement("Refillable", refillable),
				new XElement("TreatmentType", (int)type),
				other is null ? null : new XElement("TreatmentType", (int)other),
				linked ? new TreatmentMedication(type, 36, 0.125).Save() : null);
			return new SupplyProto(World.Object, xml.ToString());
		}

		internal TreatmentGameItemComponent Supply(SupplyProto proto, long id = 70, int? remaining = null)
		{
			var item = new Mock<IGameItem>();
			item.SetupGet(x => x.Id).Returns(id);
			item.Setup(x => x.Equals(It.IsAny<IGameItem>())).Returns<IGameItem>(x => ReferenceEquals(x, item.Object));
			item.SetupGet(x => x.Gameworld).Returns(World.Object);
			item.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			var instance = new TreatmentGameItemComponent(proto, item.Object, true);
			var row = new ComponentRow
			{
				Id = id + 100, GameItemId = id, GameItemComponentProtoId = proto.Id,
				GameItemComponentProtoRevision = proto.RevisionNumber,
				Definition = instance.DefinitionFor(remaining ?? proto.MaximumUses)
			};
			_db?.GameItemComponents.Add(row);
			_db?.SaveChanges();
			var component = new TreatmentGameItemComponent(row, proto, item.Object);
			item.Setup(x => x.GetItemType<ITreatment>()).Returns(component);
			item.Setup(x => x.GetItemTypes<ITreatment>()).Returns([component]);
			Held.Add(item.Object);
			return component;
		}

		internal BedsideTreatmentStep Step(SimpleOrganicWound wound, ITreatment? supply, TreatmentType type = TreatmentType.Trauma,
			Guid? action = null, int index = 1, Func<bool>? allowed = null, long? request = null)
		{
			var raw = wound.CanBeTreated(type);
			return new(action ?? Guid.NewGuid(), index, Actor.Object, Actor.Object, wound, type, supply, raw,
				supply?.GetTreatmentDifficulty(raw) ?? raw, request, allowed ?? (() => true), Journal);
		}
	}

	[TestMethod]
	[DataRow(TreatmentType.Trauma, CheckType.BindWoundCheck, 2, Difficulty.VeryEasy)]
	[DataRow(TreatmentType.Trauma, CheckType.BindWoundCheck, -1, Difficulty.Hard)]
	[DataRow(TreatmentType.Trauma, CheckType.BindWoundCheck, 0, Difficulty.Normal)]
	[DataRow(TreatmentType.Clean, CheckType.CleanWoundCheck, 2, Difficulty.Trivial)]
	[DataRow(TreatmentType.Clean, CheckType.CleanWoundCheck, -1, Difficulty.Easy)]
	[DataRow(TreatmentType.Clean, CheckType.CleanWoundCheck, 0, Difficulty.VeryEasy)]
	[DataRow(TreatmentType.Antiseptic, CheckType.CleanWoundCheck, 2, Difficulty.Trivial)]
	[DataRow(TreatmentType.Close, CheckType.SutureWoundCheck, 2, Difficulty.VeryEasy)]
	[DataRow(TreatmentType.Close, CheckType.SutureWoundCheck, -1, Difficulty.Hard)]
	[DataRow(TreatmentType.Close, CheckType.SutureWoundCheck, 0, Difficulty.Normal)]
	[DataRow(TreatmentType.Tend, CheckType.TendWoundCheck, 2, Difficulty.VeryEasy)]
	[DataRow(TreatmentType.Tend, CheckType.TendWoundCheck, -1, Difficulty.Hard)]
	[DataRow(TreatmentType.Tend, CheckType.TendWoundCheck, 0, Difficulty.Normal)]
	public void DelayedCare_RollsOnceAtAdjustedDifficulty(TreatmentType type, CheckType check, int stages, Difficulty expected)
	{
		var f = new Trial();
		f.Wound(type == TreatmentType.Trauma ? BleedStatus.Bleeding : BleedStatus.TraumaControlled);
		var item = f.Supply(f.Prototype(type, stages));
		var actor = f.Actor.Object;
		BedsideCareAction effect = type switch
		{
			TreatmentType.Trauma => new Binding(actor, actor, item.Parent) { Journal = f.Journal },
			TreatmentType.Close => new Suturing(actor, actor, item.Parent) { Journal = f.Journal },
			TreatmentType.Tend => new TendingWounds(actor, actor, item.Parent) { Journal = f.Journal },
			_ => new CleaningWounds(actor, actor, WoundSeverity.None, true, item.Parent) { Journal = f.Journal }
		};
		Assert.AreEqual(2, item.UsesRemaining);
		effect.ExpireEffect();
		CollectionAssert.AreEqual(new[] { expected }, f.Rolls);
		f.World.Verify(x => x.GetCheck(check), Times.Once);
		Assert.AreEqual(1, item.UsesRemaining);
		Assert.AreEqual((int)type, f.Journal.Recorded.Single().TreatmentType);
		f.Body.Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	[DataRow(TreatmentType.Trauma, Difficulty.Normal)]
	[DataRow(TreatmentType.Clean, Difficulty.VeryEasy)]
	public void BareHands_UseRawDifficultyWithoutStock(TreatmentType type, Difficulty expected)
	{
		var f = new Trial();
		f.Wound(type == TreatmentType.Trauma ? BleedStatus.Bleeding : BleedStatus.TraumaControlled);
		var actor = f.Actor.Object;
		BedsideCareAction effect = type == TreatmentType.Trauma
			? new Binding(actor, actor, useItems: false) { Journal = f.Journal }
			: new CleaningWounds(actor, actor, WoundSeverity.None, false) { Journal = f.Journal };
		effect.ExpireEffect();
		CollectionAssert.AreEqual(new[] { expected }, f.Rolls);
		Assert.IsNull(f.Journal.Recorded.Single().UsesBefore);
	}

	[TestMethod]
	public void Selection_SkipsOptInStockHonoursTiesAndKeepsImpossibleIneligible()
	{
		var f = new Trial();
		var linked = f.Supply(f.Prototype(TreatmentType.Trauma, 5, linked: true), 70);
		var poor = f.Supply(f.Prototype(TreatmentType.Trauma, -1), 71);
		var best = f.Supply(f.Prototype(TreatmentType.Trauma, 2), 72);
		f.Supply(f.Prototype(TreatmentType.Trauma, 2), 73);
		Assert.AreSame(best, new TreatmentSelection(TreatmentType.Trauma, Difficulty.Normal, false, null).Best(f.Held)!.Value.Supply);
		Assert.AreSame(poor, new TreatmentSelection(TreatmentType.Trauma, Difficulty.Normal, false, poor.Parent).Best(f.Held)!.Value.Supply);
		Assert.IsNull(new TreatmentSelection(TreatmentType.Trauma, Difficulty.Impossible, false, linked.Parent).Best(f.Held));
		Assert.AreEqual(Difficulty.Impossible, linked.GetTreatmentDifficulty(Difficulty.Impossible));
		Assert.AreEqual(Difficulty.Normal, new TreatmentSelection(TreatmentType.Trauma, Difficulty.Normal, true, null).Best(f.Held)!.Value.Difficulty);
		Assert.AreEqual(Difficulty.Automatic, new TreatmentSelection(TreatmentType.Trauma, Difficulty.Normal, false, linked.Parent).Best(f.Held)!.Value.Difficulty);
		Assert.IsNull(new TreatmentSelection(TreatmentType.Close, Difficulty.Normal, false, linked.Parent).Best(f.Held));
	}

	[TestMethod]
	public void SupplyScouting_AdjustsOncePerWoundAndNeverForAnImpossibleAttempt()
	{
		var item = new Mock<IGameItem>();
		var supply = new Mock<ITreatment>();
		item.Setup(x => x.GetItemTypes<ITreatment>()).Returns([supply.Object]);
		supply.Setup(x => x.IsTreatmentType(TreatmentType.Trauma)).Returns(true);
		supply.SetupGet(x => x.UsesRemaining).Returns(2);
		supply.Setup(x => x.GetTreatmentDifficulty(Difficulty.Hard)).Returns(Difficulty.Easy);
		supply.Setup(x => x.GetTreatmentDifficulty(Difficulty.Normal)).Returns(Difficulty.VeryEasy);
		var first = new TreatmentSelection(TreatmentType.Trauma, Difficulty.Hard, false, null);
		Assert.IsGreaterThan(0.0, first.Fitness(item.Object));
		Assert.AreEqual(Difficulty.Easy, first.Best([item.Object])!.Value.Difficulty);
		var next = new TreatmentSelection(TreatmentType.Trauma, Difficulty.Normal, false, null);
		Assert.AreEqual(Difficulty.VeryEasy, next.Best([item.Object])!.Value.Difficulty);
		var impossible = new TreatmentSelection(TreatmentType.Trauma, Difficulty.Impossible, false, null);
		Assert.IsNull(impossible.Best([item.Object]));
		supply.Verify(x => x.GetTreatmentDifficulty(Difficulty.Hard), Times.Once);
		supply.Verify(x => x.GetTreatmentDifficulty(Difficulty.Normal), Times.Once);
		supply.Verify(x => x.GetTreatmentDifficulty(Difficulty.Impossible), Times.Never);
	}

	[TestMethod]
	[DataRow(TreatmentType.Trauma, Outcome.MajorFail, false)]
	[DataRow(TreatmentType.Trauma, Outcome.Fail, true)]
	[DataRow(TreatmentType.Close, Outcome.MajorFail, false)]
	[DataRow(TreatmentType.Clean, Outcome.MajorFail, true)]
	[DataRow(TreatmentType.Antiseptic, Outcome.MajorFail, true)]
	[DataRow(TreatmentType.Tend, Outcome.MajorFail, true)]
	public void FailedAttempt_OnlyContactDebitsAndDoses(TreatmentType type, Outcome outcome, bool contact)
	{
		var f = new Trial { Result = outcome };
		var wound = f.Wound(type == TreatmentType.Trauma ? BleedStatus.Bleeding : BleedStatus.TraumaControlled);
		var supply = f.Supply(f.Prototype(type, linked: true));
		var step = f.Step(wound, supply, type);
		Assert.IsTrue(step.Resolve(f.Check.Object));
		Assert.AreEqual(1, f.Rolls.Count);
		Assert.AreEqual(contact ? TreatmentDisposition.Contact : TreatmentDisposition.NoMaterial,
			(TreatmentDisposition)step.Record.Disposition);
		Assert.AreEqual(contact ? 1 : 2, supply.UsesRemaining);
		Assert.AreEqual(contact ? 0.125 : (double?)null, step.Record.ContactGrams);
		f.Body.Verify(x => x.Dose(f.Drug.Object, DrugVector.Touched, 0.125), contact ? Times.Once() : Times.Never());
		if (type == TreatmentType.Trauma) Assert.AreEqual(contact, wound.WasTraumaControlled);
		if (type == TreatmentType.Clean)
		{
			Assert.IsFalse(wound.WasCleaned);
			Assert.AreEqual(Difficulty.Impossible, wound.CanBeTreated(type));
		}
	}

	[TestMethod]
	[DataRow("held")]
	[DataRow("custody")]
	[DataRow("drug")]
	[DataRow("site")]
	[DataRow("permission")]
	[DataRow("operator")]
	public void LostAccess_DuringTheRollInterruptsWithoutASecondAttempt(string lost)
	{
		var f = new Trial();
		var wound = f.Wound();
		var supply = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var allowed = true;
		var step = f.Step(wound, supply, allowed: () => allowed);
		f.OnRoll = () =>
		{
			switch (lost)
			{
				case "held": f.Held.Clear(); break;
				case "custody": Mock.Get(supply.Parent).SetupGet(x => x.IsInProtectedCustody).Returns(true); break;
				case "drug": f.Drug.SetupGet(x => x.DrugVectors).Returns(DrugVector.Inhaled); break;
				case "site": f.Body.SetupGet(x => x.Bodyparts).Returns([]); break;
				case "operator": f.Actor.Setup(x => x.CanManipulateItem(supply.Parent)).Returns((false, "unreachable")); break;
				case "permission": allowed = false; break;
			}
		};
		Assert.IsFalse(step.Resolve(f.Check.Object));
		Assert.IsTrue(step.Interrupted);
		Assert.IsFalse(step.Resolve(f.Check.Object));
		var replay = f.Step(wound, supply, action: step.Record.ActionId);
		Assert.IsFalse(replay.Resolve(f.Check.Object));
		Assert.IsTrue(replay.Interrupted);
		Assert.AreEqual(1, f.Rolls.Count);
		Assert.AreEqual(TreatmentDisposition.Interrupted, (TreatmentDisposition)f.Journal.Recorded.Single().Disposition);
		Assert.IsFalse(wound.WasTraumaControlled);
		Assert.AreEqual(2, supply.UsesRemaining);
		f.Body.Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	public void Discard_SpendsOneUseWithoutACheckOrContact()
	{
		var f = new Trial();
		var wound = f.Wound();
		var supply = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var step = f.Step(wound, supply);
		Assert.IsTrue(step.Discard());
		Assert.IsTrue(f.Step(wound, supply, action: step.Record.ActionId).Resolve(f.Check.Object));
		Assert.AreEqual(0, f.Rolls.Count);
		Assert.AreEqual(TreatmentDisposition.Discarded, (TreatmentDisposition)f.Journal.Recorded.Single().Disposition);
		Assert.IsNull(step.Record.DrugId);
		Assert.AreEqual(1, supply.UsesRemaining);
		Assert.IsFalse(wound.WasTraumaControlled);
		f.Body.Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	[DoNotParallelize]
	public void FinalUse_ReceiptWoundAndDoseSurviveDeletionReloadAndReentrantCallbacks()
	{
		using var data = new InMemoryDatabaseTestScope();
		var db = data.Context;
		var f = new Trial(db);
		var wound = f.Wound();
		var supply = f.Supply(f.Prototype(TreatmentType.Trauma, 2, 1, true));
		var step = f.Step(wound, supply);
		var action = step.Record.ActionId;
		void Retry()
		{
			Assert.AreEqual(0, supply.UsesRemaining);
			Assert.IsTrue(f.Step(wound, supply, action: action).Resolve(f.Check.Object));
		}
		f.Body.Setup(x => x.Dose(f.Drug.Object, DrugVector.Touched, 0.125)).Callback(Retry);
		Mock.Get(supply.Parent).Setup(x => x.Delete()).Callback(() =>
		{
			db.ChangeTracker.Clear();
			var row = db.GameItemComponents.Single();
			Assert.AreEqual(0, (int)XElement.Parse(row.Definition).Element("UsesRemaining")!);
			db.GameItemComponents.Remove(row);
			db.SaveChanges();
			f.Held.Clear();
			Retry();
		});

		Assert.IsTrue(step.Resolve(f.Check.Object));
		db.ChangeTracker.Clear();
		Assert.IsFalse(db.GameItemComponents.Any());
		var reloaded = f.LoadWound(db.Wounds.Single());
		Assert.IsTrue(reloaded.WasTraumaControlled);
		var receipt = db.BedsideTreatments.Single();
		Assert.AreEqual((int)Difficulty.Normal, receipt.RawDifficulty);
		Assert.AreEqual((int)Difficulty.VeryEasy, receipt.Difficulty);
		Assert.AreEqual(1, receipt.UsesBefore);
		Assert.AreEqual(0, receipt.UsesAfter);
		Assert.AreEqual(36L, receipt.DrugId);
		var dose = RuntimeBody.RestoreDrugDoseRow(db.BodiesDrugDoses.Single(), f.Drug.Object);
		Assert.AreEqual(0.125, dose.Grams);
		Assert.AreEqual(DrugVector.Touched, dose.OriginalVector);
		var replay = f.Step(reloaded, null, action: action);
		Assert.IsTrue(replay.Resolve(f.Check.Object));
		Assert.AreEqual(receipt.Outcome, replay.Record.Outcome);
		Assert.AreEqual(receipt.ComponentId, replay.Record.ComponentId);
		Assert.AreEqual(1, f.Rolls.Count);
		f.Body.Verify(x => x.Dose(f.Drug.Object, DrugVector.Touched, 0.125), Times.Once);
		Mock.Get(supply.Parent).Verify(x => x.Delete(), Times.Once);
	}

	[TestMethod]
	[DoNotParallelize]
	public void UnresolvedAttempt_BlocksCompetingWoundAndStockUntilReconciliation()
	{
		using var data = new InMemoryDatabaseTestScope();
		var db = data.Context;
		var f = new Trial(db);
		var wound = f.Wound();
		var other = f.Wound(id: 12);
		var supply = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var ordinary = f.Supply(f.Prototype(TreatmentType.Trauma), 71);
		f.Journal.FailBeforeCommit = true;
		var first = f.Step(wound, supply);
		Assert.IsFalse(first.Resolve(f.Check.Object));
		Assert.IsFalse(first.Interrupted);
		f.Journal.FailBeforeCommit = false;
		Assert.IsFalse(f.Step(wound, supply, action: first.Record.ActionId).Resolve(f.Check.Object));
		Assert.IsFalse(f.Step(wound, ordinary, request: 11).Resolve(f.Check.Object));
		Assert.IsFalse(f.Step(other, supply).Resolve(f.Check.Object));
		Assert.AreEqual(1, f.Rolls.Count);
		Assert.AreEqual(2, supply.UsesRemaining);
		Assert.IsFalse(wound.WasTraumaControlled);
		Assert.IsFalse(f.LoadWound(db.Wounds.Find(wound.Id)!).WasTraumaControlled);
		Assert.IsFalse(db.BodiesDrugDoses.Any());
		Assert.AreEqual((int)TreatmentDisposition.Claimed, db.BedsideTreatments.Single().Disposition);
		Assert.IsTrue(f.Step(other, ordinary, request: 11).Resolve(f.Check.Object));
		Assert.AreEqual(1, ordinary.UsesRemaining);
	}

	[TestMethod]
	public void AlternativeActions_ShareOnePoolButOnlyTheConfiguredActionDeliversMedicine()
	{
		var f = new Trial();
		var wound = f.Wound();
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true, other: TreatmentType.Clean));
		Assert.IsTrue(f.Step(wound, kit).Resolve(f.Check.Object));
		Assert.IsTrue(f.Step(wound, kit, TreatmentType.Clean).Resolve(f.Check.Object));
		Assert.IsTrue(wound.WasTraumaControlled);
		Assert.IsTrue(wound.WasCleaned);
		Assert.AreEqual(0, kit.UsesRemaining);
		f.Body.Verify(x => x.Dose(f.Drug.Object, DrugVector.Touched, 0.125), Times.Once);
		Assert.IsNull(f.Journal.Recorded[1].DrugId);
		Assert.IsFalse(f.Step(f.Wound(id: 12), kit).Resolve(f.Check.Object));
		Assert.AreEqual(2, f.Rolls.Count);
	}

	[TestMethod]
	public void OneAction_TwoWoundsRecalculateDifficultyAndGetDistinctReceipts()
	{
		var f = new Trial();
		var first = f.Wound();
		var second = f.Wound(id: 12);
		f.Actor.Setup(x => x.GetSeverityFor(second)).Returns(WoundSeverity.Moderate);
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, 2, linked: true));
		var action = new Binding(f.Actor.Object, f.Actor.Object, kit.Parent) { Journal = f.Journal };
		f.OnRoll = action.ExpireEffect;
		action.ExpireEffect();
		Assert.AreEqual(1, kit.UsesRemaining);
		Assert.IsTrue(first.WasTraumaControlled);
		Assert.IsFalse(second.WasTraumaControlled);
		action.ExpireEffect();
		Assert.IsTrue(second.WasTraumaControlled);
		Assert.AreEqual(0, kit.UsesRemaining);
		CollectionAssert.AreEqual(new[] { Difficulty.VeryEasy, Difficulty.Trivial }, f.Rolls);
		Assert.AreEqual(1, f.Journal.Recorded.Select(x => x.ActionId).Distinct().Count());
		CollectionAssert.AreEqual(new[] { 1, 2 }, f.Journal.Recorded.Select(x => x.Step).ToArray());
		CollectionAssert.AreEqual(new long[] { 11, 12 }, f.Journal.Recorded.Select(x => x.WoundId).ToArray());
		f.Body.Verify(x => x.Dose(f.Drug.Object, DrugVector.Touched, 0.125), Times.Exactly(2));
		Mock.Get(kit.Parent).Verify(x => x.Delete(), Times.Once);
	}

	[TestMethod]
	[DataRow(TreatmentType.Trauma)]
	[DataRow(TreatmentType.Clean)]
	[DataRow(TreatmentType.Close)]
	[DataRow(TreatmentType.Tend)]
	public void SelectedLastUse_StopsWithWorkOutstandingWithoutSchedulingOrSwitchingKits(TreatmentType type)
	{
		var f = new Trial();
		var status = type == TreatmentType.Trauma ? BleedStatus.Bleeding : BleedStatus.TraumaControlled;
		f.Wound(status);
		f.Wound(status, 12);
		var kit = f.Supply(f.Prototype(type, uses: 1, linked: true));
		var other = f.Supply(f.Prototype(type), 71);
		var actor = f.Actor.Object;
		BedsideCareAction action = type switch
		{
			TreatmentType.Trauma => new Binding(actor, actor, kit.Parent) { Journal = f.Journal },
			TreatmentType.Clean => new CleaningWounds(actor, actor, WoundSeverity.None, true, kit.Parent) { Journal = f.Journal },
			TreatmentType.Close => new Suturing(actor, actor, kit.Parent) { Journal = f.Journal },
			_ => new TendingWounds(actor, actor, kit.Parent) { Journal = f.Journal }
		};
		action.OnTreatmentFinished = () => Assert.Fail("The second wound still needs treatment.");
		action.ExpireEffect();
		Assert.HasCount(1, f.Rolls);
		Assert.AreEqual(0, kit.UsesRemaining);
		Assert.AreEqual(2, other.UsesRemaining);
		f.Body.Verify(x => x.Dose(f.Drug.Object, DrugVector.Touched, 0.125), Times.Once);
		f.Actor.Verify(x => x.RemoveEffect(action, true), Times.Once);
		f.Actor.Verify(x => x.Reschedule(action, It.IsAny<TimeSpan>()), Times.Never);
	}

	[TestMethod]
	public void LegacyMixedPacket_UsesBothPoolsWithoutTreatingEitherAsMedicine()
	{
		var f = new Trial();
		var wound = f.Wound();
		var first = f.Supply(f.Prototype(TreatmentType.Trauma, uses: 1));
		var clean = new TreatmentGameItemComponent(f.Prototype(TreatmentType.Clean, uses: 1), first.Parent, true);
		var packet = Mock.Get(first.Parent);
		packet.Setup(x => x.GetItemTypes<ITreatment>()).Returns([first, clean]);
		Assert.IsFalse(HospitalTreatmentSupplies.CanUse(Mock.Of<IHospital>(), first.Parent));
		Assert.IsTrue(f.Step(wound, first).Resolve(f.Check.Object));
		packet.Verify(x => x.Delete(), Times.Never);
		var selection = new TreatmentSelection(TreatmentType.Clean, Difficulty.VeryEasy, false, null);
		Assert.AreSame(clean, selection.Best(f.Held)!.Value.Supply);
		Assert.IsTrue(f.Step(wound, clean, TreatmentType.Clean).Resolve(f.Check.Object));
		packet.Verify(x => x.Delete(), Times.Once);
		f.Body.Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	[DoNotParallelize]
	public void PlayerAndHospital_CannotCommitTheSameWoundThroughAReentrantCheck()
	{
		using var data = new InMemoryDatabaseTestScope();
		var f = new Trial(data.Context);
		var wound = f.Wound();
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var ordinary = f.Supply(f.Prototype(TreatmentType.Trauma), 71);
		var hospital = f.Clinician(ordinary.Parent);
		var competing = new BedsideTreatmentStep(Guid.NewGuid(), 1, hospital.Object, f.Actor.Object, wound,
			TreatmentType.Trauma, ordinary, Difficulty.Normal, Difficulty.Normal, 10, () => true, f.Journal);
		var otherCheck = new Mock<ICheck>(MockBehavior.Strict);
		f.OnRoll = () => Assert.IsFalse(competing.Resolve(otherCheck.Object));
		Assert.IsTrue(f.Step(wound, kit).Resolve(f.Check.Object));
		Assert.AreEqual(2, ordinary.UsesRemaining);
		Assert.AreEqual(1, kit.UsesRemaining);
		Assert.AreEqual(1, f.Rolls.Count);
		Assert.AreEqual(3L, data.Context.BedsideTreatments.Single().OperatorId);
		Assert.IsFalse(HospitalTreatmentSupplies.CanStage(Mock.Of<IHospital>(), kit.Parent));
		Assert.IsTrue(HospitalTreatmentSupplies.CanStage(Mock.Of<IHospital>(), ordinary.Parent));
	}

	[TestMethod]
	[DataRow(true, false)]
	[DataRow(false, false)]
	[DataRow(false, true)]
	public void HospitalReservation_RequiresCurrentAuthorityAndCannotOptIntoMedicine(bool linked, bool revokedOnRoll)
	{
		var f = new Trial();
		var wound = f.Wound();
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, linked: linked));
		var authorised = linked || revokedOnRoll;
		var finished = false;
		var action = new Binding(f.Actor.Object, f.Actor.Object, kit.Parent)
		{
			HospitalRequestId = 17, PlannedUses = new() { [kit.Parent.Id] = [TreatmentType.Trauma] },
			HospitalAuthorised = () => authorised, OnTreatmentFinished = () => finished = true, Journal = f.Journal
		};
		f.OnRoll = () => authorised = false;
		action.ExpireEffect();
		Assert.IsFalse(finished);
		Assert.IsFalse(wound.WasTraumaControlled);
		Assert.AreEqual(revokedOnRoll ? 1 : 0, f.Rolls.Count);
		Assert.AreEqual(2, kit.UsesRemaining);
		f.Body.Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	[DoNotParallelize]
	public void Refill_BothBalancesSurviveReloadCannotOverdrawOrReplayFromStaleStock()
	{
		using var data = new InMemoryDatabaseTestScope();
		var db = data.Context;
		var f = new Trial(db);
		var proto = f.Prototype(TreatmentType.Trauma, uses: 3, linked: true, refillable: true);
		var kit = f.Supply(proto, remaining: 1);
		var donor = f.Supply(proto, 71);
		var plain = f.Supply(f.Prototype(TreatmentType.Trauma, uses: 3, refillable: true), 72);
		Assert.IsFalse(BedsideTreatmentJournal.StageTransfer(db, kit, plain, 1));
		Assert.IsFalse(BedsideTreatmentJournal.StageTransfer(db, kit, donor, 3));
		Assert.IsFalse(BedsideTreatmentJournal.StageTransfer(db, donor, donor, 1));
		Assert.IsTrue(TreatmentRefill.Compatible(kit, donor, 0, out var maximum));
		Assert.AreEqual(2, maximum);
		Assert.IsTrue(BedsideTreatmentJournal.StageTransfer(db, kit, donor, maximum));
		db.SaveChanges();
		db.ChangeTracker.Clear();
		Assert.IsFalse(BedsideTreatmentJournal.StageTransfer(db, kit, donor, 1));
		TreatmentGameItemComponent Reload(TreatmentGameItemComponent x) =>
			new(db.GameItemComponents.Find(x.Id)!, proto, x.Parent);
		Assert.AreEqual(3, Reload(kit).UsesRemaining);
		Assert.AreEqual(1, Reload(donor).UsesRemaining);
		Assert.IsFalse(db.BodiesDrugDoses.Any());
		Assert.IsFalse(db.BedsideTreatments.Any());
	}

	[TestMethod]
	public void Stock_CopiesChangesAndAmbiguousSavesCannotCreateMedicine()
	{
		var f = new Trial();
		var proto = f.Prototype(TreatmentType.Trauma, 2, 3, true, true);
		var linked = f.Supply(proto, remaining: 2);
		var clone = (TreatmentGameItemComponent)linked.Copy(Mock.Of<IGameItem>(), true);
		Assert.AreEqual(0, clone.UsesRemaining);
		linked.UseTreatment();
		Assert.AreEqual(2, linked.UsesRemaining);
		var replacement = f.Supply(proto, 71);
		Mock.Get(replacement.Parent).Setup(x => x.GetItemType<TreatmentGameItemComponent>()).Returns(replacement);
		linked.HandleDieOrMorph(replacement.Parent, Mock.Of<IRoom>());
		Assert.AreEqual(0, replacement.UsesRemaining);
		var plain = f.Supply(f.Prototype(TreatmentType.Trauma), 72);
		foreach (var definition in new[] { plain.DefinitionFor(2), linked.DefinitionFor(-1), linked.DefinitionFor(4),
			         linked.DefinitionFor(2).Replace("0.125", "0.25"), "<Definition/>", "<Definition", "" })
		{
			var unverified = new TreatmentGameItemComponent(new ComponentRow { Definition = definition }, proto, linked.Parent);
			Assert.IsTrue(unverified.NeedsReconciliation);
			Assert.IsFalse(unverified.IsTreatmentType(TreatmentType.Trauma));
			Assert.IsFalse(TreatmentRefill.Compatible(unverified, linked, 1, out _));
			StringAssert.Contains(CommercialAppraisal.TreatmentStock(linked.Parent, unverified, f.Actor.Object), "cannot be verified");
		}
	}

	[TestMethod]
	public void CommercialInspection_ReadsOnlyStockWithoutRecognitionOrHiddenIngredients()
	{
		var f = new Trial();
		var linked = f.Supply(f.Prototype(TreatmentType.Trauma, uses: 3, linked: true), remaining: 2);
		var text = CommercialAppraisal.TreatmentStock(linked.Parent, linked, f.Actor.Object);
		StringAssert.Contains(text.StripANSIColour(), "2 of 3");
		Assert.IsFalse(text.Contains("Moonleaf"));
		Assert.AreEqual(3, linked.MaximumUses);
		Assert.AreEqual(2, linked.UsesRemaining);
		f.World.Verify(x => x.GetCheck(It.IsAny<CheckType>()), Times.Never);
	}

	[TestMethod]
	public void CommercialInspection_RequiresVerifiedStockEvenWhenTheCountsLookPlausible()
	{
		var supply = new Mock<ITreatment>(MockBehavior.Strict);
		supply.SetupGet(x => x.MaximumUses).Returns(3);
		supply.SetupGet(x => x.UsesRemaining).Returns(2);
		supply.SetupGet(x => x.IsValidStock).Returns(false);
		var item = new Mock<IGameItem>();
		item.Setup(x => x.GetItemTypes<ITreatment>()).Returns([supply.Object]);
		var viewer = Mock.Of<ICharacter>();
		string Inspect() => CommercialAppraisal.TreatmentStock(item.Object, supply.Object, viewer).StripANSIColour();

		StringAssert.Contains(Inspect(), "cannot be verified");
		supply.SetupGet(x => x.IsValidStock).Returns(true);
		StringAssert.Contains(Inspect(), "2 of 3");
		item.Setup(x => x.GetItemTypes<ITreatment>()).Returns([supply.Object, Mock.Of<ITreatment>()]);
		StringAssert.Contains(Inspect(), "cannot be verified");
		item.Setup(x => x.GetItemTypes<ITreatment>()).Returns([supply.Object]);
		item.Setup(x => x.GetItemType<IStackable>()).Returns(Mock.Of<IStackable>());
		StringAssert.Contains(Inspect(), "cannot be verified");
	}

	[TestMethod]
	public void MedicationBuilder_SerialisesOnlySupportedFiniteContactDoses()
	{
		var f = new Trial();
		var proto = f.Prototype(TreatmentType.Trauma, uses: -1);
		bool Set(string text) => proto.BuildingCommand(f.Actor.Object, new StringStack(text));
		Assert.IsFalse(Set("medication trauma Moonleaf 0.125"));
		Assert.IsTrue(Set("uses 1"));
		Assert.IsFalse(Set("medication clean Moonleaf 0.125"));
		Assert.IsFalse(Set("medication trauma Moonleaf 0"));
		Assert.IsFalse(Set("medication trauma Moonleaf NaN"));
		Assert.IsFalse(Set("medication trauma Moonleaf -1"));
		f.Drug.SetupGet(x => x.DrugVectors).Returns(DrugVector.Ingested);
		Assert.IsFalse(Set("medication trauma Moonleaf 0.125"));
		f.Drug.SetupGet(x => x.DrugVectors).Returns(DrugVector.Touched);
		f.Drug.SetupGet(x => x.DoseBehaviour).Returns(DrugDoseBehaviour.FixedDose);
		f.Drug.SetupGet(x => x.FixedDoseGrams).Returns(0.125);
		Assert.IsFalse(Set("medication trauma Moonleaf 0.25"));
		Assert.IsTrue(Set("medication trauma Moonleaf 0.125"));
		Assert.IsFalse(Set("uses -1"));
		Assert.IsFalse(Set("treatment trauma"));
		var reloaded = new SupplyProto(f.World.Object, proto.SaveDefinition());
		Assert.IsTrue(reloaded.ValidMedication);
		Assert.AreEqual(new TreatmentMedication(TreatmentType.Trauma, 36, 0.125), reloaded.Medication);
		Assert.IsNotNull(TreatmentGameItemComponentProto.CompositionError([reloaded, Mock.Of<IStackablePrototype>()]));
		Assert.IsNotNull(TreatmentGameItemComponentProto.CompositionError([reloaded, Mock.Of<IApplyPrototype>()]));
		Assert.IsNotNull(TreatmentGameItemComponentProto.CompositionError([reloaded, proto]));
		Assert.IsTrue(Set("medication clear"));
		Assert.IsTrue(Set("uses -1"));
		var unlimited = f.Supply(proto);
		unlimited.UseTreatment();
		Assert.AreEqual(-1, unlimited.UsesRemaining);
		Assert.IsNull(TreatmentGameItemComponentProto.CompositionError([proto, Mock.Of<IApplyPrototype>()]));
	}

	private sealed class CreamProto(IFuturemud world) : TopicalCreamGameItemComponentProto(
		new MudSharp.Models.GameItemComponentProto
		{
			Id = 41, Name = "Cream", Type = "TopicalCream",
			Definition = "<Definition><TotalGrams>2</TotalGrams></Definition>",
			EditableItem = new MudSharp.Models.EditableItem { RevisionNumber = 1, RevisionStatus = 4 }
		}, world);

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void PartialTopical_RemainsIndependentAndCannotDrainLinkedStock(bool linked)
	{
		var f = new Trial();
		f.World.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		f.World.SetupGet(x => x.MagicalSubstances).Returns(new All<MudSharp.Magic.IMagicalSubstance>());
		f.World.SetupGet(x => x.UnitManager.BaseWeightToKilograms).Returns(0.001);
		var supply = f.Supply(f.Prototype(TreatmentType.Trauma, linked: linked));
		Mock.Get(supply.Parent).SetupGet(x => x.Prototype).Returns(Mock.Of<IGameItemProto>(x => x.Id == 14));
		var cream = new TopicalCreamGameItemComponent(new CreamProto(f.World.Object), supply.Parent, true);
		Mock.Get(supply.Parent).Setup(x => x.GetItemType<IApply>()).Returns(cream);
		var site = f.Body.Object.Bodyparts.Single();
		cream.Apply(f.Body.Object, site, 0.25, null);
		Assert.AreEqual(linked ? 2.0 : 1.75, cream.GramsRemaining);
		Assert.AreEqual(2, supply.UsesRemaining);
		Assert.AreEqual(!linked, supply.IsTreatmentType(TreatmentType.Trauma));
		f.Body.Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	public void ContactDose_PreservesOtherRoutesAndDoesNotConsumeTheLiveSnapshot()
	{
		var f = new Trial();
		var touched = new DrugDosage { Drug = f.Drug.Object, Grams = 0.5, OriginalVector = DrugVector.Touched };
		var ingested = new DrugDosage { Drug = f.Drug.Object, Grams = 0.7, OriginalVector = DrugVector.Ingested };
		f.Body.SetupGet(x => x.LatentDrugDosages).Returns([touched, ingested]);
		var rows = new List<MudSharp.Models.BodyDrugDose>();
		RuntimeBody.StageContactDose(rows, f.Body.Object, f.Drug.Object, 0.125);
		Assert.AreEqual(2, rows.Count);
		Assert.AreEqual(0.625, rows.Single(x => x.OriginalVector == (int)DrugVector.Touched).Grams);
		Assert.AreEqual(0.7, rows.Single(x => x.OriginalVector == (int)DrugVector.Ingested).Grams);
		Assert.AreEqual(0.5, touched.Grams);
		f.Drug.SetupGet(x => x.DoseBehaviour).Returns(DrugDoseBehaviour.IgnoreAdditionalExposure);
		RuntimeBody.StageContactDose(rows, f.Body.Object, f.Drug.Object, 0.125);
		Assert.AreEqual(0.625, rows.Single(x => x.OriginalVector == (int)DrugVector.Touched).Grams);
	}

	[TestMethod]
	public void ContactDose_WithAnotherTransientSourcePreservesBothApplicationsOnSaveAndReload()
	{
		var f = new Trial();
		// An earlier source (e.g. a coated weapon) can remain distinct in memory even
		// though it has no spell origin to distinguish it in the saved rows.
		var other = new DrugDosage
		{
			Drug = f.Drug.Object, Grams = 0.5, OriginalVector = DrugVector.Touched, Originator = new object()
		};
		f.Body.SetupGet(x => x.LatentDrugDosages).Returns([other]);
		var rows = new List<MudSharp.Models.BodyDrugDose>();
		RuntimeBody.ReconcileDrugDoseRows(rows, [], [other]);
		RuntimeBody.StageContactDose(rows, f.Body.Object, f.Drug.Object, 0.125);
		var reloaded = rows.Select(x => RuntimeBody.RestoreDrugDoseRow(x, f.Drug.Object)).ToList();
		Assert.AreEqual(0.625, reloaded.Sum(x => x.Grams));
		Assert.IsTrue(reloaded.All(x => x.OriginalVector == DrugVector.Touched && x.SpellOriginId is null));
		RuntimeBody.ReconcileDrugDoseRows(rows, [], reloaded);
		Assert.AreEqual(0.625, rows.Sum(x => x.Grams));
		RuntimeBody.ReconcileDrugDoseRows(rows, [], [other]);
		Assert.AreEqual(0.5, rows.Single().Grams);
	}

	[TestMethod]
	[DoNotParallelize]
	public void OperatorBonus_StandardCheckAppliesItOnceAfterTheDressingAdjustment()
	{
		var f = new Trial();
		var wound = f.Wound();
		var item = f.Supply(f.Prototype(TreatmentType.Trauma, 2));
		var expression = new TraitExpression("100", f.World.Object);
		f.World.Setup(x => x.TraitExpressions.Get(500)).Returns(expression);
		f.Actor.Setup(x => x.GetCurrentBonusLevel()).Returns(10.0);
		f.Actor.SetupGet(x => x.VisionPercentage).Returns(1.0);
		var template = new MudSharp.Models.CheckTemplate { Name = "Bedside", CheckMethod = "Standard" };
		foreach (var difficulty in Enum.GetValues<Difficulty>())
			template.CheckTemplateDifficulties.Add(new() { Difficulty = (int)difficulty });
		var check = new StandardCheck(new MudSharp.Models.Check
		{
			Type = (int)CheckType.BindWoundCheck, TraitExpressionId = 500, CheckTemplate = template
		}, f.World.Object);
		var bonus = typeof(StandardCheck).GetField("_bonusesPerDifficultyLevel", BindingFlags.NonPublic | BindingFlags.Static)!;
		var previous = bonus.GetValue(null);
		try
		{
			bonus.SetValue(null, 10);
			var selection = new TreatmentSelection(TreatmentType.Trauma, wound.CanBeTreated(TreatmentType.Trauma), false, item.Parent);
			var chosen = selection.Best(f.Held)!.Value;
			var result = check.Check(f.Actor.Object, chosen.Difficulty);
			Assert.AreEqual(Difficulty.VeryEasy, result.OriginalDifficulty);
			Assert.AreEqual(Difficulty.ExtremelyEasy, result.FinalDifficulty);
			Assert.AreEqual(10.0, result.FinalBonus);
			Assert.AreEqual(1, result.ActiveBonuses.Count(x => x.Item1 == "innate"));
			Assert.IsFalse(result.ActiveBonuses.Any(x => x.Item1 == "external"));
		}
		finally
		{
			bonus.SetValue(null, previous);
		}
	}

	[TestMethod]
	[DoNotParallelize]
	public void Recovery_MissingChargeOrExposureEvidenceRequiresReview()
	{
		using var data = new InMemoryDatabaseTestScope();
		var f = new Trial(data.Context);
		var wound = f.Wound();
		var supply = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var step = f.Step(wound, supply);
		Assert.IsTrue(step.Resolve(f.Check.Object));
		var saved = data.Context.BedsideTreatments.AsNoTracking().Single();
		Assert.IsTrue(BedsideTreatmentJournal.Confirmed(step.Record, saved));
		Assert.IsFalse(BedsideTreatmentJournal.Confirmed(step.Record, null));
		var resume = f.Step(wound, null, action: step.Record.ActionId);
		saved.ContactGrams = null;
		Assert.AreEqual(TreatmentClaim.Uncertain, BedsideTreatmentJournal.Recover(resume.Record, saved));
		saved.ContactGrams = 0.125;
		saved.UsesAfter = 2;
		Assert.AreEqual(TreatmentClaim.Uncertain, BedsideTreatmentJournal.Recover(resume.Record, saved));
		saved.UsesAfter = 1;
		saved.WoundId = 42;
		Assert.IsFalse(BedsideTreatmentJournal.Confirmed(step.Record, saved));
		Assert.AreEqual(TreatmentClaim.Uncertain, BedsideTreatmentJournal.Recover(resume.Record, saved));
	}

	[TestMethod]
	public void AddingOrRepairingLinkedComponent_DoesNotRefillAnExistingItem()
	{
		var f = new Trial();
		var added = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var plain = f.Supply(f.Prototype(TreatmentType.Trauma), 71);
		TreatmentGameItemComponent.EmptyAddedMedication([added, plain]);
		Assert.AreEqual(0, added.UsesRemaining);
		Assert.AreEqual(2, plain.UsesRemaining);
	}

	[TestMethod]
	[DoNotParallelize]
	[DataRow(TreatmentType.Antiseptic, Outcome.Pass, "AntisepticProtection")]
	[DataRow(TreatmentType.AntiInflammatory, Outcome.Pass, "AntiInflammatoryTreatment")]
	[DataRow(TreatmentType.Antiseptic, Outcome.MajorFail, null)]
	[DataRow(TreatmentType.AntiInflammatory, Outcome.MajorFail, null)]
	public void CommittedBeforePublication_RestoresContactAndOnlyTheEarnedProtection(TreatmentType type,
		Outcome result, string? protection)
	{
		using var data = new InMemoryDatabaseTestScope();
		var db = data.Context;
		var f = new Trial(db) { Result = result };
		f.World.Setup(x => x.GetStaticInt("AntisepticProtectionBaseDurationSeconds")).Returns(120);
		f.World.Setup(x => x.GetStaticDouble("AntiInflammatoryBaseDurationMinutes")).Returns(2.0);
		f.World.Setup(x => x.GetStaticDouble("AntiInflammatoryPainMultiplierReductionPerStrength")).Returns(0.25);
		var body = db.Bodies.Single();
		body.EffectData = "<Effects><Effect><Type>AntisepticProtection</Type><Bodypart>6</Bodypart></Effect></Effects>";
		db.SaveChanges();
		var wound = f.Wound(BleedStatus.TraumaControlled, pain: 5.0);
		var kit = f.Supply(f.Prototype(type, linked: true));
		var step = f.Step(wound, kit, type);
		f.Journal.StopAfterCommit = true;
		Assert.ThrowsExactly<InvalidOperationException>(() => step.Resolve(f.Check.Object));
		db.ChangeTracker.Clear();
		Assert.AreEqual(1, db.BedsideTreatments.Count());
		Assert.AreEqual(0.125, db.BodiesDrugDoses.Single().Grams);
		var saved = XElement.Parse(db.Bodies.Single().EffectData).Elements("Effect").ToList();
		Assert.IsTrue(saved.Any(x => (long?)x.Element("Bodypart") == 6));
		if (protection is null)
		{
			Assert.HasCount(1, saved);
		}
		else
		{
			Assert.HasCount(2, saved);
			var effect = saved.Single(x => (long?)x.Descendants("Bodypart").Single() == 8);
			Assert.AreEqual(protection, (string?)effect.Element("Type"));
			Assert.AreEqual(120000L, (long?)effect.Element("Remaining"));
			Assert.IsTrue((bool)effect.Attribute("scheduled")!);
		}

		var reloaded = f.LoadWound(db.Wounds.Single());
		var reloadedKit = new TreatmentGameItemComponent(db.GameItemComponents.Single(),
			(TreatmentGameItemComponentProto)kit.Prototype, kit.Parent);
		Assert.AreEqual(1, reloadedKit.UsesRemaining);
		f.Journal.StopAfterCommit = false;
		Assert.IsTrue(f.Step(reloaded, reloadedKit, type, step.Record.ActionId).Resolve(f.Check.Object));
		Assert.HasCount(1, f.Rolls);
		Assert.AreEqual(0.125, db.BodiesDrugDoses.Single().Grams);
		Assert.AreEqual(1, reloadedKit.UsesRemaining);
		f.Body.Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	[DoNotParallelize]
	public void SharedPlainKit_AccountsForNativeDebitsBeforeTheNextSaveWithoutTrustingUnknownChanges()
	{
		using var data = new InMemoryDatabaseTestScope();
		var db = data.Context;
		var f = new Trial(db);
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, uses: 4));
		kit.UseTreatment();
		kit.UseTreatment();
		Assert.AreEqual(2, kit.UsesRemaining);
		Assert.AreEqual(4, (int)XElement.Parse(db.GameItemComponents.Single().Definition).Element("UsesRemaining")!);
		Assert.IsTrue(f.Step(f.Wound(), kit).Resolve(f.Check.Object));
		Assert.AreEqual(1, kit.UsesRemaining);
		var row = db.GameItemComponents.Single();
		Assert.AreEqual(1, (int)XElement.Parse(row.Definition).Element("UsesRemaining")!);
		row.Definition = kit.DefinitionFor(4);
		db.SaveChanges();
		Assert.IsFalse(f.Step(f.Wound(id: 12), kit).Resolve(f.Check.Object));
		Assert.HasCount(1, f.Rolls);
		Assert.AreEqual(1, kit.UsesRemaining);
	}

	[TestMethod]
	public void Medication_RejectsImmediateConsequencesAtAuthoringAndAfterDrugChanges()
	{
		var f = new Trial();
		var proto = f.Prototype(TreatmentType.Trauma);
		bool Link() => proto.BuildingCommand(f.Actor.Object, new StringStack("medication trauma Moonleaf 0.125"));
		f.Drug.SetupGet(x => x.DrugTypes).Returns([DrugType.Infection]);
		Assert.IsFalse(Link());
		f.Drug.SetupGet(x => x.DrugTypes).Returns([DrugType.Symptoms]);
		var info = new DrugSymptomsAdditionalInfo { OnsetPerDose = true };
		f.Drug.Setup(x => x.AdditionalInfoFor<DrugSymptomsAdditionalInfo>(DrugType.Symptoms)).Returns(info);
		Assert.IsFalse(Link());
		info.OnsetPerDose = false;
		Assert.IsTrue(Link());
		var supply = f.Supply(proto);
		Assert.IsTrue(supply.IsTreatmentType(TreatmentType.Trauma));
		info.OnsetPerDose = true;
		Assert.IsFalse(supply.IsTreatmentType(TreatmentType.Trauma));
		Assert.IsFalse(proto.ValidMedication);
		Assert.IsFalse(f.Step(f.Wound(), supply).Resolve(f.Check.Object));
		Assert.IsEmpty(f.Rolls);
		Assert.AreEqual(2, supply.UsesRemaining);
	}

	[TestMethod]
	[DoNotParallelize]
	public void DeclinedAdditionalDose_ConsumesStockAndRecordsContactWithoutAddingMoreDrug()
	{
		using var data = new InMemoryDatabaseTestScope();
		var db = data.Context;
		var f = new Trial(db);
		f.Drug.SetupGet(x => x.DoseBehaviour).Returns(DrugDoseBehaviour.IgnoreAdditionalExposure);
		f.Body.SetupGet(x => x.LatentDrugDosages).Returns(
			[new DrugDosage { Drug = f.Drug.Object, Grams = 0.5, OriginalVector = DrugVector.Ingested }]);
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		Assert.IsTrue(f.Step(f.Wound(), kit).Resolve(f.Check.Object));
		Assert.AreEqual(1, kit.UsesRemaining);
		Assert.AreEqual(0.125, db.BedsideTreatments.Single().ContactGrams);
		Assert.IsFalse(db.BodiesDrugDoses.Any());
		f.Body.Verify(x => x.Dose(f.Drug.Object, DrugVector.Touched, 0.125), Times.Once);
	}

	[TestMethod]
	[DoNotParallelize]
	[DataRow(true)]
	[DataRow(false)]
	public void TwoClinicians_OnlyTheFirstToBindCommitsAndAcknowledgesTheWork(bool hospitalFirst)
	{
		using var data = new InMemoryDatabaseTestScope();
		var f = new Trial(data.Context);
		var wound = f.Wound();
		var personal = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var ordinary = f.Supply(f.Prototype(TreatmentType.Trauma), 71);
		var acknowledged = 0;
		var doctor = f.Clinician(ordinary.Parent);
		var hospital = new Binding(doctor.Object, f.Actor.Object, ordinary.Parent)
		{
			HospitalRequestId = 23, HospitalAuthorised = () => true, Journal = f.Journal,
			OnTreatmentFinished = () => acknowledged++
		};
		var player = new Binding(f.Actor.Object, f.Actor.Object, personal.Parent) { Journal = f.Journal };
		(hospitalFirst ? hospital : player).ExpireEffect();
		(hospitalFirst ? player : hospital).ExpireEffect();
		Assert.AreEqual(hospitalFirst ? 1 : 0, acknowledged);
		Assert.IsTrue(wound.WasTraumaControlled);
		Assert.HasCount(1, f.Rolls);
		var receipt = data.Context.BedsideTreatments.Single();
		Assert.AreEqual(hospitalFirst ? 23L : (long?)null, receipt.HospitalRequestId);
		Assert.AreEqual(hospitalFirst ? 91L : 3L, receipt.OperatorId);
		Assert.AreEqual(4L, receipt.BodyId);
		Assert.AreEqual(hospitalFirst ? 2 : 1, personal.UsesRemaining);
		Assert.AreEqual(hospitalFirst ? 1 : 2, ordinary.UsesRemaining);
		Assert.AreEqual(hospitalFirst ? 0 : 1, data.Context.BodiesDrugDoses.Count());
	}

	[TestMethod]
	[DataRow("stop")]
	[DataRow("hands")]
	[DataRow("missing")]
	[DataRow("state")]
	public void LostAccess_BeforeExpiryCannotSpendOrSwitchToAnotherDressing(string reason)
	{
		var f = new Trial();
		var wound = f.Wound();
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var plain = f.Supply(f.Prototype(TreatmentType.Trauma), 71);
		var action = new Binding(f.Actor.Object, f.Actor.Object, kit.Parent) { Journal = f.Journal };
		switch (reason)
		{
			case "stop": action.RemovalEffect(); break;
			case "hands": f.Held.Remove(kit.Parent); break;
			case "missing": f.Wounds.Clear(); break;
			case "state": f.Actor.SetupGet(x => x.State).Returns(CharacterState.Unconscious); break;
		}
		action.ExpireEffect();
		Assert.IsFalse(wound.WasTraumaControlled);
		Assert.IsEmpty(f.Rolls);
		Assert.IsEmpty(f.Journal.Recorded);
		Assert.AreEqual(2, kit.UsesRemaining);
		Assert.AreEqual(2, plain.UsesRemaining);
	}

	[TestMethod]
	[DoNotParallelize]
	[DataRow("accept", true)]
	[DataRow("decline", false)]
	[DataRow("expire", false)]
	[DataRow("lost", false)]
	[DataRow("away", false)]
	[DataRow("unconscious", false)]
	public void BindCommand_OfferChecksTheSameOperatorPatientAndHeldSupplyBeforeStarting(string decision, bool starts)
	{
		var f = new Trial();
		var wound = f.Wound();
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var medic = f.Clinician(kit.Parent);
		medic.Setup(x => x.TargetActor("patient", PerceiveIgnoreFlags.None)).Returns(f.Actor.Object);
		medic.Setup(x => x.TargetHeldItem("#1")).Returns(kit.Parent);
		Accept? proposal = null;
		f.Actor.Setup(x => x.AddEffect(It.IsAny<Accept>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, _) => proposal = (Accept)effect);
		var phrasing = typeof(Accept).GetField("_standardAcceptPhrasing", BindingFlags.Static | BindingFlags.NonPublic)!;
		var original = phrasing.GetValue(null);
		try
		{
			phrasing.SetValue(null, "Accept or decline the offer.");
			typeof(HealthModule).GetMethod("Bind", BindingFlags.Static | BindingFlags.NonPublic)!
				.Invoke(null, [medic.Object, "bind patient using #1"]);
		}
		finally
		{
			phrasing.SetValue(null, original);
		}

		Assert.IsNotNull(proposal);
		medic.Verify(x => x.AddEffect(It.IsAny<Binding>(), It.IsAny<TimeSpan>()), Times.Never);
		Assert.IsFalse(wound.WasTraumaControlled);
		Assert.AreEqual(2, kit.UsesRemaining);
		Assert.IsEmpty(f.Rolls);
		switch (decision)
		{
			case "lost": Mock.Get(medic.Object.Body).SetupGet(x => x.ItemsInHands).Returns([]); break;
			case "away": medic.Setup(x => x.ColocatedWith(f.Actor.Object)).Returns(false); break;
			case "unconscious": medic.SetupGet(x => x.State).Returns(CharacterState.Unconscious); break;
		}

		if (decision == "expire") proposal.Proposal.Expire();
		else if (decision == "decline") proposal.Proposal.Reject();
		else proposal.Proposal.Accept();

		medic.Verify(x => x.AddEffect(It.IsAny<Binding>(), It.IsAny<TimeSpan>()), starts ? Times.Once() : Times.Never());
		Assert.IsFalse(wound.WasTraumaControlled);
		Assert.AreEqual(2, kit.UsesRemaining);
		Assert.IsEmpty(f.Rolls);
		f.Body.Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	[DataRow("consent")]
	[DataRow("distance")]
	[DataRow("plane")]
	public void LostAccess_BetweenStartingAndRollingPreventsTheCliniciansAttempt(string lost)
	{
		var f = new Trial();
		var wound = f.Wound();
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var doctor = f.Clinician(kit.Parent);
		f.Actor.Setup(x => x.WillingToPermitMedicalIntervention(doctor.Object)).Returns(true);
		var action = new Binding(doctor.Object, f.Actor.Object, kit.Parent) { Journal = f.Journal };
		switch (lost)
		{
			case "consent": f.Actor.Setup(x => x.WillingToPermitMedicalIntervention(doctor.Object)).Returns(false); break;
			case "distance": doctor.Setup(x => x.ColocatedWith(f.Actor.Object)).Returns(false); break;
			case "plane": f.Body.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(2)); break;
		}
		action.ExpireEffect();
		doctor.Verify(x => x.RemoveEffect(action, true), Times.Once);
		Assert.IsEmpty(f.Rolls);
		Assert.IsEmpty(f.Journal.Recorded);
		Assert.AreEqual(2, kit.UsesRemaining);
		Assert.IsFalse(wound.WasTraumaControlled);
	}

	[TestMethod]
	public void AcceptedOffer_AppliesContactOnlyToThePatientAndChargesTheClinician()
	{
		var f = new Trial();
		var wound = f.Wound();
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, linked: true));
		var doctor = f.Clinician(kit.Parent);
		var action = new Binding(doctor.Object, f.Actor.Object, kit.Parent, accepted: true) { Journal = f.Journal };
		action.ExpireEffect();
		var record = f.Journal.Recorded.Single();
		Assert.AreEqual(91L, record.OperatorId);
		Assert.AreEqual(3L, record.PatientId);
		Assert.AreEqual(4L, record.BodyId);
		Assert.IsTrue(wound.WasTraumaControlled);
		Assert.AreEqual(1, kit.UsesRemaining);
		f.Body.Verify(x => x.Dose(f.Drug.Object, DrugVector.Touched, 0.125), Times.Once);
		Mock.Get(doctor.Object.Body).Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	[DoNotParallelize]
	[DataRow(true, false)]
	[DataRow(false, false)]
	[DataRow(true, true)]
	[DataRow(false, true)]
	public void CommitReplyLost_VerifiesBeforeTheQueuedSaveCanOverwriteTheResult(bool committed, bool linked)
	{
		using var data = new InMemoryDatabaseTestScope();
		var db = data.Context;
		var f = new Trial(db);
		var kit = f.Supply(f.Prototype(TreatmentType.Trauma, uses: 4, linked: linked));
		if (!linked) kit.UseTreatment();
		var before = kit.UsesRemaining;
		var wound = f.Wound();
		f.Journal.FailBeforeCommit = !committed;
		f.Journal.FailedConfirmationReads = 1;
		var step = f.Step(wound, kit);
		Assert.AreEqual(committed, step.Resolve(f.Check.Object));
		Assert.AreEqual(2, f.Journal.ConfirmationReads);
		Assert.AreEqual(1, f.Journal.Waits);
		Assert.AreEqual(committed, wound.WasTraumaControlled);
		Assert.AreEqual(committed ? before - 1 : before, kit.UsesRemaining);

		// The native use queued this live instance before the bedside debit.
		// Exercise its ordinary save path before attempting a fresh load.
		kit.Save();
		db.SaveChanges();
		db.ChangeTracker.Clear();
		Assert.AreEqual(kit.UsesRemaining, (int)XElement.Parse(db.GameItemComponents.Single().Definition)
			.Element("UsesRemaining")!);
		Assert.AreEqual(committed, f.LoadWound(db.Wounds.Single()).WasTraumaControlled);
		Assert.AreEqual(committed && linked ? 1 : 0, db.BodiesDrugDoses.Count());
		Assert.AreEqual(committed, f.Step(wound, kit, action: step.Record.ActionId).Resolve(f.Check.Object));
		Assert.HasCount(1, f.Rolls);
		f.Body.Verify(x => x.Dose(f.Drug.Object, DrugVector.Touched, 0.125),
			committed && linked ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow(TreatmentType.Trauma)]
	[DataRow(TreatmentType.AntiInflammatory)]
	public void AutomaticSelection_SkipsProtectedStockAndCanProvideReliefWithoutAGeneralKit(TreatmentType type)
	{
		var f = new Trial();
		var actor = f.Actor.Object;
		var plan = new Mock<IInventoryPlan>();
		plan.Setup(x => x.PlanIsFeasible()).Returns(InventoryPlanFeasibility.Feasible);
		var template = new Mock<IInventoryPlanTemplate>();
		template.Setup(x => x.CreatePlan(actor)).Returns(plan.Object);
		f.World.SetupGet(x => x.Tags).Returns(new All<ITag>());
		f.World.SetupGet(x => x.BindInventoryPlanTemplate).Returns(template.Object);
		f.World.SetupGet(x => x.TendInventoryPlanTemplate).Returns(template.Object);
		f.World.Setup(x => x.GetStaticDouble("AntiInflammatoryBaseDurationMinutes")).Returns(2.0);
		var wound = f.Wound(type == TreatmentType.Trauma ? BleedStatus.Bleeding : BleedStatus.TraumaControlled, pain: 5.0);
		var sealedKit = f.Supply(f.Prototype(type, stages: 4));
		Mock.Get(sealedKit.Parent).SetupGet(x => x.IsInProtectedCustody).Returns(true);
		var available = f.Supply(f.Prototype(type, stages: 2), 71);
		BedsideCareAction action = type == TreatmentType.Trauma
			? new Binding(actor, actor) { Journal = f.Journal }
			: new TendingWounds(actor, actor) { Journal = f.Journal };
		action.ExpireEffect();
		Assert.AreEqual((int)type, f.Journal.Recorded.Single().TreatmentType);
		Assert.AreEqual(wound.Id, f.Journal.Recorded.Single().WoundId);
		Assert.AreEqual(type == TreatmentType.Trauma ? Difficulty.VeryEasy : Difficulty.Trivial, f.Rolls.Single());
		Assert.AreEqual(2, sealedKit.UsesRemaining);
		Assert.AreEqual(1, available.UsesRemaining);
		Assert.IsFalse(HospitalTreatmentSupplies.CanStage(Mock.Of<IHospital>(), sealedKit.Parent));
	}
}
