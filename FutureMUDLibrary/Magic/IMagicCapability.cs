using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.FutureProg;
using MudSharp.RPG.Checks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.Magic
{
    public interface IMagicCapability : IFrameworkItem, IProgVariable, IEditableItem
    {
        IMagicSchool School { get; }
        int PowerLevel { get; }
        IEnumerable<IMagicPower> InherentPowers(ICharacter actor);
        double ConcentrationAbility(ICharacter actor);
		MudSharp.Body.Traits.ITraitDefinition ConcentrationTrait { get; }
        Difficulty GetConcentrationDifficulty(ICharacter actor, double concentrationPercentageOfCapability, double individualPowerConcentrationPercentage);
        IEnumerable<IMagicResourceRegenerator> Regenerators { get; }
        bool ShowMagicResourcesInPrompt { get; }
        IEnumerable<IMagicPower> AllPowers { get; }

		/// <summary>Exact active clan ranks which independently confer this capability.</summary>
		IReadOnlyCollection<long> GrantingRankIds => Array.Empty<long>();

        IMagicCapability Clone(string newName);
    }
}
