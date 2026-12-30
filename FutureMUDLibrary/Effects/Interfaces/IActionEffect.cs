using MudSharp.Framework;
using System;

namespace MudSharp.Effects.Interfaces
{
    public interface IActionEffect : IEffectSubtype
    {
        string ActionDescription { get; }
        Action<IPerceivable> Action { get; }
		/// <summary>The action supplies its own cancellation narration, including for STOP.</summary>
		bool HasOwnStopEmote => false;
    }
}
