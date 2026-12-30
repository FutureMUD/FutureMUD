# CombatSeeder

## Unarmed control

The humanoid unarmed package supplies Hand Control to initiate a grapple, Arm Hold and Leg Hold to extend it and Open Hand Shove for contested exit movement. These are actual hand attacks in addition to their combat messages. Existing worlds with local combat customisations should inspect available natural attacks, usable positions and availability progs before updating. A trip attack with “push” in its name cannot move someone through an exit. See [facility escorts](../../Combat/Combat_Strategy_Runtime.md#facility-escorts).

## Shared skill names

The skill package calls the tracking skill `Tracking` in both naming styles. Combat setup looks up each skill by both names before creating it. Ride and Riding, Drive and Driving, Block and Blocking, Dodge and Dodging, Ward and Warding, and Subdue and Wrestling each represent one skill. The existing ID, group and cap stay in use. Parry and dual wielding follow the same rule. The legacy weapon list remains independent of this choice.

On a world that already has both names, check character values, NPC packages and template XML, shields, expressions and scripts before consolidating them. The generic installer leaves existing pairs intact because builders may have assigned them different purposes.

## Escape and pursuit

Fresh stock installs bind both melee escape checks and all four mounted and unmounted movement checks to Running, Run or Athletics and to Veterancy. The second operand is a trait reference. A bare database ID would add the same bonus for everyone. The default `CombatMovementSpeedExpression` reduces elapsed time on a pass.

The ordinary combat foundation refresh recognises the old literal-ID formula only on a matching, unshared stock check with the original name, template, skill IDs and no separate parameter bindings. It also corrects the exact old timing default. Edited formulas and alternate settings keep their values. The separate Armageddon preservation path continues to own its bindings.

New stock `StruggleFreeFromGrapple` and `BreakoutCheck` formulas use the greater of 10 and the grappling skill. Existing worlds can opt in by changing those two expressions alone. Keep the opposition checks unchanged. See [combat strategy and escape resolution](../../Combat/Combat_Strategy_Runtime.md#fleeing-and-pursuit).

Fresh installs and reruns add missing unconditional defaults for Magic Power Attack, Couched Lance Attack and Mounted Weapon Attack. These low-priority messages cover every outcome, respect the selected message style, and leave existing unrestricted defaults and attack-specific messages intact. The Armageddon preservation path performs this additive repair without refreshing weapon data or player values.

Fresh combat installs seed the `Blind Fighting` skill and its ordinary trait-expression check. General skill seeders defer this check to combat setup. Existing constant or custom blind-fighting checks and existing skill configuration are preserved; this is not permission to rerun the whole foundational combat package. `BlindFightingEnabled` defaults off for existing worlds and missing-setting upgrades; fresh CoreDataSeeder bootstrap sets it on only when absent, preserving explicit values. CombatSeeder does not change this setting. Worlds upgrading without seeding retain a missing-check formula of `100`; if enabled, this removes the skill cap up to 100 but retains the sight difficulty floor. The enable setting supplies the complete bypass independently of the formula. See [Blind Fighting](../../Combat/Blind_Fighting.md).

## Start here to add content

Edit [CombatSeeder.RangedWeapons.cs](../../../DatabaseSeeder/Seeders/CombatSeeder/CombatSeeder.RangedWeapons.cs): **SeedDataGuns / SeedDataMuskets for firearms; corresponding melee/armour/check/style partials own other content**. Keep source identity and dependent references together. The worked entry below is the smallest existing path to follow before adding a new definition.

## Purpose, operator choices and prerequisites

Attacks, Echoes, Weapon Types and all the fun stuff.
Baseline availability: **Enabled**. [CombatSeeder.cs](../../../DatabaseSeeder/Seeders/CombatSeeder/CombatSeeder.cs) owns `SeederQuestions`, `SeedData` and `ShouldSeedData`. Reflection discovery needs no manual registration.

Operator question IDs: `installmuskets`, `installguns`, `random`, `parryoption`, `skilloption`, `messagestyle`. Read the linked `SeederQuestions` filters and validators for accepted values, defaults and conditional visibility; required database bindings cannot be replaced with guessed numeric IDs.

Metadata prerequisite descriptions:

- The Core seeder must have created at least one account.
- Attributes must already be seeded for combat formulas.
- Shared skill infrastructure (Skill Check, General Skill, Veterancy Skill, Skill Improver, AlwaysTrue and AlwaysFalse) must already exist.
- The Human seeder must have installed the Human race.
- Core crossbow spanning-tool tags must already exist.

These are checks, not an installation guarantee. The [dependency map](Dependency_Map.md) distinguishes hard ordering edges from soft ordering hints.

## Inputs, representative trace and practical authoring guide

The combat catalogue owns `Knife Backstab`, `Dagger Backstab`, and the `Blackjack` weapon type with its `Sapping Blow` backstab plus ordinary `Bash` and `Close Bash` attacks. Knife Backstab is Normal damage/pain/stun at stamina 5, delay 1.1 s and weight 200; per Normal resistance failure degree it reels for 0.25 s and imposes 5 offensive disadvantage. Dagger Backstab is Good damage/pain/stun at stamina 4, delay 1 s and weight 200, with penetration bonus 10 and 10% worn-armour bypass. `Sapping Blow` is 0.25/0.5/2 times Normal damage/pain/stun at stamina 4, delay 1.1 s and weight 300; it targets the native `Head Back` shape, reels 0.75 s and imposes 5 offensive disadvantage per Normal resistance failure degree. The ordinary bashes each use 0.25/0.5/1 times Normal damage/pain/stun, stamina 3 and weight 100, with delays 0.8 s (`Bash`) and 0.6 s (`Close Bash`).

Blackjack uses Club skill, one-handed reach 1, parry modifier -1, parry stamina cost 2, and NonLethal damage. The Medieval sample item, stable ID `medieval_military_blackjack_leather_wrapped`, is a 450 g lead blackjack, Small and Standard, with base value 12. These are initial authored defaults; no live-world or measured-balance claim is made. See [Backstab Attacks](../../Combat/Backstab_Attacks.md) for the complete profile table, including selectively assigned natural attacks.

Named entry: CombatSeeder.RangedWeapons.SeedDataGuns constructs RangedWeaponTypes named 9mm Pistol (Lethal, Pistols Fire/Operate traits, range 2, ammo Magazine/9x19mm Parabellum, capacity 1, expressions, firearm type, stamina, delays and hand flags), adds to context.RangedWeaponTypes and saves. The same method then adds the Pistol_9mm GameItemComponentProto. SeedData dispatches SeedDataRanged and conditionally SeedDataGuns/Muskets from answers. Add a firearm by adding a parallel complete block with distinct ranged type name, skill refs, ammo/load values, expressions/delays and matching serialized component definition; wire its era/question route if not already dispatched. Explicit transaction; existing combat foundation uses refresh helper on rerun.

All named fields and calls above are authored source. The addition steps are static instructions; this documentation task did not add content or execute them. Preserve existing identities, supply all constructor/helper arguments from the adjacent entry, and trace every referenced body, material, trait, tag, component, prog or model to its owning prerequisite. A new unsupported runtime type requires its implementation and registration as well as a source row.

**Existing-world integration matters.** `SeedDataGuns` is a first-install path, or runs when `HasModernFirearms` is false. Adding a new gun block there does not install it on worlds already recognized as having modern firearms. A worked additional pistol must also extend the supported `EnsureModernFirearmSamples` reconciliation path and its dependency/readiness checks; follow the complete ranged type plus component pair, not only its display name. Verify both a fresh gun-enabled fixture and an existing modern-firearms fixture.

### Muzzle-loading weapons

The seven stock flintlocks resolve their ranged type and melee profile from the current world. The [firearm profile helpers](../../../DatabaseSeeder/Seeders/CombatSeeder/CombatSeeder.FirearmProfiles.cs) copy the matching bore's load settings into era variants. Long guns use Muskets to shoot and pistols use Pistols. The lock family supplies the operating skill for loading and clearing jams. Matchlocks have a separate operating skill even in a world that already has Flintlocks.

Era dependency completion recognises the stock legacy numeric links and inherited long-gun values on derived pistols. It repairs fields that still match those defaults while retaining other values, existing IDs and customised profiles. Verify both the XML component links and the ranged type's skill IDs when adding a variant.

## Declared rerun and ownership contract

Fresh combat installation ensures a native Dual-Wielding skill and binds the dedicated coordination check numerically before supplying a missing `DualWieldDoubleAttacksEnabled` setting as true. CoreData defers that one enable key; stored true/false values are preserved. General skill installers create only an unbound placeholder. Existing combat refreshes do not enable or bind double attacks, and no character receives a skill automatically. Use the explicit existing-skill binding workflow in [Dual Wield double attacks](../../Combat/Dual_Wield_Double_Attacks.md) for existing worlds; do not rerun foundational combat content as an upgrade shortcut.

Metadata declares `Idempotent / FullReconcile`.

Reruns reconcile installed combat modules by their stable stock identities without removing builder content.

The trace above describes actual identity, write and transaction behavior. Metadata is a declared contract, not proof of field-level preservation. The [shared executor](README.md#shared-execution-contract) records answers after `SeedData`; it cannot undo commits or earlier saves that have already completed.

## Verification and related references

The example was checked against source at the pinned baseline. No build, database or gameplay result is claimed. For a future addition, verify first install, selected-path admission, rerun and builder customization boundaries using the owning focused suite; inspect failure and partial-install behavior rather than assuming the success message proves completeness. Follow the [verification map](../../../.codex/references/verification-and-docs.md).

Related source tests and design references:

- [CombatBalanceProfileHelperTests.cs](../../../DatabaseSeeder%20Unit%20Tests/CombatBalanceProfileHelperTests.cs)
- [CombatSeederSourceTests.cs](../../../DatabaseSeeder%20Unit%20Tests/CombatSeederSourceTests.cs)
- [CombatStrategySeederCompatibilityTests.cs](../../../DatabaseSeeder%20Unit%20Tests/CombatStrategySeederCompatibilityTests.cs)

See [repeatability strategy](../DatabaseSeeder_Repeatability_Strategy.md) and [coverage and reviewed evidence](Coverage_and_Evidence.md).

## Staged Armageddon new-world choice

See [Armageddon Setting](ArmageddonSettingSeeder.md) for the explicit early choice, immutable canonical trait IDs, bootstrap dependencies, builder-preserving rerun boundary and pending role/heritage stages. This choice does not convert an existing stock world.
