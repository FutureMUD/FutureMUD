#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.Work.Projects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	public bool HasProjectOutcome(long projectDefinitionId) => RequiresWorkerVerification(projectDefinitionId) ||
		_scales.Values.Any(x => x.Rules.Settlements.Values.Any(s => s.ProjectId == projectDefinitionId));

	public bool RequiresWorkerVerification(long projectDefinitionId) =>
		_scales.Values.Any(x => x.Rules.Service.Values.Any(s => s.ProjectId == projectDefinitionId) ||
		                        x.Rules.Devotion?.Shifts.ContainsKey(projectDefinitionId) == true);

	private const string LabourPrefix = "labour-";
	private static string Proof(long project, long actor) => $"{LabourPrefix}{project}-{actor}";

	// A shift is evidence of work, never of physical presence. A foreman, donor or project owner
	// cannot claim the workers' service. A second body cannot generate a second completion.
	private InfluenceCheck FinishService(IActiveProject project)
	{
		var definition = project.ProjectDefinition.Id;
		var scale = _scales.Values.FirstOrDefault(x => x.Rules.Service.Values.Any(s => s.ProjectId == definition));
		if (scale is null) return InfluenceCheck.Pass;
		if (!scale.Active || project.Id <= 0 || project.Location is not { Id: > 0 } site)
			return InfluenceCheck.Refuse("Service requires an active scale and a saved local project.");
		var operation = $"work/{project.Id}";
		if (_store.Receipt(scale.Row.Id, operation) is not null) return InfluenceCheck.Pass;
		var rule = scale.Rules.Service.Values.Single(s => s.ProjectId == definition);
		var check = CheckWork(new InfluenceWork(InfluenceWorkKind.LocalProject, definition, site, ActiveProjectId: project.Id));
		if (!check.Allowed) return check;
		var next = scale.Rules.Stages[rule.Stage].Transitions![rule.Transition];
		var receipts = new List<InfluenceReceipt>
		{
			Receipt(scale, operation, "work", Id(project.CharacterOwner),
				new InfluenceAudit($"Completed local service #{project.Id}.", "Service verified."), room: site.Id)
		};
		var credited = new List<ICharacter>();
		foreach (var (actor, task) in project.ActiveLabour)
		{
			var id = Id(actor);
			if (id <= 0 || actor.IsGuest || !scale.Applies(actor) || !ReferenceEquals(actor.CurrentProject.Project, project) ||
				!ReferenceEquals(actor.CurrentProject.Labour, task) || !double.IsFinite(actor.CurrentProjectHours) ||
				actor.CurrentProjectHours < rule.MinimumHours || project.LabourPaymentRateFor(task) != 0 ||
				credited.Any(x => Id(x) == id)) continue;
			if (TryGet(scale, id, actor) is not { } person)
				return InfluenceCheck.Refuse("The service record needs review. No credits were issued.");
			var state = Projection(scale, person, Now);
			var eligible = state.Marks.Where(x => x.Value.Stage == rule.Stage).Select(x => x.Key).ToArray();
			if (eligible.Length == 0) continue;
			var credit = new WorkCredit(project.Id, rule.Stage, rule.Transition, next, eligible);
			receipts.Add(Receipt(scale, Proof(project.Id, id), "credit", id,
				new InfluenceAudit($"Project #{project.Id}, task #{task.Id}, {actor.CurrentProjectHours:R} hours.",
					"Eligible for a single obligation.", Credit: credit), id, site.Id));
			credited.Add(actor);
		}

		_store.Commit([], [], receipts);
		foreach (var actor in credited)
			actor.OutputHandler?.Send($"Your service is recorded. Consult {"reckoning".ColourCommand()} to use it.");
		return InfluenceCheck.Pass;
	}

	private IEnumerable<WorkCredit> Credits(Scale scale, long id, InfluenceState state)
	{
		if (state.Marks.Count == 0) yield break;
		var evidence = _store.Read(db => db.InfluenceReceipts.AsNoTracking()
			.Where(x => x.ScaleId == scale.Row.Id && x.Kind == "credit" && x.CharacterId == id &&
				!db.InfluenceReceipts.Any(y => y.ScaleId == x.ScaleId && y.Operation == "service/" + x.Operation))
			.Select(x => x.Details)
			.ToList());
		foreach (var details in evidence)
			if (InfluenceJson.Read<InfluenceAudit>(details).Credit is { } credit) yield return credit;
	}

	internal InfluenceResult Redeem(Scale scale, ICharacter actor, long projectId, string incident)
	{
		var id = Id(actor);
		var proof = Proof(projectId, id);
		if (!scale.Active || !scale.Applies(actor) || id <= 0 || actor.IsGuest || !Key(incident) ||
			_store.Receipt(scale.Row.Id, proof) is not { Kind: "credit" } row || row.CharacterId != id ||
			InfluenceJson.Read<InfluenceAudit>(row.Details).Credit is not { } credit || credit.Project != projectId ||
			!credit.Incidents.Contains(incident) || !scale.Rules.Stages.TryGetValue(credit.Stage, out var stage) ||
			stage.Transitions?.GetValueOrDefault(credit.Transition) != credit.Next)
			return InfluenceResult.No("You have no matching service for that obligation.");
		return Resolve(scale, actor, incident, credit.Stage, credit.Transition, proof, id,
			$"Verified work on local project #{projectId}.", verifiedWork: true);
	}
}
