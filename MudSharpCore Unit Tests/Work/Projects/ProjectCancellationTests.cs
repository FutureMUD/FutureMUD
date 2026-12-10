#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.ConcreteTypes;

namespace MudSharp_Unit_Tests.Work.Projects;

[TestClass]
public class ProjectCancellationTests
{
	[TestMethod]
	public void WhyCannotCancelProject_AfterProjectEnds_RejectsEvenAStaffConfirmation()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var definition = new LocalProject(new MudSharp.Models.Project
		{
			Name = "A bridge",
			EditableItem = new MudSharp.Models.EditableItem(),
			Definition = """
			             <Definition>
			               <Tagline>Rebuild the crossing.</Tagline>
			               <AppearInProjectListProg>0</AppearInProjectListProg>
			               <CanInitiateProg>0</CanInitiateProg>
			               <WhyCannotInitiateProg>0</WhyCannotInitiateProg>
			             </Definition>
			             """
		}, world.Object);
		var actor = Mock.Of<ICharacter>(x => x.PermissionLevel == PermissionLevel.Admin);
		var project = Mock.Of<IActiveProject>(x => x.ProjectDefinition == definition);

		Assert.AreEqual("That project has already ended.", definition.WhyCannotCancelProject(actor, project));
	}
}
