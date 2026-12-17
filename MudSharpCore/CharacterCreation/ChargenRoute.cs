#nullable enable
using static MudSharp.CharacterCreation.ChargenStage;

namespace MudSharp.CharacterCreation;

internal sealed class ChargenRoute
{
	public List<ChargenStepKey> Steps { get; } = [];
	public Dictionary<long, ChargenQuestionsStoryboard> Books { get; } = [];
	public List<string> Errors { get; } = [];
	public IEnumerable<ChargenQuestionsStoryboard> OrderedBooks => Steps.Where(x => x.QuestionnaireId != 0)
		.Select(x => Books[x.QuestionnaireId]);
	public static IEnumerable<ChargenQuestionsStoryboard> All(IFuturemud world) =>
		(world.ChargenQuestionnaires ?? []).OfType<ChargenQuestionsStoryboard>();

	private readonly IChargenStoryboard? _storyboard;

	// Disabled drafts have no step on the live route. Simulate their intended
	// position for an applicant preview without activating any content.
	internal static ChargenRoute ForPreview(IFuturemud world, ChargenQuestionsStoryboard book)
	{
		var preview = QuestionnaireStore.Copy(book);
		preview.Enabled = true;
		preview.Retired = false;
		preview.Items.AddRange(book.Items);
		return For(world, All(world).Where(x => x.Id != book.Id).Append(preview));
	}

	// Only expand a route whose displayed order and stored links agree. Reordering
	// checks the proposed order before ReorderStage rewires those links.
	public static ChargenRoute For(IFuturemud world, IEnumerable<ChargenQuestionsStoryboard>? books = null)
	{
		var storyboard = world.ChargenStoryboard;
		var route = new ChargenRoute(storyboard.DefaultOrder, books ?? All(world), storyboard);
		if (route.Books.Count == 0) return route;
		var current = storyboard.FirstStage;
		var visited = new HashSet<ChargenStage>();
		foreach (var step in route.Steps.Where(x => x.QuestionnaireId == 0))
		{
			if (!visited.Add(current) || current != step.Stage || !storyboard.StageScreenMap.ContainsKey(current))
			{
				route.Errors.Add($"Expected {step.Stage} in the ordinary route, but found {current}. Check the stage links and order.");
				break;
			}
			if (current == Submit) break;
			if (!storyboard.DefaultNextStage.TryGetValue(current, out var next))
			{
				route.Errors.Add($"The ordinary route has no link after {current}.");
				break;
			}
			current = next;
		}
		return route;
	}

	public ChargenRoute(IEnumerable<ChargenStage> stages, IEnumerable<ChargenQuestionsStoryboard> books,
		IChargenStoryboard? storyboard = null)
	{
		_storyboard = storyboard;
		var active = books.Where(x => x.Enabled && !x.Retired).OrderBy(x => x.Order).ThenBy(x => x.Id).ToList();
		foreach (var book in active) Books.Add(book.Id, book);
		var ordered = stages.Where(x => x is not (None or Menu or ConfirmQuit)).ToList();
		if (active.Count > 0 && (ordered.LastOrDefault() != Submit || ordered.Contains(ChargenQuestions) ||
		    ordered.Distinct().Count() != ordered.Count))
			Errors.Add("The ordinary route must contain unique stages and end at Submit.");
		foreach (var stage in ordered.Distinct())
		{
			if (active.Count > 0 && storyboard != null)
			{
				foreach (var dependency in storyboard.StageDependencies[stage])
					if (!Steps.Contains(new(dependency)))
						Errors.Add($"{stage} requires {dependency} earlier in the route.");
			}
			var siblings = active.Where(x => x.Anchor == stage).ToList();
			Steps.AddRange(siblings.Where(x => x.Before).Select(x => ChargenStepKey.For(x.Id)));
			Steps.Add(new(stage));
			Steps.AddRange(siblings.Where(x => !x.Before).Select(x => ChargenStepKey.For(x.Id)));
			if (stage == Submit) break;
		}

		foreach (var book in active)
		{
			var index = Steps.IndexOf(ChargenStepKey.For(book.Id));
			if (index < 0 || book.Anchor == Welcome && book.Before || book.Anchor == Submit && !book.Before)
				Errors.Add($"{book.Name} has an invalid placement at {book.Anchor}.");
			foreach (var dependency in book.Requires)
			{
				var other = Steps.IndexOf(dependency);
				if (other < 0 || other >= index) Errors.Add($"{book.Name} requires {Label(dependency)} earlier in the route.");
			}
			foreach (var consumer in book.Consumers)
			{
				if (Steps.IndexOf(new(consumer)) <= index) Errors.Add($"{consumer.Describe()} must follow {book.Name}.");
			}
		}
	}

	public string Label(ChargenStepKey step) => step.QuestionnaireId == 0 ? step.Stage.Describe()
		: Books.TryGetValue(step.QuestionnaireId, out var book) ? book.Name : $"questionnaire #{step.QuestionnaireId}";

	public IEnumerable<ChargenStepKey> Required(ChargenStepKey step)
	{
		if (step.QuestionnaireId == 0)
		{
			var stages = _storyboard?.StageDependencies[step.Stage] ?? [];
			return stages.Select(x => new ChargenStepKey(x))
				.Concat(OrderedBooks.Where(x => x.Consumers.Contains(step.Stage) || step.Stage == Submit)
					.Select(x => ChargenStepKey.For(x.Id)));
		}

		var book = Books[step.QuestionnaireId];
		return book.Requires.Concat(book.Before ? [] : new[] { new ChargenStepKey(book.Anchor) })
			.Concat(Steps.TakeWhile(x => x != step).Where(x => x.QuestionnaireId != 0)).Distinct();
	}
}
