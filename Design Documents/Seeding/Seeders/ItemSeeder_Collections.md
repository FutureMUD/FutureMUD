# Choosing an Item Seeder collection

Use the **eras** question to choose the scope of the **first** Items installation. The choice is independent of the database name, calendar, culture and preset. The installer never automatically assigns a collection to a world.

| Answer or Debug replay | What it installs |
| --- | --- |
| `renaissance` | Full Renaissance stock from multiple regions and periods, together with its shared prerequisites |
| `medieval renaissance` or `renaissance-standard` replay | Both complete era catalogues |
| `collection:mirandola-1511` or `mirandola-1511` replay | The [fixed selection for a northern Italian town in January 1511](../../../ItemSeeder/Collections/mirandola-1511.json) |
| `collection:<name>` | A named collection supplied with the executable or by the operator |

The [ordinary era workflow](ItemSeeder.md) remains additive. A collection is a separate choice for a prepared world with **no previous Items installation**. Use the interactive question in a released build. Debug replays are for disposable development worlds.

## Mirandola in January 1511

This collection is intended for Damnatio Memoriae and can be used by other worlds. Its two source eras make older household, church and workshop goods available alongside contemporary dress. The setting choice lives in the JSON membership list. Item definitions, craft knowledge, the historical components and outfit templates remain ordinary reusable FutureMUD content.

| Selection | What to look for |
| --- | --- |
| 2,040 item prototypes | Household storage and seating, lighting and heat, writing and seals, market packaging, craftspeople's tools, dress, civic and devotional objects, infirmary supplies and food |
| 2,068 crafts | Ingredients, vessels, tools, recipes and trade-specific knowledge, including fresh pasta, broth, bread, fruit must, preserving and workshop production |
| 38 outfit templates | Town and field workers, courtiers, notaries, printers, scholars, lay households, clergy, religious orders, hospital workers and a Jewish prayer leader |
| 57 catalogue liquids | Kitchen stocks, sauces, fruit juices, oils and drinks |
| 7 vehicle graphs | Market cart, covered wagon, city carriage, farm wain, winter sledge, timber wagon and river punt. Their 16 associated part prototypes are additional to the 2,040 selected items. |

The selection includes 20 maintenance recipes and the grooved sharpening whetstone they can service. Look for the whetstone recipe under Household Stonework. It uses Masonry, a stone chisel and a hammer. Its collection key remains `Residual Stock/prepare grooved sharpening whetstone`. See [trade selection and upgrades](ItemSeeder.md#trade-selection-and-upgrades) before rerunning an older installation.

**World building is still required.** This installs definitions. It does not put items in rooms, stock shops, set local prices or seasonal availability, teach player characters, dress NPCs or enable vehicle piloting. Curate everyday access separately from costly court, imported and liturgical goods. The service books provide writing surfaces for local texts. Devotional objects carry no automatic spiritual authority. Inkwells hold liquid and the writing implements use the engine's existing writing mechanics. A full vessel cannot be consumed as the empty vessel for a new drink.

### Stocking the first workshops

On a prepared copy, the following 16 kinds of equipment were sufficient to start every selected production chain. Six of the 16 can be made later, but an initial supply breaks dependencies between workshops. This is one working arrangement. It assumes ample ingredients, the necessary knowledge and skills, enough spare tools and a place to operate them.

| Workshop | Supply at the outset |
| --- | --- |
| Heating and metalwork | Unlit workshop hearth, iron workshop hammer, low workshop anvil, forge tongs, clay bloomery furnace, long firing shovel |
| Stone and earth | Wooden mason's square, flat stone chisel, heavy iron sledgehammer, broad iron work shovel |
| Fine work | Jeweller's polished burnisher and small jeweller's anvil |
| Cordage and tar | Timber ropewalk frame, covered tar kiln, iron pitch kettle |
| Grinding | Heavy stone workshop mortar and pestle |

For example, allow 600 g of oak to light the workshop hearth and provide a way to replenish fuel. Supply apple juice, goat's milk, milk, olive oil, red wine, water, white wine and white wine vinegar from the wider world. A filled vessel is a separate resource from an empty one. Some recipes need a specifically tagged commodity pile. The offal dish calls for meat with the full `Materials / Animal Product / Butchery Output / Offal` pile tag. A pile of untagged meat will not do.

Of the 2,040 selected items, 1,964 are direct products of selected recipes. The other 76 include public installations, printing equipment, trade goods, toys and workshop stock. Plan where to place or import these. None of those 76 is consumed as a required exact item ingredient. Some serve as tools. Check actual availability and operating costs in the local economy.

### Historical scope

The civic and ecclesiastical selection draws on [Mirandola's municipal guide](https://www.comune.mirandola.mo.it/argomenti/turismo/carta-turistica/pieghevole_mirandola_media.pdf/%40%40download/file#page=2) and [the town's account of its Jewish community](https://www.comune.mirandola.mo.it/argomenti/turismo/centro-storico/ghetto-ebraico). The later enclosed ghetto should not be projected back onto 1511.

For the domestic material and dress, see the Metropolitan Museum's [Domestic Art in Renaissance Italy](https://www.metmuseum.org/essays/domestic-art-in-renaissance-italy) and FIT's [1510s dress survey](https://fashionhistory.fitnyc.edu/1510-1519/). [An Italian paten](https://www.metmuseum.org/art/collection/search/193596) and [a chalice](https://www.metmuseum.org/art/collection/search/469910) provide points of comparison for the metalwork. [Maestro Martino's Libro de arte coquinaria](https://corpus.atliteg.org/opera/libro-de-arte-coquinaria/109) informs the cooking repertoire. These are period references. They do not establish a particular household's inventory, a siege ration, local prices or the exact contents of an individual church.

## Inspect before committing

From the repository root, after building Item Seeder, use a **new output directory** for the offline preview.

```powershell
dotnet ItemSeeder/bin/Debug/net11.0/ItemSeeder.dll --capture-item-catalogue --eras collection:mirandola-1511 --output .artifacts/mirandola-preview
```

The preview writes `definitions.ndjson` with stable identities and authored data. It uses an in-memory context. Numeric references there are synthetic. Use the stable keys to compare selections. World-specific vehicle children, existing liquids, inherited tags and local IDs mean the count of managed rows can differ from the offline count.

1. Restore the intended world to a dedicated disposable database. Check the name and server before opening either seeder. Keep the original backup independent of the rehearsal.
2. Apply the matching Database Seeder migrations on the **copy**. Check normal [Items prerequisites](ItemSeeder.md#purpose-choices-and-prerequisites), including the relevant Health and Useful packages. The saved personal outfit field needs `20261216012003_CharacterOutfitStorage` for large wardrobes.
3. Run Items on the copy and enter the full collection answer once. Inspect the result for missing prerequisites, ownership conflicts, unexpected customisations and skipped rows. Check stable keys and component links in addition to totals.
4. Repeat with the remembered collection answer. Compare logical IDs, revisions, applied fingerprints and retirements. Spot-check a deliberate local change and verify it survives reconciliation.
5. Boot a matching private test server, load outfits, use the principal crafts, save, restart and inspect the saved results. An in-memory preview cannot prove transaction rollback or gameplay.
6. Before any later live installation, take a new consistent backup and verify that it can be restored. Pause other writers for the cutover. A failed relational install rolls back the item transaction. After a successful commit, restore the backup to unwind the installation. Removing provenance or deleting rows by an ID range is unsafe.

## Making another collection

Create `Collections/<name>.json` alongside the Item Seeder executable. The bundled collection is embedded and takes precedence over a file with the same name. Choose a different name for a variant. Use lowercase letters, digits, hyphens or underscores, start with a letter or digit and keep the name to 64 characters or fewer.

For example, `Collections/earthenware.json` provides this small selection for `collection:earthenware`.

```json
{
  "eras": ["renaissance"],
  "items": ["preindustrial_kitchen_ewer"],
  "crafts": [],
  "outfits": [],
  "liquids": [],
  "vehicles": []
}
```

All six arrays are required. Use `medieval`, `renaissance` or both as the available sources. Include at least one item. List exact stable keys from the [inspection manifest](../Seeded_Item_Manifest.json), including the category part of craft keys and the registered names for liquids. Leave old keys intact even when a player-facing craft name has changed. Duplicate fields, duplicate entries, unrecognised fields, empty strings and surrounding whitespace are errors.

- Include outfit garments, craft products and failure products, exact item inputs, tools, and the target of a transformation or destruction link. Include a supplier for every required tool tag. A more specialised tool supplies its parent tags.
- Choose recipes with statically identifiable products. Scripted selectors can choose unlisted stock and are rejected. Include catalogue liquids explicitly. Foundation ingredients such as water still come from the prepared world.
- Check that the prepared world supplies the material and liquid tags required by recipes. A tag on a commodity pile can be an additional requirement. The installer checks tag providers in the database, while an offline preview has no live materials or liquids to check.
- Specify each chosen vehicle graph once. Its structural children follow the graph. Independently useful equipment can also be selected on its own.
- The installer creates supporting tags, materials, components, knowledge and programs as needed by the underlying package. An existing world liquid can remain independently owned. The list controls playable stock, not every supporting row in the database.

## Reruns and recovery

A successful install records the collection identity and an order-independent membership fingerprint in `SeederManagedRecords` in the item transaction. The stored answer is a convenience for the next run. A missing or changed definition, an inconsistent collection record, a different collection, or a switch to complete eras cannot silently replace the original selection. Keep the exact JSON with the world backup. Reordering arrays is harmless. Retain key spelling and casing.

Updating the underlying catalogue can revise untouched selected stock while leaving local edits alone. The collection compares the compiled definitions for its selection and installed support records with the last successful installation. Adding unrelated stock to an era does not expand the collection. Changing the membership of an installed world needs a separately planned migration. This release supplies no live pruning or collection-switch operation.

The outfit migration preserves the existing XML. A downgrade to `TEXT` can lose data after a large wardrobe has been saved. See the [outfit storage notes](../../Items/Item_System_Content_Workflows.md#outfit-template-workflow).
