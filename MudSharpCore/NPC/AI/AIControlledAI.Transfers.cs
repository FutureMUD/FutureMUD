#nullable enable

using MudSharp.GameItems;

namespace MudSharp.NPC.AI;

/// <summary>Independent of what the NPC notices, remembers or believes about the item.</summary>
internal sealed record NpcTransferPolicy(long[]? Items, long[] Protected, string Recipients, bool Valid = true)
{
	internal const int Limit = 24;
	internal static NpcTransferPolicy Unrestricted { get; } = new(null, [], "any");

	internal static bool KnownGroup(string group) => group is "any" or "players" or "npcs" or "allies" or "speaker";

	internal XElement Save() => new("Transfers", new XAttribute("recipients", Recipients),
		new XAttribute("items", Items is null ? "any" : "only"),
		new XAttribute("valid", Valid),
		Items?.Select(x => new XElement("Allow", x)),
		Protected.Select(x => new XElement("Protect", x)));

	internal static NpcTransferPolicy Load(XElement? data)
	{
		if (data is null) return Unrestricted;
		var recipients = (string?)data.Attribute("recipients") ?? "";
		var mode = (string?)data.Attribute("items");
		var allow = Ids("Allow");
		var protect = Ids("Protect");
		if (!KnownGroup(recipients) || !bool.TryParse((string?)data.Attribute("valid"), out var valid) || !valid ||
		    mode is not ("any" or "only") || (mode == "any") != (allow.Length == 0) ||
		    allow.Length > Limit || protect.Length > Limit || allow.Concat(protect).Any(x => x <= 0))
			return new([], [], "none", false);
		return new(mode == "only" ? allow : null, protect, recipients);

		long[] Ids(string element) => data.Elements(element).Take(Limit + 1)
			.Select(x => long.TryParse(x.Value, out var id) ? id : 0L).ToArray();
	}

	internal bool AllowsItem(IGameItem source)
	{
		if (!Valid) return false;
		if (Items is null && Protected.Length == 0) return true;
		// Include contents of closed containers and attachments without disclosing them.
		// Connected items can lead back to the source. Refuse oversized bundles.
		var seen = new HashSet<IGameItem>(ReferenceEqualityComparer.Instance) { source };
		var pending = new Queue<IGameItem>();
		pending.Enqueue(source);
		while (pending.TryDequeue(out var item))
		{
			if (item.Prototype is not { Id: > 0 } proto || Protected.Contains(proto.Id) ||
			    Items is not null && !Items.Contains(proto.Id)) return false;
			foreach (var child in item.ShallowItems.Concat(item.AttachedAndConnectedItems))
			{
				if (!seen.Add(child)) continue;
				if (seen.Count > 128) return false;
				pending.Enqueue(child);
			}
		}
		return true;
	}

	internal bool AllowsDestination(ICharacter actor, ICharacter? speaker, string tool, object? destination)
	{
		if (!Valid) return false;
		if (Recipients == "any") return true;
		// A public drop or stashing something in an open locker would bypass restricted giving.
		if (tool == "put") return destination is IGameItem storage && ReferenceEquals(storage.InInventoryOf, actor.Body);
		if (tool != "give" || destination is not ICharacter recipient) return false;
		return Recipients switch
		{
			"players" => recipient.IsPlayerCharacter,
			"npcs" => recipient is INPC && !recipient.IsPlayerCharacter,
			"speaker" => ReferenceEquals(speaker, recipient),
			"allies" => actor.IsAlly(recipient),
			_ => false
		};
	}
}

public sealed partial class AIControlledAI
{
	internal NpcTransferPolicy Transfers { get; private set; } = NpcTransferPolicy.Unrestricted;

	internal const string TransferHelp = @"Set the limits for giving, dropping and putting items away.

	#3ai set transfer items only <prototype IDs>#0 - only these items may change hands
	#3ai set transfer items any#0 - permit all except protected items
	#3ai set transfer protect <prototype IDs>|none#0 - keep these possessions
	#3ai set transfer recipients any|players|npcs|allies|speaker#0 - choose who can receive a gift

Each list replaces the previous list. Separate up to 24 IDs with spaces. Protection also covers items inside containers and attached items. A recipient limit also blocks drops and putting things outside your own inventory. It grants no tools.

For example, #3ai set transfer items only 147 152#0 lets this NPC part with two kinds of item.";

	private bool SetTransfers(ICharacter actor, StringStack command)
	{
		var option = command.PopForSwitch();
		var value = command.PopForSwitch();
		if (option == "reset" && value == "invalid" && command.IsFinished && !Transfers.Valid)
			Transfers = NpcTransferPolicy.Unrestricted;
		else if (!Transfers.Valid)
			return Error(actor, "The saved limits are invalid. Disable transfer tools and use ai set transfer reset invalid to restore unrestricted defaults.");
		else if (option == "recipients" && command.IsFinished && NpcTransferPolicy.KnownGroup(value))
			Transfers = Transfers with { Recipients = value };
		else if (option == "items" && value == "any" && command.IsFinished)
			Transfers = Transfers with { Items = null };
		else if (option == "protect" && value == "none" && command.IsFinished)
			Transfers = Transfers with { Protected = [] };
		else if (option == "items" && value == "only" || option == "protect" && value.Length > 0)
		{
			if (option == "items") value = command.PopSpeech();
			var ids = new HashSet<long>();
			while (value.Length > 0)
			{
				if (ids.Count >= NpcTransferPolicy.Limit || !long.TryParse(value, out var id) || id <= 0 ||
				    Gameworld.ItemProtos.Get(id) is null || !ids.Add(id))
					return Error(actor, "Supply up to 24 different existing item prototype IDs, separated by spaces.");
				value = command.PopSpeech();
			}
			if (ids.Count == 0) return Error(actor, "Supply at least one item prototype ID after only.");
			Transfers = option == "items"
				? Transfers with { Items = ids.Order().ToArray() }
				: Transfers with { Protected = ids.Order().ToArray() };
		}
		else
		{
			actor.OutputHandler.Send(TransferHelp.SubstituteANSIColour());
			return false;
		}
		return ChangedSetting(actor, "Transfer limits", DescribeTransfers(actor), summary: true);
	}

	internal string DescribeTransfers(ICharacter actor)
	{
		if (!Transfers.Valid) return "Invalid settings. All transfers blocked. See ai set transfer.".ColourError();
		string Names(long[] list) => list.Select(id =>
			$"{(Gameworld.ItemProtos.Get(id)?.Name ?? "missing").ColourName()} [#{id.ToString("N0", actor)}]").ListToString();
		var allowed = Transfers.Items is null ? "any".ColourValue() : Names(Transfers.Items);
		var protection = Transfers.Protected.Length == 0 ? "none".ColourValue() : Names(Transfers.Protected);
		return $"May transfer {allowed}. Protected items: {protection}. Recipients: {Transfers.Recipients.ColourName()}." +
			(Transfers.Recipients == "any" ? "" : " No drops or storage outside own inventory.");
	}
}
