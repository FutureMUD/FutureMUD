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
			         ("GameRules_Zara", "Zara, a secret call on the total of three dice.", TableGameRules.Zara())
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
