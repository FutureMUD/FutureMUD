using MudSharp.Body;
using MudSharp.Database;
using MudSharp.GameItems;
using MudSharp.RPG.Checks;
using MudSharp.NPC.AI;

namespace MudSharp.Combat;

public class CombatMessageManager : ICombatMessageManager
{
    private readonly List<ICombatMessage> _combatMessages = new();

    public CombatMessageManager(IFuturemud gameworld)
    {
        LoadCombatMessages(gameworld);
    }

    public IEnumerable<ICombatMessage> CombatMessages => _combatMessages;

    public void AddCombatMessage(ICombatMessage message)
    {
        _combatMessages.Add(message);
    }

    public void RemoveCombatMessage(ICombatMessage message)
    {
        _combatMessages.Remove(message);
    }

    public ICombatMessage GetCombatMessageFor(ICharacter character, IPerceiver target, IGameItem weapon,
        IWeaponAttack attack, BuiltInCombatMoveType type, Outcome outcome, IBodypart bodypart)
    {
		return SelectMessage(x => x.Applies(character, target, weapon, attack, type, outcome, bodypart));
    }

    public ICombatMessage GetCombatMessageFor(ICharacter character, IPerceiver target, IAuxiliaryCombatAction action,
        Outcome outcome)
    {
		return SelectMessage(x => x.Applies(character, target, action, outcome));
    }

	private ICombatMessage SelectMessage(Func<ICombatMessage, bool> applies)
	{
		var candidates = new List<ICombatMessage>();
		foreach (var message in _combatMessages.ToArray())
		{
			if (!CommandExecutionScope.TryContinue()) return null;
			var permitted = applies(message);
			if (!CommandExecutionScope.TryContinue()) return null;
			if (permitted && _combatMessages.Contains(message)) candidates.Add(message);
		}
		return candidates.OrderByDescending(x => x.Priority)
			.FirstOrDefault(x => Constants.Random.NextDouble() <= x.Chance);
	}

    public string GetMessageFor(ICharacter character, IPerceiver target, IGameItem weapon, IWeaponAttack attack,
        BuiltInCombatMoveType type, Outcome outcome, IBodypart bodypart)
    {
        return GetCombatMessageFor(character, target, weapon, attack, type, outcome, bodypart)?.Message ??
               FallbackMessage(type, false) ?? "Error - missing combat message";
    }

    public string GetFailMessageFor(ICharacter character, IPerceiver target, IGameItem weapon, IWeaponAttack attack,
        BuiltInCombatMoveType type, Outcome outcome, IBodypart bodypart)
    {
        return GetCombatMessageFor(character, target, weapon, attack, type, outcome, bodypart)?.FailMessage ??
               FallbackMessage(type, true) ?? "Error - missing combat message";
    }

	internal static string FallbackMessage(BuiltInCombatMoveType type, bool failed) => type switch
	{
		BuiltInCombatMoveType.BackstabAttack => "@ attempt|attempts to backstab $1 with $2",
		BuiltInCombatMoveType.BackstabAttackUnarmed => "@ attempt|attempts to backstab $1 with &0's {0}",
		BuiltInCombatMoveType.MoveToMelee when failed => "@ attempt|attempts to advance into melee range with $1, but fall|falls short",
		BuiltInCombatMoveType.ChargeToMelee when failed => "@ attempt|attempts to charge into melee range with $1, but fall|falls short",
		BuiltInCombatMoveType.StartClinch => "@ try|tries to clinch with $1",
		BuiltInCombatMoveType.BreakClinch => "@ try|tries to break free of the clinch with $1",
		BuiltInCombatMoveType.ResistClinch => failed ? ", and $1 $1|are|is unable to stop the clinch" : ", but $1 $1|slip|slips out of reach",
		BuiltInCombatMoveType.ResistBreakClinch => failed ? ", and $1 cannot hold on" : ", but $1 $1|keep|keeps $0 in the clinch",
		BuiltInCombatMoveType.Breakout => "@ try|tries to break free of the grapple.",
		_ => null
	};

    public string GetMessageFor(ICharacter character, IPerceiver target, IAuxiliaryCombatAction action, Outcome outcome)
    {
        return GetCombatMessageFor(character, target, action, outcome)?.Message ?? "Error - missing combat message";
    }

    public string GetFailMessageFor(ICharacter character, IPerceiver target, IAuxiliaryCombatAction action,
        Outcome outcome)
    {
        return GetCombatMessageFor(character, target, action, outcome)?.FailMessage ?? "Error - missing combat message";
    }

    private void LoadCombatMessages(IFuturemud gameworld)
    {
        using (new FMDB())
        {
            List<Models.CombatMessage> messages = FMDB.Context.CombatMessages.ToList();
            foreach (Models.CombatMessage message in messages)
            {
                _combatMessages.Add(new CombatMessage(message, gameworld));
            }
        }

        // Building Sanity Check
        List<Tuple<BuiltInCombatMoveType, Outcome>> missingMessages = new();
        List<Outcome> outcomeValues =
            Enum.GetValues(typeof(Outcome))
                .Cast<Outcome>()
                .Where(x => x != Outcome.None && x != Outcome.NotTested)
                .ToList();
        foreach (BuiltInCombatMoveType typeValue in Enum.GetValues(typeof(BuiltInCombatMoveType)).Cast<BuiltInCombatMoveType>())
        {
			if (FallbackMessage(typeValue, false) is not null) continue;
            if (_combatMessages.Any(x =>
                    x.Type == typeValue && (!x.Outcome.HasValue || x.Outcome == Outcome.None) &&
                    x.WeaponAttackProg?.ExecuteBool(null, null, null, 0, "") != false))
            {
                continue;
            }

            if (gameworld.WeaponAttacks.Where(x => x.MoveType == typeValue).All(x =>
                    outcomeValues.All(y => GetCombatMessageFor(null, null, null, x, typeValue, y, null) != null)))
            {
                continue;
            }

            missingMessages.AddRange(from outcomeValue in outcomeValues
                                     where
                                         !_combatMessages.Any(
                                             x =>
                                                 x.Type == typeValue &&
                                                 (!x.Outcome.HasValue || x.Outcome == outcomeValue ||
                                                  x.Outcome == Outcome.None) &&
                                                 x.WeaponAttackProg?.ExecuteBool(null, null, null, 0, "") != false)
                                     select Tuple.Create(typeValue, outcomeValue));
        }

        if (missingMessages.Any())
        {
            ConsoleUtilities.WriteLine("#9Critical Error - the following combat messages are missing a default value:#0");
            foreach (Tuple<BuiltInCombatMoveType, Outcome> message in missingMessages)
            {
                ConsoleUtilities.WriteLine($"\t#2{message.Item1.Describe()}#0 (#6{message.Item1}#0) - {message.Item2.Describe()}");
            }
        }
    }
}
