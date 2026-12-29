#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Variables;
using MudSharp.RPG.Influences;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InfluenceQueryTests
{
	private static IFunction Compile(IFuturemud world, string name, params IProgVariable[] arguments)
	{
		FutureProgTestBootstrap.EnsureInitialised();
		var types = arguments.Select(x => x.Type).ToArray();
		var values = arguments.Select(value =>
		{
			var function = new Mock<IFunction>();
			function.SetupGet(x => x.ReturnType).Returns(value.Type);
			function.SetupGet(x => x.Result).Returns(value);
			function.Setup(x => x.Execute(It.IsAny<IVariableSpace>())).Returns(StatementResult.Normal);
			return function.Object;
		}).ToList();
		return FutureProg.GetFunctionCompilerInformations().Single(x => x.FunctionName.EqualTo(name) &&
			x.Parameters.SequenceEqual(types, FutureProgVariableComparer.Instance)).CompilerFunction(values, world);
	}

	private static IProgVariable Subject(object item, ProgVariableTypes type) =>
		Mock.Of<IProgVariable>(x => x.Type == type && x.GetObject == item);

	[TestMethod]
	public void RegisteredQueries_ExposeReadingsAndWorkEvidence()
	{
		var service = new Mock<IInfluenceService>(MockBehavior.Strict);
		var world = Mock.Of<IFuturemud>(x => x.Influences == service.Object);
		var actor = Mock.Of<ICharacter>();
		var room = Mock.Of<IRoom>();
		var person = Subject(actor, ProgVariableTypes.Character);
		var site = Subject(room, ProgVariableTypes.Location);
		var scale = new TextVariable("Test");
		service.Setup(x => x.Inspect(actor, "test")).Returns(new InfluenceReading(70, -5, 65, -20, 45, "Sunlit"));
		service.Setup(x => x.Ground(room, "test")).Returns(new InfluenceGround(-70, -50, false, 2, "test"));
		service.Setup(x => x.CheckRole(actor, "test", "witness")).Returns(InfluenceCheck.Pass);
		service.Setup(x => x.HasServed(actor, "test")).Returns(true);
		service.Setup(x => x.HasStudied(actor, "test", 12)).Returns(true);
		var cases = new (string Name, IProgVariable[] Arguments, object Expected)[]
		{
			("hasinfluencescale", [person, scale], true),
			("hasinfluencescale", [site, scale], true),
			("hasinfluenceservice", [person, scale], true),
			("hasinfluencestudy", [person, scale, new NumberVariable(12)], true),
			("hasinfluencestudy", [person, scale, new NumberVariable(12.5m)], false),
			("influencevalue", [person, scale], 45m),
			("influenceband", [person, scale], "Sunlit"),
			("influenceeligible", [person, scale, new TextVariable("Witness")], true),
			("influenceground", [site, scale, new BooleanVariable(false)], -70m),
			("influenceground", [site, scale, new BooleanVariable(true)], -50m)
		};
		foreach (var test in cases)
		{
			var function = Compile(world, test.Name, test.Arguments);
			Assert.AreEqual(StatementResult.Normal, function.Execute(new VariableSpace()), function.ErrorMessage);
			Assert.AreEqual(test.Expected, function.Result.GetObject, test.Name);
			Assert.AreEqual(function.ReturnType, function.Result.Type);
		}
		service.VerifyAll();
	}

	[TestMethod]
	public void AbsentScale_CanBeTestedAndDoesNotMasqueradeAsNeutral()
	{
		var world = Mock.Of<IFuturemud>();
		var person = Subject(Mock.Of<ICharacter>(), ProgVariableTypes.Character);
		var site = Subject(Mock.Of<IRoom>(), ProgVariableTypes.Location);
		var scale = new TextVariable("disabled");
		foreach (var guard in new[]
		{
			Compile(world, "hasinfluencescale", person, scale),
			Compile(world, "hasinfluencescale", site, scale),
			Compile(world, "influenceeligible", person, scale, new TextVariable("witness"))
		})
		{
			Assert.AreEqual(StatementResult.Normal, guard.Execute(new VariableSpace()));
			Assert.AreEqual(false, guard.Result.GetObject);
		}
		foreach (var function in new[]
		{
			Compile(world, "influencevalue", person, scale),
			Compile(world, "influenceband", person, scale),
			Compile(world, "influenceground", site, scale, new BooleanVariable(false))
		})
		{
			Assert.AreEqual(StatementResult.Error, function.Execute(new VariableSpace()));
			StringAssert.Contains(function.ErrorMessage, "hasinfluencescale");
		}
	}
}
