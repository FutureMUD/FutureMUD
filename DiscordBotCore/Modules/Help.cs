using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using Microsoft.EntityFrameworkCore.Storage;
using MudSharp.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class Help : BaseCommandModule
{
    [Command("proghelp")]
    [Aliases("phelp")]
    public Task ProgHelpAsync(CommandContext context, [RemainingText] string arguments = "") =>
        ProgHelpAsync(new DiscordCommandInvocation(context), arguments);

    internal static async Task ProgHelpAsync(DiscordCommandInvocation context, string arguments = "")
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
            OnResponseAction = HandleMudProgHelpResponse
        };
        if (!await DiscordBot.Instance.TryCacheDiscordRequestAsync(request)) return;
        await connection.SendTcpCommand($"proghelp {request.RequestId} {arguments}");
    }



    private static async Task HandleMudProgHelpResponse(string text, DiscordCommandInvocation context)
    {
        await context.RespondAsync($"{context.User.Mention} - Prog Help Request");
        foreach (string part in text.SplitStringsForDiscord())
        {
            await context.RespondAsync($"```{part}```");
        }
    }

    [Command("help")]
    [Aliases("halp", "hjalp")]
    public Task HelpAsync(CommandContext context, [RemainingText] string arguments = "") =>
        HelpAsync(new DiscordCommandInvocation(context), arguments);

    internal static async Task HelpAsync(DiscordCommandInvocation context, string arguments = "")
    {
        if (string.IsNullOrWhiteSpace(arguments))
        {
            await context.RespondAsync("""
                **Using the bot**

                Every command can be run with `/` or the bot's configured prefix or mention. Examples use `!` as the prefix. Slash replies are visible only to you. Expanded prefix commands and sensitive staff results arrive by DM.

                **Linking your MUD account**
                Log into a character on this game. Run `/register account:YourAccount` or `!register YourAccount`, then accept the request in the MUD. Check `/account linkstatus` or `!account linkstatus`. If you linked before the verified-link upgrade, register again and accept in game.

                Use `/events list` or **Open inbox** on a reminder. Select an event, read the question and press an option or **Write reply**. Review your response before selecting **Confirm**. For typed answers use `/events show` with the assignment ID, then submit the ID, prompt token and response with `/events answer`. Check the deadline before answering. If a prompt has changed, list and show the event again. The game records the outcome. You can continue in game with `events`.

                Use `/events alerts` to view or change event notification preferences. Prefix commands also work, including `!events answer <id> <prompt> <text>` in a direct message. Use slash commands for private answers in servers. Private responses are never sent to a public channel.

                **Getting staff access**
                Expanded staff commands use the current rank of your verified MUD account. For example, `/justice status` requires JuniorAdmin, economy reports including `/economy search` require Admin, and `/npc overview` and `/storyteller overview` require SeniorAdmin. The game may restrict which Discord channels can invoke these commands.

                Map and the other compatibility staff commands also require bot administrator access. A bot owner grants it with `/authorise user:@YourDiscordUser` or `!authorise @YourDiscordUser`. For map, you also need an active, verified MUD account at JuniorAdmin or higher. Run `/map room:123` or `!map 123` with a numeric room ID to get a private PNG.
                """);
            await context.RespondAsync("""
                **Finding commands**
                Use the slash picker or type the prefix and a group name to see its subcommands. Available groups are `game`, `account`, `events`, `admin`, `justice`, `npc`, `storyteller`, `economy` and `hooks`. Prefix examples include `!game landmarks` and `!justice status page:2`. Put multi-word option values in double quotes. For example, `/economy search query:"character 42 before 200:Shop:1"` or `!economy search "character 42 before 200:Shop:1"` continues an economy receipt page with its exact cursor. When a command needs confirmation, click **Confirm** in the private reply.

                **Other commands**
                `help <helpfile>`, `playerhelp <helpfile>`, `proghelp [topic]`, `who`, `stats`, `status`, `love`, `thanks`

                `sendchannel <channel> <message>` requires a verified link and access to the in-game channel.

                `where`, `showaccount <name or ID>`, `showcharacter <ID>`, `showchargen <ID>`, `approvechargen <ID> <comment>`, `rejectchargen <ID> <comment>`, `send <account> <message>`, `broadcast <message>`, `shutdown`, `shutdownstop` require bot administrator access and the applicable MUD rank.
                """);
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
            OnResponseAction = HandleMudHelpResponse
        };
        if (!await DiscordBot.Instance.TryCacheDiscordRequestAsync(request)) return;
        await connection.SendTcpCommand($"help {request.RequestId} {arguments}");
    }

    private static async Task HandleMudHelpResponse(string text, DiscordCommandInvocation context)
    {
        await context.RespondAsync($"{context.User.Mention} - Help Request");
        foreach (string part in text.SplitStringsForDiscord())
        {
            await context.RespondAsync($"```{part}```");
        }
    }

    [Command("playerhelp")]
    public Task PlayerHelpAsync(CommandContext context, [RemainingText] string arguments) =>
        PlayerHelpAsync(new DiscordCommandInvocation(context), arguments);

    internal static async Task PlayerHelpAsync(DiscordCommandInvocation context, string arguments)
    {
        if (string.IsNullOrWhiteSpace(arguments))
        {
            await context.RespondAsync(@$"{context.User.Mention} - you must specify a helpfile you want me to retrieve for you.");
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
            OnResponseAction = HandleMudHelpResponse
        };
        if (!await DiscordBot.Instance.TryCacheDiscordRequestAsync(request)) return;
        await connection.SendTcpCommand($"help {request.RequestId} {arguments}");
    }
}
