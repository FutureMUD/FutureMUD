#nullable enable

using DatabaseSeeder.Seeders;
using MudSharp.Database;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DatabaseSeeder;

internal sealed record SeederQuestionEnhancement(
    string? SharedAnswerKey = null,
    Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, string?>? DefaultAnswerResolver = null,
    Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, ConsoleQuestionDisplay>? DisplayResolver = null,
    bool AutoReuseLastAnswer = false,
    bool? PersistAnswer = null);

public static class SeederQuestionRegistry
{
    private static readonly IReadOnlyDictionary<string, SeederQuestionEnhancement> Enhancements =
        new Dictionary<string, SeederQuestionEnhancement>(StringComparer.OrdinalIgnoreCase)
        {
			[BuildKey(nameof(LawSeeder), "existing")] = new(
				DefaultAnswerResolver: (_, _) => "preview", PersistAnswer: false),
			[BuildKey(nameof(LawSeeder), "capitaloffences")] = new(
				DefaultAnswerResolver: (_, _) => "none", PersistAnswer: false),
			[BuildKey(nameof(LawSeeder), "lethalforce")] = new(
				DefaultAnswerResolver: (_, _) => "none", PersistAnswer: false),
			[BuildKey(nameof(LawSeeder), "attemptedmurder")] = new(
				DefaultAnswerResolver: (_, _) => "yes"),
			[BuildKey(nameof(WeatherSeeder), "weathercelestial")] = new(
                DefaultAnswerResolver: (context, _) => SeederWeatherTiming.Eligible(context).FirstOrDefault()?.CelestialId.ToString(),
                DisplayResolver: SeederWeatherTiming.Display
            ),
            [BuildKey(nameof(SkillPackageSeeder), "skillpreset")] = new(
				DefaultAnswerResolver: (context, _) => SkillPackageSeeder.RecordedPreset(context)
			),
			[BuildKey(nameof(ChargenSeeder), "class")] = new(SharedAnswerKey: "use-classes"),
            [BuildKey(nameof(CombatSeeder), "messagestyle")] = new(
                SharedAnswerKey: "combat-message-style",
                DefaultAnswerResolver: (context, _) => CombatSeederMessageStyleHelper.GetRecordedChoice(context),
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(CombatSeeder), "random")] = new(
                SharedAnswerKey: "damage-randomness",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(AnimalSeeder), "messagestyle")] = new(
                SharedAnswerKey: "combat-message-style",
                DefaultAnswerResolver: (context, _) => CombatSeederMessageStyleHelper.GetRecordedChoice(context),
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(AnimalSeeder), "random")] = new(
                SharedAnswerKey: "damage-randomness",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(AnimalSeeder), "model")] = new(
                SharedAnswerKey: "nonhuman-health-model",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(MythicalAnimalSeeder), "messagestyle")] = new(
                SharedAnswerKey: "combat-message-style",
                DefaultAnswerResolver: (context, _) => CombatSeederMessageStyleHelper.GetRecordedChoice(context),
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(MythicalAnimalSeeder), "random")] = new(
                SharedAnswerKey: "damage-randomness",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(MythicalAnimalSeeder), "model")] = new(
                SharedAnswerKey: "nonhuman-health-model",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(SupernaturalSeeder), "messagestyle")] = new(
                SharedAnswerKey: "combat-message-style",
                DefaultAnswerResolver: (context, _) => CombatSeederMessageStyleHelper.GetRecordedChoice(context),
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(SupernaturalSeeder), "random")] = new(
                SharedAnswerKey: "damage-randomness",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(SupernaturalSeeder), "model")] = new(
                SharedAnswerKey: "nonhuman-health-model",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(HumanSeeder), "balance")] = new(
                SharedAnswerKey: CombatBalanceProfileHelper.SharedAnswerKey,
                DefaultAnswerResolver: (context, _) => CombatBalanceProfileHelper.GetRecordedChoice(context),
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(HumanSeeder), "model")] = new(
                SharedAnswerKey: "human-health-model",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(CoreDataSeeder), "password")] = new(
                PersistAnswer: false
            ),
            [BuildKey(nameof(EconomySeeder), "era")] = new(
                SharedAnswerKey: "economy-era",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(EconomySeeder), "shopper-scale")] = new(
                SharedAnswerKey: "economy-shopper-scale",
                AutoReuseLastAnswer: true
            ),
            [BuildKey(nameof(TimeSeeder), "clocks")] = new(
                DefaultAnswerResolver: (_, _) => "default"
            ),
            [BuildKey(nameof(TimeSeeder), "startyear")] = new(
                DefaultAnswerResolver: (_, answers) => answers.TryGetValue("mode", out var mode) && mode.Equals("armageddon", StringComparison.OrdinalIgnoreCase) ? "1" : null
            ),
            [BuildKey(nameof(CelestialSeeder), "packages")] = new(
                DefaultAnswerResolver: CelestialSeeder.ResolvePackagesDefault,
                DisplayResolver: CelestialSeeder.ResolvePackagesDisplay
            ),
            [BuildKey(nameof(CelestialSeeder), "authoredcalendar")] = new(
                DefaultAnswerResolver: CelestialSeeder.ResolveSunCalendarDefault
            ),
            [BuildKey(nameof(CelestialSeeder), "suncalendar")] = new(
                DefaultAnswerResolver: CelestialSeeder.ResolveSunCalendarDefault,
                DisplayResolver: CelestialSeeder.ResolveSunCalendarDisplay
            ),
            [BuildKey(nameof(CelestialSeeder), "mooncalendar")] = new(
                DefaultAnswerResolver: CelestialSeeder.ResolveMoonCalendarDefault,
                DisplayResolver: CelestialSeeder.ResolveMoonCalendarDisplay
            ),
            [BuildKey(nameof(CelestialSeeder), "gasgiantcalendar")] = new(
                DefaultAnswerResolver: CelestialSeeder.ResolveGasGiantCalendarDefault,
                DisplayResolver: CelestialSeeder.ResolveGasGiantCalendarDisplay
            ),
            [BuildKey(nameof(CelestialSeeder), "sunepoch")] = new(
                DefaultAnswerResolver: CelestialSeeder.ResolveSunEpochDefault,
                DisplayResolver: CelestialSeeder.ResolveSunEpochDisplay
            ),
            [BuildKey(nameof(CelestialSeeder), "moonepoch")] = new(
                DefaultAnswerResolver: CelestialSeeder.ResolveMoonEpochDefault,
                DisplayResolver: CelestialSeeder.ResolveMoonEpochDisplay
            ),
            [BuildKey(nameof(CelestialSeeder), "gasgiantsunepoch")] = new(
                DefaultAnswerResolver: CelestialSeeder.ResolveGasGiantSunEpochDefault,
                DisplayResolver: CelestialSeeder.ResolveGasGiantSunEpochDisplay
            ),
            [BuildKey(nameof(CelestialSeeder), "gasgiantmoonepoch")] = new(
                DefaultAnswerResolver: CelestialSeeder.ResolveGasGiantMoonEpochDefault,
                DisplayResolver: CelestialSeeder.ResolveGasGiantMoonEpochDisplay
            )
        };

    public static IEnumerable<SeederQuestion> GetQuestions(
        IDatabaseSeeder seeder,
        IEnumerable<(string Id, string Question, Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool>
            Filter, Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)> legacyQuestions)
    {
        return legacyQuestions
            .Select(SeederQuestion.FromLegacy)
            .Select(question => Enrich(seeder, question))
            .ToList();
    }

    private static SeederQuestion Enrich(IDatabaseSeeder seeder, SeederQuestion question)
    {
        if (!Enhancements.TryGetValue(BuildKey(seeder.GetType().Name, question.Id), out SeederQuestionEnhancement? enhancement))
        {
            return question;
        }

        return question with
        {
            SharedAnswerKey = enhancement.SharedAnswerKey,
            DefaultAnswerResolver = enhancement.DefaultAnswerResolver,
            DisplayResolver = enhancement.DisplayResolver,
            AutoReuseLastAnswer = enhancement.AutoReuseLastAnswer,
            PersistAnswer = enhancement.PersistAnswer ?? question.PersistAnswer
        };
    }

    private static string BuildKey(string seederTypeName, string questionId)
    {
        return $"{seederTypeName}:{questionId}";
    }
}
