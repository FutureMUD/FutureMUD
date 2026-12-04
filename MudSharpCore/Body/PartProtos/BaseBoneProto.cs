using MudSharp.Database;
using MudSharp.Health;
using MudSharp.Models;

namespace MudSharp.Body.PartProtos;

public abstract class BaseBoneProto : BodypartPrototype, IBone
{
    protected BaseBoneProto(BodypartProto proto, IFuturemud game) : base(proto, game)
    {
    }

    protected BaseBoneProto(BodypartPrototype rhs, string newName) : base(rhs, newName)
    {
    }

    public abstract bool CriticalBone { get; }
    public abstract bool CanBeImmobilised { get; }
    public abstract double BoneHealingModifier { get; }
    public double BoneEffectiveHealthModifier => 1.0;

    private readonly List<(IOrganProto Organ, BodypartInternalInfo Info)> _coveredOrgans = new();
    public IEnumerable<(IOrganProto Organ, BodypartInternalInfo Info)> CoveredOrgans => _coveredOrgans;

    public (double OrdinaryDamage, double BoneDamage) ShouldBeBoneBreak(IDamage damage)
    {
        switch (damage.DamageType)
        {
            case DamageType.Slashing:
            case DamageType.Chopping:
            case DamageType.Crushing:
            case DamageType.Piercing:
            case DamageType.Ballistic:
            case DamageType.Shockwave:
            case DamageType.Bite:
            case DamageType.Claw:
            case DamageType.Shearing:
            case DamageType.BallisticArmourPiercing:
            case DamageType.ArmourPiercing:
            case DamageType.Wrenching:
            case DamageType.Shrapnel:
            case DamageType.Falling:
            case DamageType.Eldritch:
            case DamageType.Arcane:
                return (0.0, damage.DamageAmount);
        }

        return (damage.DamageAmount, 0.0);
    }

    public override void PostLoadProcessing(IBodyPrototype body, BodypartProto proto)
    {
        foreach (BoneOrganCoverage organ in proto.BoneOrganCoveragesBone)
        {
            _coveredOrgans.Add((Gameworld.BodypartPrototypes.OfType<IOrganProto>().First(x => x.Id == organ.OrganId),
                new BodypartInternalInfo(organ.CoverageChance, false, string.Empty)));
        }
    }

    #region Building Commands

    public override string ShowToBuilder(ICharacter builder)
    {
        StringBuilder sb = new(base.ShowToBuilder(builder));
        sb.AppendLine();
        sb.AppendLine("Contained In:");
        sb.AppendLine();
        (IBodypart Part, BodypartInternalInfo Info)[] parts = Body.AllBodyparts.Select(x => (Part: x, Info: x.BoneInfo.ValueOrDefault(this, null))).Where(x => x.Item2 is not null).ToArray();
        sb.AppendLine(StringUtilities.GetTextTable(
            from part in parts
            select new List<string>
            {
                part.Part.FullDescription(),
                (part.Info.HitChance/100.0).ToStringP2Colour(builder),
                part.Info.ProximityGroup ?? "",
                part.Info.IsPrimaryInternalLocation.ToColouredString()
            },
            new List<string>
            {
                "Parent Part",
                "Hit %",
                "Group",
                "Primary Location?"
            },
            builder,
            Telnet.Yellow));
        sb.AppendLine();
        sb.AppendLine("Organ Coverage:");
        sb.AppendLine();
        sb.AppendLine(StringUtilities.GetTextTable(
            from bone in CoveredOrgans
            select new List<string>
            {
                bone.Organ.FullDescription(),
                (bone.Info.HitChance/100.0).ToStringP2Colour(builder),
            },
            new List<string>
            {
                "Covered Organ",
                "Cover %",
            },
            builder,
            Telnet.Yellow));
        return sb.ToString();
    }

    protected override string HelpInfo =>
        $@"{base.HelpInfo}
	#3internal <part> <hitchance> [<group>]#0 - sets this bone to be in the target part
	#3removeinternal <part>#0 - removes this bone from a part
	#3primary <part>#0 - sets a part to be the primary bodypart for this bone
	#3cover <organ> <%>#0 - sets the bone to provide cover to an organ
	#3uncover <organ>#0 - removes this bone providing coverage";

    public override bool BuildingCommand(ICharacter builder, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "primary":
                return EditInternalLocation<IBone>(builder, command, InternalLocationEdit.Primary, this, x => x.BoneInfo);
            case "inside":
            case "internal":
                return EditInternalLocation<IBone>(builder, command, InternalLocationEdit.Inside, this, x => x.BoneInfo);
            case "removeinside":
            case "removeinternal":
                return EditInternalLocation<IBone>(builder, command, InternalLocationEdit.Remove, this, x => x.BoneInfo);
            case "cover":
                return BuildingCommandCover(builder, command);
            case "uncover":
                return BuildingCommandUncover(builder, command);
        }

        return base.BuildingCommand(builder, new StringStack($"\"{command.Last}\" {command.RemainingArgument}"));
    }

    private bool BuildingCommandUncover(ICharacter builder, StringStack command)
    {
        if (command.IsFinished)
        {
            builder.OutputHandler.Send("Which organ do you want to remove the cover this bone provides from?");
            return false;
        }

        string name = command.PopSpeech();
        IOrganProto organ = Body.Organs.FirstOrDefault(x => x.Name.EqualTo(name));
        if (organ == null)
        {
            builder.OutputHandler.Send("There is no such organ.");
            return false;
        }

        if (!_coveredOrgans.Any(x => x.Organ == organ))
        {
            builder.OutputHandler.Send(
                $"That bone does not provide cover for the {organ.FullDescription().Colour(Telnet.Yellow)} organ.");
            return false;
        }

        using (new FMDB())
        {
            Gameworld.SaveManager.Flush();
            foreach (BoneOrganCoverage cover in FMDB.Context.BoneOrganCoverages.Where(x => x.BoneId == Id).ToList())
            {
                if (cover.OrganId == organ.Id)
                {
                    FMDB.Context.BoneOrganCoverages.Remove(cover);
                }
            }

            FMDB.Context.SaveChanges();
        }
        _coveredOrgans.RemoveAll(x => x.Organ == organ);

        builder.OutputHandler.Send(
            $"The {FullDescription().Colour(Telnet.Yellow)} bone will no longer cover the {organ.FullDescription().Colour(Telnet.Yellow)} organ.");
        return true;
    }

    private bool BuildingCommandCover(ICharacter builder, StringStack command)
    {
        if (command.IsFinished)
        {
            builder.OutputHandler.Send("Which organ do you want to add or edit bone coverage for?");
            return false;
        }

        string name = command.PopSpeech();
        IOrganProto organ = Body.Organs.FirstOrDefault(x => x.Name.EqualTo(name));
        if (organ == null)
        {
            builder.OutputHandler.Send("There is no such organ.");
            return false;
        }

        if (command.IsFinished)
        {
            builder.OutputHandler.Send("What should be the chance of this bone to protect the organ below?");
            return false;
        }

        if (!command.PopSpeech().TryParsePercentage(builder.Account.Culture, out double hitchance) || hitchance <= 0.0)
        {
            builder.OutputHandler.Send("The hit chance must be a number greater than 0.");
            return false;
        }

        hitchance *= 100.0;

        if (_coveredOrgans.Any(x => x.Organ == organ))
        {
            using (new FMDB())
            {
                BoneOrganCoverage dbitem = FMDB.Context.BoneOrganCoverages.First(x => x.BoneId == Id && x.OrganId == organ.Id);
                dbitem.CoverageChance = hitchance;
                FMDB.Context.SaveChanges();
            }
            _coveredOrgans[_coveredOrgans.FindIndex(x => x.Organ == organ)] =
                (organ, new BodypartInternalInfo(hitchance, false, string.Empty));

            builder.OutputHandler.Send(
                $"You update the coverage chance for organ {organ.FullDescription().Colour(Telnet.Yellow)} to {(hitchance / 100.0).ToString("P3", builder).ColourValue()}.");
            return true;
        }

        using (new FMDB())
        {
            BoneOrganCoverage dbitem = new()
            {
                BoneId = Id,
                OrganId = organ.Id
            };
            FMDB.Context.BoneOrganCoverages.Add(dbitem);
            dbitem.CoverageChance = hitchance;
            FMDB.Context.SaveChanges();
        }
        _coveredOrgans.Add((organ, new BodypartInternalInfo(hitchance, false, string.Empty)));

        builder.OutputHandler.Send(
            $"The {FullDescription().Colour(Telnet.Yellow)} bone will now cover the {organ.FullDescription().Colour(Telnet.Yellow)} organ {(hitchance / 100.0).ToString("P3", builder).ColourValue()} of the time.");
        return true;
    }

    #endregion
}
