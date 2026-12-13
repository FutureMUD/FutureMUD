using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using MudSharp.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public class ShowCharacter : BaseCommandModule
{
    [Command("showcharacter")]
    public Task ShowCharacterAsync(CommandContext context, string which) =>
        ShowCharacterAsync(new DiscordCommandInvocation(context), which);

    internal static async Task ShowCharacterAsync(DiscordCommandInvocation context, string which)
    {
        if (!DiscordBot.Instance.IsAuthorisedUser(context.User))
        {
            await context.RespondAsync($"You are not authorised to do that command, {context.User.Mention}.");
            return;
        }

        DetailedUserSetting registration = DiscordBot.Instance.DetailedUserSettings.FirstOrDefault(x => x.DiscordUserId == context.User.Id);
        if (registration is null)
        {
            await context.RespondAsync($"You have not yet linked your MUD account and discord account, which is a necessary prerequisite of this command.");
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
        await connection.SendTcpCommand($"showcharacter {request.RequestId} {registration.MudAccountId} {which}");
    }

    private static async Task HandleMudResponse(string text, DiscordCommandInvocation context)
    {
        StringStack ss = new(text);
        string type = ss.Pop();
		switch (type)
		{
			case "notauthorised":
				await context.RespondPrivatelyAsync("Your linked MUD account is not authorised to use that command.");
				return;
			case "nosuchcharacter":
				await context.RespondPrivatelyAsync("There is no character with that ID.");
				return;
            case "characterinfo":
                string message = ss.RemainingArgument;
                foreach (string part in message.SplitStringsForDiscord())
                {
					await context.RespondPrivatelyAsync($"```{part}```");
                }
                return;
        }
    }
}
