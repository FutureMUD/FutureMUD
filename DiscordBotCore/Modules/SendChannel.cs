using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using Humanizer;
using MudSharp.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class SendChannel : BaseCommandModule
{
    [Command("sendchannel")]
    public Task SendChannelAsync(CommandContext context, string channel, [RemainingText] string message) =>
        SendChannelAsync(new DiscordCommandInvocation(context), channel, message);

    internal static async Task SendChannelAsync(DiscordCommandInvocation context, string channel, string message)
    {
        DetailedUserSetting registration = DiscordBot.Instance.DetailedUserSettings.FirstOrDefault(x => x.DiscordUserId == context.User.Id);
        if (registration == null)
        {
            await context.RespondAsync($"You have not yet tied your discord account to a MUD account, {context.User.Mention}. You must 'REGISTER <mud account>' before you can use the SEND command.");
            return;
        }

        if (!DiscordBot.Instance.TryGetAuthenticatedConnection(out TcpConnection connection))
        {
            await context.RespondAsync($"{context.User.Mention} - I'm not currently connected to the MUD so I cannot do that for you.");
            return;
        }

        await context.AcknowledgeAsync();
        CachedDiscordRequest request = new()
        {
            Context = context,
            OnResponseAction = HandleMudResponse
        };
        if (!await DiscordBot.Instance.TryCacheDiscordRequestAsync(request)) return;
        await connection.SendTcpCommand($"sendchannel {request.RequestId} \"{registration.MudAccountName}\" \"{channel}\" {message}");
    }

    private static async Task HandleMudResponse(string text, DiscordCommandInvocation context)
    {
        StringStack ss = new(text);
        switch (ss.Pop())
        {
            case "sendfailed":
                string channel = ss.SafeRemainingArgument;
                await context.RespondPrivatelyAsync($"Failed to send your message, you don't have access to any channel called **{channel}**.");
                return;
            case "sendfailedaccount":
                await context.RespondPrivatelyAsync("Failed to send your message, couldn't locate your account.");
                return;
            case "sendacknowledge":
                await context.ReactAsync(DiscordEmoji.FromUnicode("🏁"));
                await context.ReportSlashSubmissionAsync("Message sent to the MUD channel.");
                return;
        }
    }
}
