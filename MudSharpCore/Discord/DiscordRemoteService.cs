#nullable enable

using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using MudSharp.Accounts;
using MudSharp.Commands.Modules;
using MudSharp.Database;
using MudSharp.Models;
using CultureInfo = System.Globalization.CultureInfo;

namespace MudSharp.Discord;

internal sealed partial class DiscordRemoteService
{
	private readonly IFuturemud _world;
	private readonly IDiscordRemoteStore _store;
	private readonly Func<DateTime> _utcNow;
	private readonly Func<long, IAccount?> _resolveAccount;
	private readonly Func<IFuturemud, long, string, Action<bool, string>, string?> _submitEconomicSearch;
	private readonly Dictionary<ulong, (DateTime Window, int Count)> _rateLimits = [];
	private bool _recovered;

	internal DiscordRemoteService(IFuturemud world, IDiscordRemoteStore? store = null,
		Func<DateTime>? utcNow = null, Func<long, IAccount?>? resolveAccount = null,
		Func<IFuturemud, long, string, Action<bool, string>, string?>? submitEconomicSearch = null,
		Func<long, IReadOnlyDictionary<long, string>>? eventRecipients = null)
	{
		_world = world;
		_store = store ?? new DiscordRemoteStore();
		_eventRecipients = eventRecipients ?? EventRecipients;
		_utcNow = utcNow ?? (() => DateTime.UtcNow);
		_resolveAccount = resolveAccount ?? (id =>
		{
			using (new FMDB())
			{
				var row = FMDB.Context.Accounts.Find(id);
				return row is null ? null : world.TryAccount(row);
			}
		});
		_submitEconomicSearch = submitEconomicSearch ?? EconomyModule.SubmitRemoteEconomicSearch;
	}

	private string? GetPublishedSetting(string key) => _store.GetSetting(key);
	internal IReadOnlyList<DiscordHook> HookDefinitions => _store.Hooks();
	internal string? PublishedSetting(string key) => _store.GetSetting(key);

	internal void SetPublishedSetting(string key, string value)
	{
		if (key is not ("game.info" or "game.places" or "game.calendars" or "game.chargenguide" or
		    "security.guilds" or "security.channels"))
		{
			throw new ArgumentException("Unknown published Discord setting.");
		}
		if (value.Length > 12000)
		{
			throw new ArgumentException("Published values cannot exceed 12,000 characters.");
		}
		if (key is "game.places" or "game.calendars")
		{
			var mapping = JsonSerializer.Deserialize<Dictionary<string, long>>(value) ??
			              throw new ArgumentException("Supply an alias-to-ID JSON object.");
			if (mapping.Count > 100 || mapping.Any(x => string.IsNullOrWhiteSpace(x.Key) || x.Value <= 0))
			{
				throw new ArgumentException("Publish at most 100 aliases with positive IDs.");
			}
		}
		if (key == "game.chargenguide")
		{
			_ = JsonSerializer.Deserialize<Dictionary<string, string>>(value) ??
			    throw new ArgumentException("Supply a topic-to-public-helpfile JSON object.");
		}
		if (key.StartsWith("security.", StringComparison.Ordinal) && !ValidIdList(value))
		{
			throw new ArgumentException("Supply space/comma-separated Discord IDs, or none.");
		}
		_store.SetSetting(key, value);
	}

	internal void LinkVerifiedAccount(ulong discordUserId, long accountId)
	{
		if (discordUserId == 0 || accountId <= 0)
		{
			throw new ArgumentException("Invalid account binding.");
		}
		var existing = _store.FindLink(discordUserId.ToString(CultureInfo.InvariantCulture));
		if (existing is not null && existing.AccountId != accountId)
		{
			throw new ArgumentException("Unlink the existing Discord binding before linking another account.");
		}
		_store.SaveLink(existing ?? new DiscordAccountLink
		{
			DiscordUserId = discordUserId.ToString(CultureInfo.InvariantCulture),
			AccountId = accountId, CreatedUtc = _utcNow()
		});
	}

	internal DiscordRemoteResponse Process(DiscordRemoteRequest request) =>
		Process(request, null) ?? throw new InvalidOperationException("A deferred response requires a recipient.");

	internal DiscordRemoteResponse? Process(DiscordRemoteRequest request, Action<DiscordRemoteResponse>? completed)
	{
		// A JSON serializer may use six characters for each escaped UTF-16 code unit.
		// Keep the ordinary command limit and validate the decoded answer separately.
		var argumentLimit = request.Operation == "events.answer" ? EventTextLimit * 6 + 512 : 8000;
		if (request.RequestId == Guid.Empty || request.DiscordUserId == 0 || request.ChannelId == 0 ||
		    request.Operation is null || request.Arguments is null || request.Arguments.Length > argumentLimit)
		{
			return Response(request, "error", "Invalid Discord request.");
		}
		if (!_recovered)
		{
			_store.Recover();
			_recovered = true;
		}
		var now = _utcNow();
		if (!Admit(request.DiscordUserId, now))
		{
			return Response(request, "denied", "Too many requests. Please wait a minute.");
		}
		if (!AllowsContext(request))
		{
			return Response(request, "denied", "This Discord context is not permitted.");
		}
		var link = _store.FindLink(request.DiscordUserId.ToString(CultureInfo.InvariantCulture));
		var account = link is null ? null : _resolveAccount(link.AccountId);
		if (!DiscordRemotePolicy.CanUse(request.Operation, account))
		{
			return Response(request, "denied", "A verified account link with current permission is required.");
		}

		try
		{
			using var arguments = JsonDocument.Parse(string.IsNullOrWhiteSpace(request.Arguments) ? "{}" : request.Arguments);
			if (arguments.RootElement.ValueKind != JsonValueKind.Object)
			{
				throw new ArgumentException("Arguments must be a JSON object.");
			}
			var args = arguments.RootElement;
			DiscordHook? hook = null;
			if (request.Operation is "hooks.show" or "hooks.run" or "hooks.enabled")
			{
				hook = FindHook(TextArgument(args, "hook"));
				if (!CanSeeHook(hook, account!, request))
				{
					return Response(request, "denied", "There is no Discord hook available to you by that name.");
				}
				if (request.Operation == "hooks.run")
				{
					if ((int)account!.Authority.Level < hook.MinimumAuthority ||
					    !Allowed(hook.AllowedAccountIds, (ulong)account.Id) ||
					    !Allowed(hook.AllowedGuildIds, request.GuildId ?? 0) ||
					    !Allowed(hook.AllowedChannelIds, request.ChannelId))
					{
						return Response(request, "denied", "You may inspect this definition, but cannot execute it in this context.");
					}
				}
			}
			var fingerprint = Hash($"{request.DiscordUserId}|{request.GuildId}|{request.ChannelId}|{request.Operation}|{request.Arguments}");
			var existing = _store.FindInvocation(request.RequestId.ToString("D"));
			// A duplicate completion is a result lookup, not another attempt to validate/execute its old target state.
			if (existing is not null && existing.Status != "confirmation")
			{
				// Landmark visibility can change with the world, a prog edit or a staff demotion.
				if (request.Operation is "game.landmark" or "game.landmarks")
				{
					return Response(request, "denied", "Request a fresh landmark view to check current visibility.");
				}
				return existing.Fingerprint == fingerprint && existing.AccountId == account?.Id
					? FromInvocation(request, existing)
					: Response(request, "denied", "Request ID belongs to a different operation or account.");
			}
			if (request.Operation == "hooks.run") { ValidateRunnableHook(hook!); }
			var privateEvent = request.Operation.StartsWith("events.", StringComparison.Ordinal);
			var reply = request.Operation == "events.answer" ? PrepareEventReply(args, account!.Id) : null;
			string? confirmationPrompt = reply?.Confirmation;
			var definitionFingerprint = reply is not null ? reply.View.Token : hook is not null ? HookFingerprint(hook) :
				DiscordRemotePolicy.RequiresConfirmation(request.Operation, request.Arguments) &&
				request.Operation is not ("account.unlink" or "admin.deauthorise")
					? Hash(ReportConfirmationFingerprint(request, account, out confirmationPrompt)) : "";
			if (existing is not null)
			{
				if (existing.Fingerprint != fingerprint || existing.AccountId != account?.Id)
				{
					return Response(request, "denied", "Request ID belongs to a different operation or account.");
				}
				if (existing.Status != "confirmation")
				{
					return FromInvocation(request, existing);
				}
				if (existing.ExpiresUtc <= now)
				{
					existing.Status = "expired";
					existing.ResultText = "Confirmation expired. Start a new request.";
					existing.ConfirmationId = null;
					_store.SaveInvocation(existing);
					return FromInvocation(request, existing);
				}
				if (existing.DefinitionFingerprint != definitionFingerprint)
				{
					return Response(request, "denied", "The action, prog or target state changed. Start a new request.");
				}
				if (request.ConfirmationId?.ToString("D") != existing.ConfirmationId)
				{
					return reply is null ? FromInvocation(request, existing)
						: FromInvocation(request, existing) with { Text = reply.Confirmation };
				}
			}
			else if (request.ConfirmationId is not null)
			{
				return Response(request, "denied", "Unknown confirmation. Start a new request.");
			}
			var invocation = existing ?? new DiscordRemoteInvocation
			{
				Id = request.RequestId.ToString("D"), DiscordUserId = request.DiscordUserId.ToString(CultureInfo.InvariantCulture),
				AccountId = account?.Id, Operation = request.Operation, Arguments = privateEvent ? "{}" : request.Arguments,
				Fingerprint = fingerprint, DefinitionFingerprint = definitionFingerprint, HookId = hook?.Id,
				ProgId = hook?.ProgId, HookRevision = hook?.Revision,
				CreatedUtc = now, UpdatedUtc = now
			};
			if (existing is null && (DiscordRemotePolicy.RequiresConfirmation(request.Operation, request.Arguments) ||
			                        request.Operation == "hooks.run" && hook!.RequireConfirmation))
			{
				invocation.Status = "confirmation";
				invocation.ConfirmationId = Guid.NewGuid().ToString("D");
				invocation.ExpiresUtc = now.AddMinutes(2);
				invocation.ResultText = privateEvent ? "Private event confirmation pending." : confirmationPrompt ?? $"Confirm {request.Operation}. Arguments: {request.Arguments}. " +
				                        "This may change persistent world state. Confirmation expires in two minutes.";
				_store.SaveInvocation(invocation);
				return reply is null ? FromInvocation(request, invocation)
					: FromInvocation(request, invocation) with { Text = reply.Confirmation };
			}

			if (request.Operation == "hooks.run" &&
			    _store.HookInvokedSince(hook!.Id, now.AddSeconds(-hook.CooldownSeconds)))
			{
				return Response(request, "denied", "That hook is cooling down. Please wait before trying again.");
			}
			string? privateResult = null;
			DiscordEventControls? controls = null;
			invocation.Status = "invoking";
			invocation.ConfirmationId = null;
			invocation.UpdatedUtc = now;
			_store.SaveInvocation(invocation);
			try
			{
				if (request.Operation == "economy.search")
				{
					if (completed is null) throw new ArgumentException("A private response channel is required.");
					var error = QueueEconomicSearch(request, TextArgument(args, "query"), account!.Id, invocation, completed);
					if (error is null) return null;
					throw new ArgumentException(error);
				}
				var text = request.Operation switch
				{
					"events.list" => ListEvents(account!.Id, args, out controls),
					"events.show" => ShowEvent(ReadEvent(args, account!.Id), args, out controls),
					"events.answer" => SubmitEventReply(reply!, out controls),
					_ => ExecuteOperation(request, args, account, link, hook)
				};
				invocation.Status = "completed";
				if (privateEvent)
				{
					// Preserve request idempotence without copying personal answers or story text into action history.
					privateResult = text;
					invocation.ResultText = "Private event request completed. Use /events list for the current state.";
				}
				else
				{
					invocation.ResultText = text.Length > 12000 ? text[..12000] + "\n[Result truncated]" : text;
				}
			}
			catch (ArgumentException error)
			{
				invocation.Status = "failed";
				invocation.ResultText = error.Message;
			}
			catch (Exception error)
			{
				invocation.Status = "failed";
				invocation.ResultText = $"Operation failed ({error.GetType().Name}). Changes may be partial; inspect state before retrying.";
			}
			invocation.UpdatedUtc = _utcNow();
			_store.SaveInvocation(invocation);
			return privateResult is null ? FromInvocation(request, invocation)
				: FromInvocation(request, invocation) with { Text = privateResult, EventControls = controls };
		}
		catch (Exception error) when (error is ArgumentException or JsonException or FormatException)
		{
			return Response(request, "error", error is JsonException ? "Invalid JSON arguments." : error.Message);
		}
	}

	private bool AllowsContext(DiscordRemoteRequest request) =>
		Allowed(_store.GetSetting("security.guilds"), request.GuildId ?? 0) &&
		Allowed(_store.GetSetting("security.channels"), request.ChannelId);

	private string? QueueEconomicSearch(DiscordRemoteRequest request, string query, long accountId,
		DiscordRemoteInvocation invocation, Action<DiscordRemoteResponse> completed)
	{
		return _submitEconomicSearch(_world, accountId, query, (success, result) =>
		{
			var link = _store.FindLink(invocation.DiscordUserId);
			var account = link?.AccountId == accountId ? _resolveAccount(accountId) : null;
			var allowed = AllowsContext(request) && DiscordRemotePolicy.CanUse(request.Operation, account);
			invocation.Status = allowed ? (success ? "completed" : "failed") : "denied";
			invocation.ResultText = allowed
				? "This search has finished. Submit a new search to view results."
				: "The verified account link, permission or Discord context changed before delivery.";
			invocation.UpdatedUtc = _utcNow();
			_store.SaveInvocation(invocation);
			var response = FromInvocation(request, invocation);
			completed(allowed ? response with { Text = result } : response);
		});
	}

	private string ExecuteOperation(DiscordRemoteRequest request, JsonElement args, IAccount? account,
		DiscordAccountLink? link, DiscordHook? hook)
	{
		switch (request.Operation)
		{
			case "events.alerts":
				if (args.TryGetProperty("enabled", out var alerts))
				{
					if (alerts.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
						throw new ArgumentException("Supply true or false for enabled.");
					link!.EventAlertsEnabled = alerts.GetBoolean();
					_store.SaveLink(link);
				}
				return link!.EventAlertsEnabled
					? "Private Scripted Event alerts are on. You will receive a DM when an event is available."
					: "Private Scripted Event alerts are off. You can still use /events list.";
			case "economy.digest":
				if (args.TryGetProperty("enabled", out var digestEnabled))
				{
					if (digestEnabled.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
					{
						throw new ArgumentException("Supply true or false for enabled.");
					}
					if (digestEnabled.GetBoolean() != (link!.EconomyRiskDigestState is not null))
					{
						link.EconomyRiskDigestState = digestEnabled.GetBoolean() ? "[]" : null;
						_store.SaveLink(link);
					}
				}
				return link!.EconomyRiskDigestState is not null
					? "Your economy risk digest is on. Alerts go to your Discord DMs."
					: "Your economy risk digest is off.";
			case "account.linkstatus":
				return ReportField("Linked account", $"{account!.Name} (#{account.Id})") + "\n" +
				       ReportField("Private notifications", link!.NotificationsEnabled ? "On" : "Off") + "\n" +
				       ReportField("Scripted Event alerts", link.EventAlertsEnabled ? "On" : "Off");
			case "account.unlink":
				_store.RemoveLink(link!.DiscordUserId);
				return "Your Discord account link and pending confirmations have been revoked.";
			case "account.notifications":
				if (args.TryGetProperty("enabled", out var enabled))
				{
					link!.NotificationsEnabled = enabled.GetBoolean();
					_store.SaveLink(link);
				}
				return ReportField("Private account notifications", link!.NotificationsEnabled ? "On" : "Off");
			case "admin.actionlog":
				var actions = _store.RecentInvocations().Take(50).ToList();
				return actions.Count == 0 ? "No remote actions are recorded." : "**Recent remote actions**\n\n" +
					string.Join("\n\n", actions.Select(x =>
						$"{ReportHeading(x.Operation)} · {ReportText(x.Status)} · {x.CreatedUtc:u}\n" +
						ReportField("Account / Discord user", $"{x.AccountId?.ToString() ?? "unlinked"} / {x.DiscordUserId}") +
						$"\n**Action ID:** `{x.Id}`"));
			case "admin.deauthorise":
				var target = TextArgument(args, "user");
				if (!ulong.TryParse(target, out var targetId) || targetId == 0 || targetId == request.DiscordUserId)
				{
					throw new ArgumentException("Choose another Discord user ID to revoke.");
				}
				_store.RemoveLink(target);
				return $"Revoked engine link for Discord user {target}.";
			case "hooks.list":
				var category = OptionalText(args, "category");
				var hooks = _store.Hooks().Where(x => CanSeeHook(x, account!, request) &&
					(category.Length == 0 || x.Category.Equals(category, StringComparison.OrdinalIgnoreCase)))
					.Take(100).ToList();
				return hooks.Count == 0 ? "No published hooks match." : "**Published hooks**\n\n" +
					string.Join("\n", hooks.Select(x =>
						$"- {ReportHeading(x.Key)} · {ReportText(x.Category)} · {(x.Enabled ? "enabled" : "disabled")} — {ReportText(x.Description)}"));
			case "hooks.show":
				return string.Join('\n',
					ReportHeading($"{hook!.Key} (#{hook.Id}, revision {hook.Revision})"),
					ReportText(hook.Description),
					"",
					ReportField("Usage", hook.Usage),
					ReportField("Minimum authority", ((PermissionLevel)hook.MinimumAuthority).DescribeEnum()),
					ReportField("Enabled", hook.Enabled ? "Yes" : "No"),
					ReportField("Requires confirmation", hook.RequireConfirmation ? "Yes" : "No"),
					ReportField("Cooldown", $"{hook.CooldownSeconds}s"),
					ReportField("Prog", $"{hook.ProgId}"),
					ReportField("Validation", HookProblem(hook) ?? "Ready"));
			case "hooks.run":
				var prog = _world.FutureProgs.Get(hook!.ProgId)!;
				if (!prog.ExecuteWithStatus(out var result, account!.Id,
					    request.DiscordUserId.ToString(CultureInfo.InvariantCulture), request.RequestId.ToString("D"),
					    OptionalText(args, "arguments")))
				{
					throw new InvalidOperationException("FutureProg execution failed.");
				}
				return result?.ToString() ?? "The hook completed without a text result.";
			case "hooks.enabled":
				if (!args.TryGetProperty("enabled", out var availability))
				{
					throw new ArgumentException("Supply enabled: true or false.");
				}
				hook!.Enabled = availability.GetBoolean();
				if (hook.Enabled)
				{
					ValidateSignature(hook);
				}
				hook.Revision++;
				_store.SaveHook(hook);
				return $"{hook.Key} is now {(hook.Enabled ? "enabled" : "disabled")}.";
			case "hooks.history":
				var filter = OptionalText(args, "hook");
				var visible = _store.Hooks().Where(x => CanSeeHook(x, account!, request))
					.Where(x => filter.Length == 0 || x.Key.Equals(filter, StringComparison.OrdinalIgnoreCase))
					.Select(x => x.Id).ToHashSet();
				var history = _store.RecentInvocations().Where(x => x.HookId is { } id && visible.Contains(id) &&
					(x.AccountId == account!.Id || account!.Authority.Level >= PermissionLevel.SeniorAdmin))
					.Take(50).ToList();
				return history.Count == 0 ? "No permitted hook runs are recorded." :
					"**Hook history**\nRetrieve a result with `/hooks result invocation:<ID>`.\n\n" +
					string.Join("\n\n", history.Select(x =>
						$"{ReportHeading(x.Operation)} · {ReportText(x.Status)} · {x.CreatedUtc:u}\n" +
						ReportField("Account", $"{x.AccountId}") + $"\n**Result ID:** `{x.Id}`"));
			case "hooks.result":
				var idText = OptionalText(args, "invocation");
				if (!Guid.TryParse(idText, out var resultId))
				{
					throw new ArgumentException("Supply a valid invocation ID.");
				}
				var record = _store.FindInvocation(resultId.ToString("D"));
				if (record?.HookId is not { } hookId || record.AccountId != account!.Id &&
				    account!.Authority.Level < PermissionLevel.SeniorAdmin ||
				    record.HookId is { } targetHookId && !_store.Hooks().Any(x =>
					    x.Id == targetHookId && CanSeeHook(x, account!, request)))
				{
					throw new ArgumentException("No permitted hook result exists by that ID.");
				}
				return $"{ReportField("Hook status", record.Status)}\n\n{record.ResultText}";
			default:
				return ExecuteReport(request, account);
		}
	}

	private bool Admit(ulong user, DateTime now)
	{
		if (_rateLimits.Count >= 4096)
		{
			foreach (var key in _rateLimits.Where(x => now - x.Value.Window >= TimeSpan.FromMinutes(1))
				         .Select(x => x.Key).ToList())
			{
				_rateLimits.Remove(key);
			}
			if (_rateLimits.Count >= 4096 && !_rateLimits.ContainsKey(user))
			{
				return false;
			}
		}
		var limit = _rateLimits.GetValueOrDefault(user);
		if (now - limit.Window >= TimeSpan.FromMinutes(1))
		{
			limit = (now, 0);
		}
		_rateLimits[user] = (limit.Window, limit.Count + 1);
		return limit.Count < 30;
	}

	private static string TextArgument(JsonElement args, string name)
	{
		var text = OptionalText(args, name);
		return string.IsNullOrWhiteSpace(text) ? throw new ArgumentException($"Supply {name}.") : text;
	}

	private static string OptionalText(JsonElement args, string name) =>
		args.TryGetProperty(name, out var value) ? value.ToString() : "";

	private static DiscordRemoteResponse Response(DiscordRemoteRequest request, string status, string text) =>
		new() { RequestId = request.RequestId, Status = status, Text = text };

	private static DiscordRemoteResponse FromInvocation(DiscordRemoteRequest request, DiscordRemoteInvocation invocation) =>
		new()
		{
			RequestId = request.RequestId, Status = invocation.Status, Text = invocation.ResultText,
			InvocationId = Guid.Parse(invocation.Id),
			ConfirmationId = Guid.TryParse(invocation.ConfirmationId, out var confirmation) ? confirmation : null
		};

	private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
	private static string[] Ids(string? list) => (list ?? "").Split([',', ' '], StringSplitOptions.RemoveEmptyEntries);
	private static bool ValidIdList(string list) => list == "none" || Ids(list).All(x => ulong.TryParse(x, out _));
	private static bool Allowed(string? list, ulong value) => string.IsNullOrWhiteSpace(list) || list == "none" ||
		Ids(list).Contains(value.ToString(CultureInfo.InvariantCulture), StringComparer.Ordinal);
}
