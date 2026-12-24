#nullable enable

namespace MudSharp.Combat;

public sealed class TakedownAttack : WeaponAttack, ITakedownAttack
{
	private const string Standing = "Standing";

	public TakedownAttack(Models.WeaponAttack attack, IFuturemud gameworld) : base(attack, gameworld)
	{
	}

	public TakedownAttack(IFuturemud gameworld) : base(gameworld, BuiltInCombatMoveType.TakedownMove)
	{
	}

	public bool StandingFinish { get; private set; }

	protected override void LoadFromDatabase(Models.WeaponAttack attack)
	{
		base.LoadFromDatabase(attack);
		StandingFinish = string.Equals(attack.AdditionalInfo, Standing, StringComparison.OrdinalIgnoreCase);
	}

	protected override void SaveAttackSpecificData(Models.WeaponAttack attack)
	{
		attack.AdditionalInfo = StandingFinish ? Standing : string.Empty;
	}

	protected override void AddAttackSpecificCloneData(Models.WeaponAttack attack)
	{
		SaveAttackSpecificData(attack);
	}

	public override string SpecialListText => StandingFinish ? "Standing finish on success" : "Follow target down";

	protected override string ShowBuilderInternal(ICharacter actor)
	{
		return $"Takedown finish: {SpecialListText.ColourValue()}";
	}

	public override string HelpText => $@"{base.HelpText}
	#3standing#0 - toggles whether the attacker keeps their footing on a successful takedown";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (!command.Peek().EqualTo("standing"))
		{
			return base.BuildingCommand(actor, command);
		}

		command.PopSpeech();
		StandingFinish = !StandingFinish;
		Changed = true;
		actor.OutputHandler.Send(StandingFinish
			? "The attacker now keeps their footing on a successful takedown."
			: "The attacker now follows the target to the ground on every takedown.");
		return true;
	}
}
