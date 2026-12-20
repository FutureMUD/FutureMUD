#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.RPG.Law;

namespace DatabaseSeeder.Seeders;

public partial class LawSeeder
{
	private const string OffencePrompt =
		"Enter #3none#F or select by name, separated by spaces or commas, from Murder, Treason, Rebellion, Kidnapping, Arson, Mutiny and Apostasy. Select only offences being installed. ";

	private static readonly CrimeTypes[] EligibleOffences =
	[
		CrimeTypes.Murder, CrimeTypes.Treason, CrimeTypes.Rebellion, CrimeTypes.Kidnapping,
		CrimeTypes.Arson, CrimeTypes.Mutiny, CrimeTypes.Apostasy
	];

	private HashSet<CrimeTypes> _capitalOffences = [];
	private HashSet<CrimeTypes> _lethalForce = [];
	private HashSet<string> _witnessNames = new(StringComparer.OrdinalIgnoreCase);
	private HashSet<string> _aiNames = new(StringComparer.OrdinalIgnoreCase);
	private HashSet<string> _progNames = new(StringComparer.OrdinalIgnoreCase);
	private long _contrabandTagId;
	private bool _reviewingAuthority;

	// A preview or targeted repair must not replace the remembered installation choices.
	public IReadOnlyDictionary<string, string> NormalizeAnswers(IReadOnlyDictionary<string, string> answers) =>
		_reviewingAuthority ? new Dictionary<string, string>() : answers;

	private static (bool Success, string Error) ValidateOffences(string answer, FuturemudDatabaseContext context)
	{
		try
		{
			ParseOffences(answer);
			return (true, string.Empty);
		}
		catch (ArgumentException ex)
		{
			return (false, ex.Message);
		}
	}

	private static HashSet<CrimeTypes> ParseOffences(string answer)
	{
		if (answer.Trim().EqualTo("none"))
		{
			return [];
		}

		var tokens = answer.Split([',', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var choices = EligibleOffences.ToDictionary(x => x.ToString(), StringComparer.OrdinalIgnoreCase);
		if (tokens.Length == 0 || tokens.Any(x => !choices.ContainsKey(x)))
		{
			throw new ArgumentException(OffencePrompt);
		}

		return tokens.Select(x => choices[x]).ToHashSet();
	}

	private static List<LegalAuthority> ExistingAuthorities(FuturemudDatabaseContext context, string name) =>
		context.LegalAuthorities.AsEnumerable().Where(x => x.Name.Trim().EqualTo(name.Trim())).ToList();

	private static bool IsNewAuthority(FuturemudDatabaseContext context, IReadOnlyDictionary<string, string> answers) =>
		!answers.TryGetValue("name", out var name) || ExistingAuthorities(context, name).Count == 0;

	private static Currency? ResolveCurrency(FuturemudDatabaseContext context, string answer)
	{
		answer = answer.Trim();
		if (long.TryParse(answer, out var id))
		{
			return context.Currencies.Find(id);
		}

		if (answer.Length == 0)
		{
			return null;
		}

		var matches = context.Currencies.AsEnumerable()
			.Where(x => x.Name.StartsWith(answer, StringComparison.InvariantCultureIgnoreCase))
			.ToList();
		var exact = matches.Where(x => x.Name.EqualTo(answer)).ToList();
		return exact.Count == 1 ? exact[0] : matches.Count == 1 ? matches[0] : null;
	}

	private static string UniqueName(string preferred, HashSet<string> names, string suffix)
	{
		if (names.Add(preferred))
		{
			return preferred;
		}

		var candidate = preferred + suffix;
		for (var i = 2; !names.Add(candidate); ++i)
		{
			candidate = preferred + suffix + i;
		}

		return candidate;
	}

	private static bool IsContraband(CrimeTypes type) => type is CrimeTypes.SellingContraband or
		CrimeTypes.PossessingContraband or CrimeTypes.TrafficingContraband;

	private static string ContrabandCondition(long id) => id > 0
		? $"if (IsNull(@item))\n  return false\nend if\nreturn IsTagged(@item, {id})"
		: "return false";

	private static bool ManualByDefault(CrimeTypes type) => type is CrimeTypes.PublicIntoxication or
		CrimeTypes.Kidnapping or CrimeTypes.AttemptedMurder;

	// A law and its applicability program form a single unit of ownership. Even a
	// change to just a class join or a parameter is enough to decline repair.
	private Dictionary<string, string> Snapshot(Law law)
	{
		var prog = law.LawAppliesProg;
		return new Dictionary<string, string>
		{
			["definition"] = JsonSerializer.Serialize(new
			{
				AuthorityName, law.Id, law.Name, law.LegalAuthorityId, law.CrimeType, law.ActivePeriod,
				law.EnforcementStrategy, law.PunishmentStrategy, law.LawAppliesProgId, law.EnforcementPriority,
				law.CanBeArrested, law.CanBeOfferedBail,
				Offenders = law.LawsOffenderClasses.Select(x => x.LegalClassId).Order(),
				Victims = law.LawsVictimClasses.Select(x => x.LegalClassId).Order(),
				Program = prog is null ? null : new
				{
					prog.FunctionName, prog.FunctionText, prog.FunctionComment, prog.Category, prog.Subcategory,
					prog.Public, prog.ReturnTypeDefinition, prog.StaticType, prog.AcceptsAnyParameters,
					Parameters = prog.FutureProgsParameters.OrderBy(x => x.ParameterIndex)
						.Select(x => new { x.ParameterIndex, x.ParameterName, x.ParameterTypeDefinition })
				}
			}),
			["automatic"] = law.CanBeAppliedAutomatically.ToString(),
			["suppress"] = law.DoNotAutomaticallyApplyRepeats.ToString()
		};
	}

	private List<Law> LoadLaws() =>
		Context.Laws.Where(x => x.LegalAuthorityId == Authority.Id)
			.Include(x => x.LawsOffenderClasses)
			.Include(x => x.LawsVictimClasses)
			.Include(x => x.LawAppliesProg).ThenInclude(x => x.FutureProgsParameters)
			.AsSplitQuery()
			.OrderBy(x => x.Id)
			.ToList();

	private string ModuleKey => $"Authority:{Authority.Id}";

	private void RecordLawBaselines()
	{
		var laws = LoadLaws();
		var absent = _capitalOffences.Union(_lethalForce)
			.Except(laws.Where(x => x.CanBeArrested).Select(x => (CrimeTypes)x.CrimeType)).ToList();
		if (absent.Count > 0)
		{
			throw new ArgumentException($"Cannot apply a capital or lethal option to an absent offence: {string.Join(", ", absent)}.");
		}

		foreach (var law in laws)
		{
			var record = new SeederManagedRecord
			{
				Seeder = nameof(LawSeeder), Module = ModuleKey, EntityType = nameof(Law),
				StableKey = $"Law:{law.Id}", LogicalId = law.Id, ManifestVersion = "1", AppliedAt = DateTime.UtcNow
			};
			var fields = Snapshot(law);
			SeederManagedRecordReconciler.Reconcile(record, fields, fields, true, new List<string>());
			Context.SeederManagedRecords.Add(record);
		}
	}

	private static bool Unchanged(SeederManagedRecord record, Dictionary<string, string> current)
	{
		var comparison = new SeederManagedRecord();
		SeederManagedRecordReconciler.Reconcile(comparison, current, current, true, new List<string>());
		return !record.Retired && comparison.SeedBaseline == record.SeedBaseline &&
		       comparison.AppliedFingerprint == record.AppliedFingerprint;
	}

	private string ReviewExisting(bool repair)
	{
		AuthorityName = Authority.Name;
		var laws = LoadLaws();
		var records = Context.SeederManagedRecords.Where(x => x.Seeder == nameof(LawSeeder) &&
			x.Module == ModuleKey && x.EntityType == nameof(Law)).ToList();
		var tags = Context.Tags.Select(x => x.Id).AsEnumerable().Select(ContrabandCondition).ToHashSet();
		var changes = new List<string>();
		var messages = new List<string>();
		foreach (var missing in records.Where(r => laws.All(l => l.Id != r.LogicalId)))
		{
			messages.Add($"{missing.StableKey} was removed or reassigned. Preserved.");
		}

		foreach (var law in laws)
		{
			var type = (CrimeTypes)law.CrimeType;
			var gated = IsContraband(type) && tags.Contains(law.LawAppliesProg?.FunctionText ?? "");
			var automatic = law.CanBeAppliedAutomatically && !ManualByDefault(type) && (!IsContraband(type) || gated);
			var suppress = law.DoNotAutomaticallyApplyRepeats || type == CrimeTypes.PublicIntoxication || IsContraband(type);
			var label = $"#{law.Id} {law.Name}";
			if (IsContraband(type) && !gated)
			{
				messages.Add($"{label} needs an item condition and a verified restriction tag before automation.");
			}

			if (!law.EnforcementStrategy.TryParseEnum<EnforcementStrategy>(out var force) ||
			    force.IsArrestable() != law.CanBeArrested)
			{
				messages.Add($"{label} has inconsistent arrest settings.");
			}

			try
			{
				if (XElement.Parse(law.PunishmentStrategy).Attribute("type")?.Value == "execute")
				{
					messages.Add($"{label} only permits execution.");
				}
			}
			catch (System.Xml.XmlException)
			{
				messages.Add($"{label} has an unreadable sentence.");
			}

			var matches = records.Where(x => x.LogicalId == law.Id).ToList();
			var current = Snapshot(law);
			if (matches.Count != 1 || matches[0].StableKey != $"Law:{law.Id}" || !Unchanged(matches[0], current))
			{
				messages.Add($"{label} is edited or unverified. Preserved." +
				             (automatic != law.CanBeAppliedAutomatically ? " Review automatic charging." : ""));
				continue;
			}

			if (automatic == law.CanBeAppliedAutomatically && suppress == law.DoNotAutomaticallyApplyRepeats)
			{
				continue;
			}

			changes.Add($"{label} automatic {automatic}, suppress repeats {suppress}.");
			if (!repair)
			{
				continue;
			}

			law.CanBeAppliedAutomatically = automatic;
			law.DoNotAutomaticallyApplyRepeats = suppress;
			SeederManagedRecordReconciler.Reconcile(matches[0], current, Snapshot(law), false, new List<string>());
			matches[0].AppliedAt = DateTime.UtcNow;
		}

		if (laws.Any(x => x.CanBeArrested) && (Authority.CourtLocationId is null ||
		    Authority.PrisonReleaseLocationId is null || Authority.PrisonBelongingsLocationId is null ||
		    !Context.Set<LegalAuthorityRooms>().Any(x => x.LegalAuthorityId == Authority.Id)))
		{
			messages.Add("Check court, custody, belongings and release locations before enabling arrests.");
		}

		if (repair && changes.Count > 0)
		{
			Context.SaveChanges();
		}

		return string.Join(Environment.NewLine,
			new[] { $"{(repair ? "Repair" : "Preview")} for {AuthorityName}. {changes.Count} safety changes." }
				.Concat(changes).Concat(messages));
	}
}
