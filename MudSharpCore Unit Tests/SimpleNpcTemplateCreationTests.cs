#nullable enable

using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Framework;
using MudSharp.NPC.Templates;
using MudSharp.RPG.Knowledge;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SimpleNpcTemplateCreationTests
{
	[TestMethod]
	public void CreateFromCharacter_SavesChosenNameAndIndependentKnowledgeSelectionOnFirstWrite()
	{
		using var database = new InMemoryDatabaseTestScope();
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var script = Mock.Of<IKnowledge>(x => x.Id == 42);
		world.Setup(x => x.Knowledges.Get(42)).Returns(script);
		var source = new SimpleCharacterTemplate
		{
			SelectedKnowledges = [script], SelectedAttributes = [], SelectedCharacteristics = [],
			SelectedEntityDescriptionPatterns = [], SelectedMerits = [], SelectedRoles = [], SkillValues = []
		};
		var template = new SimpleNPCTemplate(world.Object, Mock.Of<IAccount>(x => x.Id == 1), source, "Reader");
		source.SelectedKnowledges.Clear();
		Assert.AreSame(script, template.SelectedKnowledges.Single());

		var saved = database.Context.NpcTemplates.Single();
		Assert.AreEqual("Reader", saved.Name);
		Assert.AreEqual("42", XElement.Parse(saved.Definition).Element("Knowledges")!.Element("Knowledge")!.Value);
		var restored = new SimpleNPCTemplate(saved, world.Object);
		Assert.AreEqual("Reader", restored.Name);
		Assert.AreSame(script, restored.SelectedKnowledges.Single());
	}
}
