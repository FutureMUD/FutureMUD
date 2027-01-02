using MudSharp.Character;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace MudSharp.Work.Crafts
{
    public interface ICraftInput : IFrameworkItem, ISaveable, ICraftArgumentConsumer
    {
        double ScoreInputDesirability(IPerceivable item);
        IEnumerable<IPerceivable> ScoutInput(ICharacter character);
		IEnumerable<IPerceivable> ScoutInput(ICharacter character, IReadOnlyDictionary<string, CraftArgumentValue> arguments) => ScoutInput(character);
        bool IsInput(IPerceivable item);
        // Recognition is checked separately from physical input requirements.
        bool IsRecognisedFor(IPerceivable item, ICharacter actor) => true;
        bool IsInputForActor(IPerceivable item, ICharacter actor) => IsInput(item) && IsRecognisedFor(item, actor);
        ICraftInputData ReserveInput(IPerceivable input, IReadOnlyDictionary<string, CraftArgumentValue> arguments, ICharacter actor) => ReserveInput(input, arguments);
        void UseInput(IPerceivable item, ICraftInputData data);
        ICraftInputData ReserveInput(IPerceivable input);
		ICraftInputData ReserveInput(IPerceivable input, IReadOnlyDictionary<string, CraftArgumentValue> arguments) => ReserveInput(input);
        ICraftInputData LoadDataFromXml(XElement root, IFuturemud gameworld);
        double InputQualityWeight { get; }
        DateTime OriginalAdditionTime { get; }
        bool BuildingCommand(ICharacter actor, StringStack command);
        Models.CraftInput CreateNewRevision(Models.Craft dbcraft);
        bool IsValid();
        string WhyNotValid();
        string HowSeen(IPerceiver voyeur);
        bool RefersToItemProto(long id);
        bool RefersToTag(ITag tag);
        bool RefersToLiquid(ILiquid liquid);
        string InputType { get; }
    }

    /// <summary>
    /// An input that applies a non-consumptive effect when a craft succeeds.
    /// </summary>
    public interface ICraftInputOnSuccessfulCompletion
    {
        void CompleteInput(IPerceivable item, ICraftInputData data, ICharacter actor = null);
    }
}
