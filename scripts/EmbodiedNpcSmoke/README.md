# Test AI Controlled NPCs without calling a model

This is a **local acceptance fixture** for a disposable world and synthetic player data. It serves Responses requests on IPv4 loopback. The game runs its real event, observation, permission, tool, persistence and accounting paths. The test operator supplies decisions. A successful run proves no particular model will choose those decisions.

## Isolate the test

Use an unused local port and a disposable game database. Start with all AI Controlled definitions and the world service disabled. Disable other external integrations on the test world. Run a single game process per database. Never share this test endpoint with a hosted game or an untrusted local user.

From the repository root in PowerShell, start a dedicated fixture.

```powershell
New-Item -ItemType Directory -Force .artifacts/embodied-smoke
python scripts/EmbodiedNpcSmoke/scripted_responses.py --port 4507 --summary .artifacts/embodied-smoke/usage.jsonl
```

In another terminal build a **separate configuration** and set the endpoint for that game process.

```powershell
dotnet build MudSharpCore/MudSharpCore.csproj -m:1 -c NpcAcceptance -p:NpcAgentFixture=true
$env:FUTUREMUD_NPC_TEST_RESPONSES_URL = 'http://127.0.0.1:4507/v1'
```

Launch the resulting MudSharp server for the disposable world using the normal local test procedure. Give the isolated database a nonempty dummy value for `GPT_Secret_Key`. The fixture build substitutes the fixed credential `fixture-only` in the NPC transport. The server rejects other credentials. Ordinary builds do not read this endpoint. Never publish an acceptance binary.

## First response

Follow [the quiet clerk walkthrough](../../Design%20Documents/Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md) with one available NPC and a visible player. Configure the [world policy](../../Design%20Documents/AI/AI_Controlled_NPC_Operations.md) but leave it off. Rehearse with `ai agent simulate Meri direct Hello`. Inspect the fixture state before and after. No request should be recorded.

In the second terminal, load a plan. The fixture starts it on the next eligible request, even if that request comes from another NPC. Use one active listener and no timers for this test.

```powershell
$base = 'http://127.0.0.1:4507'
$plan = @{
    label = 'only-when-spoken-to'
    plan = @(
        @{name='speak'; arguments=@{kind='social'; text='I open the office at dawn.'}}
    )
}
Invoke-RestMethod "$base/fixture" -Method Post -ContentType application/json -Body ($plan | ConvertTo-Json -Depth 8)
```

1. Activate the clerk definition and world. Verify no submission before speaking. Say `tell Meri When do you open?` once. Expect one native utterance from the clerk in an intelligible language, and one decision in `ai agent trace Meri`.
2. Inspect `Invoke-RestMethod "$base/state"`. Expect `index` 1, `requests` minus `start` 1, and no errors. Each completed fixture response reports synthetic usage of 120 input and 30 output tokens.
3. Turn the world off. Send the same request and verify the counter does not change. Restart with the service off and verify the original reply is not replayed.
4. Repeat on a fresh install and an upgraded copy. A busy shared test world, a missing language or a target sharing a name can confound the result. Verify `ai agent check` and the character named in the trace.

## Repeatable variants

Replace `plan` and `label` before each test. Use a unique label. Wait for each response, then inspect the native outcome and request count. A request for a group is a round but does not advance the plan. For role-specific permissions and examples see [the controller](../../Design%20Documents/AI/Embodied_NPC_Controller.md) and [the V1 test record](../../Design%20Documents/AI/AI_Controlled_NPC_V1_Verification.md).

| Change to a step | Check |
| --- | --- |
| `{"http_status":429}` | No visible action, no immediate second transmission of the same request. Check backoff, reservations and a new wake after recovery. |
| `{"name":"speak","delay_seconds":8,"arguments":{"kind":"social","text":"The office is open."}}` | Pause the body or use `npcprivacy on` before the reply. Expect no late speech. After release, a new decision is needed. |
| `{"name":"move","unavailable":true,"arguments":{"target":"stale"}}` | Use on the stationary clerk. The client rejects the unavailable action. No movement. |
| `{"name":"inspect","arguments":{"target":"@find:your inventory"}}` | On an inspector, identify a currently exposed target. Check the following request for a tool receipt before continuing. |
| `{"name":"appraise","arguments":{"mood":"keep","delta":0,"route":"routine","reason":"A visitor just arrived."}}` | Route PC entry to Appraisal. Verify a second request to Routine, with no action by Appraisal. |

For a load sample, use a single utterance with several eligible listeners. Keep the unconnected speech and item traffic identical between the disabled and enabled arms. Use a plan with an empty `plan` array and the following `fallback` object.

```json
{"name":"speak","delay_seconds":0.45,"arguments":{"kind":"social","text":"Ready for roll call."}}
```

Measure command latency and first and last audible replies. Count calls and decisions separately. Do not enable the peer speech option for this sample. Repeat with speakers competing, a timer enabled and a capacity limit too low for all replies. Watch `ai agent health` for backlogs, interrupted requests and exhausted allowances.

## Controls and cleanup

`@find:` requires one matching current target. `@option:0` chooses the first value in the current argument enumeration. You can declare `group` on a plan step to request discovery when a schema is deferred. `if_offered` branches on an available schema. `if_result` branches on a specific earlier tool receipt in this turn. Unplanned calls default to `wait` if possible. A fixture error such as a missing planned tool is a failed test, even if the game correctly handles its HTTP error.

Stop the game through its normal shutdown command. Stop the Python process with Ctrl+C or start it with `--stop-file <path>` and create that file when finished. Remove the process-local test URL before other work. `--summary` keeps names, timing, sizes and counts without message bodies. `--trace` can include complete private prompts and observations. Use it only for a synthetic test in an access-controlled location and keep it out of version control.
