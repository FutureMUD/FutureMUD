using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Framework;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable annotations

namespace MudSharp.GameItems.Interfaces
{
    public enum DoorState
    {
        Uninstalled = 0,
        Open,
        Closed
    }

    public delegate void DoorEvent(IDoor door);

    public interface IDoor : IOpenable, ILockable
    {
        IExit? InstalledExit { get; set; }
        DoorState State { get; set; }
        bool CanPlayersUninstall { get; }
        bool CanPlayersSmash { get; }
        Difficulty UninstallDifficultyHingeSide { get; }
        Difficulty UninstallDifficultyNotHingeSide { get; }
        Difficulty SmashDifficulty { get; }
        IRoom? HingeRoom { get; set; }
        IRoom? OpenDirectionRoom { get; set; }
        ITraitDefinition? UninstallTrait { get; }
        bool CanFireThrough { get; }
        string InstalledExitDescription(IPerceiver perceiver);
        bool CanCross(IBody body);
        bool CanSeeThrough(IBody body);
        void Knock(ICharacter actor, IEmote? playerEmote = null);
        event DoorEvent OnRemovedFromExit;
        event DoorEvent OnChangeCanFireThrough;
    }

	public static class DoorLockExtensions
	{
		/// <summary>Includes the lock on the door itself as well as separately installed locks.</summary>
		public static IEnumerable<ILock> LocksIncludingBuiltIn(this IDoor door) =>
			door is ILock builtIn ? door.Locks.Prepend(builtIn) : door.Locks;
	}

    public static class DoorStateExtensions
    {
        public static string Describe(this DoorState state)
        {
            switch (state)
            {
                case DoorState.Uninstalled:
                    return "Uninstalled";
                case DoorState.Open:
                    return "Open";
                case DoorState.Closed:
                    return "Closed";
                default:
                    throw new NotSupportedException();
            }
        }
    }
}
