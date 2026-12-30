#nullable enable

using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Economy.Auctions;
using MudSharp.Framework;
using MudSharp_Unit_Tests.Commands;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
public class AuctionCommandSecurityTests
{
	[TestMethod]
	public void AuctionBuilderSubcommandsRequireAdministratorBeforeGenericBuilderDispatch()
	{
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		var messages = BuilderWorkflowImprovementTests.Capture(actor);
		var auction = typeof(EconomyModule).GetMethod("Auction", BindingFlags.NonPublic | BindingFlags.Static)!;
		foreach (var verb in new[] { "edit", "close", "set", "show", "view", "clone", "list" })
		{
			messages.Clear();
			auction.Invoke(null, [actor.Object, $"auction {verb}"]);
			StringAssert.Contains(messages.Single(), "administrator", verb);
		}

		actor.VerifyGet(x => x.Gameworld, Times.Never);
		actor.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(true);
		messages.Clear();
		auction.Invoke(null, [actor.Object, "auction edit"]);
		StringAssert.Contains(messages.Single(), "Auction House");
	}

	[TestMethod]
	public void AuctionHouseBuildingCommandRejectsNonAdministrators()
	{
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		var messages = BuilderWorkflowImprovementTests.Capture(actor);
		var house = TestObjectFactory.CreateUninitialized<AuctionHouse>();
		var command = new StringStack("name Replacement");

		Assert.IsFalse(house.BuildingCommand(actor.Object, command));
		Assert.AreEqual("name", command.Peek());
		StringAssert.Contains(messages.Single(), "administrator");
	}
}
