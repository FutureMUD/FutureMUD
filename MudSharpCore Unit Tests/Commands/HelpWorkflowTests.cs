#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.CharacterCreation;
using MudSharp.Commands;
using MudSharp.Commands.Modules;
using MudSharp.Commands.Trees;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.Help;
using MudSharp.Models;
using MudSharp.PerceptionEngine;
using Helpfile = MudSharp.Help.Helpfile;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
public class HelpWorkflowTests
{
	[TestMethod]
	public void HelpSearchAndCategoryBrowse_UseVisibleMetadata()
	{
		var (actor, topics, output) = Catalogue();
		topics.Add(Topic(1, "Market Notes", "Notices", "Regular trading information", true));
		topics.Add(Topic(2, "Market Map", "Maps", "Where the traders meet", true));
		topics.Add(Topic(3, "Market Secrets", "Private", "Private trading arrangements", false));

		var search = Command("help search market trading");
		StringAssert.Contains(search, "Market Notes");
		StringAssert.Contains(search, "Regular trading information");
		Assert.IsFalse(search.Contains("Market Secrets"));
		Assert.IsFalse(search.Contains("Market Map"));
		var noMatch = Command("help search confidential-body");
		Assert.IsFalse(string.IsNullOrWhiteSpace(noMatch));
		Assert.IsFalse(noMatch.Contains("Market Notes"));
		var summary = Command("help on");
		StringAssert.Contains(summary, "Market Services");
		StringAssert.Contains(summary, "Notices");
		Assert.IsFalse(summary.Contains("Private"));
		var category = Command("help on \"Market Services\" Notices");
		StringAssert.Contains(category, "Market Notes");
		Assert.IsFalse(category.Contains("Market Map"));

		string Command(string command)
		{
			output.Clear();
			BuilderWorkflowRegressionTests.Invoke(typeof(HelpModule), "Help", actor.Object, command);
			return output.Single();
		}
	}

	[TestMethod]
	public void CommandHelp_FallbackHonoursAuthoredTopicVisibility()
	{
		var (actor, topics, output) = Catalogue();
		var allowed = false;
		var topic = Mock.Get(Topic(1, "market", "Notices", "Market information", false));
		topic.Setup(x => x.CanView(actor.Object)).Returns(() => allowed);
		topics.Add(topic.Object);
		var command = new CommandHelpInfo("market", "", AutoHelp.HelpArg, "", false);

		Assert.IsFalse(command.CheckHelp(actor.Object, "market help", actor.Object.OutputHandler));
		Assert.IsEmpty(output);
		allowed = true;
		Assert.IsTrue(command.CheckHelp(actor.Object, "market help", actor.Object.OutputHandler));
		Assert.AreEqual("confidential-body", output.Single());
	}

	[TestMethod]
	public void HEdit_StaffCanShowRestrictedTopicButStaleParagraphCannotOverwriteReplacement()
	{
		var (actor, topics, output) = Catalogue();
		actor.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(true);
		var prog = Mock.Of<IFutureProg>(x => x.Id == 1 && x.Name == "Restricted" && x.FunctionName == "Restricted");
		((All<IFutureProg>)actor.Object.Gameworld.FutureProgs).Add(prog);
		var topic = new Helpfile(NewRow(), actor.Object.Gameworld);
		topic.Rule = prog;
		var editable = topic.GetEditableHelpfile;
		var initial = Tuple.Create(prog, "Original instructions");
		var replacement = Tuple.Create(prog, "Updated instructions");
		editable.AdditionalTexts.Add(initial);
		topics.Add(topic);
		Assert.IsFalse(topic.CanView(actor.Object));

		BuilderWorkflowRegressionTests.Invoke(typeof(HelpModule), "HEdit", actor.Object, "hedit show \"Market Notes\"");
		StringAssert.Contains(output.Single(), "Original instructions");
		output.Clear();
		editable.AdditionalTexts[0] = replacement;
		BuilderWorkflowRegressionTests.Invoke(typeof(HelpModule), "HEditExtraTextEditPost", "Old editor text",
			actor.Object.OutputHandler, new object[] { actor.Object, topic, initial });
		StringAssert.Contains(output.Single(), "changed");
		Assert.AreSame(replacement, editable.AdditionalTexts.Single());
	}

	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, false)]
	[DataRow(true, true)]
	public void AuthoredTopic_ChargenHonoursCompatibleVisibilityRules(bool compatible, bool allowed)
	{
		var world = BuilderWorkflowRegressionTests.World();
		var account = Mock.Of<IAccount>(x => x.InnerLineFormatLength == 120 && x.LineFormatLength == 120);
		var chargen = Mock.Of<IChargen>(x => x.Account == account);
		var prog = new Mock<IFutureProg>();
		prog.Setup(x => x.MatchesParameters(It.Is<IEnumerable<ProgVariableTypes>>(p =>
			p.SequenceEqual(new[] { ProgVariableTypes.Chargen })))).Returns(compatible);
		prog.Setup(x => x.ExecuteBool(It.Is<object[]>(p => p.Length == 1 && p[0] == chargen))).Returns(allowed);
		var topic = new Helpfile(NewRow(), world.Object) { Rule = prog.Object };

		var result = topic.DisplayHelpFile(chargen);
		Assert.AreEqual(compatible && allowed, result.Contains("Public information"));
		prog.Verify(x => x.ExecuteBool(It.IsAny<object[]>()), compatible ? Times.Once() : Times.Never());
	}

	[TestMethod]
	public void HelpExtraParagraphs_LoadInDisplayOrderAndPersistEditsRemovalAndTopicDeletion()
	{
		using var database = new InMemoryDatabaseTestScope();
		var world = BuilderWorkflowRegressionTests.World();
		var prog = Mock.Of<IFutureProg>(x => x.Id == 1);
		((All<IFutureProg>)world.Object.FutureProgs).Add(prog);
		var row = NewRow();
		row.HelpfilesExtraTexts.Add(new HelpfilesExtraText { DisplayOrder = 3, RuleId = 1, Text = "Second" });
		row.HelpfilesExtraTexts.Add(new HelpfilesExtraText { DisplayOrder = 1, RuleId = 1, Text = "First" });
		database.Context.Helpfiles.Add(row);
		database.Context.SaveChanges();
		database.Context.ChangeTracker.Clear();

		var loaded = new Helpfile(ReadRow(), world.Object);
		CollectionAssert.AreEqual(new[] { "First", "Second" }, loaded.AdditionalTexts.Select(x => x.Item2).ToArray());
		loaded.ReorderExtraText(0, 1);
		loaded.GetEditableHelpfile.AdditionalTexts[1] = Tuple.Create(prog, "First revised");
		loaded.Save();
		database.Context.ChangeTracker.Clear();

		var reloaded = new Helpfile(ReadRow(), world.Object);
		CollectionAssert.AreEqual(new[] { "Second", "First revised" }, reloaded.AdditionalTexts.Select(x => x.Item2).ToArray());
		reloaded.DeleteExtraText(0);
		reloaded.Save();
		database.Context.ChangeTracker.Clear();
		var remaining = database.Context.HelpfilesExtraTexts.Single();
		Assert.AreEqual(0, remaining.DisplayOrder);
		Assert.AreEqual("First revised", remaining.Text);
		reloaded.Delete();
		Assert.IsFalse(database.Context.Helpfiles.Any());
		Assert.IsFalse(database.Context.HelpfilesExtraTexts.Any());

		MudSharp.Models.Helpfile ReadRow() => database.Context.Helpfiles.Include(x => x.HelpfilesExtraTexts).Single();
	}

	private static (Mock<ICharacter> Actor, All<IHelpfile> Topics, List<string> Output) Catalogue()
	{
		var world = BuilderWorkflowRegressionTests.World();
		var actor = BuilderWorkflowRegressionTests.Actor(world.Object);
		var manager = new Mock<ICharacterCommandManager>();
		var tree = new Mock<ICharacterCommandTree>();
		tree.SetupGet(x => x.Commands).Returns(manager.Object);
		world.Setup(x => x.RetrieveAppropriateCommandTree(actor.Object)).Returns(tree.Object);
		var topics = new All<IHelpfile>();
		world.SetupGet(x => x.Helpfiles).Returns(topics);
		var output = new List<string>();
		Mock.Get(actor.Object.OutputHandler).Setup(x => x.Send(It.IsAny<string>(), true, false))
			.Callback<string, bool, bool>((text, _, _) => output.Add(text.StripANSIColour())).Returns(true);
		return (actor, topics, output);
	}

	private static IHelpfile Topic(long id, string name, string subcategory, string tagline, bool visible)
	{
		return Mock.Of<IHelpfile>(x => x.Id == id && x.Name == name && x.HelpName == name &&
			x.Category == "Market Services" && x.Subcategory == subcategory && x.TagLine == tagline &&
			x.Keywords == Array.Empty<string>() && x.CanView(It.IsAny<ICharacter>()) == visible &&
			x.DisplayHelpFile(It.IsAny<ICharacter>()) == "confidential-body");
	}

	private static MudSharp.Models.Helpfile NewRow() => new()
	{
		Id = 1, Name = "Market Notes", Category = "Market Services", Subcategory = "Notices", TagLine = "Market information",
		Keywords = "market trading", PublicText = "Public information", LastEditedBy = "builder", LastEditedDate = default
	};
}
