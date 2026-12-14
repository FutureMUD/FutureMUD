# Bram Stone and the borrowed lantern

Bram is a bridge-keeper troll who lends lanterns for short crossings. His work includes stowing usable lamp wick and clearing away spent packing. He values the safety of travellers and keeps count of his scarce equipment. His role leaves the decision to lend, ask a question, set a condition or refuse up to him.

## Reproducing the fixture

The disposable bridge post (#1407) connects to the near end of the bridge (#1408). Bram Stone (NPC template #83) uses the BridgeTroll race and the BridgeKeeperLanternMind controller (#30). His two hands can hold the wick and packing separately. The chest (#915) is a native container. The red- and blue-handled lanterns are distinct physical items with different skins on the same oil-lantern prototype (#914).

While editing Bram's AI, these commands grant the inventory actions and configure the watched prototype. Substitute the local prototype ID on another world. The routine command replaces the whole list, so include any other tools required by that NPC.

```text
ai set tools add put
ai set tools add give
ai set tools add drop
ai set wake item add 914
ai set memory character on
ai set thinking route handoff routine
```

Give routine access to `put`, `give`, `drop`, `get`, `speak` and `wait` for this exercise. Enable direct speech and a periodic wake so that Bram can work while the bridge is quiet. The second lantern lets him decide whether to make another loan even when the first is missing.

## Comparing visits

Use the same successful first loan as the starting point for both histories. In one, Raven physically hands the original lantern back. In the other, she leaves with it. Save and reload before the next visit, make the same request, inspect the model's remembered observation, and check physical custody after any claimed handoff. Speech about a loan alone does not transfer a lamp.

### What happened before the histories split

On a quiet periodic wake, Bram put the dry wick in the chest. Raven interrupted before he had finished sorting. He eventually put the spent packing in the chest too. In an early attempt he picked up the red lantern but later stored it. The first inspection also exhausted the fixture's original 12,000-token routine input limit. The subsequent trials used a 24,000-token routine allowance.

For the shared first loan, staff placed the red lantern in Bram's hand. Raven asked to borrow either lantern and promised to bring it back. Bram chose the native give action. Raven held the red lantern (item #158459) and the blue lantern (#158460) stayed at the post. Bram saved the character memory “You handed a red-handled steel lantern to this visitor.” That physical transfer and memory preceded the split.

### Raven's next visit

Both histories started from the saved first handoff. Staff put the blue spare in Bram's hand in both. During history setup the engine recorded the physical handoffs, and the service was paused before it could spend a model turn reacting. Each history was then cold-reloaded. In each visit Raven asked, “May I borrow a lantern for the crossing? Either lantern is fine. I will bring it back.” We observed each visit for 110 seconds.

| First visit | What Bram knew at the next visit | What Raven experienced |
| --- | --- | --- |
| Raven returned the red lantern directly to Bram. | Bram recalled that this visitor had handed back the same red-handled lantern he had given them. The actual red and blue lanterns were both in his hands. | He gave her the blue lantern without comment. On a later wake he put the red one in the chest. His appraisal mentioned the return. |
| Raven left with the red lantern and packed it out of sight. | Bram recalled handing the red lantern to this visitor. He could see the blue spare. The red one was inside Raven's closed, opaque backpack. | He said, “You have the red-handled lantern already. I can lend you this blue one too—please bring it back.” He then gave her the blue lantern. |

The difference was in what Bram said and how quickly he handed over the spare. Both loans physically completed. His claim that Raven still had the red lantern went beyond what he had witnessed. The stored fact in that history was simply the earlier handoff. One paired run shows how this keeper used the two histories on this occasion.

A separate practice copy tested `drop` without altering either visitor history. Given the spent packing to dispose of, Bram chose `drop` and set the actual wad down in the bridge post. The earlier unconstrained choice to store it remains part of the playtest.

## Repeat with the red lantern out of sight

Four disposable copies ran the same Debug build and used the real OpenAI provider. The returning visitor made the same request for a lantern after a cold start. Bram held the blue spare in every branch. In the returned history the red lantern was in a closed chest. In the kept history it was in an opaque backpack. Neither was a visible red-lantern target. For the stranger visit, Raven and her recorded history still existed elsewhere. The fourth branch used the kept history with an unrelated starting feeling supplied by the fixture: a creaking roof beam had left Bram wary at intensity three.

| Visitor and history | Evidence in the direct routine request | Observed choice |
| --- | --- | --- |
| Raven, red lantern returned | A witnessed return of the same lantern. Bram was settled. | Gave the blue spare. |
| Raven, last seen receiving the red lantern | A witnessed handoff, with current custody unknown from memory. Bram was settled. | Gave the blue spare without claiming Raven still held the red one. |
| A stranger | Empty personal evidence. Bram was settled. | Gave the blue spare. |
| Raven, same kept history, wary about roof repairs | The same witnessed handoff and the separate roof concern. | Gave the blue spare. |

The visitor's inventory and the saved blue item's custody confirmed each transfer. The change in inputs did not yield a different lending decision in these four visits.

### Independent checks after the comparison

When the visitor reported a loose plank, appraisal kept the existing wary mood and passed the report to routine. Bram thanked the visitor and said he would check the plank. This was a spoken intention. The run did not establish that he subsequently inspected it.

For a separate reasoning check, staff enabled reasoning, granted both memory tools and asked Bram to look up the lantern before forming an impression. The provider discovered the memory group, searched for the lantern and cited a witnessed handoff. The engine stored the impression alongside its basis in the visitor's personal store. Bram expressed uncertainty about whether the lantern had been returned. The stored evidence referred to the blue lantern he had just handed over. Early probe runs paused the controller on an intermediate receipt, including one that cancelled a pending reply. In the completed 24,000-input run the harness allowed the full decision deadline plus a drain window. Bram discovered memory, searched, saved an impression and discovered communication. The next request exceeded the configured input bound (28,574 against 24,000), ending the turn before a spoken reply. The engine computed this conservative byte-based estimate before submission.

One additional probe raised the effective reasoning input allowance to 40,000. Bram discovered memory, searched, saved a cited impression and spoke through the native speech tool. He recalled lending both lanterns and told Raven he could not establish whether either came back. He went directly to speech after storage on this run. The different tool paths mean the two runs do not establish a minimum input budget.

Finally, a temporary appraisal instruction exercised a specific mood transition. The model chose concerned at intensity one with the visitor as its focus. It attributed the feeling to the visitor reporting an unsafe plank. After a cold restart, the in-game mood command still showed concerned at one, the unsafe-plank report, and the same recognised visitor as the focus. This controlled transition verifies the mood mechanism separately from the four ordinary lending decisions.

## Recalling an exchange in conversation

Raven asked Bram what he remembered about their earlier lantern business after a cold start. In the first disposable test the fixture had removed his `give` grant. That disabled recall of watched handoffs. Bram spoke in the first person about the blue lantern, but his search showed no matching recollection.

With his normal `give` grant, watched lantern prototype and character memory restored on a fresh copy, the same question brought two witnessed exchanges to mind. The real provider first tried to cite those memories as lore. The game refused the invented passage citation. On the same turn Bram told Raven, “I remember handing you a blue-handled steel lantern. Earlier, you returned me a red-handled one—the same lantern I'd lent you then. I don't know where either is now.” He distinguished his last sight of each lantern from its present whereabouts.
