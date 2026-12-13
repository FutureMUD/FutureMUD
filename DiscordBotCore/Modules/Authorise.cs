using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class Authorise : BaseCommandModule
{
    [Command("authorise")]
    [Aliases("authorize")]
    public Task AuthoriseAsync(CommandContext context, DiscordUser user = null) =>
        AuthoriseAsync(new DiscordCommandInvocation(context), user);

    internal static async Task AuthoriseAsync(DiscordCommandInvocation context, DiscordUser target)
    {
        if (!DiscordBot.Instance.IsOwner(context.User))
        {
            await context.RespondAsync("Only an owner of this bot installation can grant bot administrator access.");
            return;
        }

        if (target == null)
        {
            await context.RespondAsync($"You must mention someone with an @ ping to authorise, {context.User.Mention}.");
            return;
        }

        if (DiscordBot.Instance.IsAuthorisedUser(target))
        {
            await context.RespondAsync($"**{target.Username}** is already an authorised user, {context.User.Mention}.");
            return;
        }

        await context.AcknowledgeAsync();
        await DiscordBot.Instance.AddAuthorisedUser(target.Id);
        await context.RespondAsync($"**{target.Username}** can now use this bot's administrator commands when their linked MUD account meets the command's required rank.");
    }
}
