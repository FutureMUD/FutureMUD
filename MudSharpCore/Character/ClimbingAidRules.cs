#nullable enable

using System.Collections.Generic;
using System.Linq;
using MudSharp.Climate;
using MudSharp.Movement;
using MudSharp.RPG.Checks;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.Character;

public static class ClimbingAidRules
{
	public static double Bonus(IEnumerable<IGameItem> held, IEnumerable<IGameItem> worn) => held
		.Select(x => x.GetItemType<IClimbingAid>()).Where(x => x is { WorksHeld: true })
		.Concat(worn.Select(x => x.GetItemType<IClimbingAid>()).Where(x => x is { WorksWorn: true }))
		.Select(x => x!.CheckBonus).DefaultIfEmpty(0.0).Max();

	internal static (bool Progress, bool Fall) Resolve(ICharacter actor, Difficulty difficulty)
	{
		var weather = actor.Location.CurrentWeather(actor);
		var bonus = Bonus(actor.Body.HeldItems, actor.Body.WornItems) + PartyTravel.Support(actor).Climb;
		var results = actor.Gameworld.GetCheck(CheckType.ClimbCheck).CheckAgainstAllDifficulties(actor, difficulty, null,
			externalBonus: (weather?.Precipitation.PrecipitationClimbingBonus() ?? 0.0) +
			               (weather?.Wind.WindClimbingBonus() ?? 0.0),
			customParameters: [(CheckEvaluationContext.FlatBonusParameterName, bonus)]);
		var result = results[difficulty].Outcome;
		var fall = result == Outcome.MajorFail && difficulty > Difficulty.VeryEasy &&
		           (difficulty == Difficulty.Impossible || results[difficulty.StageDown(3)].Outcome == Outcome.MajorFail);
		return (result.IsPass(), fall);
	}
}
