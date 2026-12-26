using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using MudSharp.Construction;

namespace MudSharp_Unit_Tests;

[TestClass]
public class RoomSurfaceLiquidDescriptionTests
{
	[TestMethod]
	public void DescribeSurfaceLiquidRoomLine_LowercaseNounPhrase_SentenceCasesLine()
	{
		const string amount = "small puddle";
		const string liquid = "a mixture of blood and water";
		var line = Room.DescribeSurfaceLiquidRoomLine(amount, liquid);
		Assert.IsTrue(line.StartsWith("A " + amount, StringComparison.Ordinal));
		StringAssert.Contains(line, liquid);
		Assert.IsTrue(line.EndsWith(".", StringComparison.Ordinal));
	}
}
