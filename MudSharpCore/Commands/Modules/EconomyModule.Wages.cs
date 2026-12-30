#nullable enable
using MudSharp.Accounts;
using MudSharp.Community;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Wages;
using MudSharp.Server;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string WageHelp = """
		Review a household payroll and existing shopper schedules with #3wagegroup#0.
		Administrators can audit. Senior administrators can authorise financial changes.
		Use monetary amounts in the local currency, with quotes around multi-word amounts.

		#3wagegroup list#0
		#3wagegroup new <zone> <name>#0 - create a draft
		#3wagegroup <id> preview [days]#0 - review the proposed next 30 game days
		#3wagegroup <id> visits [page]#0 - inspect the last visits and individual offers
		#3wagegroup <id> purchases [days]#0 - paid purchases, declined offers and coverage
		#3wagegroup <id> choices approve|cancel confirm <reason>#0 - review changes for the next payday
		#3wagegroup <id> hold|release <merchandise id> confirm <reason>#0 - suspend or resume one wage line
		#3wagegroup <id> statement <character id> [page]#0 - private receipts
		#3wagegroup <id> audit#0 - recent mandates and decisions
		#3wagegroup <id> desk <clan> <room> <hold> <cap> <income name>#0 - use 0 to disable income
		#3wagegroup <id> exclude <clan> <shop> on|off#0 - exclude a controlled outlet
		#3wagegroup <id> enrol <npc> clan <clan> office <appointment>|rank#0
		#3wagegroup <id> retire <npc> <clan> <appointment or 0> confirm <reason>#0
		#3wagegroup <id> policy local <percent> save <percent> target <percent>#0
		#3wagegroup <id> period <day> <hour> <delay in game minutes>#0
		#3wagegroup <id> income on|off#0 - enable or disable the individual caps
		#3wagegroup <id> approve confirm <reason>#0 - authorise collection from the next native pay
		#3wagegroup <id> pause purchases|all confirm <reason>#0 - suspend purchases or all transfers
		#3wagegroup <id> resume confirm <reason>#0 - resume an approved mandate
		#3wagegroup <id> close|open <clan> confirm <reason>#0 - suspend or resume one desk
		#3wagegroup <id> separate <clan> <npc> <excess> confirm <reason>#0 - verify non-wage debt before reconciliation
		#3wagegroup <id> reconcile <clan> confirm <reason>#0 - accept inspected funds, forfeit this month's support
		#3wagegroup <id> cashbox <clan> <item id or 0>#0 - require a particular treasury chest
		#3wagegroup <id> probate <npc> confirm <reason>#0 - attest creditors are resolved and release held late pay to the recorded heir
		#3wagegroup <id> revival <npc> confirm <reason>#0 - reconcile a clear ordinary case, use probate for civil cases
		#3wagegroup <id> restore confirm <reason>#0 - stop and return ordinary visits for editing
		Use #3shopper edit new wage <zone> <name>#0, then #3shopper set group <id>#0 and
		#3shopper set pair <population shopper>#0 before approval. No funds move during editing.
		""";

	[PlayerCommand("WageBill", "wagebill")]
	[RequiredCharacterState(CharacterState.Able)]
	[HelpInfo("wagebill", "Use #3wagebill <clan>#0 to review your employer's household payroll, arrears and next shortfall with treasury privileges.", AutoHelp.HelpArgOrNoArg)]
	protected static void WageBill(ICharacter actor, string input)
	{
		var clan = actor.Gameworld.Clans.GetByIdOrName(input.RemoveFirstWord());
		if (clan == null || !actor.IsAdministrator() && !actor.ClanMemberships.Any(x => x.Clan == clan &&
		    !x.IsArchivedMembership && x.NetPrivileges.HasFlag(ClanPrivilegeType.CanViewTreasury)) ||
		    WageService.ForClan(actor.Gameworld, clan.Id) is not { } group)
		{
			actor.OutputHandler.Send("No household payroll is available to you for that clan.".ColourError());
			return;
		}
		actor.OutputHandler.Send(WageService.DeskReport(actor, group, group.Desks.Single(x => x.ClanId == clan.Id), false));
	}

	[PlayerCommand("WageGroup", "wagegroup")]
	[CommandPermission(PermissionLevel.Admin)]
	[HelpInfo("wagegroup", WageHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void WageGroupCommand(ICharacter actor, string input)
	{
		try
		{
			actor.OutputHandler.Send(ManageWages(actor, new StringStack(input.RemoveFirstWord())));
		}
		catch (Exception ex)
		{
			ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(ex, "Household payroll command", false));
			actor.OutputHandler.Send("Unable to verify the mandate. Review the records and the error log before retrying.".ColourError());
		}
	}

	private static string ManageWages(ICharacter actor, StringStack args)
	{
		var world = actor.Gameworld;
		var groups = WageService.Groups(world);
		var senior = actor.IsAdministrator(PermissionLevel.SeniorAdmin);
		const string denied = "Financial control requires a senior administrator.";
		var first = args.PopSpeech();
		if (first.EqualTo("list"))
			return groups.Count == 0 ? "No household payrolls." : string.Join("\n", groups.Select(g =>
				$"#{g.Id.ToStringN0(actor)} {g.Name.ColourName()} {g.Status.DescribeEnum().ColourValue()}, zone #{g.ZoneId.ToStringN0(actor)}, {g.Sources.Count(x => !x.Retired).ToStringN0(actor)} sources."));
		if (first.EqualTo("new"))
		{
			if (!senior) return denied.ColourError();
			var area = world.EconomicZones.GetByIdOrName(args.PopSpeech());
			var name = args.SafeRemainingArgument.Trim().Trim('"');
			if (area?.Currency == null || name.Length is < 1 or > 80 || groups.Any(g => g.Name.EqualTo(name)))
				return "Choose a zone with currency and a unique name up to 80 characters.".ColourError();
			var draft = new WageGroup(groups.Select(x => x.Id).DefaultIfEmpty().Max() + 1, area.Id, area.Currency.Id, name);
			WageService.Amend(actor, null, draft, "Draft created");
			return $"Created draft #{draft.Id.ToStringN0(actor)} {name.ColourName()}.";
		}
		if (!long.TryParse(first, out var id) || WageService.Group(world, id) is not { } group)
			return "Choose a wage group by number.".ColourError();

		var action = args.PopForSwitch();
		var zone = WageService.Zone(world, group);
		var now = zone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		var editing = WageService.Editable(group);
		var next = group;
		var note = action + " " + args.SafeRemainingArgument;
		bool Confirm() => args.PopSpeech().EqualTo("confirm") && !string.IsNullOrWhiteSpace(args.SafeRemainingArgument);
		bool Cash(string input, out decimal amount)
		{
			amount = 0;
			return input == "0" || zone.Currency.TryGetBaseCurrency(input, out amount) &&
				amount >= 0 && amount % WageService.Unit(zone.Currency) == 0;
		}
		const string confirm = "Include confirm and a reason after reviewing the preview.";
		switch (action)
		{
			case "preview":
				var days = 30;
				if (!args.IsFinished && (!int.TryParse(args.PopSpeech(), out days) || days is < 1 or > 366))
					return "Preview between 1 and 366 game days.".ColourError();
				return WageService.Preview(actor, group, days);
			case "visits":
				var visitPage = 1;
				if (!args.IsFinished && (!int.TryParse(args.PopSpeech(), out visitPage) || visitPage is < 1 or > 100000 || !args.IsFinished))
					return "Choose a positive page number.".ColourError();
				return WageService.Visits(actor, group, visitPage);
			case "purchases":
				var past = 30;
				if (!args.IsFinished && (!int.TryParse(args.PopSpeech(), out past) || past is < 1 or > 366 || !args.IsFinished))
					return "Review between 1 and 366 game days.".ColourError();
				return WageService.Purchases(actor, group, past);
			case "statement":
				var page = 1;
				if (!long.TryParse(args.PopSpeech(), out var person) || group.Sources.All(x => x.CharacterId != person) ||
				    !args.IsFinished && (!int.TryParse(args.PopSpeech(), out page) || page is < 1 or > 100000))
					return "Specify an enrolled character ID and an optional positive page number.".ColourError();
				return WageService.Statement(actor, group, person, page);
			case "audit":
				var changes = CivilRegistry.For(world).All<WageService.Amendment>("WageChange")
					.Where(x => x.GroupId == id).OrderByDescending(x => WageService.Date(world, x.At)).Take(30);
				return string.Join("\n", changes.Select(x =>
					$"{x.At} #{x.ActorId.ToStringN0(actor)} {x.Before?.Status.DescribeEnum()} -> {x.After.Status.DescribeEnum()} {x.Reason}").DefaultIfEmpty("No in-game changes."));
		}

		if (!senior) return denied.ColourError();
		if (note.Length > 500) return "Keep this instruction below 500 characters.".ColourError();
		if (!editing && action is "policy" or "desk" or "enrol" or "income" or "exclude" or "period" or "retire" or "cashbox")
			return "Restore the ordinary schedules before editing the mandate.".ColourError();
		WageBook? reconciled = null;
		switch (action)
		{
			case "choices":
				var decision = args.PopForSwitch();
				if (decision is not ("approve" or "cancel") || !Confirm()) return confirm.ColourError();
				if (decision == "approve")
				{
					if (WageService.PrepareReview(world, group, out var review) is { } reviewError)
						return reviewError.ColourError();
					next = group with { ShoppingReview = review };
				}
				else
				{
					if (group.ShoppingReview == null) return "There is no pending review.".ColourError();
					next = group with { ShoppingReview = null };
				}
				break;
			case "hold":
			case "release":
				if (!long.TryParse(args.PopSpeech(), out var line) || !Confirm()) return confirm.ColourError();
				if (action == "hold" && !WageService.Shoppers(world, group)
					    .Any(x => x.Line != null && x.EffectiveChoices.Any(c => c.MerchandiseId == line)))
					return "Choose a merchandise ID on a current wage schedule.".ColourError();
				if ((action == "hold") == group.SuspendedLines.Contains(line))
					return "That would leave this line unchanged.".ColourError();
				next = group with { SuspendedLines = action == "hold"
					? [.. group.SuspendedLines, line] : group.SuspendedLines.Where(x => x != line).ToArray() };
				break;
			case "desk":
				if (!long.TryParse(args.PopSpeech(), out var clanId) || world.Clans.Get(clanId) is not { } clan ||
				    !long.TryParse(args.PopSpeech(), out var roomId) || !Cash(args.PopSpeech(), out var hold) ||
				    !Cash(args.PopSpeech(), out var cap) || cap > 0 && args.IsFinished)
					return "Specify clan, room, protected amount, income cap and income name.".ColourError();
				var existing = group.Desks.FirstOrDefault(x => x.ClanId == clanId);
				var desk = new WageDesk(clanId, roomId, clan.PaymasterItemProto?.Id ?? 0, clan.ClanBankAccount?.Id ?? 0,
					hold, cap, args.SafeRemainingArgument, existing?.ExcludedShops ?? [], existing?.Closed ?? false, existing?.CashboxId ?? 0);
				if (WageService.DeskFailure(clan, zone, desk) is { } issue) return issue.ColourError();
				if (groups.Any(g => g.Id != id && g.Desks.Any(x => x.ClanId == clanId)))
					return "This clan already has a mandate.".ColourError();
				next = group with { Desks = [.. group.Desks.Where(x => x.ClanId != clanId), desk] };
				break;
			case "enrol":
				if (!long.TryParse(args.PopSpeech(), out var member) || !args.PopSpeech().EqualTo("clan") ||
				    !long.TryParse(args.PopSpeech(), out var employer)) return "Specify an NPC and clan.".ColourError();
				var kind = args.PopForSwitch();
				long post = 0;
				if (kind is not ("office" or "rank") || kind == "office" &&
				    (!long.TryParse(args.PopSpeech(), out post) || post <= 0) || !args.IsFinished)
					return "Specify rank or office and its appointment number.".ColourError();
				var error = WageService.Identify(world, group, member, employer, post, out var source);
				if (error != null) return error.ColourError();
				next = group with { Sources = [.. group.Sources.Where(x => x.CharacterId != member ||
					x.ClanId != employer || x.OfficeId != post), source!] };
				break;
			case "retire":
				if (!long.TryParse(args.PopSpeech(), out var worker) || !long.TryParse(args.PopSpeech(), out var job) ||
				    !long.TryParse(args.PopSpeech(), out var appointment) || !Confirm()) return confirm.ColourError();
				var retired = group.Sources.SingleOrDefault(x => x.CharacterId == worker && x.ClanId == job &&
				                                            x.OfficeId == appointment && !x.Retired);
				if (retired == null) return "No such active pay source.".ColourError();
				next = group with { Sources = group.Sources.Select(x => x == retired ? x with { Retired = true } : x).ToArray() };
				break;
			case "period":
				if (!int.TryParse(args.PopSpeech(), out var day) || !int.TryParse(args.PopSpeech(), out var hour) ||
				    !int.TryParse(args.PopSpeech(), out var minutes)) return "Specify day, hour and delay in minutes.".ColourError();
				if (group.ApprovedFrom.Length != 0) return "An established settlement period cannot be moved.".ColourError();
				next = group with { PeriodDay = day, PeriodHour = hour, DelayMinutes = minutes };
				break;
			case "policy":
				if (!args.PopSpeech().EqualTo("local") || !int.TryParse(args.PopSpeech(), out var local) ||
				    !args.PopSpeech().EqualTo("save") || !int.TryParse(args.PopSpeech(), out var save) ||
				    !args.PopSpeech().EqualTo("target") || !int.TryParse(args.PopSpeech(), out var target))
					return "Specify whole percentages for local, save and target.".ColourError();
				next = group with { LocalPercent = local, SavePercent = save, SavingTargetPercent = target };
				break;
			case "income":
				var toggle = args.PopForSwitch();
				if (toggle is not ("on" or "off")) return "Choose on or off.".ColourError();
				next = group with { IncomeEnabled = toggle == "on" };
				break;
			case "probate":
			case "revival":
				if (!long.TryParse(args.PopSpeech(), out var beneficiary) || !Confirm()) return confirm.ColourError();
				return WageService.ReviewProbate(actor, group, beneficiary, action == "revival", args.SafeRemainingArgument)
					? "Household probate review recorded.".ColourValue()
					: "Check the earlier estate, unpaid claims, revival status and beneficiary. Civil revivals go through probate.".ColourError();
			case "cashbox":
			case "exclude":
			case "open":
			case "close":
			case "separate":
			case "reconcile":
				if (!long.TryParse(args.PopSpeech(), out var number) ||
				    group.Desks.SingleOrDefault(x => x.ClanId == number) is not { } office ||
				    world.Clans.Get(number) is not { } institution) return "Specify an employer on this roll.".ColourError();
				var updated = office;
				if (action == "cashbox")
				{
					if (!long.TryParse(args.PopSpeech(), out var chestId) || chestId < 0 ||
					    WageService.MissingCashbox(institution, office with { CashboxId = chestId }))
						return "Choose a chest in a treasury room or 0 to remove this restriction.".ColourError();
					updated = office with { CashboxId = chestId };
				}
				else if (action == "separate")
				{
					if (!long.TryParse(args.PopSpeech(), out var workerId) || !Cash(args.PopSpeech(), out var excess) ||
					    !Confirm()) return confirm.ColourError();
					var total = institution.Memberships.SingleOrDefault(m => m.MemberId == workerId)
						?.BackPayDiciontary.GetValueOrDefault(zone.Currency);
					if (total == null || WageService.Separate(WageService.Book(world, group, number), workerId,
						    total.Value, excess) is not { } split)
						return "Confirm the exact additional debt on a held payroll. No balance has changed.".ColourError();
					reconciled = split;
				}
				else if (action == "exclude")
				{
					if (!long.TryParse(args.PopSpeech(), out var shop) || world.Shops.Get(shop)?.EconomicZone != zone)
						return "Choose a shop in this zone.".ColourError();
					var setting = args.PopForSwitch();
					if (setting is not ("on" or "off")) return "Choose on or off.".ColourError();
					updated = office with { ExcludedShops = setting == "on"
						? office.ExcludedShops.Append(shop).Distinct().ToArray()
						: office.ExcludedShops.Where(x => x != shop).ToArray() };
				}
				else if (!Confirm()) return confirm.ColourError();
				else if (action == "reconcile")
				{
					var book = WageService.Book(world, group, number);
					if (WageService.DeskFailure(institution, zone, office) is { } failure) return failure.ColourError();
					if (book.Claims.GroupBy(x => x.CharacterId).Any(x => book.TrackedDebt(x.Key) != institution.Memberships
						    .SingleOrDefault(m => m.MemberId == x.Key)?.BackPayDiciontary.GetValueOrDefault(zone.Currency)))
						return "Native debts do not match. Resolve the mismatch before reconciling.".ColourError();
					reconciled = book with { ExpectedFunds = WageService.Funds(institution, zone.Currency).Total,
						Period = WageService.Stamp(WagePolicy.Period(group, now)), Measured = office.IncomeCap,
						Review = false, Warning = "Inspected. Background income blocked until next period." };
				}
				else updated = office with { Closed = action == "close" };
				next = group with { Desks = group.Desks.Select(x => x == office ? updated : x).ToArray() };
				break;
			case "approve":
			case "resume":
				if (!Confirm()) return confirm.ColourError();
				if (action == "approve" && !editing || action == "resume" && (editing || group.Status == WageStatus.Active))
					return "Approve a draft or resume a paused mandate.".ColourError();
				if (WageService.Validate(world, group) is { } problem) return problem.ColourError();
				next = group with { Status = WageStatus.Active, ApprovedFrom = WageService.Stamp(now) };
				break;
			case "pause":
				var scope = args.PopForSwitch();
				if (!group.Collecting || scope is not ("purchases" or "all") || !Confirm()) return confirm.ColourError();
				next = group with { Status = scope == "all" ? WageStatus.Stopped : WageStatus.PurchasesPaused,
					ShoppingReview = scope == "all" ? null : group.ShoppingReview };
				break;
			case "restore":
				if (group.Status == WageStatus.Draft || !Confirm()) return confirm.ColourError();
				next = group with { Status = WageStatus.Stopped, Commissioned = false, ShoppingReview = null };
				break;
			default:
				return WageHelp.SubstituteANSIColour();
		}
		if (!next.ValidPolicy) return "Invalid period or percentages. Local and saving shares may total at most 100%.".ColourError();
		WageService.Amend(actor, group, next, note, reconciled, action == "restore");
		return $"Recorded {action.ColourCommand()} for {next.Name.ColourName()}. Status {next.Status.DescribeEnum().ColourValue()}.";
	}
}
