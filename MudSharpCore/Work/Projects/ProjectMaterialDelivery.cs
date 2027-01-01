#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Magic;
using MudSharp.Server;
using MudSharp.Work.Projects.MaterialRequirements;
using ItemRow = MudSharp.Models.GameItem;
using ComponentRow = MudSharp.Models.GameItemComponent;

namespace MudSharp.Work.Projects;

internal static class ProjectMaterialDelivery
{
	internal static bool TryDeliver(IActiveProject project, ICharacter actor, IProjectMaterialRequirement requirement,
		IGameItem item, double quantity, ICurrency? currency, decimal amount, out string error)
	{
		error = string.Empty;
		if (item is not GameItem source || actor.Location is not Room room || item.Deleted || item.Destroyed ||
		    source.HasSupersedingInstance || source.NativeDeletionInProgress || SpellOwnedItemValuePolicy.ContainsTemporaryValue(item) ||
		    !double.IsFinite(quantity) || quantity <= 0)
		{
			error = "That material cannot be safely accepted.";
			return false;
		}

		ForeignCustodyTransferContext.EnsureItem(source, destructive: true);
		var byWeight = requirement is CommodityProjectMaterial or CommodityTagProjectMaterial;
		var whole = byWeight ? source.DropsWholeByWeight(quantity) : source.DropsWhole((int)quantity);
		var quantityComponent = byWeight
			? (GameItemComponent?)source.GetItemType<CommodityGameItemComponent>()
			: source.GetItemType<StackableGameItemComponent>();
		source.SettleStackSurface();
		actor.Gameworld.SaveManager.Flush();

		var deletion = whole ? source.BuildOrdinaryContainerDeletionPlan(projectMaterial: true) : null;
		if ((whole && deletion is null) || (!whole && quantityComponent is null))
		{
			error = "That item's custody or components cannot be safely settled for delivery.";
			return false;
		}

		// Even a small unpaid delivery of seed must be consumed in the same commit as its progress.
		var point = RouteSpatialService.Instance.GetEffectiveLocation(actor);
		GameItem? pile = null;
		if (amount > 0)
		{
			if (currency is null)
			{
				error = "This project has no currency for payment.";
				return false;
			}

			var coins = currency.FindCoinsForAmount(amount, out var exact);
			if (!exact || coins.Count == 0)
			{
				error = "The currency system could not produce a cash pile for that amount.";
				return false;
			}

			pile = (GameItem)CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency, coins, temporary: true);
			pile.SetCurrencyPreviewOwner(actor);
			pile.SetPreparedCurrencyCustody(null, null, point);
			point = point with { Layer = room.PrepareCurrencyInsertionLayer(pile) };
			if (!RouteSpatialService.Instance.TryValidateLocation(point, out _))
			{
				error = "You cannot receive the payment at your current location.";
				return false;
			}

			pile.SetPreparedCurrencyCustody(null, null, point);
		}

		var before = project.MaterialProgress[requirement];
		var after = Math.Min(project.RequiredQuantity(requirement), before + quantity);
		ItemRow? payout = null;
		(GameItemComponent Component, ComponentRow Row)[]? components = null;
		var committing = false;
		try
		{
			using var independent = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var db = FMDB.Context;
			using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);

			var phase = db.ActiveProjects.Where(x => x.Id == project.Id).Select(x => x.CurrentPhaseId).SingleOrDefault();
			var supply = db.ActiveProjectMaterials.Find(project.Id, requirement.Id);
			if (supply is null && pile is null && before == 0 && project.PlantingStock(requirement) is not null)
			{
				// New unpaid requirements need not have a row until their first contribution.
				supply = new() { ActiveProjectId = project.Id, ProjectMaterialRequirementsId = requirement.Id };
				db.ActiveProjectMaterials.Add(supply);
			}

			if (phase != project.CurrentPhase.Id || supply is null || supply.Progress != before ||
			    supply.PaymentPerUnit != project.MaterialPaymentRateFor(requirement))
			{
				error = "The project changed before this delivery could be settled. Check the project and try again.";
				return false;
			}

			if (pile is not null && !VirtualCashLedger.Debit(project, currency!, amount, actor, actor, "MaterialContributor",
			        $"Material payment for {requirement.Name} on project {project.Name}", null, null, out error,
			        project, $"Project #{project.Id:N0}"))
			{
				return false;
			}

			if (deletion is not null)
			{
				GameItem.StageOrdinaryDeletion(db, deletion);
			}
			else
			{
				StageQuantity(db, source, quantityComponent!, quantity);
			}

			supply.Progress = after;
			if (pile is not null)
			{
				payout = (ItemRow)pile.DatabaseInsert();
				components = pile.Components.Cast<GameItemComponent>()
					.Select(component => (component, (ComponentRow)component.DatabaseInsert()))
					.ToArray();
				db.RoomsGameItems.Add(new() { RoomId = room.Id, GameItem = payout });
			}
			db.SaveChanges();
			committing = true;
			transaction.Commit();
		}
		catch (Exception failure) when (ProjectPaymentService.IsPaymentDatabaseFailure(failure))
		{
			if (!committing || !LoanService.VerifyCommit(() => payout is not null
			        ? PayoutCommitted(payout.Id)
			        : ProgressCommitted(project.Id, requirement.Id, after),
				    () => System.Threading.Thread.Sleep(TimeSpan.FromSeconds(2))))
			{
				ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(failure,
					$"Project #{project.Id} material delivery rolled back", false));
				error = "The project could not settle this delivery. Your materials are still available. You can try again.";
				return false;
			}
		}

		// Publish the already durable coin pile before any author code can run on phase completion.
		if (pile is not null)
		{
			pile.ActivateCommittedCurrencyPayout(payout!, components!);
			actor.Gameworld.Add(pile);
			room.SetPreparedCurrencyRoomMembership(pile, true);
			RouteSpatialService.Instance.TrackPerceivable(pile);
		}
		if (deletion is not null) GameItem.PublishOrdinaryDeletion(deletion);
		requirement.SupplyItem(actor, source, project);
		project.FulfilMaterial(requirement, quantity);
		if (pile is null) return true;
		pile.FinishCurrencySplitLoading(() => !pile.Deleted && !pile.Destroyed);
		var received = !pile.Deleted && !pile.Destroyed && ReferenceEquals(actor.Location, room) &&
		               pile.DirectLocation == room && actor.Body.CanGet(pile, 0) && actor.Body.GetWithoutMerge(pile) is not null;
		if (!received) room.FinishPreparedCurrencyInsertion(pile, point);
		actor.OutputHandler.Send(
			$"The project pays you {currency!.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} for supplying {requirement.Name.ColourName()}.");
		if (!received && !pile.Deleted && pile.DirectLocation == room)
		{
			actor.OutputHandler.Send("You couldn't hold the cash, so it has been placed at your feet.");
		}

		return true;
	}

	private static void StageQuantity(FuturemudDatabaseContext db, GameItem source, GameItemComponent quantityComponent, double quantity)
	{
		var component = db.GameItemComponents.Find(quantityComponent.Id);
		var row = db.GameItems.Find(source.Id);
		if (component is null || component.GameItemId != source.Id || row is null)
		{
			throw new InvalidOperationException("The project's material is missing from its saved custody.");
		}

		var definition = XElement.Parse(component.Definition);
		if (quantityComponent is StackableGameItemComponent stack)
		{
			definition.SetAttributeValue("Quantity", stack.Quantity - (int)quantity);
			row.SurfaceLiquidData = source.ProjectMaterialStackRemainder(quantity / stack.Quantity);
		}
		else if (quantityComponent is CommodityGameItemComponent commodity)
		{
			definition.SetElementValue("Weight", commodity.Weight - quantity);
		}

		component.Definition = definition.ToString();
	}

	private static bool ProgressCommitted(long project, long requirement, double after)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
		return db.Database.SqlQuery<double>(
			$"SELECT Progress FROM ActiveProjectMaterials WHERE ActiveProjectId = {project} AND ProjectMaterialRequirementsId = {requirement} FOR UPDATE")
			.ToList().SingleOrDefault() == after;
	}

	private static bool PayoutCommitted(long id)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
		// The locking read settles a lost COMMIT reply before the game world can act on it.
		return db.Database.SqlQuery<long>($"SELECT Id FROM GameItems WHERE Id = {id} FOR UPDATE").ToList().Count != 0;
	}
}
