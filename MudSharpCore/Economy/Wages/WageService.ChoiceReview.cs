#nullable enable
using MudSharp.Economy.Civil;
using MudSharp.Economy.Shoppers;
using MudSharp.Economy.Shops;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Wages;

internal static partial class WageService
{
	private static string? CheckChoices(IFuturemud world, WageGroup group, WageChoiceRevision[]? revisions = null)
	{
		var shoppers = Shoppers(world, group);
		var found = new Dictionary<long, bool>();
		if (revisions != null && (revisions.Length == 0 || revisions.DistinctBy(x => x.ShopperId).Count() != revisions.Length ||
		    revisions.Any(x => shoppers.All(y => y.Id != x.ShopperId))))
			return "Check the list of shoppers to change.";

		foreach (var shopper in shoppers)
		{
			var revision = revisions?.SingleOrDefault(x => x.ShopperId == shopper.Id);
			if (revision != null && (shopper.DraftChoices == null ||
			    !shopper.Choices.SequenceEqual(revision.Before) || !shopper.DraftChoices.SequenceEqual(revision.After)))
				return $"The draft for shopper #{shopper.Id} no longer matches the review.";

			var choices = revision?.After ?? shopper.Choices;
			if (!ValidPair(world, group, shopper)) return $"Check wage shopper #{shopper.Id} and its schedule.";
			if (shopper.ChoiceIssue(choices) is { } error) return $"Shopper #{shopper.Id}. {error}";
			var multiple = choices.Count != 0;
			foreach (var choice in multiple ? choices : new[] { shopper.Original })
			{
				// Preserve existing single-line groups, but an opt-in line must have
				// one set of limits for the group, even on different schedules.
				if (found.TryGetValue(choice.MerchandiseId, out var previous) && (multiple || previous))
					return $"Merchandise #{choice.MerchandiseId} appears on another wage visit.";
				found[choice.MerchandiseId] = multiple;
				if (multiple && (revision != null || Editable(group)) &&
				    (world.Shops.Get(choice.ShopId) is not Shop shop || !shop.HasHouseholdUnit(choice.MerchandiseId)))
					return $"No safe ordinary unit of merchandise #{choice.MerchandiseId} is available for review.";
			}
		}

		return null;
	}

	internal static string? PrepareReview(IFuturemud world, WageGroup group, out WageChoiceReview? review)
	{
		review = null;
		if (!group.Collecting || group.ShoppingReview != null)
			return "Choose a collecting wage group without a pending review.";
		var revisions = Shoppers(world, group).Where(x => x.DraftChoices != null)
			.Select(x => new WageChoiceRevision(x.Id, x.Choices.ToArray(), x.DraftChoices!.ToArray())).ToArray();
		if (revisions.Length == 0) return "There are no draft changes to approve.";
		if (CheckChoices(world, group, revisions) is { } error) return error;
		var now = Zone(world, group).FinancialPeriodReferenceCalendar.CurrentDateTime;
		var dates = group.Sources.Where(x => !x.Retired).Select(x => x.ClanId).Distinct()
			.Select(id => world.Clans.Get(id)?.NextPay).ToArray();
		if (dates.Length == 0 || dates.Any(x => x == null || x <= now))
			return "Check the next pay date of each enrolled employer.";
		review = new WageChoiceReview(Stamp(dates.Min()!), revisions);
		return null;
	}

	// Called on the world thread before collection. Leave a recorded same-day
	// visit on its existing rules until it succeeds, is skipped, or expires.
	private static WageGroup ReviewChoices(IFuturemud world, WageGroup group, MudDateTime now)
	{
		if (group.ShoppingReview is not { } review || Date(world, review.Effective) > now) return group;
		var registry = CivilRegistry.For(world);
		foreach (var shopper in Shoppers(world, group).Where(x => x.Slot.Length > 0))
		{
			var scheduled = Date(world, shopper.Slot);
			if (!scheduled.Date.Equals(now.Date)) continue;
			var cursor = registry.Get<Cursor>(group.ZoneId, "WageCursor", Key(shopper.Id));
			if (!VisitClosed(world, group, shopper, cursor, scheduled)) return group;
		}

		return Atomic(world, group.ZoneId, $"review:{group.Id}", () =>
		{
			var issue = CheckChoices(world, group, review.Revisions);
			if (issue == null)
			{
				foreach (var revision in review.Revisions)
					((WageShopper)world.Shoppers.Get(revision.ShopperId)!).ApplyRevision(revision);
			}

			var next = group with { ShoppingReview = null };
			Save(world, next);
			registry.Put(group.ZoneId, "WageChange", Guid.NewGuid().ToString("N"),
				new Amendment(group.Id, 0, Stamp(now), issue == null ? "Approved shopping choices activated."
						: $"Shopping revision rejected. {issue}", group, next, null, null));
			return next;
		});
	}
}
