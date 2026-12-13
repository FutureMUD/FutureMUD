#nullable enable

using MudSharp.Body.Implementations;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Body.PartProtos;

public abstract partial class BodypartPrototype
{
	protected enum InternalLocationEdit { Inside, Primary, Remove }

	protected bool EditInternalLocation<T>(ICharacter builder, StringStack command, InternalLocationEdit edit,
		T internalPart, Func<IBodypart, Dictionary<T, BodypartInternalInfo>> locations) where T : IBodypart
	{
		if (command.IsFinished)
		{
			builder.OutputHandler.Send("Which bodypart contains this internal part?");
			return false;
		}

		var name = command.PopSpeech();
		var host = Body.AllBodyparts.FirstOrDefault(x => x.Name.EqualTo(name) &&
			(x is IExternalBodypart || (edit == InternalLocationEdit.Remove && locations(x).ContainsKey(internalPart))));
		if (host is null)
		{
			builder.OutputHandler.Send("There is no such containing bodypart.");
			return false;
		}

		if (host.Body != Body && edit != InternalLocationEdit.Remove)
		{
			builder.OutputHandler.Send("Choose a containing bodypart owned by this prototype. A link on an inherited host would also change its owner's anatomy.");
			return false;
		}
		// The old editor could leave a link across owners. Removing it affects both trees.
		if (host.Body != Body && host.Body is BodyPrototype owner &&
		    owner.HasInstantiatedBodiesInAffectedTree(out var blocker))
		{
			builder.OutputHandler.Send(blocker.ColourError());
			return false;
		}

		var hostLinks = locations(host);
		bool exists = hostLinks.TryGetValue(internalPart, out var previous);
		if (!exists && edit != InternalLocationEdit.Inside)
		{
			builder.OutputHandler.Send($"{host.FullDescription().ColourName()} does not contain {FullDescription().ColourName()}.");
			return false;
		}

		if (edit == InternalLocationEdit.Primary)
		{
			return SetPrimaryLocation(builder, host, internalPart, locations);
		}

		double chance = 0.0;
		string? group = null;
		if (edit == InternalLocationEdit.Inside)
		{
			if (!command.PopSpeech().TryParsePercentage(builder.Account.Culture, out chance) ||
			    !double.IsFinite(chance) || chance <= 0.0)
			{
				builder.OutputHandler.Send("Supply a positive percentage hit chance, optionally followed by a proximity group.");
				return false;
			}
			if (!command.IsFinished) group = command.PopSpeech();
		}

		Gameworld.SaveManager.Flush();
		using (new FMDB())
		{
			var row = FMDB.Context.BodypartInternalInfos
				.SingleOrDefault(x => x.InternalPartId == Id && x.BodypartProtoId == host.Id);
			if (exists != (row is not null))
			{
				builder.OutputHandler.Send("The saved location differs from the loaded anatomy. Review the stored links before editing.");
				return false;
			}
			if (edit == InternalLocationEdit.Remove)
			{
				FMDB.Context.BodypartInternalInfos.Remove(row!);
			}
			else
			{
				if (row is null)
				{
					row = new BodypartInternalInfos { InternalPartId = Id, BodypartProtoId = host.Id };
					FMDB.Context.BodypartInternalInfos.Add(row);
				}
				row.HitChance = chance * 100.0;
				row.ProximityGroup = group;
			}
			FMDB.Context.SaveChanges();
		}

		if (edit == InternalLocationEdit.Remove)
		{
			hostLinks.Remove(internalPart);
			builder.OutputHandler.Send($"You remove {FullDescription().ColourName()} from {host.FullDescription().ColourName()}.");
			return true;
		}

		hostLinks[internalPart] = new BodypartInternalInfo(chance * 100.0, previous?.IsPrimaryInternalLocation == true, group);
		builder.OutputHandler.Send($"{FullDescription().ColourName()} is inside {host.FullDescription().ColourName()} with hit chance {chance.ToString("P3", builder).ColourValue()} and proximity group {group?.ColourValue() ?? "None"}.");
		return true;
	}

	private bool SetPrimaryLocation<T>(ICharacter builder, IBodypart target, T internalPart,
		Func<IBodypart, Dictionary<T, BodypartInternalInfo>> locations) where T : IBodypart
	{
		Gameworld.SaveManager.Flush();
		var hosts = Body.AllBodyparts.Where(x => locations(x).ContainsKey(internalPart)).ToDictionary(x => x.Id);
		using (new FMDB())
		{
			var rows = FMDB.Context.BodypartInternalInfos.Where(x => x.InternalPartId == Id).ToList();
			if (hosts.Values.Any(x => x.Body != Body) || rows.Count != hosts.Count ||
			    rows.Any(x => !hosts.ContainsKey(x.BodypartProtoId)))
			{
				builder.OutputHandler.Send("This part has inconsistent or cross-prototype locations. Review its links before changing the primary location.");
				return false;
			}
			foreach (var row in rows)
			{
				row.IsPrimaryOrganLocation = row.BodypartProtoId == target.Id;
			}
			FMDB.Context.SaveChanges();
		}
		foreach (var host in hosts.Values)
		{
			var links = locations(host);
			var info = links[internalPart];
			links[internalPart] = new BodypartInternalInfo(info.HitChance, host == target, info.ProximityGroup);
		}
		builder.OutputHandler.Send($"{target.FullDescription().ColourName()} is now the primary location for {FullDescription().ColourName()}.");
		return true;
	}
}
