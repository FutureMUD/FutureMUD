#nullable enable
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.RPG.Influences;
using System;
using System.Linq;

namespace MudSharp.Commands.Modules;

internal partial class InfluenceModule
{
	[PlayerCommand("Reckoning", "reckoning")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("reckoning", "Reflect privately on the signs you can feel, the protections you carry and any duties you can put right.", AutoHelp.HelpArg)]
	protected static void Reckoning(ICharacter actor, string input)
	{
		actor.OutputHandler.Send(actor.Gameworld.Influences is InfluenceService service
			? service.Personal(actor)
			: "You feel no distinct sign or outstanding obligation.");
	}

	[PlayerCommand("Rite", "rite")]
	[RequiredCharacterState(CharacterState.Able)]
	[NoMeleeCombatCommand]
	[DelayBlock("general", "You must first stop {0} before you can do that.")]
	[HelpInfo("rite", @"List your known rites or perform one here.
	#3rite <scale>#0
	#3rite <scale> <rite> me|<person> [from <held vessel>] [for <incident>]#0
	#3rite <scale> service <completed project id> for <incident>#0
	#3rite <scale> <ministry> <person or item>#0 - stay at the subject's side until the rite ends
	For an offered treatment the other participant must #3accept rite#0 within a minute. Stay together with the required instruments. Consult #3reckoning#0 privately for an obligation's reference.", AutoHelp.HelpArgOrNoArg)]
	protected static void Rite(ICharacter actor, string input)
	{
		InfluenceAction(actor, () =>
		{
			var args = new StringStack(input.RemoveFirstWord());
			var name = args.PopSpeech();
			if (actor.Gameworld.Influences is not InfluenceService service || service.Find(name) is not { Active: true } scale)
				throw new ArgumentException("You know no rites of that kind.");
			if (args.IsFinished)
			{
				actor.OutputHandler.Send(string.Join("\n", service.KnownRites(scale, actor).DefaultIfEmpty("You know no rites of that kind.")));
				return;
			}

			var key = args.PopSpeech().ToLowerInvariant();
			var token = args.PopSpeech();
			if (scale.Rules.Rites.TryGetValue(key, out var rite) && InfluenceService.IsMinistry(rite))
			{
				SendInfluenceResult(actor, service.BeginMinistry(scale, actor, key, args.IsFinished ? token : string.Empty));
				return;
			}
			if (key == "service" && long.TryParse(token, out var project))
			{
				if (!args.PopSpeech().EqualTo("for") || args.IsFinished)
					throw new ArgumentException("Specify the obligation that this completed project should address.");
				var reference = args.PopSpeech().ToLowerInvariant();
				if (!args.IsFinished) throw new ArgumentException("Choose just one obligation.");
				SendInfluenceResult(actor, service.Redeem(scale, actor, project, reference));
				return;
			}
			var patient = token.EqualTo("me") || token.EqualTo("self") ? actor : actor.TargetActor(token);
			if (patient is null) throw new ArgumentException("Choose yourself or someone present.");
			MudSharp.GameItems.IGameItem? vessel = null;
			string? incident = null;
			while (!args.IsFinished)
			{
				switch (args.PopSpeech().ToLowerInvariant())
				{
					case "from" when vessel is null:
						vessel = actor.TargetHeldItem(args.PopSpeech()) ?? throw new ArgumentException("Hold the required flask first.");
						break;
					case "for" when incident is null:
						incident = args.PopSpeech().ToLowerInvariant();
						break;
					default: throw new ArgumentException("Use from <vessel> or for <incident>.");
				}
			}

			var result = service.RequestRite(scale, key, actor, patient, vessel, incident, out var request);
			if (!result.Success || request is null)
			{
				SendInfluenceResult(actor, result);
				return;
			}

			var self = ReferenceEquals(patient, actor);
			if (self && vessel is null)
			{
				SendInfluenceResult(actor, service.Complete(request));
				return;
			}

			if (!self) actor.OutputHandler.Send($"You offer the rite to {patient.HowSeen(actor)}. {InfluenceService.DescribeRite(scale.Rules.Rites[key], actor, request.Withdrawal)}");
			var intro = self ? "Confirm the rite." : $"{actor.HowSeen(patient, true)} offers you a rite.";
			var advice = service.TreatmentPreview(request, patient);
			if (advice.Length > 0) advice = $" {advice}";
			patient.OutputHandler.Send($"{intro} {result.Message}{advice} Type {"accept rite".ColourCommand()} within a minute to proceed.");
			patient.AddEffect(new Accept(patient, new GenericProposal
			{
				DescriptionString = $"accepting the {key} rite", Keywords = ["rite", key],
				AcceptAction = _ => InfluenceAction(patient, () =>
				{
					var outcome = service.Complete(request);
					SendInfluenceResult(patient, outcome);
					if (!self) SendInfluenceResult(actor, outcome);
				}),
				RejectAction = _ => actor.OutputHandler.Send("The rite was declined."),
				ExpireAction = () => actor.OutputHandler.Send("The offer of a rite expired.")
			}), TimeSpan.FromMinutes(1));
		});
	}
}
