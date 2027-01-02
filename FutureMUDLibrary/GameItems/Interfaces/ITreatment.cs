using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.GameItems.Interfaces
{
    public interface ITreatment : IGameItemComponent
    {
        Difficulty GetTreatmentDifficulty(Difficulty baseDifficulty);
        /// <summary>Applications still available. A negative count means the supply is unlimited.</summary>
        int UsesRemaining { get; }
        /// <summary>Original charge capacity. Negative for unlimited supplies, zero if unknown.</summary>
        int MaximumUses => 0;
        /// <summary>Whether this component can verify its stock and the saved contents.</summary>
        bool IsValidStock => false;
        /// <summary>Exclude this stock from automatic selection, including reservations.</summary>
        bool RequiresExplicitSelection => false;
        bool IsTreatmentType(TreatmentType type);
        void UseTreatment();
    }
}
