#nullable enable

using System.Globalization;
using System.Text.Json;
using MudSharp.Body;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Body.Position;
using MudSharp.Database;
using MudSharp.Models;
using CultureInfo = System.Globalization.CultureInfo;

namespace MudSharp.Commands.Modules;

internal partial class BuilderModule
{
	private static void StageAnatomyRelation(ICharacter actor, FuturemudDatabaseContext db, AnatomyChangePackage package,
		IBodypart part, string operation, StringStack args)
	{
		var target = ResolvePackagePart(part.Body, args.PopSpeech());
		string Chance()
		{
			if (!args.PopSpeech().TryParsePercentage(actor.Account.Culture, out double chance) || !double.IsFinite(chance) || chance <= 0 || chance > 1)
				throw new ArgumentException("Choose a percentage greater than zero and at most 100%.");
			return (chance * 100.0).ToString("R", CultureInfo.InvariantCulture);
		}
		if (operation is "cover" or "uncover")
		{
			AnatomyPackageService.Stage(db, package, actor.Account.Id, part.Body.Id, part.Id, $"bone-protection:{target.Id}", operation == "cover" ? Chance() : "");
			return;
		}
		var field = $"internal-location:{part.Id}";
		var draft = AnatomyPackageService.Edits(package).Where(e => e.PrototypeId == part.Body.Id && e.Field == field).ToDictionary(e => e.PartId, e => e.After);
		string Value(long host) => draft.TryGetValue(host, out var staged) ? staged : AnatomyPackageFields.Read(db, part.Body.Id, host, field);
		if (operation is "removeinside" or "removeinternal")
		{
			AnatomyPackageService.Stage(db, package, actor.Account.Id, part.Body.Id, target.Id, field, "");
			return;
		}
		var current = Value(target.Id);
		if (operation == "primary")
		{
			if (current.Length == 0) throw new ArgumentException("Place this internal part inside the host before choosing it as primary.");
			var hosts = db.BodypartInternalInfos.Where(x => x.InternalPartId == part.Id && x.IsPrimaryOrganLocation)
				.Select(x => x.BodypartProtoId).ToList().Concat(draft.Keys).Append(target.Id).Distinct();
			var updates = new List<(long, string, string)>();
			foreach (var host in hosts)
			{
				string value = Value(host);
				if (value.Length == 0) continue;
				var bits = value.Split('|');
				if (bits.Length != 3) throw new ArgumentException("Correct the drafted internal location before setting its primary.");
				bits[1] = host == target.Id ? "true" : "false";
				updates.Add((host, field, string.Join("|", bits)));
			}
			AnatomyPackageService.Stage(db, package, actor.Account.Id, part.Body.Id, updates);
			return;
		}
		var primary = current.Length > 0 && current.Split('|').ElementAtOrDefault(1) == "true";
		var chance = Chance();
		AnatomyPackageService.Stage(db, package, actor.Account.Id, part.Body.Id, target.Id, field,
			$"{chance}|{(primary ? "true" : "false")}|{args.SafeRemainingArgument}");
	}

	private static void AddAnatomyDefinition(ICharacter actor, FuturemudDatabaseContext db, AnatomyChangePackage package,
		IBodyPrototype owner, string kind, StringStack args, long? replace = null)
	{
		AnatomyPackageService.EnsureAuthor(package, actor.Account.Id);
		var edits = AnatomyPackageService.Edits(package);
		// Undoing a definition must not allow a later part to inherit a dangling draft reference.
		var local = replace ?? checked(-package.Version - 1);
		if (replace.HasValue && !edits.Any(e => e.PrototypeId == owner.Id && e.PartId == local && e.Field == "create-" + kind))
			throw new ArgumentException("Choose an existing negative definition ID of the specified kind in this package.");
		long Part(string value) => long.TryParse(value, out var id) ? id : ResolvePackagePart(owner, value).Id;
		long[] Parts(string text) => text.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Part).ToArray();
		double Number(string value) => double.TryParse(value, NumberStyles.Float, actor, out var n) && double.IsFinite(n) ? n : throw new ArgumentException("Enter a finite number.");
		string json;
		switch (kind)
		{
			case "part":
				var template = actor.Gameworld.BodypartPrototypes.GetByIdOrName(args.PopSpeech()) ?? throw new ArgumentException("Choose an existing template part.");
				var partName = args.PopSpeech();
				long parent = 0;
				if (!args.IsFinished)
				{
					if (!args.PopSpeech().EqualToAny("upstream", "host")) throw new ArgumentException("Use upstream <part> for an external attachment or host <part> for an organ or bone.");
					parent = Part(args.PopSpeech());
				}
				json = JsonSerializer.Serialize(new AnatomyNewDefinitions.NewPart(template.Id, partName, parent));
				break;
			case "speed":
				var position = PositionState.GetState(args.PopSpeech()) ?? throw new ArgumentException("Choose a valid movement position.");
				var alias = args.PopSpeech();
				var rate = Number(args.PopSpeech()); var stamina = Number(args.PopSpeech());
				var first = args.PopSpeech(); var third = args.PopSpeech(); var participle = args.PopSpeech();
				json = JsonSerializer.Serialize(new AnatomyNewDefinitions.NewSpeed(alias, position.Id, rate, stamina, first, third, participle));
				break;
			case "limb":
				var name = args.PopSpeech();
				if (!args.PopSpeech().EqualTo("type") || !Enum.TryParse<LimbType>(args.PopSpeech(), true, out var type) || !args.PopSpeech().EqualTo("root"))
					throw new ArgumentException("Use <name> type <limb-type> root <part> parts <id,id,...>.");
				var root = Part(args.PopSpeech());
				if (!args.PopSpeech().EqualTo("parts")) throw new ArgumentException("List the limb's member IDs after parts.");
				var members = Parts(args.PopSpeech());
				long[] spine = []; double damage = 1.0, pain = 1.0;
				while (!args.IsFinished)
				{
					switch (args.PopSpeech().ToLowerInvariant())
					{
						case "spine": spine = Parts(args.PopSpeech()); break;
						case "damage": damage = Number(args.PopSpeech()); break;
						case "pain": pain = Number(args.PopSpeech()); break;
						default: throw new ArgumentException("Use spine, damage or pain as optional limb settings.");
					}
				}
				json = JsonSerializer.Serialize(new AnatomyNewDefinitions.NewLimb(name, type, root, members, spine, damage, pain));
				break;
			default: throw new ArgumentException("Choose part, limb or speed.");
		}
		if (!args.IsFinished) throw new ArgumentException("Unexpected extra arguments. Quote multiword names or verbs.");
		AnatomyPackageService.Stage(db, package, actor.Account.Id, owner.Id, local, "create-" + kind, json);
		actor.OutputHandler.Send($"Draft {kind} {local} belongs to package #{package.Id}. Use that negative ID for other new definitions in this package.");
	}
}
