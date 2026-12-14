using MudSharp.Character;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using System;
using System.Collections.Generic;

namespace MudSharp.Effects.Interfaces
{
    public interface IActiveCraftEffect : IEffect, ILDescSuffixEffect, IRemoveOnStateChange, IRemoveOnMovementEffect, IRemoveOnMeleeCombat
    {
        ICharacter CharacterOwner { get; }
        IActiveCraftGameItemComponent Component { get; set; }
        void SubscribeEvents();
        void ReleaseEvents();
        TimeSpan NextPhaseDuration { get; set; }

#nullable enable annotations
        /// <summary>
        /// Receives this run's released item products, including failed products.
        /// Cancellation and pauses do not count as completion.
        /// </summary>
        Action<IReadOnlyCollection<IGameItem>>? OnProductsReleased { get; set; }

        /// <summary>
        /// The current run's item selection policy. Reattach it when resuming a job.
        /// A later phase can need new materials after the original assignment changes.
        /// </summary>
        Func<IGameItem, bool>? ItemInputFilter { get; set; }
#nullable restore annotations
    }
}