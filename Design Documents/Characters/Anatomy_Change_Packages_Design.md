# Anatomy change packages

**Purpose.** A builder needs to move a courier's wrist to a different attachment. One edit removes the old connection. A second edit makes the new connection. A player holding the post bag should be able to log in between those commands and carry on with the old wrist. If the finished edit would make that player lose the bag, the builder needs to know *before* it takes effect.

## Authoring and review

An anatomy package follows the revision vocabulary used by room overlay packages. A builder opens a named draft, stages edits using body builder commands or `bodypackage set`, and inspects the difference. Surviving parts, limbs and speeds retain their public IDs throughout. The package may touch several prototypes, subject to ownership and inheritance checks. See the [builder guide](../Builder%20Guides/Body_Prototype_Builder_Guide.md#revising-an-occupied-body) for commands, field encodings and a complete courier example.

| State | Who controls the next step |
| --- | --- |
| Proposed | A high administrator can inspect a seeder proposal and adopt it as a private draft. |
| Draft | The author can edit, preview, undo, rebase, discard or submit. Other accounts cannot open the private draft. |
| Submitted | A high administrator can inspect the exact revision, approve it or return it with a reason. The author can reopen it for changes. |
| Approved | A high administrator can queue it for the next startup. Reopening clears approval. |
| Queued | A high administrator can unqueue it before startup. Startup rechecks and applies or blocks that revision. |
| Applied, Blocked, Discarded | Applied and discarded packages keep their receipts. A blocked package can be reopened, corrected, resubmitted and reviewed. |

Under-design data are separate from the gameplay object graph. Ordinary readers, login and saves see published definitions throughout drafting. Structural package commands that do not have an isolated implementation fail before the normal live setters run. Choosing a different default body for a race remains a separate action. It affects newly created bodies; converting existing residents to a different prototype requires a migration.

The package can modify upstream attachment, inherited exclusions, the role or shape of a part, internal location and bone protection, limb membership and spinal dependencies, wearable-size rule selection, positions, thresholds and movement speeds. New part, speed and limb records are allocated at apply. A new part can attach to another new part, serve as the new attachment of an existing part, or become the root of a new limb. References use a package-local key until the transaction allocates the permanent IDs. Existing shared prototypes retain ownership of their parts. Changes to their graph require reviewing their descendants as well.

## Implementation and forced dispositions

The published anatomy keeps its existing tables and IDs. `AnatomyChangePackages` holds the author, status, optimistic concurrency version, typed edit list, published baselines, item policy, reviewer, queueing administrator and last report. `AnatomyPackageSelections` stores the selected package per account. No existing body needs a package row. Private edits normalize to one before/after pair per field. Reverting to the published value removes the difference. New definitions use negative package-local keys until apply.

A baseline fingerprints relevant persisted anatomy in a deterministic order. This also detects edits made by older builders that do not maintain revision counters. A changed descendant, parent, part link or explicit limb membership can invalidate a queue entry. An explicit rebase can adopt a changed baseline when the fields being written still match. A conflicting field must be undone and restaged. Descriptions outside a package can still be edited directly. The structural guard also covers direct edits to in-use standing/flight thresholds, wearable-size rules and existing movement speeds.

Impact previews run on a worker using an independent database context and a consistent read transaction. The inspector reads saved bodies in ID order in batches of 128. It retains the requested page of findings and the exact proposed item dispositions across batches. The game thread delivers the materialized result. Ordinary validation checks the candidate static graph. The startup worker runs after database migration and native item-deletion recovery, before world anatomy or characters are loaded. Each queued package gets a fresh compatibility check and one serializable transaction covering anatomy, item dispositions and the application receipt. A blocked revision records the reason and the remaining queue can proceed. A receipt marked Applied prevents replay.

The default item policy blocks displacement. The author can instead select inventory, drop or delete. Approval of a forced disposition requires a completed impact report for the submitted revision. Queueing requires the administrator to name the reviewed policy again. Startup compares the concrete disposition set against its reviewed fingerprint. A change to affected item identity or destination blocks application even if the same general policy still makes sense.

Inventory retains the body's item link, clears wear/wield state and places the item after existing inventory. Native inventory loading attempts pickup and uses its ordinary room fallback. Drop transfers physical custody to the affected body's room and layer while preserving legal ownership. A secondary character instance supplies its own location. Delete is limited to items for which the inspector can establish safe deletion. The transaction retains a receipt of affected item IDs, bodies, disposition and destination. Staff can page it with `bodypackage receipt`. The draft and policy remain available on the applied package. A force policy does not repair unsupported references to wounds, body-bound effects, implants or amputations. Reversing a published anatomy change requires another reviewed package. Reversing the anatomy cannot recover a deleted item.

### Seeder changes and saved bodies

The interactive installers and replay runner use the same execution service. At the start of a step it identifies prototypes already referenced by races or saved bodies, their ancestors, and the owners of parts granted by races or additional-bodypart merits. Existing equipment, wounds and starter ownership all continue to refer to the published identities. A new independent definition can be seeded directly. A subtype-only part can join an inherited limb when no protected body can have that part. Each body computes limb membership from the parts it actually has. If a rollback removes an ID needed by a proposed edit, the installer reports the dependency and asks the builder to author the definitions together. The installer observes tracked EF writes to protected anatomy across saves. At commit it rolls the affected transaction back, then records representable edits and a fresh baseline in a separate blocking proposal. A retry can reuse an identical open proposal. Unsupported structural changes stop the transaction before publication. Successful earlier transactions in an installer are independent.

The protected boundary covers the standard installer entry points. An operator running external SQL or a tool that writes directly to the database can bypass it. Startup compares queued edits to the current baseline and blocks stale packages, but cannot reverse an external writer's changes. Run the installer during maintenance with the MUD stopped. A blocked package remains blocked until an administrator reviews and queues it again. All saved bodies resolve the same shared prototype on their next load. There is no per-character migration queue.

### Acceptance scenarios

- A wounded courier can keep a held bag and fitted harness when an intact wrist moves between compatible attachments. The temporary detached state stays private across login, logout and restart.
- A mandatory wear location can disappear from a subspecies while its parent and sibling retain that location. The impact report identifies the actual wearer and item, including offline and alternate bodies.
- Inventory, room and delete dispositions affect only the reviewed items. Contents, conflicting custody and unresolvable references can block a disposition. A preview never performs a disposition.
- Changing a wielding part to a wear location with the blocking policy leaves every resident on the published definition while any saved wielded item is at risk. Once the equipment conflict is cleared, the approved revision can apply to the whole prototype.
- An installer update to occupied anatomy rolls back and produces one reviewable proposal across retries. This includes incremental saves, an explicit multi-save transaction, and a final flush by the shared executor. A compatible cosmetic update can commit directly. A queued package with an older baseline must then block at startup.
- A second package with a stale baseline must fail after the first applies. If an affected item changes after review, applying a destructive policy requires a new report. A startup retry must never perform a disposition twice.

The opt-in MySQL regression `SeederAnatomyIntegrationTests` exercises the installer and startup processor together. Use an idle disposable loopback database named `bodyqa_*` or `codex_anatomy_*`. Set `FUTUREMUD_ANATOMY_TEST_CONNECTION` and `FUTUREMUD_ANATOMY_TEST_PART` to that database and a race-bound or occupied Wear or GrabbingWielding part with no competing equipment. The tests restore the fixture's original type and severance wording and remove their own packages.

[Source audit and command repairs](Body_Prototype_Authoring_Review.md) · [Body prototype builder guide](../Builder%20Guides/Body_Prototype_Builder_Guide.md) · [Body forms and persisted character state](Multiple_Body_Form_System.md)
