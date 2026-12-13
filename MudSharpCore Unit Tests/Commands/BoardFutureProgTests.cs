#nullable enable

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Character.Name;
using MudSharp.Community.Boards;
using MudSharp.Commands.Modules;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.TimeAndDate.Date;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
public class BoardFutureProgTests
{
	[ClassInitialize]
	public static void Initialise(TestContext _) => FutureProgTestBootstrap.EnsureInitialised();

	[TestMethod]
	public void BoardProgs_PublishRefreshReadAndRemoveAQuestNotice()
	{
		using var database = new InMemoryDatabaseTestScope();
		var fixture = new Fixture();
		var row = new MudSharp.Models.Board { Id = 101, Name = "MarketQuestNotices" };
		database.Context.Boards.Add(row);
		database.Context.SaveChanges();
		var board = fixture.Add(row);
		var otherBoard = fixture.Add(new MudSharp.Models.Board { Id = 102, Name = "Other notices" });
		var publisher = fixture.Compile(ProgVariableTypes.Boolean, """
			if (isnull(@noticeboard))
				return false
			end if
			foreach (post in @noticeboard.posts)
				if (@post.title == @title)
					return editboardpost(@noticeboard, @post.id, @title, @message)
				end if
			end foreach
			var added = addboardpost(@noticeboard, @title, @message)
			return isnull(@added) == false
			""", (ProgVariableTypes.Board, "noticeboard"), (ProgVariableTypes.Text, "title"),
			(ProgVariableTypes.Text, "message"));
		const string title = "Help the missing courier";
		Assert.IsTrue(publisher.ExecuteBool(board, title, "Ask the clerk for the route."));
		var post = (BoardPost)board.Posts.Single();
		var id = post.Id;
		Assert.IsTrue(id > 0);
		Assert.IsNull(post.AuthorId);
		Assert.AreEqual("System", post.AuthorName);
		Assert.IsTrue(publisher.ExecuteBool(board, title, "The clerk is now at the bridge."));
		Assert.AreSame(post, board.Posts.Single());
		fixture.World.SaveManager.Flush();

		database.Context.ChangeTracker.Clear();
		var reloaded = new Board(database.Context.Boards.Include(x => x.BoardPosts).Single(), fixture.World);
		fixture.Boards.Remove(board);
		fixture.Boards.Add(reloaded);
		var reader = fixture.Compile(ProgVariableTypes.BoardPost, "return boardpost(board(\"MarketQuestNotices\"), @id)",
			(ProgVariableTypes.Number, "id"));
		var saved = reader.Execute<BoardPost>(id);
		Assert.IsNotNull(saved);
		Assert.AreSame(reloaded, saved.GetProperty("board").GetObject);
		Assert.AreEqual(id, saved.Id);
		Assert.AreEqual(title, saved.Title);
		Assert.AreEqual("The clerk is now at the bridge.", saved.Text);
		Assert.AreEqual("System", saved.AuthorName);

		var remove = fixture.Compile(ProgVariableTypes.Boolean, "return deleteboardpost(@noticeboard, @id)",
			(ProgVariableTypes.Board, "noticeboard"), (ProgVariableTypes.Number, "id"));
		Assert.IsFalse(remove.ExecuteBool(otherBoard, id));
		Assert.IsTrue(remove.ExecuteBool(reloaded, id));
		Assert.IsFalse(remove.ExecuteBool(reloaded, id));
		Assert.IsEmpty(reloaded.Posts);
		Assert.IsFalse(database.Context.BoardPosts.Any());
	}

	[TestMethod]
	public void BoardLookup_RejectsAmbiguousNamesAndInvalidIds()
	{
		var fixture = new Fixture();
		var board = fixture.Add(new MudSharp.Models.Board { Id = 1, Name = "Market Notices" });
		var byName = fixture.Compile(ProgVariableTypes.Board, "return board(@name)", (ProgVariableTypes.Text, "name"));
		var byId = fixture.Compile(ProgVariableTypes.Board, "return toboard(@id)", (ProgVariableTypes.Number, "id"));
		Assert.AreSame(board, byName.Execute<Board>("market notices"));
		Assert.AreSame(board, byName.Execute<Board>("1"));
		Assert.IsNull(byName.Execute<Board>("Market"));
		fixture.Add(new MudSharp.Models.Board { Id = 2, Name = "Market Notices" });
		Assert.IsNull(byName.Execute<Board>("Market Notices"));
		Assert.AreSame(board, byId.Execute<Board>(1));
		Assert.IsNull(byId.Execute<Board>(1.4m));
		Assert.IsNull(byId.Execute<Board>(decimal.MaxValue));
	}

	[TestMethod]
	public void AddBoardPost_WithCharacter_SavesIdentityAndPostingDescriptions()
	{
		using var database = new InMemoryDatabaseTestScope();
		var fixture = new Fixture();
		var row = new MudSharp.Models.Board { Id = 1, Name = "Market Notices" };
		database.Context.Boards.Add(row);
		database.Context.SaveChanges();
		var board = fixture.Add(row);
		var author = new Mock<ICharacter>();
		author.SetupGet(x => x.Id).Returns(99);
		author.SetupGet(x => x.Identity).Returns(Mock.Of<ICharacterIdentity>(x => x.Id == 42));
		author.SetupGet(x => x.Type).Returns(ProgVariableTypes.Character);
		author.SetupGet(x => x.GetObject).Returns(author.Object);
		author.SetupGet(x => x.CurrentName)
			.Returns(Mock.Of<IPersonalName>(x => x.GetName(NameStyle.FullName) == "Mara Clerk"));
		author.Setup(x => x.HowSeen(author.Object, false, DescriptionType.Short, false,
				PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreSelf))
			.Returns("a market clerk");
		author.SetupGet(x => x.Body)
			.Returns(Mock.Of<IBody>(x => x.LookText(author.Object, false) == "A market clerk wearing a green coat."));
		var prog = fixture.Compile(ProgVariableTypes.BoardPost,
			"return addboardpost(@target, @author, @title, @body)",
			(ProgVariableTypes.Board, "target"), (ProgVariableTypes.Character, "author"),
			(ProgVariableTypes.Text, "title"), (ProgVariableTypes.Text, "body"));

		Assert.IsNull(prog.Execute<BoardPost>(board, null, "Title", "Body"));
		Assert.IsEmpty(board.Posts);
		var post = prog.Execute<BoardPost>(board, author.Object, "Courier wanted", "See me in the market.");
		Assert.IsNotNull(post);
		Assert.AreSame(post, board.Posts.Single());
		fixture.World.SaveManager.Flush();

		database.Context.ChangeTracker.Clear();
		var reloaded = new Board(database.Context.Boards.Include(x => x.BoardPosts).Single(), fixture.World);
		var saved = reloaded.Posts.Single();
		Assert.IsTrue(saved.AuthorIsCharacter);
		Assert.AreEqual(42L, saved.AuthorId);
		Assert.AreEqual("Mara Clerk", saved.AuthorName);
		Assert.AreEqual("a market clerk", saved.AuthorShortDescription);
		Assert.AreEqual("A market clerk wearing a green coat.", saved.AuthorFullDescription);
	}

	[TestMethod]
	public void BoardFunctions_AreAvailableToBuilderProgs()
	{
		var functions = FutureProg.GetFunctionCompilerInformations()
			.Where(x => x.Category == "Boards").ToList();
		Assert.AreEqual(9, functions.Count);
		foreach (var function in functions)
		{
			CollectionAssert.AreEquivalent(new[] { FutureProgCompilationContext.StandardFutureProg },
				function.AllowedContexts.ToArray());
		}
	}

	[TestMethod]
	public void GetArgument_BoardPost_UsesBoardAndDurablePostId()
	{
		var fixture = new Fixture();
		var row = new MudSharp.Models.Board { Id = 1, Name = "Market Notices" };
		row.BoardPosts.Add(new MudSharp.Models.BoardPost { Id = 42, Title = "Courier", Content = "Visit the clerk." });
		var board = fixture.Add(row);
		fixture.Add(new MudSharp.Models.Board { Id = 2, Name = "Other Notices" });
		var actor = BuilderWorkflowRegressionTests.Actor(fixture.World).Object;

		var resolved = ProgModule.GetArgumentFromRemainingInput(ProgVariableTypes.BoardPost,
			new StringStack("(\"Market Notices\" 42)"), 1, actor);
		Assert.IsTrue(resolved.success);
		Assert.AreSame(board.Posts.Single(), resolved.result);
		Assert.IsFalse(ProgModule.GetArgument(ProgVariableTypes.BoardPost, "2 42", 1, actor).success);
		Assert.IsFalse(ProgModule.GetArgument(ProgVariableTypes.BoardPost, "1 1", 1, actor).success);
	}

	[TestMethod]
	public void AddBoardPost_RejectsInvalidContentBeforeQueueingAWrite()
	{
		var fixture = new Fixture();
		var board = fixture.Add(new MudSharp.Models.Board { Id = 1, Name = "Market Notices" });
		var prog = fixture.Compile(ProgVariableTypes.BoardPost, "return addboardpost(@target, @title, @body)",
			(ProgVariableTypes.Board, "target"), (ProgVariableTypes.Text, "title"), (ProgVariableTypes.Text, "body"));
		foreach (var (title, body) in new[]
		         {
			         (" ", "text"),
			         (new string('x', 201), "text"),
			         ("Title", " "),
			         ("Title", new string('x', 5001)),
			         ("Title", "\U0001F4DC")
		         })
		{
			Assert.IsNull(prog.Execute<BoardPost>(board, title, body));
		}

		Assert.IsNull(prog.Execute<BoardPost>(null, "Title", "Body"));
		Assert.IsEmpty(board.Posts);
	}

	private sealed class Fixture
	{
		public All<IBoard> Boards { get; } = new();
		public IFuturemud World { get; }

		public Fixture()
		{
			var world = new Mock<IFuturemud>();
			world.SetupGet(x => x.Boards).Returns(Boards);
			world.SetupGet(x => x.Calendars).Returns(new All<ICalendar>());
			world.SetupGet(x => x.SaveManager).Returns(new SaveManager());
			World = world.Object;
		}

		public Board Add(MudSharp.Models.Board row)
		{
			var board = new Board(row, World);
			Boards.Add(board);
			return board;
		}

		public FutureProg Compile(ProgVariableTypes returnType, string text,
			params (ProgVariableTypes Type, string Name)[] parameters)
		{
			var prog = new FutureProg(World, "TestBoardProg", returnType,
				parameters.Select(x => Tuple.Create(x.Type, x.Name)), text);
			Assert.IsTrue(prog.Compile(), prog.CompileError);
			return prog;
		}
	}
}
