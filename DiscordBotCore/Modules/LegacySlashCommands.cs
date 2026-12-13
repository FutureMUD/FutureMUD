#nullable enable

using DSharpPlus.Entities;
using DSharpPlus.SlashCommands;
using System.Globalization;
using System.Threading.Tasks;

namespace Discord_Bot.Modules;

public sealed class LegacySlashCommands : ApplicationCommandModule
{
	[SlashCommand("help", "Show Discord command help or retrieve a MUD helpfile")]
	public Task HelpAsync(InteractionContext context, [Option("helpfile", "MUD helpfile name")] string helpfile = "") =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => Help.HelpAsync(command, helpfile));

	[SlashCommand("playerhelp", "Retrieve the player version of a MUD helpfile")]
	public Task PlayerHelpAsync(InteractionContext context, [Option("helpfile", "MUD helpfile name")] string helpfile) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => Help.PlayerHelpAsync(command, helpfile));

	[SlashCommand("proghelp", "Show help on FutureProg functions, statements and other topics")]
	public Task ProgHelpAsync(InteractionContext context, [Option("arguments", "FutureProg help topic")] string arguments = "") =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => Help.ProgHelpAsync(command, arguments));

	[SlashCommand("register", "Request a link to your MUD account, then accept it in game")]
	public Task RegisterAsync(InteractionContext context, [Option("account", "Your logged-in MUD account name")] string account) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => Register.RegisterAsync(command, account));

	[SlashCommand("authorise", "Grant someone administrator access to this bot")]
	public Task AuthoriseAsync(InteractionContext context, [Option("user", "Discord user to authorise")] DiscordUser user) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => Authorise.AuthoriseAsync(command, user));

	[SlashCommand("who", "Show the game's WHO output")]
	public Task WhoAsync(InteractionContext context) => DiscordCommandInvocation.ExecuteSlashAsync(context, Who.WhoAsync);

	[SlashCommand("stats", "Show the game's STATS output")]
	public Task StatsAsync(InteractionContext context) => DiscordCommandInvocation.ExecuteSlashAsync(context, Stats.StatsAsync);

	[SlashCommand("status", "Check whether the bot is connected to the MUD")]
	public Task StatusAsync(InteractionContext context) => DiscordCommandInvocation.ExecuteSlashAsync(context, Status.StatusAsync);

	[SlashCommand("love", "Tell the bot you love it")]
	public Task LoveAsync(InteractionContext context) => DiscordCommandInvocation.ExecuteSlashAsync(context, Love.LoveAsync);

	[SlashCommand("thanks", "Thank the bot")]
	public Task ThanksAsync(InteractionContext context) => DiscordCommandInvocation.ExecuteSlashAsync(context, Thanks.ThanksAsync);

	[SlashCommand("where", "Show the MUD's staff WHERE output")]
	public Task WhereAsync(InteractionContext context) => DiscordCommandInvocation.ExecuteSlashAsync(context, Where.WhereAsync);

	[SlashCommand("map", "Show the staff map centred on a room")]
	public Task MapAsync(InteractionContext context, [Option("room", "Numeric room ID at the centre of the map")] long roomId) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => Map.MapAsync(command, roomId));

	[SlashCommand("showchargen", "View a character application")]
	public Task ShowChargenAsync(InteractionContext context, [Option("id", "Character application ID")] long id) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context,
			command => ShowChargen.ShowChargenAsync(command, id.ToString(CultureInfo.InvariantCulture)));

	[SlashCommand("approvechargen", "Approve a character application")]
	public Task ApproveChargenAsync(InteractionContext context, [Option("id", "Character application ID")] long id,
		[Option("comment", "Comment to send with the approval")] string comment) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context,
			command => ApproveChargen.ApproveChargenAsync(command, id.ToString(CultureInfo.InvariantCulture), comment));

	[SlashCommand("rejectchargen", "Return a character application for revision")]
	public Task RejectChargenAsync(InteractionContext context, [Option("id", "Character application ID")] long id,
		[Option("comment", "Comment to send with the rejection")] string comment) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context,
			command => RejectChargen.RejectChargenAsync(command, id.ToString(CultureInfo.InvariantCulture), comment));

	[SlashCommand("showaccount", "Show details for a MUD account")]
	public Task ShowAccountAsync(InteractionContext context, [Option("account", "MUD account name or ID")] string account) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => ShowAccount.ShowAccountAsync(command, account));

	[SlashCommand("showcharacter", "Show details for a MUD character")]
	public Task ShowCharacterAsync(InteractionContext context, [Option("id", "MUD character ID")] long id) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context,
			command => ShowCharacter.ShowCharacterAsync(command, id.ToString(CultureInfo.InvariantCulture)));

	[SlashCommand("send", "Send a staff message to a connected MUD account")]
	public Task SendAsync(InteractionContext context, [Option("account", "Recipient MUD account name")] string account,
		[Option("message", "Message to send")] string message) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => Send.SendAsync(command, account, message));

	[SlashCommand("sendchannel", "Send a message to a MUD channel you can use")]
	public Task SendChannelAsync(InteractionContext context, [Option("channel", "In-game channel command word")] string channel,
		[Option("message", "Message to send")] string message) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => SendChannel.SendChannelAsync(command, channel, message));

	[SlashCommand("broadcast", "Broadcast a system message in the MUD")]
	public Task BroadcastAsync(InteractionContext context, [Option("message", "Message to broadcast")] string message) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, command => Broadcast.BroadcastAsync(command, message));

	[SlashCommand("shutdown", "Ask the game to shut down and reboot")]
	public Task ShutdownAsync(InteractionContext context) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, Shutdown.ShutdownAsync);

	[SlashCommand("shutdownstop", "Ask the game to shut down without rebooting")]
	public Task ShutdownStopAsync(InteractionContext context) =>
		DiscordCommandInvocation.ExecuteSlashAsync(context, Shutdown.ShutdownStopAsync);
}
