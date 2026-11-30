using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class Who : BaseCommandModule
{
    [Command("who")]
    [Aliases("whom", "whomst", "whomsoever", "hu", "hwo")]
    public Task WhoAsync(CommandContext context) =>
        WhoAsync(new DiscordCommandInvocation(context));

    internal static async Task WhoAsync(DiscordCommandInvocation context)
    {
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
        await connection.SendTcpCommand($"who {request.RequestId}");
    }

    private static async Task HandleMudResponse(string text, DiscordCommandInvocation context)
    {
        await context.RespondAsync($"{context.User.Mention}\n```{text}```");
    }
}
