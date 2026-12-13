#nullable enable

using System.Data;
using System.Globalization;
using CultureInfo = System.Globalization.CultureInfo;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Models;

namespace MudSharp.Commands.Modules;

internal partial class BuilderModule
{
	private const string AnatomyPackageHelp = @"Prepare body changes in a private draft and apply the reviewed result at a server restart.
	#3bodypackage new <name> | list | edit <id> | close#0
	#3bodypackage status | diff | validate | impact [page]#0
	#3bodypackage receipt [page]#0
	#3bodypackage set <body-id> <part-id or 0> <field> <value>#0
	#3bodypackage fields | add <body-id> part|limb|speed <definition>#0
	#3bodypackage revise <body-id> <draft-id> part|limb|speed <definition>#0
	#3bodypackage undo <body-id> <part-id or 0> <field> | rebase#0
	#3bodypackage policy block|inventory|drop|delete#0
	#3bodypackage adopt | submit | approve | return <reason> | reopen | discard#0
	#3bodypackage queue [force inventory|drop|delete] | unqueue#0

	Use #3bodypart set upstream#0 and #3bodyproto set part remove|restore#0 in a selected draft.
	#3diff#0 shows the stored and proposed values. Use #3impact#0 for the saved-body compatibility and displacement report.
	A high administrator can adopt a proposed seeder update as a private draft. Submitted packages can be reviewed and queued by a high administrator. Approval freezes the disposition policy.";

	[PlayerCommand("BodyPackage", "bodypackage")]
	[CommandPermission(PermissionLevel.SeniorAdmin)]
	[HelpInfo("bodypackage", AnatomyPackageHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void BodyPackageCommand(ICharacter actor, string input)
	{
		var args = new StringStack(input.RemoveFirstWord());
		var action = args.PopSpeech().ToLowerInvariant();
		try
		{
			using var session = new FMDB();
			var db = FMDB.Context;
			var account = actor.Account.Id;
			bool reviewer = actor.IsAdministrator(PermissionLevel.HighAdmin);
			switch (action)
			{
				case "fields":
					actor.OutputHandler.Send("Part fields: upstream (0 for none), exclude, role, shape, part-type (Wear, Grabbing, Wielding or GrabbingWielding), description, limb-membership:<limb-id>.\n" +
						"On an external host use internal-location:<organ-or-bone-id> with chance|true/false|proximity-group (omit the value to remove). On a bone use bone-protection:<organ-id> with a percentage chance.\n" +
						"Prototype fields use target 0: wearsize, minimum-legs-to-stand, minimum-wings-to-fly, position:<id>, speed:<id>:<property>. Speed properties are alias, first-person-verb, third-person-verb, present-participle, multiplier, stamina-multiplier and position-id.\n" +
						"Use add <prototype-id> part <template> <name> [upstream|host <part>], speed <position> <alias> <rate> <stamina> <first> <third> <participle>, or limb <name> type <type> root <id> parts <ids> [spine <ids>] [damage <n>] [pain <n>].");
					return;
				case "new":
					var created = AnatomyPackageService.Create(db, account, args.SafeRemainingArgument.Trim());
					actor.OutputHandler.Send($"Opened private anatomy draft #{created.Id} ({created.Name}).");
					return;
				case "list":
					var visible = db.AnatomyChangePackages.AsNoTracking().Where(x => x.OwnerAccountId == account ||
						reviewer && x.Status != "Draft" && x.Status != "Discarded").OrderByDescending(x => x.Id)
						.Select(x => new { x.Id, x.Name, x.Status }).Take(100).ToList();
					actor.OutputHandler.Send(visible.Count == 0 ? "You have no visible anatomy packages." :
						string.Join("\n", visible.Select(x => $"#{x.Id} {x.Name} ({x.Status})")));
					return;
				case "close":
					AnatomyPackageService.Select(db, account, null);
					actor.OutputHandler.Send("Closed the anatomy package. Ordinary anatomy editing is active.");
					return;
				case "edit":
					var selected = long.TryParse(args.PopSpeech(), out var id) ? db.AnatomyChangePackages.Find(id) : null;
					if (selected is null || !AnatomyPackageService.Visible(selected, account, reviewer))
						throw new ArgumentException("Choose a package from bodypackage list.");
					AnatomyPackageService.Select(db, account, selected.Id);
					actor.OutputHandler.Send($"Selected anatomy package #{selected.Id} ({selected.Status}).");
					return;
			}

			var package = SelectedAnatomyPackage(db, account);
			if (package is null || !AnatomyPackageService.Visible(package, account, reviewer)) throw new ArgumentException("Select an anatomy package first.");
			switch (action)
			{
				case "add":
				case "revise":
					var owner = ResolveBodyPrototype(actor, args.PopSpeech());
					if (owner is null) return;
					long? replace = null;
					if (action == "revise")
					{
						if (!long.TryParse(args.PopSpeech(), out var key) || key >= 0) throw new ArgumentException("Choose the negative draft definition ID.");
						replace = key;
					}
					AddAnatomyDefinition(actor, db, package, owner, args.PopSpeech().ToLowerInvariant(), args, replace);
					return;
				case "status":
				case "diff":
					var lines = AnatomyPackageService.Edits(package).Select(e => $"Body #{e.PrototypeId}, target #{e.PartId}, {e.Field}: {e.Before} -> {e.After}");
					actor.OutputHandler.Send($"Package #{package.Id} {package.Name} ({package.Status}), version {package.Version}, policy {package.Policy}.\n" +
						$"Author {(package.OwnerAccountId == 0 ? "installer" : $"#{package.OwnerAccountId}")}, reviewer {package.ReviewerAccountId?.ToString() ?? "pending"}, queued by {package.QueuedByAccountId?.ToString() ?? "pending"}.\n" +
						string.Join("\n", lines) + "\n" + (AnatomyPackageService.ReviewedImpact(package)?.Summary ?? AnatomyPackageService.Receipt(package)?.Summary ?? package.Report));
					return;
				case "receipt":
					var receipt = AnatomyPackageService.Receipt(package) ?? throw new ArgumentException("This package has no applied item receipt.");
					int receiptPage = 1;
					if (!args.IsFinished && (!int.TryParse(args.PopSpeech(), out receiptPage) || receiptPage < 1 || receiptPage > Math.Max(1, (receipt.Items.Count + 19) / 20)))
						throw new ArgumentException("Choose an available receipt page.");
					actor.OutputHandler.Send($"Package #{package.Id} applied {receipt.Items.Count} item dispositions. Page {receiptPage}.\n" +
						string.Join("\n", receipt.Items.Skip((receiptPage - 1) * 20).Take(20).Select(x =>
							$"Item #{x.ItemId} on body #{x.BodyId}: {x.Action}" +
							(x.CharacterId is { } owner ? $" (character #{owner})" : "") +
							(x.RoomId is { } room ? $" to room #{room}, layer {x.RoomLayer}" : ""))));
					return;
				case "validate":
					var errors = AnatomyPackageService.Validate(db, package);
					actor.OutputHandler.Send(errors.Count == 0 ? "The final anatomy passes structural validation." : string.Join("\n", errors.Take(25)));
					return;
				case "impact":
					int page = 1;
					if (!args.IsFinished && (!int.TryParse(args.PopSpeech(), out page) || page < 1 || page > 1000000))
						throw new ArgumentException("Use bodypackage impact with a positive page number up to one million.");
					BeginAnatomyPreview(actor, package.Id, package.Version, reviewer, page);
					return;
				case "set":
				case "undo":
					if (!long.TryParse(args.PopSpeech(), out var proto) || !long.TryParse(args.PopSpeech(), out var part))
						throw new ArgumentException("Supply a body prototype ID and a target ID (0 for prototype fields).");
					var field = args.PopSpeech().ToLowerInvariant();
					if (action == "set" && AnatomyNewDefinitions.Handles(field)) throw new ArgumentException("Use bodypackage add or revise for a new definition.");
					if (action == "undo") UndoAnatomyEdit(db, package, account, proto, part, field);
					else AnatomyPackageService.Stage(db, package, account, proto, part, field, args.SafeRemainingArgument.Trim());
					break;
				case "rebase":
					AnatomyPackageService.Rebase(db, package, account);
					break;
				case "adopt": case "policy": case "submit": case "approve": case "return": case "reopen": case "queue": case "unqueue": case "discard":
					var argument = args.SafeRemainingArgument.Trim();
					if (action == "return" && string.IsNullOrEmpty(argument)) throw new ArgumentException("Give the author a reason for returning the draft.");
					AnatomyPackageService.Transition(db, package, account, reviewer, action, action == "return" ? argument : argument.ToLowerInvariant());
					break;
				default: actor.OutputHandler.Send(AnatomyPackageHelp.SubstituteANSIColour()); return;
			}
			actor.OutputHandler.Send($"Package #{package.Id} is {package.Status}. Item disposition: {package.Policy}.");
		}
		catch (DbUpdateConcurrencyException) { actor.OutputHandler.Send("Another builder changed this package. Inspect its current status before retrying."); }
		catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException) { actor.OutputHandler.Send(ex.Message.ColourError()); }
	}

	private static AnatomyChangePackage? SelectedAnatomyPackage(FuturemudDatabaseContext db, long account) =>
		(from selection in db.AnatomyPackageSelections
		 join package in db.AnatomyChangePackages on selection.PackageId equals package.Id
		 where selection.AccountId == account select package).SingleOrDefault();

	private static void UndoAnatomyEdit(FuturemudDatabaseContext db, AnatomyChangePackage package, long account, long proto, long part, string field)
	{
		var edit = AnatomyPackageService.Edits(package).SingleOrDefault(e => e.PrototypeId == proto && e.PartId == part && e.Field == field);
		if (edit is null) throw new ArgumentException("There is no matching edit in this package.");
		AnatomyPackageService.Stage(db, package, account, proto, part, field, edit.Before);
	}

	// Only the game thread accesses this set or delivers results. Workers own an independent read context.
	private static readonly HashSet<long> AnatomyPreviews = new();

	private static void BeginAnatomyPreview(ICharacter actor, long id, long version, bool reviewer, int page)
	{
		var account = actor.Account.Id;
		if (AnatomyPreviews.Count >= 2 || AnatomyPreviews.Contains(account))
			throw new InvalidOperationException("An anatomy preview is already running for this account or both preview slots are busy.");
		actor.Gameworld.SaveManager.Flush();
		var heartbeat = actor.Gameworld.HeartbeatManager;
		Task<AnatomyPackageService.ImpactPreview> work;
		using (ExecutionContext.SuppressFlow())
		{
			work = Task.Run(() =>
			{
				using var isolated = FMDB.BeginIsolatedScope(suppressEfWrites: true);
				using var session = new FMDB();
				var db = FMDB.Context;
				using var snapshot = db.Database.BeginTransaction(IsolationLevel.RepeatableRead);
				var package = db.AnatomyChangePackages.AsNoTracking().Single(x => x.Id == id);
				if (package.Version != version || !AnatomyPackageService.Visible(package, account, reviewer))
					return new AnatomyPackageService.ImpactPreview("The selected revision changed. Request a fresh impact report.", null);
				return AnatomyPackageService.Preview(db, package, page);
			});
		}
		AnatomyPreviews.Add(account);
		void Deliver()
		{
			if (!work.IsCompleted) return;
			heartbeat.SecondHeartbeat -= Deliver;
			AnatomyPreviews.Remove(account);
			try
			{
				var result = work.GetAwaiter().GetResult();
				using var session = new FMDB();
				AnatomyPackageService.RecordImpact(FMDB.Context, id, version, result);
				actor.OutputHandler.Send($"Impact of package #{id}, version {version}, at preview time:\n{result.Summary}");
			}
			catch (Exception error)
			{
				Console.WriteLine($"Anatomy preview #{id}: {error}");
				actor.OutputHandler.Send("The impact preview could not complete. The server log contains the package ID.");
			}
		}
		heartbeat.SecondHeartbeat += Deliver;
		actor.OutputHandler.Send($"Checking saved bodies for anatomy package #{id}. The report will arrive when ready.");
	}

	private static bool RouteAnatomyDraft(ICharacter actor, string family, string action, StringStack original)
	{
		if (actor.Account?.Id is not > 0 || action is not ("set" or "clone" or "create" or "part")) return false;
		using var session = new FMDB();
		var db = FMDB.Context;
		var package = SelectedAnatomyPackage(db, actor.Account.Id);
		if (package is null) return false;
		try
		{
			AnatomyPackageService.EnsureAuthor(package, actor.Account.Id);
			var args = new StringStack(original.RemainingArgument);
			var field = args.PopSpeech().ToLowerInvariant();
			if (family == "bodyproto" && action == "part" && field == "add")
			{
				AddAnatomyDefinition(actor, db, package, EditingBodyPrototype(actor)?.EditingItem ?? throw new ArgumentException("Select a body prototype first."), "part", args);
				return true;
			}
			if (family == "bodypart" && action == "set" && field is "inside" or "internal" or "removeinside" or "removeinternal" or "primary" or "cover" or "uncover")
			{
				var part = actor.EffectsOfType<BuilderEditingEffect<IBodypart>>().FirstOrDefault()?.EditingItem ??
					throw new ArgumentException("Select the internal part or bone with bodypart edit first.");
				StageAnatomyRelation(actor, db, package, part, field, args);
			}
			else if (family == "bodypart" && action == "set" && field is "upstream" or "shape" or "desc" or "description")
			{
				var part = actor.EffectsOfType<BuilderEditingEffect<IBodypart>>().FirstOrDefault()?.EditingItem ??
					throw new ArgumentException("Use bodypart edit to select the part whose attachment will change.");
				var target = args.SafeRemainingArgument;
				var value = field switch
				{
					"upstream" => (target.EqualTo("none") ? 0 : long.TryParse(target, out var draftKey) && draftKey < 0 ? draftKey : ResolvePackagePart(part.Body, target).Id).ToString(CultureInfo.InvariantCulture),
					"shape" => (actor.Gameworld.BodypartShapes.GetByIdOrName(target) ?? throw new ArgumentException("Choose an existing bodypart shape.")).Id.ToString(CultureInfo.InvariantCulture),
					_ => target
				};
				AnatomyPackageService.Stage(db, package, actor.Account.Id, part.Body.Id, part.Id, field == "desc" ? "description" : field, value);
			}
			else if (family == "bodyproto" && action == "set")
			{
				var owner = EditingBodyPrototype(actor)?.EditingItem ?? throw new ArgumentException("Use bodyproto edit to select the target prototype.");
				if (field is "limb" or "speed" && args.PeekSpeech().EqualTo("add"))
				{
					args.PopSpeech();
					AddAnatomyDefinition(actor, db, package, owner, field, args);
					return true;
				}
				if (field == "part")
				{
					var op = args.PopSpeech().ToLowerInvariant();
					if (op is not ("remove" or "restore" or "role")) throw new ArgumentException("Use part remove, restore or role.");
					var target = args.PopSpeech();
					var part = op == "restore" && long.TryParse(target, out var id) ? actor.Gameworld.BodypartPrototypes.Get(id) : ResolvePackagePart(owner, target);
					if (part is null) throw new ArgumentException("Choose the ID of a part on that prototype's inheritance chain.");
					if (op == "role") AnatomyPackageService.Stage(db, package, actor.Account.Id, owner.Id, part.Id, "role", args.PopSpeech().ToLowerInvariant());
					else AnatomyPackageService.Stage(db, package, actor.Account.Id, owner.Id, part.Id, "exclude", op == "remove" ? "true" : "false");
				}
				else if (field is "legs" or "wings")
					AnatomyPackageService.Stage(db, package, actor.Account.Id, owner.Id, 0, field == "legs" ? "minimum-legs-to-stand" : "minimum-wings-to-fly", args.SafeRemainingArgument.Trim());
				else if (field == "wearsize")
					AnatomyPackageService.Stage(db, package, actor.Account.Id, owner.Id, 0, field, args.SafeRemainingArgument.Trim());
				else if (field == "speed" && args.PopSpeech().EqualTo("edit"))
				{
					if (!long.TryParse(args.PopSpeech(), out var speedId)) throw new ArgumentException("Choose a movement speed ID.");
					var alias = args.PopSpeech(); var rate = args.PopSpeech(); var stamina = args.PopSpeech();
					var first = args.PopSpeech(); var third = args.PopSpeech(); var last = args.SafeRemainingArgument;
					if (!double.TryParse(rate, actor, out var movement) || !double.TryParse(stamina, actor, out var cost))
						throw new ArgumentException("Enter numeric movement and stamina rates.");
					var prefix = $"speed:{speedId}:";
					AnatomyPackageService.Stage(db, package, actor.Account.Id, owner.Id, [
						(0, prefix + "alias", alias), (0, prefix + "multiplier", movement.ToString("R", CultureInfo.InvariantCulture)),
						(0, prefix + "stamina-multiplier", cost.ToString("R", CultureInfo.InvariantCulture)),
						(0, prefix + "first-person-verb", first), (0, prefix + "third-person-verb", third), (0, prefix + "present-participle", last)]);
				}
				else if (field == "position")
				{
					var op = args.PopSpeech().ToLowerInvariant();
					var position = MudSharp.Body.Position.PositionState.GetState(args.SafeRemainingArgument);
					if (op is not ("add" or "remove") || position is null) throw new ArgumentException("Use position add or remove with a valid position.");
					AnatomyPackageService.Stage(db, package, actor.Account.Id, owner.Id, 0, $"position:{position.Id}", op == "add" ? "true" : "false");
				}
				else throw new ArgumentException("Use bodypackage set for this field. No live edit was made.");
			}
			else throw new ArgumentException("This command has no draft form. Use bodypackage set for a supported operation or close the package to resume ordinary editing.");
			actor.OutputHandler.Send($"Saved to private anatomy draft #{package.Id}. Use bodypackage diff to inspect it.");
		}
		catch (DbUpdateConcurrencyException) { actor.OutputHandler.Send("The draft changed. Inspect its current contents before retrying."); }
		catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException) { actor.OutputHandler.Send(ex.Message.ColourError()); }
		return true;
	}

	private static IBodypart ResolvePackagePart(IBodyPrototype owner, string target)
	{
		var matches = owner.AllBodypartsBonesAndOrgans.Where(x => x.Id.ToString(CultureInfo.InvariantCulture) == target || x.Name.EqualTo(target)).Take(2).ToList();
		return matches.Count == 1 ? matches[0] : throw new ArgumentException($"Choose an unambiguous part ID from bodyproto show {owner.Id}.");
	}
}
