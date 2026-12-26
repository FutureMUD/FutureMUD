#nullable enable

using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.CommandsNext.Builders;
using DSharpPlus.SlashCommands;
using MudSharp.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

internal static class RemoteDiscordCommands
{
	private static readonly JsonSerializerOptions PayloadOptions = new(JsonSerializerDefaults.Web);
	private static readonly RemoteCommandGroup[] Groups = typeof(RemoteDiscordCommands).Assembly.GetTypes()
		.Where(type => typeof(ApplicationCommandModule).IsAssignableFrom(type))
		.Select(type => (Type: type, Group: type.GetCustomAttribute<SlashCommandGroupAttribute>()))
		.Where(entry => entry.Group is not null)
		.Select(entry => new RemoteCommandGroup(entry.Group!.Name, entry.Group.Description, entry.Type.GetMethods()
			.Select(method => (Method: method, Command: method.GetCustomAttribute<SlashCommandAttribute>()))
			.Where(entry => entry.Command is not null)
			.Select(entry => new RemoteCommandOptionSet(entry.Command!.Name, entry.Command.Description, entry.Method
				.GetParameters().Skip(1)
				.Select(parameter => new RemoteCommandOption(parameter.GetCustomAttribute<OptionAttribute>()!.Name,
					Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType,
					parameter.IsOptional, parameter.DefaultValue))
				.ToArray()))
			.ToArray()))
		.ToArray();

	private static readonly IReadOnlyDictionary<string, RemoteCommandOptionSet> Commands = Groups
		.SelectMany(group => group.Commands.Select(command => (Operation: $"{group.Name}.{command.Name}", Command: command)))
		.ToDictionary(entry => entry.Operation, entry => entry.Command, StringComparer.Ordinal);

	public static Task SubmitAsync(InteractionContext context, string operation, params object?[] values) =>
		DiscordBot.Instance.SubmitRemoteCommandAsync(context, operation, SerializeArguments(operation, values));

	internal static string SerializeArguments(string operation, IReadOnlyList<object?> values)
	{
		var options = Commands[operation].Options;
		if (options.Length != values.Count)
		{
			throw new ArgumentException("The supplied values do not match the Discord command options.", nameof(values));
		}

		var arguments = new Dictionary<string, object>();
		for (var index = 0; index < values.Count; index++)
		{
			if (values[index] is not { } value)
			{
				continue;
			}

			var option = options[index].Name;
			var property = (operation, option) switch
			{
				("admin.deauthorise", "userid") => "user",
				("admin.maintenance", "enabled") => "value",
				(_, "draftid") => "draftId",
				(_, "zoneid") => "zoneId",
				(_, "currencyid") => "currencyId",
				(_, "periodid") => "periodId",
				_ => option
			};
			arguments.Add(property, (operation, option, value) is ("admin.maintenance", "enabled", bool enabled)
				? enabled ? "true" : "false"
				: value);
		}

		return JsonSerializer.Serialize(arguments, PayloadOptions);
	}

	public static void RegisterPrefixCommands(CommandsNextExtension commands)
	{
		foreach (var group in Groups)
		{
			var builder = new CommandGroupBuilder();
			builder.WithName(group.Name).WithDescription(group.Description)
				.WithOverload(new CommandOverloadBuilder((Func<CommandContext, Task>)ShowGroupHelpAsync));
			foreach (var command in group.Commands)
			{
				var operation = $"{group.Name}.{command.Name}";
				builder.WithChild(new CommandBuilder().WithName(command.Name).WithDescription(command.Description)
					.WithOverload(new CommandOverloadBuilder((Func<CommandContext, string, Task>)ExecuteAsync)));

				Task ExecuteAsync(CommandContext context, [RemainingText] string arguments = "")
				{
					if (operation == "events.answer" && context.Guild is not null)
					{
						return context.RespondAsync("Use /events answer in a server, or send the prefix command in a direct message. Remove any message containing private answers.");
					}

					if (!TryParsePrefixArguments(operation, arguments, out var payload, out var error))
					{
						var message = $"{error}\nUsage: `{context.Prefix}{group.Name} {command.Usage}`";
						return operation.StartsWith("events.", StringComparison.Ordinal)
							? DiscordBot.SendPrivateCommandResponseAsync(context.User.Id, message)
							: context.RespondAsync(message);
					}

					return DiscordBot.Instance.SubmitRemoteCommandAsync(context, operation, payload);
				}
			}

			commands.RegisterCommands(builder);

			async Task ShowGroupHelpAsync(CommandContext context)
			{
				var help = $"{group.Description}\n" + string.Join("\n", group.Commands
					.Select(command => $"`{context.Prefix}{group.Name} {command.Usage}`"));
				foreach (var chunk in DiscordResponseText.Split(help))
				{
					await context.RespondAsync(chunk);
				}
			}
		}
	}

	internal static bool TryParsePrefixArguments(string operation, string input, out string payload, out string error)
	{
		payload = string.Empty;
		error = string.Empty;
		var options = Commands[operation].Options;
		var values = new object?[options.Length];
		var assigned = new bool[options.Length];
		input = input.Trim();
		while (input.Length > 0)
		{
			var delimiter = input.AsSpan().IndexOfAny(" \t\r\n:\"“”");
			var named = delimiter > 0 && input[delimiter] == ':'
				? Array.FindIndex(options, option => option.Name.Equals(input[..delimiter], StringComparison.OrdinalIgnoreCase))
				: -1;
			var index = named >= 0 ? named : Array.IndexOf(assigned, false);
			if (index < 0 || assigned[index])
			{
				error = "Too many arguments or an option was supplied more than once.";
				return false;
			}

			var option = options[index];
			if (named >= 0)
			{
				input = input[(delimiter + 1)..].TrimStart();
				if (input.Length == 0)
				{
					error = $"Supply a value for `{option.Name}`.";
					return false;
				}
			}

			// These arguments have their own command grammar. Keep quoted names and cursor punctuation.
			if ((operation, option.Name) is ("hooks.run", "arguments") or ("events.answer", "response") ||
			    (operation == "economy.search" && input[0] is not ('"' or '“' or '”')))
			{
				values[index] = input;
				assigned[index] = true;
				break;
			}

			if (!TryReadOption(ref input, out var token))
			{
				error = $"Close the quoted value for `{option.Name}`.";
				return false;
			}

			if (!TryParseValue(option, token, out values[index]))
			{
				error = option.Type == typeof(bool)
					? $"Supply true or false for `{option.Name}`."
					: $"Supply a whole number for `{option.Name}`.";
				return false;
			}

			assigned[index] = true;
		}

		for (var index = 0; index < options.Length; index++)
		{
			if (assigned[index])
			{
				continue;
			}

			if (!options[index].Optional)
			{
				error = $"Supply `{options[index].Name}`.";
				return false;
			}

			values[index] = options[index].DefaultValue;
		}

		payload = SerializeArguments(operation, values);
		return true;
	}

	private static bool TryReadOption(ref string input, out string token)
	{
		if (input[0] is '"' or '“' or '”')
		{
			var stack = new StringStack(input);
			token = stack.PopSpeech();
			var quoted = input.AsSpan(1).IndexOfAny("\"“”") >= 0;
			input = stack.RemainingArgument.TrimStart();
			return quoted;
		}

		var end = input.AsSpan().IndexOfAny(" \t\r\n");
		if (end == -1)
		{
			end = input.Length;
		}

		token = input[..end];
		input = input[end..].TrimStart();
		return true;
	}

	private static bool TryParseValue(RemoteCommandOption option, string input, out object? value)
	{
		value = null;
		if (option.Type == typeof(string))
		{
			value = input;
			return true;
		}

		if (option.Type == typeof(long) && long.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
		{
			value = number;
			return true;
		}

		if (option.Type == typeof(bool) && bool.TryParse(input, out var flag))
		{
			value = flag;
			return true;
		}

		return false;
	}

	private sealed record RemoteCommandGroup(string Name, string Description, RemoteCommandOptionSet[] Commands);

	private sealed record RemoteCommandOptionSet(string Name, string Description, RemoteCommandOption[] Options)
	{
		public string Usage => string.Join(" ", Options.Select(option => option.Optional ? $"[{option.Name}]" : $"<{option.Name}>")
			.Prepend(Name));
	}

	private sealed record RemoteCommandOption(string Name, Type Type, bool Optional, object? DefaultValue);
}
