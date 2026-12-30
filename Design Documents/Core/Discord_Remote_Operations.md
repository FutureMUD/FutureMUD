# Discord Remote Operations

## Purpose and deployment

The Discord integration provides public published information, private linked-account self-service, staff operations, economy analytics and world-authored Discord Hooks. Callers do not need to control a character. The [expansion review](./Discord_Bot_Expansion_Review.md) records the original proposal and the later staff workflows.

Deploy the updated bot before the updated engine. The bot accepts legacy engine notifications as well as version-two frames; the expanded operations require a version-two engine. A legacy bot cannot read the new engine framing. Existing prefix commands remain available, with sensitive results delivered privately.

Run the normal engine database upgrade. The original Discord migration creates `DiscordAccountLinks`, `DiscordHooks`, `DiscordIntegrationSettings` and `DiscordRemoteInvocations`. Migration `20261125040236_AddDiscordEconomyRiskDigest` adds each recipient’s subscription and last observed incidents to their account link. Existing and new links start opted out. The engine owns these records. The bot keeps a local `accountlinks.data` mirror for legacy commands.

Configure the Discord application with the bot and application-command installation permissions. The bot registers the standalone commands and the `/game`, `/account`, `/events`, `/admin`, `/justice`, `/npc`, `/storyteller`, `/economy` and `/hooks` groups. All of these commands also accept the configured message prefix or a bot mention. Set the engine’s `UseDiscordBot` configuration to true to enable the bridge. Each privileged request checks the linked MUD account’s current authority.

Bot settings include explicit installation-owner Discord IDs for bot administration. Protect the bot token and shared bridge secret. Bind the listener to loopback for same-host deployment; explicitly select a private interface/protected transport when deploying across hosts. Existing engine connection/authentication settings remain implementor-restricted.

## Account ownership and privacy

While logged into a character on the game, use `/register account:YourAccount` or `!register YourAccount` and accept the in-game proposal. Acceptance persists the authoritative engine binding before the bot acknowledges it. Repeat this step if you linked on an older release that stored links only in the bot. Check the engine binding with `/account linkstatus` or `!account linkstatus`. Examples use `!` for the configured prefix.

There is one Discord user per linked account and one linked account per Discord user in a game database. Unlink before changing accounts. Suspended accounts cannot use linked remote operations.

Account commands show link status, resource balances, application status, current draft options and notification preferences. They scope data to the verified account. Draft options use read-only stage providers against the actual owned application; they never instantiate a selection screen or advance the draft. Free-text stages and non-persisted intermediate screen progress require continuing in game.

Application decisions and staff messages can be delivered privately when the account opts in with account notifications. Delivery failure never falls back to a public channel. Unlinking revokes pending account confirmations and future account notifications.

Slash results are ephemeral. Expanded prefix commands and sensitive compatibility responses use direct messages. The bot keeps those results private when it cannot deliver a DM. Use `/help` or `!help` for the account and authorisation walkthrough. For prefix syntax, type a group by itself, such as `!economy`. Supply option values in order or by name, such as `!justice status page:2` or `!justice status jurisdiction:"North Court" page:2`. For `hooks run`, put the hook arguments last to pass them through with their quotes intact.

Both command forms use bold labels for fields and fixed-width blocks for tables and diagnostics. Each part of a long fixed-width report has its own code fence. Ordinary replies show the result directly. Confirmation prompts and unsuccessful outcomes retain their status headings.

## Private Scripted Events

Use a verified account with Player authority or higher. The usual server and channel restrictions apply, including to direct-message requests. Use the slash commands in an allowed server if direct-message commands are restricted. Never type a private answer into a public channel as a prefix command. Discord can show the original message to other people even when the bot refuses to process it.

Choose **Open inbox** on a reminder or run `/events list`. Open an assignment by number and read to the final page. Press an **Option** button or use **Write reply** for a free-text question. Submitting the form gives you a private preview. Check the character and the full answer. Only **Confirm** records the answer. Use **Continue** to read the next question, or return to the inbox to choose a different event.

The inbox shows five assignments per page. The bot offers numbered buttons for up to twenty choices. For larger sets, use the typed command below. A button in a DM follows the same server and channel restrictions as a typed DM. If those restrictions exclude DMs, use `/events list` in an allowed channel.

| Task | Slash command | Prefix example in a DM |
| --- | --- | --- |
| List due assignments across your characters | `/events list` | `!events list` |
| Read the current question, with an optional page | `/events show id:34 page:1` | `!events show 34 1` |
| Choose the first visible option | `/events answer id:34 prompt:<code> response:1` | `!events answer 34 <code> 1` |
| Submit a written response | `/events answer id:34 prompt:<code> response:I left at noon.` | `!events answer 34 <code> I left at noon.` |
| Check the private alert preference | `/events alerts` | `!events alerts` |
| Turn alerts on or off | `/events alerts enabled:true` | `!events alerts false` |

For typed replies, use the assignment ID in the list and the current prompt code from `show`. Inspect all pages before answering. Each reply is final once confirmed. Check the character and the full answer, then press **Confirm** within two minutes and before any event deadline. Written replies accept up to 4,000 UTF-16 code units, subject to the client’s input limit. A longer response can be written in game.

Conditional choices, text, branch targets, personal opinions, weighted ballots and consequence progs all run in the MUD. The engine resolves the assigned character, even when offline, without logging them in or making them issue a command. The final answer completes the normal journal entry. If an in-game session stopped on a final result screen, `show` can offer **Finish event** or the typed response `finish`. The invitation and the record remain accessible in game without Discord.

A character can be in only one place in the questionnaire. If their available answers or eligibility change, or another session gets there first, reopen the event. If the connection drops during confirmation, check `/events list`, `show` and the character journal before trying again. A repeated completed request returns a private status message. The engine retains the request fingerprint and status without storing private prompts, text answers or results in the Discord action log. An uncertain on-choice effect requires the usual [staff recovery](../Builder%20Guides/Scripted_Login_Events_Builder_Guide.md#recover-an-interrupted-consequence).

Scripted Event DMs are an independent opt-in. Existing links start with alerts off. A DM announces availability without exposing the title, character, question or answer. Newly subscribed players can receive reminders for already due assignments. Disabling alerts leaves both the Discord inbox and in-game event menu usable.

## Bot administrator access and MUD rank

An installation owner can grant bot administrator access with `/authorise user:@StaffMember` or `!authorise @StaffMember`. This adds that Discord ID to `AdminUsers` in this bot’s `settings.json`. The owner is identified by `OwnerUserIds`. When that list is empty, the first entry in `AdminUsers` is the owner. Each bot installation has its own list.

To use `/map room:123` or `!map 123`, the Discord user must be on that bot’s administrator list and have an active, verified MUD account ranked JuniorAdmin or higher. Re-register and accept in game if the bot already knows your account but the engine has no verified link. Other compatibility staff commands also use the bot administrator list and check the MUD rank required by their operation.

The bot returns the staff map as one PNG, with fixed-width glyphs, ANSI foreground colours and a black background. The centre room uses the same occupancy checks as nearby rooms. The `P` marker means a player character occupies that room. Slash requests get an ephemeral attachment, and prefix requests get a DM. With an older engine the bot can still draw the plain-text map it receives. Update the engine as well to get the terrain and marker colours.

Discord uses the same layout as the in-game staff map, with the live room overlays. The grid follows horizontal compass exits and shows diagonals at room corners, with inset marks for one-way exits and door states. If an admin sets a map span, one line crosses the gap to the destination. The text below lists named and vertical exits, along with bridge continuations when a span cannot be drawn. Run `/map room:<id>` or `!map <id>` to centre on a linked room. The conflict marker identifies incompatible compass placements. The list headings show how many links or conflicts are included when there are more than the image can display. See the [staff map legend and builder workflow](../Builder%20Guides/Room_Building_Builder_Guide.md#staff-map).

The expanded staff commands get their authority directly from the linked MUD account’s current rank. Each command enforces its required rank and context. Bot-access revocation also checks installation ownership. The server’s Discord roles and the user’s appearance in the command picker do not grant MUD authority.

## Publishing public information

HighAdmin staff can configure [one-way board mirrors](../Builder%20Guides/Boards_and_Helpfiles_Builder_Guide.md#mirror-a-public-board-to-discord) with `discordconfig mirror`. This routes new public posts to a designated guild channel. Private event replies have no channel fallback.


`/game landmarks` lists up to 20 visible room landmarks in room ID order. Use the last ID with `/game landmarks after:<id>` for the next page. Use `/game landmark id:<id>` for the room description, terrain, meeting-place and safe-quit flags, and any visible landmark text.

An active, verified JuniorAdmin or higher sees every landmark and its extra texts. Everyone else, including unlinked users and Guides, sees a landmark when it has no applicability prog or the prog succeeds with true for the room and a null character. Extra text has its own character prog and must also pass for a null character. Both commands apply the same visibility rule. An unknown ID and a hidden ID produce the same reply. Discord has no character sphere or starting room. Room names and descriptions use the fallback branches of trait, writing and signed-language markup.

HighAdmin staff can publish information using the in-game discordconfig command. Mapping values are JSON objects; quote characters in those objects are significant.

```text
discordconfig set game.info Connect to mud.example.org:4000. Rules: https://example.org/rules
discordconfig set game.places {"harbour":123,"capital":456}
discordconfig set game.calendars {"civil":1}
discordconfig set game.chargenguide {"overview":"Getting Started","roles":"Character Roles"}
discordconfig show game.places
```

Place aliases identify explicitly published rooms for neutral clock/weather reports. They do not disclose a caller character's location, body temperature or knowledge-dependent forecast. Calendar aliases publish selected calendars. Chargen guidance maps topics to public helpfiles; it does not publish the administrative race/culture catalogue or substitute for actual draft eligibility.

Optional security.guilds and security.channels settings restrict remote calls to comma/space-separated Discord IDs. The value none clears a restriction. With a restriction set, a DM or other context whose IDs do not match is denied too.

## Staff and economy actions

The bot sends an account creation message to its configured admin announcement channel after the MUD saves a new account, including when email verification is enabled. Set `AdminAnnounceChannelId` and `GameName` in the bot’s `settings.json`. For example, staff in that channel would see “A new account called **Morgan** has been created on **ExampleMUD**”.

Justice announcements use the channel set by `legalauthority set discord <channelid>` for each jurisdiction. An accepted `requesttrial` announces the request. An NPC judge's courtroom introduction or a player judge summoning the defendant announces the start. An execution patrol announces its route when the staffed patrol launches, including when a prisoner successfully brings their execution forward. The bot needs permission to view the selected channel and send messages there. Each announcement is best effort. An unavailable channel drops that announcement and the bridge continues processing later events.

The additional staff actions provide application queues, bounded account search, staff-note read/add, resource award/deduction, account ban/unban, explicit maintenance settings, connections, performance/census reports, resource audits, action history and bot-access revocation.

Guide can inspect the permitted application queue. Account search/notes/resources start at JuniorAdmin, with resource-specific award rules retained. Ban/unban/maintenance require SeniorAdmin; connection reports require HighAdmin. Bot-access revocation additionally requires installation-owner policy and engine Founder authority. The caller cannot revoke themselves.

Mutating actions use a short-lived confirmation tied to the exact caller, arguments and current target state. Select **Confirm** in the private slash reply or the bot’s DM for a prefix request. Both forms retain the guild and channel of the original command for the engine’s context checks. Resource changes retain award limits/time checks, balance updates, notes and notifications. Account bans retain self/hierarchy checks, suspension, notes and active-session closure. Maintenance requests set an explicit flag/value rather than blindly toggling it.

Economy reports/manual snapshots require Admin; configuration changes require HighAdmin. Reports cover summary, aggregate money, detailed holdings, transaction volume, PC income, employment, trends, wealth, risks, snapshot status and transaction search. Mutations cover manual capture and validated snapshot configuration. `/economy search query:"character 42 ledger shop before 200:Shop:1"` accepts the in-game economy search query, including the exact `before` cursor from the preceding page; prefix users can use `!economy search "character 42 ledger shop before 200:Shop:1"`. Search uses the engine's queued search path so database work does not block the game thread. The engine rechecks the linked account's permission and Discord context before returning results. Replies remain private. The engine's invocation history records the query and a short outcome. The private reply contains the report.

### Economy risk digest

A linked Admin or above can use `/economy digest enabled:true` to receive private Discord messages. Omit `enabled` to check the subscription or use `enabled:false` to turn it off. Each link starts opted out. Unlinking removes the subscription. The engine checks current account status and authority before dispatch.

On the next connected economy heartbeat, subscribers receive current reserve shortfalls by economic zone and currency and any overdue scheduled snapshot. A change in the size of a shortfall sends no further alert. Restoring coverage sends a clearance and a later shortfall starts a new incident. A scheduled snapshot more than ten minutes late alerts once until the schedule recovers. See `/economy risks` and `/economy snapshotstatus` to investigate.

The engine persists each recipient’s observed incidents before handing the message to the bot. Reconnecting compares current conditions with that record. A successful scheduled capture re-arms the overdue alert even if Discord was offline during recovery. A reserve shortfall that opens and clears entirely between checks can go unseen. If Discord rejects a DM or delivery is interrupted after handoff, that message is not retried.

Use real or MUD-time windows with the appropriate economic zone/period. Report coverage begins at deployment; missing historical data is not zero activity. Global totals use configured currency conversion, and shared control is not necessarily an individual's spendable wealth. Detailed live holdings can include offline data and should be requested deliberately.

## Justice status

A linked JuniorAdmin or above can run `/justice status` to list jurisdictions, then `/justice status jurisdiction:7` or select one by its exact name. The response is private. The report works even when the jurisdiction has no announcement channel.

The waiting list shows each defendant with known charges and a local remand, bail or awaiting-sentencing record once. It distinguishes remand, active bail and at-large status. A hearing already underway occupies the court and removes that defendant from the waiting list. NPC judge availability follows the same courtroom and Judge patrol checks as `requesttrial`. The separate count of connected judges for player-held trials considers their location, character state and jurisdiction authority. Whether a judge can summon a particular defendant also depends on that case.

Active patrols include each launched route, strategy, phase and member count. For longer lists, use the continuation command at the foot of the response. The same page number advances both the waiting list and the patrol list.

## NPC AI overview

A verified SeniorAdmin or above can run `/npc overview` for a private census of active NPCs. It counts each embodied NPC instance, including secondary bodies running their own AI. It reports total NPCs, the number with no individual AI, and two counts for each AI type. For example, an NPC with two Wanderer routines contributes one NPC and two assignments to the Wanderer row. An NPC with several types appears in each relevant row. Group membership is independent, so a member can also appear in the no-individual-AI count.

The same overview lists live group controllers by ID, name, type and member count, including empty groups. Use `/npc group id:42` to inspect one controller’s roster. Each row gives the member’s name, character and instance IDs when available, and group role. Both commands include a continuation when another page is available.

## AI storyteller operations

A verified SeniorAdmin or higher can use the following private commands. This matches the in-game `ais` permission. Use an exact name or the numeric ID from the overview. If two storytellers share a name, select one by ID.

| Command | What staff see or control |
| --- | --- |
| `/storyteller overview` | Up to ten storytellers in ID order, with their paused state, queued batch count, active role, requests, reported input/output tokens and failures. Use `after` to continue. |
| `/storyteller status target:<id or name>` | Per-role usage, retries, incomplete responses, cancellations and dropped events. Waiting work shows batch count, event count and oldest wait by role. The five latest failures show UTC time, role and a short category. |
| `/storyteller pause target:<id or name>` | A confirmation names the storyteller. Confirming cancels its active request and discards work waiting at that moment. |
| `/storyteller resume target:<id or name>` | A confirmation enables the selected storyteller to accept new work. Discarded events stay discarded. |

Queue and active-role figures describe current work. Usage counters and recent failures cover the current server session. The failure history contains categories such as a provider refusal or an invalid classifier decision. Discord saves the selected storyteller's paused setting before acknowledging the change. [AI Storyteller System](../AI/AI_Storyteller_System.md)

## Discord Hooks

A Discord Hook is an explicitly published trusted FutureProg action. It is independent of the perceivable/event hook system: no character, room or item attachment is required.

SeniorAdmin staff create and maintain definitions in game:

```text
discordhook new storm-warning <prog>
discordhook edit storm-warning
discordhook set description Issue the configured regional storm warning.
discordhook set category Events
discordhook set usage <region> <message>
discordhook set authority Admin
discordhook set cooldown 60s
discordhook set confirm on
discordhook set guilds 123456789012345678
discordhook set enabled on
discordhook show storm-warning
```

New hooks are disabled, require confirmation, and default to SeniorAdmin with a 60-second cooldown. Keys use lowercase letters, digits, hyphen or underscore. Optional accounts, guilds and channels restrictions accept IDs or none. Maintainers can inspect/disable restricted definitions, but execution still respects their required authority and context. Editing a definition increments its revision and invalidates outstanding confirmations.

The prog must return Text with exactly these parameters, in order:

| Type | Suggested parameter name | Supplied by |
| --- | --- | --- |
| Number | requesterAccountId | Engine's verified account |
| Text | discordUserId | Authenticated Discord invoker |
| Text | invocationId | Durable unique operation ID |
| Text | arguments | User-authored free text |

There is no Account or DiscordContext FutureProg type. Snowflakes remain text; do not convert Discord IDs through floating-point values. The engine validates compilation/signature and uses status-bearing uncached execution, so a fully-static result cannot suppress repeated intentional invocations.

Discord users discover and execute actions through hooks list/show/run. Use `/hooks history` to find the result ID for a permitted invocation, then supply that ID to `/hooks result invocation:<ID>`. Staff can find action IDs in `/admin actionlog`. Enabled provides an emergency availability switch with higher administrative permission. Disabled/broken hooks cannot execute.

Suitable authored actions include event control, setting-specific reports, approved variable changes, and existing maintenance/restock progs. Native account/economy actions should use their canonical operations. A read-only description does not sandbox a prog: publish only trusted bounded code.

## Execution, recovery and retention

Each request has a globally unique ID. The engine records invoking before a mutation and records its outcome afterward. Repeated delivery of the same ID returns the saved state/result; conflicting reuse is rejected. Account authority, suspension, link, context and action revision are rechecked when confirming.

Confirmations expire after two minutes. Cooldowns and per-user request limits prevent repeated admission; the engine handles bounded batches on its game loop. Prog execution remains on the owning engine thread.

A network/Discord timeout does not cancel a running prog. A failed prog can leave partial effects, and there is no general rollback. Interrupted invoking records become indeterminate on recovery and are never automatically replayed. Inspect the result and world state before deliberately starting a replacement action.

After 30 real days the engine masks detailed request and result text on access and prevents stale writes from restoring it. The daily [discord maintenance job](Server_Maintenance.md) removes stored arguments, output and confirmation details in batches of 500, expiring outstanding confirmations. Minimal IDs, fingerprints and status attribution remain to prevent replay of completed mutations. Disabling the job delays physical redaction. It does not reopen access to old details. Other callers' hook history and results require explicit audit authority and current definition visibility.

The wire uses FMD2, a big-endian payload length and UTF-8. Frames are limited to 64 KiB in both directions, including encoded remote envelopes. Length limits apply after JSON/base64 encoding. Incoming fragments/coalesced frames and complete writes are handled explicitly.

## Checking an installation

For events, use a test account and a private test guild. Check link status, opt in, distribute a future-dated questionnaire and verify that exactly one due alert appears under normal conditions. Use **Open inbox** and open the same event in game. Confirm a numbered answer and check that the earlier in-game prompt cannot replace it. Use **Continue**, send a multiline form, check the preview and confirm. Repeat from a typed command and let the confirmation expire. Check the eventual journal, the consequence count and the absence of answer text in action history. On a dedicated test board, check the route, publish one test notice, revoke the route, then post again. No old or subsequent notice should be copied.


In a permitted Discord channel, try `/game landmarks` and `!game landmarks` before linking an account. Then link a staff account, use `/account linkstatus` to check the binding, and select a jurisdiction with `/justice status` or `!justice status`. If a command is missing from Discord’s picker, check application-command installation and bot registration. If it reports that the game is unavailable, check `UseDiscordBot` and the authenticated bridge connection.

If an announcement is missing, check the destination for that event. Account creation uses the bot’s admin announcement channel, justice uses the jurisdiction’s channel, and the economy digest uses the subscriber’s DMs. An unchanged shortfall is silent even when a subscriber reruns `/economy digest enabled:true`. Use `/economy risks` to inspect the current condition.

Automated coverage includes null-reader landmark filters and missing prog references, per-account digest transitions, storyteller confirmations, scoped court reports, physical NPC instance counts, paginated group rosters, and failed justice-channel delivery.

On a disposable MySQL world, Telnet registration produced an account-created event at the local bridge. The same check exercised public and staff landmark visibility, jurisdiction selection, storyteller pause and resume confirmations, and persistence of a staff member’s economy digest preference. Verify Discord’s command picker, channel permissions and DM delivery in the installed guild.
