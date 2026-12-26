#nullable enable

using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Trees;
using MudSharp.Computers;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using MudSharp.Traps;

namespace MudSharp.Commands.Modules;

/// <summary>
/// Player and administrator controls for deploying and interacting with persisted trap effects.
/// Builder authoring remains on <c>traptemplate</c>; this module deliberately contains no mutable
/// template-definition logic.
/// </summary>
internal class TrapModule : Module<ICharacter>
{
	private TrapModule()
		: base("Traps")
	{
		IsNecessary = true;
	}

	public static TrapModule Instance { get; } = new();

	private const string PlayerHelpText = @"The #3trap#0 command lets you set, inspect, reveal and deal with traps. Builders author templates separately with #3traptemplate#0.

	#3traps#0 - lists the traps you know at this location
	#3trap types#0 - lists the trap templates your character knows
	#3trap inspect <item|exit|here>#0 - inspects a known trap
	#3trap lay <template> on <item|exit|here> [using <item> ...]#0 - deploys a known current mechanical trap with its required physical parts
	#3trap pointout <person> <item|exit|here>#0 - shares your knowledge of a trap
	#3trap disarm <item|exit|here>#0 - attempts to disarm a known trap
	#3trap recover <item|exit|here>#0 - dismantles a safely disarmed or spent trap
	#3trap struggle#0 - attempts to escape a trap restraint";

	private const string AdminHelpText = @"The #3trap#0 administrator command includes all player trap controls plus these immediate diagnostic and maintenance operations:

	#3trap list#0 - lists every active trap in the game, including its anchor, template, state, charges and creator
	#3trap create <template> on <item|exit|here> [using <item> ...]#0 - immediately deploys a template without player knowledge, timing or skill checks
	#3trap debug <item|exit|here>#0 - inspects a local trap whether or not it has been identified
	#3trap arm <item|exit|here>#0 - arms a local trap when its current state permits it
	#3trap trigger <item|exit|here>#0 - immediately forces a local trap to resolve
	#3trap reset <item|exit|here>#0 - ends the cooldown of a local trap with charges remaining
	#3trap reveal <item|exit|here> <character>#0 - grants a character knowledge of a local trap
	#3trap delete <item|exit|here>#0 - immediately removes a local trap and releases its components";

	private const string TrapsHelpText = @"The #3traps#0 command lists the traps your character knows at the current location.

	#3traps#0 - lists known local traps";

	[PlayerCommand("Trap", "trap")]
	[RequiredCharacterState(CharacterState.Able)]
	[HelpInfo("trap", PlayerHelpText, AutoHelp.HelpArgOrNoArg, AdminHelpText)]
	protected static void Trap(ICharacter actor, string input)
	{
		var command = new StringStack(input.RemoveFirstWord());
		switch (command.PopForSwitch())
		{
			case "list" when actor.IsAdministrator():
				ListActiveTraps(actor);
				return;
			case "types":
			case "known":
			case "templates":
				ListKnownTemplates(actor);
				return;
			case "inspect":
			case "show":
				InspectTrap(actor, command, false);
				return;
			case "lay":
			case "set":
				LayTrap(actor, command, false);
				return;
			case "pointout":
				PointOutTrap(actor, command);
				return;
			case "disarm":
				DisarmTrap(actor, command);
				return;
			case "recover":
				RecoverTrap(actor, command);
				return;
			case "struggle":
				Struggle(actor);
				return;
			case "create" when actor.IsAdministrator():
				LayTrap(actor, command, true);
				return;
			case "debug" when actor.IsAdministrator():
				InspectTrap(actor, command, true);
				return;
			case "arm" when actor.IsAdministrator():
				SetArmedState(actor, command, true);
				return;
			case "trigger" when actor.IsAdministrator():
				TriggerTrap(actor, command);
				return;
			case "reset" when actor.IsAdministrator():
				ResetTrap(actor, command);
				return;
			case "reveal" when actor.IsAdministrator():
				RevealTrap(actor, command);
				return;
			case "delete" when actor.IsAdministrator():
				DeleteTrap(actor, command);
				return;
			default:
				actor.OutputHandler.Send((actor.IsAdministrator() ? AdminHelpText : PlayerHelpText).SubstituteANSIColour());
				return;
		}
	}

	[PlayerCommand("Traps", "traps")]
	[RequiredCharacterState(CharacterState.Able)]
	[HelpInfo("traps", TrapsHelpText, AutoHelp.HelpArg)]
	protected static void Traps(ICharacter actor, string input)
	{
		var command = new StringStack(input.RemoveFirstWord());
		if (!command.IsFinished)
		{
			actor.OutputHandler.Send(TrapsHelpText.SubstituteANSIColour());
			return;
		}

		ListKnownTraps(actor);
	}

	private static bool KnowsTemplate(ICharacter actor, ITrapTemplate template)
	{
		return actor.IsAdministrator() || template.KnowledgeProg?.ExecuteBool(actor) != false;
	}

	private static void ListKnownTemplates(ICharacter actor)
	{
		var templates = actor.Gameworld.TrapTemplates
			.Where(x => x.Status == RevisionStatus.Current && x.CanSubmit() && KnowsTemplate(actor, x))
			.OrderBy(x => x.Name)
			.ToList();
		if (templates.Count == 0)
		{
			actor.Send("You do not currently know how to lay any traps.");
			return;
		}

		actor.Send(StringUtilities.GetTextTable(
			from template in templates
			select new[]
			{
				template.Id.ToString("N0", actor),
				template.Name,
				template.SourceKind.DescribeEnum(),
				template.SourceKind == TrapSourceKind.Mechanical && !template.Preassembled ? template.SetupTime.Describe(actor) : "n/a",
				template.Preassembled ? "item / prog" : template.SourceKind switch
				{
					TrapSourceKind.Mechanical => "trap lay",
					TrapSourceKind.Magical => "spell / prog",
					TrapSourceKind.Natural => "NPC / prog",
					_ => "special"
				},
				template.Triggers.Select(x => x.TriggerType.DescribeEnum()).ListToString()
			},
			new[] { "Id", "Trap", "Source", "Setup", "Deployment", "Triggers" }, actor, Telnet.Green));
	}

	private static void ListKnownTraps(ICharacter actor)
	{
		var traps = EnumerateLocalTraps(actor)
			.Where(x => x.Trap.IsKnownBy(actor))
			.ToList();
		if (!traps.Any())
		{
			actor.Send("You do not know of any traps here.");
			return;
		}

		actor.Send(StringUtilities.GetTextTable(
			from entry in traps
			select new[]
			{
				DescribeAnchor(actor, entry.Anchor, entry.Exit),
				entry.Trap.Template?.Name ?? $"orphaned template {entry.Trap.TemplateId:N0}",
				entry.Trap.State.DescribeEnum(),
				entry.Trap.RemainingCharges.ToString("N0", actor)
			},
			new[] { "Anchor", "Template", "State", "Charges" },
			actor, Telnet.Green));
	}

	private static void ListActiveTraps(ICharacter actor)
	{
		var traps = AllTraps(actor.Gameworld, activeOnly: true);
		if (!traps.Any())
		{
			actor.Send("There are no active traps in the game.");
			return;
		}

		actor.Send(StringUtilities.GetTextTable(
			from entry in traps
			let trap = entry.Trap
			let template = trap.Template
			select new[]
			{
				trap.InstanceId.ToString(),
				trap.DescribeAnchor(actor),
				template?.Name ?? $"orphaned template {trap.TemplateId:N0}r{trap.TemplateRevisionNumber:N0}",
				trap.SourceKind.DescribeEnum(),
				trap.State.DescribeEnum(),
				trap.RemainingCharges.ToString("N0", actor),
				trap.CreatorId > 0 ? trap.CreatorId.ToString("N0", actor) : "none"
			},
			new[] { "Instance", "Anchor", "Template", "Source", "State", "Charges", "Creator" },
			actor, Telnet.Green));
	}

	internal static IReadOnlyList<(IPerceivable Anchor, TrapEffect Trap)> AllTraps(IFuturemud gameworld,
		bool activeOnly = false)
	{
		var traps = AllTrapAnchors(gameworld)
			.SelectMany(anchor => anchor.EffectsOfType<TrapEffect>().Select(trap => (Anchor: anchor, Trap: trap)));
		return (activeOnly
			? traps.Where(x => x.Trap.State is not TrapState.Spent and not TrapState.Expired)
			: traps)
			.ToList();
	}

	internal static IReadOnlyList<IEffect> TrapCleanupTargets(IFuturemud gameworld) =>
		AllTrapAnchors(gameworld)
			.SelectMany(anchor => anchor.Effects)
			.Where(x => x is TrapEffect or TrapPayloadScheduleEffect or TrapResetEffect or TrapSpentCleanupEffect)
			.ToArray();

	internal static int DeleteAllTraps(IFuturemud gameworld, IReadOnlyList<IEffect> confirmed)
	{
		var current = TrapCleanupTargets(gameworld);
		if (confirmed.Count != current.Count ||
		    !current.ToHashSet(ReferenceEqualityComparer.Instance).SetEquals(confirmed)) return -1;

		// Removing a trap can itself cancel timers. Never sweep effects created by its callbacks.
		var deleted = 0;
		foreach (var effect in confirmed.OrderByDescending(x => x is TrapEffect))
		{
			if (!effect.Owner.Effects.Any(x => ReferenceEquals(x, effect))) continue;
			effect.Owner.RemoveEffect(effect, true);
			if (effect is TrapEffect) deleted++;
		}

		return deleted;
	}

	private static IReadOnlyList<IPerceivable> AllTrapAnchors(IFuturemud gameworld)
	{
		var characters = gameworld.Actors
			.Concat(gameworld.CachedActors)
			.Concat(gameworld.Characters);

		return gameworld.Rooms
			.Cast<IPerceivable>()
			.Concat(gameworld.Items)
			.Concat(characters)
			.Distinct()
			.ToList();
	}

	private static void InspectTrap(ICharacter actor, StringStack command, bool debug)
	{
		var result = FindTrap(actor, command.PopSpeech());
		if (result is null)
		{
			actor.Send("You do not see a trap on that anchor.");
			return;
		}

		var (anchor, exit, trap) = result.Value;
		if (!debug && !trap.IsKnownBy(actor))
		{
			actor.Send("You have not identified a trap there.");
			return;
		}

		var template = trap.Template;
		var sb = new StringBuilder();
		sb.AppendLine($"{DescribeAnchor(actor, anchor, exit).ColourName()} - {(template?.Name ?? "Orphaned Trap".ColourError())}");
		sb.AppendLine($"State: {trap.State.DescribeEnum().ColourValue()}  Charges: {trap.RemainingCharges.ToString("N0", actor).ColourValue()}");
		sb.AppendLine($"Source: {trap.SourceKind.DescribeEnum().ColourValue()}  Template: {trap.TemplateId.ToString("N0", actor)}r{trap.TemplateRevisionNumber.ToString("N0", actor)}");
		if (template is not null)
		{
			sb.AppendLine($"Triggers: {template.Triggers.Select(x => x.TriggerType.DescribeEnum()).ListToString()}");
			sb.AppendLine($"Payloads: {template.Payloads.Select(x => x.PayloadType.DescribeEnum()).ListToString()}");
			sb.AppendLine($"Disarm: {template.DisarmPolicy.DescribeEnum()}  Lifecycle: {template.LifecyclePolicy.DescribeEnum()}");
		}
		if (trap.Components.Any())
		{
			sb.AppendLine($"Components: {trap.Components.Select(x => $"{x.Item?.HowSeen(actor) ?? $"missing item #{x.ItemId}"} ({x.Role.DescribeEnum()})").ListToString()}");
		}

		actor.Send(sb.ToString());
	}

	private static void LayTrap(ICharacter actor, StringStack command, bool administrative)
	{
		var template = actor.Gameworld.TrapTemplates.GetByIdOrName(command.PopSpeech());
		if (template is null)
		{
			actor.Send("There is no such trap template.");
			return;
		}

		if (!administrative && template.Status != RevisionStatus.Current)
		{
			actor.Send("Only current trap template revisions can be deployed.");
			return;
		}

		if (!administrative && !KnowsTemplate(actor, template))
		{
			actor.Send("You do not know how to lay that kind of trap. Use trap types to see the traps you know.");
			return;
		}

		if (!administrative && !template.CanSubmit())
		{
			actor.Send($"That template is not ready to deploy: {template.WhyCannotSubmit()}");
			return;
		}

		if (!administrative && template.Preassembled)
		{
			actor.Send("Preassembled traps are deployed by their item or world progs.");
			return;
		}
		if (!administrative && template.SourceKind == TrapSourceKind.Natural)
		{
			actor.Send("Natural trap templates are deployed by natural NPCs or FutureProgs, not hand-set by characters.");
			return;
		}

		if (!administrative && template.SourceKind == TrapSourceKind.Magical)
		{
			actor.Send("Magical trap templates must be deployed by a spell or FutureProg, not hand-set by characters.");
			return;
		}

		var target = ResolveAnchor(actor, command);
		if (target is null)
		{
			actor.Send("You must specify a visible item, exit direction, or here as the trap anchor.");
			return;
		}
		var (anchor, exit, suppliedComponents) = target.Value;
		if (template.ClosedItemAnchor && exit is not null)
		{
			if (exit.Exit.Door?.Parent is not { } doorItem)
			{
				actor.Send("There is no door there to trap.");
				return;
			}
			anchor = doorItem;
			exit = null; // The shared door item, rather than one exit side, owns the charge.
		}
		if (template.ClosedItemAnchor && !PrepareClosedTrapAnchor(actor, anchor)) return;
		var componentCandidates = GetTrapComponentCandidates(actor, anchor, suppliedComponents);
		var bindings = MatchComponents(actor, template, componentCandidates);
		if (bindings is null)
		{
			return;
		}
		var componentItems = bindings
			.SelectNotNull(x => x?.Item)
			.Distinct()
			.ToList();
		var placementItems = template.ClosedItemAnchor ? componentItems : GetTrapPlacementItems(actor, anchor, componentItems);
		if (!CanPrepareTrapComponents(actor, placementItems, out var componentPreparationError))
		{
			actor.Send(componentPreparationError);
			return;
		}
		if (template.SourceKind == TrapSourceKind.Mechanical &&
		    template.Triggers.Any(x => x.TriggerType == TrapTriggerType.Signal) &&
		    !bindings.Any(x => x.Role.HasFlag(TrapComponentRole.Trigger) &&
		                       x.Item?.GetItemTypes<ISignalSourceComponent>().Any() == true))
		{
			actor.Send("A signal trigger requires one of the matched trigger components to expose an automation signal source.");
			return;
		}
		if (template.SourceKind == TrapSourceKind.Mechanical &&
		    template.Payloads.Any(x => x.PayloadType == TrapPayloadType.DetonateItem) &&
		    !bindings.Any(x => x.Role.HasFlag(TrapComponentRole.Payload) && x.Item?.GetItemType<IDetonatable>() is not null))
		{
			actor.Send("A detonation payload requires one of the matched payload components to be an explosive item.");
			return;
		}
		if (template.SourceKind == TrapSourceKind.Mechanical &&
		    template.Payloads.Any(x => x.PayloadType == TrapPayloadType.EmitSignal &&
		                               (!x.Parameters.TryGetValue("targetitem", out var targetText) || targetText == "0")) &&
		    !bindings.Any(x => x.Role.HasFlag(TrapComponentRole.Payload) && x.Item?.Components.OfType<ISignalSink>().Any() == true))
		{
			actor.Send("A signal payload without an explicit target item requires a matched payload component with an automation signal sink.");
			return;
		}

		if (!TrapEffect.IsValidAnchor(template, anchor))
		{
			actor.Send("Proximity traps require an item, character, or other real spatial anchor. Use a room-entry trigger for a here trap.");
			return;
		}

		if (anchor.EffectsOfType<TrapEffect>()
		    .Any(x => x.State is not TrapState.Spent and not TrapState.Expired && SameBinding(x, exit)))
		{
			actor.Send("That anchor already has an active trap.");
			return;
		}

		void Complete(IPerceivable _)
		{
			if (!AnchorStillAvailable(actor, anchor, exit) ||
			    !CanPrepareTrapComponents(actor, placementItems, out componentPreparationError) ||
			    anchor.EffectsOfType<TrapEffect>()
			    .Any(x => x.State is not TrapState.Spent and not TrapState.Expired && SameBinding(x, exit)))
			{
				actor.Send(string.IsNullOrEmpty(componentPreparationError)
					? "You can no longer finish setting that trap there."
					: $"You can no longer finish setting that trap: {componentPreparationError}");
				return;
			}

			if (!administrative)
			{
				if (template.ClosedItemAnchor && !PrepareClosedTrapAnchor(actor, anchor)) return;
				var success = template.SetupProg is { } setupProg
					? setupProg.ExecuteBool(actor, anchor, componentItems)
					: actor.Gameworld.GetCheck(CheckType.SetTrapCheck).Check(actor, Difficulty.Normal, actor).Outcome.IsPass();
				if (!success)
				{
					actor.Send("You fail to set the trap without making it usable.");
					return;
				}
			}

			var componentPlan = CreateTrapComponentInventoryPlan(actor, placementItems);
			var componentResults = componentPlan.ExecuteWholePlan().ToList();
			if (componentResults.Count != placementItems.Count ||
			    componentResults.Any(x => x.ActionState != DesiredItemState.InRoom) ||
			    placementItems.Any(x => x.InInventoryOf is not null || x.ContainedIn is not null ||
			                            !ReferenceEquals(x.Location, actor.Location)))
			{
				componentPlan.FinalisePlan();
				actor.Send("You can no longer arrange those components to set the trap.");
				return;
			}
			if (!TrapEffect.TryBindComponents(template, componentItems, out var installedBindings))
			{
				componentPlan.FinalisePlan();
				actor.Send("You can no longer arrange those components to set the trap.");
				return;
			}
			componentPlan.FinalisePlanNoRestore();

			var trap = new TrapEffect(anchor, template, actor, exit, installedBindings);
			if (TrapEffect.HasTimedLifetime(template))
			{
				anchor.AddEffect(trap, template.Lifespan!.Value);
			}
			else
			{
				anchor.AddEffect(trap);
			}

			if (!administrative)
			{
				CrimeExtensions.CheckPossibleCrimeAllAuthorities(actor, CrimeTypes.BoobyTrapping, null, anchor as IGameItem,
					template.Name);
			}

			actor.Send($"You finish setting {template.Name.ColourName()} on {DescribeAnchor(actor, anchor, exit)}.");
		}

		if (administrative || template.SetupTime <= TimeSpan.Zero)
		{
			Complete(actor);
			return;
		}

		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins setting a trap.", actor)));
		actor.AddEffect(new SimpleCharacterAction(actor, Complete, "setting a trap", ["general", "movement"],
			"setting a trap"), template.SetupTime);
	}

	internal static bool PrepareClosedTrapAnchor(ICharacter actor, IPerceivable anchor)
	{
		if (anchor is not IGameItem item ||
		    !(item.IsItemType<IContainer>() || item.IsItemType<IDoor>()) ||
		    item.GetItemType<IOpenable>() is not { } openable || !actor.CanManipulateItem(item).Truth)
		{
			actor.Send("You can only set this trap on an accessible closeable container or door.");
			return false;
		}
		if (!openable.IsOpen) return true;
		if (item.IsItemType<IDoor>())
		{
			actor.Send("You must close the door first.");
			return false;
		}
		if (!actor.Body.CanClose(openable))
		{
			actor.Send("You cannot close that container to set the trap.");
			return false;
		}
		actor.Body.Close(openable, null, null);
		return !openable.IsOpen;
	}

	private static void PointOutTrap(ICharacter actor, StringStack command)
	{
		var target = actor.TargetActor(command.PopSpeech());
		if (target is null)
		{
			actor.Send("You do not see anyone by that description.");
			return;
		}

		var result = FindTrap(actor, command.PopSpeech());
		if (result is null || !result.Value.Trap.IsKnownBy(actor))
		{
			actor.Send("You have not identified a trap there.");
			return;
		}

		result.Value.Trap.MarkKnownBy(target);
		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ point|points out a trap to $0.", actor, target)));
	}

	private static void DisarmTrap(ICharacter actor, StringStack command)
	{
		var result = FindTrap(actor, command.PopSpeech());
		if (result is null)
		{
			actor.Send("You do not see a trap on that anchor.");
			return;
		}

		var (anchor, exit, trap) = result.Value;
		if (!actor.CanPerformManualAction(out var reason))
		{
			actor.Send(reason);
			return;
		}
		if (!AnchorStillAvailable(actor, anchor, exit) ||
		    anchor is IGameItem item && !actor.CanManipulateItem(item).Truth)
		{
			actor.Send("You can no longer reach that trap.");
			return;
		}

		if (!trap.IsKnownBy(actor))
		{
			actor.Send("You must first identify the trap before attempting to disarm it.");
			return;
		}

		if (trap.State != TrapState.Armed)
		{
			actor.Send($"That trap is {trap.State.DescribeEnum().ToLowerInvariant()} and cannot presently be disarmed.");
			return;
		}

		if (trap.Template?.DisarmPolicy == TrapDisarmPolicy.Impossible)
		{
			actor.Send("That trap cannot be disarmed.");
			return;
		}

		if (trap.Template?.DisarmPolicy == TrapDisarmPolicy.Dispellable)
		{
			actor.Send("That trap must be removed with a suitable dispelling spell.");
			return;
		}

		void Complete(IPerceivable _)
		{
		if (!actor.CanPerformManualAction(out var continuationReason))
		{
			actor.Send(continuationReason);
			return;
		}
		if (!AnchorStillAvailable(actor, anchor, exit) ||
		    anchor is IGameItem currentItem && !actor.CanManipulateItem(currentItem).Truth)
		{
			actor.Send("You can no longer reach that trap.");
			return;
		}

			if (!anchor.EffectsOfType<TrapEffect>().Contains(trap) || trap.State != TrapState.Armed)
			{
				actor.Send("That trap is no longer available to disarm.");
				return;
			}
			var outcome = actor.Gameworld.GetCheck(CheckType.DisarmTrapCheck).Check(actor, Difficulty.Normal, actor);
			if (outcome.Outcome.IsPass())
			{
				trap.Disarm();
				actor.Send($"You finish disarming the trap on {DescribeAnchor(actor, anchor, exit)}.");
				return;
			}

			actor.Send("You make a mistake while attempting to disarm the trap.");
			if (trap.Template?.DisarmPolicy == TrapDisarmPolicy.Risky)
			{
				trap.ForceTrigger(actor);
			}
		}

		var delay = actor.IsAdministrator() ? TimeSpan.Zero : trap.Template?.DisarmTime ?? TimeSpan.FromSeconds(10);
		if (delay <= TimeSpan.Zero)
		{
			Complete(actor);
			return;
		}
		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins carefully disarming a trap.", actor)));
		actor.AddEffect(new SimpleCharacterAction(actor, Complete, "disarming a trap", ["general", "movement"],
			"disarming a trap"), delay);
	}

	private static void RecoverTrap(ICharacter actor, StringStack command)
	{
		var result = FindTrap(actor, command.PopSpeech());
		if (result is null || result.Value.Trap.State is not (TrapState.Disarmed or TrapState.Spent))
		{
			actor.Send("There is no disarmed or spent trap there to recover.");
			return;
		}

		var (anchor, exit, trap) = result.Value;
		if (!actor.CanPerformManualAction(out var reason))
		{
			actor.Send(reason);
			return;
		}
		if (!AnchorStillAvailable(actor, anchor, exit) ||
		    anchor is IGameItem item && !actor.CanManipulateItem(item).Truth)
		{
			actor.Send("You can no longer reach that trap.");
			return;
		}

		void Complete(IPerceivable _)
		{
		if (!actor.CanPerformManualAction(out var continuationReason))
		{
			actor.Send(continuationReason);
			return;
		}
		if (!AnchorStillAvailable(actor, anchor, exit) ||
		    anchor is IGameItem currentItem && !actor.CanManipulateItem(currentItem).Truth)
		{
			actor.Send("You can no longer reach that trap.");
			return;
		}

			if (!anchor.EffectsOfType<TrapEffect>().Contains(trap) || trap.State is not (TrapState.Disarmed or TrapState.Spent))
			{
				actor.Send("That disarmed trap is no longer available to recover.");
				return;
			}
			var wasSpent = trap.State == TrapState.Spent;
			var recovered = trap.RecoverAndRemove(actor, wasSpent);
			actor.Send($"You dismantle the {(wasSpent ? "spent" : "disarmed")} trap from {DescribeAnchor(actor, anchor, exit)}.");
			foreach (var result in recovered)
			{
				actor.Send(result.Recovered
					? $"You recover {result.Description}."
					: $"{result.Description} breaks beyond recovery during dismantling.");
			}
		}
		var delay = actor.IsAdministrator() ? TimeSpan.Zero : trap.Template?.RecoveryTime ?? TimeSpan.FromSeconds(5);
		if (delay <= TimeSpan.Zero)
		{
			Complete(actor);
			return;
		}
		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins recovering a disarmed trap.", actor)));
		actor.AddEffect(new SimpleCharacterAction(actor, Complete, "recovering a trap", ["general", "movement"],
			"recovering a trap"), delay);
	}

	private static void Struggle(ICharacter actor)
	{
		var restraint = actor.EffectsOfType<TrapRestraintEffect>().FirstOrDefault();
		if (restraint is null)
		{
			actor.Send("You are not currently restrained by a trap.");
			return;
		}

		var outcome = actor.Gameworld.GetCheck(CheckType.EscapeTrapCheck).Check(actor, Difficulty.Normal, actor);
		if (!outcome.Outcome.IsPass())
		{
			actor.Send("You struggle against the trap but cannot get free.");
			return;
		}

		actor.RemoveEffect(restraint, true);
		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ struggle|struggles free of a trap.", actor)));
	}

	private static void SetArmedState(ICharacter actor, StringStack command, bool armed)
	{
		var result = FindTrap(actor, command.PopSpeech());
		if (result is null)
		{
			actor.Send("You do not see a trap on that anchor.");
			return;
		}

		if (!armed)
		{
			result.Value.Trap.Disarm();
		}
		else if (!result.Value.Trap.Arm())
		{
			actor.Send("That trap cannot be armed in its current state.");
			return;
		}

		actor.Send($"That trap is now {(armed ? "armed" : "disarmed").ColourValue()}.");
	}

	private static void TriggerTrap(ICharacter actor, StringStack command)
	{
		var result = FindTrap(actor, command.PopSpeech());
		if (result is null)
		{
			actor.Send("You do not see a trap on that anchor.");
			return;
		}

		if (!result.Value.Trap.ForceTrigger(actor))
		{
			actor.Send("The trap did not trigger. It may need arming.");
			return;
		}

		actor.Send("You force the trap to trigger.");
	}

	private static void ResetTrap(ICharacter actor, StringStack command)
	{
		var result = FindTrap(actor, command.PopSpeech());
		if (result is null)
		{
			actor.Send("You do not see a trap on that anchor.");
			return;
		}

		if (!result.Value.Trap.ResetAfterCooldown())
		{
			actor.Send("That trap is not currently cooling down with charges remaining.");
			return;
		}
		actor.Send("You reset the trap cooldown.");
	}

	private static void RevealTrap(ICharacter actor, StringStack command)
	{
		var result = FindTrap(actor, command.PopSpeech());
		var target = actor.TargetActor(command.PopSpeech());
		if (result is null || target is null)
		{
			actor.Send("Use trap reveal <item|here> <character>.");
			return;
		}

		result.Value.Trap.MarkKnownBy(target);
		actor.Send($"You reveal that trap to {target.HowSeen(actor)}.");
	}

	private static void DeleteTrap(ICharacter actor, StringStack command)
	{
		var result = FindTrap(actor, command.PopSpeech());
		if (result is null)
		{
			actor.Send("You do not see a trap on that anchor.");
			return;
		}

		result.Value.Anchor.RemoveEffect(result.Value.Trap, true);
		actor.Send("You delete the trap.");
	}

	private static List<TrapComponentBinding>? MatchComponents(ICharacter actor, ITrapTemplate template,
		IReadOnlyList<IGameItem> candidates)
	{
		if (!TrapEffect.TryBindComponents(template, candidates, out var bindings))
		{
			var needs = template.ComponentRequirements
				.Select(x => $"{x.Role.DescribeEnum()} item tagged {(x.Tag?.Name ?? $"missing tag #{x.TagId}")}")
				.ListToString();
			var supplied = candidates.Any()
				? candidates.Select(x => $"{x.HowSeen(actor)} [#{x.Id.ToString("N0", actor)}]").ListToString()
				: "no physical items";
			actor.Send($"The selected components ({supplied}) do not satisfy the template's physical requirements. It needs {needs}. One item may satisfy a trigger and a payload requirement when it has both tags.");
			return null;
		}
		return bindings;
	}

	private static List<IGameItem> GetTrapComponentCandidates(ICharacter actor, IPerceivable anchor,
		IReadOnlyList<IGameItem> suppliedComponents)
	{
		var candidates = suppliedComponents.Any()
			? suppliedComponents.AsEnumerable()
			: actor.Body.ItemsInHands.Concat(actor.Location.LayerGameItems(actor.RoomLayer));
		return candidates
			.Append(anchor as IGameItem)
			.Where(x => x is not null)
			.Cast<IGameItem>()
			.Where(x => suppliedComponents.Any() || CanUsePhysicalTrapItem(actor, x).Truth)
			.Distinct()
			.ToList();
	}

	private static List<IGameItem> GetTrapPlacementItems(ICharacter actor, IPerceivable anchor,
		IReadOnlyList<IGameItem> componentItems)
	{
		var placementItems = componentItems.ToList();
		if (anchor is IGameItem anchorItem && actor.Body.ItemsInHands.Any(x => ReferenceEquals(x, anchorItem)))
		{
			placementItems.Add(anchorItem);
		}

		return placementItems
			.Distinct<IGameItem>(ReferenceEqualityComparer.Instance)
			.ToList();
	}

	private static bool CanPrepareTrapComponents(ICharacter actor, IReadOnlyList<IGameItem> components,
		out string error)
	{
		var accessFailures = components
			.Select(x => CanUsePhysicalTrapItem(actor, x))
			.Where(x => !x.Truth)
			.ToList();
		if (accessFailures.Any())
		{
			error = accessFailures[0].Message;
			return false;
		}

		var plan = CreateTrapComponentInventoryPlan(actor, components);
		var feasible = plan.PlanIsFeasible();
		plan.FinalisePlanNoRestore();
		if (feasible == InventoryPlanFeasibility.Feasible)
		{
			error = string.Empty;
			return true;
		}

		error = "You cannot arrange those components to set the trap.";
		return false;
	}

	private static IInventoryPlan CreateTrapComponentInventoryPlan(ICharacter actor,
		IReadOnlyList<IGameItem> components)
	{
		return new InventoryPlanTemplate(actor.Gameworld,
			components.Select(item => new InventoryPlanActionDrop(actor.Gameworld, 0, 0,
				x => ReferenceEquals(x, item), null)
			{
				ItemsAlreadyInPlaceOverrideFitnessScore = true,
				OriginalReference = item
			})).CreatePlan(actor);
	}

	private static (bool Truth, string Message) CanUsePhysicalTrapItem(ICharacter actor, IGameItem item)
	{
		if (item.Id <= 0 || item.Deleted)
		{
			return (false, "Every physical trap component must be a persistent item.");
		}

		if (item.EffectsOfType<TrapComponentReservationEffect>().Any())
		{
			return (false, $"{item.HowSeen(actor, true)} is already installed as part of another trap.");
		}

		var heldByActor = actor.Body.ItemsInHands.Any(x => ReferenceEquals(x, item));
		var looseInRoom = item.InInventoryOf is null && item.ContainedIn is null &&
		                  ReferenceEquals(item.Location, actor.Location);
		if (!heldByActor && !looseInRoom)
		{
			return (false,
				$"You must be holding {item.HowSeen(actor, true)}, or it must be loose in your current location, to install it in a trap.");
		}

		var (canManipulate, manipulationError) = actor.CanManipulateItem(item);
		if (!canManipulate)
		{
			return (false, manipulationError);
		}

		if (heldByActor && !actor.Body.CanDrop(item, 0))
		{
			return (false, actor.Body.WhyCannotDrop(item, 0));
		}

		return (true, string.Empty);
	}

	private static (IPerceivable Anchor, IRoomExit? Exit, List<IGameItem> Components)? ResolveAnchor(ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			return null;
		}

		var preposition = command.PopForSwitch();
		if (preposition == "here")
		{
			return ParseSuppliedComponents(actor, command, actor.Location, null);
		}

		if (preposition != "on")
		{
			var legacy = ResolveAnchorText(actor, preposition);
			return legacy is null ? null : ParseSuppliedComponents(actor, command, legacy.Value.Anchor, legacy.Value.Exit);
		}

		var targetText = command.PopSpeech();
		var target = ResolveAnchorText(actor, targetText);
		return target is null ? null : ParseSuppliedComponents(actor, command, target.Value.Anchor, target.Value.Exit);
	}

	private static (IPerceivable Anchor, IRoomExit? Exit, List<IGameItem> Components)? ParseSuppliedComponents(
		ICharacter actor, StringStack command, IPerceivable anchor, IRoomExit? exit)
	{
		var components = new List<IGameItem>();
		while (!command.IsFinished)
		{
			if (command.PopForSwitch() != "using" || command.IsFinished)
			{
				return null;
			}
			var item = actor.TargetLocalOrHeldItem(command.PopSpeech());
			if (item is null)
			{
				return null;
			}
			components.Add(item);
		}
		return (anchor, exit, components);
	}

	private static (IPerceivable Anchor, IRoomExit? Exit)? ResolveAnchorText(ICharacter actor, string text)
	{
		if (text.EqualTo("here"))
		{
			return (actor.Location, null);
		}

		var exit = actor.Location.GetExitKeyword(text, actor);
		if (exit is not null)
		{
			return (actor.Location, exit);
		}

		var item = actor.TargetLocalOrHeldItem(text);
		return item is null ? null : (item, null);
	}

	private static (IPerceivable Anchor, IRoomExit? Exit, TrapEffect Trap)? FindTrap(ICharacter actor, string anchorText)
	{
		if (anchorText.EqualTo("here"))
		{
			var cellTrap = actor.Location.EffectsOfType<TrapEffect>().FirstOrDefault(x => !x.BoundExitId.HasValue);
			return cellTrap is null ? null : (actor.Location, null, cellTrap);
		}

		var exit = actor.Location.GetExitKeyword(anchorText, actor);
		if (exit is not null)
		{
			var doorTrap = exit.Exit.Door?.Parent.EffectsOfType<TrapEffect>().FirstOrDefault();
			if (doorTrap is not null) return (exit.Exit.Door!.Parent, null, doorTrap);
			var exitTrap = actor.Location.EffectsOfType<TrapEffect>()
				.FirstOrDefault(x => x.MatchesExit(exit));
			if (exitTrap is not null)
			{
				return (actor.Location, exit, exitTrap);
			}

			var boundItemTrap = actor.Location.LayerGameItems(actor.RoomLayer)
				.SelectMany(x => x.EffectsOfType<TrapEffect>().Select(trap => (Item: x, Trap: trap)))
				.FirstOrDefault(x => x.Trap.MatchesExit(exit));
			return boundItemTrap.Trap is null ? null : (boundItemTrap.Item, exit, boundItemTrap.Trap);
		}

		var item = actor.TargetItem(anchorText);
		var itemTrap = item?.EffectsOfType<TrapEffect>().FirstOrDefault();
		return itemTrap is null || item is null ? null : (item, null, itemTrap);
	}

	private static IEnumerable<(IPerceivable Anchor, IRoomExit? Exit, TrapEffect Trap)> EnumerateLocalTraps(ICharacter actor)
	{
		foreach (var trap in actor.Location.EffectsOfType<TrapEffect>())
		{
			var exit = trap.BoundExitId.HasValue
				? actor.Location.ExitsFor(actor, true).FirstOrDefault(trap.MatchesExit)
				: null;
			yield return (actor.Location, exit, trap);
		}

		foreach (var item in actor.Location.LayerGameItems(actor.RoomLayer))
		{
			foreach (var trap in item.EffectsOfType<TrapEffect>())
			{
				yield return (item, null, trap);
			}
		}
	}

	private static bool SameBinding(TrapEffect trap, IRoomExit? exit) => exit is null
		? !trap.BoundExitId.HasValue
		: trap.MatchesExit(exit);

	internal static bool AnchorStillAvailable(ICharacter actor, IPerceivable anchor, IRoomExit? exit)
	{
		if (exit is not null)
		{
			return (ReferenceEquals(actor.Location, anchor) || ReferenceEquals(anchor.Location, actor.Location)) &&
			       actor.Location.ExitsFor(actor, true)
				.Any(x => x.Exit.Id == exit.Exit.Id && x.Origin.Id == exit.Origin.Id);
		}

		return ReferenceEquals(anchor, actor.Location) || ReferenceEquals(anchor.Location, actor.Location) ||
		       anchor is IGameItem item && (actor.Body.ItemsInHands.Any(x => ReferenceEquals(x, item)) ||
		           item.GetItemType<IDoor>()?.InstalledExit is { } installed &&
		           actor.Location.ExitsFor(actor, true).Any(x => ReferenceEquals(x.Exit, installed)));
	}

	private static string DescribeAnchor(ICharacter actor, IPerceivable anchor, IRoomExit? exit) => exit is null
		? anchor.HowSeen(actor)
		: anchor is IGameItem
			? $"{anchor.HowSeen(actor)} at {exit.OutboundDirectionDescription} exit"
			: $"{exit.OutboundDirectionDescription} exit";
}
