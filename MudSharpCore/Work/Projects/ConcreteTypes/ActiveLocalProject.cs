
using MudSharp.Construction;
using System.IO;
using MudSharp.RPG.Influences;
using MudSharp.Work.Agriculture;

namespace MudSharp.Work.Projects.ConcreteTypes;

public class ActiveLocalProject : ActiveProject, ILocalProject
{
    private readonly Models.AgricultureProjectContext _initialFieldContext;

	protected ActiveLocalProject(IProject project, ICharacter owner, Models.AgricultureProjectContext fieldContext = null) : base(project, fieldContext)
    {
        _initialFieldContext = fieldContext;
        _characterOwner = owner.Identity as ICharacter ?? owner;
        _characterOwnerId = CharacterInstanceIdentityComparer.IdentityId(owner);
        Location = owner.Location;
		RoomLayer = owner.RoomLayer;
		RoutePositionMetres = RouteSpatialService.Instance.GetEffectiveLocation(owner).RoutePositionMetres;
		LocalProjectSpatialRules.ValidateLoadedSite(Location, RoomLayer, RoutePositionMetres, Id);
        Location.AddProject(this);
    }

    public ActiveLocalProject(MudSharp.Models.ActiveProject project, IFuturemud gameworld) : base(project, gameworld)
    {
        _characterOwnerId = project.CharacterId ?? 0L;
        Location = Gameworld.Rooms.Get(project.RoomId ?? 0);
		if (Location is null)
		{
			throw new InvalidDataException(
				$"Active local project #{project.Id} refers to missing room #{project.RoomId?.ToString() ?? "null"}.");
		}

		RoomLayer = (RoomLayer)project.RoomLayer;
		RoutePositionMetres = (double?)project.RoutePosition;
		LocalProjectSpatialRules.ValidateLoadedSite(Location, RoomLayer, RoutePositionMetres, project.Id);
        Location.AddProject(this);
		_initialFieldContext = project.AgricultureProjectContext;
    }

	internal static ActiveLocalProject TryCreate(IProject definition, ICharacter actor,
		Models.AgricultureProjectContext context, out string reason)
	{
		var check = InfluenceWorkChecks.Local(definition, actor.Location, actor, true);
		if (!check.Allowed)
		{
			reason = check.Reason;
			return null;
		}

		var project = new ActiveLocalProject(definition, actor, context);
		actor.Gameworld.Add(project);
		if (check.BindSite)
		{
			InfluenceCheck claim;
			try
			{
				actor.Gameworld.SaveManager.Flush();
				claim = actor.Gameworld.Influences.ClaimProject(project);
			}
			catch (Exception ex)
			{
				// The claim may already be durable. Preserve both sides for inspection.
				actor.Gameworld.SystemMessage($"Review project #{project.Id} in room #{project.Location.Id}. " +
					$"The claim could not be confirmed ({ex.GetType().Name}).", true);
				reason = "This project needs staff review before it can proceed.";
				return null;
			}
			if (!claim.Allowed)
			{
				project.Location.RemoveProject(project);
				project.Delete();
				reason = claim.Reason;
				return null;
			}
		}

		definition.OnStartProg?.Execute(project);
		reason = string.Empty;
		return project;
	}

	private string _influenceHold;

	internal bool CheckAndNotifyInfluence()
	{
		var check = CheckInfluence();
		if (check.Allowed) { _influenceHold = null; return true; }
		if (_influenceHold == check.Reason) return false;
		_influenceHold = check.Reason;
		foreach (var worker in ActiveLabour.Select(x => x.Character).DistinctBy(x => x.InstanceId))
			worker.OutputHandler.Send($"Work on {Name} is on hold. {check.Reason}");
		return false;
	}

	internal InfluenceCheck CheckPlotAccess(ICharacter actor = null)
	{
		if (PlotSizing is null) return InfluenceCheck.Pass;
		var field = Gameworld.AgricultureFields.Get(_initialFieldContext.AgricultureFieldId);
		if (field?.Room != Location || AgriculturePlot.For(field?.Profile) is null)
			return InfluenceCheck.Refuse("The original plot is no longer at this site.");
		var owner = CharacterOwner;
		if (owner is null || CharacterInstanceIdentityComparer.IdentityId(owner) != _initialFieldContext.ActorId ||
		    !AgriculturePlot.Authorised(field, owner))
			return InfluenceCheck.Refuse("The person who started this project is no longer authorised to work here.");
		if (actor is not null && !ReferenceEquals(actor, owner) && !AgriculturePlot.Authorised(field, actor))
			return InfluenceCheck.Refuse("You are not authorised to work this plot.");
		return InfluenceCheck.Pass;
	}

	internal InfluenceCheck CheckInfluence(ICharacter actor = null)
	{
		var plot = ClosingConfirmedPlot && actor is null ? InfluenceCheck.Pass : CheckPlotAccess(actor);
		if (!plot.Allowed) return plot;
		if (Gameworld.Influences is null) return InfluenceCheck.Pass;
		var local = InfluenceWorkChecks.Local(ProjectDefinition, Location, actor, false, Id);
		if (!local.Allowed) return local;
		if (Gameworld.Influences.RequiresWorkerVerification(ProjectDefinition.Id) &&
			LabourPaymentRates.Values.Any(x => x > 0))
			return InfluenceCheck.Refuse("This project requires unpaid service. Remove the labour rates to resume.");
		if (_initialFieldContext is null || !Gameworld.Influences.RequiresAgricultureCheck()) return local;

		var operation = Gameworld.AgricultureOperations.Get(_initialFieldContext.OperationId);
		if (operation is not null && !Gameworld.Influences.RequiresAgricultureCheck((long)operation.OperationType)) return local;
		var field = Gameworld.AgricultureFields.Get(_initialFieldContext.AgricultureFieldId);
		if (field is null || operation is null || field.Room != Location)
			return InfluenceCheck.Refuse("The agriculture field or operation could not be resolved.");
		return InfluenceWorkChecks.Agriculture(operation, field, actor, false, Id);
	}

	public RoomLayer RoomLayer { get; }
	public double? RoutePositionMetres { get; }
	public SpatialLocation SpatialLocation => new(Location, RoomLayer, RoutePositionMetres);

	public bool IsAtProjectSite(ICharacter character)
	{
		return LocalProjectSpatialRules.IsAtSite(SpatialLocation, character);
	}

	private IReadOnlyCollection<ICharacter> CharactersAtProjectSite()
	{
		return LocalProjectSpatialRules.CharactersAtSite(SpatialLocation);
	}

	public void HandleAtProjectSite(string text)
	{
		LocalProjectSpatialRules.HandleAtSite(SpatialLocation, text);
	}

	public override void Cancel(ICharacter actor)
	{
		if (CompletionInProgress && !CanCancelRevokedPlot)
		{
			actor.OutputHandler.Send("This project is already completing a phase.");
			return;
		}

		if (!TryRefundRemainingCash())
		{
			actor.OutputHandler.Send("The project could not refund its remaining funds. You can try cancelling again.");
			return;
		}

		// Do not run cancellation callbacks or release labour until the claim is settled.
		try
		{
			if (Gameworld.Influences?.CancelProject(this) is { Allowed: false } held)
			{
				actor.OutputHandler.Send(held.Reason);
				return;
			}
		}
		catch (Exception ex)
		{
			Gameworld.SystemMessage($"Review project #{Id} in room #{Location.Id}. " +
				$"Cancellation could not be confirmed ({ex.GetType().Name}).", true);
			actor.OutputHandler.Send("The project could not release its claim. Please request staff review.");
			return;
		}

		var locationCharacters = CharactersAtProjectSite();
		var workers = _activeLabour.Select(x => x.Character).DistinctBy(x => x.InstanceId).ToList();
		var queueParticipants = workers.Append(CharacterOwner).Where(x => x is not null).DistinctBy(x => x.InstanceId).ToList();
        actor.OutputHandler.Handle(new EmoteOutput(new Emote(
            $"@ cancel|cancels the {ProjectDefinition.Name.Colour(Telnet.Cyan)} local project.", actor, actor)));
        ProjectDefinition.OnCancelProg?.Execute(this);
        ClearWorkersFromProject();
		foreach (var worker in queueParticipants)
		{
			worker.HandleProjectQueueProjectEnd(this);
		}
        Location.RemoveProject(this);
        Delete();
		TryJoinQueuedProjectLabourFor(locationCharacters.Concat(queueParticipants));
    }

    private void ClearWorkersFromProject()
    {
        foreach ((ICharacter character, _) in _activeLabour.ToList())
        {
            if (character.CurrentProject.Project == this)
            {
                character.CurrentProject = (null, null);
            }
        }

        _activeLabour.Clear();
    }

    protected override bool CheckForProjectCompletion(IEnumerable<ICharacter> releasedWorkers, bool refundSettled = false)
    {
        if (!CheckInfluence().Allowed) return false;
        if (AreCurrentPhaseCompletionRequirementsMet())
        {

            IProjectPhase nextPhase =
                ProjectDefinition.Phases.ElementAtOrDefault(ProjectDefinition.Phases.ToList().IndexOf(CurrentPhase) +
                                                            1);
            if (nextPhase is null && !refundSettled && !TryRefundBeforeCompletion())
            {
                return false;
            }

			if (!TryCompleteActions(nextPhase is null)) return false;
            if (nextPhase != null)
            {
				var phaseWorkers = _activeLabour.Select(x => x.Character).Concat(releasedWorkers).DistinctBy(x => x.InstanceId).ToList();
                CurrentPhase = nextPhase;
				ClearCompletion();
                _labourProgress.Clear();
                _materialProgress.Clear();
                _labourPaymentRates.Clear();
                _materialPaymentRates.Clear();
                ClearWorkersFromProject();
				foreach (var worker in phaseWorkers)
				{
					worker.HandleProjectQueuePhaseChange(this);
				}
                Changed = true;
				HandleAtProjectSite(
                    $"The {ProjectDefinition.Name.Colour(Telnet.Cyan)} local project has entered the {CurrentPhase.Name.ColourBold(Telnet.White)} phase.");
				TryJoinQueuedProjectLabourFor(CharactersAtProjectSite().Concat(phaseWorkers));
                return true;
            }

			var locationCharacters = CharactersAtProjectSite();
			var workers = _activeLabour.Select(x => x.Character).DistinctBy(x => x.InstanceId).ToList();
			var queueParticipants = workers.Concat(releasedWorkers).Append(CharacterOwner).Where(x => x is not null).DistinctBy(x => x.InstanceId).ToList();
			HandleAtProjectSite(
                $"The {ProjectDefinition.Name.Colour(Telnet.Cyan)} local project has been completed.");
            ClearWorkersFromProject();
			foreach (var worker in queueParticipants)
			{
				worker.HandleProjectQueueProjectEnd(this);
			}
            Location.RemoveProject(this);
            Delete();
			TryJoinQueuedProjectLabourFor(locationCharacters.Concat(queueParticipants));
            return true;
        }

        return false;
    }

    public override bool FulfilLabour(IProjectLabourRequirement labour, double progress)
    {
		if (CompletionInProgress || !CheckInfluence().Allowed) return false;
        _labourProgress[labour] += progress;
        Changed = true;
        if (_labourProgress[labour] >= this.RequiredLabour(labour))
        {
            _labourProgress[labour] = this.RequiredLabour(labour);
			if (AreCurrentPhaseCompletionRequirementsMet() && HasCompletionActions)
			{
				// Keep claims attached through a hold so recovery can release or resume each worker once.
				return CheckForProjectCompletion(ActiveLabour.Select(x => x.Character).ToList());
			}

            var finishingProject = FinalPhaseRequirementsMet;
            if (finishingProject && !TryRefundBeforeCompletion())
            {
                // Keep workers and their queue claims until the final close can actually proceed.
                return false;
            }
			HandleAtProjectSite(
                $"The {labour.Name.ColourValue()} labour requirement of the {ProjectDefinition.Name.Colour(Telnet.Cyan)} local project is now complete.");
            var releasedWorkers = _activeLabour.Where(x => x.Labour == labour).Select(x => x.Character).ToList();
            foreach (var ch in releasedWorkers)
            {
                ch.OutputHandler.Send(
                    $"You have finished your work on the {labour.Name.ColourValue()} task of the {ProjectDefinition.Name.Colour(Telnet.Cyan)} project in {Location.HowSeen(ch)}.");
                ch.CurrentProject = (null, null);
            }

            _activeLabour.RemoveAll(x => x.Labour == labour);
            var changedProjectState = CheckForProjectCompletion(releasedWorkers, refundSettled: finishingProject);
            if (!changedProjectState)
            {
				TryJoinQueuedProjectLabourFor(CharactersAtProjectSite().Concat(releasedWorkers));
            }

            return changedProjectState;
        }

        return false;
    }

    public override void FulfilMaterial(IProjectMaterialRequirement material, double progress)
    {
		if (CompletionInProgress || !CheckInfluence().Allowed) return;
        _materialProgress[material] += progress;
        Changed = true;
        if (_materialProgress[material] >= this.RequiredQuantity(material))
        {
            _materialProgress[material] = this.RequiredQuantity(material);
			HandleAtProjectSite(
                $"The requirement for {material.Name.ColourValue()} with the {ProjectDefinition.Name.Colour(Telnet.Cyan)} local project is now complete.");
            CheckForProjectCompletion([]);
        }
    }

    public override void Join(ICharacter actor, IProjectLabourRequirement labour)
    {
		if (CompletionInProgress) return;
		var influence = CheckInfluence(actor);
		if (!influence.Allowed) { actor.OutputHandler.Send(influence.Reason); return; }
		if (!IsAtProjectSite(actor))
		{
			actor.OutputHandler.Send("You are too far away from that local project to work on it.");
			return;
		}

        var changingRole = actor.CurrentProject.Project == this;
        AssignLabour(actor, labour);
        actor.OutputHandler.Handle(new EmoteOutput(
            new Emote(
                $"@ begin|begins working on the {labour.Name.ColourValue()} task of the {ProjectDefinition.Name.Colour(Telnet.Cyan)} local project.",
                actor, actor), flags: OutputFlags.SuppressObscured));
        if (changingRole)
        {
            TryJoinQueuedProjectLabourFor(CharactersAtProjectSite());
        }
    }

    public override void Leave(ICharacter actor)
    {
        _activeLabour.RemoveAll(x => x.Character == actor);
        actor.CurrentProject = (null, null);
        actor.OutputHandler.Handle(new EmoteOutput(new Emote(
            $"@ stop|stops all work on the {ProjectDefinition.Name.Colour(Telnet.Cyan)} local project.", actor,
            actor)));
		TryJoinQueuedProjectLabourFor(CharactersAtProjectSite().Where(x => x != actor).ToList());
    }

    protected override void DatabaseInsert(MudSharp.Models.ActiveProject project)
    {
        project.CharacterId = _characterOwnerId;
        project.RoomId = Location?.Id;
        project.AgricultureProjectContext = _initialFieldContext;
		project.RoomLayer = (int)RoomLayer;
		project.RoutePosition = RoutePositionMetres.HasValue
			? Math.Round((decimal)RoutePositionMetres.Value, 3, MidpointRounding.AwayFromZero)
			: null;
    }

    public IEnumerable<(ICharacter Character, IProjectLabourRequirement Role)> Workers => _activeLabour;

    public override string ProjectsCommandOutput(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.Append($"[{Id.ToString("N0", actor)}] ");
        sb.Append(ProjectDefinition.Name.Colour(Telnet.Cyan));
        sb.Append(" - Phase ");
        sb.Append(CurrentPhase.PhaseNumber.ToString("N0", actor).ColourValue());
        sb.Append(" - ");
		var roles = CurrentPhase.LabourRequirements.Where(x => PlotSizing is null || x.IsMandatoryForProjectCompletion);
		var remaining = roles.Sum(x => x.HoursRemaining(this));
		sb.Append($"{remaining.ToString("N2", actor).ColourValue()} hours of work remain");
        var mandatoryMaterialCompletion = MandatoryMaterialCompletionRatio();
        if (mandatoryMaterialCompletion.HasValue)
        {
            sb.Append(
                $", materials {mandatoryMaterialCompletion.Value.ToString("P0", actor).ColourValue()} complete");
        }
        if (HasSatisfiedButJoinableLabour(actor))
        {
            sb.Append(", satisfied but joinable".ColourCommand());
        }

        return sb.ToString();
    }
}
