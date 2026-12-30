#nullable enable

using System;
using System.Xml.Linq;
using MudSharp.Database;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;

namespace DatabaseSeeder.Seeders;

public partial class UsefulSeeder
{
	private void SeedPlayingCards(FuturemudDatabaseContext context, DateTime now, Account account, ref long nextId)
	{
		CreateComponent(context, ref nextId, account, now, "PlayingCardPack", "PlayingCardPack_French",
			"A pack of fifty-two French-suited playing cards.",
			PlayingCardPattern.French().ToXml().ToString(SaveOptions.DisableFormatting));
		CreateComponent(context, ref nextId, account, now, "PlayingCardPack", "PlayingCardPack_Italian",
			"A pack of forty Italian-suited playing cards.",
			PlayingCardPattern.Italian().ToXml().ToString(SaveOptions.DisableFormatting));

		foreach (var (name, description, rules) in new[]
		         {
			         ("GameRules_LastCup", "The Last Cup, a two-player high-card game for practice counters.", TableGameRules.LastCup()),
			         ("GameRules_Flusso", "Flusso, a three-card game scored by the best single suit.", TableGameRules.Flusso()),
			         ("GameRules_Zara", "Zara, a secret call on the total of three dice.", TableGameRules.Zara()),
			         ("GameRules_WatchingTheLastCup", "A voluntary one-card exercise in watching the deal.",
				         TableGameRules.LastCup() with
				         {
					         Title = "Watching The Last Cup", Demonstration = true, Handling = GameHandling.Observed
				         }),
			         ("GameRules_WatchingFlusso", "Practice seeing one of three cards without wagering.",
				         TableGameRules.Flusso() with
				         {
					         Title = "Watching Flusso", Demonstration = true, Handling = GameHandling.Observed
				         }),
			         ("GameRules_ObservedFlusso", "Flusso with glimpses and close observation.",
				         TableGameRules.Flusso() with { Title = "Observed Flusso", Handling = GameHandling.Observed }),
			         ("GameRules_HandledFlusso", "Flusso with supervised physical handling and a cut.",
				         TableGameRules.Flusso() with
				         {
					         Title = "Handled Flusso",
					         Handling = new GameHandling(GameSupervision.Handled, GameHandling.Cards, Marked: true, Deal: true)
				         }),
			         ("GameRules_GuestCastZara", "Zara with a guest caster and fair equipment.",
				         TableGameRules.Zara() with
				         {
					         Title = "Guest Cast Zara",
					         Handling = new GameHandling(GameSupervision.Handled, GameTrick.Favour, Cast: true)
				         }),
			         ("GameRules_UnverifiedZara", "Zara with a neutral cast and no guarantee of fair equipment.",
				         TableGameRules.Zara() with
				         {
					         Title = "Unverified Zara", Handling = new GameHandling(GameSupervision.Handled, Loaded: true)
				         })
		         })
		{
			CreateComponent(context, ref nextId, account, now, "GameRules", name, description,
				rules.ToXml().ToString(SaveOptions.DisableFormatting));
		}

		// The next section reads the last persisted component ID. Keep this flush inside
		// the Kickstart transaction so lighting cannot claim a pending pack or rule ID.
		context.SaveChanges();
	}
}
