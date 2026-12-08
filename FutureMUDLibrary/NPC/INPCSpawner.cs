using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.NPC
{
#nullable enable
    public enum SpawnStrategy
    {
        Simple,
        OpenTerritory,
        Multi,
        Group
    }

    public interface INPCSpawner : ISaveable, IEditableItem
    {
        bool IsActive { get; }
        void CheckSpawn();
        SpawnStrategy SpawnStrategy { get; }
    }
}
