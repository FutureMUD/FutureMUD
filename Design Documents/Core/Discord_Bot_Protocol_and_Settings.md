# Discord Bot Protocol and Settings

## Scope

`DiscordBotCore` connects the engine's TCP notification protocol to Discord and persists the bot's local settings and account links. The bot must tolerate normal TCP fragmentation, reject unauthenticated commands, and preserve account identifiers without culture-dependent formatting.

## TCP framing

Version-two traffic in both directions uses the shared `DiscordBridgeFrameDecoder`: ASCII `FMD2`, a four-byte big-endian payload length, then UTF-8 bytes. The 64 KiB limit applies to the encoded payload, including remote JSON/base64 envelopes. Raw delimiter bytes cannot safely frame arbitrary UTF-16 text.

- a frame split across multiple network reads;
- multiple complete frames in one read;
- empty frames without dispatch;
- a maximum payload of 64 KiB; oversized frames close the connection without a delay or unbounded buffer growth.

The updated bot can detect legacy engine notification framing (UTF-16 terminated by byte 1) for deployment compatibility. Legacy replies retain newline-delimited UTF-16 and escape line breaks. Expanded remote operations require version two; deploy the updated bot before the engine. Do not mix protocols within a connection.

Both endpoints handle complete writes and bounded input; the engine admits at most eight received commands per game-loop pass. Idle peer closure, failed authentication and malformed framing release the connection. The engine discards the partial frame and gameplay continues while the bridge waits to reconnect.

## Authentication and command routing

`login` is the only inbound command accepted before authentication. Its presented secret is compared with the configured `ServerAuth` using an exact, case-sensitive, fixed-time comparison. Empty secrets do not authenticate.

The engine's `DiscordAuthToken`, `DiscordBotIpAddress`, and `DiscordBotPort` static configurations require implementor permission to view or edit in game. Restricting the destination prevents another administrator from redirecting the authentication secret to a different service. Other administrators see setting names with a red `Redacted for Security` placeholder. See [Static Configuration Security](./Static_Configuration_Security.md).

Every recognized command other than `login` is marked as requiring authentication by `DiscordTcpCommandRouter`. Unknown and empty commands are rejected before dispatch. Authentication success and failure retain the existing `authsuccess` and `authfailure` response commands.

Remote requests carry a unique operation ID and Discord invoker/context. The engine resolves a persisted account binding and rechecks current authority, suspension and context. Sensitive compatibility commands also require a verified account at the engine boundary. Public named help uses the public route; the unauthorised where path returns immediately.

The following authenticated engine frames carry the account, court and economy alerts. Each frame has a single destination.

| Frame | Destination |
| --- | --- |
| `accountcreated <account name>` | The bot’s configured admin announcement channel. The bot adds its configured game name. |
| `enforcement <subtype> <channel ID> <message>` | The jurisdiction’s configured channel. The subtypes `trialrequested`, `trialstarted` and `executionpatrol` carry display text. |
| `accountnotification <Discord user ID> <base64 UTF-8 text>` | A private message to that user. The engine checks digest eligibility and records the incident before using this frame. |

Both slash and prefix commands submit the same expanded operations and preserve the invoking guild and channel. Expanded prefix command registration uses the slash groups and their option metadata. Both paths share argument serialization, bridge dispatch and confirmation handling. Compatibility commands share their handlers across the two Discord entry points. For required ranks, bot admin grants, account linking and delivery, see [Discord Remote Operations](./Discord_Remote_Operations.md).

Discord `showaccount` and `showcharacter` requests carry the linked MUD account ID, but the engine remains the authorization boundary: the requester must currently resolve to at least `JuniorAdmin`. Malformed request, requester, or character identifiers are rejected without throwing through the game loop. Account-detail rendering occurs while its `FMDB` scope is alive because the formatter reads account navigation data and related character rows.

`sendchannel` resolves the verified account and uses the first of its characters that passes the channel’s speaker prog. The engine checks live characters and cached characters first. If needed, it queries the account’s non-archived offline player character IDs and loads candidates one at a time until a speaker qualifies. Channel listener checks and the configured Discord echo then use that speaker.

### Map images

The bot requests `map <request ID> <account ID> <room ID> ansi`. An updated engine replies with `request <request ID> mapansi <ANSI map>` using the shared staff map layout. The map uses the account’s line width and ASCII or Unicode preference. The engine caps the map at 25 rooms per side and bounds the exit and conflict detail rows to fit the PNG. It reduces the width symmetrically if needed to fit a complete map within the 64 KiB UTF-8 frame. Older engines can reply with the existing plain `map` payload.

The bot discards terminal control markers, decodes foreground SGR colours, and draws one PNG in memory. It uses the [bundled web client’s 16 ANSI system colours](../../MudClient/MudClientBlazor/Services/AnsiMxpParser.cs#L634) and [default text colour](../../MudClient/MudClientBlazor/wwwroot/css/mudclient.css#L9) on a black background. The fixed-width bitmap glyphs come from [Spleen 8×16 version 2.2.0](https://github.com/fcambus/spleen/releases/tag/2.2.0). The embedded glyph file stores the codepoint and 16 bitmap rows from each upstream BDF glyph, with its license shipped alongside the bot. The renderer writes RGB scanlines with .NET zlib compression and requires no installed fonts or graphics stack.

## Story delivery and receipts

Migration `20261226023543_DiscordStoryDispatch` adds `DiscordAccountLinks.EventAlertsEnabled` (off), `Boards.DiscordChannelId` (unset) and `DiscordStoryDispatches`. No existing board is published on upgrade. Update both endpoints and enable `UseDiscordBot`. When the switch is off, the engine skips the bridge connection at startup, refuses reconnects and suppresses outbound messages. Incoming `events.*` operations use the existing authenticated v2 `remote` request and confirmation protocol. Both Discord command forms submit an assignment ID, prompt fingerprint and reply when answering a question. The engine checks the link, status, character, availability, path and current options on every confirmation. Only the game owns answer state. See [private Scripted Events](Discord_Remote_Operations.md#private-scripted-events).

Private replies may include `EventControls` alongside the printable command instructions. This field contains the page, assignment IDs, visible choice count, prompt fingerprint and requested panel as applicable. It never carries question or reply text. Older bots can ignore it. The bot builds user-specific controls from this field. Buttons and text forms submit the same `events.list`, `events.show` and `events.answer` requests as typed commands. Only the original, short-lived confirmation can commit a response. A completed replay has no controls or personal text.

For outbound messages the engine sends `storydelivery <base64>`. The decoded UTF-8 JSON contains a stable GUID `Id`, `Kind` (`event` or `board`), unsigned Discord `Destination` and `Text`. The bot only accepts authenticated v2 deliveries. It opens a DM for an event and requires a guild channel for a board. A missing or mismatched destination fails the delivery. A failed DM never falls back to a public channel. It neutralises mentions and links, splits long messages and returns `storyreceipt <id> ok` after the final chunk or `storyreceipt <id> failed` on a delivery error.

The engine polls about every 15 seconds while connected. It selects up to eight due subscriptions and up to eight pending deliveries per pass. A unique source reference binds each receipt to one event assignment or new board post. Source deletion removes its dispatch. A retry checks the current destination, eligibility and availability again. Scripted Event notifications never load a character or evaluate a filter prog. The original title and body stay on the board post. Board text over 6,000 UTF-16 code units is shortened with a pointer to the in-game post.

The engine saves the next retry time before sending. A missing or failed receipt retries after 30 seconds with doubling delays, for at most eight attempts. The first successful receipt after a send attempt sets `DeliveredUtc` and cancels retries. Early and duplicate receipts leave it unchanged. An undelivered row with no next attempt is inactive. Delivery has no effect on the story clock. The bot remembers up to 4,096 delivery IDs for 24 hours in memory. Before any chunk succeeds, an edited post can replace an unsent version. Once sending starts, that version finishes consistently. A lost receipt on a completed delivery can be acknowledged again. A bot restart or an ambiguous network failure can still produce a duplicate external message.

## Settings and account links

The [in-place updater](FutureMUD_Website_and_Publishing.md#update-an-engine-or-discord-bot-installation-in-place) keeps both files below. For a standalone installation, run the bot from the directory containing its executable so a restart uses the same settings and account links.

`settings.json` must deserialize to a non-null settings object with a positive port, non-empty token, server authentication secret, and game name, plus non-null prefix, administrator, and custom-reaction collections. Malformed or incomplete JSON is reported and is not partially applied.

`accountlinks.data` remains a line-oriented comma-separated compatibility format:

```text
<discord-user-id>,<mud-account-name>,<mud-account-id>
```

Numeric identifiers load and save with invariant culture. A malformed account-link line is skipped and counted; it no longer prevents later valid links from loading. Saving retains the established three-field format.

## Verification contract

The normal Discord unit suite covers fragmented and multiple frames, both size-limit paths, Unicode payloads, exact successful and failed authentication, unauthenticated command classification, unknown commands, shutdown modes, valid and malformed main settings, invariant account-link round trips, malformed account-link recovery, and concurrent request-id uniqueness. The tests use callable internal seams and do not require Discord, network delays, or a running engine.
