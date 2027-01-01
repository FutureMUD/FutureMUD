
namespace MudSharp.Body.Needs;

public static class NeedsExtensions
{
    public static double GeneralBonusLevel(this NeedsResult result) => result.GeneralBonusLevel(Futuremud.Games.First());

    public static double GeneralBonusLevel(this NeedsResult result, IFuturemud gameworld)
    {
        // Older worlds use both positive penalty magnitudes and signed negative penalties.
        // Normalise each term independently so neither convention can make a check easier.
        double Penalty(string setting) => -Math.Abs(gameworld.GetStaticDouble(setting));

        double bonus = 0.0;
        switch (result & NeedsResult.HungerOnly)
        {
            case NeedsResult.Starving:
                bonus += Penalty("GeneralBonusLevelStarving");
                break;
            case NeedsResult.Hungry:
                bonus += Penalty("GeneralBonusLevelHungry");
                break;
            case NeedsResult.Peckish:
                bonus += Penalty("GeneralBonusLevelPeckish");
                break;
        }

        switch (result & NeedsResult.ThirstOnly)
        {
            case NeedsResult.Parched:
                bonus += Penalty("GeneralBonusLevelParched");
                break;
            case NeedsResult.Thirsty:
                bonus += Penalty("GeneralBonusLevelThirsty");
                break;
        }

        switch (result & NeedsResult.DrunkOnly)
        {
            case NeedsResult.Drunk:
                bonus += Penalty("GeneralBonusLevelDrunk");
                break;
            case NeedsResult.VeryDrunk:
                bonus += Penalty("GeneralBonusLevelVeryDrunk");
                break;
            case NeedsResult.BlackoutDrunk:
                bonus += Penalty("GeneralBonusLevelBlackoutDrunk");
                break;
            case NeedsResult.Paralytic:
                bonus += Penalty("GeneralBonusLevelParalytic");
                break;
        }

        return bonus;
    }
}