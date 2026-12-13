#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class WardExchangeTests
{
	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void WardDefenseMessage_TeleportKeepsTheWardAsTheSettledResponse(bool naturalAttack)
	{
		var f = new Fixture();
		var move = f.CreateProbe(naturalAttack);
		var ward = new FixedCostWard { Assailant = f.Defender.Object, WardWeapon = null };
		var remote = Mock.Of<IRoom>();
		f.Messages.Setup(x => x.GetMessageFor(f.Defender.Object, f.Attacker.Object, null,
			f.Attack.Object, BuiltInCombatMoveType.WardDefense, It.IsAny<Outcome>(), null))
			.Returns(() =>
			{
				f.Defender.SetupGet(x => x.Location).Returns(remote);
				return "parry text";
			});

		var outcome = move.ResolveExchange(ward);
		var settlement = WardDefenseMove.ResponseForSettlement(ward,
			new CombatMoveResult { RecoveryDifficulty = Difficulty.Hard });

		Assert.IsNull(outcome);
		Assert.IsNull(move.Fallback);
		Assert.IsTrue(move.WardRolled);
		Assert.AreSame(ward, ward.UsedResponse);
		Assert.AreSame(f.DefenderBody.Object, ward.DefenderBody);
		Assert.AreSame(ward, settlement);
		Assert.AreEqual(17.0, settlement!.StaminaCost);
		f.World.Verify(x => x.GetCheck(CheckType.WardDefense), Times.Never);
		f.Output.Verify(x => x.Send("Your target is no longer within reach.", true, false), Times.Once);
	}

	[TestMethod]
	public void BeatenWard_UsesDefendersDodgeFallbackButSettlesTheWardCost()
	{
		var f = new Fixture(wardOutcome: Outcome.MajorFail, wardDefenseOutcome: Outcome.MajorPass);
		var move = f.CreateProbe(naturalAttack: true);
		var fallback = new FixedCostDodge { Assailant = f.Defender.Object };
		f.Defender.Setup(x => x.ResponseToMove(move.Move, f.Attacker.Object)).Returns(() =>
		{
			Assert.IsTrue(f.Effects.OfType<IWardBeatenEffect>().Any());
			return fallback;
		});
		var ward = new FixedCostWard { Assailant = f.Defender.Object };

		var outcome = move.ResolveExchange(ward);
		var settlement = WardDefenseMove.ResponseForSettlement(ward,
			new CombatMoveResult { AttackerOutcome = Outcome.Pass, MoveWasSuccessful = true });

		Assert.AreEqual(false, outcome);
		Assert.AreSame(fallback, move.Fallback);
		Assert.AreSame(ward, ward.UsedResponse, "A rolled ward owns the defence exchange cost even when beaten.");
		Assert.AreSame(ward, settlement);
		Assert.AreEqual(17.0, settlement!.StaminaCost);
		Assert.AreEqual(8.0, fallback.StaminaCost);
		Assert.AreSame(f.DefenderBody.Object, ward.DefenderBody);
	}

	[TestMethod]
	public void WardWeaponLostBeforeRoll_SettlesTheNativeFallbackInsteadOfTheWard()
	{
		var f = new Fixture();
		var move = f.CreateProbe(naturalAttack: false);
		var fallback = new FixedCostDodge { Assailant = f.Defender.Object };
		f.Defender.Setup(x => x.ResponseToMove(move.Move, f.Attacker.Object)).Returns(() =>
		{
			Assert.IsTrue(f.Effects.OfType<IWardBeatenEffect>().Any());
			return fallback;
		});
		var spear = new Mock<IMeleeWeapon>();
		spear.SetupGet(x => x.Parent).Returns(Mock.Of<IGameItem>());
		spear.SetupGet(x => x.WeaponType).Returns(Mock.Of<IWeaponType>(x => x.Reach == 1));
		var ward = new FixedCostWard { Assailant = f.Defender.Object, WardWeapon = spear.Object };

		var outcome = move.ResolveExchange(ward);
		var settlement = WardDefenseMove.ResponseForSettlement(ward,
			new CombatMoveResult { AttackerOutcome = Outcome.Pass, MoveWasSuccessful = true });

		Assert.IsNull(outcome);
		Assert.IsFalse(move.WardRolled);
		Assert.AreSame(fallback, ward.UsedResponse);
		Assert.AreSame(fallback, settlement);
		Assert.AreEqual(8.0, settlement!.StaminaCost);
		Assert.AreSame(f.DefenderBody.Object, ward.DefenderBody);
		f.World.Verify(x => x.GetCheck(CheckType.Ward), Times.Never);
	}

	private interface IWardProbe
	{
		bool WardRolled { get; }
		ICombatMove? Fallback { get; }
		ICombatMove Move { get; }
		bool? ResolveExchange(WardDefenseMove ward);
	}

	private sealed class WardProbe : NaturalAttackMove, IWardProbe
	{
		public WardProbe(ICharacter attacker, INaturalAttack attack, ICharacter target) : base(attacker, attack, target) { }
		public bool WardRolled => WardWasAttempted;
		public ICombatMove? Fallback { get; private set; }
		public ICombatMove Move => this;

		public bool? ResolveExchange(WardDefenseMove ward)
		{
			if (!BeginWardExchange(ward)) return null;
			var result = ResolveWard(ward);
			if (result?.WardSucceeded != true)
			{
				Fallback = SelectWardFallback(ward);
				if (Fallback is not null) RecordWardFallback(Fallback);
			}

			return result?.WardSucceeded;
		}
	}

	private sealed class MeleeWardProbe : MeleeWeaponAttack, IWardProbe
	{
		public MeleeWardProbe(ICharacter attacker, IMeleeWeapon weapon, IWeaponAttack attack, ICharacter target)
			: base(attacker, weapon, attack, target) { }
		public bool WardRolled => WardWasAttempted;
		public ICombatMove? Fallback { get; private set; }
		public ICombatMove Move => this;

		public bool? ResolveExchange(WardDefenseMove ward)
		{
			if (!BeginWardExchange(ward)) return null;
			var result = ResolveWard(ward);
			if (result?.WardSucceeded != true)
			{
				Fallback = SelectWardFallback(ward);
				if (Fallback is not null) RecordWardFallback(Fallback);
			}

			return result?.WardSucceeded;
		}
	}

	private sealed class FixedCostWard : WardDefenseMove
	{
		public override double StaminaCost => 17.0;
	}

	private sealed class FixedCostDodge : DodgeMove
	{
		public override double StaminaCost => 8.0;
	}

	private sealed class Fixture
	{
		public Mock<IFuturemud> World { get; } = new();
		public Mock<ICharacter> Attacker { get; } = new();
		public Mock<ICharacter> Defender { get; } = new();
		public Mock<ICombat> Combat { get; } = new();
		public Mock<IBody> AttackerBody { get; } = new();
		public Mock<IBody> DefenderBody { get; } = new();
		public Mock<IBodypart> Bodypart { get; } = new();
		public Mock<IWeaponAttack> Attack { get; } = new();
		public Mock<IDamageProfile> Profile { get; } = new();
		public Mock<ICombatMessageManager> Messages { get; } = new();
		public Mock<IOutputHandler> Output { get; } = new();
		public List<IEffect> Effects { get; } = [];
		private readonly Outcome _wardOutcome;
		private readonly Outcome _wardDefenseOutcome;

		public Fixture(Outcome wardOutcome = Outcome.Pass, Outcome wardDefenseOutcome = Outcome.MajorFail)
		{
			_wardOutcome = wardOutcome;
			_wardDefenseOutcome = wardDefenseOutcome;
			var location = Mock.Of<IRoom>();
			Attacker.SetupGet(x => x.Gameworld).Returns(World.Object);
			Defender.SetupGet(x => x.Gameworld).Returns(World.Object);
			Attacker.SetupProperty(x => x.Combat, Combat.Object);
			Defender.SetupProperty(x => x.Combat, Combat.Object);
			Attacker.SetupProperty(x => x.State, CharacterState.Awake);
			Defender.SetupProperty(x => x.State, CharacterState.Awake);
			Attacker.SetupGet(x => x.Location).Returns(location);
			Defender.SetupGet(x => x.Location).Returns(location);
			Attacker.SetupGet(x => x.Body).Returns(AttackerBody.Object);
			Defender.SetupGet(x => x.Body).Returns(DefenderBody.Object);
			Attacker.Setup(x => x.ColocatedWith(Defender.Object)).Returns(true);
			Defender.Setup(x => x.ColocatedWith(Attacker.Object)).Returns(true);
			Attacker.Setup(x => x.GetFacingFor(Defender.Object, It.IsAny<bool>())).Returns(Facing.Front);
			Attacker.SetupGet(x => x.OutputHandler).Returns(Output.Object);
			Defender.SetupGet(x => x.Effects).Returns(Effects);
			Defender.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(Effects.Add);
			Defender.Setup(x => x.RemoveEffect(It.IsAny<IEffect>(), It.IsAny<bool>()))
				.Callback<IEffect, bool>((effect, cleanup) =>
				{
					Effects.Remove(effect);
					if (cleanup) effect.RemovalEffect();
				});
			Defender.Setup(x => x.ResponseToMove(It.IsAny<ICombatMove>(), It.IsAny<IPerceiver>()))
				.Returns<ICombatMove, IPerceiver>((_, _) => new HelplessDefenseMove { Assailant = Defender.Object });
			DefenderBody.SetupGet(x => x.WieldedItems).Returns(Array.Empty<IGameItem>());
			Profile.SetupGet(x => x.BaseAttackerDifficulty).Returns(Difficulty.Normal);
			Profile.SetupGet(x => x.BaseBlockDifficulty).Returns(Difficulty.Normal);
			Profile.SetupGet(x => x.BaseParryDifficulty).Returns(Difficulty.Normal);
			Profile.SetupGet(x => x.BaseDodgeDifficulty).Returns(Difficulty.Normal);
			Attack.SetupGet(x => x.Profile).Returns(Profile.Object);
			var wardCheck = CreateCheck(CheckType.Ward, _wardOutcome);
			var wardDefenseCheck = CreateCheck(CheckType.WardDefense, _wardDefenseOutcome);
			World.Setup(x => x.GetCheck(CheckType.Ward)).Returns(wardCheck.Object);
			World.Setup(x => x.GetCheck(CheckType.WardDefense)).Returns(wardDefenseCheck.Object);
			World.SetupGet(x => x.CombatMessageManager).Returns(Messages.Object);
			Messages.Setup(x => x.GetMessageFor(It.IsAny<ICharacter>(), It.IsAny<IPerceiver>(),
				It.IsAny<IGameItem?>(), Attack.Object, It.IsAny<BuiltInCombatMoveType>(), It.IsAny<Outcome>(),
				It.IsAny<IBodypart?>())).Returns("ward message");
		}

		public IWardProbe CreateProbe(bool naturalAttack)
		{
			if (naturalAttack)
			{
				return new WardProbe(Attacker.Object, new NaturalAttack
				{
					Attack = Attack.Object,
					Bodypart = Bodypart.Object,
					Quality = ItemQuality.Standard
				}, Defender.Object);
			}

			var weaponItem = Mock.Of<IGameItem>();
			var weaponType = new Mock<IWeaponType>();
			weaponType.SetupGet(x => x.Reach).Returns(1);
			var weapon = new Mock<IMeleeWeapon>();
			weapon.SetupGet(x => x.Parent).Returns(weaponItem);
			weapon.SetupGet(x => x.WeaponType).Returns(weaponType.Object);
			return new MeleeWardProbe(Attacker.Object, weapon.Object, Attack.Object, Defender.Object);
		}

		private static Mock<ICheck> CreateCheck(CheckType type, Outcome outcome)
		{
			var check = new Mock<ICheck>();
			check.Setup(x => x.CheckAgainstAllDifficulties(It.IsAny<IPerceivableHaveTraits>(),
				It.IsAny<Difficulty>(), It.IsAny<ITraitDefinition>(), It.IsAny<IPerceivable>(),
				It.IsAny<double>(), It.IsAny<TraitUseType>(), It.IsAny<(string, object)[]>()))
				.Returns(() => Enum.GetValues<Difficulty>().ToDictionary(x => x,
					x => CheckOutcome.SimpleOutcome(type, outcome)));
			return check;
		}
	}
}
