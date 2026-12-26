#nullable enable

using MudSharp.Character;

namespace MudSharp.Framework;

public partial class Futuremud
{
	public ICharacterArchiveService CharacterArchives { get; } = new CharacterArchiveService();

	/// <summary>Final release after durable compaction; ordinary Destroy intentionally caches actors.</summary>
	public void ForgetArchivedCharacter(ICharacter character)
	{
		if (character is not Character.Character { IsArchived: true })
		{
			throw new InvalidOperationException("Only a durably archived runtime character can be forgotten.");
		}
		if (character.Location is { } site) Influences?.Leave(character, site);
		MudSharp.Form.Material.EnvironmentalExposureService.ForgetExisting(this, character);
		MudSharp.Economy.Employment.EmploymentHiringPass.ForgetDormant(character);
		MudSharp.NPC.NpcAbsences.For(this).Forget(character);
		_actors.RemoveAll(x => x.Id == character.Id);
		_characters.RemoveAll(x => x.Id == character.Id);
		_NPCs.RemoveAll(x => x.Id == character.Id);
		_cachedActors.RemoveAll(x => x.Id == character.Id);
		PossessionEffectIndex.For(this).UnregisterOwner(character);
		DestroyListeners(character);
	}
}
