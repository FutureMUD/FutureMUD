using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class Shutdown : BaseCommandModule
{
    [Command("shutdown")]
    public Task ShutdownAsync(CommandContext context) =>
        ShutdownAsync(new DiscordCommandInvocation(context));

    internal static Task ShutdownAsync(DiscordCommandInvocation context) => RequestShutdownAsync(context, true);

    [Command("shutdownstop")]
    public Task ShutdownStopAsync(CommandContext context) =>
        ShutdownStopAsync(new DiscordCommandInvocation(context));

    internal static Task ShutdownStopAsync(DiscordCommandInvocation context) => RequestShutdownAsync(context, false);

    private static async Task RequestShutdownAsync(DiscordCommandInvocation context, bool reboot)
    {
        if (!DiscordBot.Instance.IsAuthorisedUser(context.User))
        {
            await context.RespondAsync($"You are not authorised to do that command, {context.User.Mention}.");
            return;
        }

        DetailedUserSetting registration = DiscordBot.Instance.DetailedUserSettings.FirstOrDefault(x => x.DiscordUserId == context.User.Id);
        if (registration == null)
        {
            await context.RespondAsync($"You have not yet tied your Discord account to a MUD account, {context.User.Mention}. Use `register <account>` and accept in game before requesting shutdown.");
            return;
        }

        if (!DiscordBot.Instance.TryGetAuthenticatedConnection(out _))
        {
            await context.RespondAsync($"{context.User.Mention} - I'm not currently connected to the MUD so I cannot do that for you.");
            return;
        }

        await context.AcknowledgeAsync();
        await DiscordBot.Instance.AskMudToShutdown(registration.MudAccountId, reboot);
        await context.ReportSlashSubmissionAsync("Shutdown requested. The game checks your linked account before shutting down.");
    }
}
