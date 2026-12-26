using MudSharp.Accounts;
using MudSharp.FutureProg.Variables;
using MudSharp.TimeAndDate.Date;

#nullable enable annotations

namespace MudSharp.Community.Boards;

public class Board : FrameworkItem, IBoard, IHaveFuturemud, IProgVariable
{
    public Board(MudSharp.Models.Board board, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = board.Id;
        _name = board.Name;
        DisplayOnLogin = board.ShowOnLogin;
		DiscordChannelId = board.DiscordChannelId;
        _calendarId = board.CalendarId;
        foreach (Models.BoardPost post in board.BoardPosts)
        {
            _posts.Add(new BoardPost(post, this, gameworld));
        }
    }

    #region Overrides of Item

    public override string FrameworkItemType => "Board";

    #endregion

    #region Implementation of IBoard

    public bool DisplayOnLogin { get; set; }
	internal string? DiscordChannelId { get; set; }
    private long? _calendarId;
    private ICalendar _calendar;

    public ICalendar Calendar => _calendar ??= Gameworld.Calendars.Get(_calendarId ?? 0);

    public void MakeNewPost(IAccount author, string title, string text)
    {
        _posts.Add(new BoardPost(this, author, title, text, Gameworld));
    }

    public void MakeNewPost(ICharacter author, string title, string text)
    {
        AddPost(author, title, text);
    }

	internal BoardPost AddPost(ICharacter author, string title, string text)
	{
		var post = new BoardPost(this, author, title, text, Gameworld);
		_posts.Add(post);
		return post;
	}

    public void MakeNewPost(string authorName, string title, string text)
    {
        AddPost(authorName, title, text);
    }

	internal BoardPost AddPost(string authorName, string title, string text)
	{
		var post = new BoardPost(this, authorName, title, text, Gameworld);
		_posts.Add(post);
		return post;
	}

    public void DeletePost(IBoardPost post)
    {
		if (post is BoardPost boardPost && _posts.Contains(boardPost))
		{
			boardPost.Delete();
			_posts.Remove(boardPost);
		}
    }

    private readonly List<BoardPost> _posts = new();
    public IEnumerable<IBoardPost> Posts => _posts;
	internal BoardPost? GetPost(long id) => _posts.FirstOrDefault(x => x.Id == id);

    #endregion

    #region Implementation of IHaveFuturemud

    public IFuturemud Gameworld { get; set; }

    #endregion

	public ProgVariableTypes Type => ProgVariableTypes.Board;
	public object GetObject => this;

	public IProgVariable GetProperty(string property) => property.ToLowerInvariant() switch
	{
		"id" => new NumberVariable(Id),
		"name" => new TextVariable(Name),
		"calendar" => Calendar is { } calendar ? calendar : new NullVariable(ProgVariableTypes.Calendar),
		"postcount" => new NumberVariable(_posts.Count),
		"posts" => new CollectionVariable(_posts.OrderByDescending(x => x.PostTime)
			.ThenByDescending(x => x.Id).ToList(), ProgVariableTypes.BoardPost),
		_ => throw new NotSupportedException($"Unsupported board property {property}.")
	};

	public static void RegisterFutureProgCompiler()
	{
		ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.Board,
			new Dictionary<string, ProgVariableTypes>
			{
				["id"] = ProgVariableTypes.Number,
				["name"] = ProgVariableTypes.Text,
				["calendar"] = ProgVariableTypes.Calendar,
				["postcount"] = ProgVariableTypes.Number,
				["posts"] = ProgVariableTypes.BoardPost | ProgVariableTypes.Collection
			},
			new Dictionary<string, string>
			{
				["id"] = "The board's database ID.",
				["name"] = "The name of the board record.",
				["calendar"] = "The calendar used to date posts on this board.",
				["postcount"] = "The number of posts currently on the board.",
				["posts"] = "The current posts, newest first."
			});
	}

	internal static Board? Find(IFuturemud gameworld, string nameOrId)
	{
		if (long.TryParse(nameOrId, out var id))
		{
			return gameworld.Boards.Get(id) as Board;
		}

		var name = nameOrId.Trim();
		var matches = gameworld.Boards.OfType<Board>().Where(x => x.Name.EqualTo(name)).Take(2).ToList();
		return matches.Count == 1 ? matches[0] : null;
	}
}
