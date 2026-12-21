using MudSharp.GameItems;

#nullable enable

namespace MudSharp.Work.Crafts;

/// <summary>
/// A successful product whose item prototype and batch size are known before production.
/// The item characteristics and quality may still depend on the recipe's inputs.
/// </summary>
public interface ICountedItemCraftProduct : ICraftProduct
{
	long ProductProducedId { get; }
	int Quantity { get; }
	IGameItemSkin? Skin { get; }
}
