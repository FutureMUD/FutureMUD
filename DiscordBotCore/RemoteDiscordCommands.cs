#nullable enable

using DSharpPlus.SlashCommands;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

[SlashCommandGroup("events", "Private scripted events for your linked account")]
public sealed class EventCommands : ApplicationCommandModule
{
	[SlashCommand("list", "List your currently available scripted events")]
	public Task ListAsync(InteractionContext context, [Option("page", "Optional page")] long? page = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "events.list", page);

	[SlashCommand("show", "Read your event and its current question")]
	public Task ShowAsync(InteractionContext context, [Option("id", "Your event assignment ID")] long id,
		[Option("page", "Optional page")] long? page = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "events.show", id, page);

	[SlashCommand("answer", "Submit a response for confirmation")]
	public Task AnswerAsync(InteractionContext context, [Option("id", "Your event assignment ID")] long id,
		[Option("prompt", "Prompt token from events show")] string prompt,
		[Option("response", "Option number or your complete text")] string response) =>
		RemoteDiscordCommands.SubmitAsync(context, "events.answer", id, prompt, response);

	[SlashCommand("alerts", "View or change private event alerts")]
	public Task AlertsAsync(InteractionContext context, [Option("enabled", "Enable event alerts")] bool? enabled = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "events.alerts", enabled);
}

[SlashCommandGroup("game", "Public information about the game")]
public sealed class GameCommands : ApplicationCommandModule
{
	[SlashCommand("landmarks", "List visible landmarks in room ID order")]
	public Task LandmarksAsync(InteractionContext context,
		[Option("after", "Show landmarks after this room ID")] long? after = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "game.landmarks", after);

	[SlashCommand("landmark", "View a landmark from the directory")]
	public Task LandmarkAsync(InteractionContext context, [Option("id", "Room ID from the landmark list")] long id) =>
		RemoteDiscordCommands.SubmitAsync(context, "game.landmark", id);

	[SlashCommand("info", "Game description, links, connection information and maintenance notice")]
	public Task InfoAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "game.info");

	[SlashCommand("helpsearch", "Search public helpfiles and command help")]
	public Task HelpSearchAsync(InteractionContext context, [Option("query", "Words to search for")] string query) =>
		RemoteDiscordCommands.SubmitAsync(context, "game.helpsearch", query);

	[SlashCommand("time", "Show current game time at a published place")]
	public Task TimeAsync(InteractionContext context, [Option("place", "Published clock or place")] string place) =>
		RemoteDiscordCommands.SubmitAsync(context, "game.time", place);

	[SlashCommand("calendar", "Show a published game calendar")]
	public Task CalendarAsync(InteractionContext context, [Option("calendar", "Calendar name")] string calendar,
		[Option("year", "Optional game year")] long? year = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "game.calendar", calendar, year);

	[SlashCommand("weather", "Show public conditions for a published weather region")]
	public Task WeatherAsync(InteractionContext context, [Option("region", "Published weather region")] string region) =>
		RemoteDiscordCommands.SubmitAsync(context, "game.weather", region);

	[SlashCommand("chargenguide", "Show published character creation guidance")]
	public Task ChargenGuideAsync(InteractionContext context,
		[Option("topic", "Optional guidance topic")] string? topic = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "game.chargenguide", topic);
}

[SlashCommandGroup("account", "Private account self-service")]
public sealed class AccountCommands : ApplicationCommandModule
{
	[SlashCommand("linkstatus", "Show the MUD account currently linked to you")]
	public Task LinkStatusAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "account.linkstatus");

	[SlashCommand("unlink", "Remove your Discord to MUD account link")]
	public Task UnlinkAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "account.unlink");

	[SlashCommand("resources", "Show your account chargen resources")]
	public Task ResourcesAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "account.resources");

	[SlashCommand("applications", "Show your character applications and their status")]
	public Task ApplicationsAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "account.applications");

	[SlashCommand("options", "Show the current stage of one of your chargen drafts")]
	public Task OptionsAsync(InteractionContext context, [Option("draftid", "Your draft application ID")] long draftId) =>
		RemoteDiscordCommands.SubmitAsync(context, "account.options", draftId);

	[SlashCommand("notifications", "Show or change your private game notification settings")]
	public Task NotificationsAsync(InteractionContext context,
		[Option("enabled", "Whether notifications should be enabled")] bool? enabled = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "account.notifications", enabled);
}

[SlashCommandGroup("admin", "Private staff reports and administration")]
public sealed class AdminCommands : ApplicationCommandModule
{
	[SlashCommand("applications", "List submitted applications awaiting review")]
	public Task ApplicationsAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "admin.applications");

	[SlashCommand("accountsearch", "Find an account by name or ID")]
	public Task AccountSearchAsync(InteractionContext context, [Option("query", "Account name or ID")] string query) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.accountsearch", query);

	[SlashCommand("accountnotes", "Read staff notes for an account")]
	public Task AccountNotesAsync(InteractionContext context,
		[Option("account", "Exact account name or ID")] string account) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.accountnotes", account);

	[SlashCommand("addnote", "Add a reasoned staff note to an account")]
	public Task AddNoteAsync(InteractionContext context, [Option("account", "Exact account name or ID")] string account,
		[Option("subject", "Short note subject")] string subject,
		[Option("text", "Note contents")] string text) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.addnote", account, subject, text);

	[SlashCommand("resources", "Award or deduct chargen resources with an audit reason")]
	public Task ResourcesAsync(InteractionContext context, [Option("account", "Exact account name or ID")] string account,
		[Option("resource", "Resource name")] string resource,
		[Option("amount", "Signed whole amount to change")] long amount,
		[Option("reason", "Reason for the change")] string reason) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.resources", account, resource, amount, reason);

	[SlashCommand("ban", "Suspend an account with a required reason")]
	public Task BanAsync(InteractionContext context, [Option("account", "Exact account name or ID")] string account,
		[Option("reason", "Reason for suspension")] string reason) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.ban", account, reason);

	[SlashCommand("unban", "Lift an account suspension with a required reason")]
	public Task UnbanAsync(InteractionContext context, [Option("account", "Exact account name or ID")] string account,
		[Option("reason", "Reason for lifting suspension")] string reason) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.unban", account, reason);

	[SlashCommand("maintenance", "Inspect or set login and chargen maintenance restrictions")]
	public Task MaintenanceAsync(InteractionContext context,
		[Option("setting", "login, accountlogin or chargen")] string? setting = null,
		[Option("enabled", "Set the selected restriction on or off")] bool? enabled = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.maintenance", setting, enabled);

	[SlashCommand("connections", "Show connected users and session states")]
	public Task ConnectionsAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "admin.connections");

	[SlashCommand("performance", "Show bounded runtime performance counters")]
	public Task PerformanceAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "admin.performance");

	[SlashCommand("census", "Show bounded runtime actor and schedule counts")]
	public Task CensusAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "admin.census");

	[SlashCommand("actionlog", "Search attributed Discord operation results")]
	public Task ActionLogAsync(InteractionContext context,
		[Option("operation", "Optional operation name")] string? operation = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.actionlog", operation);

	[SlashCommand("deauthorise", "Revoke Discord bot administrator access")]
	public Task DeauthoriseAsync(InteractionContext context,
		[Option("userid", "Discord user ID")] string discordUserId,
		[Option("reason", "Reason for revocation")] string reason) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.deauthorise", discordUserId, reason);

	[SlashCommand("resourceaudit", "Audit account chargen-resource balances")]
	public Task ResourceAuditAsync(InteractionContext context,
		[Option("resource", "Optional resource name")] string? resource = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "admin.resourceaudit", resource);
}

[SlashCommandGroup("npc", "Private reports on active NPCs and their AI")]
public sealed class NpcCommands : ApplicationCommandModule
{
	[SlashCommand("overview", "Show active NPCs by AI type, unassigned NPCs and live group controllers")]
	public Task OverviewAsync(InteractionContext context, [Option("page", "Page of AI types and group controllers")] long? page = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "npc.overview", page);

	[SlashCommand("group", "Show the members of one live group controller")]
	public Task GroupAsync(InteractionContext context, [Option("id", "Group controller ID from /npc overview")] long id,
		[Option("page", "Page of group members")] long? page = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "npc.group", id, page);
}

[SlashCommandGroup("justice", "Private jurisdiction reports")]
public sealed class JusticeCommands : ApplicationCommandModule
{
	[SlashCommand("status", "List jurisdictions or inspect one court, its waiting defendants and active patrols")]
	public Task StatusAsync(InteractionContext context,
		[Option("jurisdiction", "Jurisdiction ID or exact name, omit to list jurisdictions")] string? jurisdiction = null,
		[Option("page", "Page of jurisdictions or court and patrol entries")] long? page = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "justice.status", jurisdiction, page);
}

[SlashCommandGroup("storyteller", "Private AI storyteller reports and controls")]
public sealed class StorytellerCommands : ApplicationCommandModule
{
	[SlashCommand("overview", "Show storyteller states, work, usage and failures since startup")]
	public Task OverviewAsync(InteractionContext context, [Option("after", "Continue after this storyteller ID")] long? after = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "storyteller.overview", after);

	[SlashCommand("status", "Inspect workload, per-role usage and recent failures")]
	public Task StatusAsync(InteractionContext context, [Option("target", "Storyteller ID or exact name")] string target) =>
		RemoteDiscordCommands.SubmitAsync(context, "storyteller.status", target);

	[SlashCommand("pause", "Pause one storyteller, cancelling active and discarding queued work")]
	public Task PauseAsync(InteractionContext context, [Option("target", "Storyteller ID or exact name")] string target) =>
		RemoteDiscordCommands.SubmitAsync(context, "storyteller.pause", target);

	[SlashCommand("resume", "Resume one paused storyteller for new work")]
	public Task ResumeAsync(InteractionContext context, [Option("target", "Storyteller ID or exact name")] string target) =>
		RemoteDiscordCommands.SubmitAsync(context, "storyteller.resume", target);
}

[SlashCommandGroup("economy", "Private economy reports and controls")]
public sealed class EconomyCommands : ApplicationCommandModule
{
	[SlashCommand("digest", "Inspect or change your private reserve shortfall and overdue snapshot alerts")]
	public Task DigestAsync(InteractionContext context, [Option("enabled", "Enable or disable your own digest")] bool? enabled = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.digest", enabled);

	[SlashCommand("summary", "Summarise money supply, reserves, activity and warnings")]
	public Task SummaryAsync(InteractionContext context, [Option("zoneid", "Optional economic zone ID")] long? zoneId = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.summary", zoneId);

	[SlashCommand("search", "Search economic receipts for a subject")]
	public Task SearchAsync(InteractionContext context, [Option("query", "Full economy search query, including any before cursor")] string query) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.search", query);

	[SlashCommand("money", "Show currency totals and control buckets")]
	public Task MoneyAsync(InteractionContext context, [Option("zoneid", "Optional economic zone ID")] long? zoneId = null,
		[Option("currencyid", "Optional currency ID")] long? currencyId = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.money", zoneId, currencyId);

	[SlashCommand("holdings", "Show detailed current economic custody")]
	public Task HoldingsAsync(InteractionContext context, [Option("zoneid", "Optional economic zone ID")] long? zoneId = null,
		[Option("currencyid", "Optional currency ID")] long? currencyId = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.holdings", zoneId, currencyId);

	[SlashCommand("volume", "Compare exchange and movement across a real or game-time window")]
	public Task VolumeAsync(InteractionContext context,
		[Option("window", "day, week, month, mudday, mudweek, mudmonth or period")] string window,
		[Option("zoneid", "Optional economic zone ID")] long? zoneId = null,
		[Option("currencyid", "Optional currency ID")] long? currencyId = null,
		[Option("periodid", "Optional financial period ID")] long? periodId = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.volume", window, zoneId, currencyId, periodId);

	[SlashCommand("income", "Show settled ordinary player income")]
	public Task IncomeAsync(InteractionContext context,
		[Option("window", "day, week, month, mudday, mudweek, mudmonth or period")] string window,
		[Option("zoneid", "Optional economic zone ID")] long? zoneId = null,
		[Option("currencyid", "Optional currency ID")] long? currencyId = null,
		[Option("periodid", "Optional financial period ID")] long? periodId = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.income", window, zoneId, currencyId, periodId);

	[SlashCommand("employment", "Show current jobs, openings and worker capability")]
	public Task EmploymentAsync(InteractionContext context, [Option("zoneid", "Optional economic zone ID")] long? zoneId = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.employment", zoneId);

	[SlashCommand("trends", "Show a bounded economy trend series")]
	public Task TrendsAsync(InteractionContext context, [Option("metric", "Trend metric")] string metric,
		[Option("classification", "Optional volume classification")] string? classification = null,
		[Option("zoneid", "Optional economic zone ID")] long? zoneId = null,
		[Option("currencyid", "Optional currency ID")] long? currencyId = null,
		[Option("count", "Number of points, 1 to 100")] long? count = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.trends", metric, classification, zoneId, currencyId, count);

	[SlashCommand("wealth", "Show a bounded PC-controlled wealth ranking")]
	public Task WealthAsync(InteractionContext context, [Option("zoneid", "Optional economic zone ID")] long? zoneId = null,
		[Option("currencyid", "Optional currency ID")] long? currencyId = null,
		[Option("count", "Number of results, 1 to 100")] long? count = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.wealth", zoneId, currencyId, count);

	[SlashCommand("risks", "Show current economy risk signals")]
	public Task RisksAsync(InteractionContext context, [Option("zoneid", "Optional economic zone ID")] long? zoneId = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.risks", zoneId);

	[SlashCommand("snapshotstatus", "Show economy snapshot schedule and history coverage")]
	public Task SnapshotStatusAsync(InteractionContext context) => RemoteDiscordCommands.SubmitAsync(context, "economy.snapshotstatus");

	[SlashCommand("snapshot", "Capture current economy state")]
	public Task SnapshotAsync(InteractionContext context, [Option("zoneid", "Optional economic zone ID")] long? zoneId = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.snapshot", zoneId);

	[SlashCommand("configure", "Configure economy snapshot behavior")]
	public Task ConfigureAsync(InteractionContext context, [Option("setting", "snapshots, interval, rollover or currency")] string setting,
		[Option("value", "New validated setting value")] string value) =>
		RemoteDiscordCommands.SubmitAsync(context, "economy.configure", setting, value);
}

[SlashCommandGroup("hooks", "Discover and execute approved game actions")]
public sealed class DiscordHookCommands : ApplicationCommandModule
{
	[SlashCommand("list", "List hooks available to you")]
	public Task ListAsync(InteractionContext context, [Option("category", "Optional hook category")] string? category = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "hooks.list", category);

	[SlashCommand("show", "Inspect a hook's purpose, access and usage")]
	public Task ShowAsync(InteractionContext context, [Option("hook", "Hook name or ID")] string hook) =>
		RemoteDiscordCommands.SubmitAsync(context, "hooks.show", hook);

	[SlashCommand("run", "Run an approved game action")]
	public Task RunAsync(InteractionContext context, [Option("hook", "Hook name or ID")] string hook,
		[Option("arguments", "Validated action arguments")] string arguments = "") =>
		RemoteDiscordCommands.SubmitAsync(context, "hooks.run", hook, arguments);

	[SlashCommand("history", "Show permitted recent hook invocations")]
	public Task HistoryAsync(InteractionContext context, [Option("hook", "Optional hook name or ID")] string? hook = null) =>
		RemoteDiscordCommands.SubmitAsync(context, "hooks.history", hook);

	[SlashCommand("result", "Retrieve a durable hook result")]
	public Task ResultAsync(InteractionContext context, [Option("invocation", "Invocation ID")] string invocation) =>
		RemoteDiscordCommands.SubmitAsync(context, "hooks.result", invocation);

	[SlashCommand("enabled", "Enable or disable a hook")]
	public Task EnabledAsync(InteractionContext context, [Option("hook", "Hook name or ID")] string hook,
		[Option("enabled", "Whether the hook should be enabled")] bool enabled) =>
		RemoteDiscordCommands.SubmitAsync(context, "hooks.enabled", hook, enabled);
}
