#nullable enable
using System.Globalization;
using MudSharp.Accounts;
using MudSharp.CharacterCreation;
using MudSharp.Database;
using MudSharp.Effects.Concrete;

namespace MudSharp.Commands.Modules;

internal partial class ChargenModule
{
	private const string QuestionnaireHelp = @"Manage independently placed questionnaires.
	questionnaire list | show <name|id> | edit <name|id> | close
	questionnaire new <name> [before|after <stage>]
	questionnaire clone <which> <new name> (settings only)
	questionnaire set name <name> | place before|after <stage> | order <number>
	questionnaire set dependency <earlier stage or questionnaire> | consumer <later stage>
	questionnaire set introduction|completion [text|none]
	questionnaire set enabled|showbenefits|summary|review|consolidate <yes|no>
	questionnaire set journaltitle <text|none>
	questionnaire preview <which> [application id] | validate | retire <which>
Use quotes around multi-word names. Dependencies and consumers toggle. See also chargen overview and cquestion.";

	private const string CQuestionHelp = @"Manage questions and their answer options. Quote multi-word names.
	cquestion list | show <which> | edit <which> | close | clone <which> <name>
	cquestion new <name> [questionnaire] | retire <which> | validate | dependencies
	cquestion set questionnaire <name|id> | name <name> | question [text] | priority <integer>
	cquestion set type single|multiple|ranked|text|numeric
	cquestion set limits <min> <max> [numeric step] [precision] | enabled <yes|no>
	cquestion set answer add <name> | answer <name|id> remove
	cquestion set answer <which> name|tagline|description|order <value>
	cquestion set answer <which> range <lower> <upper>
	cquestion set [answer <which>] prog <Boolean(Chargen)|none>
	cquestion set [answer <which>] creationprog <Void(Character)|none>
	cquestion set [answer <which>] journal <yes|no> | followup [text|none]
	cquestion set [answer <which>] benefit <merit|knowledge|role|outfit> <id>
	cquestion set [answer <which>] benefit <skill|adjustskill|attribute|currency|item> <id> <amount>
	cquestion set [answer <which>] benefit register [temporary] <name> <set|add|subtract|minimum|maximum> <value>
	cquestion set [answer <which>] benefit remove <number> | rank <number> <rank|0> | visible <number> <yes|no|default>
	cquestion preview <which> [application id]
Omit question, description or followup text to use the editor. A skill amount sets the starting floor. Use adjustskill for a signed adjustment.";

	private sealed record EditingBook(long Id);
	private sealed record EditingQuestion(long Id);

	private static void SelectRecord<T>(ICharacter actor, T? selection) where T : class
	{
		actor.RemoveAllEffects<BuilderEditingEffect<T>>();
		if (selection != null) actor.AddEffect(new BuilderEditingEffect<T>(actor) { EditingItem = selection });
	}

	private static T? SelectedRecord<T>(ICharacter actor) where T : class =>
		actor.EffectsOfType<BuilderEditingEffect<T>>().FirstOrDefault()?.EditingItem;

	private static string? NameProblem(string name, IEnumerable<string> others)
	{
		if (string.IsNullOrWhiteSpace(name) || name.Length > 180 || long.TryParse(name, out _))
			return "Supply a non-numeric name of 1–180 characters.";
		return others.Any(x => x.EqualTo(name)) ? "That name is already in use." : null;
	}

	private static bool? YesNo(string text) => text.ToLowerInvariant() switch
	{
		"yes" or "on" or "true" => true,
		"no" or "off" or "false" => false,
		_ => null
	};

	private static void EditProse(ICharacter actor, string text, string previous, Action<string> save)
	{
		if (text.Length != 0)
		{
			save(text.EqualTo("none") ? "" : text);
			return;
		}
		actor.OutputHandler.Send("Enter text in the editor. Finish with @ on a line by itself.");
		actor.EditorMode((body, _, _) => save(body.Trim()), (handler, _) => handler.Send("Unchanged."), 1.0, previous);
	}

	private static string BookDetails(ChargenQuestionsStoryboard book, ICharacter actor)
	{
		var result = new StringBuilder();
		result.AppendLine($"{book.Name.ColourName()} #{book.Id.ToString("N0", actor)}, revision {book.Revision.ToString("N0", actor)}");
		result.AppendLine($"Enabled {book.Enabled.ToColouredString()}  Retired {book.Retired.ToColouredString()}");
		result.AppendLine($"{(book.Before ? "Before" : "After")} {book.Anchor.Describe()}  Order {book.Order.ToString("N0", actor)}");
		var route = ChargenRoute.For(actor.Gameworld);
		result.AppendLine($"Requires {book.Requires.Select(route.Label).ListToString()}  Used by {book.Consumers.Select(x => x.Describe()).ListToString()}");
		result.AppendLine($"Summary {book.ShowSummary.ToColouredString()}  Review {book.AllowReview.ToColouredString()}  Show benefits {book.ShowBenefits.ToColouredString()}");
		result.AppendLine($"Journal title {book.JournalTitle}  Consolidate {book.Consolidate.ToColouredString()}");
		result.AppendLine($"Introduction\n{book.Introduction}\nCompletion\n{book.Completion}");
		foreach (var q in book.Items.OrderByDescending(x => x.Priority).ThenBy(x => x.Id))
			result.AppendLine($"#{q.Id.ToString("N0", actor)} {q.Name} ({q.Priority.ToString("N0", actor)}) {q.Enabled.ToColouredString()}");
		return result.ToString();
	}

	[PlayerCommand("Questionnaire", "questionnaire")]
	[CommandPermission(PermissionLevel.SeniorAdmin)]
	[HelpInfo("questionnaire", QuestionnaireHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void Questionnaire(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		var verb = ss.PopForSwitch();
		var world = actor.Gameworld;
		var books = ChargenRoute.All(world).ToList();
		void Send(string message) => actor.OutputHandler.Send(message);
		ChargenQuestionsStoryboard? Find(string name) => books.Find(x => x.Id.ToString() == name || x.Name.EqualTo(name));
		var selected = SelectedRecord<EditingBook>(actor)?.Id;
		var original = books.Find(x => x.Id == selected);
		if (verb == "close") { SelectRecord<EditingBook>(actor, null); Send("Closed."); return; }
		if (verb == "list")
		{
			Send(StringUtilities.GetTextTable(books.Select(x => new List<string>
			{
				x.Id.ToString("N0", actor), x.Name, x.Retired ? "Retired" : x.Enabled.ToColouredString(),
				(x.Before ? "Before " : "After ") + x.Anchor.Describe(), x.Order.ToString("N0", actor),
				x.OrderedQuestions().Count().ToString("N0", actor)
			}), ["ID", "Questionnaire", "Enabled", "Position", "Order", "Questions"], actor, Telnet.Green));
			return;
		}
		if (verb is "validate" or "dependencies") { ValidateQuestions(actor); return; }
		if (verb == "edit" && ss.PeekSpeech().EqualTo("new")) verb = ss.PopForSwitch();
		if (verb is "show" or "edit" or "preview" or "retire" or "clone" or "dependency" && !ss.IsFinished)
			original = Find(ss.PopSpeech());
		var creating = verb is "create" or "new";
		if (!creating && original == null) { Send("Specify a questionnaire or edit one first."); return; }
		if (!creating && verb is "show" or "edit")
		{
			if (verb == "edit") SelectRecord(actor, new EditingBook(original!.Id));
			Send(BookDetails(original!, actor));
			return;
		}
		if (verb == "preview") { Preview(actor, original!, null, ss.SafeRemainingArgument); return; }
		var book = creating ? new ChargenQuestionsStoryboard() : QuestionnaireStore.Copy(original!);
		if (!creating && verb != "clone") book.Items.AddRange(original!.Items);
		if (book.Retired && verb != "clone") { Send("This questionnaire has been retired."); return; }
		var property = verb == "set" ? ss.PopForSwitch() : verb;
		if (creating || verb == "clone")
		{
			book.Id = 0;
			book.Revision = 0;
			book.Enabled = book.Retired = false;
			book.Name = ss.PopSpeech();
			property = ss.IsFinished ? "save" : "place";
		}

		void SaveBook()
		{
			var latest = ChargenRoute.All(world).Where(x => x.Id != book.Id).ToList();
			if (NameProblem(book.Name, latest.Select(x => x.Name)) is { } problem) { Send(problem); return; }
			// AccountNotes.Subject still uses the database's three-byte character set.
			if (book.Enabled && (string.IsNullOrWhiteSpace(book.JournalTitle) ? book.Name : book.JournalTitle).Any(char.IsSurrogate))
			{
				Send("Use a journal title without four-byte characters. The journal subject column cannot store them.");
				return;
			}
			if (book.Id != 0 && !ReferenceEquals(ChargenRoute.All(world).FirstOrDefault(x => x.Id == book.Id), original))
			{ Send("Another builder updated this questionnaire. Please edit it again."); return; }
			var route = ChargenRoute.For(world, latest.Append(book));
			if (route.Errors.Count > 0) { Send(string.Join("\n", route.Errors).ColourError()); return; }
			if (book.Enabled)
			{
				var issues = book.OrderedQuestions().SelectMany(q => QuestionnaireValidation.Problems(world, q)).ToList();
				if (issues.Count > 0) { Send(string.Join("\n", issues).ColourError()); return; }
			}
			if (book.Id > 0) book.Items.Clear();
			if (book.Id > 0) book.Items.AddRange(original!.Items);
			QuestionnaireStore.Save(book);
			if (!creating && verb != "clone") world.ChargenQuestionnaires.Remove(original!);
			world.ChargenQuestionnaires.Add(book);
			SelectRecord(actor, new EditingBook(book.Id));
			Send(BookDetails(book, actor));
			WarnAboutReferences(actor);
		}

		var value = ss.SafeRemainingArgument;
		switch (property)
		{
			case "save" when creating || verb == "clone": break;
			case "name": book.Name = value; break;
			case "retire": book.Enabled = false; book.Retired = true; break;
			case "place":
				var side = ss.PopForSwitch();
				if (side is not ("before" or "after") || !ss.SafeRemainingArgument.TryParseEnum(out ChargenStage stage) ||
				    !world.ChargenStoryboard.DefaultOrder.Contains(stage) || stage is ChargenStage.Menu or ChargenStage.ConfirmQuit or ChargenStage.None ||
				    side == "before" && stage == ChargenStage.Welcome || side == "after" && stage == ChargenStage.Submit)
				{ Send("Use before or after and an installed stage from Welcome through Submit."); return; }
				book.Anchor = stage;
				book.Before = side == "before";
				break;
			case "order" when int.TryParse(value, out var order): book.Order = order; break;
			case "dependency":
			case "consumer":
				if (!long.TryParse(value, out _) && value.TryParseEnum(out ChargenStage other) && world.ChargenStoryboard.DefaultOrder.Contains(other) &&
				    other is not (ChargenStage.Menu or ChargenStage.None or ChargenStage.ConfirmQuit))
				{
					if (property == "consumer")
					{
						if (!book.Consumers.Remove(other)) book.Consumers.Add(other);
						break;
					}
					if (!book.Requires.Remove(new(other))) book.Requires.Add(new(other));
				}
				else if (property == "dependency" && Find(value) is { } needed && needed.Id != book.Id)
				{
					var key = ChargenStepKey.For(needed.Id);
					if (!book.Requires.Remove(key)) book.Requires.Add(key);
				}
				else { Send("Choose an installed stage or another questionnaire."); return; }
				break;
			case "introduction": EditProse(actor, value, book.Introduction, x => { book.Introduction = x; SaveBook(); }); return;
			case "completion": EditProse(actor, value, book.Completion, x => { book.Completion = x; SaveBook(); }); return;
			case "journaltitle" when value.Length <= 180: book.JournalTitle = value.EqualTo("none") ? "" : value; break;
			case "enabled" when YesNo(value) is { } enabled: book.Enabled = enabled; break;
			case "showbenefits" when YesNo(value) is { } show: book.ShowBenefits = show; break;
			case "summary" when YesNo(value) is { } summary: book.ShowSummary = summary; break;
			case "review" when YesNo(value) is { } review: book.AllowReview = review; break;
			case "consolidate" when YesNo(value) is { } consolidate: book.Consolidate = consolidate; break;
			default: Send(QuestionnaireHelp); return;
		}
		SaveBook();
	}

	[PlayerCommand("ChargenQuestion", "chargenquestion", "cquestion")]
	[CommandPermission(PermissionLevel.SeniorAdmin)]
	[HelpInfo("chargenquestion", CQuestionHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void ChargenQuestionCommand(ICharacter actor, string input)
	{
		var world = actor.Gameworld;
		var ss = new StringStack(input.RemoveFirstWord());
		var verb = ss.PopForSwitch();
		var books = ChargenRoute.All(world).ToList();
		var questions = books.SelectMany(x => x.Items).ToList();
		void Send(string value) => actor.OutputHandler.Send(value);
		ChargenQuestionsStoryboard? FindBook(string value) => books.Find(x => x.Id.ToString() == value || x.Name.EqualTo(value));
		if (verb == "close") { SelectRecord<EditingQuestion>(actor, null); Send("Closed."); return; }
		if (verb is "validate" or "dependencies") { ValidateQuestions(actor); return; }
		if (verb == "list")
		{
			var filter = ss.SafeRemainingArgument;
			Send(StringUtilities.GetTextTable(questions.Where(q => q.Name.Contains(filter, StringComparison.OrdinalIgnoreCase))
				.OrderBy(x => x.QuestionnaireId).ThenByDescending(x => x.Priority).ThenBy(x => x.Id).Select(q => new List<string>
				{
					q.Id.ToString("N0", actor), q.Name, books.First(x => x.Id == q.QuestionnaireId).Name,
					q.Type.DescribeEnum(), q.Priority.ToString("N0", actor), q.Retired ? "Retired" : q.Enabled.ToColouredString()
				}), ["ID", "Name", "Questionnaire", "Type", "Priority", "Enabled"], actor, Telnet.Green));
			return;
		}
		var selected = SelectedRecord<EditingQuestion>(actor)?.Id;
		var original = questions.Find(x => x.Id == selected);
		if (verb == "edit" && ss.PeekSpeech().EqualTo("new")) verb = ss.PopForSwitch();
		if (verb is "edit" or "show" or "preview" or "clone" or "retire" && !ss.IsFinished)
		{
			var which = ss.PopSpeech();
			original = questions.Find(x => x.Id.ToString() == which || x.Name.EqualTo(which));
		}
		var creating = verb is "new" or "create";
		if (!creating && original == null) { Send("Specify a question or edit one first."); return; }
		if (verb is "show" or "edit")
		{
			if (verb == "edit") SelectRecord(actor, new EditingQuestion(original!.Id));
			Send(QuestionDetails(original!, actor));
			return;
		}
		if (verb == "preview")
		{
			Preview(actor, books.First(x => x.Id == original!.QuestionnaireId), original, ss.SafeRemainingArgument);
			return;
		}
		var q = creating ? new ChargenQuestion() : QuestionnaireStore.Copy(original!);
		if (!creating) q.Options.AddRange(original!.Options.Select(QuestionnaireStore.Copy));
		if (q.Retired && verb != "clone") { Send("This question has been retired."); return; }

		void SaveQuestion()
		{
			var current = ChargenRoute.All(world).ToList();
			var all = current.SelectMany(x => x.Items).ToList();
			var parent = current.Find(x => x.Id == q.QuestionnaireId && !x.Retired);
			if (parent == null) { Send("Choose an active or draft questionnaire."); return; }
			if (q.Id > 0 && !ReferenceEquals(original, all.Find(x => x.Id == q.Id)))
			{ Send("Another builder updated this question. Please edit it again."); return; }
			if (NameProblem(q.Name, all.Where(x => x.Id != q.Id).Select(x => x.Name)) is { } error) { Send(error); return; }
			if (q.Enabled)
			{
				var problems = QuestionnaireValidation.Problems(world, q).ToList();
				if (problems.Count > 0) { Send(string.Join("\n", problems).ColourError()); return; }
			}
			QuestionnaireStore.Save(q);
			foreach (var book in current) book.Items.RemoveAll(x => x.Id == q.Id);
			parent.Items.Add(q);
			SelectRecord(actor, new EditingQuestion(q.Id));
			Send(QuestionDetails(q, actor));
			WarnAboutReferences(actor);
		}
		if (creating || verb == "clone")
		{
			q.Name = ss.PopSpeech();
			q.Revision = 0;
			q.Id = 0;
			q.Enabled = q.Retired = false;
			q.Options.RemoveAll(x => x.Retired);
			foreach (var option in q.Options) option.Id = 0;
			if (!ss.IsFinished) q.QuestionnaireId = FindBook(ss.SafeRemainingArgument)?.Id ?? 0;
			else if (creating) q.QuestionnaireId = SelectedRecord<EditingBook>(actor)?.Id ?? 0;
			SaveQuestion();
			return;
		}
		if (verb == "retire") { q.Retired = true; q.Enabled = false; SaveQuestion(); return; }
		if (verb != "set") { Send(CQuestionHelp); return; }
		var property = ss.PopForSwitch();
		QuestionPayload payload = q;
		if (property == "answer")
		{
			var which = ss.PopSpeech();
			if (which.EqualTo("add"))
			{
				var name = ss.SafeRemainingArgument;
				if (NameProblem(name, q.Options.Select(x => x.Name)) is { } problem) { Send(problem); return; }
				if (q.Enabled)
				{
					Send("Disable the question before adding an incomplete answer. Use cquestion set enabled no.");
					return;
				}
				q.Options.Add(new ChargenAnswer { Name = name, Order = q.Options.Count + 1 });
				SaveQuestion();
				return;
			}
			var option = q.Options.Find(x => !x.Retired && (x.Name.EqualTo(which) || x.Id.ToString() == which));
			if (option == null) { Send("There is no such active answer."); return; }
			property = ss.PopForSwitch();
			payload = option;
			var value = ss.SafeRemainingArgument;
			switch (property)
			{
				case "remove": option.Retired = true; SaveQuestion(); return;
				case "name":
					if (NameProblem(value, q.Options.Where(x => x != option).Select(x => x.Name)) is { } problem)
					{ Send(problem); return; }
					option.Name = value;
					SaveQuestion();
					return;
				case "tagline": option.Tagline = value; SaveQuestion(); return;
				case "description": EditProse(actor, value, option.Description, x => { option.Description = x; SaveQuestion(); }); return;
				case "order" when int.TryParse(value, out var order): option.Order = order; SaveQuestion(); return;
				case "range":
					if (!Number(actor, ss.PopSpeech(), out var from) || !Number(actor, ss.PopSpeech(), out var to) || from > to)
					{ Send("Specify a valid inclusive range."); return; }
					option.From = from;
					option.To = to;
					SaveQuestion();
					return;
			}
		}
		else
		{
			var value = ss.SafeRemainingArgument;
			switch (property)
			{
				case "name": q.Name = value; SaveQuestion(); return;
				case "enabled" when YesNo(value) is { } flag: q.Enabled = flag; SaveQuestion(); return;
				case "questionnaire": q.QuestionnaireId = FindBook(value)?.Id ?? 0; SaveQuestion(); return;
				case "priority" when int.TryParse(value, out var priority): q.Priority = priority; SaveQuestion(); return;
				case "question":
				case "prompt": EditProse(actor, value, q.Prompt, x => { q.Prompt = x; SaveQuestion(); }); return;
				case "type" when Enum.TryParse<ChargenQuestionType>(value, true, out var type) && Enum.IsDefined(type):
					q.Type = type;
					q.Minimum = type == ChargenQuestionType.Numeric ? 0 : 1;
					q.Maximum = type switch { ChargenQuestionType.Text => 2000, ChargenQuestionType.Numeric => 100, _ => 1 };
					q.Increment = 1;
					q.Precision = 0;
					SaveQuestion();
					return;
				case "limits" when q.Type != ChargenQuestionType.Single:
					if (!Number(actor, ss.PopSpeech(), out var min) || !Number(actor, ss.PopSpeech(), out var max))
					{ Send("Specify both limits."); return; }
					q.Minimum = min;
					q.Maximum = max;
					if (!ss.IsFinished)
					{
						var precision = 0;
						if (q.Type != ChargenQuestionType.Numeric || !Number(actor, ss.PopSpeech(), out var step) ||
						    !ss.IsFinished && !int.TryParse(ss.SafeRemainingArgument, out precision))
						{ Send("Only numeric questions can have a step and precision."); return; }
						q.Increment = step;
						q.Precision = precision;
					}
					SaveQuestion();
					return;
			}
		}

		var remaining = ss.SafeRemainingArgument;
		switch (property)
		{
			case "followup": EditProse(actor, remaining, payload.FollowUp, x => { payload.FollowUp = x; SaveQuestion(); }); return;
			case "journal" when YesNo(remaining) is { } journal: payload.Journal = journal; break;
			case "prog":
			case "creationprog":
				var creation = property == "creationprog";
				var prog = remaining.EqualTo("none") ? null : QuestionnaireValidation.Resolve(world, remaining, creation);
				if (prog == null && !remaining.EqualTo("none"))
				{ Send(creation ? "Specify a compiled Void(Character) prog." : "Specify a compiled Boolean(Chargen) prog."); return; }
				if (creation) payload.CreationProgId = prog?.Id;
				else payload.AvailabilityProgId = prog?.Id;
				break;
			case "benefit":
				if (EditBenefit(actor, payload, ss) is { } error) { Send(error); return; }
				break;
			default: Send(CQuestionHelp); return;
		}
		SaveQuestion();
	}

	private static bool Number(ICharacter actor, string text, out decimal number) =>
		decimal.TryParse(text, NumberStyles.Number, actor, out number);

	private static string? EditBenefit(ICharacter actor, QuestionPayload target, StringStack ss)
	{
		var field = ss.PopForSwitch();
		if (field is "remove" or "rank" or "visible")
		{
			if (!int.TryParse(ss.PopSpeech(), out var index) || index < 1 || index > target.Grants.Count)
				return "Specify the number of the benefit.";
			index--;
			var grant = target.Grants[index];
			var option = ss.SafeRemainingArgument;
			if (field == "remove") target.Grants.RemoveAt(index);
			else if (field == "visible" && (option.EqualTo("default") || YesNo(option).HasValue))
				target.Grants[index] = grant with { Visible = YesNo(option) };
			else if (field == "rank" && int.TryParse(option, out var rank) && rank >= 0)
				target.Grants[index] = grant with { Rank = rank };
			else return "Use a non-negative rank or yes, no or default for visibility.";
			return null;
		}

		if (!Enum.TryParse<ChargenBenefitType>(field, true, out var type) || !Enum.IsDefined(type)) return CQuestionHelp;
		ChargenBenefit benefit;
		if (type == ChargenBenefitType.Register)
		{
			var temporary = ss.PeekSpeech().EqualTo("temporary");
			if (temporary) ss.PopSpeech();
			var name = ss.PopSpeech();
			var operation = ss.PopForSwitch();
			var value = ss.SafeRemainingArgument;
			if (actor.Gameworld.VariableRegister.GetType(ProgVariableTypes.Character, name) == ProgVariableTypes.Number)
			{
				if (!Number(actor, value, out var amount)) return "Specify a numeric register value.";
				value = amount.ToString(CultureInfo.InvariantCulture);
			}
			benefit = new(type, Register: name, Operation: operation, Value: value, Temporary: temporary);
		}
		else
		{
			if (!long.TryParse(ss.PopSpeech(), out var id) || id <= 0) return "Specify a target ID.";
			decimal amount = type == ChargenBenefitType.Item ? 1 : 0;
			if (type is ChargenBenefitType.Merit or ChargenBenefitType.Knowledge or ChargenBenefitType.Role or ChargenBenefitType.Outfit)
			{
				if (!ss.IsFinished) return "This benefit only takes a target ID.";
			}
			else if (ss.IsFinished && type is not (ChargenBenefitType.Skill or ChargenBenefitType.Item))
				return "Specify a numeric amount.";
			else if (!ss.IsFinished && !Number(actor, ss.SafeRemainingArgument, out amount)) return "Specify a numeric amount.";
			benefit = new(type, id, amount);
		}
		if (ChargenBenefitResolver.Problem(actor.Gameworld, benefit) is { } error) return error;
		target.Grants.Add(benefit);
		return null;
	}

	private static string QuestionDetails(ChargenQuestion q, ICharacter actor)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"#{q.Id.ToString("N0", actor)} {q.Name.ColourName()} in questionnaire #{q.QuestionnaireId.ToString("N0", actor)}");
		sb.AppendLine($"Enabled {q.Enabled.ToColouredString()}  Retired {q.Retired.ToColouredString()}  Priority {q.Priority.ToString("N0", actor)}");
		sb.AppendLine($"{q.Type.DescribeEnum()} {q.Minimum.ToString(actor)} to {q.Maximum.ToString(actor)}" +
			(q.Type == ChargenQuestionType.Numeric ? $" step {q.Increment.ToString(actor)} precision {q.Precision.ToString(actor)}" : ""));
		sb.AppendLine(q.Prompt);
		void Payload(QuestionPayload p)
		{
			sb.AppendLine($"Filter {p.AvailabilityProgId?.ToString(actor) ?? "none"}  Creation prog {p.CreationProgId?.ToString(actor) ?? "none"}  Journal {p.Journal.ToColouredString()}");
			if (p.FollowUp.Length > 0) sb.AppendLine($"Follow-up\n{p.FollowUp}");
			var i = 0;
			foreach (var b in p.Grants)
				sb.AppendLine($"  {(++i).ToString(actor)}. {ChargenBenefitResolver.Display(b, actor.Gameworld, actor)}  Visible {b.Visible?.ToColouredString() ?? "default"}");
		}
		Payload(q);
		foreach (var a in q.OrderedAnswers())
		{
			sb.AppendLine($"\n#{a.Id.ToString("N0", actor)} {a.Name.ColourName()} (order {a.Order.ToString(actor)}) — {a.Tagline}");
			if (q.Type == ChargenQuestionType.Numeric) sb.AppendLine($"Range {a.From?.ToString(actor)} to {a.To?.ToString(actor)}");
			sb.AppendLine(a.Description);
			Payload(a);
		}
		return sb.ToString();
	}

	private static void ValidateQuestions(ICharacter actor)
	{
		var world = actor.Gameworld;
		var issues = ChargenRoute.For(world).Errors.ToList();
		foreach (var q in ChargenRoute.All(world).Where(x => !x.Retired).SelectMany(x => x.Items).Where(x => !x.Retired))
			issues.AddRange(QuestionnaireValidation.Problems(world, q).Select(x => $"{q.Name} — {x}"));
		actor.OutputHandler.Send(issues.Count == 0 ? "Questionnaire definitions are valid. Dynamic filters require an applicant preview." :
			string.Join("\n", issues).ColourError());
		WarnAboutReferences(actor);
	}

	private static void WarnAboutReferences(ICharacter actor)
	{
		var warnings = QuestionnaireValidation.Warnings(actor.Gameworld).Distinct().ToList();
		if (warnings.Count > 0) actor.OutputHandler.Send(string.Join("\n", warnings).ColourError());
	}

	private static void Preview(ICharacter actor, ChargenQuestionsStoryboard book, ChargenQuestion? single, string application)
	{
		CharacterCreation.Chargen? app = null;
		if (application.Length > 0)
		{
			using (new FMDB())
			{
				var row = long.TryParse(application, out var id) ? FMDB.Context.Chargens.Find(id) : null;
				if (row == null) { actor.OutputHandler.Send("No such application."); return; }
				app = new CharacterCreation.Chargen(row, actor.Gameworld, FMDB.Context.Accounts.Find(row.AccountId)!);
			}
		}
		var route = ChargenRoute.ForPreview(actor.Gameworld, book);
		if (app != null && route.Errors.Count > 0)
		{
			actor.OutputHandler.Send(string.Join("\n", route.Errors).ColourError());
			return;
		}
		var sb = new StringBuilder();
		sb.AppendLine(book.Name.ColourName());
		sb.AppendLine(book.Introduction.SubstituteANSIColour());
		foreach (var q in single == null ? book.OrderedQuestions() : new[] { single })
		{
			var offer = app == null ? new QuestionOffer(q, q.OrderedAnswers().ToList()) : app.Offer(book, q, route);
			sb.AppendLine(q.Prompt.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));
			if (offer == null) { sb.AppendLine($"Skipped by filter #{q.AvailabilityProgId} or insufficient eligible answers."); continue; }
			sb.AppendLine($"{q.Type.DescribeEnum()} ({q.Minimum.ToString(actor)} to {q.Maximum.ToString(actor)})");
			if (q.FollowUp.Length > 0) sb.AppendLine(q.FollowUp);
			foreach (var benefit in q.Grants) sb.AppendLine(ChargenBenefitResolver.Display(benefit, actor.Gameworld, actor));
			foreach (var a in q.OrderedAnswers())
			{
				sb.AppendLine($"{a.Name} — {a.Tagline}" + (offer.Options.Contains(a) ? "" : $" (excluded by #{a.AvailabilityProgId})"));
				sb.AppendLine(a.Description);
				sb.AppendLine(a.FollowUp);
				foreach (var b in a.Grants) sb.AppendLine(ChargenBenefitResolver.Display(b, actor.Gameworld, actor));
			}
		}
		sb.AppendLine(book.Completion.SubstituteANSIColour());
		actor.OutputHandler.Send(sb.ToString());
	}

	[PlayerCommand("ChargenAnswers", "chargenanswers")]
	[CommandPermission(PermissionLevel.Admin)]
	[HelpInfo("chargenanswers", "Use chargenanswers <character name or ID> [question name or ID] to inspect permanent answers, including offline PCs.", AutoHelp.HelpArgOrNoArg)]
	protected static void ChargenAnswers(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		var who = ss.PopSpeech();
		var filter = ss.SafeRemainingArgument;
		MudSharp.Models.CharacterQuestionnaireHistory? history;
		using (new FMDB())
		{
			if (!long.TryParse(who, out var id))
			{
				var matches = FMDB.Context.Characters.Where(x => x.Name == who && x.AccountId != null)
					.Select(x => x.Id).Take(2).ToList();
				if (matches.Count > 1)
				{
					actor.OutputHandler.Send("Several characters have that name. Specify a character ID.");
					return;
				}
				id = matches.Count == 1 ? matches[0] :
					CharacterInstanceIdentityComparer.IdentityId(actor.Gameworld.TryPlayerCharacterByName(who));
			}
			history = FMDB.Context.CharacterQuestionnaireHistories.Find(id);
		}
		if (history == null) { actor.OutputHandler.Send("No recorded answers for that character."); return; }
		var sb = new StringBuilder();
		var answers = QuestionnaireStore.Read<List<ChargenQuestionResponse>>(history.Responses);
		foreach (var response in answers
			.Where(x => filter.Length == 0 || x.QuestionName.EqualTo(filter) || x.QuestionId.ToString() == filter))
		{
			sb.AppendLine($"{response.Questionnaire} — {response.QuestionName} (#{response.QuestionId.ToString("N0", actor)})".ColourName());
			sb.AppendLine(response.Prompt);
			sb.AppendLine(response.Describe(actor, true));
			if (response.FollowUp.Length > 0) sb.AppendLine(response.FollowUp);
			foreach (var benefit in response.Benefits)
				sb.AppendLine(ChargenBenefitResolver.Display(benefit, actor.Gameworld, actor));
		}
		if (sb.Length > 0)
		{
			foreach (var (key, status) in QuestionnaireStore.Read<Dictionary<string, string>>(history.Delivery))
				sb.AppendLine($"Delivery {key} — {status}");
		}
		actor.OutputHandler.Send(sb.Length == 0 ? "There are no matching recorded answers." : sb.ToString());
	}
}
