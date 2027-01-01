#nullable enable

using MudSharp.Construction;
using MudSharp.NPC;

namespace MudSharp.Work.Agriculture;

public partial class AgricultureField
{
	private bool _changingResidents;
	private bool IsEnclosure => AgriculturePlot.For(Profile)?.HerdId is not null;

	internal static HashSet<long> EnclosedCharacters(IEnumerable<IAgricultureField> fields)
	{
		var ids = new HashSet<long>();
		foreach (var field in fields.OfType<AgricultureField>())
		{
			foreach (var herd in field._herds)
			{
				// An empty record left by a pasture has no residents to validate on conversion.
				if (herd.HeadCount == 0 && herd.Residents.Count == 0) continue;
				if (field.IsEnclosure && (herd.HeadCount != herd.Residents.Count ||
				    AgriculturePlot.For(field.Profile)?.StockRestriction(herd.Definition, 0, herd.HeadCount) is not null))
					throw new System.IO.InvalidDataException($"Invalid livestock in enclosure #{field.Id}.");
				foreach (var id in herd.Residents)
				{
					if (!ids.Add(id)) throw new System.IO.InvalidDataException($"Animal #{id} is in more than one herd.");
				}
			}
		}

		return ids;
	}

	private bool CanHouse(INPC animal, ICharacter keeper, out string reason)
	{
		if (!animal.IsPrimaryInstance || animal.Id <= 0 || animal.State.HasFlag(CharacterState.Dead) ||
		    animal.State.HasFlag(CharacterState.Stasis) || keeper.Location != Room ||
		    animal.RoomLayer != keeper.RoomLayer || !Gameworld.NPCs.Has(animal) ||
		    animal.BodyguardingCharacterID is not null || animal.GroupAI is not null ||
		    animal.Combat is not null || animal.Movement is not null || animal.AffectedBy<IPossessedBodyEffect>() ||
		    animal.ActiveJobs.Any(x => !x.IsJobComplete) || Gameworld.SpellOwnedNpcs?.HasLimitedLifetime(animal) == true ||
		    EnclosedCharacters(Gameworld.AgricultureFields).Contains(animal.Id))
		{
			reason = "That animal must be present, at rest and free of other duties before it can enter a pen.";
			return false;
		}

		reason = string.Empty;
		return true;
	}

	private bool DrawResidents(AgricultureFieldHerd herd, int count, ICharacter actor, out string result)
	{
		if (_changingResidents || actor?.Location != Room || !IsEnclosure || herd.Residents.Count != herd.HeadCount)
		{
			result = "You cannot draw those animals here.";
			return false;
		}

		var animals = new List<INPC>();
		foreach (var id in herd.Residents.Take(count))
		{
			if (Gameworld.Actors.Has(id) || Gameworld.TryGetCharacter(id, true) is not INPC animal ||
			    !animal.IsPrimaryInstance || animal.Template?.Id != herd.Definition.NpcTemplate?.Id ||
			    animal.State.HasFlag(CharacterState.Dead))
			{
				result = "An animal in this pen could not be accounted for. Please ask staff for help.";
				return false;
			}

			animals.Add(animal);
		}

		_changingResidents = true;
		var drawn = 0;
		try
		{
			foreach (var animal in animals)
			{
				// Keep the original identity in custody until native login has actually placed it.
				try
				{
					animal.RoomLayer = actor.RoomLayer;
					Gameworld.Add(animal, true);
					Room.Login(animal);
					if (animal.Location != Room || !Room.Characters.Any(x => ReferenceEquals(x, animal)) ||
					    !Gameworld.NPCs.Has(animal) || !Gameworld.Actors.Has(animal))
						throw new InvalidOperationException("The animal could not enter the room.");
					animal.SetAlly(actor);
				}
				catch (Exception error)
				{
					// If login was refused or interrupted, return this individual to storage.
					try
					{
						if (Gameworld.Actors.Has(animal) || Gameworld.NPCs.Has(animal)) animal.Quit(silent: true);
					}
					catch (Exception cleanup)
					{
						Gameworld.SystemMessage($"Review animal #{animal.Id} after a failed enclosure return ({cleanup.GetType().Name}).", true);
					}

					Gameworld.SystemMessage($"Review enclosure #{Id}, animal #{animal.Id} ({error.GetType().Name}).", true);
					result = $"You brought out {drawn.ToStringN0(actor)} of {count.ToStringN0(actor)} animals. The rest could not be released. Please ask staff for help.";
					return false;
				}

				herd.Residents.Remove(animal.Id);
				herd.HeadCount--;
				if (herd.HeadCount == 0) _herds.Remove(herd);
				Changed = true;
				drawn++;
			}
		}
		finally
		{
			_changingResidents = false;
		}

		result = $"You bring {count.ToStringN0(actor)} head of {herd.Name} out of the enclosure.";
		return true;
	}
}
