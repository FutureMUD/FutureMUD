#nullable enable

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Framework;
using MudSharp.GameItems;

namespace MudSharp_Unit_Tests;

[TestClass]
public class GameItemComponentTypeVisibilityTests
{
	[TestMethod]
	public void GetTypeHelpInfo_HidesOnlyDisabledTechnologySets()
	{
		var manager = new GameItemComponentManager();

		Assert.IsTrue(manager.TypeHelpInfo.Any(x => x.IsModern));
		Assert.IsTrue(manager.TypeHelpInfo.Any(x => x.IsFuturistic));
		foreach (var (modern, futuristic) in new[] { (false, false), (false, true), (true, false), (true, true) })
		{
			var expected = manager.TypeHelpInfo
				.Where(x => (modern || !x.IsModern) && (futuristic || !x.IsFuturistic))
				.Select(x => x.Name).ToList();
			CollectionAssert.AreEquivalent(expected, manager.GetTypeHelpInfo(modern, futuristic).Select(x => x.Name).ToList());
		}
	}

	[TestMethod]
	public void VisibilityFiltering_DoesNotRemoveBuilderLoadersOrTypeHelp()
	{
		var manager = new GameItemComponentManager();
		var builders = manager.PrimaryTypes.ToList();
		var help = manager.TypeHelpInfo.Select(x => x.Name).ToList();
		Assert.IsNotEmpty(builders);
		Assert.IsTrue(manager.GetTypeHelpInfo(false, false).Count() < help.Count);
		CollectionAssert.AreEquivalent(builders, manager.PrimaryTypes.ToList());
		CollectionAssert.AreEquivalent(help, manager.TypeHelpInfo.Select(x => x.Name).ToList());
	}
}
