#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Community.Boards;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Editor;
using MudSharp.FutureProg;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
public class BoardWorkflowTests
{
	[TestMethod]
	public void BoardPostEditor_DoesNotSubmitAfterOriginalBoardLeavesReach()
	{
		var fixture = new Fixture();
		fixture.SetBoardInReach(true);
		fixture.BeginEditor();
		fixture.SetBoardInReach(false);

		fixture.Submit();

		fixture.Board.Verify(x => x.MakeNewPost(fixture.Actor.Object, "Market News", "Test post."), Times.Never);
		fixture.Output.Verify(x => x.Send(It.Is<string>(message => message.Contains("no longer reach that board")), true, false), Times.Once);
	}

	[TestMethod]
	public void BoardPostEditor_RechecksCurrentPermissionBeforeSubmitting()
	{
		var fixture = new Fixture();
		fixture.SetBoardInReach(true);
		fixture.BeginEditor();
		fixture.CanPost = false;

		fixture.Submit();

		fixture.Prog.Verify(x => x.Execute<bool?>(fixture.Actor.Object), Times.Exactly(2));
		fixture.Board.Verify(x => x.MakeNewPost(fixture.Actor.Object, "Market News", "Test post."), Times.Never);
		fixture.Output.Verify(x => x.Send(It.Is<string>(s => s.Contains("may not post")), true, false), Times.Once);
	}

	[TestMethod]
	public void BoardPostEditor_SubmitsWhenBoardRemainsReachableAndPermissionAllows()
	{
		var fixture = new Fixture();
		fixture.SetBoardInReach(true);
		fixture.BeginEditor();

		fixture.Submit();

		fixture.Board.Verify(x => x.MakeNewPost(fixture.Actor.Object, "Market News", "Test post."), Times.Once);
	}

	private sealed class Fixture
	{
		public Mock<ICharacter> Actor { get; } = new();
		public Mock<IRoom> Room { get; } = new();
		public Mock<IOutputHandler> Output { get; } = new();
		public Mock<IGameItem> Item { get; } = new();
		public Mock<IBoardItem> BoardItem { get; } = new();
		public Mock<IBoard> Board { get; } = new();
		public Mock<IFutureProg> Prog { get; } = new();
		public bool CanPost { get; set; } = true;
		private bool _boardInReach;
		private Action<string, IOutputHandler, object[]>? _submit;
		private object[]? _arguments;

		public Fixture()
		{
			Actor.SetupGet(x => x.Location).Returns(() => Room.Object);
			Actor.SetupGet(x => x.OutputHandler).Returns(Output.Object);
			Room.Setup(x => x.LayerCharacters(Actor.Object.RoomLayer)).Returns(Array.Empty<ICharacter>());
			Room.Setup(x => x.LayerGameItems(Actor.Object.RoomLayer)).Returns(() =>
				_boardInReach ? new[] { Item.Object } : Array.Empty<IGameItem>());
			Item.Setup(x => x.GetItemType<IBoardItem>()).Returns(BoardItem.Object);
			BoardItem.SetupGet(x => x.Parent).Returns(Item.Object);
			BoardItem.SetupGet(x => x.Board).Returns(Board.Object);
			BoardItem.SetupGet(x => x.CanPostToBoard).Returns(Prog.Object);
			BoardItem.SetupGet(x => x.CantPostToBoardEcho).Returns("You may not post here.");
			Prog.Setup(x => x.Execute<bool?>(Actor.Object)).Returns(() => CanPost);
			Actor.Setup(x => x.EditorMode(It.IsAny<Action<string, IOutputHandler, object[]>>(),
					It.IsAny<Action<IOutputHandler, object[]>>(), It.IsAny<double>(), It.IsAny<string>(),
					It.IsAny<EditorOptions>(), It.IsAny<object[]>()))
				.Callback<Action<string, IOutputHandler, object[]>, Action<IOutputHandler, object[]>, double, string,
					EditorOptions, object[]>((submit, _, _, _, _, arguments) =>
				{
					_submit = submit;
					_arguments = arguments;
				});
		}

		public void SetBoardInReach(bool reachable) => _boardInReach = reachable;

		public void BeginEditor()
		{
			BuilderWorkflowRegressionTests.Invoke(typeof(CommunicationsModule), "BoardWrite",
				Actor.Object, new StringStack("Market News"));
			Assert.IsNotNull(_submit);
			Assert.IsNotNull(_arguments);
		}

		public void Submit()
		{
			_submit!("Test post.", Output.Object, _arguments!);
		}
	}
}
