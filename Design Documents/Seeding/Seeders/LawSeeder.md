# LawSeeder

## Start here to add content

Edit [LawSeeder.cs](../../../DatabaseSeeder/Seeders/LawSeeder/LawSeeder.cs): **SetupClasses switch for a legal class; SetupLaws and enforcement helpers for the corresponding families**. Keep source identity and dependent references together. The worked entry below is the smallest existing path to follow before adding a new definition.

## Purpose, operator choices and prerequisites

Creates a court with legal classes, laws, enforcement roles, witness profiles and optional AI. [LawSeeder.cs](../../../DatabaseSeeder/Seeders/LawSeeder/LawSeeder.cs) owns the questions and installation. [LawSeeder.Safety.cs](../../../DatabaseSeeder/Seeders/LawSeeder/LawSeeder.Safety.cs) owns the comparison and repair rules.

The operator first gives the `name`. An existing name opens `existing` with a choice of `preview` or `repair`. Review the proposed changes before choosing repair. Ambiguous names are refused. The existing-court path skips the installation questions.

For a new court, choose `currency` by ID, name or unique prefix. Set `createai`, `separatepowers`, `punishmentlevel`, `classes`, `religiouslaws`, `attemptedmurder`, `capitaloffences`, `lethalforce` and `penaltyunits` where prompted. Use positive penalty units in the currency's base unit. The religious option controls the inclusion of religious offences. The attempted murder option defaults to yes and creates a manual charge.

Both severe options default to `none`. Select installed, arrestable offences by name from `Murder`, `Treason`, `Rebellion`, `Kidnapping`, `Arson`, `Mutiny` and `Apostasy`. The two lists are independent. Lethal arrest retains a warning. Execution is unavailable in the liberal theme. Elsewhere it is an additional member of a compound punishment, so an automatic judge can impose it along with the ordinary sentence. Keep automatic sentencing off where the judge should exercise discretion. The installer does not remember the repair, lethal-force or capital choices for use on another run.

Metadata prerequisite descriptions:

- The Core seeder must have created at least one account.
- The Currency seeder must have installed at least one currency.

These are checks, not an installation guarantee. The [dependency map](Dependency_Map.md) distinguishes hard ordering edges from soft ordering hints.

Stock `Embezzlement` and `TaxEvasion` laws require a manual accusation. A new authority has no financial complaints office until a builder [connects it to the commercial records](../../Builder%20Guides/Justice_System_Builder_Guide.md#enable-financial-complaints). An existing game should inspect its laws and choose suitable manual rows before enabling the office. The Economy package supplies the **Financial Complaints** help file.

## Inputs, representative trace and practical authoring guide

For a new authority, `SeedData` opens a transaction and creates the authority, its classes and their predicates, laws and associated records. A class such as `immune` needs a matching `SetupClasses` case that creates a Boolean character predicate and binds it to a legal class. Check how each class participates in enforcement, offender and victim lists. Generated names must avoid taking over another court's programs, AI or witness profiles.

Each new authority gets its own empty contraband tag. A name collision produces a distinct tag. Sale, possession and import test that tag's numeric ID on the supplied item, reject null evidence and suppress automatic repeats. No catalogue items are selected. See [manual evidence and automatic hooks](../../Economy/Law_System_Runtime.md#manual-accusations-and-evidence) before assigning stock. Public intoxication and kidnapping start as complaints. Only officers and soldiers are eligible for service charges. Without either class the seeder omits those charges. Personal offences such as kidnapping use the wider list of possible offenders.

The manual Gambling law for a new authority uses `gamingkeeper(@criminal, @item, @lawId)` to check the keeper of an unlicensed table. This avoids treating every guest, practice game or unrelated item as an offence. The law does not open a game or change existing authorities. See [gaming complaints](../../Economy/Law_System_Runtime.md#gaming-complaints) for officer procedures.

**Worked addition.** For a worked class key `exampleexempt`, add it to the selected class list and implement its SetupClasses case beside immune. Supply a real authority-scoped predicate prog, signature and LegalClass properties using the existing helper. The `classes` validator rejects unknown normalized keys, so add the key there and to displayed help; extend enforcement/law policy consumers where the class must participate. Verify its authority/name identity and associated prog; giving a new key the immune predicate is an illustrative starting point, not an approved justice policy. These instructions were source-checked but not executed.

## Declared rerun and ownership contract

Stock tiered-law applicability separates class membership selection from punishment rank. `Felon` and `Criminal` retain selection priorities above `Citizen`, but the generated offender/victim comparison maps their authority-scoped class IDs to ranks 20 and 19, below `Slave` and above `Pet`/`Other`. Other classes use their configured priorities. This prevents criminal status selecting the weaker "Against Inferior" variant against citizens or non-citizens, while preserving classification and the intended privileged-class variants. The generated progs remain builder-editable; `LegalClassOutranks` itself still compares membership priority and is not used for this stock comparison.

A new installation records a managed baseline per law under its authority ID. The comparison includes the authority and law identity, sentence, enforcement, class joins, applicability program and parameter definitions. An existing court's `preview` reports unsafe automatic choices, unverifiable restrictions, arrest mismatches, execution-only sentences and missing custody facilities where detected. The tag check recognises the generated predicate. Review other predicates by hand.

`repair` can turn off unsafe automatic application and enable repeat suppression on an unchanged, uniquely identified stock law. It updates that law's baseline after a successful change. It never reassigns a law, reinstalls a deleted one, binds a new tag, refreshes a prog, rewrites punishments or rebuilds court offices. Renamed, moved, edited, ambiguous and legacy rows without a matching baseline are preserved. Preview and repair leave the previous installation answers alone. A server restart does not reconcile stock law content.

Metadata declares `Idempotent / RepairExisting`.

The trace above describes actual identity, write and transaction behavior. Metadata is a declared contract, not proof of field-level preservation. The [shared executor](README.md#shared-execution-contract) records answers after `SeedData`; it cannot undo commits or earlier saves that have already completed.

## Verification and related references

Run the `LawSeeder_` cases in [SeederRepeatabilityHelperTests](../../../DatabaseSeeder%20Unit%20Tests/SeederRepeatabilityHelperTests.cs) for the fresh, tiered, second authority, preview, repair, answer history and customisation paths. A complete Debug replay requires a freshly migrated, unseeded database. It does not exercise repair. Follow the [verification map](../../../.codex/references/verification-and-docs.md).

Related source tests and design references:

- [Law_System_Runtime.md](../../../Design%20Documents/Economy/Law_System_Runtime.md)

See [repeatability strategy](../DatabaseSeeder_Repeatability_Strategy.md) and [coverage and reviewed evidence](Coverage_and_Evidence.md).
