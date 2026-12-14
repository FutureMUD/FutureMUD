using MudSharp.Body;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.RPG.Knowledge;

namespace MudSharp.Health.Surgery;

public abstract class BodypartSpecificSurgicalProcedure : SurgicalProcedure
{
    protected BodypartSpecificSurgicalProcedure(MudSharp.Models.SurgicalProcedure procedure, IFuturemud gameworld) : base(
        procedure, gameworld)
    {
    }

    public BodypartSpecificSurgicalProcedure(IFuturemud gameworld, string name, string gerund, IBodyPrototype body, string school, IKnowledge knowledge) : base(gameworld, name, gerund, body, school, knowledge)
    {
    }

    private List<IBodypart> _targetedParts = new();
    private bool _targetPartsForbidden;

    public override bool IsPermissibleBodypart(IBodypart bodypart)
    {
        return MatchesPermissableBodypart(_targetedParts, _targetPartsForbidden, bodypart);
    }

    // Commands supply keywords. Clinical services can already have resolved a
    // particular part. Its diagnostic ToString() is not a bodypart selector.
    protected static IBodypart ResolveSingleBodypart(ICharacter patient, object[] arguments)
    {
        return arguments.FirstOrDefault() switch
        {
            IBodypart part => patient.Body.Bodyparts.Contains(part) ? part : null,
            string keyword => patient.Body.GetTargetBodypart(keyword),
            _ => null
        };
    }

    // A hospital already knows the exact device. Never turn that reference back
    // into an ordinal in a changing collection of similar implants.
    protected static object[] ResolveImplantArguments(ICharacter surgeon, ICharacter patient, object[] arguments,
        int count)
    {
        var result = new object[count];
        if (arguments.Length != count)
        {
            return result;
        }

        for (var i = 0; i < count; i += 2)
        {
            var part = ResolveSingleBodypart(patient, [arguments[i]]);
            if (part is null)
            {
                continue;
            }

            var candidates = patient.Body.Implants
                .Where(x => x.TargetBodypart == part ||
                            x.TargetBodypart is IOrganProto organ && part.Organs.Contains(organ))
                .Select(x => x.Parent);
            result[i] = arguments[i + 1] is IGameItem selected
                ? candidates.FirstOrDefault(x => ReferenceEquals(x, selected))
                : candidates.GetFromItemListByKeyword(arguments[i + 1].ToString(), surgeon);
            result[i + 1] = part;
        }

        return result;
    }

    protected bool IsPermissableBodypart(IBodypart bodypart)
    {
        return IsPermissibleBodypart(bodypart);
    }

    public override bool RequiresTargetBodypartExposure => Phases.Any(x =>
        ExpandSpecialPhaseActionTexts(x.PhaseSpecialEffects).Any(y => y.EqualTo("exposed")));

    public override string BodypartTargetingDescription =>
        DescribeBodypartRestrictions(_targetedParts, _targetPartsForbidden);

    internal static string DescribeBodypartRestrictions(IEnumerable<IBodypart> targetedParts,
        bool targetPartsForbidden)
    {
        var descriptions = targetedParts
                           .Select(x => x.FullDescription())
                           .OrderBy(x => x)
                           .ToList();
        if (!descriptions.Any())
        {
            return targetPartsForbidden
                ? "Any bodypart"
                : "No bodyparts (the procedure cannot currently be performed)";
        }

        return targetPartsForbidden
            ? $"Any bodypart except {descriptions.ListToString()}"
            : $"Only {descriptions.ListToString()}";
    }

    internal static bool MatchesPermissableBodypart(IEnumerable<IBodypart> targetedParts, bool targetPartsForbidden,
        IBodypart bodypart)
    {
        if (targetPartsForbidden)
        {
            return !targetedParts.Any(x => bodypart.CountsAs(x));
        }

        return targetedParts.Any(x => bodypart.CountsAs(x));
    }

    protected override string SaveDefinition()
    {
        return new XElement("Definition",
            new XElement("Parts",
                new XAttribute("forbidden", _targetPartsForbidden),
                from part in _targetedParts
                select new XElement("Part", part.Id)
            )
        ).ToString();
    }

    protected override void LoadFromDB(MudSharp.Models.SurgicalProcedure procedure)
    {
        base.LoadFromDB(procedure);
        if (!string.IsNullOrEmpty(procedure.Definition))
        {
            XElement root = XElement.Parse(procedure.Definition);
            XElement partsElement = root.Element("Parts");
            if (partsElement.Attribute("forbidden")?.Value.EqualTo("true") ?? false)
            {
                _targetPartsForbidden = true;
            }

            foreach (XElement part in partsElement.Elements())
            {
                IBodypart gPart = Gameworld.BodypartPrototypes.Get(long.Parse(part.Value));
                if (gPart != null)
                {
                    _targetedParts.Add(gPart);
                }
            }
        }
        else
        {
            _targetPartsForbidden = true;
        }
    }

    protected override string AdditionalHelpText => @"	#3forbidden#0 - toggles whether the parts list is opt-in or opt-out
	#3part <which>#0 - toggles a part being a part of the list";

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "target":
            case "part":
            case "parts":
            case "targetpart":
            case "targetparts":
                return BuildingCommandTargetPart(actor, command);
            case "forbidden":
                return BuildingCommandForbidden(actor, command);
        }
        return base.BuildingCommand(actor, command.GetUndo());
    }

    private bool BuildingCommandForbidden(ICharacter actor, StringStack command)
    {
        _targetPartsForbidden = !_targetPartsForbidden;
        Changed = true;
        if (_targetPartsForbidden)
        {
            actor.OutputHandler.Send("The list of bodyparts for this surgery is now a list of parts which are forbidden to be targeted.");
        }
        else
        {
            actor.OutputHandler.Send("The list of bodyparts for this surgery is now an exclusive list of parts that can be targeted by this surgery.");
        }
        return true;
    }

    private bool BuildingCommandTargetPart(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"Which bodypart do you want to {(_targetPartsForbidden ? "forbid" : "permit")}?");
            return false;
        }

        IBodypart part = TargetBodyType.AllBodyparts.GetBodypartByName(command.SafeRemainingArgument);
        if (part is null)
        {
            actor.OutputHandler.Send($"The {TargetBodyType.Name.ColourValue()} body has no such bodypart.");
            return false;
        }

        if (_targetedParts.Contains(part))
        {
            _targetedParts.Remove(part);
            if (_targetPartsForbidden)
            {
                actor.OutputHandler.Send($"The {part.FullDescription().ColourValue()} part is no longer forbidden from being targeted by this surgery.");
            }
            else
            {
                actor.OutputHandler.Send($"The {part.FullDescription().ColourValue()} part is no longer permitted to be targeted by this surgery.");
            }
        }
        else
        {
            _targetedParts.Add(part);
            if (_targetPartsForbidden)
            {
                actor.OutputHandler.Send($"The {part.FullDescription().ColourValue()} part is now forbidden from being targeted by this surgery.");
            }
            else
            {
                actor.OutputHandler.Send($"The {part.FullDescription().ColourValue()} part is now permitted to be targeted by this surgery.");
            }
        }

        Changed = true;
        return true;
    }

    protected override bool BuildingCommandPhaseSpecial(ICharacter actor, StringStack command, SurgicalProcedurePhase phase)
    {
        if (command.PeekSpeech().EqualTo("exposed"))
        {
            AppendPhaseSpecialAction(phase, "exposed");
            Changed = true;
            actor.OutputHandler.Send($"This phase will now check whether the bodypart is uncovered, and stop if not true.");
            return true;
        }
        return base.BuildingCommandPhaseSpecial(actor, command, phase);
    }

    protected override string SpecialActionText => $@"{base.SpecialActionText}
	#Cexposed#0 - checks whether the target bodypart is uncovered, and stops if not";

    protected override (Func<ICharacter, ICharacter, object[], bool>, Func<ICharacter, ICharacter, object[], string>, string)
        GetSpecialPhaseAction(string actionText)
	{
		if (actionText.EqualTo("exposed"))
		{
			return ExposedPhaseSpecialAction();
		}

		return base.GetSpecialPhaseAction(actionText);
	}

	public abstract IBodypart GetTargetBodypart(object[] parameters);

	public override IBodypart TargetBodypart(ICharacter surgeon, ICharacter patient,
		params object[] additionalArguments)
	{
		return GetTargetBodypart(GetProcessedAdditionalArguments(surgeon, patient, additionalArguments));
	}

	internal static bool TargetBodypartIsExposed(IBody body, IBodypart bodypart)
	{
		return body.ExposedBodyparts.Any(x => x == bodypart || x.CountsAs(bodypart) || bodypart.CountsAs(x)) ||
		       body.VisiblySeveredBodyparts.Any(x => x == bodypart || x.CountsAs(bodypart) || bodypart.CountsAs(x));
	}

	private (Func<ICharacter, ICharacter, object[], bool>, Func<ICharacter, ICharacter, object[], string>, string) ExposedPhaseSpecialAction()
	{
		return ((surgeon, patient, parameters) =>
				{
					IBodypart bodypart = GetTargetBodypart(parameters);
					if (bodypart is null)
					{
						return false;
					}

					if (TargetBodypartIsExposed(patient.Body, bodypart))
					{
						return true;
					}
					return false;
				}
				,
				(surgeon, patient, parameters) =>
				{
					IBodypart bodypart = GetTargetBodypart(parameters);
					if (bodypart is null)
					{
						return "$1 does not have a valid target bodypart for this procedure.";
					}

					return
						$"$1's {bodypart.FullDescription()} is not exposed, and so the procedure cannot continue.";
				},
				"Checks part for being exposed or a severed root being visible"
			);
	}
}
