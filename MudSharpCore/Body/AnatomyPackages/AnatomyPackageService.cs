#nullable enable

using System.Data;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Body.AnatomyPackages;

internal static class AnatomyPackageService
{
	internal sealed record ImpactPreview(string Summary, string? Digest);
	internal sealed record ApplicationReceipt(string Summary, IReadOnlyList<AnatomyImpactDisposition> Items);

	internal static ApplicationReceipt? Receipt(AnatomyChangePackage package) =>
		package.Status == "Applied" && package.Report.StartsWith('{') ? JsonSerializer.Deserialize<ApplicationReceipt>(package.Report) : null;

	internal static ImpactPreview? ReviewedImpact(AnatomyChangePackage package) =>
		package.Status is "Submitted" or "Approved" or "Queued" && package.Report.StartsWith('{')
			? JsonSerializer.Deserialize<ImpactPreview>(package.Report) : null;

	internal static bool RecordImpact(FuturemudDatabaseContext db, long id, long version, ImpactPreview result)
	{
		var current = db.AnatomyChangePackages.Find(id);
		if (current is null || current.Version != version || current.Status != "Submitted") return false;
		current.Report = JsonSerializer.Serialize(result);
		Save(db, current);
		return true;
	}

	internal static List<AnatomyEdit> Edits(AnatomyChangePackage package) =>
		JsonSerializer.Deserialize<List<AnatomyEdit>>(package.Edits) ?? throw new InvalidOperationException("Missing anatomy draft.");

	private static Dictionary<long, string> Baselines(AnatomyChangePackage package) =>
		JsonSerializer.Deserialize<Dictionary<long, string>>(package.Baselines) ?? throw new InvalidOperationException("Missing anatomy baselines.");

	internal static AnatomyChangePackage Create(FuturemudDatabaseContext db, long accountId, string name)
	{
		if (string.IsNullOrWhiteSpace(name) || name.Length > 120) throw new ArgumentException("Use a package name of 1 to 120 characters.");
		using var transaction = db.Database.IsRelational() ? db.Database.BeginTransaction() : null;
		var package = new AnatomyChangePackage { OwnerAccountId = accountId, Name = name, Edits = "[]", Baselines = "{}", UpdatedUtc = DateTime.UtcNow };
		db.AnatomyChangePackages.Add(package);
		db.SaveChanges();
		Select(db, accountId, package.Id);
		transaction?.Commit();
		return package;
	}

	internal static void Select(FuturemudDatabaseContext db, long accountId, long? packageId)
	{
		var selection = db.AnatomyPackageSelections.Find(accountId);
		if (packageId.HasValue)
		{
			if (selection is null)
				db.AnatomyPackageSelections.Add(new AnatomyPackageSelection { AccountId = accountId, PackageId = packageId.Value });
			else selection.PackageId = packageId.Value;
		}
		else if (selection is not null) db.AnatomyPackageSelections.Remove(selection);
		db.SaveChanges();
	}

	internal static bool Visible(AnatomyChangePackage package, long accountId, bool reviewer) =>
		package.OwnerAccountId == accountId || reviewer && package.Status is not ("Draft" or "Discarded");

	internal static void EnsureAuthor(AnatomyChangePackage package, long accountId)
	{
		if (package.OwnerAccountId != accountId || package.Status != "Draft")
			throw new InvalidOperationException("Only the author can change an under-design package.");
	}

	internal static void Save(FuturemudDatabaseContext db, AnatomyChangePackage package)
	{
		package.Version++;
		package.UpdatedUtc = DateTime.UtcNow;
		db.SaveChanges();
	}

	internal static void Stage(FuturemudDatabaseContext db, AnatomyChangePackage package, long author, long prototype, long part, string field, string after)
		=> Stage(db, package, author, prototype, [(part, field, after)]);

	internal static void Stage(FuturemudDatabaseContext db, AnatomyChangePackage package, long author, long prototype,
		IEnumerable<(long Part, string Field, string Value)> assignments)
	{
		EnsureAuthor(package, author);
		var edits = Edits(package);
		var baselines = Baselines(package);
		foreach (var (part, field, input) in assignments)
		{
			var after = field == "part-type" ? AnatomyPartCapabilities.Normalize(input) ?? throw new ArgumentException("Choose Wear, Wielding, Grabbing or GrabbingWielding.") : input;
			var index = edits.FindIndex(e => e.PrototypeId == prototype && e.PartId == part && e.Field == field);
			string before = index >= 0 ? edits[index].Before : AnatomyPackageFields.Read(db, prototype, part, field);
			if (index >= 0) edits.RemoveAt(index);
			if (before != after) edits.Add(new AnatomyEdit(prototype, part, field, before, after));
		}
		var owners = AnatomyNewDefinitions.Dependencies(db, edits);
		foreach (var id in owners.Where(id => !baselines.ContainsKey(id))) baselines[id] = AnatomyBaseline.Capture(db, id);
		foreach (var id in baselines.Keys.Except(owners).ToArray()) baselines.Remove(id);
		package.Edits = JsonSerializer.Serialize(edits);
		package.Baselines = JsonSerializer.Serialize(baselines);
		package.Report = string.Empty;
		Save(db, package);
	}

	internal static List<string> Validate(FuturemudDatabaseContext db, AnatomyChangePackage package)
	{
		var edits = Edits(package);
		if (edits.Count == 0) return ["The package contains no changes."];
		var baselines = Baselines(package);
		foreach (var id in AnatomyNewDefinitions.Dependencies(db, edits).Union(baselines.Keys))
		{
			if (!baselines.TryGetValue(id, out var baseline) || baseline != AnatomyBaseline.Capture(db, id))
				return [$"Prototype #{id} or its anatomy dependencies changed since drafting. Review the changes and rebase before submitting."];
		}
		return AnatomyPackageFields.Validate(db, edits);
	}

	internal static void Rebase(FuturemudDatabaseContext db, AnatomyChangePackage package, long account)
	{
		EnsureAuthor(package, account);
		var edits = Edits(package);
		// A rebase adopts changes elsewhere; never silently overwrite somebody's edit to the very same field.
		foreach (var e in edits)
			if (AnatomyPackageFields.Read(db, e.PrototypeId, e.PartId, e.Field) != e.Before)
				throw new InvalidOperationException($"The published value for {e.Field} on #{e.PartId} changed. Undo that entry and stage it again.");
		package.Baselines = JsonSerializer.Serialize(AnatomyNewDefinitions.Dependencies(db, edits).ToDictionary(id => id, id => AnatomyBaseline.Capture(db, id)));
		package.Report = string.Empty;
		Save(db, package);
	}

	internal static void Transition(FuturemudDatabaseContext db, AnatomyChangePackage package, long account, bool reviewer, string action, string argument)
	{
		bool own = account == package.OwnerAccountId;
		switch (action)
		{
			case "adopt" when reviewer && package.Status == "Proposed" && package.OwnerAccountId == 0:
				package.OwnerAccountId = account;
				package.Status = "Draft";
				package.Report = string.Empty;
				break;
			case "policy" when own && package.Status == "Draft":
				if (argument is not ("block" or "inventory" or "drop" or "delete")) throw new ArgumentException("Choose block, inventory, drop or delete.");
				package.Policy = argument;
				break;
			case "submit" when own && package.Status == "Draft":
				var errors = Validate(db, package);
				if (errors.Count != 0) throw new InvalidOperationException(string.Join("\n", errors.Take(25)));
				package.Status = "Submitted";
				package.Report = string.Empty;
				break;
			case "approve" when reviewer && package.Status == "Submitted":
				if (package.Policy != "block" && ReviewedImpact(package)?.Digest is null)
					throw new InvalidOperationException("Run bodypackage impact on the submitted revision and review the item dispositions before approving it.");
				package.Status = "Approved";
				package.ReviewerAccountId = account;
				break;
			case "return" when reviewer && package.Status is "Submitted" or "Approved" or "Blocked":
			case "reopen" when own && package.Status is "Submitted" or "Blocked" or "Approved":
				package.Status = "Draft";
				package.ReviewerAccountId = null;
				package.QueuedByAccountId = null;
				package.Report = argument;
				break;
			case "queue" when reviewer && package.Status == "Approved":
				if (package.Policy != "block" && argument != $"force {package.Policy}")
					throw new ArgumentException($"The reviewed disposition is {package.Policy}. Enter bodypackage queue force {package.Policy} to queue it.");
				if (package.Policy == "block" && argument.Length != 0) throw new ArgumentException("The reviewed package blocks displacement. Use bodypackage queue.");
				package.Status = "Queued";
				package.QueuedByAccountId = account;
				break;
			case "unqueue" when reviewer && package.Status == "Queued":
				package.Status = "Approved";
				package.QueuedByAccountId = null;
				break;
			case "discard" when own && package.Status == "Draft":
				package.Status = "Discarded";
				if (db.AnatomyPackageSelections.Find(account) is { } selection) db.AnatomyPackageSelections.Remove(selection);
				break;
			default: throw new InvalidOperationException($"The {action} action is unavailable to this account while the package is {package.Status}.");
		}
		Save(db, package);
	}

	internal static ImpactPreview Preview(FuturemudDatabaseContext db, AnatomyChangePackage package, int page = 1)
	{
		var errors = Validate(db, package);
		if (errors.Count > 0) return new(string.Join("\n", errors.Take(25)), null);
		var edits = Edits(package);
		var report = AnatomyImpactInspector.Inspect(db, edits, package.Policy, false, page);
		return new(AnatomyImpactScope.Describe(db, edits) + "\n" + report.Summary, report.CanApply ? report.DispositionFingerprint : null);
	}

	internal static void RunStartupQueue()
	{
		using var scope = FMDB.BeginIndependentScope(requireWrites: true);
		using var session = new FMDB();
		var db = FMDB.Context;
		var queued = db.AnatomyChangePackages.AsNoTracking().Where(x => x.Status == "Queued").OrderBy(x => x.Id).Select(x => x.Id).ToList();
		foreach (var id in queued)
		{
			try { ApplyQueued(db, id); }
			catch (Exception error)
			{
				// The transaction has unwound. Never save tracked partial dispositions in the failure receipt.
				db.ChangeTracker.Clear();
				var failed = db.AnatomyChangePackages.Find(id);
				if (failed?.Status != "Queued") continue;
				failed.Status = "Blocked";
				failed.Report = $"Startup could not apply this package ({error.GetType().Name}). See the server log for package #{id}.";
				Console.WriteLine($"Anatomy change package #{id}: {error}");
				Save(db, failed);
			}
			finally { db.ChangeTracker.Clear(); }
		}
	}

	internal static void ApplyQueued(FuturemudDatabaseContext db, long id)
	{
		using var transaction = db.Database.IsRelational() ? db.Database.BeginTransaction(IsolationLevel.Serializable) : null;
		var package = db.AnatomyChangePackages.Single(x => x.Id == id);
		if (package.Status != "Queued") return;
		var errors = Validate(db, package);
		var edits = Edits(package);
		AnatomyImpactReport? report = null;
		if (errors.Count == 0)
		{
			report = AnatomyImpactInspector.Inspect(db, edits, package.Policy, false);
			if (!report.CanApply) errors.Add(report.Summary);
			else if (package.Policy != "block" && ReviewedImpact(package)?.Digest != report.DispositionFingerprint)
				errors.Add("The affected items or destinations changed after review. Reopen the package and inspect the new impact before queueing it again.");
		}
		if (errors.Count == 0)
		{
			var dispositions = report!.DisplacedItemCount == 0 ? report : AnatomyImpactInspector.Inspect(db, edits, package.Policy, true);
			if (!dispositions.CanApply) throw new InvalidOperationException(dispositions.Summary);
			AnatomyPackageFields.Apply(db, edits);
			package.Report = JsonSerializer.Serialize(new ApplicationReceipt(dispositions.Summary, dispositions.Dispositions));
			package.Status = "Applied";
		}
		else
		{
			package.Status = "Blocked";
			package.Report = string.Join("\n", errors.Take(25));
		}
		Save(db, package);
		transaction?.Commit();
		Console.WriteLine($"Anatomy change package #{package.Id} finished startup processing with status {package.Status}.");
	}
}
