# OpenAI Integration

## Purpose

FutureMUD uses OpenAI for builder description suggestions, configured GPT threads, FutureProg GPT requests, AI Storytellers, and AI-controlled NPCs. The API key is read from the `GPT_Secret_Key` static configuration. Only implementors can explicitly view or edit this setting in game; other administrators see a red `Redacted for Security` placeholder. The key must never appear in ordinary request output, Discord alerts, or request logs. See [Static Configuration Security](../Core/Static_Configuration_Security.md).

## API and SDK

The engine uses the official `OpenAI` .NET SDK and the Responses API for text generation. Builder description requests use low reasoning effort for a balance of latency and output quality. `GPT_DescSuggestion_Model` selects their model and defaults to `gpt-5.6-terra`; existing games can override that value. AI Storytellers also use Responses, with their own configured models and reasoning levels.

The old `Microsoft.Extensions.AI` and `Microsoft.Extensions.AI.OpenAI` package references were unused and are intentionally absent. Keeping only the directly used official SDK avoids an unnecessary version constraint between the adapter and `OpenAI` packages.

## AI-controlled NPCs

An implementor configures a decision model, effort and spending limits per NPC tier with `ai agent policy`. The optional attention model screens ambient speech using a separate input, output and hourly allowance. Directed speech and an active conversation bypass classification. The runtime reserves the request allowance before sending, records returned usage and keeps the reservation when a submitted request has unknown usage. `ai agent usage <definition>` shows decision and attention totals since boot. The world service and each AI definition have independent activation switches. [Academy teacher builder commands](Academy_Teacher_Implementation_Plan.md)

## Request Lifecycle and Diagnostics

Shared builder/thread OpenAI requests run away from the main game loop and have a 120-second cancellation timeout. Every shared-handler request receives a unique `X-Client-Request-Id`. Console diagnostics record that client reference and, when OpenAI returns a response, its `x-request-id`. These references allow an administrator to correlate a builder-visible failure with the full server log and with OpenAI support without logging the API key.

All exceptions must be caught inside the asynchronous request body. A catch around only the call that schedules background work does not observe later network or API failures. The shared handler therefore routes completion to the success callback and all exceptions, including timeouts and TLS failures, to the failure path.

Builder commands receive a concise failure message and correlation reference. Full exception details go to the server console, while Discord receives a sanitised alert containing only exception type and request references. Network/TLS failures are distinguished from HTTP responses; HTTP failures include the status and OpenAI request ID when one exists.

## Builder Description Suggestions

The following commands share the same OpenAI request and diagnostics path:

- `cell set suggestdesc [<optional extra context>]`
- `item set suggestdesc [<optional extra context>]`
- `itemskin set suggestdesc [<optional extra context>]`

They queue a request immediately and later return either suggestions or a correlated failure. Suggestions are not applied automatically. The builder must use the command's `accept desc <n>` flow to select one.

## Operational Troubleshooting

If a request reports that it could not establish a secure network connection, inspect the full exception in the server console. On Windows, a process launched in a restricted or sandboxed security context can fail TLS setup with `SEC_E_NO_CREDENTIALS` before OpenAI receives the request. Run the MUD under its normal service/user identity with access to Windows TLS credentials; changing the API key or model will not repair that transport failure.

If OpenAI returns an HTTP error, use the client request reference and logged OpenAI request ID to distinguish authentication, model access, rate-limit, and request-validation failures.

## Storyteller runtime

Storytellers use the same pinned OpenAI 2.14.0 SDK through an injectable protocol adapter. Request preparation and tool execution run on the game loop; asynchronous network tasks receive immutable JSON only. Scoped model/reasoning/output settings are preserved for the entire run, with a default 120-second cancellation deadline. Completed, refused, incomplete and failed responses are distinguished before tool execution. Pausing or deleting a storyteller cancels active work and discards queued activity.

New stock uses a fast classifier and a separate narrative model. Explicit stable-prefix caching on verified compatible models uses a developer content breakpoint with a 30-minute lifetime; legacy/unknown models retain provider defaults. Raw protocol JSON supports those fields without upgrading the SDK. Full output items, including encrypted reasoning, survive continuations. `ais usage` exposes numerical usage and cache-write/read counters without exposing narrative content. The full builder, migration and opt-in evaluation contract is in [AI Storyteller Design](AI_Storyteller_System.md).
