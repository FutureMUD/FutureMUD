using MudSharp.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.GameItems.Interfaces
{
    public interface IDice : IGameItemComponent
    {
        /// <summary>Independent dice represented by each unit of this item. Roll returns one face.</summary>
        int DicePerItem => 1;
        string Roll();
        string Roll(ICharacter cheater, string desiredFace);
    }
}
