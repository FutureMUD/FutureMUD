#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Employment;

namespace MudSharp.Economy.Analytics;

/// <summary>Current work for explicit staff reports. A failed attempt can already have a successful replacement.</summary>
internal sealed record ShopWorkReport(long ShopId, string Name, int Queued, int Working, int Blocked,
	IReadOnlyList<long> ReviewGoals)
{
	public bool NeedsReview => Blocked > 0 || ReviewGoals.Count > 0;

	internal static IReadOnlyList<ShopWorkReport> Capture(IEnumerable<IShop> shops, long? zoneId)
	{
		var rows = new List<ShopWorkReport>();
		var unloaded = new Dictionary<long, IShop>();
		foreach (var shop in shops.Where(x => !zoneId.HasValue || x.EconomicZone.Id == zoneId).DistinctBy(x => x.Id))
		{
			if (shop.HasUnloadedEmployment)
			{
				unloaded.Add(shop.Id, shop);
				continue;
			}

			Add(shop, shop.TaskBoard.ActiveTasks.Select(x => x.Status), shop.ManagerGoalBoard.Goals
				.Where(x => x.Status is ManagerGoalStatus.Failed or ManagerGoalStatus.Blocked)
				.Select(x => x.Id));
		}

		// Reading an unopened shop's boards would initialise the host and could flush unrelated changes.
		if (unloaded.Count > 0)
		{
			using (new FMDB())
			{
				foreach (var ids in unloaded.Keys.Chunk(1000))
				{
					var tasks = FMDB.Context.EmploymentActiveTasks.AsNoTracking()
						.Where(x => x.EmploymentHostState.HostType == nameof(EmploymentHostType.Shop) &&
						            ids.Contains(x.EmploymentHostState.HostId) &&
						            (x.Status == (int)EmploymentTaskStatus.Pending || x.Status == (int)EmploymentTaskStatus.Assigned ||
						             x.Status == (int)EmploymentTaskStatus.InProgress || x.Status == (int)EmploymentTaskStatus.Blocked))
						.Select(x => new { x.EmploymentHostState.HostId, x.Status })
						.ToLookup(x => x.HostId, x => (EmploymentTaskStatus)x.Status);
					var goals = FMDB.Context.EmploymentManagerGoals.AsNoTracking()
						.Where(x => x.EmploymentHostState.HostType == nameof(EmploymentHostType.Shop) &&
						            ids.Contains(x.EmploymentHostState.HostId) &&
						            (x.Status == (int)ManagerGoalStatus.Failed || x.Status == (int)ManagerGoalStatus.Blocked))
						.Select(x => new { x.EmploymentHostState.HostId, x.RuntimeId })
						.ToLookup(x => x.HostId, x => x.RuntimeId);
					foreach (var id in ids)
					{
						Add(unloaded[id], tasks[id], goals[id]);
					}
				}
			}
		}

		return rows.OrderByDescending(x => x.NeedsReview).ThenBy(x => x.ShopId).ToList();

		void Add(IShop shop, IEnumerable<EmploymentTaskStatus> tasks, IEnumerable<long> goals)
		{
			var queued = 0;
			var working = 0;
			var blocked = 0;
			foreach (var task in tasks)
			{
				switch (task)
				{
					case EmploymentTaskStatus.Pending:
						queued++;
						break;
					case EmploymentTaskStatus.Assigned:
					case EmploymentTaskStatus.InProgress:
						working++;
						break;
					case EmploymentTaskStatus.Blocked:
						blocked++;
						break;
				}
			}

			var review = goals.Order().ToArray();
			if (queued + working + blocked + review.Length > 0)
			{
				rows.Add(new ShopWorkReport(shop.Id, shop.Name, queued, working, blocked, review));
			}
		}
	}
}
