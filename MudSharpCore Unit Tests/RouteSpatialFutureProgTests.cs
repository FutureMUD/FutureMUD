#nullable enable

using System;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Framework;
using MudSharp.FutureProg;


namespace MudSharp_Unit_Tests;

[TestClass]
public class RouteSpatialFutureProgTests
{
	[TestMethod]
	[DataRow("isroutecell(@room)", true)]
	[DataRow("routecelllength(@room)", false)]
	[DataRow("routecelltopologyversion(@room)", false)]
	public void RouteSpatialFunctions_CompileForRoomArguments(string expression, bool booleanResult)
	{
		FutureProgTestBootstrap.EnsureInitialised();
		var resultType = booleanResult ? ProgVariableTypes.Boolean : ProgVariableTypes.Number;
		var prog = new FutureProg(Mock.Of<IFuturemud>(), "RouteProbe", resultType,
			[Tuple.Create(ProgVariableTypes.Location, "room")], $"return {expression}");
		Assert.IsTrue(prog.Compile(), prog.CompileError);
	}
}
