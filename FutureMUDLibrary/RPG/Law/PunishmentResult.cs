using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.TimeAndDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.RPG.Law;

public class PunishmentResult
{
    public decimal Fine { get; init; } = 0.0M;
    public MudTimeSpan CustodialSentence { get; init; } = TimeAndDate.MudTimeSpan.Zero;
    public MudTimeSpan GoodBehaviourBondLength { get; init; } = TimeAndDate.MudTimeSpan.Zero;
    public bool Execution { get; set; } = false;
    public List<long> OnPunishProgIds { get; init; } = [];
    public PunishmentKind BelowMinimumOverride { get; set; }

    public PunishmentKind Kinds =>
        (Fine > 0.0m ? PunishmentKind.Fine : PunishmentKind.None) |
        (CustodialSentence > MudTimeSpan.Zero ? PunishmentKind.Custody : PunishmentKind.None) |
        (GoodBehaviourBondLength > MudTimeSpan.Zero ? PunishmentKind.GoodBehaviourBond : PunishmentKind.None) |
        (Execution ? PunishmentKind.Execution : PunishmentKind.None);

    public static PunishmentResult operator +(PunishmentResult r1, PunishmentResult r2)
    {
        return new PunishmentResult
        {
            Fine = r1.Fine + r2.Fine,
            CustodialSentence = r1.CustodialSentence + r2.CustodialSentence,
            GoodBehaviourBondLength = r1.GoodBehaviourBondLength + r2.GoodBehaviourBondLength,
            Execution = r1.Execution || r2.Execution,
            OnPunishProgIds = [.. r1.OnPunishProgIds, .. r2.OnPunishProgIds],
            BelowMinimumOverride = r1.BelowMinimumOverride | r2.BelowMinimumOverride
        };
    }

    public string Describe(IPerceiver voyeur, ILegalAuthority authority)
    {
        List<string> strings = new();
        if (CustodialSentence > TimeAndDate.MudTimeSpan.Zero)
        {
            strings.Add($"{CustodialSentence.Describe(voyeur)} in prison".ColourValue());
        }
        if (Fine > 0.0M)
        {
            strings.Add($"a {authority.Currency.Describe(Fine, Economy.Currency.CurrencyDescriptionPatternType.Short)} fine".ColourValue());
        }
        if (GoodBehaviourBondLength > TimeAndDate.MudTimeSpan.Zero)
        {
            strings.Add($"a good behaviour bond for {GoodBehaviourBondLength.Describe(voyeur)}".ColourValue());
        }
        if (Execution)
        {
            strings.Add("a death sentence".ColourValue());
        }
        return strings.ListToString();
    }
}
