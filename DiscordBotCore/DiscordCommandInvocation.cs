#nullable enable

using DSharpPlus.CommandsNext;
using DSharpPlus.Entities;
using DSharpPlus.SlashCommands;
using Serilog;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Discord_Bot;

internal sealed class DiscordCommandInvocation
{
	private readonly CommandContext? _prefix;
	private readonly InteractionContext? _slash;
	private bool _hasReplied;

	public DiscordCommandInvocation(CommandContext context) => _prefix = context;

	private DiscordCommandInvocation(InteractionContext context) => _slash = context;

	public DiscordUser User => _prefix?.User ?? _slash!.User;

	public static async Task ExecuteSlashAsync(InteractionContext context, Func<DiscordCommandInvocation, Task> execute)
	{
		await context.DeferAsync(true);
		await execute(new DiscordCommandInvocation(context));
	}

	public Task AcknowledgeAsync() => ReactAsync(DiscordEmoji.FromUnicode("👌"));

	public async Task ReactAsync(DiscordEmoji emoji)
	{
		if (_prefix is null)
		{
			return;
		}

		try
		{
			await _prefix.Message.CreateReactionAsync(emoji);
		}
		catch (Exception e)
		{
			Log.Warning("Could not react to a Discord command message ({ExceptionType}).", e.GetType().Name);
		}
	}

	public Task ReportSlashSubmissionAsync(string text) => _slash is null ? Task.CompletedTask : ReplyToSlashAsync(text);

	public Task RespondAsync(string text) => _prefix is not null ? _prefix.RespondAsync(text) : ReplyToSlashAsync(text);

	public Task RespondPrivatelyAsync(string text) =>
		_prefix is not null ? DiscordBot.SendPrivateCommandResponseAsync(User.Id, text) : ReplyToSlashAsync(text);

	public async Task RespondPrivatelyWithFileAsync(string caption, string fileName, Stream content)
	{
		try
		{
			if (_prefix is not null)
			{
				var dm = await DiscordBot.Instance.CreatePrivateChannelAsync(User.Id);
				await dm.SendMessageAsync(new DiscordMessageBuilder().WithContent(caption).AddFile(fileName, content));
				return;
			}

			if (_hasReplied)
			{
				await _slash!.FollowUpAsync(new DiscordFollowupMessageBuilder().WithContent(caption)
					.AsEphemeral(true).AddFile(fileName, content));
				return;
			}

			await _slash!.EditResponseAsync(new DiscordWebhookBuilder().WithContent(caption).AddFile(fileName, content));
			_hasReplied = true;
		}
		catch (Exception e)
		{
			Log.Warning("Could not deliver a private Discord attachment ({ExceptionType}).", e.GetType().Name);
			await RespondPrivatelyAsync("Discord could not send the attachment.");
		}
	}

	private async Task ReplyToSlashAsync(string text)
	{
		try
		{
			foreach (var chunk in DiscordResponseText.Split(DiscordResponseText.NeutraliseMentions(text)))
			{
				if (!_hasReplied)
				{
					await _slash!.EditResponseAsync(new DiscordWebhookBuilder().WithContent(chunk));
					_hasReplied = true;
					continue;
				}

				await _slash!.FollowUpAsync(new DiscordFollowupMessageBuilder().WithContent(chunk).AsEphemeral(true));
			}
		}
		catch (Exception e)
		{
			Log.Warning("Could not deliver a Discord interaction response ({ExceptionType}).", e.GetType().Name);
		}
	}
}
