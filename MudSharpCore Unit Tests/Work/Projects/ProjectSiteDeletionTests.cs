#nullable enable

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Construction;
using MudSharp.Testing.EnvironmentalMagic;
using MudSharp.Work.Projects;

namespace MudSharp_Unit_Tests.Work.Projects;

[TestClass]
public class ProjectSiteDeletionTests
{
	[TestMethod]
	public void ProposeDelete_ProjectStartedAfterEarlierCheck_RefusesUntilProjectLeavesSite()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = (Room)world.Rooms.First();
		Assert.IsTrue(room.ProposeDelete().Truth);

		var project = Mock.Of<ILocalProject>();
		room.AddProject(project);
		var result = room.ProposeDelete();
		Assert.IsFalse(result.Truth);
		StringAssert.Contains(result.Errors.Single(), "active local project");

		room.RemoveProject(project);
		Assert.IsTrue(room.ProposeDelete().Truth);
	}
}
