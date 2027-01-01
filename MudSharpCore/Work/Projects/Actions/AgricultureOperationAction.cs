using MudSharp.Database;
using MudSharp.Construction;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.Work.Agriculture;

namespace MudSharp.Work.Projects.Actions;

public class AgricultureOperationAction : BaseAction
{
	public AgricultureOperationAction(ProjectAction action, IFuturemud gameworld) : base(action, gameworld)
	{
	}

	public AgricultureOperationAction(IProjectPhase phase, IFuturemud gameworld) : base(phase, gameworld, "agriculture")
	{
		Description = "Apply an agriculture operation stored against this active project.";
		Changed = true;
	}

	public AgricultureOperationAction(AgricultureOperationAction rhs, IProjectPhase newPhase) : base(rhs, newPhase, "agriculture")
	{
	}

	protected override XElement SaveDefinition()
	{
		return new XElement("Action");
	}

	public override void CompleteAction(IActiveProject project)
	{
		using (new FMDB())
		{
			var context = FMDB.Context.AgricultureProjectContexts.Find(project.Id);
			if (context == null)
			{
				project.CharacterOwner?.OutputHandler.Send(
					"The agriculture project completed, but no agriculture context was found.");
				return;
			}

			var root = AgricultureXmlExtensions.RootOrDefault(context.Definition, "Context");
			var plotWork = root.Element("PlotWork");
			if ((bool?)plotWork?.Attribute("settled") == true) return;
			var field = Gameworld.AgricultureFields.Get(context.AgricultureFieldId);
			var operation = Gameworld.AgricultureOperations.Get(context.OperationId);
			var maintained = Gameworld.Influences?.RequiresAgricultureCheck(
				operation is null ? null : (long)operation.OperationType) == true;
			var target = ResolveTarget(context);
			if (field == null || operation == null)
			{
				if (maintained)
					throw new InvalidOperationException("The agriculture field or operation could not be resolved.");
				project.CharacterOwner?.OutputHandler.Send(
					"The agriculture project completed, but its field or operation could not be found.");
				FMDB.Context.AgricultureProjectContexts.Remove(context);
				FMDB.Context.SaveChanges();
				return;
			}

			if (maintained)
			{
				if (field.Room != project.Location)
					throw new InvalidOperationException("The agriculture field is no longer at the project site.");
				var check = InfluenceWorkChecks.Agriculture(operation, field, null, false, project.Id);
				if (!check.Allowed) throw new InvalidOperationException(check.Reason);
			}

			var actor = plotWork is null ? ResolveCompletionActor(project, context) : project.CharacterOwner;
			if (plotWork is not null && (actor is null || CharacterInstanceIdentityComparer.IdentityId(actor) != context.ActorId ||
			    field.Room != project.Location || AgriculturePlot.For(field.Profile) is null))
				throw new InvalidOperationException("The plot site or responsible character could not be verified.");
			var outcome = AgricultureProjectSkillTracker.OutcomeFor(context.Definition);
			var existingItems = new HashSet<IGameItem>(field.Room.GameItems, ReferenceEqualityComparer.Instance);
			if (field.ApplyOperation(operation, target, actor, false, outcome, out var result))
			{
				if (project.CharacterOwner is not null)
				{
					ItemOwnershipService.AssignOwner(
						field.Room.GameItems.Where(x => !existingItems.Contains(x)),
						field is MudSharp.Work.Agriculture.AgricultureField farm ? farm.ProduceOwner(project.CharacterOwner) : project.CharacterOwner);
				}
				HandleCompletionOutput(project, field.Room, result);
			}
			else
			{
				// A changed influence condition is recoverable. Other farm failures retain their normal outcome.
				if (maintained && !InfluenceWorkChecks.Agriculture(operation, field, null, false, project.Id).Allowed)
					throw new InvalidOperationException(result);
				HandleCompletionOutput(project, field.Room,
					$"The {operation.Name.ColourName()} agriculture operation could not be applied: {result}");
			}

			// Keep the scaled requirements through a checkpoint/restart. The active project owns the row.
			if (plotWork is null)
				FMDB.Context.AgricultureProjectContexts.Remove(context);
			else
			{
				plotWork.SetAttributeValue("settled", true);
				context.Definition = root.ToString();
			}

			FMDB.Context.SaveChanges();
		}
	}

	private static void HandleCompletionOutput(IActiveProject project, IRoom fieldRoom, string text)
	{
		if (project is ILocalProject localProject)
		{
			localProject.HandleAtProjectSite(text);
			return;
		}

		fieldRoom.Handle(text);
	}

	private ICharacter ResolveCompletionActor(IActiveProject project, AgricultureProjectContext context)
	{
		if (context.ActorId.HasValue)
		{
			var actor = Gameworld.TryGetCharacter(context.ActorId.Value, true);
			if (actor != null)
			{
				return actor;
			}
		}

		var worker = project.ActiveLabour.Select(x => x.Character).FirstOrDefault(x => x != null);
		return worker ?? project.CharacterOwner;
	}

	private IFrameworkItem ResolveTarget(AgricultureProjectContext context)
	{
		return (AgricultureTargetType)context.TargetType switch
		{
			AgricultureTargetType.Crop when context.TargetId.HasValue => Gameworld.AgricultureCropDefinitions.Get(context.TargetId.Value),
			AgricultureTargetType.Herd when context.TargetId.HasValue => Gameworld.AgricultureHerdDefinitions.Get(context.TargetId.Value),
			AgricultureTargetType.Woodland when context.TargetId.HasValue => Gameworld.AgricultureWoodlandDefinitions.Get(context.TargetId.Value),
			_ => null
		};
	}

	public override IProjectAction Duplicate(IProjectPhase newPhase)
	{
		return new AgricultureOperationAction(this, newPhase);
	}

	public override string Show(ICharacter actor)
	{
		var sb = new StringBuilder();
		sb.Append($"[{Name}] Agriculture Operation - {Description}");
		sb.Append(" ");
		sb.Append("Uses AgricultureProjectContext on the active project.".ColourCommand());
		return sb.ToString();
	}

	public override string ShowToPlayer(ICharacter actor)
	{
		return Description;
	}

	protected override string HelpText => $@"{base.HelpText}

This action applies the agriculture operation stored on the active project's agriculture context.";
}
