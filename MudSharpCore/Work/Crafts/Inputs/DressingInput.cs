#nullable enable
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using CraftInput = MudSharp.Models.CraftInput;

namespace MudSharp.Work.Crafts.Inputs;

/// <summary>A reserved, intact workpiece, released through the ordinary maintenance input lifecycle.</summary>
public sealed class DressingInput : BaseInput, ICraftInputOnSuccessfulCompletion
{
	private readonly ICraft _recipe;
	private long _prototype;
	private CounterfeitFinish? _finish;

	private DressingInput(CraftInput input, ICraft craft, IFuturemud world) : base(input, craft, world)
	{
		_recipe = craft;
		var data = XElement.Parse(input.Definition);
		_prototype = (long?)data.Element("Prototype") ?? 0;
		_finish = CounterfeitFinish.Read(data.Element("Counterfeit"));
	}

	private DressingInput(ICraft craft, IFuturemud world) : base(craft, world) => _recipe = craft;

	public static void RegisterCraftInput()
	{
		CraftInputFactory.RegisterCraftInputType("Dressing", (input, craft, world) => new DressingInput(input, craft, world));
		CraftInputFactory.RegisterCraftInputTypeForBuilders("dressing", (craft, world) => new DressingInput(craft, world));
	}

	public override string InputType => "Dressing";
	public override bool RefersToItemProto(long id) => id == _prototype;
	public override bool IsValid() => _finish?.Valid(Gameworld, _prototype) == true && Gameworld.ItemProtos.Get(_prototype) is not null;
	public override string WhyNotValid() => "Set the workpiece prototype and a valid counterfeit finish.";
	public override string Name => Gameworld.ItemProtos.Get(_prototype)?.ShortDescription ?? "an unspecified workpiece";
	public override string HowSeen(IPerceiver voyeur) => voyeur is ICharacter actor && actor.IsAdministrator() && _finish is not null
		? $"{Name}, {_finish.Describe(voyeur)}"
		: DescribeInputPrototype(_prototype, voyeur, "an unspecified workpiece").Text;
	protected override string SaveDefinition() => new XElement("Definition", new XElement("Prototype", _prototype), _finish?.Save()).ToString();
	protected override string BuildingHelpString => @"#3prototype <id or name>#0 - choose the original item
	#3counterfeit <quality> <difficulty> [<outward skin id> [<revealed skin id>]]#0 - select the finish
	#3quality <weight>#0 - set the workpiece's contribution to product quality";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		switch (command.PopForSwitch())
		{
			case "prototype":
			case "item":
				var prototype = Gameworld.ItemProtos.GetByIdOrUniqueNameOrName(command.SafeRemainingArgument);
				if (prototype is null)
				{
					actor.OutputHandler.Send("Specify an existing item prototype.");
					return false;
				}

				_prototype = prototype.Id;
				_finish = null;
				actor.OutputHandler.Send($"The workpiece will be {prototype.ShortDescription.ColourObject()}. Set its finish next.");
				break;
			case "counterfeit":
				var finish = CounterfeitFinish.Parse(actor, command, _prototype);
				if (finish is null) return false;
				_finish = finish;
				break;
			default:
				return base.BuildingCommand(actor, command);
		}

		InputChanged = true;
		return true;
	}

	public override IEnumerable<IPerceivable> ScoutInput(ICharacter character) =>
		character.Body.HeldItems.Where(IsInput);

	public override bool IsInput(IPerceivable item) => item is IGameItem target &&
		target.Prototype.Id == _prototype && target.Quantity == 1 && Gameworld.GetStaticBool("AppraisalEnabled") &&
		!target.IsItemType<ICurrencyPile>() && !target.IsItemType<ICommodity>() &&
		FalseQuality.CanChangeFinish(target) && !target.EffectsOfType<IFalseQuality>().Any() &&
		!target.AttachedAndConnectedItems.Any() && target.GetItemType<IContainer>()?.Contents.Any() != true &&
		!EmploymentEquipmentRegister.ContainsRegistered(target) &&
		!SpellOwnedItemValuePolicy.ContainsTemporaryValue(target);

	public override double ScoreInputDesirability(IPerceivable item) => IsInput(item) ? 1.0 : 0.0;
	public override ICraftInputData ReserveInput(IPerceivable input) =>
		new ConditionRepairInput.NonDeletingItemInputData([(IGameItem)input]);
	public override ICraftInputData LoadDataFromXml(XElement root, IFuturemud gameworld) =>
		new ConditionRepairInput.NonDeletingItemInputData(root, gameworld);

	// Reservation and failure must never change the original.
	public override void UseInput(IPerceivable item, ICraftInputData data) { }

	public void CompleteInput(IPerceivable item, ICraftInputData data, ICharacter? actor = null)
	{
		if (actor is null || data is not ConditionRepairInput.NonDeletingItemInputData { RepairApplied: false } reserved ||
		    reserved.ConsumedItems.Count != 1 || _finish is null) return;
		reserved.RepairApplied = true;
		_finish.Apply(reserved.ConsumedItems[0], actor, _recipe);
	}
}
