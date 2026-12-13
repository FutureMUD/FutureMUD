using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class Status : BaseCommandModule
{
    [Command("status")]
    public Task StatusAsync(CommandContext context) =>
        StatusAsync(new DiscordCommandInvocation(context));

    internal static async Task StatusAsync(DiscordCommandInvocation context)
    {
        await context.RespondAsync(await DiscordBot.Instance.GetMudStatusAsync());
    }
}