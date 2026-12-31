# FutureMUD Item System Presentation and Integration

## Public travel rune visibility

The saved `PublicTravelAnchor` effect conceals a world rune from perceivers without its configured native sense. With that sense, ordinary item visibility and inspection rules apply. Its separate global Waystep selector matches authored item keywords after admission, so a remote room's darkness does not replace the destination name with perceived-description keywords. Carried or contained runes are not destinations. The effect does not create a new item ownership record or alter ordinary item keyword targeting. See [configurable casting](../Magic/Configurable_Casting.md#public-world-runes) for the prog, persistence and casting contract.

## Spellbook and scroll presentation

`spellbook show <item>` and `spellscroll show <item>` inspect structured instance contents; inspection never activates a scroll or adds global spell knowledge. School Vancian commands select the casting capability and route, while standalone commands support copying, inscription and activation. Visibility, manipulation, open-container access and configured comprehensible writing are checked by the common item-access service. Trusted FutureProg/craft callers use that same mutation service and live reservation tokens. See [player syntax](../Magic/Vancian_Magic_Player_Guide.md), [FutureProg contracts](../Magic/Vancian_Magic_FutureProg.md) and [stored-effect compatibility](../Magic/Vancian_Scroll_Compatibility.md).

Legacy `Tape` component definitions remain loadable through the modern media storage implementation. `CapacityMs` preserves the original duration; cassette stock names map to `compact-cassette`, and microcassette stock names map to `microcassette`. New content continues to use `Media Storage Medium` and `CapacityMilliseconds`. This compatibility mapping fixes old-world startup without deleting prototype identities or changing current seeder output.

Magical item smashing uses the ordinary item damage pipeline and vandalism handling, with a casting trait in place of a physical weapon. Optional `attackitem` spells supply item effects and character-compatible caster effects. See [Magical and Psychic Combat Powers](../Magic/Magic_Combat_Powers.md).

Ranged weapons expose projectile damage types for magical defense eligibility. Ammunition supplies ordinary projectile types; thrown weapons report their selected melee attack profile, and lasers report burning. This metadata does not change firing or ammunition consumption.

Ranged weapon, artillery, impact-detonator, cover, and trap presentation seams are exercised together in [Ranged Weapon Balance Pass](../Combat/Ranged_Weapon_Balance_Pass.md).

Firearm attachments appear through the host item's attached-item aggregation and inherit the host's effective location. They may be targeted as `attachment@firearm`; attached ranged weapons are also considered by manual ranged commands and combat strategies while the host is wielded. Installation and removal use the existing `attach` and `detach` verbs with firearm-specific compatibility validation. See [Modern Firearms, Attachments, and Alternate Fire Modes](../Combat/Modern_Firearms_and_Attachments.md).

Artillery is deliberately visible and targetable as a local-cell object, not as an invisible extension of a crew member. Its status reports emplacement, load/readiness, and active crew; an installed piece is addressed through its mount. Weapon-carrier attachments retain their relationship across normal description and connected-item traversal. A hanging retained weapon remains visibly on its carrier until recovered or released.

Black-powder loading echoes name the physical tool or consumable used at that stage. Inserted powder, wads, ammunition, primers, match cord, ignition stones, and fuses participate in containment, weight, buoyancy, persistence, deletion, and unloading even when they are not separately listed in a room description. Environmental failure messages distinguish submersion, heavy precipitation, and an atmosphere that cannot sustain a match; vacuum suppresses propagated gunshot and artillery audio.

Inspecting a matchlock shows whether its cord is fitted and lit and whether the lock is ready. Use `unjam [<weapon>]` to work on a held weapon with the matching tool. Omitting the target selects the first jammed weapon in hand. A failed attempt repeats until the user stops, loses the tool or clears the jam. Combat and melee each raise the difficulty.

Firing into the air is a completed ranged action: musket and artillery paths consume their real physical load, return to an empty/unreadied state, and clear any out-of-combat aiming effect rather than leaving a character aiming an empty weapon.

## Scope
This document explains how item behaviour is presented to players and how items integrate with adjacent runtime systems.

The focus is on:
- descriptions and decorators
- inventory, containment, and location behaviour
- item groups and skins
- cross-system integration points such as health and magic

## Exit targeting for doors and locks

`install`, `remove`, `knock`, `open`, `close`, `lock`, and `unlock` resolve exit arguments through `IRoom.GetExitKeyword`. Cardinal names and aliases select their exact direction: `install door n` targets north, while `install door nw`, `install door northwest`, and `install door north-west` target north-west. A missing north exit does not fall through to north-west. Named exits retain their authored keyword matching, and physical item targets retain ordinary item-keyword lookup. The shared cell resolver applies the viewer's overlay, visibility, viable layer transition, and spatial access checks. Installation timing, door compatibility, and persistence are unchanged.

## Reports and market enquiries

A [market report](../Builder%20Guides/Market_Knowledge_Builder_Guide.md#read-or-write-a-report) pairs an ordinary writing with a dated market survey in a non-stackable readable component. Its cover can describe the market and survey time. Both forms of `read` apply the survey only after the reader understands the component's own writing. A copied passage has no survey. Copies of the whole component retain the source date. An invalid payload cannot update the reader.

Market discovery uses `PreviewFreshness` when evaluating stock rotation, stale discounts and receipt restrictions. It projects prepared-food age and liquid stages at the current storage rate without resolving the stored age, changing the liquid or marking the item for saving. The ordinary checkout still verifies the actual lot.

## Description Model

## Media presentation and integration

Media monitors decorate a full description with power, binding, mode, audio volume, and current-frame state. `LOOK <monitor>` includes the latest live or playback frame. Ambient monitors relay eligible playback into the cell; opt-in monitors require `watch feed <monitor>` and can be left with `watch feed none`. Audio presentation is separately configurable, and `media <monitor|speaker> volume <volume>` scales or mutes an individual device. Speakers render audio through normal language-aware playback, so listeners use their own current comprehension. Audible playback raises ordinary noise events; loud output can propagate to adjacent cells, while a provenance-detected recapture cycle becomes one local, non-propagating electronic-feedback echo.

Media uses normal item containment for inserted media and normal `IConnectable` presentation for local links. Computer files that refer to recordings are clearly typed media files: they participate in File Manager/FTP lists and transfers but reject text viewing/appending. See [Computer and Electronics A/V Framework](../Technology/Media_System_Runtime_and_Workflows.md) for the complete player and builder workflow.

Digital recorders extend the `media` command with internal `list`, `snapshot`, `still`, and `erase` operations in addition to record/play/stop. Implanted recorders expose the equivalent operations under their neural implant alias, while implanted terminals create an ordinary terminal effect so all existing computer commands retain one interaction model.

### Item-level descriptions
Item prototypes provide the base descriptive layer:
- builder-visible unique lookup name
- noun
- short description
- full description
- optional long description override
- extra descriptions gated by progs
- builder comment metadata

`Keyword Descriptions` components provide a separate inspection layer for prose that is addressed by authored keywords. Builders add entries with `add <keywords> | <description>` and remove them by entry number. `look <keyword>` checks these entries only after ordinary target and item-group lookup fails, and `look <keyword> on <item>` can inspect a visible item directly. Matching follows item keyword conventions, including each whitespace-separated alternative and the complete phrase. Only visible items in the current visual context are eligible. These entries are not `GameItemProtoExtraDescription` rows: those remain conditional overrides used by the normal item description resolver.

Rooms can store the same entries in a permanent `KeywordDescriptions` saving effect. The normal effect envelope preserves the entries in `Room.EffectData` across load and save without adding a database column.

Skins can override several of these presentation values without replacing the underlying item behaviour.

Live items can also store nullable `OverrideSdesc` and `OverrideDesc` values. Short and full description text resolves from the instance override, then the skin, then the prototype (including its conditional extra descriptions). Full-description inspection of contents uses the same precedence. A null override preserves inheritance; it is not replaced with a copy of the inherited text when the item is saved. Material/characteristic markup, component decorators, full-description addenda and perception effects continue through the normal rendering pipeline. Explicit long descriptions remain independent of short-description overrides.

`item show` displays the prototype's unique name and builder comment alongside the runtime-facing description fields. `item list` and item review tables include the unique name to make active templates easier to distinguish when nouns are intentionally generic. Builder comments are intentionally visible only in builder/admin workflows and are searchable with `comment:<text>` or the normal item-list text filters.

An explicit prototype or skin long description supplies the entire room sentence when the item has neither a position target nor a position emote. With either present, the engine builds the sentence from the viewer's rendered short description, including its colour, followed by the position and omote. Clearing the position restores the authored sentence.

Item short, long, full and contents descriptions resolve `check{trait,minvalue}{pass}{fallback}` using the viewer's trait value. Short, full and contents descriptions resolve trait checks before writing and Characteristic markup. A generated long description inherits the rendered short description. For an explicit long description, the trait check runs before Characteristic substitution. The full-description editor shows example tokens for the ordinary, `fancy` and `basic` forms of each configured Characteristic.

`item show` also presents component composition warnings. Attaching a component with unmet sibling-capability requirements, or detaching a component that previously satisfied one, emits the same warning immediately. These warnings do not impose a component attachment order, but unresolved requirements block submission and review approval.

### Component-driven description decoration
Components can decorate item descriptions by overriding:
- `DescriptionDecorator(...)`
- `Decorate(...)`
- `DecorationPriority`
- `WrapFullDescription`

This is how components add behavioural presentation without forcing all description logic into `GameItem` itself.

An ordinary item with the revisioned `Salvageable` component contributes the concise full-description addendum `It can be salvaged.` through this component decorator path. The indication is present only while that component is attached, is not copied into prototype prose, and does not alter short, long, contents, or evaluate descriptions. A temporary spell creation suppresses this indication: both salvage admission and the direct product factory refuse conversion to permanent value, including a temporary item nested in an ordinary host.

Temporary spell material is also excluded from crafting input scouting and casting component
scouting. Direct reservation and consumption validate all selected inputs before mutating
any of them. This leaves ordinary inputs untouched when a later candidate is temporary.
Permanent spell output uses normal item integrations. The current plain weapon adapter and
the pending food, liquid and light adapters are described in
[Spell Owned Lifecycle](../Magic/Spell_Owned_Lifecycle.md#created-leaf-items).

Examples include:
- containers showing fullness, open state, and contents
- commodity piles replacing the generated short/full description with quantity, commodity characteristics, material, and optional tag; when a functional tag already begins with the material name, the decorator presents it once (`gunpowder commodities`, not `gunpowder gunpowder commodities`)
- locks or connections contributing extra information
- connector-driven items showing their current grid membership and physical links
- stable tickets showing the lodged mount, stable, lodger, and current outstanding fees when the ticket still points at an active stay
- effects such as glow adding descriptive layers through adjacent systems
- known installed traps adding a warning to full descriptions and evaluations; administrators always see this warning, while ordinary characters see it only after spotting, searching for, or being shown that specific trap

Mechanical trap parts remain ordinary items with ordinary authored descriptions and tags. While installed, a runtime reservation prevents `get` and other inventory-plan acquisition from detaching them behind the trap system's back. `trap inspect` lists the matched item and whether it serves the trigger, payload, or both; safe recovery releases all parts, while spent recovery reports each successful salvage or breakage. The trap itself, rather than the tag, controls secrecy: component tags are builder/crafting metadata and do not reveal an otherwise unseen trap.

Explosive trigger components decorate their parent item rather than replacing its authored descriptions. Armed countdown and pin-pull triggers add a conspicuous armed marker to the short description and report the localised remaining duration in the full description. Clock triggers report their exact target through the authored calendar, clock, and timezone. Signal and radio triggers report their armed state without exposing hidden controller logic to an ordinary look. `evaluate` presents the stable authored trigger facts, including permitted delay range, clock basis, signal threshold/activation mode/power requirement, fixed pin delay, and whether disarming is possible.

The commands that change this state accept optional parenthesised player emotes and emit an explicit action echo. New trigger profiles let builders author that echo. `pullpin` must always communicate that its countdown is irreversible; `disarm` must fail clearly when the trigger profile forbids it.

### Playing cards

Use `help cards` for [free play and sleight of hand](Playing_Cards_Proposal.md). A fan shows only a generic description. The holder can see numbered faces with `cards hand`. Use `cards show 2 to <person>` for a private reveal. A loose card also keeps a generic short description and public keywords. Its holder can inspect its face, while other viewers see the back. A face-down pile exposes its top back including recognisable marks. Checks for covert handling and glimpses use the existing individual stealth observations. A witness who notices a suspicious motion learns no hidden face from that notice.

Use `help game` for [rules, NPC opponents and licensed games](Playing_Cards_Proposal.md#defining-a-game). `game actions` gives a personal prompt. `game watch` follows public choices nearby. A spectator sees who has locked a call but learns the total only when the dice are cast. Only the owner can inspect an active hand. A contested showdown reveals the hands still competing. A quote identifies the keeper, coin per counter, ante and maximum risk. The result shows each player's return. Only the payee sees their collection messages.

### Dice

`look` shows the face labels and identifies a set containing multiple dice. `roll` draws one independent result for each die in each held item, including stacks and the contents of a bundle. The command takes the count before moving the items so that a stack already on the table cannot add results.

Only a major success on `EvaluateDiceFairnessCheck` adds a fairness assessment to `evaluate`. It compares each label's chance with its chance on the same die with equal face weights. Repeated labels count together, so a die with two blanks can be fair. Multiplying every weight by the same positive factor leaves the assessment unchanged. The assessment names both favoured and disfavoured labels. An inconclusive check leaves the usual item information intact.

### Decoration ordering
Decoration ordering matters:
- non-negative priorities are applied before colour processing
- negative priorities are applied after colour processing in descending order

When adding a decorator component, choose a priority deliberately so its output composes cleanly with existing decorators.

## Containment, Inventory, and Location
### Equipment on characters
Looking at an animal shows its visible equipment, including saddles, bridles and collars. If no equipment is visible, the look omits the empty inventory sentence. This uses the same body lineage as `isanimal(character)`. Other characters retain their usual empty inventory description.

### Items are not only "in a room"
Items may be:
- directly in a cell
- held or worn by a body
- inside containers
- attached to belts or other items
- installed as doors or furniture-adjacent objects
- implanted or prosthetic
- connected into power or grid systems

Because of this, the item system exposes:
- `TrueLocations`
- `LocationLevelPerceivable`

In a RouteCell, a top-level item also has an exact longitudinal coordinate. `look`, local target discovery, item groups, stack merging, manipulation, illumination, heat, scent, audio, explosions, crime witnesses, and other ordinary local integrations must query from the viewer or source coordinate; they must not present every item in a ten-kilometre cell as nearby. Relative descriptions can identify an item as ahead or behind and show a localised distance where that helps the player.

Nested or hosted items inherit the position of their carrier, container, installation host, hitch cohort, or RoomScale vehicle exterior. The inherited coordinate is a presentation/integration projection and is not separately persisted on the nested item.

Visibility of a carried, implanted, prosthetic, or otherwise character-hosted item does not grant physical reach in a RouteCell. Commands that fill or spill from another character's possessions, attach or remove prosthetics, or connect external implants require the acting character and host to be `ColocatedWith` one another before inspecting or mutating hosted state. Delayed operations repeat that check when they commit.

- `ContainedIn`
- `InInventoryOf`
- deep and shallow item traversal helpers

The ordinary `look in` command exposes contents when a container is open or when a closed container is transparent. A closed opaque container must be opened first. Closed sheaths and liquid containers without the ordinary container transparency capability retain the normal closed-item refusal.

### Why this matters for component authors
Any component that changes where an item effectively "is" in the world needs to consider:
- location resolution
- movement
- morph and destruction transfer
- inventory change propagation

Vehicle exteriors are a special location bridge. The exterior remains an ordinary cell-visible `IGameItem`, but the linked `IVehicle` owns canonical location, occupancy, movement environment, and destruction state. An occupied exterior cannot be picked up or contained. An unoccupied `ItemScale` surface-water craft such as a surfboard may still be carried or stored on land through ordinary item rules, while its vehicle movement profile prevents driven, dragged, or tow-train exit traversal outside surface water. At a valid water surface, intact exteriors remain floating and visible occupants are presented through the vehicle's rider-style room line rather than as duplicate item output.

RoomScale vehicles keep compartment contents in persistent hosted cells while their single exterior projection moves. At an ordinary stop, or at an authored scheduled platform within tolerance, boarding uses transient exits mapped from access-point prototypes. A platform must present the docking and boarding state without adding a second exterior item; `embark` resolves that active docking directly, and `disembark` returns an occupant only through an open docking from the current compartment.

Propulsion presentation also belongs to the vehicle integration surface. `vehiclepropulsion` and `vehiclestatus` show the persisted active mode and supported modes; staff `vehicle show` adds formulas, rower slots, sampled wind, contributors, installed motors, resource candidates, and blockers. Oars and outboards decorate item evaluation with their efficiency/output configuration, but they do not claim that a whole vehicle is ready: readiness depends on occupancy, installation, condition, weather, and resources at the current vehicle.

Common examples:
- `IContainer`
- `IBelt` and `IBeltable`
- `IConnectable`
- `IDoor`
- `IHoldable`
- `IWearable`
- `IImplant`
- `IProsthetic`

Inventory output treats belted attachments as part of the wearer's equipment, not loose room contents. If the belt is covered, attached items such as scabbards should still appear in inventory with the same covered or partially covered marker style used by worn items rather than disappearing from the list. A belt attachment is nevertheless not directly worn for mechanics that depend on actual wear coverage, such as fracture immobilisation.

MXP links in inventory presentation must pass player-authored names and descriptions through attribute-value escaping. Covered and partially covered hints use the shared `MXPSend` path so apostrophes, quotation marks, angle brackets, ampersands, and embedded MXP control characters cannot alter the generated `SEND` attributes.

Telecommunications components are a special case of connected location behaviour:
- wired handsets may be physically present in a room or inventory while functionally depending on a connected telecom outlet
- a connected outlet can own the number and grid-service state that the handset presents to players
- cell towers project service to zones rather than directly to adjacent inventory or containment relationships
- linked telecommunications exchanges extend that integration one level further: staff link exchanges explicitly, and full-prefix dialling can route to directly linked area codes while still keeping same-prefix calls local

Connector-aware items often need to describe both sides of their integration:
- a component like a telephone may show the telecommunications grid it is attached to and the device it is physically plugged into
- telecommunications presentation should also expose exchange-level state that matters to play and operations, such as maximum rings before timeout, linked exchanges, signal coverage, and whether the current number is locally assigned or delegated through an endpoint
- fax-machine presentation should additionally expose consumable state and deferred work, such as current ink level, current paper reserves, and how many inbound faxes remain queued in memory
- a liquid pump may need to describe the source container, destination container, and power source all at once
- a battery-backed item may need to explain both its stored charge and the connector it uses to recharge

## Item Groups
### Purpose
Item groups exist to control room presentation when many similar items are present.

Instead of showing every item individually, a group can provide a form-based grouped description appropriate to the cell.

### Developer relevance
Item groups matter when:
- your new item type is likely to exist in large numbers
- room clutter would otherwise drown out important content
- you need controlled presentation for furniture-heavy or prop-heavy spaces

From the item side, the prototype simply references an `IGameItemGroup`. The grouping logic itself is separate from component behaviour.

## Skins
### Purpose
Skins provide presentation variation without duplicating item behaviour definitions.

An item skin can override:
- item name
- short description
- long description
- full description
- quality

### Developer relevance
Skins are important whenever:
- behaviour should stay constant but appearance should vary
- players or builders need cosmetic variants
- content should be customised without cloning behaviour-heavy item prototypes

When changing item presentation flows, remember that skins may override prototype text. Outfit-template displays show a selected skin beside the base prototype, and materialisation passes that skin through the normal item factory after compatibility and availability checks. This keeps institution, rank, livery, ceremonial, and mourning presentation visible without duplicating the base item's components, material, or wear behaviour.

Admins can request AI-assisted full-description override suggestions with `itemskin set suggestdesc [<optional extra context>]` while editing a skin. The generated prompt treats the skin as a variant rather than a new prototype: it passes the base item properties, effective short and long descriptions, skin-specific overrides, tags, existing full descriptions, and supported item-description markup to the configured description AI. The command is intentionally admin-only because it can incur external API cost.

## Health, Magic, and Other System Integrations
### Health integration
Items participate in the health system more directly than many engines would expect:
- `GameItem` has health strategy integration
- item components can act as corpses, medical tools, implants, prosthetics, breathing support, or treatment systems

This means item features often have consequences for:
- wound handling
- destruction
- surgery
- breathing
- body-state modelling

Breathing apparatus receives elapsed volumes at one atmosphere in world base fluid units. The lung consumer converts the race's configured litres-per-minute rate before calling `IProvideGasForBreathing`; rebreathers and filters must not multiply by time or convert units a second time. See [breathing rates and finite supplies](../Health/Health_Adjacencies_and_Items.md#breathing-rate-elapsed-time-and-finite-supplies) for startup timing, depletion policy and the intentional runtime duration correction.

The ordinary static item health strategy is demand-gated: it evaluates damage synchronously and reconciles persisted wounds during item login, but does not subscribe the item to a recurring heartbeat. Components that override item wound behaviour, and body-backed items such as corpses, retain their own periodic health semantics.

Generated remains are a special integration point:
- corpse and severed-bodypart components preserve the source body that created them
- presentation and medical logic should read anatomy and inventory from that stored source body rather than `OriginalCharacter.Body`
- this keeps corpse descriptions, butchery, replantation, transplants, resurrection clean-up, and similar workflows stable even if the character later changes form

### Magic integration
Items also integrate with magic through:
- item-owned effects and magic resources
- magic-aware item methods and persistence
- spell effects that can target items

Any new component that changes item descriptions, energy state, or visibility may end up interacting with spell effects and magic systems.

### FutureProg integration
Items and components can be discovered and manipulated through FutureProg-facing systems, while item prototypes can execute on-load progs and hold default register values.

Variable-driven items are a common integration point between item content and scripting.

Colour characteristic lookup names and their displayed colour text are distinct. Core stock secondary lookup names may include a qualifier such as `banana yellow (stock colour 284)` to disambiguate retained legacy identities; `ColourCharacteristicValue.GetValue`, basic and fancy descriptions still use the unchanged referenced Colour. Numeric characteristic selections continue to refer to the same IDs. Use quotes for spaces or punctuation in load arguments, for example `colour="banana yellow (stock colour 284)"`; hyphenated single-token values such as `colour=blue-green` also resolve without truncation. The stock general and numbered colour patterns are anchored so `finecolour` cannot be mistaken for `colour`. ItemSeeder preflight resolves exact names to numeric arguments and still rejects real ambiguity; the permissive runtime builder lookup is not a substitute for that validation.

The `wound(perceiver, type, amount|formula)` FutureProg overloads accept damageable items without body-bearing components as well as characters and body-backed items. Bodyless items receive damage with no bodypart so their normal item health strategy resolves it; the function returns true when damage dispatch succeeds, even when material resistance prevents a visible wound. Null or non-mortal perceivers and invalid damage types or formulas return false.

`exposetoliquid(item, liquidId, volume[, driedPercentage])` accepts numeric base-unit or unit-bearing text volumes. The optional percentage ranges from 0 to 100 and splits the supplied volume between normal fresh exposure and the liquid's configured dried residue; 0 preserves the original behaviour and 100 adds residue without wetting, flowing or filling. Dry requests fail without mutation when the liquid has no usable dried-residue definition.

Surface residue descriptions receive the seeded quantity token with its expected trailing space and render as separate description lines, avoiding joined output such as `somedried` or `and It is ...`.

Commodity piles participate in the same characteristic scripting surface once they have characteristic values. A FutureProg can call `loadcommodity(...)` to create the pile, then apply colour-like metadata with `setcharacteristic(item, definition, value)`. `characteristicvalue`, `characteristicid`, and item `.variables` read those commodity-owned values, and the description decorator renders values in stable definition-name order before the material/tag text.

Items now also expose ownership metadata to FutureProg. The item `owner` property can be null and, when present, currently surfaces character or clan owners. Item ownership helper functions support direct ownership checks, property-trust checks, clan-aware trust checks, and ownership mutation for individual items or deep item trees.

Deep ownership mutation follows the practical containment graph that builders and players care about rather than only a single container chain. The current scripting helpers walk the root item, nested container contents, sheath contents, and belted attachments so that claiming or clearing ownership can keep carried equipment sets consistent.

Outfit templates expose batch equipment creation through `loadoutfittemplate(number templateId, character target)` and `loadoutfittemplate(text templateName, character target)`, with overloads that add a text outfit-name override. Four-argument overloads add `loadArgs` after `outfitName`; pass blank text for `outfitName` to keep the template's normal name while still applying load arguments. Template-level load arguments are appended after each item's own load arguments so runtime calls can apply common variable values such as colour across the whole outfit. The function returns the normal created `outfit`. Scripts can iterate `outfit.items`; each `outfititem` exposes `item`, and the existing item `proto` dot returns the created item's prototype id. This keeps prototype inspection on the item scripting surface instead of adding a dedicated FutureProg outfit-template variable type.

Telecommunications items also expose scripting hooks through item and endpoint queries such as current phone number and shared-number policy, which allows crafting or project systems to assign, clear, or reconfigure telephone numbers at runtime. The same runtime scripting surface applies to cellular handsets and implant telephones, even though implant telephones present their user interaction through neural-interface status and command flows instead of direct room manipulation.

Readable book items expose a small scripting surface for dynamic document generation. `addprintedwriting(item, page, text, language, script, provenance)` creates a new immutable provenance-aware printed writing and attaches it to a book page, with an overload accepting colour and style text. `copywritingto(item, page, writing)` attaches an existing immutable writing reference to a book page without cloning the original row. `setbooktitle(item, title)` changes the live book title. These functions return false instead of mutating internals when the item is not a book, the page is invalid or torn, a language/script/colour/style cannot be resolved, or the page lacks capacity.

Printed writing has nullable authorship. A positive canonical `AuthorId` distinguishes archived handwriting from anonymous/printed provenance even when `Author` is null. Writing and drawings preserve raw author IDs, text and drawing metadata through NPC archival and copying. `ArchivedAuthor` (and writing's `ArchivedTrueAuthor`) supplies the historical display name without materializing a physical actor; live author caches are weak and check durable archival before reuse. Staff author-ID filters and `character.writings` use these stable IDs. Book prototype listings show live names, archived names, unresolved positive IDs, or configured printed provenance as appropriate. See [spell-owned lifecycle](../Magic/Spell_Owned_Lifecycle.md) for the archival boundary and its remaining acceptance limits.

Seals and measuring tools add a small player-facing command surface. `seal <target> with <stamp> [using <medium>]`, `break seal <target>`, `inspect seal <target>`, and `compare seal <sealed item> with <stamp|sealed item>` operate on `ISealStamp` and `ISealable`; ordinary read, write, draw, retitle, and open interactions break an intact seal before continuing only when the actor can manipulate the item. If the actor can see but cannot manipulate a sealed item, the access command reports the normal manipulation error and leaves the seal intact. `weigh <item> on <instrument>`, `measure <target> with <instrument>`, `calibrate <instrument>`, `calibrate <instrument> wrong <+/-amount|+/-percent>`, and `inspect calibration <instrument>` operate on `IMeasuringInstrument`.

Seal and calibration inspection uses existing appraisal-style skill evaluation rather than new check types. FutureProg item dots expose seal capability and state (`issealstamp`, `issealable`, `issealed`, `sealbroken`, `sealresidue`), seal metadata (`sealdesign`, `sealissuer`, `sealowner`, `sealclan`, `sealoffice`, `sealmaterial`, `sealmedium`, `sealingcharacterid`), and measurement state (`ismeasuringinstrument`, `measuringmode`, `calibrationbias`, `calibrationbiasispercent`, `calibrationdeliberate`, `usessincecalibration`).

Liquid ritual offerings use `libate <amount|all> from <container> at <focus> [(emote)]`. Both the source and focus must be manipulable, the source must be held and open, and rejected attempts do not consume liquid. A successful action emits the configured room emote, consumes the exact offered mixture, runs the success/oracle integrations, fires focus and witness events, and updates the receiver's full-description summary. Oracle text is private to the offerer; global announcements, crime, clan, religion, and scenario consequences are left to FutureProg/event consumers. An oil-lamp shrine presents and operates its `Lantern` state independently from its `OfferingReceiver` libation state.

Telephone presentation is not only textual state. For room-facing telephones and cellular phones, ringing is an audible output with an effective ring volume. Players adjust that through the ordinary `switch` command rather than a staff-only builder path: wired phones expose `quiet`, `normal`, and `loud`, while cellular phones also expose `silent`. Nearby rooms may hear ringing through ordinary audio-echo rules, but a silent cellular phone can still vibrate for the wearer if it is sitting inside a worn container. Implant telephones do not emit room audio and instead report ringing and connection progress through implant messaging.

The current signal-automation slice has its own presentation and integration rules:

- access readers decorate full descriptions with their credential role, power state, and canonical `access` syntax without revealing credentials
- successful and rejected authentication are visible interactions, but keypad failures do not disclose whether a near-miss was close to the code
- mounted access readers remain usable through the visible host surface even while the service housing is closed; configuration and wiring diagnostics still require service access
- self-target readers lock their selected sibling whenever they are inactive, unpowered, expired, or unresolved; multi-reader installations should combine normal signals through a microcontroller rather than compete for a direct sibling lock
- biometric allowlists present saved names and stable identity IDs to authorised electronics workers; keycard code lists are case-sensitive builder/programming data and are not shown by ordinary item descriptions
- `ComputerHost` decorates the full description with its switch state, power state, executable count, file count, how many storage devices, terminals, and network adapters are currently connected, and any hosted VPN networks it exposes for authenticated tunnelling
- `ComputerStorage` decorates the full description with whether it is mounted, how many stored executables it has, and how many files it contains
- `ComputerTerminal` decorates the full description with its switch state, power state, and the currently connected host if any
- `NetworkAdapter` decorates the full description with its switch state, power state, connected host, attached telecommunications grid, canonical published address, stable device id, access route summary, and whether it is currently network-ready
- `NetworkSwitch` decorates the full description with its switch state, power state, upstream transport source, attached telecommunications grid, and how many downstream ports are currently occupied
- `WirelessModem` decorates the full description with its switch state, power state, connected host, current cellular-coverage source, canonical published address, stable device id, access route summary, and whether it is currently network-ready
- `PushButton` decorates the full description to show the selectable keyword and whether it is currently active
- `ToggleSwitch` decorates short and full descriptions to show whether it is currently on or off
- `MotionSensor` decorates the full description to show whether it is currently active plus the movement mode and minimum size it watches for
- `LightSensor` decorates the full description to show its current illumination reading, switch state, power state, and emitted signal value
- `RainSensor` decorates the full description to show its current precipitation reading, switch state, power state, and emitted signal value
- `TemperatureSensor` decorates the full description to show its current ambient temperature reading, switch state, power state, and emitted signal value
- `TimerSensor` decorates the full description to show its active and inactive values, its cycle timings, and which phase it is currently in
- `Keypad` decorates the full description to show that it accepts `select <item> <digits>`, along with its switch, power, and active state
- `FileSignalGenerator` decorates the full description to show its switch state, power state, designated signal file, and currently emitted numeric value
- `Microcontroller` decorates the full description with its current on/off state and numeric output value
- `AutomationMountHost` decorates the full description with named bay state and whether the host is presently serviceable through its sibling `AutomationHousing` access path
- `SignalCableSegment` decorates the full description with whether it is routed, which source endpoint it mirrors, and which exit hop it currently spans
- `AutomationHousing` decorates the full description with whether the housing is sealed or open for service, and when open it lists the concealed automation items inside
- `SignalLight` and `ElectronicLock` reuse the existing light and lock presentation behaviour, but now integrate with sibling signal sources resolved through stable local identifiers plus explicit endpoint keys
- `ElectronicDoor` is its own door component family on the shared internal door base, adds control-state detail to the full description, and emits automatic open or close emotes when the commanded state changes
- `RelaySwitch` primarily presents through electrical inspection because its important state is whether its signal-controlled relay is currently closed and therefore producing power
- `AlarmSiren` decorates short and full descriptions to show whether it is sounding, and integrates audible room output with sibling signal sources plus power state
- `component show` output for signal-driven sinks should present the bound local source endpoint, not just the component family, so future multi-port source families stay understandable
- the current slice is not purely same-item any more, but the external graph is still intentionally modest: presentation should explain mounted modules and one-hop cable segments without implying a full arbitrary wiring network
- the live `electrical` and `programming` verbs are now part of the player-facing integration surface for these items, and their staged begin/continue/success/failure output should be authored through configurable static strings rather than embedded per-component prose
- `programming help` should mirror the normal `prog help` structure, but filtered to the computer-safe subset so the player-facing language reference stays aligned with the actual compiler/runtime surface
- `programming terminal status` is now part of that player-facing integration surface as well, because it is how players see which powered host they are currently connected to, whether they are editing the host itself or one mounted storage device, and whether the session currently has any temporary tunnel routes active
- `programming apps` and `programming app <name>` are now part of that same integration surface, because built-in host applications are no longer just catalog entries; they are visible and executable on the connected powered host
- `programming network` is now part of that same integration surface for administrators, because shared hosted domains, shared `user@domain` accounts, and exposed VPN gateway networks are configured against the live connected host rather than as a separate builder-only subsystem
- `programming mail` is now part of that same integration surface for administrators, because host mail-service enablement, hosted-domain bindings, and mail-account management are configured against the live connected host rather than as a separate builder-only subsystem
- `programming boards` is now part of that same integration surface for administrators, because board-service enablement and hosted-board exposure are configured against the live connected host rather than as a separate builder-only subsystem
- `programming ftp` is now part of that same integration surface for administrators, because FTP enablement, FTP-account management, and public-file publishing are configured against the live connected host or selected storage owner rather than as a separate builder-only subsystem
- `programming item <item> file ...` is now part of that same integration surface for automation authors, because file-backed signal generators are edited and published directly on the live item rather than through a separate builder-only file tool
- `type` is now part of that same player-facing integration surface, because it is how players submit text to a terminal session and how terminal programs waiting on `UserInput()` receive and resume from that text
- `programming processes` should clearly distinguish timed `Sleep` waits from terminal `UserInput()` waits and host-signal `WaitSignal()` waits so interactive and event-driven program state is visible to players and builders
- signal-wait presentation should use parent-item / component notation rather than raw ids, and it should make it clear that the current v1 `WaitSignal()` implementation is waiting on a signal source component on the real execution host item
- the current shipped built-in applications are `SysMon`, `FileManager`, `Directory`, `Mail`, `FTP`, and `Boards`
- `SysMon` presentation is explicitly terminal-session oriented: it writes a diagnostics report to the connected terminal session covering host power and storage state, connected terminals and storage devices, network adapters, hosted VPN networks, active session tunnels, running processes, and accessible local signal sources and sinks
- `FileManager` presentation is likewise terminal-session oriented: it opens with a file-target overview, then continues as a foreground `UserInput()`-driven session where `type` commands list, show, edit, write, append, delete, copy, and retarget files across the host and mounted storage devices
- component-backed file owners such as `FileSignalGenerator` should present through `FileManager` and `FTP` using parent-item / component notation rather than raw ids, so players understand that they are editing a subordinate device file rather than the host root file system
- `type edit <file>` should feel like ordinary in-game document editing rather than a bespoke terminal mini-language: it hands off to the normal multiline editor, preserves the file's current text as recalled content, and uses the editor's existing `@` submit and `*cancel` flows
- `Directory` presentation is terminal-session oriented in a lighter-weight way: it opens with a local host summary and then continues as a foreground `UserInput()`-driven session where `type` commands browse built-in services, mounted storage devices, connected terminals, and local network adapters, list reachable telecom-backed hosts with `hosts`, inspect one with `show <host>`, inspect its advertised remote services with `services <host>`, and manage tunnel state through `routes`, `gateways`, `tunnel connect ...`, and `tunnel disconnect ...`
- `Directory` and `SysMon` should present network discovery in terms of canonical address, stable device id, base access-route summary, and active session tunnels so players understand whether a host is public, exchange-local, or VPN-scoped without having to infer it from topology alone
- that access-route presentation is also the current UX guardrail against clutter: devices on unrelated private exchange subnets or VPNs should simply not appear as reachable remote hosts, rather than appearing as unusable noise in a global directory listing
- authorised tunnelling and VPN login are now part of that same presentation model: when a session gains a temporary tunnel route it should become visible in `Directory`, `SysMon`, and terminal status rather than silently changing discovery behaviour
- future hacking flows should build on that same presentation model by making newly granted or stolen temporary route memberships visible when they are gained, rather than replacing the existing host and adapter diagnostics
- `Mail` presentation is also terminal-session oriented: it opens with login guidance, then continues as a foreground `UserInput()`-driven client where `type` commands authenticate, browse mailbox state, read and delete entries, and compose drafts using the normal multiline editor for the message body
- `Boards` presentation is terminal-session oriented in the same family: it opens with reachable-host guidance, then continues as a foreground `UserInput()`-driven client where `type` commands select a board-service host, authenticate with a shared `user@domain` identity, browse hosted boards, read posts, and compose new posts using the normal multiline editor for the post body
- `FTP` presentation is terminal-session oriented in a more operations-focused way: it opens with reachable-host guidance, then continues as a foreground `UserInput()`-driven client where `type` commands open a remote host, inspect reachable public files anonymously, and optionally log in for full host or mounted-storage file manipulation
- `FileManager` now also has a lighter-weight public-network presentation path for reachable hosts: `type list public <host>`, `type show public <host> <file>`, and `type copy public <host> <file>` should feel like ordinary file browsing rather than like a separate remote-login shell
- remote-directory presentation should now show `Mail`, `FTP`, and `Boards` when a reachable host has those network services enabled and actually configured, including domain detail for mail, public-file-count detail for FTP, and hosted-board detail for Boards rather than only the bare service name; `Messenger` should still stay hidden until it really ships
- abject failure on electrical work is also part of the presentation layer because it must produce a visible shock emote and corresponding damage feedback
- `AutomationHousing` is now the dedicated housing or junction presentation family, and because it is itself the lockable-container capability, it deliberately layers on ordinary container/openable/lockable item presentation rather than replacing it
- those housings should be presented as ordinary openable service panels on the parent item, reached through normal `open` / `close` subtargets rather than bespoke verbs
- ordinary `look` output for signal-driven items should emphasize physical state and serviceability; live control-signal and binding diagnostics should be presented by `electrical` inspection instead
- player-facing automation and programming diagnostics should prefer parent item keywords and `item@component` notation where needed, rather than exposing raw component ids
- `electrical` inspection should now explicitly present controller input bindings, cable mirror routes, nearby routed cable segments where they are relevant to the inspected item, current signal values, switch and power state where relevant, and whether each upstream dependency is currently resolved or broken
- for file-backed signal generators, `electrical` and `programming` inspection should also present the designated signal file name, current parse status, and whether that file is anonymously published for remote file access
- mounted modules should resolve and present nearby signal sources through the spatial context of their mount host rather than behaving like disconnected pocket items
- motion-driven automation presentation should assume that `IImmwalkEffect` administrators do not participate in witnessed movement signalling; that is a runtime rule, not a content bug

## Real Example: Container as Presentation + Integration
The container implementation is a strong example because it touches both presentation and system integration.

Presentation:
- adds full-description detail about openness and fullness
- contributes contents lists
- exposes lock information

Integration:
- manages contained items and lock items
- affects weight and buoyancy
- handles morph and destruction transfer
- changes what items are shallowly accessible

It is a good reference whenever a new component needs to both change behaviour and explain that behaviour to players.

## Special-Case Components
Read-only framework components such as `Holdable` still participate in presentation and integration even though they are not ordinary builder-authored component types.

They are important because they establish foundational assumptions:
- whether an item can be picked up
- whether the item should fall
- whether inventory-oriented commands are even meaningful

When troubleshooting strange item behaviour, always verify whether one of these framework-level components is part of the composition.

## Guidance for New Work
- If a feature changes what a player should understand about an item, consider description decoration.
- If a feature changes where the item functionally exists, consider location-level behaviour and movement.
- If a feature is mostly about room clutter and presentation, consider item groups before inventing bespoke logic.
- If a feature is cosmetic-only, consider skins before cloning prototypes.
- If a feature touches health, magic, or scripted behaviour, document the integration explicitly rather than treating it as incidental.
- If a feature represents a networked device, decide what description state players need to see: power, number, grid membership, signal coverage, off-hook state, ringing state, and connected peers are all presentation concerns rather than purely backend details.
- If a feature owns a subordinate runtime object such as a grid, document what happens when that subordinate object fails to load. Creator-backed grids now recreate and reinitialise themselves instead of leaving the parent item in a broken null-grid state.
- If a feature is part of the current signal-automation slice, document both the physical control surface players interact with and the sibling signal dependency that drives the response.

## Thermal Source Presentation and Integration
Thermal-source items are both presentation features and simulation features.

Presentation:
- active thermal sources decorate their descriptions with an active-state addendum
- inactive steady-state sources decorate with an inactive-state addendum
- switchable steady-state sources also emit on/off emotes when their operating state changes

Integration:
- room temperature now reads active thermal items directly rather than requiring a bespoke room effect
- ambient thermal contribution only matters in indoor contexts, but proximity contribution always matters
- because the aggregation walks deep room items and characters' external items, worn or carried thermal props can still influence nearby targets
- thermal output stacks across multiple active sources
- cross-layer proximity uses the existing `VeryDistant` band rather than inventing a thermal-only distance rule

The strongest reference case is the new heater/cooler family:
- electric items integrate with the power system through `IConsumePower`
- fuel-fed items integrate with connectable fuel infrastructure through `IConnectable`, `ILiquidContainer`, and `IGasSupply`
- consumable items integrate with timed-burn lifecycle and optional replacement-item morph-like behaviour
- solid-fuel items integrate with normal item containment and tagged-content workflows

## Vehicle Cover And Projectile Integration

Physical ranged attacks against a vehicle occupant resolve the strongest applicable cover between the character's ordinary cover effect and the occupant slot's directional vehicle cover. Ammunition, thrown weapons, power-pack projectiles, and ranged natural attacks all use that shared result.

When vehicle cover intercepts an attack, the exterior item is the visible cover provider for messaging only. The projectile does not call the exterior item's wound or damage path in this combat slice; boats are not damaged or capsized by occupant-directed attacks. Same-vehicle attackers bypass their own vehicle's cover, and aquatic hull assaults ignore ranged cover because they resolve an occupant stability effect rather than a projectile interception.

## Historical Equipment Presentation and Integration

- Lockable tills continue to present as shop cash drawers, with lock state layered into the full description and locked selection producing a direct error.
- Restricted containers use their ordinary container presentation; their allowed and blocked functional tags are builder metadata rather than player-visible item taxonomy.
- Attached bayonets remain separate perceivable items. The musket reports attachment state through its existing attachment presentation, while combat uses the bayonet item's own melee profile.
- Tool-spanned crossbows emit the authored ready emote with the selected inventory tool and preserve their ordinary ranged-weapon timing, stamina, and evaluation text.
- Riding and hitch gear should be described through the physical item and its wearable/armour/container decorators; functional roles must not replace source-faithful material, capacity, or appearance text.

## Instruments, Signals, and Standards Presentation

- Instrument output is an ordinary local emote plus spatial audio. The sustained tick retains the initial quality result but does not expose a numeric roll unless a game chooses to do so through hooks.
- Attempting to start a second sustained performance reports that the character is already playing another instrument; players must use `stop playing` before switching instruments.
- A failed named signal is audible as a garbled call; distant listeners do not learn the attempted pattern. Successful calls use the configured named output.
- Planted standards gain a short-description marker. Full inspection shows custody, planted state, and capture count; identity, design, and association require recognition or administrator access.
- The standard component exposes stable hooks and FutureProg queries for announcements, scoring, quests, NPC reactions, surrender, prize law, and later morale systems. Those integrations must decide their own policy and must not infer legal ownership transfer from capture custody.

## Restaurant Service Presentation

Restaurant delivery presents the outermost real item at the named recipient's designated table: a plated dish remains visibly on its plate in the table container, while takeaway can arrive in a carton and one or more restaurant-wide outer bags. The contained meal remains part of ordinary item inspection and weight behaviour. The server's native table placement is silent when the restaurant serving emote is present, so observers see the venue's narration once rather than a duplicate placement message. Empty serving containers can be cleared only from a designated table and only after their contents are gone; an employed server visibly gets all eligible items, bundles compatible ones, carries them to the kitchen, and unbundles them into servingware storage or, if unavailable/full, onto the kitchen floor. Chef start/open/plate/ready and server serve/clear/return events each produce an observable emote, with restaurant-level templates allowing the venue's own service voice. Menu and bill presentation uses the shop currency and identifies orderer, recipient, service state, paid amount, and outstanding amount so ordering for another participant does not obscure the actual debtor. A fully paid table can be visibly closed to new orders while its existing service completes.

## Modern Appliance Presentation and Integration

Refrigeration is intentionally an environmental simulation rather than a visible freshness-number overlay. Players interact with ordinary container doors and power infrastructure; builders see the four authored rates and the morph-sensitivity flag. Always-open display refrigerators retain ordinary open-container presentation. Implant refrigerators follow the implant's powered/function state without exposing a separate switch.

Dryers use normal open/close and switch commands. A running dryer must be closed, powered, and on; opening it visibly performs the ordinary door interaction and leaves it switched off. Accelerated evaporation continues through the existing surface-liquid state, including residue production, and applies to nested contents. Refrigerators do not alter surface-liquid evaporation.

Power banks present through existing connect/disconnect and power behaviour. Their connector direction determines whether a cable supplies charging input or exposes stored output. Simultaneous operation is valid, but consumer availability still reflects output wattage and stored energy. Save/load restores charge before normal connection finalisation so restored consumers cannot receive fictional unlimited passthrough power.

## Typed FutureProg Characteristics

Item characteristic functions accept resolved characteristic definitions alongside the existing ID/name selectors. `setcharacteristic` accepts every combination of definition object/ID/name and value object/ID/name, validates membership, and scopes text value names to the definition. `getcharacteristicvalue` returns a typed value; the existing `characteristicvalue` and `characteristicid` retain text/number results. Typed `getcharacteristic` and `getrealcharacteristic` continue to return description text using their established perceiver semantics. Random setters also accept a typed definition and bound forced-change retries.

`toitemprototype`, `tooutfittemplate`, `totag`, `togrid`, and the characteristic conversions provide consistent `To` entry points alongside existing short names. Item persistence and component ownership are unchanged. See [Reference Conversion Functions](../Core/FutureProg_Type_System.md#reference-conversion-functions) for signatures, null behavior and examples.

## Psychic presentation

`psychometry <item>` presents recorded history with graded detail and identifies mixed provenance explicitly. `PsychometricImpressions(owner)` is the gated FutureProg text query. Telekinesis respects visible local reach, mass, custody, containers, locks and anchoring; it exposes get/move/open/close rather than unrestricted tool use.

## Telekinetic component manipulation

Telekinesis uses existing switchable, selectable, openable, item-container and liquid-container contracts after checking local reach, planar interaction, custody, access, mass and wards on each endpoint. It supports switch/select, empty, pour/fill and put in addition to get/move/open/close. Closed or locked vessels and component-specific denials remain authoritative. Liquid transfer is bounded by actual contents and destination capacity; item-container overflow follows its normal emptying rules. See [Psychic Powers](../Magic/Psychic_Powers_Impressions_and_Witness_Memory.md) for syntax and limits.

## Manual FutureProg item values

Manual prog and register values use the [shared argument resolver](../Core/FutureProg_Type_System.md#shared-manual-argument-resolution). Item targets keep normal targeting; outfits and outfit items resolve within a specified character, and effects/traps resolve within their owner. Liquid-mixture input creates a standalone measured value without changing an item. Computer execution uses the same balanced argument reader, including empty text and containers. These changes do not alter item or effect persistence.


## Magical substance integration

Liquids, consumable items, inhalers and incense fuel can bind magical substances. Surface transfer preserves spent/suppressed charge; ordinary container storage is not magical contact. See [Magical Substances](../Magic/Magical_Substances.md) for dose units and builder workflows.


## Created meals, drink fills and Hovering Light

Created food uses ordinary bite presentation, native eating and active needs; fractional/zero saved remainders survive reload without restoration. Hovering Light is a lit native wearable object on the recipient's configured profile and contributes to real recipient illumination. It remains independent of foreign worn equipment; expiry uses exact ownership rather than removing a whole inventory layer. Created water/wine fill an existing accessible open drink container and preserve its existing constituents. Incompatible recipes refuse instead of changing old contents. They remain ordinary drink/transfer/save quantities with no magical expiry.


## Wearable fit inspection and progs

Look and evaluate describe a sizing-enabled garment's saved fitting and whether it fits the viewer. `consider <individual>` already reports native height and weight; these are the measurements used by native measurement fitting. When sizing is enabled, an optional `DefaultWearableScalarSizeProg` adds the setting-specific scalar garment size; the worldfile import binds its source-compatible prog here. Shop listings summarise actual stocked fits, and ordinary item previews show the exact garment's fit without sizing it.

FutureProg exposes `wearablefitstate(item)` plus `wearablefitscalar`, `wearablefitheight` and `wearablefitweight` (base units). `wearablefit(item)` returns a portable snapshot string. `setwearablefit(item, character)` captures the item's configured fitting for that individual; the text overload accepts a snapshot or explicit fit, and `setwearablefitscalar(item, number)` assigns a scalar directly. `wearablefits(item, character)` tests fitting without changing it. Non-wearables return empty text/zero/false as appropriate. These setters alter fitting only; they do not move, equip, repair or change item mass.


`purchaseitemdelivery(buyer, seller, item, sourceRoom, currency, price, fit)` is a trusted service primitive for a concrete native wearable held directly in an ordinary stock room. It prepares exact cash and room delivery together, validates physical bodies and unchanged stock, then publishes payment, fit and item placement before notifications. Nonnegative zero-price service is supported. The calling prog owns ticket/depot permissions; this function does not grant access to stock rooms or discover items. The Armageddon tailoring collection progs use it to avoid charging for failed delivery or charging again on a ticket retry.
