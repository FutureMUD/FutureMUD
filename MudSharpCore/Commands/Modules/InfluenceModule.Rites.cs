#nullable enable
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Magic.Powers;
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
	#3rite <scale> rehearse <held vessel>#0 - practise a studied rite with ordinary supplies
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
			// Keep historical commands as input aliases. A bound rite must follow the
			// same visibility, power, room, target and completion checks on both paths.
			var powers = actor.Gameworld.MagicPowers.OfType<MinistryPower>()
				.Where(x => x.Binds(scale.Row.Id, key)).Take(2).ToList();
			if (powers.Count > 0)
			{
				if (powers.Count != 1 || !actor.Powers.Contains(powers[0]) || !powers[0].IsVisibleTo(actor))
					throw new ArgumentException("You do not know a usable rite by that name.");
				powers[0].UseCommand(actor, powers[0].Verb, args);
				return;
			}

			PerformRite(actor, service, scale, key, args);
		});
	}

	internal static void PerformMinistryPower(ICharacter actor, MinistryPower power, StringStack args)
	{
		InfluenceAction(actor, () =>
		{
			if (actor.Gameworld.Influences is not InfluenceService service || power.BoundScale is not { Active: true } scale)
				throw new ArgumentException("That ministry is unavailable.");

			PerformRite(actor, service, scale, power.RiteKey, args, power);
		});
	}

	private static void PerformRite(ICharacter actor, InfluenceService service, InfluenceService.Scale scale,
		string key, StringStack args, MinistryPower? power = null)
	{
		var token = args.PopSpeech();
		Func<IPerceivable, bool>? powerCheck = power is null ? null : target => power.CanPerform(actor, target);
		var rite = scale.Rules.Rites.GetValueOrDefault(key);
		var echoes = power?.SnapshotEchoes(rite?.DurationSeconds ?? 0);
		if (rite is not null && InfluenceService.IsMinistry(rite))
		{
			var start = service.BeginMinistry(scale, actor, key, args.IsFinished ? token : string.Empty, powerCheck, echoes);
			if (!string.IsNullOrEmpty(start.Message)) SendInfluenceResult(actor, start);
			return;
		}
		if (key == "rehearse" && !scale.Rules.Rites.ContainsKey(key))
		{
			if (!args.IsFinished) throw new ArgumentException("Choose just one held vessel.");
			service.Rehearse(scale, actor, token);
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

		var result = service.RequestRite(scale, key, actor, patient, vessel, incident, out var request, powerCheck);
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

		void OfferEcho(string? text)
		{
			if (text is not null && service.PresentForOffer(request))
				MinistryEchoes.Emit(actor, patient, text);
		}

		void CancelOffer(string reason)
		{
			OfferEcho(echoes?.Cancel);
			actor.OutputHandler.Send(reason);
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
				OfferEcho(outcome.Success ? echoes?.End : echoes?.Cancel);
				SendInfluenceResult(patient, outcome);
				if (!self) SendInfluenceResult(actor, outcome);
			}),
			RejectAction = _ => CancelOffer("The rite was declined."),
			ExpireAction = () => CancelOffer("The offer of a rite expired.")
		}), TimeSpan.FromMinutes(1));
		OfferEcho(echoes?.Start);
	}
}
