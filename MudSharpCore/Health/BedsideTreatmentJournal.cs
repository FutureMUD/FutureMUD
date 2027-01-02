#nullable enable

using System.Data;
using System.Xml;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Lending;
using MudSharp.GameItems.Components;
using MudSharp.Models;
using MudSharp.RPG.Checks;
using RuntimeBody = MudSharp.Body.Implementations.Body;

namespace MudSharp.Health;

/// <summary>
/// The claim survives a failed check or ambiguous commit. A new attempt cannot use a
/// wound or a dressing with an unresolved claim. No callback runs in the transaction.
/// </summary>
internal sealed class BedsideTreatmentJournal : ITreatmentJournal
{
	internal static readonly BedsideTreatmentJournal Instance = new();

	internal static bool StorageError(Exception exception) =>
		LoanService.IsDatabaseFailure(exception) ||
		exception is InvalidOperationException or XmlException or FormatException or OverflowException;

	private static bool SameAttempt(BedsideTreatment current, BedsideTreatment saved) =>
		saved.ActionId == current.ActionId && saved.Step == current.Step && saved.WoundId == current.WoundId &&
		saved.OperatorId == current.OperatorId && saved.PatientId == current.PatientId && saved.BodyId == current.BodyId &&
		saved.BodypartId == current.BodypartId && saved.TreatmentType == current.TreatmentType &&
		saved.HospitalRequestId == current.HospitalRequestId;

	private static bool Complete(BedsideTreatment saved)
	{
		var disposition = (TreatmentDisposition)saved.Disposition;
		if (disposition is not (TreatmentDisposition.Contact or TreatmentDisposition.NoMaterial
			    or TreatmentDisposition.Discarded or TreatmentDisposition.Interrupted) ||
		    saved.ItemId.HasValue != saved.ComponentId.HasValue || saved.ComponentId.HasValue != saved.UsesBefore.HasValue ||
		    saved.ItemId is <= 0 || saved.ComponentId is <= 0 || saved.DrugId.HasValue != saved.ContactGrams.HasValue ||
		    saved.DrugId is <= 0 || saved.ContactGrams is { } dose &&
		    (disposition != TreatmentDisposition.Contact || !double.IsFinite(dose) || dose <= 0.0))
			return false;

		if (disposition == TreatmentDisposition.Interrupted)
			return saved.UsesAfter == saved.UsesBefore;
		if (disposition == TreatmentDisposition.Discarded
			    ? saved.Outcome != (int)Outcome.NotTested
			    : saved.Outcome is null or < (int)Outcome.MajorFail or > (int)Outcome.MajorPass)
			return false;

		if (disposition == TreatmentDisposition.NoMaterial) return saved.UsesAfter == saved.UsesBefore;
		return saved.UsesBefore is > 0 && saved.UsesAfter == saved.UsesBefore - 1 ||
		       saved.UsesBefore == -1 && saved.UsesAfter == -1 && saved.DrugId is null;
	}

	internal static TreatmentClaim Recover(BedsideTreatment current, BedsideTreatment saved)
	{
		// After a restart the original item may no longer exist. The receipt owns
		// its identity. A different live item must never be substituted on replay.
		if (!SameAttempt(current, saved) || !Complete(saved) ||
		    (current.ItemId is not null || current.ComponentId is not null) &&
		    (saved.ItemId != current.ItemId || saved.ComponentId != current.ComponentId))
			return TreatmentClaim.Uncertain;

		current.ItemId = saved.ItemId;
		current.ComponentId = saved.ComponentId;
		current.StartedUtc = saved.StartedUtc;
		current.Difficulty = saved.Difficulty;
		current.RawDifficulty = saved.RawDifficulty;
		current.Outcome = saved.Outcome;
		current.Disposition = saved.Disposition;
		current.UsesBefore = saved.UsesBefore;
		current.UsesAfter = saved.UsesAfter;
		current.DrugId = saved.DrugId;
		current.ContactGrams = saved.ContactGrams;
		return TreatmentClaim.Completed;
	}

	internal static bool Confirmed(BedsideTreatment expected, BedsideTreatment? saved) =>
		saved is not null && Complete(saved) && SameAttempt(expected, saved) &&
		saved.ComponentId == expected.ComponentId && saved.ItemId == expected.ItemId &&
		saved.RawDifficulty == expected.RawDifficulty && saved.Difficulty == expected.Difficulty &&
		saved.Outcome == expected.Outcome && saved.Disposition == expected.Disposition &&
		saved.UsesBefore == expected.UsesBefore && saved.UsesAfter == expected.UsesAfter &&
		saved.DrugId == expected.DrugId && saved.ContactGrams == expected.ContactGrams;

	public TreatmentClaim Claim(BedsideTreatmentStep step)
	{
		var record = step.Record;
		if (record.WoundId <= 0 || record.BodyId <= 0 || record.ComponentId is <= 0 || record.ActionId == Guid.Empty || record.Step < 1) return TreatmentClaim.Uncertain;
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var db = FMDB.Context;
			using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
			var claim = StageClaim(db, record, step.Supply as TreatmentGameItemComponent);
			if (claim != TreatmentClaim.New) return claim;
			db.SaveChanges();
			transaction.Commit();
			return TreatmentClaim.New;
		}
		catch (Exception error) when (StorageError(error))
		{
			return TreatmentClaim.Uncertain;
		}
	}

	internal static TreatmentClaim StageClaim(FuturemudDatabaseContext db, BedsideTreatment record,
		TreatmentGameItemComponent? supply)
	{
		if (db.BedsideTreatments.Find(record.ActionId, record.Step) is { } previous)
			return Recover(record, previous);

		if (db.BedsideTreatments.Any(x => x.WoundId == record.WoundId && x.Disposition == 0) ||
		    record.ComponentId is { } id && PendingStock(db, id) ||
		    db.Wounds.Find(record.WoundId) is not { } wound || wound.BodyId != record.BodyId ||
		    wound.BodypartProtoId != record.BodypartId)
			return TreatmentClaim.Uncertain;

		if (supply is not null)
		{
			if (Stock(db, supply) is not { } stock) return TreatmentClaim.Uncertain;
			// Include only a known, unsaved native debit. All other mismatches
			// require reconciliation before a bedside roll can begin.
			if (!supply.MatchesSavedStock(stock, supply.UsesRemaining))
				stock.Definition = supply.DefinitionFor(supply.UsesRemaining);
		}

		db.BedsideTreatments.Add(record);
		return TreatmentClaim.New;
	}

	internal static bool StageResult(FuturemudDatabaseContext db, BedsideTreatmentStep step)
	{
		var record = step.Record;
		var row = db.BedsideTreatments.Find(record.ActionId, record.Step);
		if (row is not { Disposition: (int)TreatmentDisposition.Claimed } ||
		    !SameAttempt(record, row) || row.ItemId != record.ItemId || row.ComponentId != record.ComponentId ||
		    row.UsesBefore != record.UsesBefore || row.Difficulty != record.Difficulty ||
		    row.RawDifficulty != record.RawDifficulty || !Complete(record)) return false;

		if (record.Disposition != (int)TreatmentDisposition.Interrupted)
		{
			if (db.Wounds.Find(record.WoundId) is not { } wound || wound.BodyId != record.BodyId ||
			    wound.BodypartProtoId != record.BodypartId) return false;

			if (record.Disposition != (int)TreatmentDisposition.Discarded)
				wound.ExtraInformation = step.Wound.SaveExtras();
			if (record.UsesAfter != record.UsesBefore)
			{
				if (step.Supply is not TreatmentGameItemComponent component || Stock(db, component) is not { } stock)
					return false;
				stock.Definition = component.DefinitionFor(record.UsesAfter!.Value);
			}

			if (step.Drug is not null || step.Protection is not null)
			{
				var body = db.Bodies.Find(record.BodyId);
				if (body is null || step.Protection?.Stage(body) == false) return false;
				if (step.Drug is { } drug)
				{
					db.Entry(body).Collection(x => x.BodiesDrugDoses).Load();
					RuntimeBody.StageContactDose(body.BodiesDrugDoses, step.Body, drug, record.ContactGrams!.Value);
				}
			}
		}

		db.Entry(row).CurrentValues.SetValues(record);
		return true;
	}

	internal static bool StageTransfer(FuturemudDatabaseContext db, TreatmentGameItemComponent kit,
		TreatmentGameItemComponent donor, int amount)
	{
		if (amount <= 0 || !TreatmentRefill.Compatible(kit, donor, amount, out _)) return false;
		if (kit.Id == donor.Id || PendingStock(db, kit.Id) || PendingStock(db, donor.Id) ||
		    Stock(db, kit) is not { } target || Stock(db, donor) is not { } source)
			return false;
		target.Definition = kit.DefinitionFor(kit.UsesRemaining + amount);
		source.Definition = donor.DefinitionFor(donor.UsesRemaining - amount);
		return true;
	}

	private static bool PendingStock(FuturemudDatabaseContext db, long componentId) =>
		db.BedsideTreatments.Any(x => x.ComponentId == componentId && x.Disposition == 0);

	private static GameItemComponent? Stock(FuturemudDatabaseContext db, TreatmentGameItemComponent supply) =>
		db.GameItemComponents.Find(supply.Id) is { } row && supply.MatchesSavedStock(row) ? row : null;

	// A lost COMMIT reply cannot release the game thread with the old body
	// and inventory still queued for saving. As with other atomic transfers,
	// read on a fresh connection under a lock that waits for the first writer.
	private static T LockedRead<T>(Func<FuturemudDatabaseContext, T> query)
	{
		using var scope = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
		return query(db);
	}

	private static void WaitForDatabase() => System.Threading.Thread.Sleep(TimeSpan.FromSeconds(2));

	internal static bool VerifyResult(BedsideTreatment expected, Func<BedsideTreatment?> read, Action? wait = null) =>
		LoanService.VerifyCommit(() => Confirmed(expected, read()), wait ?? WaitForDatabase);

	public bool Commit(BedsideTreatmentStep step)
	{
		var committing = false;
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var db = FMDB.Context;
			using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
			if (!StageResult(db, step)) return false;
			db.SaveChanges();
			committing = true;
			transaction.Commit();
			return true;
		}
		catch (Exception error) when (StorageError(error))
		{
			var key = step.Record;
			if (committing)
				return VerifyResult(key, () => LockedRead(db => db.BedsideTreatments.Find(key.ActionId, key.Step)));

			step.Operator.Gameworld.DebugMessage($"Bedside treatment {key.ActionId}/{key.Step} failed to save ({error.GetType().Name}).");
			return false;
		}
	}

	internal static bool Transfer(TreatmentGameItemComponent kit, TreatmentGameItemComponent donor, int amount)
	{
		var committing = false;
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var db = FMDB.Context;
			using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
			if (!StageTransfer(db, kit, donor, amount)) return false;
			db.SaveChanges();
			committing = true;
			transaction.Commit();
			return true;
		}
		catch (Exception error) when (StorageError(error))
		{
			if (!committing) return false;
			return LoanService.VerifyCommit(() => LockedRead(db =>
				db.GameItemComponents.Find(kit.Id) is { } destination &&
				kit.MatchesSavedStock(destination, kit.UsesRemaining + amount) &&
				db.GameItemComponents.Find(donor.Id) is { } source &&
				donor.MatchesSavedStock(source, donor.UsesRemaining - amount)), WaitForDatabase);
		}
	}
}
