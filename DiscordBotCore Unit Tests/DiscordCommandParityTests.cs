#nullable enable

using DSharpPlus;
using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.SlashCommands;
using Discord_Bot.Modules;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DiscordCommandParityTests
{
	[TestMethod]
	public async Task ShowChargen_PermissionDenied_ReturnsPrivateResponse()
	{
		var replies = new List<string>();
		await ShowChargen.HandleMudResponse("chargenapprovalerror 42 You are not authorised to review this application.", reply =>
		{
			replies.Add(reply);
			return Task.CompletedTask;
		});

		CollectionAssert.AreEqual(
			new[] { "Cannot view character application #42. You are not authorised to review this application." },
			replies);
	}

	[TestMethod]
	public void EverySlashCommandResolvesViaCommandsNextAndExistingAliasStillWorks()
	{
		using var client = new DiscordClient(new DiscordConfiguration { Token = "offline" });
		var prefix = client.UseCommandsNext(new CommandsNextConfiguration { EnableDefaultHelp = false });
		var assembly = typeof(GameCommands).Assembly;
		prefix.RegisterCommands(assembly);
		RemoteDiscordCommands.RegisterPrefixCommands(prefix);

		var slashCommands = assembly.GetTypes()
			.Where(type => typeof(ApplicationCommandModule).IsAssignableFrom(type))
			.SelectMany(type => type.GetMethods()
				.Select(method => method.GetCustomAttribute<SlashCommandAttribute>())
				.OfType<SlashCommandAttribute>()
				.Select(command => (Group: type.GetCustomAttribute<SlashCommandGroupAttribute>()?.Name, command.Name)))
			.ToArray();
		Assert.IsTrue(slashCommands.Length > 60);
		var standalonePrefixCommands = assembly.GetTypes()
			.Where(type => typeof(BaseCommandModule).IsAssignableFrom(type))
			.SelectMany(type => type.GetMethods())
			.Select(method => method.GetCustomAttribute<CommandAttribute>())
			.OfType<CommandAttribute>()
			.Select(command => command.Name)
			.ToArray();
		CollectionAssert.AreEquivalent(standalonePrefixCommands,
			slashCommands.Where(command => command.Group is null).Select(command => command.Name).ToArray());

		foreach (var (group, name) in slashCommands)
		{
			var path = group is null ? name : $"{group} {name}";
			var command = prefix.FindCommand(path, out var remainder);
			Assert.AreEqual(path, command?.QualifiedName, path);
			Assert.AreEqual(string.Empty, remainder, path);
			if (group is not null)
			{
				Assert.IsTrue(command!.Overloads.Single().Arguments.Single().IsCatchAll, path);
				Assert.AreEqual(group, prefix.FindCommand(group, out _)?.QualifiedName);
			}
		}

		Assert.AreEqual("authorise", prefix.FindCommand("authorize", out _)?.Name);
		Assert.AreEqual("who", prefix.FindCommand("whomst", out _)?.Name);
		Assert.AreEqual("game landmarks", prefix.FindCommand("game landmarks after:42", out var options)?.QualifiedName);
		Assert.AreEqual("after:42", options?.Trim());
	}

	[TestMethod]
	[DataRow("game.landmarks", "", "{}")]
	[DataRow("game.landmarks", "after:42", "{\"after\":42}")]
	[DataRow("justice.status", "page:2", "{\"page\":2}")]
	[DataRow("justice.status", "  page:2 jurisdiction:\"North Court\" ", "{\"jurisdiction\":\"North Court\",\"page\":2}")]
	[DataRow("economy.wealth", "count:5 currencyid:2", "{\"currencyId\":2,\"count\":5}")]
	[DataRow("economy.search", "query:\"character 42 before 200:Shop:1\"", "{\"query\":\"character 42 before 200:Shop:1\"}")]
	[DataRow("admin.resources", "Morgan \"Role Points\" -2 \"Corrected a balance\"", "{\"account\":\"Morgan\",\"resource\":\"Role Points\",\"amount\":-2,\"reason\":\"Corrected a balance\"}")]
	[DataRow("admin.maintenance", "login false", "{\"setting\":\"login\",\"value\":\"false\"}")]
	[DataRow("admin.maintenance", "login\tfalse", "{\"setting\":\"login\",\"value\":\"false\"}")]
	[DataRow("admin.deauthorise", "123456789012345678 \"Retired from staff\"", "{\"user\":\"123456789012345678\",\"reason\":\"Retired from staff\"}")]
	[DataRow("account.options", "42", "{\"draftId\":42}")]
	[DataRow("account.notifications", "false", "{\"enabled\":false}")]
	[DataRow("hooks.run", "weather", "{\"hook\":\"weather\",\"arguments\":\"\"}")]
	public void PrefixOptionsProduceEnginePayloads(string operation, string input, string expected)
	{
		Assert.IsTrue(RemoteDiscordCommands.TryParsePrefixArguments(operation, input, out var payload, out var error), error);
		Assert.AreEqual(expected, payload);
	}

	[TestMethod]
	public void EconomicSearchPrefixPreservesQuotedNamesAndCursor()
	{
		const string query = "clan \"Harbour Council\" with character 42 before 200:Shop:1";
		Assert.IsTrue(RemoteDiscordCommands.TryParsePrefixArguments("economy.search", query, out var payload, out var error), error);
		using var args = JsonDocument.Parse(payload);
		Assert.AreEqual(query, args.RootElement.GetProperty("query").GetString());
	}

	[TestMethod]
	public void PrefixHookArgumentsRetainQuotesAndMatchSlashPayload()
	{
		const string arguments = "harbour \"Storm warning\"";
		Assert.IsTrue(RemoteDiscordCommands.TryParsePrefixArguments("hooks.run", $"weather {arguments}",
			out var payload, out var error), error);
		Assert.AreEqual(RemoteDiscordCommands.SerializeArguments("hooks.run", ["weather", arguments]), payload);
		using var document = JsonDocument.Parse(payload);
		Assert.AreEqual(arguments, document.RootElement.GetProperty("arguments").GetString());
	}

	[TestMethod]
	public void BothEventPathsEncodeLongMultilingualAnswersWithinOneRequestFrame()
	{
		var answer = new string('港', 4000);
		var payload = RemoteDiscordCommands.SerializeArguments("events.answer", [42L, "token", answer]);
		Assert.IsTrue(RemoteDiscordCommands.TryParsePrefixArguments("events.answer", $"42 token {answer}",
			out var prefix, out var error), error);
		Assert.AreEqual(payload, prefix);
		var frame = MudSharp.Discord.DiscordRemoteWire.SerializeRequest(new MudSharp.Discord.DiscordRemoteRequest
		{
			Operation = "events.answer", DiscordUserId = 42, ChannelId = 77, Arguments = payload
		});
		Assert.IsTrue(frame.Length + 7 <= MudSharp.Discord.DiscordBridgeProtocol.MaximumPayloadBytes);
		using var parsed = JsonDocument.Parse(MudSharp.Discord.DiscordRemoteWire.DeserializeRequest(frame).Arguments);
		Assert.AreEqual(answer, parsed.RootElement.GetProperty("response").GetString());
	}

	[TestMethod]
	public void EventAnswersPreserveFreeTextAndMatchSlashPayload()
	{
		const string response = "I saw the cart: it had a red wheel.";
		Assert.IsTrue(RemoteDiscordCommands.TryParsePrefixArguments("events.answer", $"42 token {response}",
			out var payload, out var error), error);
		Assert.AreEqual(RemoteDiscordCommands.SerializeArguments("events.answer", [42L, "token", response]), payload);
	}

	[TestMethod]
	public void EventOptionsAndAlertsMatchSlashPayload()
	{
		foreach (var (operation, input, values) in new (string, string, object?[])[]
		         { ("events.list", "2", [2L]), ("events.show", "42 3", [42L, 3L]),
			         ("events.alerts", "false", [false]), ("events.alerts", "", [null]) })
		{
			Assert.IsTrue(RemoteDiscordCommands.TryParsePrefixArguments(operation, input, out var payload, out var error), error);
			Assert.AreEqual(RemoteDiscordCommands.SerializeArguments(operation, values), payload);
		}
	}

	[TestMethod]
	[DataRow("game.landmark", "")]
	[DataRow("game.landmark", "id:")]
	[DataRow("game.landmark", "somewhere")]
	[DataRow("justice.status", "page:2 page:4")]
	[DataRow("justice.status", "jurisdiction:\"North")]
	[DataRow("account.notifications", "perhaps")]
	[DataRow("game.info", "surplus")]
	public void InvalidPrefixOptionsDoNotProduceAPayload(string operation, string input)
	{
		Assert.IsFalse(RemoteDiscordCommands.TryParsePrefixArguments(operation, input, out var payload, out var error));
		Assert.AreEqual(string.Empty, payload);
		Assert.IsFalse(string.IsNullOrWhiteSpace(error));
	}
}
