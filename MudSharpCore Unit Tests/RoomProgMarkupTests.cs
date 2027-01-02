#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Construction.Autobuilder.Rooms;
using MudSharp.Economy.Civil;
using MudSharp.Editor;
using MudSharp.Framework;
using MudSharp.Framework.Diagnostics;
using MudSharp.Framework.Revision;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using MudSharp.Planes;
using MudSharp.Testing.EnvironmentalMagic;

namespace MudSharp_Unit_Tests;

[TestClass]
public class RoomProgMarkupTests
{
	private delegate bool Execute(out object result, object[] args);

	internal static void SetUpReader(ICharacter reader, IFuturemud world)
	{
		var plane = Mock.Of<IPlane>(x => x.Id == 1);
		Mock.Get(world).SetupGet(x => x.Planes).Returns(new All<IPlane> { plane });
		Mock.Get(world).SetupGet(x => x.DefaultPlane).Returns(plane);
		var body = new Mock<IBody>();
		body.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
		Mock.Get(reader).SetupGet(x => x.Body).Returns(body.Object);
		Mock.Get(reader).SetupGet(x => x.Gameworld).Returns(world);
	}

	private static Mock<IFutureProg> Add(EnvironmentalMagicTestWorld world, string name, ProgVariableTypes type,
		bool withReader, Func<object[], object?> evaluate, bool success = true)
	{
		var prog = new Mock<IFutureProg>();
		var id = world.Progs.Count + 1L;
		prog.SetupGet(x => x.Id).Returns(id);
		prog.SetupProperty(x => x.FunctionName, name);
		prog.SetupProperty(x => x.ReturnType, type);
		prog.SetupProperty(x => x.Public, true);
		prog.SetupGet(x => x.Parameters).Returns(withReader
			? [ProgVariableTypes.Location, ProgVariableTypes.Character] : [ProgVariableTypes.Location]);
		prog.Setup(x => x.ExecuteWithStatus(out It.Ref<object>.IsAny, It.IsAny<object[]>()))
			.Returns(new Execute((out object result, object[] args) =>
			{
				result = evaluate(args)!;
				return success;
			}));
		world.Progs.Add(prog.Object);
		return prog;
	}

	internal static FutureProg Compile(EnvironmentalMagicTestWorld world, string name, ProgVariableTypes type,
		string source, bool withReader = false)
	{
		FutureProgTestBootstrap.EnsureInitialised();
		var parameters = new List<Tuple<ProgVariableTypes, string>> { Tuple.Create(ProgVariableTypes.Location, "place") };
		if (withReader) parameters.Add(Tuple.Create(ProgVariableTypes.Character, "reader"));
		var prog = new FutureProg(world.World.Object, name, type, parameters, source)
			{ Id = world.Progs.Count + 1L, Public = true };
		world.Progs.Add(prog);
		Assert.IsTrue(prog.Compile(), prog.CompileError);
		return prog;
	}

	private static void Calls(Mock<IFutureProg> prog, int expected)
	{
		prog.Verify(x => x.ExecuteWithStatus(out It.Ref<object>.IsAny, It.IsAny<object[]>()), Times.Exactly(expected));
		prog.Verify(x => x.Execute(It.IsAny<object[]>()), Times.Never);
	}

	[TestMethod]
	[DataRow(false, false)]
	[DataRow(false, true)]
	[DataRow(true, false)]
	[DataRow(true, true)]
	public void Render_AllBranchPairs_UseOnlyTheSelectedResultAndOrderedArguments(bool withReader, bool passes)
	{
		using var world = new EnvironmentalMagicTestWorld(2);
		var room = world.Rooms.At(1);
		var reader = world.Builder;
		Mock.Get(reader).SetupGet(x => x.Location).Returns(world.Rooms.At(0));
		var observed = new List<object[]>();
		var condition = Add(world, "Gate", ProgVariableTypes.Boolean, withReader, args => { observed.Add(args); return passes; });
		var yes = Add(world, "Yes", ProgVariableTypes.Text, withReader, args =>
		{
			observed.Add(args);
			return passes ? " Y!" : throw new InvalidOperationException();
		});
		var no = Add(world, "No", ProgVariableTypes.Text, withReader, args =>
		{
			observed.Add(args);
			return !passes ? " N." : throw new InvalidOperationException();
		});
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		overlay.RoomDescription = "StonePROG{ gATE }{ y!}{ n.}prog{Gate}{@ YES }{ n.}" +
		                          "prog{Gate}{ y!}{@no}prog{Gate}{@yes}{@NO} End.";
		Assert.AreEqual(passes ? "Stone y! Y! y! Y! End." : "Stone n. n. N. N. End.",
			room.ProcessedFullDescription(reader, PerceiveIgnoreFlags.None, overlay));
		Calls(condition, 4);
		Calls(yes, passes ? 2 : 0);
		Calls(no, passes ? 0 : 2);
		foreach (var args in observed)
			CollectionAssert.AreEqual(withReader ? new object[] { room, reader } : [room], args);
		Assert.AreEqual(0, world.Messages.Count);
	}

	[TestMethod]
	public void Render_AdjacentOptionalAndEscapedBranches_PreservesProseAndEmptyText()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		Add(world, "T", ProgVariableTypes.Boolean, false, _ => true);
		Add(world, "F", ProgVariableTypes.Boolean, false, _ => false);
		Add(world, "Blank", ProgVariableTypes.Text, false, _ => "");
		overlay.RoomName = "Bankprog{T}{@@shop}prog{F}{@Missing}prog{T}{@Blank}{wrong}prog{F}{unused}{}.";
		overlay.RoomDescription = "prog{T}{ @shop\nnear a@b,  }prog{F}{}{@@north}prog{T}{}{wrong} @shop.";
		Assert.AreEqual("Bank@shop.", room.PublicLandmarkDescription(true));
		Assert.AreEqual(" @shop\nnear a@b,  @north An Empty Shop.", room.PublicLandmarkDescription(false));
		Assert.AreEqual(0, world.Messages.Count);
	}

	[TestMethod]
	[DataRow("null")]
	[DataRow("throw")]
	[DataRow("unsuccessful")]
	[DataRow("wrong value")]
	[DataRow("uncompiled")]
	public void Render_BadResults_FallBackForConditionsAndMarkOnlySelectedText(string failure)
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		object? Value(object success) => failure switch
		{
			"throw" => throw new InvalidOperationException("private detail"),
			"null" => null,
			"wrong value" => 1,
			_ => success
		};
		var test = Add(world, "Test", ProgVariableTypes.Boolean, false, _ => Value(true), failure != "unsuccessful");
		var bad = Add(world, "Bad", ProgVariableTypes.Text, false, _ => Value("stale"), failure != "unsuccessful");
		var good = Add(world, "Good", ProgVariableTypes.Text, false, _ => "fallback");
		if (failure == "uncompiled")
		{
			test.SetupGet(x => x.CompileError).Returns("private detail");
			bad.SetupGet(x => x.CompileError).Returns("private detail");
		}

		overlay.RoomName = "Oldprog{Test}{@Bad}{@Good}prog{Test}{wrong}prog{Test}{wrong}{@Bad}!";
		for (var i = 0; i < 2; i++)
			Assert.AreEqual("Oldfallback**Invalid Text**!", room.PublicLandmarkDescription(true));
		Calls(test, failure == "uncompiled" ? 0 : 6);
		Calls(bad, failure == "uncompiled" ? 0 : 2);
		Calls(good, 2);
		Assert.AreEqual(2, world.Messages.Count);
		overlay.RoomDescription = overlay.RoomName;
		Assert.AreEqual("Oldfallback**Invalid Text**!", room.PublicLandmarkDescription(false));
		Assert.AreEqual(4, world.Messages.Count);
		Assert.IsTrue(world.Messages.All(x => x.Contains("Room #1") && !x.Contains("private detail")));
	}

	[TestMethod]
	public void Resolution_RequiresExactScalarTypesAndRejectsAmbiguityAndAbbreviations()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		var any = Add(world, "Any", ProgVariableTypes.Boolean, false, _ => true);
		any.SetupGet(x => x.AcceptsAnyParameters).Returns(true);
		var reversed = Add(world, "Reversed", ProgVariableTypes.Boolean, true, _ => true);
		reversed.SetupGet(x => x.Parameters).Returns([ProgVariableTypes.Character, ProgVariableTypes.Location]);
		var collection = Add(world, "List", ProgVariableTypes.Collection | ProgVariableTypes.Boolean, false, _ => true);
		var numeric = Add(world, "Numeric", ProgVariableTypes.Number, false, _ => true);
		var wrongText = Add(world, "Wrong", ProgVariableTypes.Text | ProgVariableTypes.Collection, false, _ => "bad");
		var one = Add(world, "Gate", ProgVariableTypes.Boolean, false, _ => true);
		var two = Add(world, "GATE", ProgVariableTypes.Boolean, true, _ => true);
		var fallback = Add(world, "Fallback", ProgVariableTypes.Text, true, _ => "ok");
		overlay.RoomName = "prog{Any}{!}{a}prog{Reversed}{!}{b}prog{List}{!}{c}prog{Numeric}{!}{d}" +
		                   "prog{Ga}{!}{e}prog{Gate}{!}{@Fallback}prog{Gone}{!}{@Fallback}";
		Assert.AreEqual("abcdeokok", room.PublicLandmarkDescription(true));
		foreach (var invalid in new[] { any, reversed, collection, numeric, one, two }) Calls(invalid, 0);
		Calls(fallback, 2);

		Add(world, "Fallback", ProgVariableTypes.Text, false, _ => "one");
		overlay.RoomName = "prog{Gone}{!}{@Fallback}";
		Assert.AreEqual("**Invalid Text**", room.PublicLandmarkDescription(true));
		world.Progs.Remove(two.Object.Id);
		overlay.RoomName = "prog{Gate}{@Fallback}prog{Gate}{@Wrong}prog{Gate}{@Missing}";
		Assert.AreEqual("one**Invalid Text****Invalid Text**", room.PublicLandmarkDescription(true));
		Calls(wrongText, 0);
	}

	[TestMethod]
	public void Overlay_RecompileRenameBreakAndRepair_NeverUseStaleSourceOrResults()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		var condition = Compile(world, "Custom", ProgVariableTypes.Boolean, "return true");
		var text = Compile(world, "Title", ProgVariableTypes.Text, "return \" (Heron's Ford)\"");
		overlay.RoomName = "The Old Crossingprog{Custom}{@Title}{ (unknown)}";
		Assert.AreEqual("The Old Crossing (Heron's Ford)", room.PublicLandmarkDescription(true));
		text.FunctionText = "return \" (New Ford)\"";
		Assert.AreEqual("The Old Crossing**Invalid Text**", room.PublicLandmarkDescription(true));
		Assert.IsTrue(text.Compile());
		Assert.AreEqual("The Old Crossing (New Ford)", room.PublicLandmarkDescription(true));
		text.FunctionName = "Renamed";
		Assert.AreEqual("The Old Crossing**Invalid Text**", room.PublicLandmarkDescription(true));
		text.FunctionName = "title";
		condition.FunctionText = "return not a valid expression";
		Assert.IsFalse(condition.Compile());
		Assert.AreEqual("The Old Crossing (unknown)", room.PublicLandmarkDescription(true));
		condition.FunctionText = "return true";
		Assert.IsTrue(condition.Compile());
		Assert.AreEqual("The Old Crossing (New Ford)", room.PublicLandmarkDescription(true));
		text.NamedParameters.Add(Tuple.Create(ProgVariableTypes.Character, "reader"));
		Assert.IsTrue(text.Compile());
		Assert.AreEqual("The Old Crossing**Invalid Text**", room.PublicLandmarkDescription(true));
		Assert.AreEqual("The Old Crossingprog{Custom}{@Title}{ (unknown)}", room.Name);
	}

	[TestMethod]
	public void Display_NestedStaticQueriesAlternateReadersAndPublicWithoutPublishingValues()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var first = world.Builder;
		Mock.Get(first).SetupGet(x => x.Id).Returns(17);
		Mock.Get(first).SetupGet(x => x.Type).Returns(ProgVariableTypes.Character);
		Mock.Get(first).SetupGet(x => x.GetObject).Returns(first);
		Mock.Get(first).Setup(x => x.GetProperty("id")).Returns(new MudSharp.FutureProg.Variables.NumberVariable(17));
		var second = Mock.Of<ICharacter>(x => x.Id == 18 && x.Type == ProgVariableTypes.Character);
		SetUpReader(first, world.World.Object);
		SetUpReader(second, world.World.Object);
		Mock.Get(second).SetupGet(x => x.GetObject).Returns(second);
		Mock.Get(second).Setup(x => x.GetProperty("id")).Returns(new MudSharp.FutureProg.Variables.NumberVariable(18));
		var helper = Compile(world, "Reads", ProgVariableTypes.Boolean,
			"if (isnull(@reader))\nreturn false\nend if\nreturn @reader.id == 17", true);
		var predicate = Compile(world, "CanReadSeal", ProgVariableTypes.Boolean, "return @Reads(@place, @reader)", true);
		helper.StaticType = predicate.StaticType = FutureProgStaticType.FullyStatic;
		var inscription = Compile(world, "SealInscription", ProgVariableTypes.Text, "return \"Read me.\"", true);
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		overlay.RoomName = "prog{CanReadSeal}{@SealInscription}{Worn seal}";
		string Title(ICharacter reader) => room.HowSeen(reader, colour: false, flags: PerceiveIgnoreFlags.IgnoreCanSee);
		Assert.AreEqual("Read me.", Title(first));
		Assert.AreEqual("Worn seal", Title(second));
		Assert.AreEqual("Worn seal", room.PublicLandmarkDescription(true));
		Assert.AreEqual("Read me.", Title(first));
		Assert.IsFalse(helper.ExecuteBool(room, second));
		Assert.IsFalse(helper.ExecuteBool(room, first));
		Assert.AreEqual("Read me.", Title(first));
		inscription.FunctionText = "return null(\"text\")";
		Assert.IsTrue(inscription.Compile());
		Assert.AreEqual("**Invalid Text**", Title(first));
	}

	[TestMethod]
	public void MunicipalDutyDirections_RenderEachDestinationForThePersonReceivingTheInstructions()
	{
		using var world = new EnvironmentalMagicTestWorld(2);
		var desk = world.Rooms.At(0);
		var receiver = world.Rooms.At(1);
		var clerk = Mock.Of<ICharacter>(x => x.Location == desk);
		var office = new Municipality { Stations = { ["messenger"] = receiver.Id } };
		var reader = world.Builder;
		var other = Mock.Of<ICharacter>();
		SetUpReader(reader, world.World.Object);
		SetUpReader(other, world.World.Object);
		Add(world, "KnowsDesk", ProgVariableTypes.Boolean, true,
			args => ReferenceEquals(args[0], desk) && ReferenceEquals(args[1], reader));
		Add(world, "KnowsReceiver", ProgVariableTypes.Boolean, true,
			args => ReferenceEquals(args[0], receiver) && ReferenceEquals(args[1], reader));
		((IEditableRoomOverlay)desk.CurrentOverlay).RoomName = "prog{KnowsDesk}{Chancery}{Public Desk}";
		((IEditableRoomOverlay)receiver.CurrentOverlay).RoomName = "prog{KnowsReceiver}{East Registry}{Post Office}";

		Assert.AreEqual("That paper is on roll. Check at Chancery for the next step.",
			MunicipalService.DutyNextStep(reader, clerk, "On roll"));
		Assert.AreEqual("That paper is on roll. Check at Public Desk for the next step.",
			MunicipalService.DutyNextStep(other, clerk, "On roll"));
		Assert.AreEqual("Take the duplicate to East Registry within ten running minutes. Use municipal duty serve 42 there.",
			MunicipalService.DutyDeliveryInstructions(reader, office, "messenger", 42));
		Assert.AreEqual("Take the duplicate to Post Office within ten running minutes. Use municipal duty serve 42 there.",
			MunicipalService.DutyDeliveryInstructions(other, office, "messenger", 42));

		((IEditableRoomOverlay)receiver.CurrentOverlay).RoomName = "prog{KnowsReceiver}{East Registry}";
		const string fallback = "Take the duplicate to the receiving counter within ten running minutes. Use municipal duty serve 42 there.";
		Assert.AreEqual(fallback, MunicipalService.DutyDeliveryInstructions(other, office, "messenger", 42));
		Assert.AreEqual(fallback, MunicipalService.DutyDeliveryInstructions(reader, office, "absent", 42));
		Assert.AreEqual("That paper is filed. Check at the staffed counter for the next step.",
			MunicipalService.DutyNextStep(reader, null, "Filed"));
	}

	[TestMethod]
	public void HowSeen_AppliesVisibilityAndDecorationsOnceWithoutInterpretingTheResult()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var reader = world.Builder;
		SetUpReader(reader, world.World.Object);
		Mock.Get(reader).SetupGet(x => x.RoomLayer).Returns(RoomLayer.Underwater);
		world.World.Setup(x => x.GetStaticString("RoomNameUnderwater")).Returns("#3Below#0 {0}");
		Mock.Get(world.World.Object.DefaultPlane).SetupGet(x => x.RoomNameFormat).Returns("#2Echo#0 {0} / {0}");
		var check = Add(world, "Gate", ProgVariableTypes.Boolean, false, _ => true);
		var text = Add(world, "Title", ProgVariableTypes.Text, false, _ => "#1@shop#0");
		((IEditableRoomOverlay)room.CurrentOverlay).RoomName = "prog{Gate}{@Title}";
		const PerceiveIgnoreFlags bare = PerceiveIgnoreFlags.IgnoreLayers | PerceiveIgnoreFlags.IgnorePlanes;
		Assert.AreEqual("Somewhere", room.HowSeen(reader, flags: bare).RawText());
		Calls(check, 0);
		Calls(text, 0);
		Assert.AreEqual("Echo Below #1@shop#0 / Below #1@shop#0",
			room.HowSeen(reader, flags: PerceiveIgnoreFlags.IgnoreCanSee).RawText());
		Calls(check, 1);
		Calls(text, 1);
		Assert.AreEqual("#1@shop#0", room.HowSeen(reader, flags: bare | PerceiveIgnoreFlags.IgnoreCanSee).RawText());
	}

	[TestMethod]
	public void Render_RecursiveTextAndCondition_StopAndUnwindIncludingIndirectCycles()
	{
		using var world = new EnvironmentalMagicTestWorld(2);
		var first = world.Rooms.At(0);
		var second = world.Rooms.At(1);
		var overlay = (IEditableRoomOverlay)first.CurrentOverlay;
		Add(world, "Gate", ProgVariableTypes.Boolean, false, _ => true);
		var read = Add(world, "Read", ProgVariableTypes.Text, false, _ => "prefix" + second.PublicLandmarkDescription(true));
		Add(world, "Other", ProgVariableTypes.Text, false, _ => first.PublicLandmarkDescription(true));
		Add(world, "Self", ProgVariableTypes.Boolean, false, _ => first.PublicLandmarkDescription(true) != "");
		overlay.RoomName = "Survives prog{Gate}{@Read} after";
		((IEditableRoomOverlay)second.CurrentOverlay).RoomName = "prog{Gate}{@Other}";
		Assert.AreEqual("Survives **Invalid Text** after", first.PublicLandmarkDescription(true));
		Calls(read, 1);
		overlay.RoomName = "prog{Self}{wrong}{right}";
		Assert.AreEqual("right", first.PublicLandmarkDescription(true));
		overlay.RoomName = "prog{Gate}{ok}";
		Assert.AreEqual("ok", first.PublicLandmarkDescription(true));
	}

	[TestMethod]
	public void Limits_RejectExcessWorkAndPreserveAdjacentProseWithoutExposingBranches()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		var check = Add(world, "Gate", ProgVariableTypes.Boolean, false, _ => true);
		Add(world, "TooLong", ProgVariableTypes.Text, false, _ => new string('a', 8193));
		overlay.RoomDescription = "Before prog{Gate}{@TooLong} after.";
		Assert.AreEqual("Before **Invalid Text** after.", room.PublicLandmarkDescription(false));
		overlay.RoomName = "Before " + string.Concat(Enumerable.Repeat("prog{Gate}{x}", 32)) +
		                   "prog{Gate}{secret}{unseen} after.";
		Assert.IsNotNull(RoomProgMarkup.ValidationError(world.Builder, overlay.RoomName, "name"));
		Assert.AreEqual($"Before {new string('x', 32)} after.", room.PublicLandmarkDescription(true));
		Calls(check, 33);
	}

	[TestMethod]
	public void Display_ErrorInsideGuardedHowSeen_SelectsFalseTextAndPreservesOuterCaller()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var reader = world.Builder;
		SetUpReader(reader, world.World.Object);
		Mock.Get(reader).SetupGet(x => x.Type).Returns(ProgVariableTypes.Character);
		Mock.Get(reader).SetupGet(x => x.GetObject).Returns(reader);
		Mock.Get(reader).Setup(x => x.CanSee(room, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		var failed = Add(world, "Broken", ProgVariableTypes.Boolean, true, _ => true, success: false);
		Compile(world, "Fallback", ProgVariableTypes.Text, "return \"safe\"", true);
		var outer = Compile(world, "Describe", ProgVariableTypes.Text,
			"return howseensdesc(@place, @reader, false, false)", true);
		((IEditableRoomOverlay)room.CurrentOverlay).RoomName = "Before prog{Broken}{wrong}{@Fallback} after.";
		var outcome = WorldProgCallback.RunGuarded(world.World.Object, RuntimeProgCallback.General, outer,
			out var result, [room, reader], world.Clock);
		Assert.AreEqual(ProgRunOutcome.Completed, outcome);
		Assert.AreEqual("Before safe after.", result);
		Calls(failed, 1);

		Compile(world, "AskAgain", ProgVariableTypes.Text, "return howseensdesc(@place, @reader, false, false)", true);
		Compile(world, "Ready", ProgVariableTypes.Boolean, "return true", true);
		((IEditableRoomOverlay)room.CurrentOverlay).RoomName = "Before prog{Ready}{@AskAgain} after.";
		Assert.AreEqual("Before **Invalid Text** after.", room.HowSeen(reader, colour: false));

		// Containing a failed condition must not grant another callback budget.
		Add(world, "Slow", ProgVariableTypes.Boolean, false, _ =>
		{
			world.Clock.Advance(TimeSpan.FromSeconds(1));
			return true;
		});
		((IEditableRoomOverlay)room.CurrentOverlay).RoomName = "prog{Slow}{wrong}{fallback}";
		Assert.AreEqual(ProgRunOutcome.TimeLimit, WorldProgCallback.RunGuarded(world.World.Object,
			RuntimeProgCallback.General, outer, out _, [room, reader], world.Clock));
	}

	[TestMethod]
	public void Display_RejectsMutationsIncludingChangedHelpersAndHonoursInspection()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		var register = world.World.Object.VariableRegister;
		Mock.Get(register).Setup(x => x.GetType(ProgVariableTypes.Location, "seen")).Returns(ProgVariableTypes.Boolean);
		var helper = Compile(world, "Fact", ProgVariableTypes.Boolean, "return @place.id > 0");
		Compile(world, "Allowed", ProgVariableTypes.Boolean, "return @Fact(@place)");
		overlay.RoomName = "prog{Allowed}{charted}{unknown}";
		Assert.IsFalse(FutureProgInspection.TryRead(() => room.PublicLandmarkDescription(true), out _, out var id));
		Assert.AreEqual(2L, id);
		Assert.AreEqual("charted", room.PublicLandmarkDescription(true));
		helper.FunctionName = "AnotherFact";
		Assert.AreEqual("unknown", room.PublicLandmarkDescription(true));
		helper.FunctionName = "Fact";
		world.Progs.Remove(helper.Id);
		Assert.AreEqual("unknown", room.PublicLandmarkDescription(true));
		world.Progs.Add(helper);
		Assert.AreEqual("charted", room.PublicLandmarkDescription(true));
		helper.FunctionText = "setregister @place \"seen\" true\nreturn true";
		Assert.IsTrue(helper.Compile(), helper.CompileError);
		Assert.AreEqual("unknown", room.PublicLandmarkDescription(true));
		Assert.IsNotNull(RoomProgMarkup.ValidationError(world.Builder, overlay.RoomName, "name"));
		Assert.IsNotNull(RoomProgMarkup.ValidationError(world.Builder, "prog{Fact}{yes}", "name"));
		Assert.IsFalse(Mock.Get(register).Invocations.Any(inv => inv.Method.Name == "SetValue"));

		var mutating = Compile(world, "Rename", ProgVariableTypes.Boolean,
			"return nameroom(@place, @place.overlay, \"changed\")");
		StringAssert.Contains(mutating.DisplayError!, "nameroom");
		var assignment = Compile(world, "WriteIndex", ProgVariableTypes.Text,
			"var words = splittext(\"first second\", \" \")\nreturn @words[0] = \"changed\"");
		StringAssert.Contains(assignment.DisplayError!, "index assignments");
		Assert.AreEqual("prog{Allowed}{charted}{unknown}", room.Name);
	}

	[TestMethod]
	public void DynamicRoomWriters_CannotTurnAnArgumentIntoExecutableMarkup()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var package = room.CurrentOverlay.Package;
		Mock.Get(package).SetupGet(x => x.Status).Returns(RevisionStatus.UnderDesign);
		Mock.Get(package).SetupGet(x => x.GetObject).Returns(package);
		foreach (var name in new[] { "nameroom", "namecell", "describeroom", "describecell" })
		{
			var writer = Compile(world, "Write" + name, ProgVariableTypes.Boolean,
				$"return {name}(@place, @place.overlay, \"ordinary text\")");
			Assert.IsTrue(writer.ExecuteBool(room), name);
			writer.FunctionText = $"return {name}(@place, @place.overlay, \"oldPROG{{Fact}}{{called}}\")";
			Assert.IsTrue(writer.Compile(), writer.CompileError);
			Assert.IsFalse(writer.ExecuteBool(room), name);
			Assert.AreEqual("ordinary text", name.StartsWith("name")
				? room.CurrentOverlay.RoomName : room.CurrentOverlay.RoomDescription);
		}
	}

	[TestMethod]
	public void Templates_ValidateBeforeWritingAndSubstituteOnlyOutsideAuthoredGroups()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var check = Add(world, "Known", ProgVariableTypes.Boolean, false, _ => true);
		var hidden = Add(world, "Secret", ProgVariableTypes.Text, false, _ => "denied");
		hidden.Object.Public = false;
		var template = new AutobuilderRoomByTerrain(new MudSharp.Models.AutobuilderRoomTemplate
		{
			Id = 7,
			Name = "Crossing",
			Definition = "<Template><Default><Terrain><DefaultTerrain>1</DefaultTerrain></Terrain></Default><Terrains/></Template>"
		}, world.World.Object);
		Assert.IsTrue(template.BuildingCommand(world.Builder, new StringStack("roomname old $terrain prog{Known}{a $terrain}")));
		Assert.IsFalse(template.BuildingCommand(world.Builder, new StringStack("roomname prog{Known}{ok}{@Secret}")));
		Assert.AreEqual("Old Test Terrain 1 prog{Known}{a $terrain}", template.ResolvePresentation().RoomName);

		var element = new AutobuilderRandomDescriptionElement(world.World.Object);
		Assert.IsTrue(element.BuildingCommand(world.Builder, new StringStack("name {0} of {1}prog{Known}{1}{no}")));
		Assert.IsFalse(element.BuildingCommand(world.Builder, new StringStack("name prog{Known}{@Secret}")));
		Assert.IsTrue(element.BuildingCommand(world.Builder, new StringStack("text prog{Known}{a name.}{a road.}")));
		Assert.IsFalse(element.BuildingCommand(world.Builder, new StringStack("text prog{Known}{name}{@Secret}")));
		var reloaded = new AutobuilderRandomDescriptionElement(element.SaveToXml(), world.World.Object);
		const string source = "old fordprog{Known}{ in use}";
		Assert.AreEqual("Old Fordprog{Known}{ in use} Of Mudprog{Known}{1}{no}",
			AutobuilderRoomRandomDescription.FormatRoomName(reloaded.RoomNameText, source, "mud"));
		Assert.AreEqual("Old Fordprog{Known}{ in use}", AutobuilderRoomRandomDescription.FormatRoomName(null, source, "mud"));
		Assert.AreEqual("prog{Known}{a name.}{a road.}", reloaded.Text);
		Calls(check, 0);
		Calls(hidden, 0);
	}

	[TestMethod]
	public void Editor_BothBranchesAndAccessCheckedBeforeWritingTitleOrDescription()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = (Room)world.Rooms.First();
		var actor = Mock.Get(world.Builder);
		var package = Mock.Of<IRoomOverlayPackage>(x => x.Status == RevisionStatus.UnderDesign);
		var draft = new Mock<IEditableRoomOverlay>();
		draft.SetupGet(x => x.Package).Returns(package);
		draft.SetupProperty(x => x.RoomName, "draft");
		draft.SetupProperty(x => x.RoomDescription, "prior");
		room.AddOverlay(draft.Object);
		actor.SetupGet(x => x.Location).Returns(room);
		actor.SetupGet(x => x.CurrentOverlayPackage).Returns(package);
		actor.SetupGet(x => x.InnerLineFormatLength).Returns(100);
		var check = Add(world, "canRead", ProgVariableTypes.Boolean, true, _ => true);
		var valid = Add(world, "inscription", ProgVariableTypes.Text, true, _ => "seal");
		var other = Add(world, "Private", ProgVariableTypes.Text, true, _ => "secret");
		other.Object.Public = false;
		Add(world, "Wrong", ProgVariableTypes.Text, false, _ => "wrong");
		var command = RoomBuilderModule.Instance.Commands.TCommands["room"];
		void Run(string text) => Assert.IsTrue(command.Execute(world.Builder, text, permissionLevel: PermissionLevel.Admin));
		Run("room set name the old crossingprog{canRead}{a lower CASE seal}{@inscription} here");
		const string expected = "The Old Crossingprog{canRead}{a lower CASE seal}{@inscription} Here";
		Assert.AreEqual(expected, draft.Object.RoomName);
		Run("room set name prog{canRead}{@inscription}{@Wrong}");
		Assert.AreEqual(expected, draft.Object.RoomName);
		Mock.Get(world.Builder.OutputHandler).Verify(x => x.Send(It.Is<string>(s =>
			s.Contains("room name") && s.Contains("@Wrong") && s.Contains("Text (Location, Character)")), true, false));
		Assert.IsNotNull(RoomProgMarkup.ValidationError(world.Builder, "prog{canRead}{@Private}", "name"));
		actor.Setup(x => x.IsAdministrator(PermissionLevel.JuniorAdmin)).Returns(true);
		Assert.IsNull(RoomProgMarkup.ValidationError(world.Builder, "prog{canRead}{@Private}", "name"));
		var editor = new Mock<IOutputHandler>();
		Action<string>? submit = null;
		actor.Setup(x => x.EditorMode(It.IsAny<Action<string, IOutputHandler, object[]>>(), It.IsAny<Action<IOutputHandler, object[]>>(),
				It.IsAny<double>(), It.IsAny<string>(), It.IsAny<EditorOptions>(), It.IsAny<object[]>()))
			.Callback<Action<string, IOutputHandler, object[]>, Action<IOutputHandler, object[]>, double, string, EditorOptions, object[]>(
				(post, _, _, _, _, args) => submit = text => post(text, editor.Object, args));
		Run("room set desc");
		Assert.IsNotNull(submit);
		submit("prog{canRead}{yes}{@Missing}");
		Assert.AreEqual("prior", draft.Object.RoomDescription);
		editor.Verify(x => x.Send(It.Is<string>(s =>
			s.Contains("room description") && s.Contains("@Missing") && s.Contains("Text (Location, Character)")), true, false));
		const string description = "First.\nprog{canRead}{@inscription}{a seal}";
		submit(description);
		Assert.AreEqual(description, draft.Object.RoomDescription);
		actor.SetupGet(x => x.CurrentOverlayPackage).Returns(room.CurrentOverlay.Package);
		submit("Moved while editing.");
		Assert.AreEqual(description, draft.Object.RoomDescription);
		Assert.AreNotEqual("Moved while editing.", room.CurrentOverlay.RoomDescription);
		Assert.AreEqual("Test Cell 1", room.Name);
		Calls(check, 0);
		Calls(valid, 0);
		Calls(other, 0);
	}

	[TestMethod]
	public void MalformedSource_DiagnosedWithoutExecutingPartialOrNestedReferences()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var gate = Add(world, "Gate", ProgVariableTypes.Boolean, false, _ => true);
		foreach (var bad in new[] { "prog{Gate", "prog{Gate}", "prog{Gate}{ok}{open", "prog{Gate}{x}}",
			         "prog{Gate}{one}{two}{three}", "prog{Gate}{prog{Gate}{x}}", "check{Lore,3}{prog{Gate}{x}}{no}" })
		{
			var source = "Before " + bad + " after.";
			Assert.IsNotNull(RoomProgMarkup.ValidationError(world.Builder, source, "description"), bad);
			((IEditableRoomOverlay)room.CurrentOverlay).RoomDescription = source;
			StringAssert.EndsWith(room.PublicLandmarkDescription(false), " after.");
			Assert.AreEqual(source, room.CurrentOverlay.RoomDescription);
		}

		Calls(gate, 0);
	}
}
