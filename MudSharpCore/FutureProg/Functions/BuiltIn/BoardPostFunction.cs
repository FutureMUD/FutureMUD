#nullable enable

using MudSharp.Community.Boards;
using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions.BuiltIn;

internal sealed class BoardPostFunction(IList<IFunction> parameters, BoardPostFunction.Operation operation)
	: BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType
	{
		get => operation is Operation.Find or Operation.Add ? ProgVariableTypes.BoardPost : ProgVariableTypes.Boolean;
		protected set { }
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error)
		{
			return StatementResult.Error;
		}

		Result = ReturnType == ProgVariableTypes.Boolean ? new BooleanVariable(false) : new NullVariable(ReturnType);
		if (ParameterFunctions[0].Result?.GetObject is not Board board)
		{
			return StatementResult.Normal;
		}

		if (operation == Operation.Add)
		{
			var hasAuthor = ParameterFunctions.Count == 4;
			if (TryGetContent(hasAuthor ? 2 : 1, out var title, out var text))
			{
				if (!hasAuthor)
				{
					Result = board.AddPost("System", title, text);
				}
				else if (ParameterFunctions[1].Result?.GetObject is ICharacter author)
				{
					Result = board.AddPost(author, title, text);
				}
			}

			return StatementResult.Normal;
		}

		if (ParameterFunctions[1].Result?.GetObject is not decimal id ||
		    id is <= 0 or > long.MaxValue || id != decimal.Truncate(id))
		{
			return StatementResult.Normal;
		}

		var post = board.GetPost((long)id);
		if (post is null)
		{
			return StatementResult.Normal;
		}

		switch (operation)
		{
			case Operation.Find:
				Result = post;
				break;
			case Operation.Edit:
				if (TryGetContent(2, out var title, out var text))
				{
					post.UpdateContent(title, text);
					Result = new BooleanVariable(true);
				}
				break;
			case Operation.Delete:
				board.DeletePost(post);
				Result = new BooleanVariable(true);
				break;
		}

		return StatementResult.Normal;
	}

	private bool TryGetContent(int titleIndex, out string title, out string text)
	{
		title = (ParameterFunctions[titleIndex].Result?.GetObject as string)?.Trim() ?? "";
		text = ParameterFunctions[titleIndex + 1].Result?.GetObject as string ?? "";
		return title.Length is > 0 and <= 200 && text.Length <= 5000 && !string.IsNullOrWhiteSpace(text) &&
		       !title.Any(char.IsSurrogate) && !text.Any(char.IsSurrogate);
	}

	public static void RegisterFunctionCompiler()
	{
		const string boardHelp = "The existing board record.";
		const string idHelp = "The post's database ID, not its displayed position.";
		const string titleHelp = "The title, up to 200 characters.";
		const string textHelp = "The body, up to 5000 characters.";
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"boardpost", [ProgVariableTypes.Board, ProgVariableTypes.Number],
			(pars, _) => new BoardPostFunction(pars, Operation.Find),
			["board", "id"], [boardHelp, idHelp],
			"Finds a post on this board by ID, or returns null.", "Boards", ProgVariableTypes.BoardPost,
			allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"addboardpost", [ProgVariableTypes.Board, ProgVariableTypes.Text, ProgVariableTypes.Text],
			(pars, _) => new BoardPostFunction(pars, Operation.Add),
			["board", "title", "text"], [boardHelp, titleHelp, textHelp],
			"Publishes a system-authored post. Returns the new post, or null for a missing board or invalid content.",
			"Boards", ProgVariableTypes.BoardPost, allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"addboardpost", [ProgVariableTypes.Board, ProgVariableTypes.Character, ProgVariableTypes.Text, ProgVariableTypes.Text],
			(pars, _) => new BoardPostFunction(pars, Operation.Add),
			["board", "author", "title", "text"], [boardHelp, "The character to credit as the author.", titleHelp, textHelp],
			"Publishes a post with the supplied character as its author. Returns the new post or null for missing or invalid arguments.",
			"Boards", ProgVariableTypes.BoardPost, allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"editboardpost", [ProgVariableTypes.Board, ProgVariableTypes.Number, ProgVariableTypes.Text, ProgVariableTypes.Text],
			(pars, _) => new BoardPostFunction(pars, Operation.Edit),
			["board", "id", "title", "text"], [boardHelp, idHelp, titleHelp, textHelp],
			"Replaces a post's title and body while keeping its author and date. Returns true if the post was edited.",
			"Boards", ProgVariableTypes.Boolean, allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"deleteboardpost", [ProgVariableTypes.Board, ProgVariableTypes.Number],
			(pars, _) => new BoardPostFunction(pars, Operation.Delete),
			["board", "id"], [boardHelp, idHelp],
			"Removes a post from this board. Returns true if the post was removed.", "Boards", ProgVariableTypes.Boolean,
			allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
	}

	internal enum Operation
	{
		Find,
		Add,
		Edit,
		Delete
	}
}
