using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using MudSharp.Framework;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class Map : BaseCommandModule
{
    [Command("map")]
    public Task MapAsync(CommandContext context, long cellId) =>
        MapAsync(new DiscordCommandInvocation(context), cellId);

    internal static async Task MapAsync(DiscordCommandInvocation context, long cellId)
    {
        if (!DiscordBot.Instance.IsAuthorisedUser(context.User))
        {
            await context.RespondAsync("Map requires bot administrator access. Ask this bot's owner to use `/authorise` or the prefix `authorise @user` command.");
            return;
        }

        DetailedUserSetting registration = DiscordBot.Instance.DetailedUserSettings.FirstOrDefault(x => x.DiscordUserId == context.User.Id);
        if (registration is null)
        {
            await context.RespondAsync("Map requires a linked MUD account. Log in to a character, use `/register` or the prefix `register <account>` command, and accept the link in game.");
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
            OnResponseAction = (text, invocation) => HandleMudResponse(text, invocation, cellId)
        };
        if (!await DiscordBot.Instance.TryCacheDiscordRequestAsync(request)) return;
        await connection.SendTcpCommand($"map {request.RequestId} {registration.MudAccountId} {cellId} ansi");
    }

    private static async Task HandleMudResponse(string text, DiscordCommandInvocation context, long roomId)
    {
        StringStack ss = new(text);
        switch (ss.Pop())
        {
            case "notauthorised":
                await context.RespondPrivatelyAsync(
                    "Map requires an active, verified MUD account at JuniorAdmin or higher. Check `/account linkstatus` or the prefix `account linkstatus` command. If your link predates verified links, use `register` again and accept in game.");
                return;
            case "nosuchcell":
                await context.RespondPrivatelyAsync($"There is no room with an ID of **{ss.RemainingArgument}**.");
                return;
            case "map":
            case "mapansi":
                using (var image = DiscordMapImage.Render(ss.RemainingArgument))
                {
                    if (image is null)
                    {
                        await context.RespondPrivatelyAsync("The game returned an empty map or a map outside the image limits.");
                        return;
                    }

                    var id = roomId.ToString(CultureInfo.InvariantCulture);
                    await context.RespondPrivatelyWithFileAsync($"Map centred on room #{id}.", $"map-{id}.png", image);
                }
                return;
            case "maptoolarge":
                await context.RespondPrivatelyAsync("The game could not fit the map into a bridge response.");
                return;
            default:
                await context.RespondPrivatelyAsync("The game returned an unexpected response to the map request.");
                return;
        }
    }
}
