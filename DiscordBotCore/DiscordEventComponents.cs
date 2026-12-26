#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;
using Discord_Bot.Modules;
using MudSharp.Discord;

namespace Discord_Bot;

/// <summary>Only offer navigation and the same answer preview as /events. No control can confirm a choice.</summary>
internal static class DiscordEventComponents
{
	internal const string Prefix = "mudevent:";
	internal const string Field = "response";
	private const int MaxChoices = 20;
	internal sealed record Action(string Operation, string Arguments);

	private static DiscordButtonComponent Button(ulong user, string key, string label, ButtonStyle style = ButtonStyle.Primary) =>
		new(style, FormattableString.Invariant($"{Prefix}{user}:{key}"), label);

	internal static DiscordButtonComponent Inbox(ulong user) => Button(user, "list:1", "Open inbox", ButtonStyle.Secondary);

	internal static DiscordButtonComponent[][] Rows(ulong user, DiscordEventControls? controls)
	{
		if (controls is null || user == 0) return [];
		var rows = new List<DiscordButtonComponent[]>();
		var navigation = new List<DiscordButtonComponent>();
		var inbox = controls.Panel == DiscordEventPanel.Inbox;
		var id = controls.AssignmentId.ToString(CultureInfo.InvariantCulture);
		var pageKey = inbox ? "list" : $"show:{id}";
		if (controls.Page > 1)
			navigation.Add(Button(user, FormattableString.Invariant($"{pageKey}:{controls.Page - 1}"), "Previous page"));
		if (controls.Page < controls.Pages)
			navigation.Add(Button(user, FormattableString.Invariant($"{pageKey}:{controls.Page + 1}"), "Next page"));
		if (inbox && controls.Assignments is { Length: > 0 } assignments)
		{
			rows.Add(assignments.Take(5)
				.Select(x => Button(user, FormattableString.Invariant($"show:{x}:1"), $"Open #{x}"))
				.ToArray());
		}
		else if (controls.Page == controls.Pages)
		{
			// Offer answers only after the final page. Larger sets still have the numbered command.
			switch (controls.Panel)
			{
				case DiscordEventPanel.MultipleChoice when controls.Choices is > 0 and <= MaxChoices:
					rows.AddRange(Enumerable.Range(1, controls.Choices)
						.Select(n => Button(user, FormattableString.Invariant($"pick:{id}:{controls.Prompt}:{n}"), $"Option {n}"))
						.Chunk(5));
					break;
				case DiscordEventPanel.FreeText:
					rows.Add([Button(user, $"write:{id}:{controls.Prompt}", "Write reply")]);
					break;
				case DiscordEventPanel.Finish:
					rows.Add([Button(user, $"finish:{id}:{controls.Prompt}", "Finish event")]);
					break;
				case DiscordEventPanel.Continue:
					navigation.Add(Button(user, $"show:{id}:1", "Continue"));
					break;
			}
		}

		if (!inbox) navigation.Add(Inbox(user));
		if (navigation.Count > 0) rows.Add(navigation.ToArray());
		return rows.ToArray();
	}

	private static bool Positive(string input, out long value) =>
		long.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value > 0;

	// The ID carries just the recipient, assignment and visible prompt reference. Never embed question
	// or answer text. Re-enter the normal engine checks even for old buttons in a private conversation.
	internal static Action? Resolve(string key, ulong user, string? response = null)
	{
		if (user == 0 || key.Length > 100 || !key.StartsWith(Prefix, StringComparison.Ordinal)) return null;
		var parts = key[Prefix.Length..].Split(':');
		if (parts.Length < 3 || parts[0] != user.ToString(CultureInfo.InvariantCulture) ||
		    !Positive(parts[2], out var id) || response is not null && parts[1] != "write") return null;

		if (parts is [_, "list", _])
			return new("events.list", RemoteDiscordCommands.SerializeArguments("events.list", [id]));
		if (parts is [_, "show", _, var page] && Positive(page, out var number))
			return new("events.show", RemoteDiscordCommands.SerializeArguments("events.show", [id, number]));
		if (parts.Length < 4 || parts[3].Length != 20 || !parts[3].All(Uri.IsHexDigit)) return null;

		if (parts is [_, "write", _, _] && response is null) return new("modal", key);
		var answer = parts switch
		{
			[_, "pick", _, _, var option] when Positive(option, out var choice) && choice <= MaxChoices => option,
			[_, "finish", _, _] => "finish",
			[_, "write", _, _] when response is { Length: > 0 and <= 4000 } => response,
			_ => null
		};
		return answer is null ? null :
			new("events.answer", RemoteDiscordCommands.SerializeArguments("events.answer", [id, parts[3], answer]));
	}

	internal static DiscordInteractionResponseBuilder ReplyForm(string key) =>
		new DiscordInteractionResponseBuilder()
			.WithTitle("Reply to Scripted Event")
			.WithCustomId(key)
			.AddComponents(new TextInputComponent("Your reply", Field, "You can review it before confirming.",
				"", true, TextInputStyle.Paragraph, 1, 4000));

	internal static Task HandleModalAsync(DiscordClient sender, ModalSubmitEventArgs args)
	{
		var key = args.Interaction.Data.CustomId;
		if (key is null || !key.StartsWith(Prefix, StringComparison.Ordinal)) return Task.CompletedTask;
		return DiscordBot.Instance.HandleEventControlAsync(args.Interaction, key,
			args.Values.TryGetValue(Field, out var value) ? value ?? "" : "");
	}
}

public partial class DiscordBot
{
	internal async Task HandleEventControlAsync(DiscordInteraction interaction, string key, string? text = null)
	{
		var action = DiscordEventComponents.Resolve(key, interaction.User.Id, text);
		if (action is null)
		{
			await interaction.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource,
				new DiscordInteractionResponseBuilder().AsEphemeral(true)
					.WithContent("That control is unavailable. Use /events list to reopen your inbox."));
			return;
		}
		if (action.Operation == "modal")
		{
			await interaction.CreateResponseAsync(InteractionResponseType.Modal, DiscordEventComponents.ReplyForm(key));
			return;
		}

		await interaction.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource,
			new DiscordInteractionResponseBuilder().AsEphemeral(true));
		await SubmitRemoteCommandAsync(interaction.User, interaction.GuildId, interaction.ChannelId,
			action.Operation, action.Arguments, error => RespondToInteractionAsync(interaction, error),
			response => RespondToInteractionAsync(interaction, response));
	}
}
