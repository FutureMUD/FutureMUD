#nullable enable

using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy.Burial;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Models;

namespace MudSharp.Work.Crafts.Inputs;

/// <summary>Targets an existing fixed grave without consuming it.</summary>
public class GraveInput : BaseInput
{
	public bool RequiredOpen { get; private set; } = true;
	public override string InputType => "Grave";
	public override string Name => RequiredOpen ? "an open grave" : "a covered grave";

	protected GraveInput(CraftInput input, ICraft craft, IFuturemud world) : base(input, craft, world)
	{
		RequiredOpen = (bool?)XElement.Parse(input.Definition).Element("Open") ?? true;
	}

	protected GraveInput(ICraft craft, IFuturemud world) : base(craft, world) { }

	public static void RegisterCraftInput()
	{
		CraftInputFactory.RegisterCraftInputType("Grave", (input, craft, world) => new GraveInput(input, craft, world));
		CraftInputFactory.RegisterCraftInputTypeForBuilders("grave", (craft, world) => new GraveInput(craft, world));
	}

	protected override string SaveDefinition() => new XElement("Definition", new XElement("Open", RequiredOpen)).ToString();
	public override bool IsValid() => true;
	public override string WhyNotValid() => string.Empty;
	public override string HowSeen(IPerceiver voyeur) => Name;
	public override double ScoreInputDesirability(IPerceivable item) => 0.0;
	public override IEnumerable<IPerceivable> ScoutInput(ICharacter actor) =>
		actor.Location.LayerGameItems(actor.RoomLayer).Where(x => BurialService.Reachable(actor, x) && IsInput(x) &&
			BurialService.CanUseGround(actor, BurialService.Ground(actor, actor.Location))).Cast<IPerceivable>();

	public override bool IsInput(IPerceivable item) =>
		item is IGameItem grave && grave.GetItemType<GraveGameItemComponent>() is { } component &&
		component.Number > 0 && component.IsOpen == RequiredOpen && BurialService.Available(Gameworld, grave.Id) &&
		BurialService.Plots(Gameworld).Any(x => x.ItemId == grave.Id && x.RoomId == component.RoomId);

	public override void UseInput(IPerceivable item, ICraftInputData data) { }

	public override ICraftInputData ReserveInput(IPerceivable input)
	{
		if (input is not IGameItem item || !IsInput(item) || BurialService.ReserveGrave(Gameworld, item.Id) is not { } plot)
			throw new InvalidOperationException("The grave is no longer available for this work.");
		return new GraveWorkData(plot, item, Gameworld);
	}

	public override ICraftInputData LoadDataFromXml(XElement root, IFuturemud world) => new GraveWorkData(root, world);
	protected override string BuildingHelpString => "Use state <open|closed> to select the grave's required cover state.";
	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (command.PopForSwitch() != "state") return base.BuildingCommand(actor, command);
		var state = command.PopForSwitch();
		if (state is not ("open" or "closed") || !command.IsFinished)
		{
			actor.Send(BuildingHelpString);
			return false;
		}
		RequiredOpen = state == "open";
		InputChanged = true;
		actor.Send($"This input now targets {Name}.");
		return true;
	}
}

/// <summary>Targets a free place in a designated yard or an eligible field room.</summary>
public class GravePlotInput : BaseInput
{
	public override string InputType => "GravePlot";
	public override string Name => "a free burial place";
	protected GravePlotInput(CraftInput input, ICraft craft, IFuturemud world) : base(input, craft, world) { }
	protected GravePlotInput(ICraft craft, IFuturemud world) : base(craft, world) { }

	public static void RegisterCraftInput()
	{
		CraftInputFactory.RegisterCraftInputType("GravePlot", (input, craft, world) => new GravePlotInput(input, craft, world));
		CraftInputFactory.RegisterCraftInputTypeForBuilders("graveplot", (craft, world) => new GravePlotInput(craft, world));
	}

	protected override string SaveDefinition() => "<Definition />";
	public override bool IsValid() => true;
	public override string WhyNotValid() => string.Empty;
	public override string HowSeen(IPerceiver voyeur) => Name;
	public override double ScoreInputDesirability(IPerceivable item) => 0.0;
	public override IEnumerable<IPerceivable> ScoutInput(ICharacter actor) =>
		actor.Location is { } room && BurialService.HasSpace(actor, room) ? [room] : [];
	public override bool IsInput(IPerceivable item) => item is IRoom;
	public override void UseInput(IPerceivable item, ICraftInputData data) { }

	public override ICraftInputData ReserveInput(IPerceivable input)
	{
		if (input is not IRoom room || BurialService.ReservePlot(Gameworld, room) is not { } plot)
			throw new InvalidOperationException("There is no free burial place here.");
		return new GraveWorkData(plot, room, Gameworld);
	}

	public override ICraftInputData LoadDataFromXml(XElement root, IFuturemud world) => new GraveWorkData(root, world);
	protected override string BuildingHelpString => "This input has no additional options.";
}

/// <summary>Persists the exact plot and reservation through interruption and server restart.</summary>
internal sealed class GraveWorkData : ICraftInputData
{
	private readonly IFuturemud _world;
	public BurialPlot Plot { get; }
	public IPerceivable Perceivable { get; }
	public ItemQuality InputQuality => ItemQuality.Standard;

	public GraveWorkData(BurialPlot plot, IPerceivable target, IFuturemud world)
	{
		Plot = plot;
		Perceivable = target;
		_world = world;
	}

	public GraveWorkData(XElement root, IFuturemud world)
	{
		_world = world;
		Plot = new BurialPlot((long?)root.Element("Zone") ?? 0, (long?)root.Element("Room") ?? 0,
			(int?)root.Element("Number") ?? 0, (string?)root.Element("Reference") ?? "unknown",
			(long?)root.Element("Item") ?? 0, (string?)root.Element("Token"),
			(string?)root.Element("Until"), (bool?)root.Element("Open") ?? true, (bool?)root.Element("Occupied") ?? false, (bool?)root.Element("EverOccupied") ?? false);
		Perceivable = Plot.ItemId == 0
			? (IPerceivable?)world.Rooms.Get(Plot.RoomId) ?? new DummyPerceivable("a missing burial place", "a missing burial place")
			: (IPerceivable?)world.TryGetItem(Plot.ItemId, true) ?? new DummyPerceivable("a missing grave", "a missing grave");
	}

	public XElement SaveToXml() => new("Data",
		new XElement("Zone", Plot.ZoneId), new XElement("Room", Plot.RoomId), new XElement("Number", Plot.Number),
		new XElement("Reference", Plot.Reference), new XElement("Item", Plot.ItemId), new XElement("Token", Plot.WorkToken),
		new XElement("Until", Plot.ReservedUntil), new XElement("Open", Plot.Open), new XElement("Occupied", Plot.Occupied),
		new XElement("EverOccupied", Plot.EverOccupied));
	public void FinaliseLoadTimeTasks() { }
	public void Delete() => BurialService.Release(_world, Plot);
	public void Quit() { }
}
