using System.Globalization;
using System.Text;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Work.Crafts.Inputs;

#nullable enable

namespace MudSharp.Commands.Helpers;

internal sealed partial class EmploymentCommandService
{
	private const string EquipmentHelp = @"Use #3employment <host type> <host> equipment#0 with the following options.

	#3list [key]#0 or #3inspect [key]#0 shows condition, custody and outstanding work
	#3issue <item id>#0 checks out a serviceable item
	#3service <item id>#0 checks out an item for manual maintenance
	#3return <item id>#0 returns an item to the registered room or bin
	#3new <key> proto|tag <id> <working count> <spares> <room id>#0 creates a requirement
	#3set <key> counts <working count> <spares>#0 sets the working quantity and spares
	#3set <key> thresholds <service %> <withdraw %>#0 sets condition limits
	#3set <key> quality <minimum quality>#0 sets minimum item quality
	#3set <key> function any|tool|container|liquidcontainer [mass or volume]#0 sets functional requirements
	#3set <key> room <id>#0, #3bin <item id|none>#0 or #3sites <additional room ids|none>#0 sets storage and work locations
	#3set <key> installed yes|no#0 designates a fixed workstation
	#3set <key> crafts <craft ids|none>#0 selects condition repair recipes in preference order
	#3set <key> grace <game minutes>#0 sets the minimum wait before confirming a loss
	#3set <key> loan <game minutes>#0 marks overdue equipment for recall, or use 0 to disable reminders
	#3set <key> source <supplier id> <merchandise id> <maximum price>#0 approves one replacement at a time
	#3set <key> source none#0 disables purchasing
	#3register <key> <item id>#0 records a business-owned item
	#3lost <item id>#0 confirms a missing item after the grace period
	#3review <item id>#0 clears a hold or reconciles a recovered item after inspection
	#3release <item id>#0 stops tracking a returned item or a confirmed loss
	#3remove <key>#0 removes an empty requirement

Use #3goals draft new equipment <description>#0 and #3goals condition equipment <key>#0 to opt into management.";

	private void HandleEquipment(ICharacter actor, IEmploymentHost host, StringStack input)
	{
		var action = input.PopSpeech().ToLowerInvariant();
		var register = EmploymentEquipmentRegister.For(host);
		if (register is null || !CanViewOperational(actor, host) && action != "return")
		{
			actor.OutputHandler.Send("You cannot view that equipment register.");
			return;
		}

		var key = input.PopSpeech();
		if (action is "help" or "?")
		{
			actor.OutputHandler.Send(EquipmentHelp.SubstituteANSIColour());
			return;
		}

		if (action is "" or "list" or "inspect" or "show")
		{
			actor.OutputHandler.Send(EquipmentReport(actor, host, register, key, action == "inspect"));
			return;
		}

		string result;
		if (action is "issue" or "service" or "return")
		{
			if (!long.TryParse(key, out var itemId) || !input.IsFinished)
			{
				actor.OutputHandler.Send("Give the registered item number.");
				return;
			}

			if (action == "return")
			{
				register.TryReturn(itemId, actor, out result);
			}
			else
			{
				register.TryIssue(itemId, actor, out result, action == "service");
			}

			actor.OutputHandler.Send(result);
			return;
		}

		if (!TryRequireAuthority(actor, host, EmploymentAuthority.ManageStockRules, out result))
		{
			actor.OutputHandler.Send(result);
			return;
		}

		if (action is "lost" or "review" or "release")
		{
			if (!long.TryParse(key, out var itemId) || register.Find(itemId) is not { } entry || !input.IsFinished)
			{
				actor.OutputHandler.Send("Give the number of an item in this register.");
				return;
			}

			switch (action)
			{
				case "lost":
					register.TryConfirmLoss(entry, actor, out result);
					break;
				case "review":
					register.TryReview(itemId, actor, out result);
					break;
				default:
					register.TryRelease(entry, actor, out result);
					break;
			}

			actor.OutputHandler.Send(result);
			return;
		}

		var rule = register.Requirement(key);
		if (action == "new")
		{
			var kind = input.PopSpeech().ToLowerInvariant();
			if (rule is not null || kind is not ("proto" or "tag") ||
			    !long.TryParse(input.PopSpeech(), out var id) ||
			    (kind == "proto" ? actor.Gameworld.ItemProtos.Get(id) is null : actor.Gameworld.Tags.Get(id) is null) ||
			    !int.TryParse(input.PopSpeech(), out var count) || !int.TryParse(input.PopSpeech(), out var spares) ||
			    !long.TryParse(input.PopSpeech(), out var roomId) || !input.IsFinished ||
			    !ValidEquipmentRoom(actor, host, roomId))
			{
				actor.OutputHandler.Send("Choose a unique key, existing prototype or tag, counts and a room at this host.");
				return;
			}

			register.TryConfigure(new EquipmentRequirement(key, kind == "proto" ? id : null, kind == "tag" ? id : null,
				count, spares, roomId), actor, out result);
			actor.OutputHandler.Send(result);
			return;
		}

		if (rule is null)
		{
			actor.OutputHandler.Send("Choose an existing requirement or use " + "equipment help".ColourCommand() + ".");
			return;
		}

		switch (action)
		{
			case "register":
				if (!long.TryParse(input.PopSpeech(), out var itemId) || !input.IsFinished ||
				    actor.Gameworld.Items.Get(itemId) is not { } item || !actor.CanSee(item) ||
				    (item.ContainedIn ?? item).Location != actor.Location || (item.ContainedIn ?? item).RoomLayer != actor.RoomLayer)
				{
					actor.OutputHandler.Send("Select an item you can see here.");
					return;
				}

				register.TryRegister(rule, item, actor, out result);
				break;
			case "remove" when input.IsFinished:
				register.TryConfigure(rule, actor, out result, true);
				break;
			case "set":
				var changed = EditEquipment(actor, host, rule, input, out result);
				if (changed is not null)
				{
					register.TryConfigure(changed, actor, out result);
				}
				break;
			default:
				result = EquipmentHelp.SubstituteANSIColour();
				break;
		}

		actor.OutputHandler.Send(result);
	}

	private static bool ValidEquipmentRoom(ICharacter actor, IEmploymentHost host, long id) =>
		actor.Gameworld.Rooms.Get(id) is not null &&
		(host.EmploymentHostLocations().Any(x => x.Id == id) ||
		 actor.IsAdministrator() && host.EmploymentHostLocations().Count == 0);

	private static EquipmentRequirement? EditEquipment(ICharacter actor, IEmploymentHost host, EquipmentRequirement rule,
		StringStack input, out string reason)
	{
		var action = input.PopSpeech().ToLowerInvariant();
		var argument = input.PopSpeech();
		reason = "Check the arguments for " + $"equipment set {rule.Key} {action}".ColourCommand() +
		         " using " + "equipment help".ColourCommand() + ".";
		switch (action)
		{
			case "counts" when int.TryParse(argument, out var count) &&
			                   int.TryParse(input.PopSpeech(), out var spares) && input.IsFinished:
				return rule with { InService = count, Spares = spares };
			case "thresholds" when double.TryParse(argument.TrimEnd('%'), NumberStyles.Float, actor, out var due) &&
			                       double.TryParse(input.PopSpeech().TrimEnd('%'), NumberStyles.Float, actor, out var stop) &&
			                       input.IsFinished:
				return rule with { ServiceAt = due / 100.0, WithdrawAt = stop / 100.0 };
			case "room" when long.TryParse(argument, out var roomId) && ValidEquipmentRoom(actor, host, roomId) && input.IsFinished:
				return rule with { RoomId = roomId, BinId = null };
			case "bin" when input.IsFinished:
				if (argument.EqualTo("none")) return rule with { BinId = null };
				if (long.TryParse(argument, out var bin) && actor.Gameworld.Items.Get(bin) is { } storage &&
				    storage.IsOwnedBy(host) && storage.Location?.Id == rule.RoomId && storage.GetItemType<IContainer>() is not null)
				{
					return rule with { BinId = bin };
				}
				return null;
			case "installed" when input.IsFinished && argument.ToLowerInvariant() is "yes" or "no":
				return rule with { Installed = argument.EqualTo("yes") };
			case "grace" when input.IsFinished && int.TryParse(argument, out var grace):
				return rule with { LossGraceMinutes = grace };
			case "loan" when input.IsFinished && int.TryParse(argument, out var minutes):
				return rule with { LoanMinutes = minutes };
			case "quality" when input.IsFinished && Enum.TryParse<ItemQuality>(argument.CollapseString(), true, out var quality):
				return rule with { MinimumQuality = quality };
			case "function" when Enum.TryParse<EquipmentFunction>(argument, true, out var function):
				var capacity = 0.0;
				if (!input.IsFinished && (!actor.Gameworld.UnitManager.TryGetBaseUnits(input.SafeRemainingArgument,
					    function == EquipmentFunction.Container ? UnitType.Mass : UnitType.FluidVolume, actor, out capacity) ||
				    capacity <= 0))
				{
					return null;
				}

				return rule with { Function = function, MinimumCapacity = capacity };
			case "sites":
			case "crafts":
				var ids = new List<long>();
				if (action == "crafts" && !TryRequireAuthority(actor, host, EmploymentAuthority.ManageCraftRules, out reason))
				{
					return null;
				}

				if (!argument.EqualTo("none") || !input.IsFinished)
				{
					do
					{
						if (!long.TryParse(argument, out var id) ||
						    (action == "sites" ? !ValidEquipmentRoom(actor, host, id) :
							    actor.Gameworld.Crafts.Get(id)?.Inputs.OfType<ConditionRepairInput>().Count() != 1))
						{
							reason = "Use rooms belonging to this employer or crafts with exactly one condition repair input.";
							return null;
						}

						ids.Add(id);
						argument = input.PopSpeech();
					} while (argument.Length > 0);
				}

				return action == "sites" ? rule with { OtherRooms = ids.Distinct().ToArray() }
					: rule with { ServiceCrafts = ids.Distinct().ToArray() };
			case "source":
				if (!TryRequireAuthority(actor, host, EmploymentAuthority.ApprovePurchases, out reason)) return null;
				if (argument.EqualTo("none") && input.IsFinished)
				{
					return rule with { SupplierId = null, SupplierLineId = null, MaximumPrice = 0, Purchase = false };
				}

				if (!long.TryParse(argument, out var shopId) || actor.Gameworld.Shops.Get(shopId) is not { } supplier ||
				    host is IShop buyer && (buyer.Id == shopId || buyer.Currency.Id != supplier.Currency.Id) ||
				    !long.TryParse(input.PopSpeech(), out var lineId) ||
				    supplier.Merchandises.FirstOrDefault(x => x.Id == lineId) is not { WillSell: true, MerchandiseType: MerchandiseType.Item, Item: { } proto } ||
				    (rule.PrototypeId is { } expected && expected != proto.Id) ||
				    !supplier.Currency.TryGetBaseCurrency(input.SafeRemainingArgument, out var maximum) || maximum <= 0)
				{
					reason = "Specify a different supplier, its matching sale line and a positive maximum price.";
					return null;
				}

				return rule with { SupplierId = shopId, SupplierLineId = lineId, MaximumPrice = maximum, Purchase = true };
			default:
				return null;
		}
	}
	private static string EquipmentReport(ICharacter actor, IEmploymentHost host, EmploymentEquipmentRegister register,
		string key, bool inspect)
	{
		var builder = new StringBuilder($"Equipment for {host.EmploymentHostName.ColourName()}");
		var instant = EmploymentEquipmentRegister.CurrentTime(host);
		string Ago(EquipmentTime timestamp) => instant.Since(timestamp) switch
		{
			null => "on a previous clock",
			{ Ticks: 0 } => "just now",
			var elapsed => $"{elapsed.Value.Describe(actor)} ago"
		};
		foreach (var rule in register.Requirements.Where(x => string.IsNullOrEmpty(key) || x.Key.EqualTo(key))
		                             .OrderBy(x => x.Key))
		{
			var entries = register.Items.Where(x => x.Key == rule.Key).OrderBy(x => x.ItemId).ToList();
			if (inspect)
			{
				entries = entries.Select(x => register.Inspect(x, instant)).ToList();
			}

			var ready = entries.Count(x => !x.CustodianId.HasValue &&
				register.Status(x) is EquipmentAvailability.Ready or EquipmentAvailability.ServiceDue);
			var issued = entries.Count(x => !x.Lost && x.CustodianId.HasValue);
			var match = rule.PrototypeId is { } proto ? $"prototype #{proto.ToString("N0", actor)}" : $"tag #{rule.TagId}";
			builder.AppendLine();
			builder.AppendLine($"{rule.Key.ColourName()} ({match}, {rule.Function.DescribeEnum()}, {rule.MinimumQuality.DescribeEnum()} or better)");
			builder.AppendLine(string.Format(actor, "  Target {0:N0} working and {1:N0} spare. Ready {2:N0}, issued {3:N0}, recorded {4:N0}.",
				rule.InService, rule.Spares, ready, issued, entries.Count(x => !x.Lost)));
			builder.AppendLine(string.Format(actor, "  Home #{0:N0}{1}. Service at {2:P0}, withdraw at {3:P0}. Loss grace {4:N0} game minutes.",
				rule.RoomId, rule.BinId.HasValue ? $" in bin #{rule.BinId}" : "", rule.ServiceAt, rule.WithdrawAt, rule.LossGraceMinutes));
			builder.AppendLine(rule.LoanMinutes > 0
				? $"  Request returns after {rule.LoanMinutes.ToString("N0", actor)} game minutes."
				: "  Loan reminders disabled.");
			builder.AppendLine($"  Work sites {(rule.OtherRooms ?? []).Prepend(rule.RoomId).Distinct().Select(x => x.ToString("N0", actor)).ListToCommaSeparatedValues()}. " +
			                   $"Installed {rule.Installed.ToColouredString()}. Service crafts {(rule.ServiceCrafts ?? []).Select(x => $"#{x}").DefaultIfEmpty("none").ListToCommaSeparatedValues()}.");
			if (rule.MinimumCapacity > 0)
			{
				builder.AppendLine("  Minimum capacity " + actor.Gameworld.UnitManager.DescribeExact(rule.MinimumCapacity,
					rule.Function == EquipmentFunction.Container ? UnitType.Mass : UnitType.FluidVolume, actor));
			}
			if (rule.SupplierId is { } id && actor.Gameworld.Shops.Get(id) is { } supplier)
			{
				var status = rule.Purchase ? "authorised" : "disabled";
				builder.AppendLine($"  Purchasing {status}. Supplier {supplier.Name.ColourName()} (#{id}), line #{rule.SupplierLineId}, up to {supplier.Currency.Describe(rule.MaximumPrice, CurrencyDescriptionPatternType.ShortDecimal)}.");
			}
			else
			{
				builder.AppendLine(rule.Purchase ? "  The authorised supplier is unavailable.".ColourError() :
					"  Replacement purchases disabled. No supplier selected.");
			}
			foreach (var entry in entries)
			{
				var item = register.Resolve(entry);
				var held = entry.CustodianId.HasValue ? $" with worker #{entry.CustodianId}" : "";
				var task = entry.TaskId.HasValue ? $" task {entry.TaskId}" : "";
				var name = item?.Name ?? "unavailable";
				var status = register.Status(entry);
				builder.AppendLine(string.Format(actor, "  #{0} {1}   wear condition {2:P2}, physical condition {3:P0}   {4}{5}{6}",
					entry.ItemId, name, item?.Condition ?? entry.Condition, item?.DamageCondition ?? entry.DamageCondition,
					(status == EquipmentAvailability.ServiceDue ? "Service due" : status.DescribeEnum()).ColourName(), held, task));
				if (status == EquipmentAvailability.Damaged)
					builder.AppendLine("    Repair physical damage with a suitable repair kit.".ColourError());
				else if (status is EquipmentAvailability.ServiceDue or EquipmentAvailability.Withdrawn &&
				         rule.ServiceCrafts is not { Length: > 0 })
					builder.AppendLine("    No internal service craft. Arrange outside attention.".ColourError());
				if (entry.Inspected is { } inspected)
					builder.AppendLine($"    Inspected {Ago(inspected)}. Completed services {entry.Services.ToString("N0", actor)}.");
				if (entry.LastService is { } serviced)
					builder.AppendLine($"    Last serviced {Ago(serviced)}.");
				if (entry.IssuedAt is { } loan && entry.CustodianId.HasValue)
					builder.AppendLine($"    Issued {Ago(loan)}.");
				if (entry.ServiceHold is not null) builder.AppendLine("    " + entry.ServiceHold.ColourError());
				if (!entry.Lost && entry.MissingSince is { } since)
				{
					builder.AppendLine($"    First reported missing {Ago(since)}. Check custody before confirming loss.".ColourError());
				}
			}
		}

		if (register.Requirements.Count == 0) builder.AppendLine("\nThere are no requirements. Use " + "equipment help".ColourCommand() + ".");
		else if (key.Length > 0 && register.Requirement(key) is null) builder.AppendLine("\nNo such equipment requirement.".ColourError());
		return builder.ToString();
	}
}
