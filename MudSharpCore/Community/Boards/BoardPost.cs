using JetBrains.Annotations;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Character.Name;
using MudSharp.Database;
using MudSharp.Discord;
using MudSharp.Framework.Save;
using MudSharp.FutureProg.Variables;
using MudSharp.Models;
using MudSharp.TimeAndDate;

namespace MudSharp.Community.Boards;

public class BoardPost : LateInitialisingItem, IBoardPost, IProgVariable
{
    public BoardPost(MudSharp.Models.BoardPost post, IBoard board, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = post.Id;
        IdInitialised = true;
        Board = board;
        Title = post.Title;
        Text = post.Content;
        PostTime = post.PostTime;
        AuthorId = post.AuthorId;
        AuthorIsCharacter = post.AuthorIsCharacter;
        InGameDateTime = !string.IsNullOrEmpty(post.InGameDateTime)
            ? MudDateTime.FromStoredStringOrFallback(post.InGameDateTime, Gameworld,
                StoredMudDateTimeFallback.CurrentDateTime, "BoardPost", post.Id, post.Title, "InGameDateTime")
            : null;
        AuthorFullDescription = post.AuthorFullDescription;
        AuthorShortDescription = post.AuthorShortDescription;
        _authorName = post.AuthorName;
    }

    public BoardPost(IBoard board, IAccount account, string title, string text, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        Board = board;
        AuthorId = account?.Id;
        _authorName = account?.Name ?? "System";
        Title = title;
        Text = text;
        PostTime = DateTime.UtcNow;
        InGameDateTime = Board.Calendar?.CurrentDateTime;
        AuthorIsCharacter = false;
        Gameworld.SaveManager.AddInitialisation(this);
    }

    public BoardPost(IBoard board, ICharacter author, string title, string text, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        Board = board;
        AuthorId = author is null ? null : CharacterInstanceIdentityComparer.IdentityId(author);
        _authorName = author?.CurrentName.GetName(NameStyle.FullName) ?? "System";
        AuthorShortDescription =
            author?.HowSeen(author, colour: false,
                flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreSelf);
        AuthorFullDescription =
            author?.Body.LookText(author, false);
        Title = title;
        Text = text;
        PostTime = DateTime.UtcNow;
        InGameDateTime = Board.Calendar?.CurrentDateTime ?? author?.Location?.DateTime();
        AuthorIsCharacter = true;
        Gameworld.SaveManager.AddInitialisation(this);
    }

    public BoardPost(IBoard board, string authorName, string title, string text, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        Board = board;
        AuthorId = null;
        _authorName = string.IsNullOrWhiteSpace(authorName) ? "System" : authorName.Trim();
        Title = title;
        Text = text;
        PostTime = DateTime.UtcNow;
        InGameDateTime = Board.Calendar?.CurrentDateTime;
        AuthorIsCharacter = false;
        Gameworld.SaveManager.AddInitialisation(this);
    }

    #region Overrides of Item

    public override string FrameworkItemType => "BoardPost";
    public override string Name => Title;

    #endregion

    #region Implementation of IBoardPost

    public IBoard Board { get; set; }
    public string Text { get; set; }
    public long? AuthorId { get; set; }

    public string AuthorShortDescription { get; set; }
    public string AuthorFullDescription { get; set; }

    private string _authorName;

    public string AuthorName
    {
        get
        {
            if (!AuthorId.HasValue)
            {
                return string.IsNullOrWhiteSpace(_authorName) ? "System" : _authorName;
            }

            if (_authorName == null)
            {
                if (AuthorIsCharacter)
                {
                    _authorName = Gameworld.TryGetCharacter(AuthorId.Value, true).PersonalName
                                           .GetName(NameStyle.FullName);
                }
                else
                {
                    using (new FMDB())
                    {
                        _authorName = FMDB.Context.Accounts.FirstOrDefault(x => x.Id == AuthorId.Value)?.Name ??
                                      "System";
                    }
                }

                Changed = true;
            }

            return _authorName;
        }
    }

    public string Title { get; set; }

    public DateTime PostTime { get; set; }
    public bool AuthorIsCharacter { get; set; }
    public MudDateTime InGameDateTime { get; set; }

    public void Delete()
    {
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                Models.BoardPost dbitem = FMDB.Context.BoardPosts.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.BoardPosts.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    #endregion

    #region Overrides of LateInitialisingItem

    public override void Save()
    {
        Models.BoardPost dbitem = FMDB.Context.BoardPosts.Find(Id);
        if (dbitem != null)
        {
            dbitem.Content = Text;
            dbitem.AuthorId = AuthorId;
            dbitem.Title = Title;
            dbitem.InGameDateTime = InGameDateTime?.GetDateTimeString();
            dbitem.AuthorIsCharacter = AuthorIsCharacter;
            dbitem.PostTime = PostTime;
            dbitem.AuthorName = AuthorName;
            dbitem.AuthorFullDescription = AuthorFullDescription;
            dbitem.AuthorShortDescription = AuthorShortDescription;
        }

        Changed = false;
    }

    public override object DatabaseInsert()
    {
        Models.BoardPost dbitem = new();
        FMDB.Context.BoardPosts.Add(dbitem);
        dbitem.Title = Title;
        dbitem.Content = Text;
        dbitem.AuthorId = AuthorId;
        dbitem.BoardId = Board.Id;
        dbitem.PostTime = PostTime;
        dbitem.AuthorIsCharacter = AuthorIsCharacter;
        dbitem.InGameDateTime = InGameDateTime?.GetDateTimeString();
        dbitem.AuthorFullDescription = AuthorFullDescription;
        dbitem.AuthorShortDescription = AuthorShortDescription;
        dbitem.AuthorName = AuthorName;
		if (Board is Community.Boards.Board { DiscordChannelId: { } destination } &&
		    DiscordStoryDispatcher.CanMirror(Gameworld, FMDB.Context, Board.Id))
		{
			DiscordStoryDispatcher.QueuePost(FMDB.Context, dbitem, destination, DateTime.UtcNow);
		}

        return dbitem;
    }

    public override void SetIDFromDatabase(object dbitem)
    {
        Models.BoardPost dbpost = (MudSharp.Models.BoardPost)dbitem;
        _id = dbpost.Id;
    }

    #endregion

	internal void UpdateContent(string title, string text)
	{
		Title = title;
		Text = text;
		Changed = true;
	}

	public ProgVariableTypes Type => ProgVariableTypes.BoardPost;
	public object GetObject => this;

	public IProgVariable GetProperty(string property) => property.ToLowerInvariant() switch
	{
		"id" => new NumberVariable(Id),
		"board" => Board is IProgVariable board ? board : new NullVariable(ProgVariableTypes.Board),
		"title" => new TextVariable(Title),
		"text" => new TextVariable(Text),
		"authorname" => new TextVariable(AuthorName),
		"posttime" => new DateTimeVariable(PostTime),
		"ingamedatetime" => InGameDateTime is { } date ? date : new NullVariable(ProgVariableTypes.MudDateTime),
		_ => throw new NotSupportedException($"Unsupported board post property {property}.")
	};

	public static void RegisterFutureProgCompiler()
	{
		ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.BoardPost,
			new Dictionary<string, ProgVariableTypes>
			{
				["id"] = ProgVariableTypes.Number,
				["board"] = ProgVariableTypes.Board,
				["title"] = ProgVariableTypes.Text,
				["text"] = ProgVariableTypes.Text,
				["authorname"] = ProgVariableTypes.Text,
				["posttime"] = ProgVariableTypes.DateTime,
				["ingamedatetime"] = ProgVariableTypes.MudDateTime
			},
			new Dictionary<string, string>
			{
				["id"] = "The post's database ID.",
				["board"] = "The board that owns this post.",
				["title"] = "The title of the post.",
				["text"] = "The body of the post.",
				["authorname"] = "The displayed author name.",
				["posttime"] = "When the post was originally written, in UTC.",
				["ingamedatetime"] = "When the post was originally written in the board's calendar, if known."
			});
	}
}
