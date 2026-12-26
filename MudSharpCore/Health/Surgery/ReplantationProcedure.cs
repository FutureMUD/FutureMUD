using MudSharp.Body;
using MudSharp.Body.Disfigurements;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;

namespace MudSharp.Health.Surgery;

public class ReplantationProcedure : BodypartSpecificSurgicalProcedure
{
    public ReplantationProcedure(MudSharp.Models.SurgicalProcedure procedure, IFuturemud gameworld) : base(procedure,
        gameworld)
    {
    }

    public ReplantationProcedure(IFuturemud gameworld, string name, string gerund, IBodyPrototype body, string school, IKnowledge knowledge) : base(gameworld, name, gerund, body, school, knowledge)
    {
    }

    public override CheckType Check => CheckType.ReplantationCheck;

    public override SurgicalProcedureType Procedure => SurgicalProcedureType.Replantation;

    public override bool RequiresInvasiveProcedureFinalisation => true;

    public override bool RequiresUnconsciousPatient => true;

    public override string DescribeProcedureGerund(ICharacter surgeon, ICharacter patient,
        params object[] additionalArguments)
    {
        ISeveredBodypart item = ((IGameItem)additionalArguments[0]).GetItemType<ISeveredBodypart>();
        IBodypart bodypart = item.RootPart;
        ILimb limb = patient.Body.GetLimbFor(bodypart);
        string replantationDescription = limb != null
            ? $"{limb.Name} at the {bodypart.FullDescription()}"
            : bodypart.FullDescription();
        return $"{ProcedureGerund} $1's {replantationDescription}";
    }

    public override string DressPhaseEmote(string emote, ICharacter surgeon, ICharacter patient,
        params object[] additionalArguments)
    {
        ISeveredBodypart item = ((IGameItem)additionalArguments[0]).GetItemType<ISeveredBodypart>();
        IBodypart part = item.RootPart;
        return string.Format(
            emote,
            part.FullDescription().ToLowerInvariant(),
            patient.Body.GetLimbFor(part)?.Name ?? part.FullDescription(),
            item.Parent.HowSeen(surgeon));
    }

    public override int DressPhaseEmoteExtraArgumentCount => 3;

    public override string DressPhaseEmoteHelpAddendum => @"	#3{0}#0 - the description of the bodypart being replanted
	#3{1}#0 - the description of the limb that the bodypart is part of
	#3{2}#0 - the item description of the severed bodypart
".SubstituteANSIColour();

    protected override IEnumerable<IEnumerable<ProgVariableTypes>> ParametersForCancelProg => new[] {
        new[]
        {
            ProgVariableTypes.Character,
            ProgVariableTypes.Character,
            ProgVariableTypes.Number,
            ProgVariableTypes.Text,
            ProgVariableTypes.Item
        },
        new[]
        {
            ProgVariableTypes.Character,
            ProgVariableTypes.Character,
            ProgVariableTypes.Text,
            ProgVariableTypes.Text,
            ProgVariableTypes.Item
        },
    };

    public override void AbortProcedure(ICharacter surgeon, ICharacter patient, Outcome result,
        params object[] additionalArguments)
    {
        // No negative consequences to being interrupted on a replantation
        ISeveredBodypart item = ((IGameItem)additionalArguments[0]).GetItemType<ISeveredBodypart>();
        surgeon.OutputHandler.Handle(
            new EmoteOutput(new Emote($"@ stop|stops {DescribeProcedureGerund(surgeon, patient, additionalArguments)}.",
                surgeon, surgeon, patient,
                item.Parent)));
        AbortProg?.Execute(surgeon, patient, result, item.RootPart.Name, item.Parent);
    }

    protected override void SilentAbortProcedure(ICharacter surgeon, ICharacter patient, Outcome result,
        params object[] additionalArguments)
    {
        ISeveredBodypart item = (ISeveredBodypart)additionalArguments[0];
        AbortProg?.Execute(surgeon, patient, result, item.RootPart.Name, item.Parent);
    }

    /// <inheritdoc />
    public override IBodypart GetTargetBodypart(object[] parameters)
    {
        return ((IGameItem)parameters[0]).GetItemType<ISeveredBodypart>().RootPart.UpstreamConnection;
    }

    public override void CompleteProcedure(ICharacter surgeon, ICharacter patient, CheckOutcome result,
        params object[] additionalArguments)
    {
        ISeveredBodypart item = ((IGameItem)additionalArguments[0]).GetItemType<ISeveredBodypart>();
        IBodypart rootPart = item.RootPart;

        if (!patient.Body.SeveredRoots.Contains(rootPart))
        {
            surgeon.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"@ stop|stops {DescribeProcedureGerund(surgeon, patient, additionalArguments)} because it is no longer a valid replantation.",
                        surgeon, surgeon, patient, item.Parent)));
            return;
        }

        if (item.Decay > DecayState.Recent)
        {
            surgeon.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"@ finish|finishes {DescribeProcedureGerund(surgeon, patient, additionalArguments)}, but the part is too heavily decayed to take, and the procedure fails.",
                        surgeon, surgeon, patient, item.Parent)));
            return;
        }

		if (patient.Body is Body.Implementations.Body body && !body.CanRestoreSeveredInfections(item))
		{
			surgeon.OutputHandler.Send("The tissue is incompatible with the recipient. The procedure stops and the tissue remains intact.".ColourError());
			return;
		}

        surgeon.OutputHandler.Handle(
            new EmoteOutput(new Emote(
                $"@ finish|finishes {DescribeProcedureGerund(surgeon, patient, additionalArguments)}.", surgeon,
                surgeon,
                patient, item.Parent)));
        CompletionProg?.Execute(surgeon, patient, result.Outcome, rootPart.Name, item);

        Difficulty difficulty = rootPart.Significant ? Difficulty.Easy : Difficulty.ExtremelyEasy;
        if (item.Decay > DecayState.Fresh)
        {
            difficulty = difficulty.StageUp(1);
        }

        if (item.OriginalCharacter != patient)
        {
            difficulty = difficulty.StageUp(3);
        }

        if (result.IsFail())
        {
            difficulty = difficulty.StageUp(result.FailureDegrees());
        }

        difficulty = difficulty.StageDown(Math.Max(0, result.SuccessDegrees() - 1));

        patient.Body.RestoreBodypart(rootPart);
        foreach (IOrganProto organ in item.Organs)
        {
            patient.Body.RestoreOrgan(organ);
        }

        foreach (IBone bone in item.Bones)
        {
            patient.Body.RestoreBodypart(bone);
        }

        foreach (ITattoo tattoo in item.Tattoos)
        {
            patient.Body.AddTattoo(tattoo);
        }

		var wounds = item.Wounds.ToList();
        foreach (IWound wound in wounds)
        {
            patient.Body.AddWound(wound);
            wound.SetNewOwner(patient);
        }

        foreach (IGameItem implant in item.Implants)
        {
            patient.Body.InstallImplant(implant.GetItemType<IImplant>());
        }

        foreach (IGameItem content in item.Contents)
        {
            content.RoomLayer = patient.RoomLayer;
            content.InsertAtSource(patient);
        }

		(patient.Body as Body.Implementations.Body)?.RestoreSeveredInfections(item, wounds);
        item.SeveredBodypartWasInstalledInABody();
        item.Parent.Delete();
        CreateMedicalFinalisationRequiredEffect(surgeon, patient, result, rootPart.UpstreamConnection,
            Difficulty.Normal);

        if (difficulty > Difficulty.Automatic)
        {
            patient.Body.AddEffect(new ReplantedBodypartsEffect(patient.Body, rootPart, difficulty),
                TimeSpan.FromSeconds(600));
        }
    }

    public override Difficulty GetProcedureDifficulty(ICharacter surgeon, ICharacter patient,
        params object[] additionalArguments)
    {
        ISeveredBodypart item = ((IGameItem)additionalArguments[0]).GetItemType<ISeveredBodypart>();
        Difficulty difficulty = Difficulty.Hard;
        if (item.OriginalCharacter != patient)
        {
            difficulty = difficulty.StageUp(2);
        }

        if (item.Decay > DecayState.Fresh)
        {
            difficulty = difficulty.StageUp(1);
        }

        // TODO - merits
        return difficulty;
    }

    protected override object[] GetProcessedAdditionalArguments(ICharacter surgeon, ICharacter patient,
        params object[] additionalArguments)
    {
        return !additionalArguments.Any()
            ? new object[] { default(IGameItem) }
            : new object[] { surgeon.TargetHeldItem(additionalArguments[0].ToString()) };
    }

    protected override List<(IGameItem Item, DesiredItemState State)> GetAdditionalInventory(ICharacter surgeon,
        ICharacter patient, object[] additionalArguments)
    {
        return new List<(IGameItem Item, DesiredItemState State)>
        {
            ((IGameItem)additionalArguments[0], DesiredItemState.Held)
        };
    }

    public override bool CanPerformProcedure(ICharacter surgeon, ICharacter patient,
        params object[] additionalArguments)
    {
        object[] args = GetProcessedAdditionalArguments(surgeon, patient, additionalArguments);
        IGameItem item = args[0] as IGameItem;

        ISeveredBodypart severItem = item?.GetItemType<ISeveredBodypart>();
        if (severItem == null)
        {
            return false;
        }
		if (severItem.OriginalBody is null) return false;

        if (severItem.OriginalBody.Prototype != patient.Body.Prototype)
        {
            return false;
        }

        if (severItem.Decay > DecayState.Recent)
        {
            return false;
        }

        if (!IsPermissableBodypart(severItem.RootPart))
        {
            return false;
        }

        double replantationPartDamageThreshold = Gameworld.GetStaticDouble("ReplantationPartDamageThreshold");
        if (severItem.Wounds.GroupBy(x => x.Bodypart).Any(x =>
                x.Sum(y => y.CurrentDamage) >=
                patient.Body.HitpointsForBodypart(x.Key) * replantationPartDamageThreshold))
        {
            return false;
        }

        IBodypart rootPart = severItem.Parts.First(x => severItem.Parts.All(y => x.UpstreamConnection != y));
        return patient.Body.SeveredRoots.Contains(rootPart) &&
               base.CanPerformProcedure(surgeon, patient, additionalArguments);
    }

    public override string WhyCannotPerformProcedure(ICharacter surgeon, ICharacter patient,
        params object[] additionalArguments)
    {
        object[] args = GetProcessedAdditionalArguments(surgeon, patient, additionalArguments);
        if (args[0] is not IGameItem item)
        {
            return "There is no such item to replant.";
        }

        ISeveredBodypart severItem = item.GetItemType<ISeveredBodypart>();
        if (severItem == null)
        {
            return $"{item.HowSeen(surgeon, true)} is not a severed bodypart and so cannot be replanted.";
        }
		if (severItem.OriginalBody is null) return "The original body of those remains can no longer be identified.";

        if (severItem.OriginalBody.Prototype != patient.Body.Prototype)
        {
            return
                $"{item.HowSeen(surgeon, true)} is too biologically incompatible with {patient.HowSeen(surgeon)}.";
        }

        if (severItem.Decay > DecayState.Recent)
        {
            return $"{item.HowSeen(surgeon, true)} is far too decayed to be successfully reattached.";
        }

        if (!IsPermissableBodypart(severItem.RootPart))
        {
            return $"This procedure is not designed to replant {severItem.RootPart.FullDescription().Pluralise()}.";
        }

        double replantationPartDamageThreshold = Gameworld.GetStaticDouble("ReplantationPartDamageThreshold");
        if (severItem.Wounds.GroupBy(x => x.Bodypart).Any(x =>
                x.Sum(y => y.CurrentDamage) >=
                patient.Body.HitpointsForBodypart(x.Key) * replantationPartDamageThreshold))
        {
            return
                $"{item.HowSeen(surgeon, true)} has parts that are too severely damaged for the replantation to succeed.";
        }

        IBodypart rootPart = severItem.Parts.First(x => severItem.Parts.All(y => x.UpstreamConnection != y));
        return !patient.Body.SeveredRoots.Contains(rootPart)
            ? $"{patient.HowSeen(surgeon, true)} is not missing any bodyparts that match {item.HowSeen(surgeon)}."
            : base.WhyCannotPerformProcedure(surgeon, patient, additionalArguments);
    }
}
