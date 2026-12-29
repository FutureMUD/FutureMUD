using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.Magic
{
    public interface IMagicPower : IFrameworkItem, IEditableItem
    {
        IMagicSchool School { get; }

        string ShowHelp(ICharacter voyeur);
        void UseCommand(ICharacter actor, string verb, StringStack command);
        string Blurb { get; }
        IEnumerable<string> Verbs { get; }
        string PowerType { get; }

        /// <summary>
        /// True if this power is considered psionic rather than magical
        /// </summary>
        bool IsPsionic { get; }

		/// <summary>Whether this actor can see and select this power, independently of current costs.</summary>
		bool IsVisibleTo(ICharacter actor) => true;

		/// <summary>Overrides the ordinary room magic restriction. Null preserves the power's default.</summary>
		bool? AllowInNoMagicRooms => null;

		/// <summary>Explicit activation categories; existing psionic classification contributes its native tag.</summary>
		IReadOnlyCollection<string> PowerTags => IsPsionic ? new[] { "psionic" } : Array.Empty<string>();
    }
}
