---
slug: new-player-onboarding
category: Characters and bodies
summary: Build a first login with character introductions, starting roles and equipment, contextual hints and player help. Run a peaceful outfitting shop and send each entrant to their chosen starting place with COMMENCE.
---

# New player onboarding

Onboarding takes a character from an approved application to their first independent action in the world. Decide what the player needs to know **before choosing**, what the character needs to **receive once**, and what the player should be able to **look up later**. Those decisions belong to different parts of the engine. A player who skips the introduction or turns off hints should still have their starting possessions and know how to enter play.

## What happens at startup

| When | What the builder controls |
| --- | --- |
| During the application | Role and starting-location blurbs explain what the applicant is choosing. Availability progs take a chargen and can run repeatedly. Use them to answer eligibility questions. |
| When the character is created | The engine retains selected roles, sets the initial room and applies role benefits such as clan membership. A character at this point can have a guild rank before ever entering its hall. |
| On first login, before entering the room | An eligible **intro template** presents timed text to this player. They can read it or skip it. |
| On first entry | The selected starting-location entry's optional **commencement prog** receives the live character. Use it for an outfit or a personal welcome. After it returns, the engine issues any money granted by the selected roles. An entry without a prog issues the allowance at the same point. The engine looks up the entry by its role, even if several entries use the same room. |
| Once the character can act | The room description, shops, helpfiles and local commands are available. A **command hook** can let the player choose when to leave. New player hints are delivered separately over time. |

A game can send someone straight to a furnished home with an issued kit. A pre-game outfitter is useful when the player should choose their own equipment, learn how shopping works, or finish reading before entering a roleplay scene. The outfitter is an ordinary part of the game world designated **out of character (OOC)** by the builders. Items bought and money spent there are real and persist when the character leaves.

## Starting roles, money and equipment

A **StartingLocation** role records which starting place the player selected. Other roles can describe a profession, family, education or story. Put a benefit on the choice that justifies it. A guild pilot may start as a guild member whichever town they enter. A passenger arriving at the same landing need not join that guild. Use a separate StartingLocation role for each destination and tell applicants what each choice grants. [Playable peoples and character creation](Character_Creation_Builder_Workflows.md#roles-entitlements-and-starting-places)

| Starting benefit | How to provide it |
| --- | --- |
| Clan membership | While editing the appropriate role, use `role set clan <clan> rank <rank>`. Then use `role set clan <clan> paygrade <paygrade>` or `role set clan <clan> appointment <appointment>` where appropriate. The rank establishes membership. If several selected roles grant the same clan, the character gets one membership with the highest granted rank, compatible paygrade and combined appointments. A paygrade establishes an entitlement to clan pay. It does not put spending money in the character's hand for the shop. |
| Traits and merits | Use `role set trait <trait> <amount>` for a starting adjustment, append `boost` to adjust only an existing trait, and use `role set merit <merit>` to toggle a grant. Inspect the result with `role show <role>`. |
| Spending money | Use `role set currency <currency> <amount>` on each paying role. At approval, the engine adds grants in each currency across the selected roles. After the commencement prog has equipped the character, the engine first tries an accessible matching coin pile, then a carried or worn container, then a free hand. If the full amount will not fit, it stays pending. Open a suitable bag or free a hand and use `claimallowance`. Match the shop currency and use an amount its coins can represent. |
| Equipment | For fixed issue, use a current item prototype and an outfit template. The template loader assigns personal ownership and attempts worn, held or packed placement. For player choice, issue money and stock a shop. The two approaches combine well when every character needs basic clothing but tools vary by occupation. [Issue a starting outfit](FutureProg_Builder_Guide.md#issue-a-starting-outfit) |

## Intro templates

An intro template is a private sequence of text echoes presented on first login. Give each template a Boolean filter accepting a **toon** (the type shared by chargen and character), a resolution priority, and at least one echo. A new template starts with an always-false filter. The engine picks **one** eligible nonempty template, highest priority first. Give a general welcome a low priority and a specialised introduction a higher one. Include any essential general information in the specialised version too.

Each echo's delay is a positive number of **real seconds before that echo appears**, including the first. Keep the first delay short. The player can type `skip` to enter early, `begin` to proceed at the end, or `quit` to return to the menu. The introduction menu also accepts `commence` as a synonym for entering the game. At that point the player enters the configured first room. Later, typing the same word **inside the outfitting room** reaches the room hook. Skipping the text still runs the commencement prog and delivers the role allowance.

Senior Admins use `introtemplate list`, `show <name>`, `new <name>`, `edit <name>`, `clone <source> <new name>` and `close`. While editing, use `set prog <filter>` and `set priority <number>`. Use `set echo add <seconds> [<text>]` to append, `set echo text <number> [<text>]` to rewrite, `set echo delay <number> <seconds>` to retime, and `set echo swap <a> <b>` or `set echo remove <number>` to rearrange. Echo numbers start at one. Omitting the text on add or edit opens the multiline editor.

## Hints and helpfiles

A **hint** gives an active player a short prompt when a Boolean(character) filter matches. A new hint starts disabled by its always-false filter, at priority zero, with repeats off. The engine checks about once a real minute. It waits at least fifteen real minutes from the character's first eligible hint check or the last hint shown, picks the highest eligible priority, and chooses randomly among ties. Nonrepeatable hints are remembered per character. A high-priority repeating hint that stays eligible can crowd out everything below it. Players can toggle hints with `set hints`.

The optional **New Player Hints** package in Kickstart is offered only when there are no hints installed. It starts with finding help, looking around, moving, talking and handling items. Later hints introduce skills, roleplay, work, travel and optional services. Each stock hint runs once per character, starting at priority 10000 and counting down. To put a local hint ahead of the stock sequence, give it a higher priority and a filter that matches only where it is useful. Rerunning Kickstart leaves existing hints alone.

Use `newplayerhint new` to write the text, `newplayerhint set filter <prog>` to choose the audience, `newplayerhint set priority <number>` to order it, and `newplayerhint set repeat` to toggle repetition. Use `newplayerhint list` and `newplayerhint show <id>` to review the set. The filter defines the audience, so scope location-specific advice to that location. A quick shopper may finish before the first hint is due.

A **helpfile** is available when the player asks. Give important instructions a short, discoverable topic, a useful tagline, and search keywords. `hedit prog` can restrict the whole topic and `hedit extra add <topic> <prog>` can add audience-specific paragraphs. Keep the basic exit instructions visible to everyone. Put the exact help command in the room description. For help authoring and physical/remote boards, see the [boards and helpfiles builder guide](Boards_and_Helpfiles_Builder_Guide.md).

## Worked example: the Reedbank outfitter

The applicant chooses **Ferry Landing** or **Caravan Yard**. Both choices initially place them in the same peaceful outfitting room. They receive 30 base units of Harbour Coin, choose supplies and type `commence` to arrive at the landing or yard. Unspent coins and purchased goods go with them. This example treats the balance as a genuine starting allowance.

### Prepare the rooms and stock the shop

Build three playable rooms with ground-level destinations. In each room assign its corresponding stable key with `room set uniquename`: **reedbank_outfitter**, **reedbank_landing** and **reedbank_yard**. If you want a separate clothing shop and tool shop, add adjacent retail rooms and tell players to return to the outfitter to commence. Keep the OOC rooms off the ordinary IC walking routes. Stand in each OOC room and use `peace permanent` to prevent ordinary combat engagement. Peace is a room combat rule. Trading, dropping goods and normal item handling still operate there. [Room building](Room_Building_Builder_Guide.md) · [Peace and combat](Combat_and_Arenas_Builder_Guide.md)

In the outfitter, describe a counter with coats and travel supplies and end the room description with a line the player can act on: “This is an out-of-character outfitting room. Type LIST to see prices, BUY to purchase, HELP OUTFITTING for instructions, and COMMENCE when you are ready to enter play.”

Stand at the counter and create a permanent shop in your Harbour Coin economic zone. Substitute your own zone, current coat prototype and a price in that currency. Set a price the allowance covers **after sales tax**. Provide several units or enable reordering so the first arrival doesn't empty the shop for the second.

```text
shop create "Reedbank Outfitter" <economic-zone>
shop merch new coat <coat-prototype> <price>
shop merch close
item load <coat-prototype>
shop stock coat
```

Repeat for a bag and travel supplies. A physical till is optional. If the outfitter is meant to sell only, keep merchandise buying disabled so characters cannot sell issued equipment back for extra starting cash. A player uses `count`, `list`, `buy coat` and `inventory`. [Shop setup, stock and reordering](Shop_and_Banking_Builder_Guide.md#reorder-automatically-after-a-sale)

### Give the player a choice and fund it once

Create two distinct public starting-location roles. New roles start with an always-false availability filter. Use the installed `AlwaysTrue` prog for both public choices, or supply your own Boolean(chargen) eligibility progs. Record the role names exactly as authored for use in the routing prog.

```text
role new StartingLocation Reedbank Ferry Arrival
role set prog AlwaysTrue
role set currency "Harbour Coin" 30 pennies
role close
role new StartingLocation Reedbank Caravan Arrival
role set prog AlwaysTrue
role set currency "Harbour Coin" 30 pennies
role close
```

Here a penny is the base unit of Harbour Coin. Substitute an amount recognised by your currency. The applicant chooses exactly one of these two roles, so receives one allowance. Other selected paying roles can add to it.

The engine tells the character where the coins went. If your commencement prog issues an open bag, the coins can arrive inside it even with both hands occupied. A pending balance survives logout and restart. For an existing world, remove any duplicate `givecurrency` stipend from your commencement prog before enabling the role payment for new applicants.

Use the starting-location editor to assign both entries to the outfitter. For each `add`, enter a blurb explaining the **eventual destination** and the shared outfitting stop. Submit the editor with `@` on its own line.

```text
chargen edit StartingLocationPicker
chargen set location add "Ferry Landing" "Reedbank Ferry Arrival" reedbank_outfitter
chargen set location add "Caravan Yard" "Reedbank Caravan Arrival" reedbank_outfitter
chargen show
chargen close
```

### Write a private welcome and a lasting help topic

Create **IsReedbankEntrant(candidate toon) → Boolean**. Use the parameter name `candidate` when editing the prog. This filter can select either Reedbank arrival without showing the text to entrants elsewhere.

```futureprog
return @candidate.roles.any(r, @r.name == "Reedbank Ferry Arrival" or @r.name == "Reedbank Caravan Arrival")
```

```text
introtemplate new Reedbank Arrival
introtemplate set echo add 1 Your first stop is the Reedbank outfitter. You may take your time here before entering play.
introtemplate set echo add 6 You can buy clothing and travel supplies, then type COMMENCE at the counter to travel to the starting place you chose.
introtemplate set priority 10
introtemplate set prog IsReedbankEntrant
introtemplate show
introtemplate close
hedit new outfitting GettingStarted Equipment Choosing your first supplies
```

In the helpfile editor enter: “Use COUNT to check your allowance and LIST at the counter to see what you can afford. BUY COAT buys a coat. Check INVENTORY before leaving. When you have what you need, stand at the outfitting counter and type COMMENCE. You keep any coins you have left.” Then use `hedit keywords outfitting outfitting supplies shopping commence`. The player can now type `help outfitting` immediately or revisit it later.

For players who linger, create **AtReedbankCounter(ch character) → Boolean** with the following body. Create a hint with `newplayerhint new`, enter “Finished shopping? Type COMMENCE at the counter. HELP OUTFITTING lists the buying commands.” Then enter `newplayerhint set filter AtReedbankCounter` and `newplayerhint set priority 10001`. Leave repeats off.

```futureprog
return not(isnull(@ch.location)) and @ch.location == locationbyuniquename("reedbank_outfitter")
```

### Make COMMENCE route the character

Create `prog edit newevent CommandInput ReedbankCommence`. The generated Void prog receives `ch`, `thing`, `command` and `args`. Enter the body with `prog set text`. It acts only on the PC who typed the verb. If a role or destination is misconfigured, the character stays at the counter and can ask for help.

```futureprog
if (not(@ch.pc) or isnull(@ch.location) or @ch.location != locationbyuniquename("reedbank_outfitter"))
  return
end if
if (@args.count > 0)
  send(@ch, "Type COMMENCE on its own when you are ready to leave.")
  return
end if
var ferry = @ch.roles.any(r, @r.name == "Reedbank Ferry Arrival")
var caravan = @ch.roles.any(r, @r.name == "Reedbank Caravan Arrival")
if (@ferry == @caravan)
  send(@ch, "Your destination is unclear. Please ask staff at the outfitting counter.")
  return
end if
var destination = locationbyuniquename("reedbank_landing")
if (@caravan)
  destination = locationbyuniquename("reedbank_yard")
end if
if (isnull(@destination))
  send(@ch, "Your arrival room is unavailable. Please ask staff for help.")
  return
end if
if (not(teleport(@ch, @destination)))
  send(@ch, "You could not travel to your starting place. Please ask staff for help.")
  return
end if
send(@ch, "You have entered play. Type LOOK to see your surroundings.")
```

Stand **at the outfitting counter** and install the hook there.

```text
hook create ReedbankDeparture ReedbankCommence CommandInput commence
hook install here ReedbankDeparture
```

The hook belongs to the room, so the verb is available to a player shopping there and disappears when they leave. `teleport` moves the character with their carried possessions. Both destinations in this example accept the ground layer. There is no payment on departure. This also lets someone disconnect while comparing coats and finish shopping on a later login. If you rename a role or change a room key, update the filters and routing prog together. [Room-local command hooks](Events_Hooks_and_Scripted_Interactions_Builder_Guide.md#where-to-install-a-hook)

## Other onboarding choices from LabMUD

### Give different roles different accounts of the same opening

LabMUD's **First Wave** template gives everyone a possible introduction to waking in an unfamiliar place. Its `AlwaysTrue` filter and priority 1 make it a fallback. Twelve priority-2 templates give members of the Black and White clans their own perspectives. Their filters check the selected pawn, knight, bishop, rook, queen or king **role**. For example, **Black Pawn** (`IsBlackPawn`) begins with confused awareness, while **White Queen** (`IsWhiteQueen`) opens from the perspective of someone already awake. The player sees the one appropriate introduction. These are separate from anything Savannah says after entry.

In the November 2026 LabMUD snapshot, First Wave has nine echoes spanning 87 seconds. Black Pawn has fourteen over 151 seconds, and White Queen has sixteen over 192 seconds. Use `introtemplate show "First Wave"` in that world to see how the author paced the text. In your own world, start with one fallback and one more specific filter. Give the player the same opportunity to skip either sequence. Use your own role records in the filters.

### Play a shared introduction in the room

Savannah's Black Clan presentation takes place **after entry**. The prog sends spoken lines to the room in a specified language and accent, so other occupants can hear them. It schedules the next stage, varies some lines by role and checks whether the original listener is still present. A room register named `isvideoplaying` prevents overlapping introductions. A departing listener is told how to request the introduction again.

Use this pattern for an optional briefing, projection or NPC address that characters can experience together. Decide what happens when a second person walks in halfway through and how they can hear the beginning later. Give players an independent way to find the outfit instructions and depart. The full Savannah prog, including the stage and room checks, is in the [FutureProg guide's BlackClanIntro appendix](FutureProg_Builder_Guide.md#blackclanintro).

### Issue a role-specific kit instead of selling everything

LabMUD's **WhiteClanOnCommence** chooses garments by role, packs a bag, attempts to hand it over and schedules the separate White Clan introduction. This suits a uniform, badge or other possession the character should already own. Reedbank could issue every pilot a guild coat and still let them spend their allowance on a bag and tools. If issuing a kit before the player shops, give the character a way to carry the coins too.

For a new implementation, put the role-specific pieces in named outfit templates and load the chosen template for the live character. Let the role grant track the money and let the outfit prog track the kit separately. The original listing and a modern example with item ownership, placement and recovery are both available in the FutureProg guide. [WhiteClanOnCommence](FutureProg_Builder_Guide.md#whiteclanoncommence) · [Modern starting outfits](FutureProg_Builder_Guide.md#issue-a-starting-outfit)
