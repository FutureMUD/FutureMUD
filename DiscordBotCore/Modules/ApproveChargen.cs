using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using MudSharp.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class ApproveChargen : BaseCommandModule
{
    [Command("approvechargen")]
    public Task ApproveChargenAsync(CommandContext context, string which, [RemainingText] string comment) =>
        ApproveChargenAsync(new DiscordCommandInvocation(context), which, comment);

    internal static async Task ApproveChargenAsync(DiscordCommandInvocation context, string which, string comment)
    {
        if (!DiscordBot.Instance.IsAuthorisedUser(context.User))
        {
            await context.RespondAsync($"You are not authorised to do that command, {context.User.Mention}.");
            return;
        }

        if (!DiscordBot.Instance.DetailedUserSettings.Any(x => x.DiscordUserId == context.User.Id))
        {
            await context.RespondAsync($"You have not yet linked your MUD account and discord account, which is a necessary prerequisite of this command.");
            return;
        }

        if (!long.TryParse(which, out _))
        {
            await context.RespondAsync($"You must supply a numeric ID of the chargen you want to approve, {context.User.Mention}.");
            return;
        }

        if (string.IsNullOrWhiteSpace(comment))
        {
            await context.RespondAsync($"You must supply a comment to approve a chargen application, {context.User.Mention}.");
            return;
        }

        if (!DiscordBot.Instance.TryGetAuthenticatedConnection(out TcpConnection connection))
        {
            await context.RespondAsync($"{context.User.Mention} - I'm not currently connected to the MUD so I cannot do that for you.");
            return;
        }

        await context.AcknowledgeAsync();
        long accountid = DiscordBot.Instance.DetailedUserSettings.First(x => x.DiscordUserId == context.User.Id).MudAccountId;
        CachedDiscordRequest request = new()
        {
            Context = context,
            OnResponseAction = HandleMudResponse
        };
        if (!await DiscordBot.Instance.TryCacheDiscordRequestAsync(request)) return;
        await connection.SendTcpCommand($"approvechargen {request.RequestId} {which} {accountid} {comment}");
    }

    private static async Task HandleMudResponse(string text, DiscordCommandInvocation context)
    {
        StringStack ss = new(text);
        switch (ss.Pop())
        {
            case "nosuchchargen":
                long chargenId = long.Parse(ss.Pop());
                await context.RespondPrivatelyAsync($"There is no character application with an ID of {chargenId}.");
                return;
            case "chargenapprovalerror":
                chargenId = long.Parse(ss.Pop());
                await context.RespondPrivatelyAsync($"Error with approving character application {chargenId}: {ss.RemainingArgument}");
                return;
            case "success":
                await context.RespondPrivatelyAsync("Character application approved.");
                return;
            default:
                return;
        }
    }
}
