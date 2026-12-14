using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.GameItems.Interfaces
{
    public interface ITreatment : IGameItemComponent
    {
        Difficulty GetTreatmentDifficulty(Difficulty baseDifficulty);
        /// <summary>Applications still available. A negative count means the supply is unlimited.</summary>
        int UsesRemaining { get; }
        bool IsTreatmentType(TreatmentType type);
        void UseTreatment();
    }
}