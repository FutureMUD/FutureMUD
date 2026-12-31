#nullable enable
using System;
using System.Linq;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.PerceptionEngine.Lists;

namespace MudSharp.Work.Crafts.Inputs;

/// <summary>Consumes one genuinely blank sheet, preserving already written documents.</summary>
public sealed class BlankPaperInput : SimpleItemInput
{
	private BlankPaperInput(CraftInput input, ICraft craft, IFuturemud world) : base(input, craft, world) { }
	private BlankPaperInput(ICraft craft, IFuturemud world) : base(craft, world) { }

	public override string InputType => "BlankPaper";
	public override string Name => $"a blank {Gameworld.ItemProtos.Get(TargetItemId)?.ShortDescription ?? "sheet"}";

	public new static void RegisterCraftInput()
	{
		CraftInputFactory.RegisterCraftInputType("BlankPaper", (input, craft, world) => new BlankPaperInput(input, craft, world));
		CraftInputFactory.RegisterCraftInputTypeForBuilders("blankpaper", (craft, world) => new BlankPaperInput(craft, world));
	}

	internal static bool IsBlankSheet(IGameItem item) => item.Quantity == 1 &&
		item.GetItemType<PaperSheetGameItemComponent>() is { } paper &&
		IsBlankSheetState(item.Quantity, paper.Title, paper.Readables.Count,
			item.GetItemTypes<MudSharp.GameItems.Interfaces.IReadable>().Count());

	internal static bool IsBlankSheetState(int quantity, string? title, int entries, int readableComponents) =>
		quantity == 1 && string.IsNullOrWhiteSpace(title) && entries == 0 && readableComponents == 1;

	public override bool IsInput(IPerceivable item) =>
		item is IGameItem sheet && base.IsInput(item) && IsBlankSheet(sheet);

	public override ICraftInputData ReserveInput(IPerceivable input)
	{
		if (input is not PerceivableGroup group || group.Members.Count() != 1 ||
		    group.Members.Single() is not IGameItem sheet || !IsInput(sheet))
			throw new InvalidOperationException("The paper is no longer a blank sheet.");
		return base.ReserveInput(input);
	}

	public override bool IsValid() => Quantity == 1 &&
		Gameworld.ItemProtos.Get(TargetItemId)?.Components.Any(x => x is PaperSheetGameItemComponentProto) == true;

	public override string WhyNotValid() => "Choose a paper-sheet prototype and a quantity of one.";
}
