#nullable enable
using System.Globalization;
using MudSharp.Accounts;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.CharacterCreation.Roles;
using MudSharp.CharacterCreation.Screens;
using MudSharp.Framework.Revision;
using MudSharp.Database;
using MudSharp.FutureProg.Variables;
using MudSharp.RPG.Merits;

namespace MudSharp.CharacterCreation;

internal static class ChargenBenefitResolver
{
	public static bool Grants(this IChargen app, ChargenBenefitType type, long id) =>
		app is Chargen concrete && concrete.Granted(type, id);

	public static string? Problem(IFuturemud world, ChargenBenefit benefit)
	{
		var id = benefit.Target;
		switch (benefit.Type)
		{
			case ChargenBenefitType.Merit when world.Merits.Get(id) is ICharacterMerit:
			case ChargenBenefitType.Knowledge when world.Knowledges.Get(id) != null:
			case ChargenBenefitType.Role when world.Roles.Get(id) is { Expired: false, RoleType: not ChargenRoleType.StartingLocation }:
			case ChargenBenefitType.Skill when world.Traits.Get(id) is ISkillDefinition && benefit.Amount >= 0:
			case ChargenBenefitType.AdjustSkill when world.Traits.Get(id) is ISkillDefinition:
			case ChargenBenefitType.Attribute when world.Traits.Get(id) is IAttributeDefinition:
			case ChargenBenefitType.Currency when world.Currencies.Get(id) != null && benefit.Amount > 0:
			case ChargenBenefitType.Item when world.ItemProtos.Get(id)?.Status == RevisionStatus.Current && benefit.Amount is >= 1 and <= 1000 && decimal.IsInteger(benefit.Amount):
			case ChargenBenefitType.Outfit when world.OutfitTemplates.Get(id) is { } outfit && !outfit.ValidationWarnings.Any():
				return null;
			case ChargenBenefitType.Register:
				var type = world.VariableRegister.GetType(ProgVariableTypes.Character, benefit.Register);
				if (type == ProgVariableTypes.Number && benefit.Operation is "set" or "add" or "subtract" or "minimum" or "maximum" &&
					decimal.TryParse(benefit.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out _)) return null;
				if (benefit.Operation == "set" && (type == ProgVariableTypes.Text ||
					type == ProgVariableTypes.Boolean && bool.TryParse(benefit.Value, out _))) return null;
				return $"Invalid operation or value for character register {benefit.Register}.";
			default:
				return $"Invalid {benefit.Type.DescribeEnum()} target #{id} or amount.";
		}
	}

	public static IProgVariable RegisterValue(IVariableRegister register, string name, IEnumerable<ChargenBenefit> operations)
	{
		var type = register.GetType(ProgVariableTypes.Character, name);
		if (type == ProgVariableTypes.Error) return new NullVariable(type);
		var value = register.GetDefaultValue(ProgVariableTypes.Character, name);
		foreach (var op in operations.Where(x => x.Type == ChargenBenefitType.Register && x.Register.EqualTo(name)))
		{
			if (type == ProgVariableTypes.Text) value = new TextVariable(op.Value);
			else if (type == ProgVariableTypes.Boolean && bool.TryParse(op.Value, out var flag)) value = new BooleanVariable(flag);
			else if (type == ProgVariableTypes.Number &&
			         decimal.TryParse(op.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
			{
				var old = value?.GetObject as decimal? ?? 0;
				value = new NumberVariable(op.Operation switch
				{
					"add" => old + number,
					"subtract" => old - number,
					"minimum" => Math.Max(old, number),
					"maximum" => Math.Min(old, number),
					_ => number
				});
			}
		}
		return value ?? new NullVariable(type);
	}

	public static string Display(ChargenBenefit b, IFuturemud world, IFormatProvider viewer)
	{
		var target = b.Type switch
		{
			ChargenBenefitType.Item => world.ItemProtos.Get(b.Target)?.Name,
			ChargenBenefitType.Outfit => world.OutfitTemplates.Get(b.Target)?.Name,
			ChargenBenefitType.Role => world.Roles.Get(b.Target)?.Name,
			ChargenBenefitType.Merit => world.Merits.Get(b.Target)?.Name,
			ChargenBenefitType.Knowledge => world.Knowledges.Get(b.Target)?.Name,
			ChargenBenefitType.Currency => world.Currencies.Get(b.Target)?.Name,
			ChargenBenefitType.Register => $"{b.Register} {b.Operation} {b.Value}" + (b.Temporary ? " (chargen only)" : ""),
			_ => world.Traits.Get(b.Target)?.Name
		};
		return $"{b.Type.DescribeEnum()} {target ?? "#" + b.Target.ToString(viewer)}" +
			(b.Amount == 0 ? "" : $" {b.Amount.ToString(viewer)}") +
			(b.Rank > 0 ? $" (rank {b.Rank.ToString(viewer)})" : "");
	}
}

public partial class Chargen
{
	private readonly HashSet<long> _answerRoles = [];
	private readonly HashSet<long> _previewSkills = [];
	internal void ClearPreviewSkills()
	{
		if (_previewSkills.Count == 0) return;
		SelectedSkills.RemoveAll(x => _previewSkills.Contains(x.Id));
		SkillValues.RemoveAll(x => _previewSkills.Contains(x.Item1.Id));
		_previewSkills.Clear();
	}
	private readonly HashSet<long> _answerMerits = [];
	private readonly HashSet<long> _answerKnowledges = [];
	private readonly Dictionary<long, (ITrait Applied, ITrait Original)> _answerAttributes = [];
	internal void SetFreeMerits()
	{
		_answerMerits.Clear();
		if (Progress.Responses.Count > 0) ProjectBenefits();
	}

	internal void SetFreeKnowledges()
	{
		// The knowledge picker just rebuilt its own base list, which may independently
		// own a grant from a previous pass.
		_answerKnowledges.Clear();
		if (Progress.Responses.Count > 0) ProjectBenefits();
	}

	internal IEnumerable<ChargenBenefit> Benefits => Progress.Responses.SelectMany(x => x.Benefits);
	internal IEnumerable<long> GrantedSkills => Benefits.Where(x => x.Type == ChargenBenefitType.Skill).Select(x => x.Target);
	internal bool HasSkillGrants => GrantedSkills.Any();
	internal bool Granted(ChargenBenefitType type, long id) => Benefits.Any(x => x.Type == type && x.Target == id);

	private double BaseAttribute(long id, double fallback) =>
		_answerAttributes.TryGetValue(id, out var pair) && SelectedAttributes.Contains(pair.Applied)
			? pair.Original.Value : fallback;

	// Only remove values contributed exclusively by the previous projection. A picker
	// may have replaced the list or reallocated attributes since the last pass.
	internal void ProjectBenefits()
	{
		static void Project<T>(List<T> items, HashSet<long> owned, IEnumerable<T?> grants) where T : class, IFrameworkItem
		{
			if (owned.Count > 0) items.RemoveAll(x => owned.Contains(x.Id));
			owned.Clear();
			foreach (var item in grants.OfType<T>())
			{
				if (items.Any(x => x.Id == item.Id)) continue;
				items.Add(item);
				owned.Add(item.Id);
			}
		}

		var all = Benefits.ToLookup(x => x.Type);
		Project(SelectedRoles, _answerRoles, all[ChargenBenefitType.Role].Select(x => Gameworld.Roles.Get(x.Target)));
		Project(SelectedKnowledges, _answerKnowledges, all[ChargenBenefitType.Knowledge].Select(x => Gameworld.Knowledges.Get(x.Target)));
		Project(SelectedMerits, _answerMerits, all[ChargenBenefitType.Merit].Select(x => Gameworld.Merits.Get(x.Target) as ICharacterMerit));
		foreach (var (applied, original) in _answerAttributes.Values)
		{
			var index = SelectedAttributes.IndexOf(applied);
			if (index >= 0) SelectedAttributes[index] = original;
		}
		_answerAttributes.Clear();
		foreach (var group in all[ChargenBenefitType.Attribute].GroupBy(x => x.Target))
		{
			var index = SelectedAttributes.FindIndex(x => x.Definition.Id == group.Key);
			if (index < 0) continue;
			var original = SelectedAttributes[index];
			var applied = new TemporaryTrait
			{
				Definition = original.Definition, Owner = this,
				Value = Math.Clamp(original.Value + group.Sum(x => (double)x.Amount), 0, original.Definition.MaxValue)
			};
			_answerAttributes[group.Key] = (applied, original);
			SelectedAttributes[index] = applied;
		}
		ClearPreviewSkills();
		if (_skillEvaluationContext || !SkillClaims.Initialised && !_completedStages.Contains(ChargenStage.SelectSkills))
		{
			foreach (var id in GrantedSkills.Distinct())
			{
				if (Gameworld.Traits.Get(id) is not ISkillDefinition skill || SelectedSkills.Contains(skill)) continue;
				SelectedSkills.Add(skill);
				_previewSkills.Add(id);
				SkillValues.Add((skill, Benefits.Where(x => x.Type == ChargenBenefitType.Skill && x.Target == id)
					.Select(x => (double)x.Amount).DefaultIfEmpty().Max()));
			}
			if (_skillEvaluationContext)
				SkillValues = SkillValues.Select(x => (x.Item1, AdjustSkill(x.Item1, x.Item2))).ToList();
		}
		else if (HasSkillGrants || SkillClaims.Initialised)
		{
			var completed = _completedStages.Contains(ChargenStage.SelectSkills);
			if (!RevalidateSkillGroups() && completed && State == ChargenState.InProgress)
				Progress.Reviews.Add(ChargenStage.SelectSkills);
		}
	}

	// Direct trait reads must also see grants without an ordinary skill value.
	private bool _evaluatingQuestionSkillCap;
	private double DraftSkillValue(ITraitDefinition skill)
	{
		var current = SkillValues.FirstOrDefault(x => x.Item1 == skill).Item2;
		if (State != ChargenState.InProgress || _finalisingSkillValues || _skillEvaluationContext || _evaluatingQuestionSkillCap ||
			Progress.Responses.Count == 0) return current;
		try
		{
			_evaluatingQuestionSkillCap = true;
			return AdjustSkill(skill, current);
		}
		finally
		{
			_evaluatingQuestionSkillCap = false;
		}
	}

	internal double AdjustSkill(ITraitDefinition skill, double initial)
	{
		var benefits = Benefits.Where(x => x.Target == skill.Id && x.Type is ChargenBenefitType.Skill or ChargenBenefitType.AdjustSkill).ToList();
		if (benefits.Count == 0) return initial;
		var floor = benefits.Where(x => x.Type == ChargenBenefitType.Skill).Select(x => (double)x.Amount).DefaultIfEmpty().Max();
		var value = Math.Max(initial, floor) + benefits.Where(x => x.Type == ChargenBenefitType.AdjustSkill).Sum(x => (double)x.Amount);
		return SelectedCulture == null ? Math.Max(0, value) : Math.Clamp(value, 0, Math.Max(0, TraitMaxValue(skill)));
	}

	// Include suspended grants. An earlier unanswered question can defer the
	// decision about whether the role is really lost until a later replay.
	private IEnumerable<long> RemovedQuestionRoles(ChargenQuestionnaireProgress result)
	{
		static IEnumerable<long> RoleIds(IEnumerable<ChargenQuestionResponse> answers) =>
			answers.SelectMany(x => x.Benefits).Where(x => x.Type == ChargenBenefitType.Role).Select(x => x.Target);

		return _answerRoles.Concat(RoleIds(Progress.Pending)).Except(RoleIds(result.Responses.Concat(result.Pending)));
	}

	private void RequireReview(ChargenStage stage)
	{
		if (_completedStages.Remove(stage)) Progress.Reviews.Add(stage);
	}

	private bool InvalidStartingLocation() => StartingLocation is { } location &&
		(location.Location == null || !SelectedRoles.Contains(location.Role) || location.FutureProg?.ExecuteBool(this) == false);

	private void CheckLaterSelections(IReadOnlyList<long> lostRoles)
	{
		if (lostRoles.Count > 0)
		{
			if (_completedStages.Contains(ChargenStage.SelectRole) &&
			    Gameworld.ChargenStoryboard.StageScreenMap.GetValueOrDefault(ChargenStage.SelectRole) is RolePickerScreenStoryboard picker &&
			    lostRoles.Select(x => Gameworld.Roles.Get(x)).OfType<IChargenRole>()
				    .Any(x => picker.NeedsSelection(this, x.RoleType)))
				RequireReview(ChargenStage.SelectRole);
			if (_completedStages.Contains(ChargenStage.SelectStartingLocation) && InvalidStartingLocation())
				RequireReview(ChargenStage.SelectStartingLocation);
		}
		if (!_completedStages.Contains(ChargenStage.SelectAccents) ||
			!Gameworld.ChargenStoryboard.StageScreenMap.TryGetValue(ChargenStage.SelectAccents, out var accents)) return;
		var known = Gameworld.Languages.Where(x => SelectedSkills.Contains(x.LinkedTrait)).ToList();
		var removed = SelectedAccents.RemoveAll(x => !known.Contains(x.Language)) > 0;
		if (SelectedNativeLanguage != null && !known.Contains(SelectedNativeLanguage))
		{
			SelectedNativeLanguage = null;
			removed = true;
		}
		if (!removed && !known.Any(language => SelectedAccents.All(x => x.Language != language) &&
		    Gameworld.Accents.Any(x => x.Language == language && x.IsAvailableInChargen(this)))) return;
		if (accents is not (AccentPickerScreenStoryboard or AccentSkipperScreenStoryboard)) return;
		RequireReview(ChargenStage.SelectAccents);
	}

	internal List<string> QuestionProblems()
	{
		var issues = Benefits.Select(x => ChargenBenefitResolver.Problem(Gameworld, x)).OfType<string>().ToList();
		var currencies = Benefits.Where(x => x.Type == ChargenBenefitType.Currency).Select(x => x.Target).Distinct().ToList();
		if (currencies.Count > 0)
		{
			try
			{
				var amounts = PendingRoleCurrency.CombinedGrants(SelectedRoles, Benefits);
				foreach (var id in currencies)
					if (Gameworld.Currencies.Get(id) is { } currency && PendingRoleCurrency.CoinsForGrant(currency, amounts[id]) == null)
						issues.Add($"The combined starting allowance in {currency.Name} cannot be issued using coins enabled for change.");
			}
			catch (OverflowException)
			{
				issues.Add("The combined starting allowance exceeds the supported amount.");
			}
		}
		foreach (var group in Benefits.Where(x => x.Type == ChargenBenefitType.Register)
			         .GroupBy(x => x.Register, StringComparer.OrdinalIgnoreCase))
		{
			try
			{
				if (Gameworld.VariableRegister.GetType(ProgVariableTypes.Character, group.Key) != ProgVariableTypes.Number) continue;
				ChargenBenefitResolver.RegisterValue(Gameworld.VariableRegister, group.Key, group);
				if (group.Any(x => x.Temporary))
					ChargenBenefitResolver.RegisterValue(Gameworld.VariableRegister, group.Key, group.Where(x => !x.Temporary));
			}
			catch (OverflowException)
			{
				issues.Add($"The combined adjustments to {group.Key} exceed the supported numeric range.");
			}
		}
		foreach (var program in Progress.Responses.SelectMany(x => x.Programs))
		{
			var prog = Gameworld.FutureProgs.Get(program.Id);
			if (!program.Matches(prog) || !prog!.Compile())
				issues.Add($"Creation prog #{program.Id} is missing, invalid or changed. Review the answer.");
		}
		if (Benefits.Any(x => x.Type == ChargenBenefitType.Role) && InvalidStartingLocation())
			issues.Add("The starting location is no longer valid with the granted roles.");
		foreach (var role in SelectedRoles.Where(x => Granted(ChargenBenefitType.Role, x.Id)))
		{
			if (!role.ChargenAvailable(this) || SelectedRoles.Any(x => x.Id != role.Id && x.RoleType == role.RoleType))
				issues.Add($"{role.Name} is unavailable or conflicts with another role.");
			if (role.MaximumNumberAlive <= 0 && role.MaximumNumberTotal <= 0) continue;
			using (new FMDB())
			{
				var holders = FMDB.Context.CharactersChargenRoles.Where(x => x.ChargenRoleId == role.Id);
				if (role.MaximumNumberTotal > 0 && holders.Count() >= role.MaximumNumberTotal ||
				    role.MaximumNumberAlive > 0 && holders.Count(x => x.Character.Status == (int)CharacterStatus.Active) >= role.MaximumNumberAlive)
					issues.Add($"{role.Name} is at its population limit.");
			}
		}
		return issues;
	}

	private void AppendQuestionReview(StringBuilder sb, IFormatProvider viewer, PermissionLevel permission)
	{
		foreach (var response in Progress.Responses)
		{
			sb.AppendLine($"\n{response.Questionnaire} — {response.Prompt}");
			sb.AppendLine(response.Describe(viewer));
			foreach (var grant in response.Benefits.Where(x => permission >= PermissionLevel.Guide || (x.Visible ?? response.ShowBenefits)))
				sb.AppendLine("  " + ChargenBenefitResolver.Display(grant, Gameworld, viewer));
		}
	}
}
