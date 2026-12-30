#nullable enable

using MudSharp.Character;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Magic;
using MudSharp.RPG.Checks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	private IEnumerable<string> ExerciseInstructions(Scale scale, ICharacter actor)
	{
		if (scale.Rules.Devotion is not { } service ||
		    TryGet(scale, Id(actor), actor)?.State.Service is not { } progress) yield break;
		if (progress.AwaitingPractice.Any(id => service.Lessons.TryGetValue(id, out var lesson) &&
		                                     Permitted(actor, lesson.EligibilityProgId)))
			yield return ExerciseHint(scale);
	}

	// The first exercise needs the original. A graduate can practise using ordinary supplies alone.
	private bool CanRehearse(Scale scale, ICharacter actor, long project, ServiceLesson lesson, bool graduate)
	{
		if (!scale.Active || !scale.Applies(actor) || !ReadyParticipant(actor) ||
		    lesson.RehearsalSpellId is not { } id || _world.MagicSpells.Get(id) is not MagicSpell spell ||
		    !spell.ReadyForGame || TryGet(scale, Id(actor), actor)?.State.Service is not { } record) return false;
		return graduate
			? record.Lessons.Contains(project) && spell.HasLegacyRoute(actor)
			: record.AwaitingPractice.Contains(project) && MayStudy(scale, lesson, actor);
	}

	internal void Rehearse(Scale scale, ICharacter actor, string token)
	{
		if (scale.Rules.Devotion is not { } service ||
		    TryGet(scale, Id(actor), actor)?.State.Service is not { } progress)
			throw new ArgumentException("You have no exercise ready.");
		var vessel = actor.TargetHeldItem(token);
		foreach (var (project, lesson) in service.Lessons)
		{
			var graduate = progress.Lessons.Contains(project);
			if (!CanRehearse(scale, actor, project, lesson, graduate)) continue;
			var practice = service.Spells[lesson.RehearsalSpellId!.Value];
			if (vessel is null) throw new ArgumentException("Hold the vessel for your exercise.");
			if (practice.VesselPrototypeId is { } proto && vessel.Prototype.Id != proto) continue;
			var check = InfluenceDose.Convert(actor, vessel, practice, out var initial, rehearse: true);
			if (!check.Allowed) throw new ArgumentException(check.Reason);
			var leader = Link(actor);
			var revision = scale.Row.Revision;
			var operation = $"exercise/{Guid.NewGuid():N}";
			if (leader is null) return;
			void Finish()
			{
				try
				{
					if (scale.Row.Revision != revision || !ReferenceEquals(Link(actor), leader) ||
					    !CanRehearse(scale, actor, project, lesson, graduate) ||
					    !CompleteRehearsal(scale, actor, vessel, project, practice, graduate, initial!.OriginalContents,
						    operation))
					{
						actor.OutputHandler.Send("The exercise is interrupted. Begin again when you are ready.");
						return;
					}
				}
				catch (Exception ex) when (ServiceStorageFailure(ex))
				{
					_world.SystemMessage($"Check {operation} for #{Id(actor)} ({ex.GetType().Name}).", true);
					actor.OutputHandler.Send("The result could not be confirmed. Ask staff to check the record.");
					return;
				}

				if (!graduate) Grant(actor, lesson);
				_world.GetCheck(CheckType.ProgSkillUseCheck)
					.Check(actor, Difficulty.Normal, _world.Traits.Get(lesson.SkillId!.Value));
				actor.OutputHandler.Send(graduate
					? "You finish the exercise."
					: $"You have learned {_world.Knowledges.Get(lesson.KnowledgeId)!.Name.ColourName()}.");
			}

			actor.OutputHandler.Send($"You begin to rehearse with {vessel.HowSeen(actor)}, using one ordinary measure.");
			actor.AddEffect(new RiteAction(actor, vessel, Finish, "rehearsing a rite", "rehearsing with $1"),
				TimeSpan.FromSeconds(practice.PreparationSeconds));
			return;
		}

		throw new ArgumentException("You have no exercise ready with those supplies.");
	}

	private bool CompleteRehearsal(Scale scale, ICharacter actor, IGameItem vessel, long project,
		ServicePractice practice, bool graduate, string original, string operation)
	{
		using var environment = EnvironmentalExposureService.Changing(vessel);
		_world.SaveManager.Flush();
		if (!InfluenceDose.Convert(actor, vessel, practice, out var dose, rehearse: true).Allowed ||
		    dose!.OriginalContents != original || _store.Receipt(scale.Row.Id, operation) is not null) return false;
		var person = Get(scale, Id(actor), actor);
		Settle(scale, person, Now);
		var next = person.State.Copy();
		if (!graduate)
		{
			if (next.Service?.AwaitingPractice.Remove(project) != true) return false;
			next.Service.Lessons.Add(project);
		}

		var receipt = Receipt(scale, operation, "exercise", person.Id,
			new InfluenceAudit(operation, $"Rehearsed project #{project}."), person.Id, actor.Location.Id);
		Commit(scale, receipt, [(person, next)], dose);
		return true;
	}
}
