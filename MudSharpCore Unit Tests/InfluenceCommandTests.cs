#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Commands.Trees;
using MudSharp.Framework;
using MudSharp.PerceptionEngine;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InfluenceCommandTests
{
	[TestMethod]
	public void SharedCommands_DispatchForPlayersGuidesNpcsAndStaff_ManagementRequiresAdmin()
	{
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Gameworld).Returns(Mock.Of<IFuturemud>());
		actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
		var output = new Mock<IOutputHandler>();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		var lines = new List<string>();
		output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
			.Callback<string, bool, bool>((message, _, _) => lines.Add(message));

		foreach (var tree in new ActorCommandTree[]
		{
			PlayerCommandTree.Instance, NPCCommandTree.Instance, GuideCommandTree.Instance,
			AdminCommandTree.StandardAdminCommandTree
		})
		{
			lines.Clear();
			Assert.IsTrue(tree.Commands.Execute(actor.Object, "reckoning", actor.Object.State, tree.PermissionLevel, output.Object));
			Assert.IsTrue(lines.Any(x => x.Contains("no distinct sign")), string.Join("\n", lines));
			Assert.IsTrue(tree.Commands.Execute(actor.Object, "rite absent", actor.Object.State, tree.PermissionLevel, output.Object));
			Assert.IsTrue(lines.Any(x => x.Contains("no rites")), string.Join("\n", lines));
			Assert.AreEqual(tree.PermissionLevel >= PermissionLevel.Admin, tree.Commands.TCommands.ContainsKey("influence"));
		}
		Assert.AreEqual(PermissionLevel.Admin,
			AdminCommandTree.StandardAdminCommandTree.Commands.TCommands["influence"].PermissionRequired);
	}
}
