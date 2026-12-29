#nullable enable

using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.RPG.Knowledge;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.ConcreteTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	private sealed class Attendance
	{
		public DateTime Last;
		public DateTime Seen;
		public DateTime? Away;
		public double Hours;

		internal void Observe(DateTime now)
		{
			var elapsed = now - Last;
			if (!Away.HasValue && elapsed.TotalSeconds is > 0 and <= 5) Hours += elapsed.TotalHours;
			Away = null;
			Last = now;
		}
	}

	private readonly Dictionary<(IActiveProject Project, ICharacter Worker), Attendance> _attendance = [];

	public bool HasServed(ICharacter actor, string scale) =>
		Find(scale) is { Active: true, Rules.Devotion: not null } rule && rule.Applies(actor) &&
		TryGet(rule, Id(actor), actor)?.State.Service?.HasServed == true;

	public bool HasStudied(ICharacter actor, string scale, long projectId) =>
		Find(scale) is { Active: true, Rules.Devotion: { } service } rule && rule.Applies(actor) &&
		service.Lessons.ContainsKey(projectId) && TryGet(rule, Id(actor), actor)?.State.Service is { } record &&
		(record.AwaitingPractice.Contains(projectId) || record.Lessons.Contains(projectId));

	public bool HasStudyOutcome(long projectDefinitionId) =>
		_scales.Values.Any(x => x.Rules.Devotion?.Lessons.ContainsKey(projectDefinitionId) == true);

	private Scale? ProjectScale(long definition) => _scales.Values.FirstOrDefault(x =>
		x.Rules.Devotion is { } service &&
		(service.Shifts.ContainsKey(definition) || service.Lessons.ContainsKey(definition)));

	private InfluenceCheck CheckShift(Scale scale, ServiceShift shift, InfluenceWork work)
	{
		if (!scale.Active || !Permanent(work.Site) || !shift.RoomIds.Contains(work.Site!.Id))
			return InfluenceCheck.Refuse("There is no relief shift here.");
		if (!work.Starting) return InfluenceCheck.Pass;
		if (_world.ActiveProjects.Any(p => p.ProjectDefinition.Id == work.DefinitionId &&
		                                   p.Id != work.ActiveProjectId && p.Location == work.Site))
			return InfluenceCheck.Refuse("Join the existing relief shift.");
		var slot = Slot("shift", work.DefinitionId, work.Site.Id, shift.PeriodSeconds, Now);
		return _store.Receipt(scale.Row.Id, slot) is null
			? InfluenceCheck.Pass
			: InfluenceCheck.Refuse("Relief has already arrived for this shift.");
	}

	private bool MayStudy(Scale scale, ServiceLesson lesson, ICharacter worker)
	{
		if (!Permitted(worker, lesson.EligibilityProgId)) return false;
		if (lesson.SourceItems.Length > 0 && !lesson.SourceItems.Any(id =>
			    (_world.Items.Get(id) ?? worker.Body.HeldItems.FirstOrDefault(item => item.Id == id)) is
				    { Deleted: false, Destroyed: false } source && worker.CanReachItem(source).Truth)) return false;
		return !lesson.RequiresService || HasServed(worker, scale.Row.Name) ||
		       lesson.AlternativeProgId.HasValue && Permitted(worker, lesson.AlternativeProgId);
	}

	private bool PresentForWork(Scale scale, IActiveProject project, ICharacter worker)
	{
		if (!scale.Active || !worker.IsPlayerCharacter || worker.IsGuest || worker.State.IsDead() ||
		    !scale.Applies(worker) || worker.Location is null || !ReferenceEquals(worker.CurrentProject.Project, project) ||
		    worker.CurrentProject.Labour is not { } task || project.LabourPaymentRateFor(task) != 0) return false;
		var id = project.ProjectDefinition.Id;
		scale.Rules.Devotion!.Lessons.TryGetValue(id, out var lesson);
		var offlineStudy = lesson?.AllowOfflineStudy == true && worker.State.HasFlag(CharacterState.Stasis) &&
		                   worker.Identity.Instances.All(x => !x.IsEmbodied || x.State.HasFlag(CharacterState.Stasis));
		if (!offlineStudy && (!ReadyParticipant(worker) || worker.IsBlocked("general").Truth ||
		                      worker.Identity.FocusedInstance?.InstanceId != worker.InstanceId))
			return false;
		if (lesson is not null)
			return Id(project.CharacterOwner) == Id(worker) && MayStudy(scale, lesson, worker);
		return project is ActiveLocalProject local && local.IsAtProjectSite(worker);
	}

	// Never infer work across a restart or a long stall. Only explicitly configured private
	// study may continue in stasis. Send measured time through normal project completion and saving.
	private void TrackAttendance(DateTime now)
	{
		if (!_scales.Values.Any(x => x.Rules.Devotion is not null)) return;
		List<IActiveProject>? due = null;
		List<(IActiveProject Project, ICharacter Worker)>? abandoned = null;
		foreach (var project in _world.ActiveProjects)
		{
			if (project.CompletionInProgress || ProjectScale(project.ProjectDefinition.Id) is not { Active: true } scale)
				continue;
			foreach (var (worker, task) in project.ActiveLabour)
			{
				var key = (project, worker);
				if (!PresentForWork(scale, project, worker))
				{
					if (!scale.Rules.Devotion!.Shifts.TryGetValue(project.ProjectDefinition.Id, out var shift)) continue;
					if (!_attendance.TryGetValue(key, out var absent)) _attendance[key] = absent = new Attendance();
					absent.Seen = now;
					absent.Away ??= now;
					if (now - absent.Away.Value >= TimeSpan.FromSeconds(shift.ReleaseSeconds))
						(abandoned ??= []).Add(key);
					continue;
				}
				if (!_attendance.TryGetValue(key, out var clock)) _attendance[key] = clock = new Attendance();
				clock.Seen = now;
				clock.Observe(now);
				if (clock.Hours >= 30.0 / 3600 ||
				    clock.Hours + project.LabourProgress.GetValueOrDefault(task) >= task.TotalProgressRequired)
					(due ??= []).Add(project);
			}
		}

		foreach (var (key, clock) in _attendance.ToArray())
		{
			if (clock.Seen != now) _attendance.Remove(key);
		}

		if (abandoned is not null)
		{
			foreach (var (project, worker) in abandoned)
			{
				_attendance.Remove((project, worker));
				if (!ReferenceEquals(worker.CurrentProject.Project, project) || project.CompletionInProgress) continue;
				worker.ReleaseQueuedProjectLabourClaim(project);
				project.Leave(worker);
			}
		}

		if (due is null) return;
		foreach (var project in due.Distinct())
		{
			if (ReferenceEquals(_world.ActiveProjects.Get(project.Id), project)) project.DoProjectsTick();
		}
	}

	public double? AttendedHours(IActiveProject project, ICharacter worker)
	{
		if (ProjectScale(project.ProjectDefinition.Id) is not { } scale) return null;
		if (!_attendance.TryGetValue((project, worker), out var clock) || !PresentForWork(scale, project, worker))
			return 0;
		var actual = clock.Hours;
		clock.Hours = 0;
		if (actual > 0 && project.Id > 0 && scale.Rules.Devotion!.Shifts.ContainsKey(project.ProjectDefinition.Id))
		{
			try
			{
				RecordShiftHours(scale, project, worker, actual);
			}
			catch (Exception ex) when (ServiceStorageFailure(ex))
			{
				_world.SystemMessage($"Check attendance on project #{project.Id} for #{Id(worker)} ({ex.GetType().Name}).", true);
				return 0;
			}
		}
		return actual;
	}

	private void RecordShiftHours(Scale scale, IActiveProject project, ICharacter worker, double actual)
	{
		// CurrentProjectHours resets on reassignment. Keep only this person's contribution to
		// unfinished relief slots, including time worked before a disconnect or a handover.
		var person = Get(scale, Id(worker), worker);
		var next = person.State.Copy();
		var service = next.Service ??= new ServiceRecord();
		foreach (var id in service.ShiftHours.Keys.Where(id => _world.ActiveProjects.Get(id) is null).ToArray())
			service.ShiftHours.Remove(id);
		// Persist proof before the project's deferred save can publish the corresponding labour.
		// If the latter was lost in a crash, only count time up to its restored progress.
		var prior = Math.Min(service.ShiftHours.GetValueOrDefault(project.Id), project.LabourProgress.Values.Sum());
		service.ShiftHours[project.Id] = prior + actual;
		_store.Commit([Row(scale, person, next)], [], []);
		person.State = next;
		Saved(scale, person);
	}

	private InfluenceCheck? FinishDevotionProject(IActiveProject project)
	{
		var id = project.ProjectDefinition.Id;
		if (ProjectScale(id) is not { } scale) return null;
		if (!scale.Active || project.Id <= 0) return InfluenceCheck.Refuse("This work needs a saved assignment.");
		var key = $"assignment/{project.Id}";
		if (_store.Receipt(scale.Row.Id, key) is not null) return InfluenceCheck.Pass;
		var service = scale.Rules.Devotion!;
		var workers = project.ActiveLabour.ToArray();
		if (workers.Length != 1 || !PresentForWork(scale, project, workers[0].Character))
			return InfluenceCheck.Refuse("The assigned worker must be present to finish.");
		var worker = workers[0].Character;
		if (service.Shifts.TryGetValue(id, out var shift))
		{
			// A late replacement may complete the work, but cannot claim a whole shift for the last seconds.
			var slot = Slot("shift", id, project.Location.Id, shift.PeriodSeconds, Now);
			var hours = Get(scale, Id(worker), worker).State.Service?.ShiftHours.GetValueOrDefault(project.Id) ?? 0;
			if (!double.IsFinite(hours)) return InfluenceCheck.Refuse("Invalid hours of work.");
			if (hours + 1e-8 < shift.MinimumHours)
			{
				if (_store.Receipt(scale.Row.Id, slot) is null)
					_store.Commit([], [], [Receipt(scale, slot, "relief", Id(worker),
						new InfluenceAudit(key, "Shared relief completed."), room: project.Location.Id),
						Receipt(scale, key, "completion", Id(worker), new InfluenceAudit(slot, "Relief closed."))]);
				return InfluenceCheck.Pass;
			}
			CompleteWork(scale, worker, slot, key, shift.Units, shift.Completion);
			return InfluenceCheck.Pass;
		}

		var lesson = service.Lessons[id];
		// The personal project belongs to this pupil. A pause or a fresh assignment resets the
		// character's current shift hours, but must preserve the project's earlier study.
		if (project.LabourProgress.Values.Sum() + 1e-8 < lesson.MinimumHours)
			return InfluenceCheck.Refuse("The study time is incomplete.");
		var person = Get(scale, Id(worker), worker);
		Settle(scale, person, Now);
		var next = person.State.Copy();
		var progress = next.Service ??= new ServiceRecord();
		if (lesson.RehearsalSpellId.HasValue) progress.AwaitingPractice.Add(id);
		else progress.Lessons.Add(id);
		var receipt = Receipt(scale, key, "lesson", person.Id,
			new InfluenceAudit(key, $"Finished study #{id}."), person.Id, worker.Location.Id);
		Commit(scale, receipt, [(person, next)]);
		if (!lesson.RehearsalSpellId.HasValue) Grant(worker, lesson);
		else if (Live(worker)) worker.OutputHandler.Send(ExerciseHint(scale));
		return InfluenceCheck.Pass;
	}

	private static string ExerciseHint(Scale scale) =>
		$"Your reading is complete. Keep the original within reach and use {($"rite {scale.Row.Name} rehearse <vessel>").ColourCommand()} to practise with one measure.";

	private void RestoreLessons(ICharacter actor)
	{
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || scale.Rules.Devotion is not { } devotion ||
			    !scale.People.TryGetValue(Id(actor), out var person) || person.State.Service is not { } service) continue;
			foreach (var id in service.Lessons)
			{
				if (devotion.Lessons.TryGetValue(id, out var lesson)) Grant(actor, lesson);
			}
		}
	}

	private void Grant(ICharacter worker, ServiceLesson lesson)
	{
		var owner = worker.Identity as ICharacter ?? worker;
		if (lesson.SkillId is { } skill && _world.Traits.Get(skill) is { } trait && !owner.HasTrait(trait))
			owner.AddTrait(trait, 1);
		var merit = _world.Merits.Get(lesson.MeritId);
		if (!owner.Merits.Contains(merit)) owner.AddMerit(merit);
		if (!Knows(owner, lesson.KnowledgeId))
			owner.AddKnowledge(new CharacterKnowledge(owner, _world.Knowledges.Get(lesson.KnowledgeId), "Study"));
	}
}
