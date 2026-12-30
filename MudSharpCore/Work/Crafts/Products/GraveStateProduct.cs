#nullable enable

using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Lending;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.GameItems.Components;

namespace MudSharp.Work.Crafts.Products;

public enum GraveWorkOperation
{
	Dig,
	Fill,
	Reopen
}

/// <summary>Changes the target grave only after the last successful phase has elapsed.</summary>
public class GraveStateProduct : BaseProduct, ICraftProductOnSuccessfulCompletion
{
	public GraveWorkOperation Operation { get; private set; } = GraveWorkOperation.Dig;
	public long GravePrototypeId { get; private set; }
	public override string ProductType => "GraveState";

	protected GraveStateProduct(CraftProduct product, ICraft craft, IFuturemud world) : base(product, craft, world)
	{
		var root = XElement.Parse(product.Definition);
		Operation = Enum.TryParse<GraveWorkOperation>((string?)root.Element("Operation"), true, out var operation)
			? operation : GraveWorkOperation.Dig;
		GravePrototypeId = (long?)root.Element("GravePrototypeId") ?? 0;
	}

	protected GraveStateProduct(ICraft craft, IFuturemud world, bool fail) : base(craft, world, fail) { }

	public static void RegisterCraftProduct()
	{
		CraftProductFactory.RegisterCraftProductType("GraveState", (product, craft, world) => new GraveStateProduct(product, craft, world));
		CraftProductFactory.RegisterCraftProductTypeForBuilders("gravestate", (craft, world, fail) => new GraveStateProduct(craft, world, fail));
	}

	protected override string SaveDefinition() => new XElement("Definition",
		new XElement("Operation", Operation), new XElement("GravePrototypeId", GravePrototypeId)).ToString();

	public override string HowSeen(IPerceiver voyeur) => $"a grave state change ({Operation})";
	public override bool IsValid() => Enum.IsDefined(Operation) && (Operation != GraveWorkOperation.Dig ||
		Gameworld.ItemProtos.Get(GravePrototypeId)?.Components.Any(x => x is GraveGameItemComponentProto) == true);
	public override string WhyNotValid() => "Digging requires an item prototype with a grave component.";
	public override bool RefersToItemProto(long id) => GravePrototypeId == id;

	public override ICraftProductData ProduceProduct(IActiveCraftGameItemComponent component, ItemQuality referenceQuality) =>
		new GraveStateData();

	public override ICraftProductData LoadDataFromXml(XElement data, IFuturemud world) => new GraveStateData();

	public bool CompleteProduct(ICharacter actor, IActiveCraftGameItemComponent component, ICraftProductData data, out string reason)
	{
		reason = "The original grave work is no longer available.";
		var plots = component.ConsumedInputs.Values.Select(x => x.Data).OfType<Inputs.GraveWorkData>().ToList();
		if (plots.Count != 1) return false;
		var plot = plots[0].Plot;
		if (actor.Location?.Id != plot.RoomId) return false;
		try
		{
			if (Operation == GraveWorkOperation.Dig)
			{
				if (Gameworld.ItemProtos.Get(GravePrototypeId) is not { } proto) return false;
				return BurialService.Dig(actor, plot, proto, out reason, component.Parent.Id);
			}

			if (plot.ItemId == 0) return false;
			var illicit = component is ActiveCraftGameItemComponent { GraveIllicit: true };
			return BurialService.CommitState(actor, plot, Operation == GraveWorkOperation.Reopen, illicit, out reason);
		}
		catch (Exception error) when (error is InvalidOperationException || LoanService.IsDatabaseFailure(error))
		{
			reason = "The grave work could not be committed safely. The workpiece has been retained for review.";
			return false;
		}
	}

	protected override string BuildingHelpText => "Use operation <dig|fill|reopen> to set the change and prototype <item> to set the grave item prototype.";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		switch (command.PopForSwitch())
		{
			case "operation":
				if (command.IsFinished || !Enum.TryParse<GraveWorkOperation>(command.PopSpeech(), true, out var operation) ||
				    !Enum.IsDefined(operation)) { actor.Send(BuildingHelpText); return false; }
				Operation = operation;
				break;
			case "prototype":
				if (command.IsFinished || Gameworld.ItemProtos.GetByIdOrName(command.SafeRemainingArgument) is not { } proto ||
				    !proto.Components.Any(x => x is GraveGameItemComponentProto))
				{ actor.Send("Choose an item prototype containing a grave component."); return false; }
				GravePrototypeId = proto.Id;
				break;
			default:
				return base.BuildingCommand(actor, command);
		}
		ProductChanged = true;
		actor.Send("The grave state product has been updated.");
		return true;
	}

	private sealed class GraveStateData : ICraftProductData
	{
		public IPerceivable Perceivable => new DummyPerceivable("the grave work", "the grave work");
		public XElement SaveToXml() => new("Data");
		public void FinaliseLoadTimeTasks() { }
		public void ReleaseProducts(IRoom location, RoomLayer layer) { }
		public void Delete() { }
		public void Quit() { }
	}
}
