#nullable enable
using System.Text.RegularExpressions;

namespace MudSharp.CharacterCreation;

internal static class QuestionnaireValidation
{
	private static bool Signature(IFutureProg? prog, bool creation) =>
		prog != null && !prog.AcceptsAnyParameters &&
		prog.ReturnType == (creation ? ProgVariableTypes.Void : ProgVariableTypes.Boolean) &&
		prog.Parameters.SequenceEqual([creation ? ProgVariableTypes.Character : ProgVariableTypes.Chargen]) &&
		prog.Compile();

	public static IFutureProg? Resolve(IFuturemud world, string name, bool creation)
	{
		var matches = world.FutureProgs.Where(x => x.Id.ToString() == name || x.FunctionName.EqualTo(name))
			.Where(x => Signature(x, creation)).Take(2).ToList();
		return matches.Count == 1 ? matches[0] : null;
	}

	internal static IEnumerable<string> Problems(IFuturemud world, ChargenQuestion q)
	{
		if (string.IsNullOrWhiteSpace(q.Prompt)) yield return "A prompt is required.";
		var answers = q.OrderedAnswers().ToList();
		if (q.Minimum > q.Maximum) yield return "Minimum exceeds maximum.";
		if (q.Type != ChargenQuestionType.Numeric &&
		    (q.Minimum < 0 || q.Maximum > 64000 || !decimal.IsInteger(q.Minimum) || !decimal.IsInteger(q.Maximum)))
			yield return "Selection counts and text lengths must be integers from 0 to 64000.";
		if (q.Type is ChargenQuestionType.Multiple or ChargenQuestionType.Ranked or ChargenQuestionType.Single)
		{
			if (answers.Count == 0 || q.Minimum > answers.Count || q.Maximum > answers.Count || q.Minimum < 1)
				yield return "The choice limits must fit the available answers and require at least one selection.";
		}
		if (q.Type == ChargenQuestionType.Text && answers.Any()) yield return "Written questions cannot have choice answers.";
		if (q.Type == ChargenQuestionType.Text && q.Maximum < 1) yield return "Allow at least one character in a written response.";
		if (q.Type == ChargenQuestionType.Numeric)
		{
			if (q.Increment <= 0 || q.Precision is < 0 or > 12 || q.Minimum < -1e18m || q.Maximum > 1e18m ||
			    decimal.Round(q.Minimum, q.Precision) != q.Minimum || decimal.Round(q.Maximum, q.Precision) != q.Maximum ||
			    decimal.Round(q.Increment, q.Precision) != q.Increment)
				yield return "Check numeric bounds, positive increment and precision (0–12).";
			decimal? last = null;
			foreach (var a in answers.OrderBy(x => x.From))
			{
				if (!a.From.HasValue || !a.To.HasValue || a.From < q.Minimum || a.To > q.Maximum || a.From > a.To || a.From <= last)
					yield return $"Missing, invalid or overlapping inclusive range on {a.Name}.";
				last = a.To;
			}
		}
		foreach (var a in answers)
		{
			if (string.IsNullOrWhiteSpace(a.Description) || string.IsNullOrWhiteSpace(a.Tagline))
				yield return $"Answer {a.Name} needs a tagline and description.";
		}
		foreach (var payload in answers.Cast<QuestionPayload>().Prepend(q))
		{
			if (payload.AvailabilityProgId is { } filter && !Signature(world.FutureProgs.Get(filter), false))
				yield return $"{payload.Name} needs a valid Boolean(Chargen) filter.";
			if (payload.CreationProgId is { } prog && !Signature(world.FutureProgs.Get(prog), true))
				yield return $"{payload.Name} needs a valid Void(Character) creation prog.";
			foreach (var grant in payload.Grants)
			{
				if (grant.Rank != 0 && (q.Type != ChargenQuestionType.Ranked || payload == q || grant.Rank < 1 || grant.Rank > q.Maximum))
					yield return $"{payload.Name} has an invalid benefit rank.";
				if (ChargenBenefitResolver.Problem(world, grant) is { } error) yield return error;
				else if (grant.Type == ChargenBenefitType.Currency && world.Currencies.Get(grant.Target) is { } currency &&
				         PendingRoleCurrency.CoinsForGrant(currency, grant.Amount) == null)
					yield return $"{payload.Name} cannot issue that amount of {currency.Name} using coins enabled for change.";
			}
		}
	}

	// Literal references can be diagnosed. Dynamic names and indirect calls still
	// require runtime evaluation against the prefix visible at that question.
	private static readonly Regex Reference = new(
		"""(?i)\b(?:hasansweredchargenquestion|haschargenanswer|chargen(?:answer(?:rank|s)?|textanswer|numericanswer))\s*\(\s*[^,]+,\s*"([^"]+)"(?:\s*,\s*"([^"]+)")?""",
		RegexOptions.NonBacktracking, TimeSpan.FromMilliseconds(100));

	internal static IEnumerable<string> Warnings(IFuturemud world)
	{
		var active = ChargenRoute.For(world).OrderedBooks.SelectMany(x => x.OrderedQuestions()).ToList();
		var assigned = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		foreach (var question in active)
		foreach (var payload in question.OrderedAnswers().Cast<QuestionPayload>().Prepend(question))
		{
			foreach (var set in payload.Grants.Where(x => x.Type == ChargenBenefitType.Register && x.Operation == "set"))
			{
				if (assigned.TryGetValue(set.Register, out var first) && first != question.Id)
					yield return $"Question #{question.Id} may overwrite {set.Register} set by #{first}.";
				assigned[set.Register] = question.Id;
			}
			if (payload.AvailabilityProgId is not { } id || world.FutureProgs.Get(id) is not { } prog) continue;
			foreach (Match match in Reference.Matches(prog.FunctionText))
			{
				var name = match.Groups[1].Value;
				var index = active.FindIndex(x => x.Name.EqualTo(name) || x.Id.ToString() == name);
				if (index < 0 || index >= active.IndexOf(question))
					yield return $"Question #{question.Id}, prog #{id} references missing or later question {name}.";
				else if (match.Groups[2].Success)
				{
					var answer = match.Groups[2].Value;
					if (!active[index].OrderedAnswers().Any(x => x.Name.EqualTo(answer) || x.Id.ToString() == answer))
						yield return $"Question #{question.Id}, prog #{id} references missing answer {name}/{answer}.";
				}
			}
		}
	}
}
