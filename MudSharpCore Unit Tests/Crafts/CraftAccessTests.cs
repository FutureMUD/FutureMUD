#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.GameItems.Interfaces;
using MudSharp.Work.Crafts;

namespace MudSharp_Unit_Tests.Crafts;

[TestClass]
public class CraftAccessTests
{
	[TestMethod]
	[DataRow(false, "Learn the glaze first.")]
	[DataRow(true, "You cannot use that craft right now.")]
	public void CanResumeCraft_AppliesSameAccessRefusalAsCanDoCraft(bool blankReason, string expectedReason)
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var actor = Mock.Of<ICharacter>(x => x.State == CharacterState.Awake);
		var craft = new Craft(new MudSharp.Models.Craft
		{
			Name = "Test mug",
			Category = "Pottery",
			QualityFormula = "0",
			EditableItem = new MudSharp.Models.EditableItem()
		}, world.Object);
		craft.CanUseProg = Mock.Of<IFutureProg>(x => x.ExecuteBool(actor) == false);
		var reason = new Mock<IFutureProg>();
		reason.Setup(x => x.Execute(actor)).Returns(blankReason ? null! : expectedReason);
		craft.WhyCannotUseProg = reason.Object;

		Assert.AreEqual((false, expectedReason), craft.CanDoCraft(actor, null, true, false));
		Assert.AreEqual((false, expectedReason), craft.CanResumeCraft(actor, Mock.Of<IActiveCraftGameItemComponent>()));
	}
}
