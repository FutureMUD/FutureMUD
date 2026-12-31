using MudSharp.Body.Position;
using MudSharp.Construction;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.RPG.Checks;
using MudSharp.Work.Crafts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.GameItems.Interfaces
{
    public interface IActiveCraftGameItemComponent : IGameItemComponent
    {
        Dictionary<ICraftInput, (IPerceivable Input, ICraftInputData Data)> ConsumedInputs { get; }
        Dictionary<ICraftProduct, ICraftProductData> ProducedProducts { get; }
        Dictionary<ICraftTool, (ItemQuality Quality, double Weight)> UsedToolQualities { get; }
        Outcome QualityCheckOutcome { get; set; }
        ICraft Craft { get; set; }
		IReadOnlyDictionary<string, CraftArgumentValue> CraftArguments => new Dictionary<string, CraftArgumentValue>();
		long? CraftArgumentAuthorId => null;
		bool HasInvalidCraftArguments => false;
        int Phase { get; set; }
        bool HasFailed { get; set; }
        Outcome CheckOutcome { get; set; }
        bool HasFinished { get; }
        void CraftWasInterrupted();
        void ReleaseItems(IRoom location, RoomLayer layer);
        (bool Success, bool Finished) DoNextPhase(IActiveCraftEffect effect);
        bool GameItemIsPartOfCraft(IGameItem item);
    }
}
