using MudSharp.Character;
using MudSharp.Form.Characteristics;
using MudSharp.Form.Material;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.FutureProg;
using MudSharp.Health;
using MudSharp.Planes;
using System;
using System.Collections.Generic;

#nullable enable

namespace MudSharp.GameItems
{
    public interface IGameItemProto : IEditableRevisableItem, IHaveTags, IHavePlanarPresence, IProgVariable
    {
        IRecognitionRule? Recognition => null;
        IHealthStrategy HealthStrategy { get; }
        string? UniqueName { get; }
        string? BuilderNotes { get; }
        string ShortDescription { get; }
        string FullDescription { get; }
        SizeCategory Size { get; }
        ISolid Material { get; }
        ItemQuality BaseItemQuality { get; }
        double Weight { get; }

        bool HighPriority { get; }
        ANSIColour CustomColour { get; }
        bool PermitPlayerSkins { get; }
        bool IsHiddenFromPlayers { get; }
        /// <summary>
        /// If any of the components of this item gets into the game an alternate way and items with this component should not be permitted to be loaded through the ITEM LOAD command or via progs.
        /// </summary>
        bool PreventManualLoad { get; }

        bool PreserveRegisterVariables { get; }
        string EditHeaderColour(ICharacter voyeur);


        IEnumerable<(IFutureProg Prog, string? ShortDescription, string? FullDescription, string? FullDescriptionAddendum)> ExtraDescriptions { get; }

        IEnumerable<IGameItemComponentProto> Components { get; }

        bool OverridesLongDescription { get; }
        string LongDescription { get; }
        IReadOnlyDictionary<string, string> DefaultVariables { get; }
        IGameItemGroup ItemGroup { get; }
        bool Morphs { get; }
		long? MorphTargetId { get; }
        TimeSpan MorphTimeSpan { get; }
		bool RefrigerationSensitive { get; }
        string MorphEmote { get; }
        decimal CostInBaseCurrency { get; }
        IGameItem LoadDestroyedItem(IGameItem originalItem);
        IGameItem LoadMorphedItem(IGameItem originalItem);
        bool IsItemType<T>() where T : IGameItemComponentProto;
        T GetItemType<T>() where T : IGameItemComponentProto;
        IGameItem CreateNew(ICharacter? loader = null);
        IEnumerable<IGameItem> CreateNew(ICharacter loader, IGameItemSkin skin, int quantity, string loadString);
        IEnumerable<IGameItem> CreateNew<T>(ICharacter loader, IGameItemSkin skin, int quantity, T variables) where T : IEnumerable<(ICharacteristicDefinition Definition, ICharacteristicValue Value)>;
        IEnumerable<IGameItem> CreateNew<T>(ICharacter loader, IGameItemSkin skin, int quantity, T variables,
            bool executeOnLoadProgs) where T : IEnumerable<(ICharacteristicDefinition Definition, ICharacteristicValue Value)>;
        void ExecuteOnLoadProgs(IGameItem item, ICharacter? loader);

        bool CheckForComponentPrototypeUpdates();
        IGameItemProto Clone(ICharacter builder);
    }
}
