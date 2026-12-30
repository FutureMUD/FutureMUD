# Playing cards and card games

The `cards` command supports free play. Players can open a pack on a table or the ground, deal to one another, play by their own rules and pack up. The optional [game command](#defining-a-game) supplies turns and scores for published card and dice games. Players can [play an NPC](#playing-a-regular) for free. [Ordinary stakes](#playing-for-coin) require a licence. Worlds can also allow a player to [keep an unlicensed table](#keeping-an-unlicensed-table). Everyone must explicitly agree before risking money. See [gaming establishments](#gaming-establishments) to find a hosted table, invite a guest or take a paid booking.

## A first deal

Ada holds a pack. Ben stands beside her. They can use any visible character keyword in place of a name.

| Who | Command | What happens |
| --- | --- | --- |
| Ada | `cards open pack on table` | Ada places the pack on a reachable table and becomes dealer. Use `cards open pack here` on the ground. |
| Ben | `cards join` | Ben takes a seat. Nobody needs a chair. `cards table` also works for a bystander. |
| Ada | `cards shuffle` then `cards deal 3 each` | The dealer deals one at a time around the seats. An undersupplied deal moves no cards. |
| Each | `cards hand` | Each player lifts a fan and sees three privately numbered faces. |
| Ben | `cards show 2 to Ada` | Only Ada and Ben see the face. Omit the recipient for a public show. |
| Ada | `cards play 1 down to centre` | The top card shows its back. `cards turn centre` turns just that card over. |
| Ben | `cards discard random 2 to waste` | Two different cards leave Ben's hand face down. |
| Ada | `cards gather` | The dealer gathers common piles. Hands and personal piles stay where they are. |
| Ada | `cards close` | The remaining cards go back into their respective packs at the playing spot. Anyone entitled to pick up a pack can now do so. |

Use `help cards` for syntax. `cards table <pack>` or `cards join <pack>` distinguishes several layouts in one room. An optional `from <bag>` follows the pack keyword when opening or adding a pack, for example `cards open pack from satchel here`. The container must be accessible and open. The pack itself leaves the container.

## What is physically in your hand?

| Thing | Where it lives | What it controls |
| --- | --- | --- |
| Pack | A persistent item | Stores the actual cards present, including wear, substitutions and shortages. |
| Table | A layout on the first contributing pack, tied to a room, layer and optional physical surface | Orders all the cards in play. A second pack contributes its own cards without surrendering their identities. |
| Seat | One character instance and body at this layout | Controls named hands and personal piles. The seat number identifies a player for the life of that seat. |
| Hand | A private ordered group at a seat | Receives cards even if the player has no free grip. One hand is active at a time. |
| Fan | A temporary inventory item bound to the seat and active hand | Uses one functioning grip, appears in descriptions and can be targeted in emotes. Contains no cards. |
| Loose card | A persistent item carrying one card's identity | Can be pocketed, concealed, given away, lost, substituted or returned. |

**Deleting the fan changes no card's location.** `cards lay` frees the grip while the hand stays face down. Dropping the fan has the same effect. Use `cards hand` or `cards fan` to lift it again. The last card leaving a hand frees the grip. A fan cannot be packed in a bag, given away or sold.

Three cards dealt to Ben from a full forty-card pack leave 37 in stock. If he walks away, all three fold face down and the closed pack has 40. If he palms out the king first, two fold, the closed pack has 39 and he still holds the king. Losing or destroying that king leaves a genuine shortage.

## Hands, piles and permissions

- The dealer can `lock` the table to invitations, `unlock` it, `invite <person>` or offer `dealer <player>`. Prefix each action with `cards`. A custodian who contributed a pack can also close the layout from the playing spot, even after leaving a locked table. Use `cards close <pack>` to select it. A departing dealer hands control to the next remaining seat.
- Use `cards hand create left` to select a new empty hand. `cards hand main` and `cards hand left` switch hands, laying down the previous fan. `cards arrange 3 1` moves the third card to the front. Positions refer to the current private list. `cards fold` puts the active hand face down in the folded pile.
- `cards pass 2 to Ben` passes card number two within the layout. `cards take random from Ben` and `cards swap hands with Ben` request consent. Use `accept cards` or `decline cards` within 30 seconds. Changed cards, altered seats or lost access invalidate a pending exchange. Neither the request nor the refusal shows hidden faces. A swap exchanges all the contents, including unequal quantities, leaving each seat's rights intact.
- `cards play 2` puts card two face up on `centre`. `cards discard 2` puts card two face down on `waste`. A random quantity selects individual cards without replacement. Identical faces retain separate chances.
- `cards add pack as blue` brings in a second physical pack. `cards combine stock blue into shoe` preserves the two blocks in that order. `cards shuffle shoe` randomises them face down. `cards deal 2 each from shoe`, `cards deal 1 to Ben from shoe` and `cards draw 2 from shoe` use that pile. The original stock names remain available for packing and returns.
- `cards add pack as blue personal` gives the contributor a personal stock. `cards pile create waste personal` creates a personal waste pile. Use `my.blue` and `my.waste` or the displayed seat number such as `2.waste`. Others can see the exposed back or face and count the pile. Only its controller can draw from or rearrange it.
- The dealer controls common pile creation, movement and dealing. A seated player can draw from a shared pile, except the folded pile. `cards pile create tricks` and `cards move top 3 from centre to tricks` move a block in order. `cards cut stock 8` moves the first eight cards to the bottom. `reverse` changes order, `turn` turns over the top card, and `flip` reverses the pile and turns every card over.
- `cards count stock` counts a pile, `cards count Ben` counts Ben's visible fan, and `cards count pack` counts a closed pack in hand. `cards inspect 2` examines your second card. `cards inspect centre` examines only the visible side of the top card. None of these operations reveals an internal identity, hidden order or provenance.
- `cards remove 2` takes a particular card out of play into a second working grip. `cards return loose to stock` offers a held loose card back to an active pack. The custodian of the affected pack must agree to either action, even after the card has changed hands. If the original personal stock has already folded, its returns also go to the folded pile. A different pile with the same name cannot intercept them.
- With the closed pack and card both in hand, use `cards return loose to pack`. A loose card is a real item, so `put loose satchel` and `give loose Ben` also work subject to normal inventory rules.

## Cheating and observation

A trick needs an actual card, a source, a destination and the opportunity to handle or see it. A hidden card in someone's pocket is outside the layout. Neither a draw nor an ordinary gather can select it. Get it into a working hand before attempting to slip or switch it.

| Command | A successful attempt | A possible tell |
| --- | --- | --- |
| `cards palm out 2` | Take the second card out of the fan into a free grip. | A smaller fan, a short pack or a subsequent search. |
| `cards palm in king` | Slip a loose king into the active fan. With several contributions, specify the physical destination using `to blue`. | An extra card, different paper or an unexpected duplicate. |
| `cards switch 2 with king` | Insert the loose king in place of card two and take card two into the same grip. The replacement stays with that contribution. | A changed face, back or mark even though the count matches. |
| `cards mark 2 nick` or `cards mark 2 crease` | Leave a persistent tell on the back of one unmarked card. | Someone who knows the mark can recognise that back later. |
| `cards glimpse Ben` | Watch for up to 30 seconds. On the next qualifying draw or deal to Ben, attempt to see the first card he actually receives. | A witness can notice the watcher leaning in. A failed deal exposes nothing. |

A player can select a held loose card by a normal keyword, exact rank or quoted face. `cards inspect "king of cups"` searches only that player's held loose cards. Use `1.card` or `2.card` to distinguish duplicates. Other viewers have no public rank keyword. The visible wear on a card's face is distinct from a deliberately added mark on its back.

Physical tricks use `PalmCheck`. Glimpsing uses `PeekCheck` and requires the game's [trained Peek configuration](../../MudSharpCore/Character/PeekInspection.cs). A five-second pause separates attempts. [Stealth detection](../../MudSharpCore/Commands/Modules/StealthModule.cs) checks eligible observers individually with `SpotStealthCheck`. A sufficiently alert target can stop a trick. Successful attempts can be noticed and a fumble can draw attention. The notice describes the movement without identifying the concealed card. Taking or switching another custodian's card also goes through the engine's theft prevention and crime reporting checks. A failed physical trick leaves the cards where they were.

For a clear view of a successful free-play trick, the handler must score a minor pass and the observer a major pass. This is the widest margin possible when both succeed. A [keeper or watcher](../Economy/Facility_Security.md) at that table can identify a specific manipulation only after it succeeds and the cards change. A near miss or a fumble can prompt a count. It supplies no proof of a completed act.

## Leaving and recovering a deal

| Event | Free play |
| --- | --- |
| The fan is dropped or destroyed | The private hand stays face down at the seat. Another person cannot use or carry away the fan. |
| The player walks out of reach, changes layer or body, dies, quits or uses `cards leave` | Their hands and personal piles fold face down. The seat and fan are released. A real loose card follows ordinary item custody. |
| The connection drops | The hosting pack reserves the seat for 120 seconds by default. An actual departure still releases the seat. Reconnection by the same character instance and body resumes the same cards. Dealing to everyone waits while a seat is reserved. |
| The final seat is released | The deal closes. The remaining cards stay in their packs at the playing spot. |
| A pack or surface is forcibly removed | The layout disbands. Each surviving pack still contains its own cards, including genuine replacements. Destroying one pack does not recreate it or recall a loose card. |
| The server restarts | The saved layout restores seats, pile order, face orientation and hands. A saved disconnect deadline remains in force. A player who was online has the normal grace period to return. Old fan items retire on load. Use `cards hand` to lift again. Pending offers and glimpses expire and must be requested anew. |

### Persistence and identity

The [pack state](../../MudSharpCore/GameItems/Cards/CardPackState.cs) records one original printing and a distinct identity, original printing, face, back and mark for each card present. [The layout](../../MudSharpCore/GameItems/Cards/CardTable.cs) references each of those identities exactly once. Order starts at the top. Closing places the common stock first, then the other groups in layout order, keeping each contribution's relative order. A switch or insertion changes the receiving pack without changing the card's original printing.

[CardPersistence](../../MudSharpCore/GameItems/Cards/CardPersistence.cs) prepares a move on copies, verifies the saved component definitions and writes the changes in a single database transaction before publishing the result. Extraction starts with a saved empty shell. Insertion retires an empty shell after its contents have moved. A lost acknowledgement triggers a fresh read of the entire write set. If the result is still uncertain, the affected components are protected until reload. The engine never rolls the move again. An edit that cannot fit the component storage limit is refused. No schema change is required.

## Building a pack

The Useful stock item package supplies `PlayingCardPack_French` and `PlayingCardPack_Italian`. Attach one pack component to a holdable, non-stackable item. A new `playingcardpack` component starts with French suits. Use the following settings while editing it.

| Setting | Effect |
| --- | --- |
| `template french` or `template italian` | Reset the printing to 52 cards in hearts, diamonds, clubs and spades, or 40 in cups, swords, batons and coins. |
| `back a red lattice` | Describe the visible back. |
| `face add joker` or `face add king cups` | Append a special or suited face. Use quotes around a multiword rank. |
| `face remove 1` or `face wear 10 a worn gold border` | Remove a numbered face or add a visible detail. Use `clear` as the detail to remove it. |
| `copies 2` | Repeat the entire current printing twice. Duplicate faces remain separate cards. |
| `grace 120` | Set the host pack's link-loss reservation in seconds, from 0 to 3,600. |

A printing contains 1–128 faces. Ranks and suits allow up to 32 characters each and details and backs up to 80. The serialized pack must also fit its storage limit when opened. To combine several packs, use `cards add` and `cards combine` at the table. No builder setting assigns scores or imposes a game. Editing the printing affects newly created packs. It cannot restore a missing card in an existing pack.

## Defining a game

Use `game list` to find current rules and `game rules <keyword>` to see the equipment, scores, timeouts and counter costs before taking a seat. Players may also use the title or the numeric component ID. At the table, `game rules` shows the revision agreed for that game. A new revision applies when another game starts.

### A practice round

| Player | Command | What happens |
| --- | --- | --- |
| Ada | `game start lastcup pack on table` | Place the pack and propose The Last Cup. If the pack is already open, the dealer uses `game start lastcup`. |
| Ada | `game invite Ben` | Ask Ben to join the table. `game lock` reserves open seats for invitees. |
| Ben | `accept game` | Take a seat. At an open table, `game join pack` also works. |
| Cara | `game watch pack` | Follow public play while nearby. `game unwatch pack` stops these messages. |
| Both players | `game ready` | The last confirmation puts in the antes, shuffles and deals. A change of opponents before this clears all confirmations. |
| Either player | `game hand` | Lift a private fan and see a numbered hand, its score and the available decisions. `cards lay` frees the grip. |
| Ada | `game check` | Give Ben the choice to check or bet. |
| Ben | `game bet` | Put in one more counter. |
| Ada | `game match` | Compare both hands. With `game fold` instead, neither hand shows. |
| Ada | `game rematch` | Offer a fresh round with Ben leading. Everyone confirms again. |
| Ada | `game end` | Return to ordinary card play. `cards close` packs up. |

Players can also use `game start flusso pack from bag here` and `game start zara dice on table`. `game status` shows the current round. Specify a pack, set of dice or surface if there are several nearby games. `game actions` gives a short prompt for the viewer. With a rule active, players can inspect their own cards, lift or lay a hand, count piles and leave. The table controls dealing and reveals. Free-play commands that change equipment, deal or expose cards are refused. [Honesty and handling](#honesty-and-handling) describes optional moves under the game rules.

### Stock games

The stock games start in practice mode. Practice counters expire each round and have no cash value. A round starts with one ante per person and allows 90 seconds per decision. The card games supply one more counter per player for a possible bet. A bet reopens the decision for all other players, including earlier checkers. A player facing a bet must match or fold. Only one bet is allowed. A timeout checks for free or folds to a bet.

| Game | Players | Equipment and scoring |
| --- | --- | --- |
| The Last Cup (`lastcup`) | 2 | One complete Italian pack. Deal one card each. Ace is low, followed by two through seven, knave, knight and king. Equal ranks tie. |
| Flusso (`flusso`) | 2–4 | One complete Italian pack. Deal three cards each. Use the highest single suit total. Ace counts 11, courts 10 and number cards their face value. A knight and five of cups plus seven of swords score 15. |
| Zara (`zara`) | 2–6 | One fair set of three numbered six-sided dice. Each player secretly locks one call with `game guess 3` through `game guess 18`. Calls may repeat. The last call triggers a single cast of the physical dice. Exact calls share the pot. If all miss, the antes return. |

Only the hands competing at showdown are shown. If all but one player fold, the survivor wins without revealing a card. The game shuffles the cards back together before releasing the layout, including on early closure, so card position cannot identify a folded hand. An unmatched bet goes back to its maker. The winners divide the remaining pot exactly, including fractional shares. A two-person bet and fold leaves three counters with the bettor and one with the opponent. Three winners sharing seven counters each get two and one third. The result remains visible until the game ends or the dealer proposes a new round.

### Honesty and handling

The three stock games are protected. For a first supervised lesson, try `game challenge tutor watchingthelastcup` with an equipped teacher who offers that game. Read `game status`, then choose `game trick glimpse 1` or `game focus 1` if the tutor is in seat one. Confirm with `game ready`. The teacher can try the glimpse when asked to demonstrate through focus. A watcher might spot nothing, see a movement, or stop the attempt. A successful glimpse tells you the first card as delivered. Try `watchingflusso` to see why that leaves two cards unknown. These demonstrations use counters and give no lesson credit or fee.

A seat can commit to **one attempt or one focus per hand**. Invalid input does not spend it. A fumble, interruption or lost opportunity does. The timer runs throughout. Use `game actions` for current choices, `game hand` to lift your fan, and `game status` to recall what you saw. A card you glimpsed may have changed hands.

| When | Command | Effect when successful |
| --- | --- | --- |
| Before confirming | `game focus 2` | Concentrate on a visible player for this hand. A sufficiently clear sighting can interrupt a trick if the terms allow it. `game watch` still follows the public game. |
| Before confirming | `game trick glimpse 2` | See the first card delivered to seat two, privately. One-card games reserve this for a demonstration. |
| Before anyone confirms | `game trick shuffle` or `game trick second 1` | The dealer must have custody of all packs and a known face-up top card. A false shuffle preserves order. A second deal gives the lead seat the second card and passes the top card to the following seat. Specify the lead, even when it is yourself. |
| Before confirming a guest deal | `game cut` | A different player may cut once. A cut defeats either dealing plan. It does not consume the player's trick. |
| Before your first betting decision | `game trick mark 2 nick` or `game trick mark 2 crease` | Leave a persistent mark on a card you hold. A previously associated back can suggest a face. Repeated indistinguishable marks are ambiguous. |
| Same window | `game trick switch 3 with "knave of cups"` | Exchange your third card for a compatible loose one in your other grip. You keep the displaced card. The contributing pack keeps the substitution even after a fold. |
| Same window | `game trick signal 2 3` | Signal your third card to the visible player in seat two. The recipient must be able to see the handling. |
| Same window | `game trick palm` then `game exchange 3` | Use a free second grip to reserve the top card. Exchange once before deciding, or abandon it to the muck. Exactly the normal hand scores. |
| Before the caster locks a call | `game trick favour 4` | Try to favour four on one die. Finish with `game guess 11` or another legal call. The last call still triggers the cast. |

To practise a dealer's move, use `cards open pack here` and `cards turn stock` before `game start handledflusso`. Invite a second player. A dealer can try a second deal on the opening lead. The other player can cut before confirming. To practise a switch, first remove a card from another pack in free play and close it. That pack now lacks a real card. For a paid hand, bring coin in hand and make room for the fan after confirmation.

**What a witness knows.** Each eligible observer uses the [same detection check](../../MudSharpCore/Commands/Modules/StealthModule.cs) once per attempt. Seeing the person and equipment matters. A close watcher has an easier check and can distinguish a successful act by beating it by one degree. Passive witnesses need two degrees against a successful act. A vague movement does not reveal an action or a face. An interrupted switch leaves both grips alone. Records and private messages are produced only after the move commits. A failed save cannot give a player a free look.

Use `game dispute 2` once during or after a hand to challenge a visible player. A dispute leaves bets, decisions and the deadline intact. Shown duplicates beyond the allowed pack count flag the equipment for a face check. Folded hands stay hidden. The result uses the cards actually shown. A count, an accusation or an irregular pack cannot identify a culprit. An assigned [facility watcher](../Economy/Facility_Security.md#from-a-complaint-to-an-intervention) can observe and call for assistance. A direct witness to a completed deception for money can use `report gaming fraud` where a manual fraud law applies. `report gaming` separately concerns the keeper of an unlicensed game. A demonstration supports neither charge.

**Between hands.** `game inspect backs` counts pieces, unlike backs and visible marks. `game inspect faces` compares the actual inventory with the printing pattern, including missing and extra faces. A count of forty can conceal a substitution. The custodian can decline another player's request. `game inspect dice` lets the examiner assess balance with the ordinary dice check. A poor result is inconclusive. Name a stock for a multi-pack layout or a closed item held in your own hands. A full face inspection clears the requirement to inspect a disputed pack. It does not repair the pack or waive admission requirements.

### Configuring supervision

Use [GameRules](../../MudSharpCore/GameItems/Prototypes/GameRulesGameItemComponentProto.cs) to set the widest permitted opportunity. A [registered table, licence or operation](../../MudSharpCore/GameItems/Cards/SupervisedPlay.cs) can narrow it further. Missing or invalid limits on these records give protected play. A standalone practice layout takes the published rules. Registration, permission to charge money, staffing and admission still require their usual setup.

For a separately reviewed variant of Flusso, start from `comp set template flusso` and set a distinct name and title. Choose one of the following settings before submitting the revision.

| Setting | Use |
| --- | --- |
| `comp set handling protected` | Strict equipment and ordinary managed actions only. |
| `comp set handling observed` | Allow a glimpse. Add `marked` to admit marked cards and let players recognise familiar backs. |
| `comp set handling handled glimpse mark switch signal palm marked deal shuffle second` | Allow those opportunities on cards. `deal` permits guest custody, `marked` accepts visible marks and `mixed` separately accepts compatible substitutions at the next admission. |
| `comp set handling handled cast favour` | The lead casts with fair dice and may attempt to influence one die. |
| `comp set handling handled loaded` | Accept a set with unequal face weights. Use a neutral cup. Favouring and loaded equipment cannot be combined. |
| `comp set demonstration on` | Restrict the exercise to counters and exclude host qualification and pay. Allows a one-card glimpse. |

Add `passive` to a non-protected policy for observation without interruption. The skills come from the configured Peek, Palm and Cheat at Dice checks. A flat fallback without the required skill does not train or enable a trick. Builder examples with local IDs follow.

```text
game handling table 51 observed
game handling licence 7 observed fraud 10
game handling operation 2 handled mark switch marked passive
```

Omit the settings to read a limit. Supply the whole replacement to change it. Choose a manual fraud law in the relevant authority. Authorise the exact rule and revision when licensing a variant. Keep the original protected table available. Review the combined terms before confirming. Changing the lineup or offer clears commitments and host checks. A funded hand keeps its agreement even when service later ends.

The [handling state](../../MudSharpCore/GameItems/Cards/PracticeGame.Handling.cs) records seats, intended recipients, observations, commitments and the physical composition of a managed round. [Inventory and settlement](../../MudSharpCore/GameItems/Cards/PracticeGame.Persistence.cs) validate distinct card identities, sizes, scores, exposed duplicates and winners on recovery. The [transaction](../../MudSharpCore/GameItems/Cards/CardPersistence.cs) includes any loose card, wager, private audit and individual witness statements. `GamingTrickRecords` holds internal results. `GamingWitnesses` holds only a witness's perceptible account with recognition and reporting state. Keeping a venue and deceiving another player are independent allegations.

### Playing a regular

`game challenge Tessa lastcup` asks Tessa to lend her pack for a free game. She needs an accessible complete pack in hand or in an open carried container, a free place to play and the ability to handle the pieces. The challenger deals. A teaching opponent gives a short guide. An outgoing teacher can offer a free game to a new arrival, who may use `accept game` or `decline game` within thirty seconds. Neither accepting an invitation nor borrowing the pack risks any money.

To provide the pieces yourself, start a game and use `game invite Tessa`. She considers the invitation and checks the current conditions again before joining. NPCs wait for all players to confirm. Use `game actions` for the next choice. A human can take a non-dealer regular's seat at a full table before play. At a private table the dealer must invite the replacement. A change of seats clears every confirmation. During a round nobody can replace a participant.

The [strategy](../../MudSharpCore/GameItems/Cards/GameStrategy.cs) sees the regular's own cards, the rules, the number of opponents, whether there is a bet to answer and past public betting frequency. An experienced Flusso player looks at one suit. A novice may overvalue scattered high cards. An experienced dice player favours central totals. A regular can remember a face from a permitted glimpse, a familiar mark or a signal. This memory may be stale. The strategy has no access to hidden hands, locked calls or future casts. A bluff is an ordinary legal bet.

Use `game end` to finish with a borrowed pack or dice. The lender retrieves the pieces when present and able, stowing them if possible. If the lender cannot retrieve them, the real items stay reserved for that lender. The closed component records the pending return across restart and retries every ten seconds. The playing surface is available again immediately. No replacement pieces or cash are generated. The table releases an unattended game after its last human seat leaves and the round ends.

### Playing for coin

Suppose one counter is worth one penny, written `1p` in this world's currency. The dealer uses `game stakes 1p`. Check the licence holder, cost of one counter, ante and maximum possible loss with `game status`. Anyone may decline by leaving. Before play the dealer can use `game stakes off` to return to practice. Even a rematch requires fresh agreement.

| Step | The Last Cup or Flusso | Zara |
| --- | --- | --- |
| Each player confirms the maximum for one round | `game ready 2p` | `game ready 1p` |
| On the last confirmation | Reserve two pennies each, commit one to the pot | Reserve and commit one penny each |
| During play | Betting or matching commits the second penny | Every player secretly calls a total |
| At settlement | Return unused money and any unmatched bet, then split the contested pot | Share the pot among exact calls, or refund everyone on a miss or cancellation before the roll |

Use one complete denomination expression recognised by the currency, or the exact `#` amount in base units shown by the quote. An unqualified `game ready` confirms only practice. Hold enough ordinary coin to cover the whole amount. A player with an empty purse cannot borrow from a shop, bank, clan or another player through this command. The final confirmation rechecks everyone, the equipment, the applicable permission and the available coins. If any check fails, nobody pays.

A tie splits the pot in whole units of the smallest change coin. Any remainder goes to the tied winners in play order starting at the lead. In a two-person bet and fold the bettor receives three pennies and the folder gets their unused penny. There is no house deduction. A funded hand cannot be cancelled by closing the layout. Leaving a card game concedes the hand. A timeout never commits a new bet.

The game attempts to pay each return directly. If a player has gone, has both hands full or cannot carry the money, `game winnings` shows the outstanding amount. Make room, then use `game collect`. Collection follows the character and survives restart. Active NPCs retry unpaid awards on game load and on their minute tick.

### Configuring a regular

Use the [Kickstart examples](../Seeding/Seeders/UsefulSeeder.md) or `ai edit new gameplayer Tutor`. Use `ai show Tutor` to inspect the policy and `ai add Tutor Tessa` to attach it to a local NPC. Give Tessa the actual pieces or invite her to play with yours. The following settings use example current rule component IDs and the physical item ID of a table.

```text
ai set games 17 18 19
ai set surface 942
ai set ability 70
ai set aggression 45
ai set caution 60
ai set deception 10
ai set delay 3
ai set patience 120
ai set rounds 6
ai set sociability 35
ai set invite
```

`games all` accepts all supported rules. Otherwise list favourites first. `surface 0` lets the regular find an available table or play on the ground. The `teach` and `invite` commands toggle guidance and offers to arrivals respectively. Sociability is the chance of an offer. Ability, aggression, caution, deception and sociability range from 0 to 100. Delay and patience use real seconds. Rounds limits consecutive hands at a sitting.

The optional `ai set will <prog>` predicate takes (NPC, player, game title, unit stake) and returns a boolean. The stake is zero for practice. It can run more than once, so keep it free of side effects. The optional `ai set reaction <prog>` receives (NPC, player, public action) and returns void. Actions include `join`, `check`, `bet`, `match`, `fold` and `guess`. Use `none` to remove either prog.

`ai set purse 1 2 8 8 90` permits at most two base units per counter in currency 1. The NPC must keep at least eight base units in held coin after reserving its full exposure. Gross losses in the last 90 real minutes plus outstanding stakes and the proposed maximum must fit within eight units. Wins do not reset that limit. Each NPC has its own coins and history, even when several share the AI. `ai set purse none` permits only practice.

Use `ai set tricks glimpse` to select a preferred trick, then `ai set trickchance 25` and `ai set risk 30` to allow attempts. Other choices include `mark`, `switch` and `favour`. A switch needs a real spare card. `ai set focus 40` sets the chance of close attention. Tune `suspicion`, `challenge`, `refusal` and `memory` for responses to observed behaviour. A regular can be an honest and suspicious opponent. Read the [AI guide](../AI/NPC_AI_and_Group_AI_Runtime.md) for the separate financial and willingness checks.

### Licensing a game

Staff use `game licence list` in the room. `game licence add lastcup table 1 #2 always Example Inn` licenses the indicated physical table for the current revision of The Last Cup in currency 1, up to two base units per counter. Use `here` instead of a table for ground play. The optional `inviteonly` flag before the keeper's name requires invitations even for practice at that table. The dealer can invite guests but cannot unlock that game. Room access remains a separate in-world decision.

Replace `always` with a boolean prog taking (character, number). The number is the stake per counter in base units. This permits local hours, eligibility or exact stakes. The prog is checked for each player when proposing money and again before the deal. Publishing a different rule revision requires a new licence. `game licence revoke <id>` removes a local permission. A funded hand still settles under its accepted terms.

The FutureProg predicate `islicensedgame(item)` applies only to a surface, participating pack or dice in an intact funded hand with a real licence. It can inform a law's applicability when an incident identifies that item. A room, proposal, spectator or nearby piece of furniture gains no general exemption.

### Keeping an unlicensed table

The dealer plays and stakes personal coin in every hand they keep. The dealer receives no fee or percentage. A lead change, a landlord, a regular at the inn and the person who lent a guest the key have no claim on the pot. This is separate from [paid hosting](#gaming-establishments).

In a world with a configured private game, Ada might invite Ben to risk a penny each on Zara. Each person must have enough coin in hand. Use a keyword you can see if you do not know the other person's name.

| Who | Command | Result |
| --- | --- | --- |
| Ada | `game start zara dice on table`, then `game lock` | Use personal dice at the authorised furniture and admit new players by invitation. |
| Ada and Ben | `game invite Ben`, then Ben uses `accept game` | Both can play for counters. |
| Ada | `game stakes illicit 1p` | Ada agrees to keep an unlicensed table. Lawful play blocks the offer where the keeper offence applies to Ada. |
| Either | `game status` | Review the apparent keeper, legal status, price and maximum loss. Ada can use `game stakes off` to return to counters. |
| Each | `game ready illicit 1p` | Both must agree. The last confirmation reserves both stakes and records the round. |
| Ada and Ben | `game guess 9` and `game guess 12` | Both calls stay secret until the cast. An eleven returns both pennies. |

Ordinary `game stakes` requires a licence. Ordinary `game ready 1p` cannot accept an unlicensed game. Confirm the **maximum loss**, which may exceed the unit price for card games. An invitation or earlier hand never spends coin on the player's behalf. The keeper must be present, playing and eligible through funding. Changing the offer or the seating clears confirmations. A new keeper needs a new offer. The table must stay locked and a regular's loan of equipment cannot support these stakes.

An invitation controls seats. Observers can see an offer or a keeper taking stakes, subject to perception. A nearby listener can hear the dice even during practice. Private status, watch and recaps withhold the players' terms and decisions. A player can describe terms they personally accepted. Use `report gaming` for your own recollections and `report gaming <number>` to take one to a local officer. See [gaming complaints](../Economy/Law_System_Runtime.md#gaming-complaints) for the distinction between a sighting and a charge.

### Configuring a private game

The optional AI examples in Kickstart include a disabled, unbound `Example Private Game`. Staff can use that entry or create another with `game operation new Back Room`. Find its number with `game operation list`. The example below assumes operation 1, currency 1, calendar 1 and a local manual Gambling law 42. Stand by an idle table. Select a current rule and use a valid coin amount for the cap.

```text
game operation table 1 table zara 1 1p 42
game operation hours 1 1 0 5
game operation keeper 1 Ada
game operation show 1
game operation enable 1
```

The hours above run from midnight up to 05:00 on the selected clock. Equal hours mean all day. The operation binds one physical table in its room to one published revision. A licensed surface, venue table or active hosting assignment cannot double as the private table. A change of rules, furniture or room requires a fresh configuration. Operations do not appear on `game tables` or create recruitment, work, keys, equipment or money.

* `game operation keeper 1 any` permits any otherwise eligible PC. Use `game operation property 1 <property id>` to require an authorised leaseholder while leased or an authorised owner while unleased. Use `none` to remove this extra condition.
* `game operation qualify 1 <prog>` checks the keeper. `game operation admit 1 <prog>` checks everyone, including the keeper. The boolean progs take the character and unit price in base units. Admission may take a third number for the prospective player count. This supports smaller groups and exact stakes without changing the general rules of the game. Use `none` to clear a predicate. Keep predicates free of side effects.
* `game operation npcs 1 on` allows invited guests with an active, willing GamePlayer profile. `ai set illicit` toggles willingness. The usual purse and cumulative loss checks apply. `ai set report never|afterloss|always` controls voluntary reports when an officer is present at settlement. Defaults are off and never.
* Use `game operation disable 1` before editing. Each change invalidates old offers. Permission, hours, lawful play, presence, equipment and coin are rechecked before funding. An existing funded hand settles under its accepted terms even after closure or loss of permission. Every rematch requires fresh agreement.
* `game operation audit 1` shows the most recent 25 funded rounds with their original keeper, law, operation version and pieces. Use [the normal settlement and recovery tools](#recovery-and-custody) for the pot.

### Running a professional house

A professional house has a keeper beside the table, a fixed stake per counter and a separate fee for each guest who plays a completed hand. One guest still leads the game. The keeper takes no seat, sees no hidden cards and receives no share of the pot. The employer receives the fees. A keeper who accepts wagers may be reported under the local Gambling law.

First set up [facility security](../Economy/Facility_Security.md) and arrange an actual keeper at the table. Use a published game, a currency with usable coins and a manual Gambling law. The following example assumes a disabled operation 2, site 4 on property 7, calendar and currency 1 and law 42. The example currency accepts pence. Stand beside the idle table.

```text
game operation table 2 table flusso 1 6p 42
game operation property 2 7
game operation hours 2 1 20 3
game operation house 2 4 1p
game operation show 2
game operation enable 2
```

The operation and facility must agree on the property, room and table. Use `game operation keeper 2 <person>` to insist on a particular supervisor after choosing house mode. A keeper prog checks that person. The game admission prog checks the seated guests. Both clocks must allow play. A site pass and a seat invitation serve different purposes. A guard on duty cannot take a seat. To return a disabled operation to a participating keeper, use `game operation circle 2` and select the keeper again.

1. Get a sound pack. Use `game start flusso cards on table`, `game lock` and `game invite Ben`. Ben uses `accept game`.
2. The lead uses `game stakes house`. Each player can check `game status` before agreeing. In this example the ante is 6p, a further bet can cost 6p and the house charges 1p. Each player must use `game ready house 13p` for this hand. Ordinary ready and private-circle ready cannot accept it.
3. When the last person confirms, the game checks the actual keeper, required staff, guests, permission, terms and coin again. Nobody pays on a failed confirmation. If a guard leaves a required door, finish a funded hand and wait for cover before starting the next one.
4. Three guests who all check have reserved 39p. A sole winner collects 24p and the others get 6p each. The house gets 3p. A fold or tie still completes a hand. A cancelled hand, orphan refund or all-miss result refunds the fee too. A complaint, exclusion or change of operator does not divert a guest's claim. Use `game collect` for outstanding awards.

On free layouts a watcher can notice visible handling and inspect a returned closed pack. Managed games continue to block sleight of hand. A watcher can request help or end service without deciding a hand or filing a criminal accusation.

### Creating a variant

Each approved `GameRules` component is a published definition. Builders can attach a copy to an item as a rules reference. The players only need the listed equipment. A sample low-card variant can be prepared as follows.

```text
comp edit new gamerules
comp set name LowRiver
comp set description A two-card race for the lowest total.
comp set template lastcup
comp set title Low River
comp set players 2 5
comp set hand 2
comp set score low
comp set value ace 0
comp set counters 1 0
comp set direction anticlockwise
comp set seconds 60
comp edit submit
```

Use the normal component review process. `comp typehelp gamerules` describes the settings. The card templates accept `printing french` or `printing italian`, custom `ranks` and `suits`, individual `value` settings, `score high|low|suit`, a `fixed` or `rotate` lead, and one to six complete packs. Use `cards add` to bring the other packs to an open layout before proposing a multi-pack game. Private hands and personal piles must be empty. Protected games require exactly one of each face per printing with the original identities and no added marks. A short or substituted pack remains usable for free play. A dice template accepts `dice <count> <sides>` and requires a single matching set with labels 1 through the side count. Protected games require equal face weights. See [configuring supervision](#configuring-supervision) for deliberate exceptions.

### Recovery and custody

[PracticeGame](../../MudSharpCore/GameItems/Cards/PracticeGame.cs) tracks the roster, opening seat, pending choices, deadline and settlement. [The accepted rules](../../FutureMUDLibrary/GameItems/Prototypes/TableGameRules.cs) are saved with the table. [Persistence](../../MudSharpCore/GameItems/Cards/PracticeGame.Persistence.cs) keeps this state in the host pack or the physical dice using the same transaction as the layout. Scored hands refer to the original cards. Settled dice retain the individual faces. Reading a result never rolls dice, deals again or awards counters.

The same character instance and body can reconnect within the hosting pack's grace period or 120 seconds for dice. A pending player receives a fresh decision window on returning. Actual departure, death, quitting, a body change or an expired reservation concedes a card hand. Zara cancels on a departure or call timeout before the cast, returning all stakes and hiding the calls. The dealer or a custodian can end an unfinished practice round without exposing private choices. The final departure releases the equipment. A forced removal disbands the layout and preserves each surviving pack's actual contents.

[WagerWrite](../../MudSharpCore/GameItems/Cards/WagerWrite.cs) includes held coin changes, reserves and the deal in one transaction. Subsequent decisions and settlement update the same ledger with the layout. [GameLedger](../../MudSharpCore/GameItems/Cards/GameLedger.cs) records a collection receipt with each purse credit. For a missing host, use `game licence audit` to find the open round key. After verifying the loss, staff can run `game licence refund <round key> confirm`. This restores the original reserves as collectible claims only if the saved host no longer has that round. A live or settled round cannot be refunded this way.

## Gaming establishments

A venue is optional. Use `game tables` to find visible furniture, games, regulars and local terms. A table can teach for counters, welcome the public or require a sponsor. The playing pieces, seats and round still belong to the [ordinary session](#defining-a-game). An absent or busy regular cannot lend a replacement pack. Players can bring their own pieces.

### Set up a room

Start in the room with an unused table and an equipped NPC. The example assumes venue 1, calendar 1 and a table you can target as `oak`. Use your world's numbers and keywords. If Kickstart already supplied the disabled `Example Games Room`, look up its number and skip `new`.

```text
game venue list
game venue new Lantern Room
game venue keeper 1 mira
game venue hours 1 1 18 0
game venue table 1 oak lesson Teaching table
game venue games 1 oak lastcup flusso
game venue regular 1 oak tutor
game venue enable 1
game venue show 1
game tables
```

Give the tutor a [GamePlayer profile](#configuring-a-regular) for the same surface. A regular marked `scheduled` is available here during opening hours only. Other regulars can practise all day. Hours use the calendar's primary clock and exclude the closing hour. An overnight shift belongs to the day it opened. Equal hours give all-day operation with a new window each day at the specified hour.

- `game venue table 1 green public Green table` attaches another table. `game venue games 1 green all` removes the game filter. `game venue minimum 1 green 2` sets a lower bound in currency base units. Every wager still needs a [licence](#licensing-a-game), the correct published revision and fresh agreement. The lesson table never takes stakes.
- `game venue table 1 high private High table` and `game venue sponsors 1 high 7 regular` allow an active member of clan 7, local staff or an authorised regular to offer seats. Configure that regular with `game venue regular`. Omit `regular` to reserve sponsorship to the clan and staff. `none` clears the clan.
- `game sponsor <guest> [table]` offers someone else a seat. A guest can also try `game request <regular>`. The sponsor must be present and authorised when the guest sits. The offer lasts at most two real minutes and admits one sitting. In a formed game the dealer must also use `game invite <guest>` and the guest must accept. Admitted seats keep their permission with the saved layout. A new sitting requires a new offer. Neither a key nor a Job grants an invitation.
- `game venue disable 1` suspends new play at its attached tables. `game venue remove 1 oak` returns idle furniture to ordinary use. A funded round can still settle after closing or a permission change. Standalone licences remain independent of venues.

### Teach a hand and earn a fee

Configure a shop with available virtual cash, an optional regular Job listing and a fee in the shop's currency. `game venue work 1 2 3 #24` uses shop 2, listing 3 and 24 base units. `none` in the Job field permits first lessons and contract work without offering repeat PC shifts. `off` in the fee field disables paid engagements. The [hosting predicates and event hook](../Builder%20Guides/FutureProg_Builder_Guide.md#hosting-work) let builders set local application rules and teaching prompts.

1. Read `game host offers` and take `game host take lesson`. A paid introduction needs no Job. The shop reserves the fee immediately. Players can still practise for free without booking anything.
2. Arrange a game on the specified surface. With the tutor above, try `game challenge tutor lastcup`. Use `game host introduce tutor` or identify the guest by seat number. Use `game host check` before the deal. This checks the real equipment against the rules and announces the public stakes. It cannot certify a pack as unmarked.
3. If the seats or stakes change before play, repeat the introduction and check. An on-duty employee can be asked again. Play normally. The host may demonstrate for counters. A host supervising a wager stays out of the seats. The guest and host must be present for the checked round's result. Winning, losing and a split all count. A timeout, interrupted hand or abandoned seat cannot supply the evidence.
4. A participating NPC regular can witness the result. A player guest must use `game host vouch <host>` or `game host object <host>`. An objection lets the host try a fresh hand. It leaves the result and the pot alone.
5. Use `game host status` after reconnecting. `game host close` records a witnessed booking before closing time. `game host collect` delivers earned fees once the host can carry them. `game host cancel` returns an unearned reservation. Earned work remains collectible after the Job ends.

A completed introduction can qualify the player to `job preview <listing>`, `job apply <listing>` and `accept job`. A current holder can use `game host take shift`. The venue shares one paid slot across all its tables per opening window. Only one paid lesson can be earned per character there.

For an NPC on a current employment contract with that shop, use `game host ask <employee>` while seated before play. The employee needs an active GamePlayer AI and a local assignment as keeper or regular. They perform the same introduction and check. While supervising the hand, they turn down invitations to play at another table. A player's acknowledgement completes their duty. Contract work carries no separate booking fee, paid slot or PC qualification.

Staff can inspect outstanding work and earned claims with `game venue audit <id>`. `game venue release <id> <booking key> confirm` returns a still-active assignment to the shop without affecting the game. Finish or release active work before changing the venue. See [how to reconcile the fee](../Economy/Economy_System_Workflows_and_Integration.md#hosting-fees).

## Further game designs

The sections below describe additional layouts and rule operations for future games. The current definitions use the card comparison and exact dice call procedures above. A [professional house](#running-a-professional-house) can charge a fee for completed rounds. House banking remains future work. Managed games can already offer [supervised handling](#honesty-and-handling).

A game attaches to an existing area by agreement. Players can also open a fresh area in a named game. A game validates its starting layout and obtains consent before the first shuffle or transfer. Ending the game leaves an ordinary area for another deal, game or packing up. A game cannot be switched under an unresolved wager.

### Piles and hands

A **pack** is a physical source. A **pile** is an ordered group at the table. A **shoe** is a draw pile that can take cards from several packs. A **hand** is a group with a controller and private viewing rules. Give groups names and an owner scope such as table, team or seat. Configure order, who can inspect the top, entire group or backs, who can move cards, permitted destinations and what happens when the group is empty.

| Layout | Physical inputs | Groups and actions |
| --- | --- | --- |
| Simple shared deal | One pack | A shared stock, one hand per seat, a centre and a face-down folded pile. No game required. |
| Blackjack-style shoe | Six compatible packs of 52 | Combine 312 distinct cards. Shuffle once, deal from one end, keep a dealer hand with different visibility per card and a shared discard. A split creates another hand for that seat. Keep the shoe across rounds until the agreed reshuffle point. |
| Personal packs | One pack per seat, optionally several per seat | Create each seat's own draw pile, hand and waste. When a draw pile empties, recycle only that seat's eligible waste. If the top discard must stay visible, exclude it. |
| Shared and personal piles | Common supply plus personal packs | Deal from the supply, pass cards between people, capture played cards into team piles and keep personal discards separate. Returning cards to the wrong person's waste and returning them to the wrong physical pack are different errors. |

No fixed number of draws, discards, hands or decks is implicit. Use repeatable definitions such as “for each occupied seat, create draw and discard” plus named shared groups. Create additional hands during play where a rule permits. Check pack compatibility, actual card composition, duplicates allowed by the specified inputs and visible back differences before starting. Avoid revealing secret changes mid-hand. A game must declare its exhaustion rule, for example stop, draw fewer, recycle specified piles or finish the round. Only a defined rule can authorise a partial deal.

For example, Ada and Ben each bring forty cards and receive five from their own stock. Ada takes one random card from Ben. She holds six and he holds four. She discards two at random to her own waste. Either might have come from Ben's pack. They swap their remaining hands. Both grips still display a fan, and each player can now see the four new faces. If they stop here, the two stocks of 35, the two hands of four and Ada's waste of two account for all 80. Closing can separate the original packs even though the cards crossed the table.

### Turn and action rules

Free play has no automatic turn gate. A defined game supplies phases, eligible actors, actions with costs and targets, consequences, progress to the next phase and end conditions. Use the same card operations for a command, a dealer, a scripted rule and an NPC. Apply permissions and validate the entire action against the current area before making any part visible.

Keep seating order, dealer, lead, active seat, active hand and direction separate. Resolve the action and its effects, then choose the next eligible actor once. A reversal changes direction before traversal. A skip counts eligible seats. An extra turn retains the actor if still eligible. A hand swap changes none of these. A dealer dealing to the left can still deal to the left after play reverses. An invitation or reaction can suspend a turn with a specific responder and a deadline. Resume the saved decision once after a reply, timeout or departure. Allow games with simultaneous private choices to reveal them together.

For seats A, B, C and D in that order, B normally passes to C. If B reverses, A is next. Reversing and then skipping one sends play to D. If A has already left, a simple reversal reaches D. With two seats, reversing alone still reaches the other person. A game may explicitly add a skip. If no eligible seat remains, resolve the phase or end the round rather than looping.

Builders should be able to select an existing layout and compose a rule from named operations. One example is “on your turn, choose an opponent with a non-empty hand, take one random card, discard one random card from your resulting hand face up, reverse direction, then pass.” The new card can immediately be discarded. A rule that intends to exclude it must say so. A specialised game can provide custom scoring without reimplementing custody or visibility. Wagers are an optional separate agreement and settlement service. A game can run for no stakes.

**Before wagering.** Run the same game for counters, mix six packs and recover the contributions, recycle one player's personal waste without affecting another, and test an interrupted turn reversal. Exercise disconnection, forced movement, pack loss, concurrent commands and restart during settlement. Wagers require separate proof of funding, refunds and a single payout.
