using System.Text.Json;
using System.Text.Json.Serialization;
using MudSharp.Construction;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Work.Crafts;

#nullable enable

namespace MudSharp.Economy.Employment;

internal static class EmploymentCraftService
{
	private const string LegacyCraftPayloadPrefix = "craft-v1";
	private const string CraftPayloadVersion = "craft-v2";
	private const string CraftStationPayloadVersion = "craft-station-v1";
	private const string CraftReservationDurationMinutesSetting = "EmploymentCraftReservationDurationMinutes";
	private const string CraftStationCapacitySetting = "EmploymentCraftStationReservationCapacity";
	private const double DefaultReservationDurationMinutes = 30.0;
	private static readonly JsonSerializerOptions CraftStateJsonOptions = new()
	{
		PropertyNameCaseInsensitive = true
	};

	public static bool CanStartCraft(EmploymentTaskContext context, string craftSelector, ICharacter actor,
		out string reason)
	{
		if (!TryResolveCraft(actor, craftSelector, out var craft, out reason))
		{
			return false;
		}

		if (!ValidateStationAccess(FindPriorStationReservation(context), actor, out reason))
		{
			return false;
		}

		if (TryGetPriorCraftState(context, craft, out _))
		{
			reason = string.Empty;
			return true;
		}

		if (!string.IsNullOrWhiteSpace(context.CurrentTask?.StepOperationalStates
			    .ElementAtOrDefault(context.CurrentStepIndex)?.CraftJobReference))
		{
			reason = "This step has a different or invalid craft record. Check the previous run before starting another.";
			return false;
		}

		if (MatchingActiveCraft(actor, craft) is not null)
		{
			reason = "The employee is already working on another run of that craft.";
			return false;
		}

		if (!actor.State.IsAble())
		{
			reason = $"The assigned employee cannot craft while {actor.State.DescribeEnum(true)}.";
			return false;
		}

		if (actor.Effects.Any(x => x.IsBlockingEffect("general")))
		{
			reason =
				$"The assigned employee must first stop {actor.Effects.Where(x => x.IsBlockingEffect("general")).Select(x => x.BlockingDescription("general", actor)).ListToString()}.";
			return false;
		}

		var (success, error) = craft is Craft native && context.CurrentTask is { } task
			? native.CanDoCraft(actor, null!, true, false, new CraftEmploymentSelection(task, context.CurrentStepIndex, null))
			: craft.CanDoCraft(actor, null!, true, false);
		if (success)
		{
			reason = string.Empty;
			return true;
		}

		reason = error;
		return false;
	}

	public static bool TryStartCraft(EmploymentTaskContext context, ICharacter actor, string craftSelector,
		out string reason, out EmploymentActionStepOperationalState operationalState)
	{
		operationalState = EmploymentActionStepOperationalState.Empty;
		if (!TryResolveCraft(actor, craftSelector, out var craft, out reason))
		{
			return false;
		}

		var hasPriorState = TryGetPriorCraftState(context, craft, out var priorState);
		if (hasPriorState && priorState.Release is not null)
		{
			return TryCollectProducts(context, actor, craft, priorState, out reason, out operationalState);
		}

		if (MatchingActiveCraft(actor, craft) is { } active)
		{
			if (!hasPriorState || active.Component.Parent.Id != priorState.ActiveItemId)
			{
				reason = "This active craft does not belong to the current task.";
				return false;
			}

			// The native check can fail several phases before salvage is released.
			// Keep the action running until it reports the actual products.
			if (!TryCreateOrRefreshCraftState(context, actor, craft, active.Component,
				    priorState.TaskInputItemIds, priorState, out var refreshedState, out reason))
			{
				return false;
			}

			TrackCompletion(context, actor, active);
			operationalState = InProgressState(refreshedState);
			reason = string.Empty;
			return true;
		}

		if (hasPriorState)
		{
			if (TryResolveActiveCraftItem(actor, priorState.ActiveItemId, craft, out var activeComponent))
			{
				if (activeComponent.Parent.Location != actor.Location || activeComponent.Parent.RoomLayer != actor.RoomLayer)
				{
					reason = "The employee must be with the original unfinished craft to resume it.";
					return false;
				}

				if (activeComponent is ActiveCraftGameItemComponent work && context.CurrentTask is { } resuming)
				{
					if (work.EmploymentTaskId.HasValue && work.EmploymentTaskId != resuming.Id)
					{
						reason = "The unfinished craft belongs to a different employment task.";
						return false;
					}

					work.EmploymentSelection = new CraftEmploymentSelection(resuming, context.CurrentStepIndex, priorState.Reservation);
				}

				var canResume = craft.CanResumeCraft(actor, activeComponent);
				if (!canResume.Success)
				{
					reason = canResume.Error;
					return false;
				}

				if (!TryCreateOrRefreshCraftState(context, actor, craft, activeComponent,
					    priorState.TaskInputItemIds, priorState, out var refreshedState, out reason))
				{
					return false;
				}

				craft.ResumeCraft(actor, activeComponent);
				if (MatchingActiveCraft(actor, craft) is not { } resumed ||
				    !ReferenceEquals(resumed.Component, activeComponent))
				{
					reason = "The original craft could not be resumed.";
					return false;
				}

				TrackCompletion(context, actor, resumed);
				operationalState = InProgressState(refreshedState);
				reason = string.Empty;
				return true;
			}

			reason = "The active craft is missing and no completion was recorded. Check the workshop before retrying.";
			return false;
		}

		if (!CanStartCraft(context, craftSelector, actor, out reason))
		{
			return false;
		}

		if (!TryCreateOrRefreshCraftState(context, actor, craft, null,
			    CurrentTaskInputItemIds(context, actor), null, out var reservedState, out reason))
		{
			return false;
		}

		if (craft is Craft native && context.CurrentTask is { } task)
		{
			native.BeginCraft(actor, new CraftEmploymentSelection(task, context.CurrentStepIndex, reservedState.Reservation));
		}
		else
		{
			craft.BeginCraft(actor);
		}

		if (MatchingActiveCraft(actor, craft) is not { } started)
		{
			ReleaseReservationLocks(context.CurrentTask, actor.Gameworld, reservedState);
			if (context.CurrentTask is { } abandoned)
				EmploymentEquipmentRegister.For(context.Employer)?.ReturnCraftTools(abandoned, actor, true, out _);
			reason = $"The craft {craft.Name} did not create a native active craft effect.";
			return false;
		}

		TrackCompletion(context, actor, started);
		var startedState = reservedState with
		{
			ActiveItemId = started.Component.Parent.Id
		};
		context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, actor,
			$"Started craft {craft.Name}.", context.CurrentTask?.CorrelationId);
		operationalState = InProgressState(startedState);
		reason = string.Empty;
		return true;
	}

	public static bool CanUseCraftStation(EmploymentTaskContext context, ICharacter actor, string stationSelector,
		out string reason)
	{
		if (actor.Location is null)
		{
			reason = "The assigned employee is not in a location.";
			return false;
		}

		if (string.IsNullOrWhiteSpace(stationSelector) || stationSelector.EqualTo("here"))
		{
			reason = string.Empty;
			return true;
		}

		if (long.TryParse(stationSelector, out var cellId))
		{
			var room = actor.Gameworld.Rooms.Get(cellId);
			if (room is null)
			{
				reason = $"There is no room with id {cellId:N0}.";
				return false;
			}

			if (!context.CanPath(actor, room))
			{
				reason = "The assigned employee cannot path to the selected craft station location.";
				return false;
			}

			reason = string.Empty;
			return true;
		}

		var item = actor.TargetLocalOrHeldItem(stationSelector);
		if (item is null)
		{
			reason = $"The assigned employee cannot see any craft station matching {stationSelector.ColourCommand()} here.";
			return false;
		}

		reason = string.Empty;
		return true;
	}

	public static bool TryUseCraftStation(EmploymentTaskContext context, ICharacter actor, string stationSelector,
		out string reason, out EmploymentActionStepOperationalState operationalState)
	{
		operationalState = EmploymentActionStepOperationalState.Empty;
		if (!CanUseCraftStation(context, actor, stationSelector, out reason))
		{
			return false;
		}

		var station = CreateStationReservation(actor, stationSelector);
		var stationCapacity = StationReservationCapacity(actor.Gameworld);
		if (!TryApplyStationReservationLock(context.CurrentTask, actor.Gameworld, station, stationCapacity, out reason))
		{
			operationalState = EmploymentActionStepOperationalState.Empty;
			return false;
		}

		operationalState = new EmploymentActionStepOperationalState(
			OperationalPayload: $"Craft station validated: {station.Description}",
			ReservationReference: station.ExpiresAt > DateTimeOffset.MinValue
				? $"craft-station capacity={stationCapacity:N0};expires={station.ExpiresAt:O}"
				: null,
			RouteResult: station.RoomId is not null ? $"cell={station.RoomId.Value:F0}" : null,
			CraftJobReference: SerializeStationState(station));
		context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, actor,
			$"Validated craft station {station.Description}.", context.CurrentTask?.CorrelationId);
		reason = string.Empty;
		return true;
	}

	public static void ReleaseCraftReservations(IEmploymentActiveTask? task, IFuturemud? gameworld = null)
	{
		if (task is null)
		{
			return;
		}

		gameworld ??= task.AssignedEmployee?.Gameworld ?? (task.Employer as IHaveFuturemud)?.Gameworld;
		if (gameworld is null)
		{
			return;
		}

		var itemIds = new HashSet<long>();
		foreach (var state in task.StepOperationalStates)
		{
			if (TryParseCraftState(state.CraftJobReference, null, out var craftState))
			{
				itemIds.UnionWith(ReservationItemIds(craftState));
				if (task.Status == EmploymentTaskStatus.Cancelled && craftState.Release is null &&
				    craftState.ActiveItemId > 0 && gameworld.Items?.Get(craftState.ActiveItemId) is { Location: { } site } progress &&
				    progress.GetItemType<IActiveCraftGameItemComponent>() is ActiveCraftGameItemComponent work &&
				    work.EmploymentTaskId == task.Id && !work.HasFinished && work.Craft.Id == craftState.CraftId &&
				    work.Craft.RevisionNumber == craftState.Revision)
				{
					// Revoke only this task's native work. Never release products from unfinished work.
					task.AssignedEmployee?.RemoveAllEffects<IActiveCraftEffect>(x => x.Component == work, true);
					work.ReturnInputs(site, progress.RoomLayer);
					progress.Delete();
				}
			}

			if (TryParseStationState(state.CraftJobReference, out var stationState) &&
			    stationState.ItemId is { } stationItemId)
			{
				itemIds.Add(stationItemId);
			}
		}

		foreach (var item in itemIds
			         .Select(x => gameworld.TryGetItem(x, true))
			         .Where(x => x is not null)
			         .Cast<IGameItem>())
		{
			item.RemoveAllEffects<EmploymentCraftReservationEffect>(
				x => x.CorrelationId == task.CorrelationId,
				true);
		}
	}

	private static void ReleaseReservationLocks(IEmploymentActiveTask? task, IFuturemud? gameworld, CraftState state)
	{
		if (task is null || gameworld is null)
		{
			return;
		}

		foreach (var item in ReservationItemIds(state)
			         .Select(x => gameworld.TryGetItem(x, true))
			         .Where(x => x is not null)
			         .Cast<IGameItem>())
		{
			item.RemoveAllEffects<EmploymentCraftReservationEffect>(
				x => x.CorrelationId == task.CorrelationId,
				true);
		}
	}

	public static string DescribeCraftReference(string craftReference, IPerceiver voyeur)
	{
		if (TryParseCraftState(craftReference, null, out var craftState))
		{
			var itemCount = ReservationItemIds(craftState).Count;
			var expires = craftState.ExpiresAt > DateTimeOffset.MinValue
				? craftState.ExpiresAt.LocalDateTime.ToString("g", voyeur)
				: "legacy";
			var active = craftState.ActiveItemId > 0
				? $"active #{craftState.ActiveItemId:N0}, "
			: string.Empty;
			var station = craftState.Station is not null
				? $", station {craftState.Station.Description}"
			: string.Empty;
			var output = craftState.OutputItemIds.Any()
				? $", outputs {craftState.OutputItemIds.Select(x => $"#{x:N0}").ListToString()}"
			: string.Empty;
		var taskInputs = craftState.TaskInputItemIds.Any()
			? $", task inputs {craftState.TaskInputItemIds.Select(x => $"#{x:N0}").ListToString()}"
			: string.Empty;
		return $"{craftState.CraftName} r{craftState.Revision:N0} ({active}{itemCount:N0} reserved item(s), expires {expires}{station}{output}{taskInputs})";
		}

		if (TryParseStationState(craftReference, out var stationState))
		{
			return $"station {stationState.Description} reserved until {stationState.ExpiresAt.LocalDateTime.ToString("g", voyeur)}";
		}

		return craftReference;
	}

	private static bool TryResolveCraft(ICharacter actor, string craftSelector, out ICraft craft, out string reason)
	{
		craft = null!;
		if (string.IsNullOrWhiteSpace(craftSelector))
		{
			reason = "Which craft should this step start?";
			return false;
		}

		var resolved = actor.Gameworld.Crafts.GetByIdOrName(craftSelector);
		if (resolved is null)
		{
			reason = $"There is no craft matching {craftSelector.ColourCommand()}.";
			return false;
		}

		craft = resolved;
		if (!craft.AppearInCraftsList(actor) && !actor.IsAdministrator())
		{
			reason = $"The assigned employee does not know craft {craft.Name}.";
			return false;
		}

		reason = string.Empty;
		return true;
	}

	private static IActiveCraftEffect? MatchingActiveCraft(ICharacter actor, ICraft craft)
	{
		return actor.EffectsOfType<IActiveCraftEffect>()
		            .FirstOrDefault(x => x.Component.Craft.Id == craft.Id &&
		                                 x.Component.Craft.RevisionNumber == craft.RevisionNumber);
	}

	private static bool TryResolveActiveCraftItem(ICharacter actor, long activeItemId, ICraft craft,
		out IActiveCraftGameItemComponent component)
	{
		component = null!;
		if (activeItemId <= 0)
		{
			return false;
		}

		var item = actor.Gameworld.TryGetItem(activeItemId, true);
		component = item?.GetItemType<IActiveCraftGameItemComponent>()!;
		return component is not null &&
		       component.Craft.Id == craft.Id &&
		       component.Craft.RevisionNumber == craft.RevisionNumber &&
		       !component.HasFinished;
	}

	private static bool TryCreateOrRefreshCraftState(EmploymentTaskContext context, ICharacter actor, ICraft craft,
		IActiveCraftGameItemComponent? component, IReadOnlyCollection<long> taskInputItemIds, CraftState? priorState,
		out CraftState state, out string reason)
	{
		var now = DateTimeOffset.UtcNow;
		var station = FindPriorStationReservation(context) ?? priorState?.Station;
		if (!ValidateStationAccess(station, actor, out reason))
		{
			state = null!;
			return false;
		}

		var shouldRefresh = priorState?.Reservation is null ||
		                    priorState.ExpiresAt <= now ||
		                    priorState.CraftId != craft.Id ||
		                    priorState.Revision != craft.RevisionNumber;
		var reservation = priorState?.Reservation;
		if (shouldRefresh)
		{
			var fromPhase = component?.Phase ?? 1;
			var reservationResult = craft is Craft native && context.CurrentTask is { } task
				? native.CreateResourceReservation(actor, component!, fromPhase, int.MaxValue,
					new CraftEmploymentSelection(task, context.CurrentStepIndex, priorState?.Reservation))
				: craft.CreateResourceReservation(actor, component!, fromPhase);
			if (!reservationResult.Success)
			{
				state = null!;
				reason = reservationResult.Error;
				return false;
			}

			reservation = reservationResult.Reservation;
		}

		var duration = ReservationDuration(actor);
		state = new CraftState(
			CraftPayloadVersion,
			craft.Id,
			craft.RevisionNumber,
			craft.Name,
			component?.Parent.Id ?? priorState?.ActiveItemId ?? 0L,
			[],
			taskInputItemIds.Any() ? taskInputItemIds : priorState?.TaskInputItemIds ?? [],
			shouldRefresh ? now : priorState!.ReservedAt,
			shouldRefresh ? now.Add(duration) : priorState!.ExpiresAt,
			reservation,
			station,
			priorState?.OutputItemIds ?? []);
		if (!TryApplyReservationLocks(context.CurrentTask, actor.Gameworld, state, component, out reason))
		{
			return false;
		}

		reason = string.Empty;
		return true;
	}

	private static bool ValidateStationAccess(CraftStationReservation? station, ICharacter actor, out string reason)
	{
		if ((station?.RoomId is { } roomId && actor.Location?.Id != roomId) ||
		    (station?.ItemId is { } itemId && actor.TargetLocalOrHeldItem(station.Selector)?.Id != itemId))
		{
			reason = $"The reserved craft station {station.Description} is no longer accessible to the assigned employee.";
			return false;
		}

		reason = string.Empty;
		return true;
	}

	private static EmploymentActionStepOperationalState InProgressState(CraftState state)
	{
		return new EmploymentActionStepOperationalState(
			OperationalPayload: "craft-status=inprogress",
			ReservationReference: $"craft expires={state.ExpiresAt:O}",
			CraftJobReference: SerializeCraftState(state));
	}

	private static void TrackCompletion(EmploymentTaskContext context, ICharacter actor, IActiveCraftEffect active)
	{
		if (context.CurrentTask is not EmploymentActiveTask task) return;

		// Capture the step, not the reusable worker context. The worker may have
		// been reassigned or the task cancelled when this native effect expires.
		var index = context.CurrentStepIndex;
		var component = active.Component;
		var activeId = component.Parent.Id;
		var roomId = actor.Location.Id;
		if (task.Employer is IPermanentShop shop)
		{
			// A blocked native run can still advance. Pin later item selection to this
			// job, including after resume. A cancelled or reassigned job cannot take more.
			active.ItemInputFilter = item =>
				task.Status is EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked &&
				task.AssignedEmployee == actor && task.NextStepIndex == index &&
				ShopIngredientStock.CanCraftWith(actor, shop, item);
		}

		active.OnProductsReleased = products =>
		{
			// A station or assignment audit can block this step while the native effect
			// is still running. Retain the receipt without lifting the manager's hold.
			if (task.Status is not (EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked) ||
			    task.NextStepIndex != index || task.AssignedEmployee != actor ||
			    task.StepStates[index] is not (EmploymentActionStepStatus.InProgress or EmploymentActionStepStatus.Blocked) ||
			    !TryParseCraftState(task.StepOperationalStates[index].CraftJobReference, component.Craft, out var state) ||
			    state.ActiveItemId != activeId || state.Release is not null)
			{
				return;
			}

			var released = state with
			{
				ActiveItemId = 0,
				Release = new CraftRelease(roomId, CharacterInstanceIdentityComparer.IdentityId(actor), component.HasFailed,
					ConsumedTaskInputs(component, state), RetailQuantities(task, products)),
				OutputItemIds = products.Select(x => x.Id).Distinct().ToArray()
			};
			task.MarkStep(index, task.Status == EmploymentTaskStatus.Blocked
				? EmploymentActionStepStatus.Blocked
				: task.StepStates[index], InProgressState(released));
		};
	}

	// A reservation is only a forecast. An input leaves hand custody when this
	// exact work item has taken it. A split-off quantity has its own identity,
	// so an employee still owes the task the remainder of the original stack.
	private static long[] ConsumedTaskInputs(IActiveCraftGameItemComponent component, CraftState state)
	{
		if (state.TaskInputItemIds.Count == 0 || component.ConsumedInputs is not { Count: > 0 } inputs) return [];

		return inputs.Values
			.Select(x => x.Data)
			.OfType<ICraftInputDataWithItems>()
			.SelectMany(x => x.ConsumedItems)
			.Where(x => x is { Id: > 0 } && state.TaskInputItemIds.Contains(x.Id))
			.Select(x => x.Id)
			.Distinct()
			.ToArray();
	}

	private static IReadOnlyDictionary<long, int>? RetailQuantities(IEmploymentActiveTask task,
		IEnumerable<IGameItem> products)
	{
		if (task.ActionPlan.Steps.LastOrDefault() is not ShopStockTransferActionStep transfer)
		{
			return null;
		}

		// A worker can log out before delivery. Persist the product counts with the
		// existing release receipt, so listing an offer never has to load inventory.
		return products
			.Where(x => x.Quantity > 0 && transfer.TargetMerchandise.IsMerchandiseFor(x, true))
			.DistinctBy(x => x.Id)
			.ToDictionary(x => x.Id, x => x.Quantity);
	}

	internal static bool ConfirmedSpoilage(EmploymentActionStepOperationalState step, ICraft recipe, long worker)
	{
		// A failed roll alone is insufficient. The collection step records this marker
		// only after product custody and the return of the workshop tools are settled.
		return step.OperationalPayload == "craft-status=failed" && worker > 0 &&
		       TryParseCraftState(step.CraftJobReference, recipe, out var state) &&
		       state.Release is { Failed: true, ConsumedItemIds.Count: 0 } receipt &&
		       receipt.WorkerId == worker && receipt.RetailQuantities is not { Count: > 0 } &&
		       state.TaskInputItemIds.Count == 0 && state.OutputItemIds.Count == 0;
	}

	// Only the final move can be resumed. Match every carried ID to the native
	// receipt and keep this worker, this approval and this exact destination.
	internal static bool CanResumeDelivery(EmploymentActiveTask task)
	{
		var steps = task.ActionPlan.Steps;
		if (task.Status != EmploymentTaskStatus.Blocked || task.AssignedEmployee is not { } worker ||
		    steps.Count is not (2 or 3) || task.NextStepIndex != steps.Count - 1 ||
		    // A startup audit can suspend the job before the display step is attempted.
		    task.StepStates[^1] is not (EmploymentActionStepStatus.Blocked or EmploymentActionStepStatus.Pending) ||
		    !task.StepOperationalStates[^1].WithoutFailure().IsEmpty ||
		    steps.Count == 3 && (steps[0] is not CraftStationActionStep || task.StepStates[0] != EmploymentActionStepStatus.Completed) ||
		    steps[^2] is not CraftTriggerActionStep trigger || task.StepStates[^2] != EmploymentActionStepStatus.Completed ||
		    steps[^1] is not ShopStockTransferActionStep transfer ||
		    transfer.SourceShop != task.Employer || transfer.TargetShop != task.Employer ||
		    task.StepOperationalStates[^2] is not { OperationalPayload: "craft-status=complete" } step ||
		    !EmploymentTaskContext.TryParseTaskItemCustody(step.SelectedResources, out var operation,
			    out var actorId, out var items, out var bundles, out var managed) ||
		    !operation.EqualTo("collect") || actorId != CharacterInstanceIdentityComparer.PhysicalInstanceKey(worker) ||
		    items.Length == 0 || bundles.Length != 0 || managed.Length != 0 ||
		    worker.Gameworld.Crafts.GetByIdOrName(trigger.CraftDescription) is not { } recipe ||
		    !TryParseCraftState(step.CraftJobReference, recipe, out var state) ||
		    state.Release is not { Failed: false } release || release.WorkerId != CharacterInstanceIdentityComparer.IdentityId(worker))
		{
			return false;
		}

		return state.OutputItemIds.Count == items.Length && state.OutputItemIds.ToHashSet().SetEquals(items) &&
		       EmploymentApprovalPolicy.CanExecute(task, out _) && !EmploymentTaskBoard.TryGetResourceCustodyAuditReason(task, out _);
	}

	internal static long IncomingRetailUnits(IPermanentShop shop, IMerchandise line)
	{
		if (shop is Shop { HasUnloadedEmployment: true, HadUnfinishedTasksAtStartup: false } ||
		    EmploymentPersistenceStore.ResolveGameworld(shop) is not { } world)
		{
			return 0;
		}

		long incoming = 0;
		foreach (var task in shop.TaskBoard.ActiveTasks)
		{
			// An unmet goal or a trip for raw materials is not a committed retail batch.
			if (task.Status is not (EmploymentTaskStatus.Pending or EmploymentTaskStatus.Assigned or
				    EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked) ||
			    task.ActionPlan.Steps is not [.., ShopStockTransferActionStep transfer] ||
			    transfer.SourceShop.Id != shop.Id || transfer.TargetShop.Id != shop.Id ||
			    transfer.TargetMerchandise.Id != line.Id)
			{
				continue;
			}

			// The transfer takes all carried batches. Walk back from it so that an
			// intermediate product consumed in a later craft is counted only once.
			var accounted = new HashSet<long>();
			for (var i = task.ActionPlan.Steps.Count - 2; i >= 0; i--)
			{
				var step = task.ActionPlan.Steps[i];
				if (step is ShopStockTransferActionStep or DeliverItemsActionStep) break;
				if (step is not CraftTriggerActionStep craft) continue;

				if (!TryParseCraftState(task.StepOperationalStates[i].CraftJobReference, null, out var state))
				{
					incoming += ExpectedRetailUnits(world.Crafts.GetByIdOrName(craft.CraftDescription), line);
					continue;
				}

				if (state.Release is not { } receipt)
				{
					accounted.UnionWith(ConsumedTaskInputs(task.AssignedEmployee, state, loadMissing: false));
					incoming += ExpectedRetailUnits(world.Crafts.Get(state.CraftId, state.Revision), line);
					continue;
				}

				if (receipt.ConsumedItemIds is { } consumed) accounted.UnionWith(consumed);
				if (receipt.Failed) continue;
				long released = 0;
				var legacyUnloaded = false;
				foreach (var id in state.OutputItemIds.Where(accounted.Add))
				{
					if (world.Items.Get(id) is { } item)
					{
						if (!item.Deleted && !item.Destroyed && item.Quantity > 0 && line.IsMerchandiseFor(item, true))
						{
							released += item.Quantity;
						}
					}
					else if (receipt.RetailQuantities is { } quantities)
					{
						released += Math.Max(0, quantities.GetValueOrDefault(id));
					}
					else
					{
						legacyUnloaded = true;
					}
				}

				incoming += legacyUnloaded
					? Math.Max(released, ExpectedRetailUnits(world.Crafts.Get(state.CraftId, state.Revision), line))
					: released;
			}
		}

		return incoming;
	}

	// Never run a product prog or create an item to predict a quantity.
	private static long ExpectedRetailUnits(ICraft? recipe, IMerchandise line) =>
		recipe?.Products.OfType<ICountedItemCraftProduct>()
			.Where(product => product.Quantity > 0 && product.ProductProducedId == line.Item.Id &&
			                  (line.Skin is null || line.Skin.Id == product.Skin?.Id))
			.Sum(product => (long)product.Quantity) ?? 0;

	internal static IReadOnlyCollection<long> ConsumedTaskInputs(ICharacter? worker, string? reference)
	{
		return TryParseCraftState(reference, null, out var state)
			? ConsumedTaskInputs(worker, state, loadMissing: true)
			: [];
	}

	private static IReadOnlyCollection<long> ConsumedTaskInputs(ICharacter? worker, CraftState state, bool loadMissing)
	{
		if (state.TaskInputItemIds.Count == 0) return [];
		if (state.Release is { } receipt)
		{
			return receipt.ConsumedItemIds?.Intersect(state.TaskInputItemIds).ToArray() ?? [];
		}

		if (worker is null || state.ActiveItemId <= 0) return [];
		var component = worker.EffectsOfType<IActiveCraftEffect>()
			.Select(x => x.Component)
			.FirstOrDefault(x => x.Parent.Id == state.ActiveItemId) ??
			(loadMissing
				? worker.Gameworld?.TryGetItem(state.ActiveItemId, true)
				: worker.Gameworld?.Items.Get(state.ActiveItemId))?.GetItemType<IActiveCraftGameItemComponent>();
		return component is not null && component.Parent.Id == state.ActiveItemId &&
		       component.Craft.Id == state.CraftId && component.Craft.RevisionNumber == state.Revision
			? ConsumedTaskInputs(component, state)
			: [];
	}

	private static bool TryCollectProducts(EmploymentTaskContext context, ICharacter actor, ICraft craft,
		CraftState state, out string reason, out EmploymentActionStepOperationalState operationalState)
	{
		operationalState = EmploymentActionStepOperationalState.Empty;
		var release = state.Release!;
		if (actor.Location is not { } room || room.Id != release.RoomId ||
		    CharacterInstanceIdentityComparer.IdentityId(actor) != release.WorkerId)
		{
			reason = "The original employee must return to the workshop to collect the craft products.";
			return false;
		}

		if (context.CurrentTask is { } current && EmploymentEquipmentRegister.For(context.Employer) is { } equipment &&
		    (!equipment.ReturnCraftTools(current, actor, false, out reason) ||
		     !release.Failed && !equipment.VerifyService(current, actor, out reason)))
		{
			return false;
		}

		var ids = state.OutputItemIds.ToHashSet();
		var products = context.AvailableItems(room)
			.Where(x => ids.Contains(x.Id) && x.Id > 0 && !x.Deleted && !x.Destroyed &&
			            x.RoomLayer == actor.RoomLayer && x.InInventoryOf is null && x.ContainedIn is null &&
			            (!x.HasOwner || x.IsOwnedBy(actor) || x.IsOwnedBy(context.Employer)))
			.DistinctBy(x => x.Id)
			.ToList();
		if (products.Count != ids.Count)
		{
			reason = "A recorded craft product is no longer available in the workshop. Check custody before retrying.";
			return false;
		}

		string? custody = null;
		if (products.Count > 0)
		{
			var previouslyCarried = context.CarriedTaskItems(actor).Select(x => x.Id).ToHashSet();
			if (!context.TryCollectTaskItems(actor, products.Select(x => (x, room)).ToList(), out reason))
			{
				return false;
			}

			ItemOwnershipService.AssignOwner(products, context.Employer);
			custody = EmploymentActionStepOperationalStateBuilder
				.CollectedTaskItemCustody(context, actor, products, previouslyCarried).SelectedResources;
		}

		var result = release.Failed
			? $"Craft {craft.Name} failed. Recovered {products.Count.ToString("N0", actor)} salvage item(s) for manager review."
			: $"Completed craft {craft.Name} and collected {products.Count.ToString("N0", actor)} output item(s).";
		context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, actor, result,
			context.CurrentTask?.CorrelationId);
		operationalState = new EmploymentActionStepOperationalState(
			OperationalPayload: release.Failed ? "craft-status=failed" : "craft-status=complete",
			SelectedResources: custody,
			FailureDiagnostic: release.Failed ? result : null,
			CraftJobReference: SerializeCraftState(state));
		ReleaseCraftReservations(context.CurrentTask, actor.Gameworld);
		reason = release.Failed ? result : string.Empty;
		return true;
	}

	private static IReadOnlyCollection<long> CurrentTaskInputItemIds(EmploymentTaskContext context, ICharacter actor)
	{
		return context.CarriedTaskItems(actor)
		              .Select(x => x.Id)
		              .Distinct()
		              .ToList();
	}

	private static TimeSpan ReservationDuration(ICharacter actor)
	{
		var minutes = actor.Gameworld.GetStaticDouble(CraftReservationDurationMinutesSetting);
		if (!double.IsFinite(minutes) || minutes <= 0.0)
		{
			minutes = DefaultReservationDurationMinutes;
		}

		return TimeSpan.FromMinutes(minutes);
	}

	private static int StationReservationCapacity(IFuturemud? gameworld)
	{
		var configured = gameworld?.GetStaticDouble(CraftStationCapacitySetting) ?? 0.0;
		if (!double.IsFinite(configured) || configured <= 0.0)
		{
			return 1;
		}

		return Math.Max(1, (int)Math.Floor(configured));
	}

	private static CraftStationReservation CreateStationReservation(ICharacter actor, string stationSelector)
	{
		var now = DateTimeOffset.UtcNow;
		var expires = now.Add(ReservationDuration(actor));
		if (string.IsNullOrWhiteSpace(stationSelector) || stationSelector.EqualTo("here"))
		{
			return new CraftStationReservation(
				CraftStationPayloadVersion,
				string.IsNullOrWhiteSpace(stationSelector) ? "here" : stationSelector,
				actor.Location?.Id,
				null,
				actor.Location?.GetFriendlyReference(actor) ?? "here",
				now,
				expires);
		}

		if (long.TryParse(stationSelector, out var cellId))
		{
			var room = actor.Gameworld.Rooms.Get(cellId);
			return new CraftStationReservation(
				CraftStationPayloadVersion,
				stationSelector,
				cellId,
				null,
				room?.GetFriendlyReference(actor) ?? $"room #{cellId:N0}",
				now,
				expires);
		}

		var item = actor.TargetLocalOrHeldItem(stationSelector);
		return new CraftStationReservation(
			CraftStationPayloadVersion,
			stationSelector,
			actor.Location?.Id,
			item?.Id,
			item?.HowSeen(actor) ?? stationSelector,
			now,
			expires);
	}

	private static CraftStationReservation? FindPriorStationReservation(EmploymentTaskContext context)
	{
		var task = context.CurrentTask;
		if (task is null)
		{
			return null;
		}

		for (var i = Math.Min(context.CurrentStepIndex, task.StepOperationalStates.Count) - 1; i >= 0; i--)
		{
			if (task.StepStates[i] != EmploymentActionStepStatus.Completed)
			{
				continue;
			}

			if (TryParseStationState(task.StepOperationalStates[i].CraftJobReference, out var station))
			{
				return station;
			}
		}

		return null;
	}

	private static bool TryApplyReservationLocks(IEmploymentActiveTask? task, IFuturemud? gameworld, CraftState state,
		IActiveCraftGameItemComponent? component, out string reason)
	{
		reason = string.Empty;
		if (task is null || gameworld is null || state.ExpiresAt <= DateTimeOffset.UtcNow)
		{
			return true;
		}

		var duration = state.ExpiresAt - DateTimeOffset.UtcNow;
		var reservedItems = new List<(IGameItem Item, string Description)>();
		var currentResourceIds = ReservationItemIds(state, component, false).ToHashSet();
		foreach (var itemId in ReservationItemIds(state, component))
		{
			var isStationOnly = state.Station?.ItemId == itemId &&
			                    !currentResourceIds.Contains(itemId);
			if (isStationOnly)
			{
				if (!TryApplyStationReservationLock(task, gameworld, state.Station! with { ExpiresAt = state.ExpiresAt },
					StationReservationCapacity(gameworld), out reason))
				{
					return false;
				}

				continue;
			}

			if (gameworld.TryGetItem(itemId, true) is not { } item)
			{
				reason = $"Reserved craft resource item #{itemId:N0} could not be found.";
				return false;
			}

			var conflictingReservation = ActiveReservationEffects(item)
			                             .FirstOrDefault(x => x.CorrelationId != task.CorrelationId);
			if (conflictingReservation is not null)
			{
				reason =
					$"{item.Name} is already reserved for employment task {conflictingReservation.TaskName}.";
				return false;
			}

			reservedItems.Add((item, DescribeReservedItem(state, itemId)));
		}

		var toolIds = (state.Reservation?.Tools ?? []).Where(x => component is null || x.Phase >= component.Phase)
		                                            .Select(x => x.ItemId).ToHashSet();
		if (EmploymentEquipmentRegister.For(task.Employer) is { } register &&
		    !register.TryClaimTools(task, toolIds.Concat(currentResourceIds.Where(id =>
			    register.Find(id) is { } entry && register.Requirement(entry.Key)?.Function == EquipmentFunction.LiquidContainer &&
			    EmploymentEquipmentRegister.Service(task)?.ItemId != id)), out reason))
		{
			return false;
		}

		foreach (var item in reservedItems)
		{
			// An unconditional no-get effect also prevents the assigned worker's inventory plan
			// from picking up a tool. Registered tools have a persistent, worker-aware claim.
			RefreshReservationEffect(item.Item, task, item.Description, state.ExpiresAt, duration,
				!toolIds.Contains(item.Item.Id) || !EmploymentEquipmentRegister.Registered(item.Item));
		}

		return true;
	}

	private static bool TryApplyStationReservationLock(IEmploymentActiveTask? task, IFuturemud? gameworld,
		CraftStationReservation station, int stationCapacity, out string reason)
	{
		reason = string.Empty;
		if (task is null ||
		    gameworld is null ||
		    station.ItemId is not { } itemId ||
		    station.ExpiresAt <= DateTimeOffset.UtcNow)
		{
			return true;
		}

		if (gameworld.TryGetItem(itemId, true) is not { } item)
		{
			reason = $"Reserved craft station item #{itemId:N0} could not be found.";
			return false;
		}

		var conflictingReservations = ActiveReservationEffects(item)
		                              .Where(x => x.CorrelationId != task.CorrelationId)
		                              .ToList();
		if (conflictingReservations.Count >= stationCapacity)
		{
			var taskNames = conflictingReservations.Select(x => x.TaskName).Distinct().ListToString();
			var occupancy = $"{conflictingReservations.Count.ToString("N0")}/{stationCapacity.ToString("N0")}";
			var taskSuffix = string.IsNullOrWhiteSpace(taskNames) ? "." : $" by {taskNames}.";
			reason = $"{item.Name} has {occupancy} employment craft station reservations in use{taskSuffix}";
			return false;
		}

		RefreshReservationEffect(item, task, $"craft station {station.Description}", station.ExpiresAt,
			station.ExpiresAt - DateTimeOffset.UtcNow, false);
		return true;
	}

	private static void RefreshReservationEffect(IGameItem item, IEmploymentActiveTask task, string description,
		DateTimeOffset expiresAt, TimeSpan duration, bool preventPickup = true)
	{
		if (duration <= TimeSpan.Zero)
		{
			return;
		}

		item.RemoveAllEffects<EmploymentCraftReservationEffect>(
			x => x.CorrelationId == task.CorrelationId,
			false);
		EmploymentCraftReservationEffect effect = preventPickup
			? new EmploymentCraftResourceReservationEffect(item, task.Id, task.CorrelationId, task.Name, description, expiresAt)
			: new EmploymentCraftReservationEffect(item, task.Id, task.CorrelationId, task.Name, description, expiresAt);
		item.AddEffect(effect, duration);
	}

	private static IReadOnlyCollection<EmploymentCraftReservationEffect> ActiveReservationEffects(IGameItem item)
	{
		var now = DateTimeOffset.UtcNow;
		var effects = (item.EffectsOfType<EmploymentCraftReservationEffect>() ??
		               Enumerable.Empty<EmploymentCraftReservationEffect>())
			.ToList();
		var expired = effects.Where(x => x.ExpiresAt <= now).ToList();
		if (expired.Any())
		{
			item.RemoveAllEffects<EmploymentCraftReservationEffect>(x => x.ExpiresAt <= now, true);
		}

		return effects
		       .Where(x => x.ExpiresAt > now)
		       .ToList();
	}

	private static IReadOnlyCollection<long> ReservationItemIds(CraftState state,
		IActiveCraftGameItemComponent? component = null, bool includeStation = true)
	{
		var ids = new List<long>();
		if (state.Reservation is not null)
		{
			ids.AddRange(state.Reservation.Inputs
			                  .Where(x => component?.ConsumedInputs?.Keys.Any(input => input.Id == x.InputId) != true)
			                  .Where(x => component is null ||
			                              x.ConsumedPhase <= 0 ||
			                              x.ConsumedPhase >= component.Phase)
			                  .SelectMany(x => x.ItemIds));
			ids.AddRange(state.Reservation.Tools
			                  .Where(x => component is null || x.Phase >= component.Phase)
			                  .Select(x => x.ItemId));
		}

		if (includeStation && state.Station?.ItemId is { } stationItemId)
		{
			ids.Add(stationItemId);
		}

		return ids.Where(x => x > 0).Distinct().ToList();
	}

	private static string DescribeReservedItem(CraftState state, long itemId)
	{
		var tool = state.Reservation?.Tools.FirstOrDefault(x => x.ItemId == itemId);
		if (tool is not null)
		{
			return $"craft tool {tool.ToolName} for phase {tool.Phase:N0}";
		}

		var input = state.Reservation?.Inputs.FirstOrDefault(x => x.ItemIds.Contains(itemId));
		if (input is not null)
		{
			return $"craft input {input.InputName}";
		}

		if (state.Station?.ItemId == itemId)
		{
			return $"craft station {state.Station.Description}";
		}

		return "craft resource";
	}

	private static string SerializeCraftState(CraftState state)
	{
		return JsonSerializer.Serialize(state, CraftStateJsonOptions);
	}

	private static string SerializeStationState(CraftStationReservation state)
	{
		return JsonSerializer.Serialize(state, CraftStateJsonOptions);
	}

	private static bool TryGetPriorCraftState(EmploymentTaskContext context, ICraft craft, out CraftState state)
	{
		var stateRecord = context.CurrentTask?.StepOperationalStates.ElementAtOrDefault(context.CurrentStepIndex);
		return TryParseCraftState(stateRecord?.CraftJobReference, craft, out state);
	}

	private static bool TryParseCraftState(string? text, ICraft? craft, out CraftState state)
	{
		state = null!;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}

		if (text.TrimStart().StartsWith("{", StringComparison.Ordinal))
		{
			try
			{
				var candidate = JsonSerializer.Deserialize<CraftState>(text, CraftStateJsonOptions);
				if (candidate is null ||
				    !string.Equals(candidate.Version, CraftPayloadVersion, StringComparison.OrdinalIgnoreCase) ||
				    candidate.Release is not null && (candidate.ActiveItemId != 0 || candidate.OutputItemIds is null ||
				        candidate.Release.RoomId <= 0 || candidate.Release.WorkerId <= 0 ||
				        candidate.OutputItemIds.Any(id => id <= 0)) ||
				    (craft is not null &&
				     (candidate.CraftId != craft.Id || candidate.Revision != craft.RevisionNumber)))
				{
					return false;
				}

				state = candidate with
				{
					PreExistingItemIds = candidate.PreExistingItemIds ?? [],
					TaskInputItemIds = candidate.TaskInputItemIds ?? [],
					OutputItemIds = candidate.OutputItemIds ?? [],
					Reservation = NormaliseReservation(candidate.Reservation)
				};
				return true;
			}
			catch (JsonException)
			{
				return false;
			}
		}

		var values = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);
		foreach (var field in text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			var pair = field.Split('=', 2, StringSplitOptions.TrimEntries);
			if (pair.Length == 2 && !values.TryAdd(pair[0], pair[1]))
			{
				return false;
			}
		}

		if (!values.TryGetValue("prefix", out var prefix) ||
		    !prefix.EqualTo(LegacyCraftPayloadPrefix) ||
		    !values.TryGetValue("craft", out var craftText) ||
		    !long.TryParse(craftText, out var craftId) ||
		    (craft is not null && craftId != craft.Id) ||
		    !values.TryGetValue("revision", out var revisionText) ||
		    !int.TryParse(revisionText, out var revision) ||
		    (craft is not null && revision != craft.RevisionNumber))
		{
			return false;
		}

		var activeItemId = values.TryGetValue("active", out var activeText) &&
		                   long.TryParse(activeText, out var parsedActive)
			? parsedActive
			: 0L;
		var preExisting = values.TryGetValue("pre", out var preText)
			? preText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			         .Select(x => long.TryParse(x, out var value) ? value : 0L)
			         .Where(x => x > 0)
			         .ToList()
			: [];
		state = new CraftState(
			LegacyCraftPayloadPrefix,
			craftId,
			revision,
			craft?.Name ?? $"craft #{craftId:N0}",
			activeItemId,
			preExisting,
			[],
			DateTimeOffset.MinValue,
			DateTimeOffset.MinValue,
			null,
			null,
			[]);
		return true;
	}

	private static bool TryParseStationState(string? text, out CraftStationReservation state)
	{
		state = null!;
		if (string.IsNullOrWhiteSpace(text) ||
		    !text.TrimStart().StartsWith("{", StringComparison.Ordinal))
		{
			return false;
		}

		try
		{
			var candidate = JsonSerializer.Deserialize<CraftStationReservation>(text, CraftStateJsonOptions);
			if (candidate is null || !candidate.Version.EqualTo(CraftStationPayloadVersion))
			{
				return false;
			}

			state = candidate;
			return true;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	private static CraftResourceReservation? NormaliseReservation(CraftResourceReservation? reservation)
	{
		if (reservation is null)
		{
			return null;
		}

		return reservation with
		{
			Inputs = reservation.Inputs?.Select(x => x with { ItemIds = x.ItemIds ?? [] }).ToList() ?? [],
			Tools = reservation.Tools ?? []
		};
	}

	private sealed record CraftState(
		string Version,
		long CraftId,
		int Revision,
		string CraftName,
		long ActiveItemId,
		IReadOnlyCollection<long> PreExistingItemIds,
		IReadOnlyCollection<long> TaskInputItemIds,
		DateTimeOffset ReservedAt,
		DateTimeOffset ExpiresAt,
		CraftResourceReservation? Reservation,
		CraftStationReservation? Station,
		IReadOnlyCollection<long> OutputItemIds,
		CraftRelease? Release = null);

	private sealed record CraftRelease(long RoomId, long WorkerId, bool Failed,
		IReadOnlyCollection<long>? ConsumedItemIds = null, IReadOnlyDictionary<long, int>? RetailQuantities = null);

	private sealed record CraftStationReservation(
		string Version,
		string Selector,
		[property: JsonPropertyName("CellId")] long? RoomId,
		long? ItemId,
		string Description,
		DateTimeOffset ReservedAt,
		DateTimeOffset ExpiresAt);
}
