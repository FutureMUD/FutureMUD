#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Discord;

internal interface IDiscordRemoteStore
{
	DiscordAccountLink? FindLink(string userId);
	void SaveLink(DiscordAccountLink link);
	IReadOnlyList<DiscordAccountLink> EconomyDigestSubscribers();
	bool TryAdvanceEconomyDigest(DiscordAccountLink link, string state);
	void RemoveLink(string userId);
	IReadOnlyList<DiscordHook> Hooks();
	void SaveHook(DiscordHook hook);
	DiscordRemoteInvocation? FindInvocation(string id);
	void SaveInvocation(DiscordRemoteInvocation invocation);
	IReadOnlyList<DiscordRemoteInvocation> RecentInvocations();
	bool HookInvokedSince(long hookId, DateTime cutoff);
	string? GetSetting(string key);
	void SetSetting(string key, string value);
	void Recover();
}

internal sealed class DiscordRemoteStore : IDiscordRemoteStore
{
	private static IQueryable<DiscordAccountLink> EligibleDigestLinks() => FMDB.Context.DiscordAccountLinks
		.Where(x => x.EconomyRiskDigestState != null && x.Account.AccessStatus == (int)Accounts.AccountStatus.Normal &&
		            x.Account.AuthorityGroup.AuthorityLevel >= (int)Accounts.PermissionLevel.Admin);

	public IReadOnlyList<DiscordAccountLink> EconomyDigestSubscribers()
	{
		using (new FMDB()) { return EligibleDigestLinks().AsNoTracking().ToList(); }
	}

	public bool TryAdvanceEconomyDigest(DiscordAccountLink link, string state)
	{
		using (new FMDB())
		{
			return EligibleDigestLinks().Where(x => x.DiscordUserId == link.DiscordUserId && x.AccountId == link.AccountId &&
				x.CreatedUtc == link.CreatedUtc && x.EconomyRiskDigestState == link.EconomyRiskDigestState)
				.ExecuteUpdate(s => s.SetProperty(x => x.EconomyRiskDigestState, state)) == 1;
		}
	}

	public DiscordAccountLink? FindLink(string userId)
	{
		using (new FMDB())
		{
			return FMDB.Context.DiscordAccountLinks.AsNoTracking().FirstOrDefault(x => x.DiscordUserId == userId);
		}
	}

	public void SaveLink(DiscordAccountLink link)
	{
		using (new FMDB())
		{
			var current = FMDB.Context.DiscordAccountLinks.Find(link.DiscordUserId);
			if (current is null)
			{
				FMDB.Context.DiscordAccountLinks.Add(link);
			}
			else
			{
				FMDB.Context.Entry(current).CurrentValues.SetValues(link);
			}
			FMDB.Context.SaveChanges();
		}
	}

	public void RemoveLink(string userId)
	{
		using (new FMDB())
		{
			var link = FMDB.Context.DiscordAccountLinks.Find(userId);
			if (link is not null)
			{
				FMDB.Context.DiscordAccountLinks.Remove(link);
			}
			foreach (var pending in FMDB.Context.DiscordRemoteInvocations
				         .Where(x => x.DiscordUserId == userId && x.Status == "confirmation"))
			{
				pending.Status = "cancelled";
				pending.ConfirmationId = null;
				pending.ResultText = "Account link revoked.";
				pending.UpdatedUtc = DateTime.UtcNow;
			}
			FMDB.Context.SaveChanges();
		}
	}

	public IReadOnlyList<DiscordHook> Hooks()
	{
		using (new FMDB())
		{
			return FMDB.Context.DiscordHooks.AsNoTracking().OrderBy(x => x.Key).ToList();
		}
	}

	public void SaveHook(DiscordHook hook)
	{
		using (new FMDB())
		{
			if (hook.Id == 0)
			{
				FMDB.Context.DiscordHooks.Add(hook);
			}
			else
			{
				var current = FMDB.Context.DiscordHooks.Find(hook.Id) ??
				              throw new ArgumentException("That Discord hook no longer exists.");
				FMDB.Context.Entry(current).CurrentValues.SetValues(hook);
			}
			FMDB.Context.SaveChanges();
		}
	}

	public DiscordRemoteInvocation? FindInvocation(string id)
	{
		using (new FMDB())
		{
			var row = FMDB.Context.DiscordRemoteInvocations.AsNoTracking().FirstOrDefault(x => x.Id == id);
			if (row is not null) MaskExpiredDetails(row, DateTime.UtcNow);
			return row;
		}
	}

	public void SaveInvocation(DiscordRemoteInvocation invocation)
	{
		MaskExpiredDetails(invocation, DateTime.UtcNow);
		using (new FMDB())
		{
			var current = FMDB.Context.DiscordRemoteInvocations.Find(invocation.Id);
			if (current is null)
			{
				FMDB.Context.DiscordRemoteInvocations.Add(invocation);
			}
			else
			{
				FMDB.Context.Entry(current).CurrentValues.SetValues(invocation);
			}
			FMDB.Context.SaveChanges();
		}
	}

	public IReadOnlyList<DiscordRemoteInvocation> RecentInvocations()
	{
		using (new FMDB())
		{
			var rows = FMDB.Context.DiscordRemoteInvocations.AsNoTracking()
				.OrderByDescending(x => x.CreatedUtc).Take(200).ToList();
			var now = DateTime.UtcNow;
			foreach (var row in rows) MaskExpiredDetails(row, now);
			return rows;
		}
	}

	public bool HookInvokedSince(long hookId, DateTime cutoff)
	{
		using (new FMDB())
		{
			return FMDB.Context.DiscordRemoteInvocations.AsNoTracking().Any(x => x.HookId == hookId &&
				x.UpdatedUtc > cutoff && (x.Status == "invoking" || x.Status == "completed" ||
				                         x.Status == "failed" || x.Status == "indeterminate"));
		}
	}

	public string? GetSetting(string key)
	{
		using (new FMDB())
		{
			return FMDB.Context.DiscordIntegrationSettings.AsNoTracking()
				.Where(x => x.Key == key).Select(x => x.Value).FirstOrDefault();
		}
	}

	public void SetSetting(string key, string value)
	{
		using (new FMDB())
		{
			var setting = FMDB.Context.DiscordIntegrationSettings.Find(key);
			if (setting is null)
			{
				FMDB.Context.DiscordIntegrationSettings.Add(new DiscordIntegrationSetting { Key = key, Value = value });
			}
			else
			{
				setting.Value = value;
			}
			FMDB.Context.SaveChanges();
		}
	}

	internal const string ExpiredText = "Detailed output expired under the 30-day retention policy. The recorded execution will not be repeated.";

	internal static void MaskExpiredDetails(DiscordRemoteInvocation row, DateTime utcNow)
	{
		if (!row.DetailsExpired && row.CreatedUtc >= utcNow.AddDays(-30)) return;
		row.DetailsExpired = true;
		row.Arguments = "";
		row.ResultText = ExpiredText;
		row.ConfirmationId = null;
		if (row.Status == "confirmation") row.Status = "expired";
	}

	internal static IQueryable<DiscordRemoteInvocation> ExpiredDetails(FuturemudDatabaseContext db, DateTime utcNow)
	{
		var cutoff = utcNow.AddDays(-30);
		return db.DiscordRemoteInvocations.Where(x => !x.DetailsExpired && x.CreatedUtc < cutoff);
	}

	// Keep every request ID and fingerprint. Expiry must never permit a replay.
	internal static int ExpireDetails(FuturemudDatabaseContext db, DateTime utcNow, int limit)
	{
		var eligible = ExpiredDetails(db, utcNow);
		var ids = eligible.OrderBy(x => x.CreatedUtc).ThenBy(x => x.Id).Select(x => x.Id).Take(limit).ToArray();
		return ids.Length == 0 ? 0 : eligible.Where(x => ids.Contains(x.Id))
			.ExecuteUpdate(setters => setters
				.SetProperty(x => x.DetailsExpired, true)
				.SetProperty(x => x.Arguments, "")
				.SetProperty(x => x.ResultText, ExpiredText)
				.SetProperty(x => x.ConfirmationId, (string?)null)
				.SetProperty(x => x.Status, x => x.Status == "confirmation" ? "expired" : x.Status));
	}

	public void Recover()
	{
		using (new FMDB())
		{
			foreach (var invocation in FMDB.Context.DiscordRemoteInvocations
				         .Where(x => x.Status == "invoking" || x.Status == "queued"))
			{
				invocation.Status = "indeterminate";
				invocation.ResultText = "Execution was interrupted. Inspect world state; this action will not be replayed.";
				invocation.UpdatedUtc = DateTime.UtcNow;
				MaskExpiredDetails(invocation, invocation.UpdatedUtc);
			}
			FMDB.Context.SaveChanges();
		}
	}
}
