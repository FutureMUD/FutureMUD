using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class Broadcast : BaseCommandModule
{
    [Command("broadcast")]
    public Task BroadcastAsync(CommandContext context, [RemainingText] string message) =>
        BroadcastAsync(new DiscordCommandInvocation(context), message);

    internal static async Task BroadcastAsync(DiscordCommandInvocation context, string message)
    {
        if (!DiscordBot.Instance.IsAuthorisedUser(context.User))
        {
            await context.RespondAsync($"You are not authorised to do that command, {context.User.Mention}.");
            return;
        }

        DetailedUserSetting registration = DiscordBot.Instance.DetailedUserSettings.FirstOrDefault(x => x.DiscordUserId == context.User.Id);
        if (registration == null)
        {
            await context.RespondAsync($"You have not yet tied your discord account to a MUD account, {context.User.Mention}. You must 'REGISTER <mud account>' before you can use the BROADCAST command.");
            return;
        }

        if (!DiscordBot.Instance.TryGetAuthenticatedConnection(out _))
        {
            await context.RespondAsync($"{context.User.Mention} - I'm not currently connected to the MUD so I cannot do that for you.");
            return;
        }

        await context.AcknowledgeAsync();
        await DiscordBot.Instance.AskMudToBroadcast(registration.MudAccountId, message);
        await context.ReportSlashSubmissionAsync("Broadcast requested. The game checks your linked account before broadcasting.");
    }
}
