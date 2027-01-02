# Recognising items, materials and preparations

Recognition changes what a particular observer calls a sample and which **tagged craft inputs** they will accept. The item, its composition and its owner are unchanged. This works for ordinary goods, lookalike commodities and preparations. All examples below use inert test content. No knowledge, tag, recipe or setting content is installed.

## Choose the smallest configuration

For an extra line of detail or a conditional short or full description alone, use the existing ordered item extras. Give the prototype a neutral description and a common noun, then use `item set extra add <boolean character prog>`, `item set extra 1 sdesc <text>` and `item set extra 1 addendum <text>` on an otherwise empty list. The first matching nonempty entry for each field wins. Extras do not replace a fixed room sentence, change how a commodity names its material, follow a poured liquid or change recipe input selection.

For those cases, use `recognition` on the definition that owns the information. No separate hidden switch is required. The ordinary view is always the normal authored text. The existing item `hidden` flag has a different purpose and does not select this view.

## A minimal builder trial

Start with two editable prototypes whose ordinary noun is `sprig`. Give both a neutral short, long and full description and the same ordinary tag, here called `Silver Sprig`. The ordinary descriptions should make sense on their own, including in room lists. On the lookalike, with the example knowledge and tags already defined, run the following.

```text
item set recognition knowledge Field Botany
item set recognition short a silver-veined dusk sprig
item set recognition long A silver-veined dusk sprig lies here.
item set recognition full The forked veins identify this as a dusk sprig.
item set recognition remove Silver Sprig
item set recognition add Dusk Sprig
```

Leave the genuine sample's common tag in place. Choose unrelated tag branches if the lookalike must cease matching the common tag. Submit and approve the item revision normally. On a test craft with no existing inputs, use the following commands with your own visibility and permission progs.

```text
craft set appear KnowsDyeRecipe
craft set canuse MayPrepareDye
craft set input add tag
craft set input 1 tag Silver Sprig
craft set input 1 quantity 1
```

Give the finished product its own rule. For an existing inert liquid use the following while editing it.

```text
liquid set description violet fluid
liquid set longdescription a pale violet fluid
liquid set recognition knowledge Dye Lore
liquid set recognition short violet dusk dye
liquid set recognition long a sample of violet dusk dye
```

New liquids start with cyan display text. Use `liquid set colour <ansi>` to change it. Use `{0}` for the colour name when authoring a colour-variable liquid. An exact-liquid recipe hint uses “coloured” before selection. A reserved sample uses its actual colour, including on resume. A fixed bottle label remains a label. Transfer the fluid into another open vessel and look inside both as each observer. A closed opaque vessel still hides its contents.

| Observer | Lookalike and targeting | Silver Sprig input | Recipe and preparation |
| --- | --- | --- | --- |
| No relevant knowledge | Ordinary sprig, target by `sprig` | Accepted | Hidden if the appearance prog denies it |
| Field Botany only | Dusk sprig, target by `dusk` or `sprig` | Rejected, Dusk Sprig accepted | No automatic access |
| Recipe only | Ordinary sprig | Accepted, including the lookalike | Can attempt if use and all other requirements pass |
| Dye Lore only | Ordinary sprig | Accepted | Sees the dye in a visible vessel without learning its recipe |
| Unconfigured control | Existing descriptions and keywords | Original tag rules | Existing recipe and handling checks |

**A mistaken choice still runs the authored craft.** A fixed product remains fixed. To make the wrong ingredient yield a different product, configure an input-dependent product or an appropriate recipe check. Recognition does not invent a failed outcome.

## Command reference and precedence

Use `item set`, `material set`, `liquid set` or `gas set` followed by the options below. Use the corresponding show command to inspect the rule.

- `recognition knowledge <id or name>` requires a current effective knowledge. Suppression counts as absence. This is the simplest option.
- `recognition prog <id or name>` requires a compiled non-static Boolean prog with exactly one character argument. With both conditions present **both must pass**. Use a stable, read-only test. These are trusted builder progs, potentially called repeatedly for keywords, displays and craft scouting. Never roll a check, train a trait, change state or award knowledge from one.
- `recognition short <text>` sets the identified wording. Items also support `long` and `full`. Liquids also support `long`. For a solid, use a short noun phrase. The ordinary material description substitutes for the internal name in protected item material tokens, commodity text and evaluation. A recognised solid defaults to its name if no alternative is given. Gas containers show the recognised short detail only where gas levels are visible. Existing staff diagnostics retain the true gas name.
- `recognition add <tag>` and `recognition remove <tag>` toggle additions and removals for recognised craft matching. Choosing the opposite action moves a tag. Use `recognition add clear` or `recognition remove clear` to empty the corresponding list, including references to deleted tags. Removal filters the named branch of the original tags. Other branches and added tags can still match their ancestors. Ordinary item tags and material tags are separate, as are a commodity's pile tag and the material it contains.
- Supply `clear` instead of a field value to unset it. Keep at least one condition or use `recognition clear` to remove the whole rule. Clearing protection can expose internal material names and restore ID searches.

[Item rendering](../../MudSharpCore/GameItems/GameItem.cs) retains visibility checks, effect presentation, skins and instance text. Recognised text takes precedence over ordinary extras for the same prototype field. Existing full addenda still apply. A position emote or target can replace a fixed long sentence. Components may decorate or replace text, so configure the substance for a commodity or the contents of a vessel. Retain a shared targeting word in both short descriptions. Handing the item to another character transfers no expertise.

[Specific foraging](../../MudSharpCore/Commands/Modules/GameModule.cs) searches protected results by visible prototype short text or material wording. It resolves trait, writing and material substitutions without creating a live item. Use plain definition-level text for these results. Instance characteristics, skins and component output cannot be predicted at search time. A guessed result ID is unavailable until applicable rules pass. Ambiguity lists omit protected IDs. Generic gathering and [eligibility](../../MudSharpCore/Work/Foraging/Foragable.cs) retain their ordinary yield and outcome checks.

[Liquid mixtures](../../FutureMUDLibrary/Form/Material/LiquidMixture.cs) render each visible component independently, retaining the existing five percent cutoff, fallback, colour, grouping and freshness stage. The observer is never stored in the mixture. Filling, pouring, spilling, coating and liquid offering messages describe the sample per recipient. Room spills and wet body parts also use the observer’s wording. Stored offering history and internal calculations keep the ordinary representation.

## Boundaries and recovery

- Matching affects tagged item, variable item, repair, material, commodity material and liquid inputs. For an exact item input, the hint uses the observer’s description and omits an unrecognised prototype number. The server rechecks selection before reservation. A reserved dose keeps its actual composition. Exact identities, tool requirements, recipe visibility, use permission and [analysis](../../MudSharpCore/Work/Crafts/CraftAnalysis.cs) remain independent. Analysis lists eligible possible recipes, without revealing manufacture history.
- Two similar piles can fail to merge. That hints at a physical difference but cannot reveal a name or grant knowledge. Never merge by visible text. Equivalent stacks can still split and merge. Material identity, quality, spoilage, characteristics, tags, labels and other component constraints can distinguish goods. A concealed ingredient cannot be made interchangeable just by naming it differently.
- This is selective presentation. Physical probes, exact-input previews, tag names, known recipes, shop listings and prices, appraisal, staff tools, game-specific progs, authored labels, sensory cues, residues and symptoms may still give clues. Check independent commodity tag visibility and any authored extras. Recognition grants no possession rights, safety or resistance. Weapon application and dipping still use `ApplyPoisonToWeapon` and the existing mishap path. [Drug delivery and resistance](Drug_System_Design.md) operate on the actual dose.
- Migration `20270101212254_ObserverRecognition` adds nullable JSON text `RecognitionData` to item prototype revisions, materials, liquids and gases. Null leaves the definition unconfigured. Copies and revisions carry the rule. No player or item-instance knowledge is saved. Missing references, malformed rule data, absence of an eligible viewer or a failed predicate select ordinary wording and tags. Repair invalid references with the builder commands. Invalid JSON survives unrelated saves. Rebuild the rule from its conditions or clear it deliberately.

## What the trial verified

On a disposable server, two characters passed the same approved sample back and forth. This trial used shorter wording than the example above. The first character learned, lost and relearned the test knowledge. The second was an NPC controlled for the handoff.

| In-game step | Observed result |
| --- | --- |
| Before learning | Inventory and evaluation showed “a silver sprig”. `look sprig` showed “A plain sprig with pale veins.” and `look dusk` found nothing. |
| After learning | Inventory and evaluation showed “a dusk sprig”. The room showed “A dusk sprig lies here.” and `look dusk` showed “The forked veins identify a dusk sprig.” |
| After saving and restarting | The trained character could still target `dusk`. Removing the knowledge immediately restored the ordinary wording and targeting. |
| After learning again and giving the sample | The giver saw “a dusk sprig”. The recipient held and returned “a silver sprig” and could only target the ordinary wording. The giver recognised it again on return. |

The automated checks below cover the separate recipe, material, liquid and gas cases.

## Verification map

[Item tests](../../MudSharpCore%20Unit%20Tests/GameItemDescriptionOverrideTests.cs) exercise changing knowledge, skin and instance precedence, keywords, missing predicates and reload. [Craft tests](../../MudSharpCore%20Unit%20Tests/Crafts/CraftRecognitionTests.cs) cover independent recipe lookup, apparent tags and measured consumption. [Forage tests](../../MudSharpCore%20Unit%20Tests/Commands/ForageAuditTests.cs) cover hidden IDs, ambiguity and ordinary lookup. [Persistence tests](../../MudSharpCore%20Unit%20Tests/RecognitionPersistenceTests.cs) use builder commands and reload all four definition types after saving, cloning and revising. [Vessel tests](../../MudSharpCore%20Unit%20Tests/LiquidRecognitionTests.cs) cover transfers, coloured mixtures, room spills and gas gauges. The [stack tests](../../MudSharpCore%20Unit%20Tests/PreparedGetStackMergeTests.cs) exercise physical identity and quantity across a split and merge.
