#nullable enable

using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Combat;
using MudSharp.Database;
using System;
using System.Linq;
using DatabaseCombatMessage = MudSharp.Models.CombatMessage;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CombatSeederWardMessageTests
{
	[TestMethod]
	[DataRow("compact")]
	[DataRow("sentences")]
	[DataRow("sparse")]
	public void SpecialAttackDefaults_CoverAllOutcomesAndPreserveCustomDefaults(string style)
	{
		using var context = BuildContext();
		var custom = new DatabaseCombatMessage
		{
			Type = (int)BuiltInCombatMoveType.MagicPowerAttack, Message = "$0 channel|channels power at $1",
			FailureMessage = "$0 channel|channels power at $1", Chance = 1.0, Priority = 1
		};
		context.CombatMessages.Add(custom);
		// A conditional/partial message must not prevent installation of an unconditional fallback.
		context.CombatMessages.Add(new DatabaseCombatMessage
		{
			Type = (int)BuiltInCombatMoveType.CouchedLanceAttack, Message = "custom", FailureMessage = "custom",
			Chance = 1.0, Outcome = (int)MudSharp.RPG.Checks.Outcome.Pass
		});
		context.SaveChanges();
		Assert.IsTrue(CombatSeeder.EnsureSpecialAttackDefaults(context, CombatSeederMessageStyleHelper.Parse(style)) > 0);
		Assert.AreEqual(0, CombatSeeder.EnsureSpecialAttackDefaults(context, CombatSeederMessageStyleHelper.Parse(style)));
		Assert.AreEqual("$0 channel|channels power at $1", custom.Message);
		foreach (var type in new[] { BuiltInCombatMoveType.MagicPowerAttack, BuiltInCombatMoveType.CouchedLanceAttack, BuiltInCombatMoveType.MountedWeaponAttack })
		{
			var fallback = context.CombatMessages.Single(x => x.Type == (int)type && x.Outcome == null);
			Assert.IsNull(fallback.Verb);
			Assert.IsNull(fallback.ProgId);
			Assert.IsTrue(fallback.Chance > 0);
			Assert.IsFalse(string.IsNullOrWhiteSpace(fallback.FailureMessage));
			if (type != BuiltInCombatMoveType.MagicPowerAttack)
				Assert.AreEqual(style != "compact", fallback.Message.EndsWith('.'));
		}
	}

	[TestMethod]
	public void EnsureWardCombatMessages_ExistingCombatMessages_AddsAndRetainsOneFallbackForEachWardStage()
	{
		using FuturemudDatabaseContext context = BuildContext();
		context.CombatMessages.Add(new DatabaseCombatMessage
		{
			Type = (int)BuiltInCombatMoveType.Dodge,
			Message = "#1 %1|dodge|dodges",
			FailureMessage = "#1 %1|fail|fails to dodge",
			Chance = 1.0,
			Priority = 1
		});
		context.SaveChanges();

		Assert.IsTrue(CombatSeeder.EnsureWardCombatMessages(context, SeedCombatMessageStyle.Compact) > 0);
		Assert.AreEqual(0, CombatSeeder.EnsureWardCombatMessages(context, SeedCombatMessageStyle.Compact));

		DatabaseCombatMessage wardDefense = context.CombatMessages.Single(x =>
			x.Type == (int)BuiltInCombatMoveType.WardDefense);
		DatabaseCombatMessage wardCounter = context.CombatMessages.Single(x =>
			x.Type == (int)BuiltInCombatMoveType.WardCounter);

		Assert.IsFalse(string.IsNullOrWhiteSpace(wardDefense.Message));
		Assert.IsFalse(string.IsNullOrWhiteSpace(wardCounter.Message));
		Assert.IsFalse(string.IsNullOrWhiteSpace(wardCounter.FailureMessage));
		Assert.IsTrue(context.CombatMessages.Any(x => x.Type == (int)BuiltInCombatMoveType.Dodge));
	}

	[TestMethod]
	public void EnsureClinchCombatMessages_AddsAndRetainsResistBreakClinchFallback()
	{
		using FuturemudDatabaseContext context = BuildContext();

		Assert.IsTrue(CombatSeeder.EnsureClinchCombatMessages(context, SeedCombatMessageStyle.Compact) > 0);
		Assert.AreEqual(0, CombatSeeder.EnsureClinchCombatMessages(context, SeedCombatMessageStyle.Compact));

		DatabaseCombatMessage message = context.CombatMessages.Single(x =>
			x.Type == (int)BuiltInCombatMoveType.ResistBreakClinch);
		Assert.IsFalse(string.IsNullOrWhiteSpace(message.Message));
		Assert.IsFalse(string.IsNullOrWhiteSpace(message.FailureMessage));
	}

	private static FuturemudDatabaseContext BuildContext()
	{
		DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.Options;
		return new FuturemudDatabaseContext(options);
	}
}
