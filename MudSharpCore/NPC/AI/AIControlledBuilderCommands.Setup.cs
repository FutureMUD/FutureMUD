#nullable enable

using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Framework;

namespace MudSharp.NPC.AI;

internal static partial class AIControlledBuilderCommands
{
	// A named starting point always inherits the operator's model and effort.
	// The existing tier and definition limits remain authoritative.
	internal static NpcThinkingProfile NewProfile(string name, bool starter)
	{
		var profile = new NpcThinkingProfile { Name = name };
		foreach (var (level, input, output, hourly) in new[]
		         {
			         ("appraisal", 8000, 512, 20), ("routine", 24000, 768, 12), ("reasoning", 40000, 1536, 16)
		         })
			profile.Levels[level] = starter
				? new NpcThinkingLevelProfile { Enabled = true, Effort = "", Input = input, Output = output, Hourly = hourly }
				: new NpcThinkingLevelProfile();
		return profile;
	}

	private static void ShowProfile(ICharacter actor, NpcThinkingProfile profile)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"Thinking Profile | {profile.Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		string Limit(int value) => value == 0 ? "tier".ColourValue() : value.ToStringN0Colour(actor);
		foreach (var level in new[] { "appraisal", "routine", "reasoning" })
		{
			sb.AppendLine();
			if (!profile.Levels.TryGetValue(level, out var settings) || !settings.Enabled)
			{
				sb.AppendLine($"{level.Proper().ColourName()}: off");
				continue;
			}
			var model = string.IsNullOrEmpty(settings.Model) ? "tier model" : settings.Model;
			var effort = string.IsNullOrEmpty(settings.Effort) ? "tier effort" : settings.Effort;
			sb.AppendLine($"{level.Proper().ColourName()}: {model.ColourValue()} / {effort.ColourValue()}");
			sb.AppendLine($"    Input {Limit(settings.Input)}    Output {Limit(settings.Output)}    Requests/hour {Limit(settings.Hourly)}");
		}
		sb.AppendLine();
		sb.AppendLine($"Use {"ai agent check".ColourCommand()} on an edited AI to see its effective limits.");
		actor.OutputHandler.Send(sb.ToString());
	}

	private static bool Setup(ICharacter actor)
	{
		var policy = NpcAgentRuntime.WorldPolicy(actor.Gameworld);
		var sb = new StringBuilder();
		sb.AppendLine("AI Controlled NPC | First Setup".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine("This checklist is read-only. It makes no requests.");
		void Heading(string label)
		{
			sb.AppendLine();
			sb.AppendLine(label.GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		}
		void Command(string syntax) => sb.AppendLine($"  {syntax.ColourCommand()}");
		Heading("1. World service");
		sb.AppendLine($"Active: {policy.IsActive.ToColouredString()}    Provider key configured: " +
		              $"{(!string.IsNullOrWhiteSpace(actor.Gameworld.GetStaticConfiguration("GPT_Secret_Key"))).ToColouredString()}");
		sb.AppendLine($"Total tokens/day: {policy.WorldDailyTokenLimit.ToStringN0Colour(actor)}    Concurrent requests: {policy.MaxConcurrentRequests.ToStringN0Colour(actor)}");
		var standard = string.IsNullOrWhiteSpace(policy.StandardModel) ? policy.Model : policy.StandardModel;
		sb.AppendLine($"Standard model: {(string.IsNullOrWhiteSpace(standard) ? "unset".ColourError() : standard.ColourName())}");
		sb.AppendLine(Format(policy.Standard, actor));
		if (actor.Account.Authority.Level >= PermissionLevel.Founder)
		{
			if (string.IsNullOrWhiteSpace(actor.Gameworld.GetStaticConfiguration("GPT_Secret_Key")))
				sb.AppendLine($"Set {"GPT_Secret_Key".ColourName()} securely before enabling the service. Rehearsal works without a key. Never paste it into AI commands or prompts.".Wrap(actor.InnerLineFormatLength));
			sb.AppendLine("Example limits for a new world. These commands affect everyone using the service. Check existing settings before editing. Replace <model-id> with a model available to your account.".Wrap(actor.InnerLineFormatLength));
			Command("ai agent policy model standard <model-id> default");
			Command("ai agent policy tier standard 40000 1536 25 120000");
			Command("ai agent policy world 240000 2");
			if (policy.ThinkingProfiles.Count == 0)
			{
				sb.AppendLine("Optional for tiered thinking".ColourName());
				Command("ai agent thinking profile starter village");
			}
		}
		else sb.AppendLine("An implementor manages the provider, spending limits and thinking profiles.");
		Heading("2. Define the AI in its permitted room");
		var profiles = policy.ThinkingProfiles.Keys.Order().ToArray();
		sb.AppendLine(profiles.Length == 0
			? "No shared profiles yet. The quiet starter works without one."
			: $"Profiles: {profiles.Take(8).ListToString().ColourName()}" +
			  (profiles.Length > 8 ? ". See ai agent thinking profile list for the rest." : ""));
		sb.AppendLine("Start with direct speech. Replace Meri with a name or keyword unique to the intended NPC in this room. See ai agent help starter for other choices.".Wrap(actor.InnerLineFormatLength));
		Command("ai edit new aicontrolled VillageClerk");
		Command("ai set starter quiet");
		Command("ai set role You keep the village records and help visitors find their way.");
		Command("ai set voice Brisk, curious and easily distracted by local news.");
		Command("ai set area add here");
		Command("ai agent check");
		Heading("3. Attach and rehearse");
		Command("ai add VillageClerk Meri");
		Command("ai agent check VillageClerk");
		Command("ai agent simulate Meri");
		Command("ai agent simulate Meri direct Is the office open?");
		sb.AppendLine("Check that the request fits and only the intended actions appear. Add abilities with ai set tools. A starter grants no movement or transfers.".Wrap(actor.InnerLineFormatLength));
		Heading("4. Opt in when ready");
		sb.AppendLine("Requests cost tokens. The definition controls every body using it. The service switch affects all active definitions.".Wrap(actor.InnerLineFormatLength));
		Command("ai edit VillageClerk");
		Command("ai set active on");
		if (!policy.IsActive) sb.AppendLine($"An implementor must also use {"ai agent policy active on".ColourCommand()}.");
		Command("tell Meri Good morning.");
		Command("ai agent status Meri");
		sb.AppendLine($"If the clerk stays silent, see {"ai agent help diagnose".ColourCommand()}.");
		actor.OutputHandler.Send(sb.ToString());
		return true;
	}
}
