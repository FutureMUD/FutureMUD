using MudSharp.Body;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.RPG.Law;
using MoreLinq;

namespace MudSharp.Health;

public static class WoundExtensions
{
    public static void ProcessPassiveWounds(this IEnumerable<IWound> wounds, IBody injuredBody = null)
		=> ProcessPassiveWounds(wounds, injuredBody, shuffle: true);

	internal static void ProcessPassiveWounds(this IEnumerable<IWound> wounds, IBody injuredBody, bool shuffle)
    {
        IEnumerable<IMortalPerceiver> parents = wounds.Select(x => x.Parent).OfType<IMortalPerceiver>().Distinct();
        List<IGameItem> itemParents = parents.OfType<IGameItem>().ToList();
        List<ICharacter> chParent = parents.OfType<ICharacter>().ToList();
        bool supressing = chParent.Any(x => x.AffectedBy<SupressWoundMessages>());
        if (supressing)
        {
            foreach (IGameItem parent in itemParents)
            {
                parent.AddEffect(new SupressWoundMessages(parent));
            }
        }

        if (supressing)
        {
            string message = chParent.SelectNotNull(x => x.CombinedEffectsOfType<SupressWoundMessages>().FirstOrDefault())
                                  .First().TargetTookWoundsEmote;
            if (message != null)
            {
                foreach (IMortalPerceiver parent in parents)
                {
                    if (parent is IGameItem item && (item.InInventoryOf != null || item.ContainedIn != null))
                    {
                        continue;
                    }

                    parent.OutputHandler.Handle(new EmoteOutput(new Emote(message, parent, parent),
                        style: OutputStyle.NoNewLine, flags: OutputFlags.SuppressObscured));
                }
            }
        }

		if (shuffle) wounds = wounds.Shuffle(Constants.Random).ToList();
        foreach (IWound wound in wounds)
        {
            if (wound == null)
            {
                throw new ArgumentException(
                    "There was a NULL value in the collection of wounds passed into ProcessPassiveWounds",
                    nameof(wounds));
            }

            if (injuredBody is not null && ReferenceEquals(wound.Parent, injuredBody.Actor))
                injuredBody.ProcessPassiveWound(wound);
            else wound.Parent.ProcessPassiveWound(wound);
            AutomaticCrimeExtensions.CheckGreviousBodilyHarmForWound(wound);
        }

        foreach (IMortalPerceiver parent in parents)
        {
            var healthOwner = injuredBody is not null && ReferenceEquals(parent, injuredBody.Actor) ? injuredBody : parent;
            healthOwner.StartHealthTick();
            using var influenceResolution = parent is ICharacter victim
                ? InfluenceInjuryFacts.EnterResolution(victim, wounds)
                : null;
            healthOwner.CheckHealthStatus();
            parent.RemoveAllEffects<SupressWoundMessages>();
        }
    }

    public static bool CanCauseOrganBleeding(this DamageType type)
    {
        switch (type)
        {
            case DamageType.Hypoxia:
            case DamageType.Necrotic:
                return false;
        }

        return true;
    }

    public static bool CanLodge(this DamageType type)
    {
        switch (type)
        {
            case DamageType.BallisticArmourPiercing:
            case DamageType.Ballistic:
            case DamageType.Chopping:
            case DamageType.Piercing:
            case DamageType.Slashing:
            case DamageType.ArmourPiercing:
                return true;
            default:
                return false;
        }
    }

    public static bool CanSever(this DamageType type)
    {
        switch (type)
        {
            case DamageType.Bite:
            case DamageType.Chopping:
            case DamageType.Claw:
            case DamageType.Slashing:
            case DamageType.Shearing:
            case DamageType.Shrapnel:
            case DamageType.Shockwave:
                return true;
            default:
                return false;
        }
    }

    public static double ApplyPainReduction(this IWound wound, ICharacter owner, double rawPain)
    {
        if (rawPain <= 0.0)
        {
            return 0.0;
        }

        List<IPainReductionEffect> effects = owner.Body.EffectsOfType<IPainReductionEffect>()
                         .Where(x => x.Applies())
                         .Where(x => x is not IPertainToBodypartEffect bodypartEffect ||
                                     bodypartEffect.AppliesTo(wound))
                         .ToList();
        if (!effects.Any())
        {
            return rawPain;
        }

        double multiplier = effects.Aggregate(1.0, (sum, x) => sum * x.PainReductionMultiplier);
        double flatReduction = effects.Sum(x => x.FlatPainReductionAmount);
        return Math.Max(0.0, rawPain * multiplier - flatReduction);
    }

    private static bool AppliesTo(this IPertainToBodypartEffect effect, IWound wound)
    {
        if (effect.Bodypart == wound.Bodypart)
        {
            return true;
        }

        if (effect.Bodypart is IExternalBodypart effectExternal)
        {
            if (wound.Bodypart is IOrganProto organ && effectExternal.Organs.Contains(organ))
            {
                return true;
            }

            if (wound.Bodypart is IBone bone && effectExternal.Bones.Contains(bone))
            {
                return true;
            }
        }

        if (wound.Bodypart is IExternalBodypart woundExternal)
        {
            if (effect.Bodypart is IOrganProto organ && woundExternal.Organs.Contains(organ))
            {
                return true;
            }

            if (effect.Bodypart is IBone bone && woundExternal.Bones.Contains(bone))
            {
                return true;
            }
        }

        return false;
    }

    public static string Describe(this PromptType type)
    {
        StringBuilder sb = new();
        if (type.HasFlag(PromptType.FullBrief))
        {
            sb.Append("Brief ");
        }
        else if (type.HasFlag(PromptType.Classic))
        {
            sb.Append("Classic ");
        }
        else
        {
            sb.Append("Full ");
        }

        if (type.HasFlag(PromptType.PositionInfo))
        {
            sb.Append("(Position)");
        }

        if (type.HasFlag(PromptType.SpeakInfo))
        {
            sb.Append("(Language)");
        }

        if (type.HasFlag(PromptType.StealthInfo))
        {
            sb.Append("(Stealth)");
        }

        return sb.ToString();
    }

    public static WoundSeverity StageUp(this WoundSeverity severity, int degrees)
    {
        int result = (int)severity + degrees;
        if (result >= (int)WoundSeverity.Horrifying)
        {
            return WoundSeverity.Horrifying;
        }

        if (result <= (int)WoundSeverity.None)
        {
            return WoundSeverity.None;
        }

        return (WoundSeverity)result;
    }

    public static WoundSeverity StageDown(this WoundSeverity severity, int degrees)
    {
        int result = (int)severity - degrees;
        if (result <= (int)WoundSeverity.None)
        {
            return WoundSeverity.None;
        }

        if (result >= (int)WoundSeverity.Horrifying)
        {
            return WoundSeverity.Horrifying;
        }

        return (WoundSeverity)result;
    }

    public static string Describe(this WoundSeverity severity)
    {
        switch (severity)
        {
            case WoundSeverity.None:
                return "Insignificant";
            case WoundSeverity.Superficial:
                return "Superficial";
            case WoundSeverity.Minor:
                return "Minor";
            case WoundSeverity.Small:
                return "Small";
            case WoundSeverity.Moderate:
                return "Moderate";
            case WoundSeverity.Severe:
                return "Severe";
            case WoundSeverity.VerySevere:
                return "Very Severe";
            case WoundSeverity.Grievous:
                return "Grievous";
            case WoundSeverity.Horrifying:
                return "Horrifying";
        }

        return "Unknown";
    }

    public static string Describe(this DamageType type)
    {
        switch (type)
        {
            case DamageType.Slashing:
                return "Slashing";
            case DamageType.Chopping:
                return "Chopping";
            case DamageType.Crushing:
                return "Crushing";
            case DamageType.Piercing:
                return "Piercing";
            case DamageType.ArmourPiercing:
                return "Armour Piercing";
            case DamageType.Ballistic:
                return "Ballistic";
            case DamageType.Burning:
                return "Burning";
            case DamageType.Freezing:
                return "Freezing";
            case DamageType.Chemical:
                return "Chemical";
            case DamageType.Shockwave:
                return "Shockwave";
            case DamageType.Claw:
                return "Claw";
            case DamageType.Bite:
                return "Bite";
            case DamageType.Electrical:
                return "Electrical";
            case DamageType.Hypoxia:
                return "Hypoxia";
            case DamageType.Cellular:
                return "Cellular";
            case DamageType.Sonic:
                return "Sonic";
            case DamageType.BallisticArmourPiercing:
                return "Ballistic Armour Piercing";
            case DamageType.Shearing:
                return "Shearing";
            case DamageType.Wrenching:
                return "Wrenching";
            case DamageType.Shrapnel:
                return "Shrapnel";
            case DamageType.Necrotic:
                return "Necrotic";
            case DamageType.Falling:
                return "Falling";
            case DamageType.Eldritch:
                return "Eldritch";
            case DamageType.Arcane:
                return "Arcane";
        }

        return "Unknown";
    }

    public static bool TryGetDamageType(string text, out DamageType damageType)
    {
        switch (text.ToLowerInvariant())
        {
            case "slashing":
                damageType = DamageType.Slashing;
                return true;
            case "chopping":
                damageType = DamageType.Chopping;
                return true;
            case "crushing":
                damageType = DamageType.Crushing;
                return true;
            case "piercing":
                damageType = DamageType.Piercing;
                return true;
            case "ballistic":
                damageType = DamageType.Ballistic;
                return true;
            case "burning":
                damageType = DamageType.Burning;
                return true;
            case "freezing":
                damageType = DamageType.Freezing;
                return true;
            case "chemical":
                damageType = DamageType.Chemical;
                return true;
            case "shockwave":
                damageType = DamageType.Shockwave;
                return true;
            case "bite":
                damageType = DamageType.Bite;
                return true;
            case "claw":
                damageType = DamageType.Claw;
                return true;
            case "electrical":
                damageType = DamageType.Electrical;
                return true;
            case "hypoxia":
            case "hypoxic":
                damageType = DamageType.Hypoxia;
                return true;
            case "cellular":
                damageType = DamageType.Cellular;
                return true;
            case "sonic":
                damageType = DamageType.Sonic;
                return true;
            case "shearing":
                damageType = DamageType.Shearing;
                return true;

            case "armourpiercing":
            case "ap":
            case "armorpiercing":
            case "armour piercing":
            case "armor piercing":
                damageType = DamageType.ArmourPiercing;
                return true;
            case "balliasticarmourpiercing":
            case "bap":
            case "balliasticarmorpiercing":
            case "balliasticarmour piercing":
            case "balliasticarmor piercing":
                damageType = DamageType.BallisticArmourPiercing;
                return true;
            case "wrenching":
            case "wrench":
                damageType = DamageType.Wrenching;
                return true;
            case "shrapnel":
                damageType = DamageType.Shrapnel;
                return true;
            case "necrotic":
            case "necrosis":
                damageType = DamageType.Necrotic;
                return true;
            case "falling":
                damageType = DamageType.Falling;
                return true;
        }

        damageType = DamageType.Ballistic;
        return false;
    }

    public static string Describe(this TreatmentType type)
    {
        switch (type)
        {
            case TreatmentType.Mend:
                return "Mending Damage";
            case TreatmentType.Repair:
                return "Repairing Damage";
            case TreatmentType.Trauma:
                return "Controlling Bleeding Trauma";
            case TreatmentType.Remove:
                return "Removing Lodged Items";
            case TreatmentType.Close:
                return "Closing Traumatic Wounds";
            case TreatmentType.Relocation:
                return "Relocating Dislocated Joints";
            case TreatmentType.Set:
                return "Setting Broken Bones";
            case TreatmentType.Clean:
                return "Cleaning Wounds";
            case TreatmentType.Antiseptic:
                return "Controlling Bacterial Infection";
            case TreatmentType.AntiInflammatory:
                return "Reducing Inflammation";
            case TreatmentType.Tend:
                return "Tending To The Wounds";
        }

        return "Unknown";
    }

    public static bool GetTreatmentType(string text, out TreatmentType treatmentType)
    {
        List<TreatmentType> treatmentTypes = Enum.GetValues(typeof(TreatmentType)).OfType<TreatmentType>().ToList();
        if (treatmentTypes.Any(x => x.Describe().Equals(text, StringComparison.InvariantCultureIgnoreCase)))
        {
            treatmentType =
                treatmentTypes.FirstOrDefault(
                    x => x.Describe().Equals(text, StringComparison.InvariantCultureIgnoreCase));
            return true;
        }

        List<Tuple<TreatmentType, string>> diffNames = treatmentTypes.Select(x => Tuple.Create(x, Enum.GetName(typeof(TreatmentType), x))).ToList();
        if (!diffNames.Any(x => x.Item2.Equals(text, StringComparison.InvariantCultureIgnoreCase)))
        {
            treatmentType = TreatmentType.None;
            return false;
        }

        treatmentType =
            diffNames.First(x => x.Item2.Equals(text, StringComparison.InvariantCultureIgnoreCase)).Item1;
        return true;
    }

    public static bool TryParseWoundSeverity(string text, out WoundSeverity severity)
    {
        List<WoundSeverity> enums = Enum.GetValues(typeof(WoundSeverity)).OfType<WoundSeverity>().ToList();
        if (enums.Any(x => x.Describe().EqualTo(text)))
        {
            severity = enums.FirstOrDefault(x => x.Describe().EqualTo(text));
            return true;
        }

        List<(WoundSeverity Value, string Name, string CamelCase)> enumsWithNames = enums.Select(x => (Value: x, Name: Enum.GetName(typeof(WoundSeverity), x),
            CamelCase: Enum.GetName(typeof(WoundSeverity), x).SplitCamelCase())).ToList();
        if (!enumsWithNames.Any(x => x.Name.EqualTo(text) || x.CamelCase.EqualTo(text)))
        {
            severity = WoundSeverity.None;
            return false;
        }

        severity = enumsWithNames.FirstOrDefault(x => x.Name.EqualTo(text) || x.CamelCase.EqualTo(text)).Value;
        return true;
    }
}
