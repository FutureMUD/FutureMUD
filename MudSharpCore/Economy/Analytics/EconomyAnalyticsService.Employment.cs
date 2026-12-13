#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Magic.Lifecycle;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework;
using MudSharp.NPC;
using MudSharp.NPC.AI;

namespace MudSharp.Economy.Analytics;

public sealed partial class EconomyAnalyticsService
{
	public EconomyEmploymentMarket GetEmploymentMarket(long? economicZoneId = null)
	{
		return BuildEmploymentMarket(EmploymentHostDiscovery.LoadedHosts(_gameworld), _gameworld.JobListings,
			_gameworld.NPCs.Concat(EmploymentHiringPass.DormantWorkers(_gameworld)), economicZoneId, character => character.Location is null
				? null : ResolveRoomZone(character.Location.Id));
	}

	private sealed record MarketContract(long EmployeeId, EmploymentRole Role, bool IsNpc);
	private sealed record MarketOpening(long Id, EmploymentRole Role, bool NpcsOnly, int Vacancies);

	private sealed class HostMarket(IEmploymentHost host)
	{
		public IEmploymentHost Host { get; } = host;
		public List<MarketContract> Contracts { get; } = [];
		public List<MarketOpening> Openings { get; } = [];
	}

	private static List<HostMarket> ReadHostMarkets(IEnumerable<IEmploymentHost> hosts, long? zoneId)
	{
		var markets = hosts.DistinctBy(x => (x.FrameworkItemType, x.Id))
			.Select(x => new HostMarket(x))
			.ToList();
		var unloaded = new Dictionary<(string Type, long Id), HostMarket>();
		foreach (var market in markets)
		{
			var host = market.Host;
			if (host.HasUnloadedEmployment)
			{
				unloaded.Add((host.EmploymentHostType.ToString(), host.Id), market);
				continue;
			}

			market.Contracts.AddRange(host.EmploymentContracts
				.Where(x => x.Status is EmploymentStatus.Active or EmploymentStatus.Suspended)
				.Select(x => new MarketContract(x.Employee.Id, x.Role, x.Employee is INPC)));
			if (!zoneId.HasValue || EmploymentClock.EconomicZone(host)?.Id == zoneId)
			{
				market.Openings.AddRange(host.JobOpenings
					.Where(x => x.AcceptsApplications)
					.Select(x => new MarketOpening(x.Id, x.Role, x.NpcApplicationsOnly,
						Math.Max(0, x.MaxPositions - x.OccupiedPositions))));
			}
		}

		if (unloaded.Count > 0)
		{
			ReadPersistedMarkets(unloaded);
		}

		return markets;
	}

	// Never initialise a host for a report. Loading a full host can create a board and save
	// the ambient context. IDs overlap across host types, and opening IDs are local to a host.
	private static void ReadPersistedMarkets(Dictionary<(string Type, long Id), HostMarket> unloaded)
	{
		using (new FMDB())
		{
			var context = FMDB.Context;
			var pending = SpellOwnedNpcService.PendingActivationCharacterIds(context);
			foreach (var ids in unloaded.Keys.Select(x => x.Id).Distinct().Chunk(1000))
			{
				var occupied = new Dictionary<(long StateId, long OpeningId), int>();
				var contracts = from contract in context.EmploymentContracts.AsNoTracking()
				                join employee in context.Characters on contract.EmployeeId equals employee.Id
				                let state = contract.EmploymentHostState
				                where ids.Contains(state.HostId) &&
				                      (contract.Status == (int)EmploymentStatus.Active ||
				                       contract.Status == (int)EmploymentStatus.Suspended) &&
				                      employee.Id != 0 && !employee.IsArchived && !pending.Contains(employee.Id)
				                select new
				                {
					                state.HostType, state.HostId, contract.EmploymentHostStateId,
					                contract.EmployeeId, contract.Role, contract.OriginOpeningId,
					                IsNpc = employee.Guest == null && employee.NpcsCharacter.Any()
				                };
				foreach (var row in contracts)
				{
					if (!unloaded.TryGetValue((row.HostType, row.HostId), out var market))
					{
						continue;
					}

					market.Contracts.Add(new MarketContract(row.EmployeeId, (EmploymentRole)row.Role, row.IsNpc));
					if (row.OriginOpeningId is { } openingId)
					{
						var key = (row.EmploymentHostStateId, openingId);
						occupied[key] = occupied.GetValueOrDefault(key) + 1;
					}
				}

				var openings = context.EmploymentJobOpenings.AsNoTracking()
					.Where(x => x.Status == (int)JobOpeningStatus.Open && ids.Contains(x.EmploymentHostState.HostId))
					.Select(x => new
					{
						x.EmploymentHostState.HostType, x.EmploymentHostState.HostId, x.EmploymentHostStateId,
						x.RuntimeId, x.Role, x.NpcApplicationsOnly, x.MaxPositions
					});
				foreach (var row in openings)
				{
					var filled = occupied.GetValueOrDefault((row.EmploymentHostStateId, row.RuntimeId));
					if (filled < row.MaxPositions && unloaded.TryGetValue((row.HostType, row.HostId), out var market))
					{
						market.Openings.Add(new MarketOpening(row.RuntimeId, (EmploymentRole)row.Role,
							row.NpcApplicationsOnly, row.MaxPositions - filled));
					}
				}
			}
		}
	}

	internal static EconomyEmploymentMarket BuildEmploymentMarket(IEnumerable<IEmploymentHost> hosts,
		IEnumerable<IJobListing> listings, IEnumerable<ICharacter> npcs, long? zoneId,
		Func<ICharacter, long?> characterZone)
	{
		var allHosts = ReadHostMarkets(hosts, zoneId);
		var allListings = listings.ToList();
		var employedIds = allHosts.SelectMany(x => x.Contracts).Select(x => x.EmployeeId)
			.Concat(allListings.SelectMany(x => x.ActiveJobs).Where(x => !x.IsJobComplete)
				.Select(x => x.Character.Id)).ToHashSet();
		var selectedHosts = allHosts.Where(x => !zoneId.HasValue || EmploymentClock.EconomicZone(x.Host)?.Id == zoneId)
			.ToList();
		var contracts = selectedHosts.SelectMany(x => x.Contracts).Where(x => x.IsNpc).ToList();
		var openings = selectedHosts.SelectMany(x => x.Openings).ToList();
		var legacyListings = allListings.Where(x => !zoneId.HasValue || x.EconomicZone.Id == zoneId).ToList();
		var jobs = selectedHosts.SelectMany(host => host.Openings.Select(x =>
			new EconomyJobOpening(host.Host.EmploymentHostName, x.Role.DescribeEnum(), x.Id, false,
				!x.NpcsOnly, x.Vacancies))).ToList();
		jobs.AddRange(legacyListings.Where(x => x.IsReadyToBePosted && !x.IsArchived)
			.Select(x => new EconomyJobOpening(x.Employer.Name, new string((x.Name ?? string.Empty).Where(c => !char.IsControl(c)).ToArray()), x.Id, true, true,
				x.MaximumNumberOfSimultaneousEmployees <= 0 ? null :
					Math.Max(0, x.MaximumNumberOfSimultaneousEmployees - x.ActiveJobs.Count(y => !y.IsJobComplete))))
			.Where(x => x.VacantPositions is null or > 0));
		var free = npcs.OfType<INPC>().DistinctBy(x => x.Id)
			.Where(x => !employedIds.Contains(x.Id) && !x.State.HasFlag(CharacterState.Dead))
			.Where(x => !zoneId.HasValue || characterZone(x) == zoneId)
			.Select(x => x.AIs.OfType<EmploymentWorkerAI>().Where(y => y.SearchEnabled).ToList())
			.Where(x => x.Count > 0).ToList();
		var capabilities = Enum.GetValues<EmploymentAICapability>().ToDictionary(x => x.DescribeEnum(),
			x => free.Count(y => y.Any(z => z.Capabilities.Contains(x))));
		var hostRows = selectedHosts.Select(market => new EconomyEmploymentBreakdown(
			$"{market.Host.EmploymentHostName} ({market.Host.EmploymentHostType.DescribeEnum()} #{market.Host.Id})",
			market.Contracts.Where(x => x.IsNpc).Select(x => x.EmployeeId).Distinct().Count(),
			market.Openings.Count, market.Openings.Sum(x => x.Vacancies)))
			.ToList();
		var roles = Enum.GetValues<EmploymentRole>().Select(role => new EconomyEmploymentBreakdown(
			role.DescribeEnum(), contracts.Where(x => x.Role == role).Select(x => x.EmployeeId).Distinct().Count(),
			openings.Count(x => x.Role == role),
			openings.Where(x => x.Role == role).Sum(x => x.Vacancies)))
			.ToList();
		return new EconomyEmploymentMarket(jobs, contracts.Select(x => x.EmployeeId)
			.Concat(legacyListings.SelectMany(x => x.ActiveJobs).Where(x => !x.IsJobComplete && x.Character is INPC)
				.Select(x => x.Character.Id)).Distinct().Count(), free.Count, hostRows, roles, capabilities);
	}

	internal static IReadOnlyDictionary<EconomyHoldingMetric, int> EmploymentCounts(EconomyEmploymentMarket market)
	{
		return new Dictionary<EconomyHoldingMetric, int>
		{
			[EconomyHoldingMetric.PcOpenJobPostings] = market.Openings.Count(x => x.AcceptsPcs),
			[EconomyHoldingMetric.NpcEmployed] = market.EmployedNpcs,
			[EconomyHoldingMetric.NpcFree] = market.FreeNpcs,
			[EconomyHoldingMetric.HostVacantPostings] = market.Openings.Count(x => !x.Legacy),
			[EconomyHoldingMetric.HostVacantPositions] = market.Openings.Where(x => !x.Legacy).Sum(x => x.VacantPositions ?? 0),
			[EconomyHoldingMetric.NpcMedicalWorkers] = market.Roles.First(x => x.Name == EmploymentRole.MedicalWorker.DescribeEnum()).EmployedNpcs,
			[EconomyHoldingMetric.NpcManagers] = market.Roles.First(x => x.Name == EmploymentRole.Manager.DescribeEnum()).EmployedNpcs,
			[EconomyHoldingMetric.FreeMedicalWorkers] = market.FreeCapabilities.GetValueOrDefault(EmploymentAICapability.CanPerformMedicalServices.DescribeEnum()),
			[EconomyHoldingMetric.FreeManagers] = market.FreeCapabilities.GetValueOrDefault(EmploymentAICapability.CanManageEmploymentHost.DescribeEnum())
		};
	}

	internal void AddEmploymentSnapshotEntries(Models.EconomySnapshot snapshot, EconomyEmploymentMarket market,
		EconomyVolumeResult volume, ICurrency primaryCurrency)
	{
		foreach (var (metric, count) in EmploymentCounts(market))
		{
			snapshot.Entries.Add(new Models.EconomySnapshotEntry
			{
				CurrencyId = primaryCurrency.Id, Metric = (int)metric,
				ControlBucket = (int)EconomicControlBucket.Institutional,
				Amount = count, GlobalBaseValue = count, EntityCount = count
			});
		}

		foreach (var currency in _gameworld.Currencies.Where(x => x.BaseCurrencyToGlobalBaseCurrencyConversion > 0.0M))
		{
			foreach (var (activity, metric) in new[]
			         {
				         (EconomicActivityType.Wage, EconomyHoldingMetric.PcJobIncome),
				         (EconomicActivityType.ProjectPayment, EconomyHoldingMetric.PcProjectIncome),
				         (EconomicActivityType.ClanPayment, EconomyHoldingMetric.PcClanIncome)
			         })
			{
				var value = volume.PcIncome.GetValueOrDefault((currency.Id, activity));
				snapshot.Entries.Add(new Models.EconomySnapshotEntry
				{
					CurrencyId = currency.Id, Metric = (int)metric,
					ControlBucket = (int)EconomicControlBucket.DirectPc,
					GlobalBaseValue = value, Amount = volume.PcIncomeNative.GetValueOrDefault((currency.Id, activity))
				});
			}
		}
	}
}
