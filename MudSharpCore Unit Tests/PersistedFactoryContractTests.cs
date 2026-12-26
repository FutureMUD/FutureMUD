#nullable enable

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.Work.Projects;

namespace MudSharp_Unit_Tests;

[TestClass]
[DoNotParallelize]
public class PersistedFactoryContractTests
{
	[TestMethod]
	public void LoadProject_UnknownSavedType_RejectsTheDefinition()
	{
		var project = new Project { Type = "unsupported test project" };
		var error = Assert.ThrowsExactly<NotImplementedException>(() =>
			ProjectFactory.LoadProject(project, Mock.Of<IFuturemud>()));
		StringAssert.Contains(error.Message, project.Type);
	}
}
