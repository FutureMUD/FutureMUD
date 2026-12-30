# FutureMUD Website and Publishing

## Purpose

`FutureMUD.Web` is the public project home for the FutureMUD engine. It replaces the engine-specific About and Downloads material previously hosted by LabMUD, while LabMUD remains an independent game site. The website is a stateless ASP.NET Core Razor Pages application targeting .NET 11. It has no accounts, CMS, analytics database, or connection to a game database.

## Public content model

Authored pages live in `FutureMUD.Web/Content/Pages`. News lives in `FutureMUD.Web/Content/News`, while release and website patch notes live in `FutureMUD.Web/Content/PatchNotes`; both dated collections use `YYYY-MM-DD-slug.md` filenames. Front matter requires a title for every document and additionally requires a summary, matching ISO publication date, and comma-separated tags for dated content. `Content/PatchNotes/README.md` documents the authoring workflow and is excluded by the dated filename allowlist. The renderer implements the supported Markdown subset after HTML encoding. Raw HTML is never emitted; links are restricted to relative, HTTP, HTTPS, and `mailto` targets after repeated entity canonicalisation. Control-character, browser-normalised, data, script, and network-path targets are rejected.

Public routes cover the home page, About, Licensing, Getting Started, Downloads, news and RSS, patch-note index/detail pages, builder guides, command documentation, FutureProg functions/types/collection extensions, item components, sitemap, and liveness/readiness probes. The four historical generated HTML filenames and the historical engine About and Downloads paths issue permanent redirects.

The global header remains visible while the page scrolls. Its Documentation disclosure is the canonical discovery point for builder guides, commands, FutureProg functions, FutureProg types, collection extensions, item components, and patch notes. It uses native disclosure semantics and remains keyboard- and touch-operable without JavaScript. Documentation pages repeat these destinations in a compact section navigation. On narrow screens the sticky header wraps without hiding the brand or clipping the disclosure, and anchored content accounts for the header height.

The home, About, Downloads, Licensing, and footer surfaces identify the CC BY-NC-ND 3.0 license, link to Discord support and the public GitHub repository, and explicitly distinguish public source visibility from open-source or open-contribution permission. Getting Started records the .NET 11, MySQL 8.0, email, storage, and memory baseline.

The homepage gameplay carousel uses original screenshots from `FutureMUD.Web/wwwroot/images/gameplay`. It progressively enhances a horizontally scrollable, keyboard-focusable list with previous/next controls, never auto-advances, and respects reduced-motion preferences. Add another optimized image and corresponding `figure[data-carousel-slide]` with meaningful alt text, caption, and updated slide numbering when expanding the carousel.

## Builder guide publication

The website project embeds the Markdown files directly under `Design Documents/Builder Guides/`. The source file stays canonical for both GitHub and the website. The list at `/docs/builder-guides` supports full-text search, a category filter and the same paging as the generated references. Each stable slug has a detail page listed in the sitemap. The collection is available from the website release package independently of the engine documentation export and product-release manifest.

The website validates each guide's slug, summary, category and title and rejects duplicate slugs. The guide renderer uses CommonMark with pipe tables and GitHub-style heading IDs, escapes raw HTML and checks link destinations against the site's link policy. Links between guides resolve to their public detail pages, and relative links to supporting material resolve against the source repository. The [authoring guide](../Documentation_Guide.md#publishing-builder-guides) defines the public audience and how to opt in.

Guide changes trigger website validation and, when merged to `master`, the standard website deployment. The website integration tests load and render the compiled collection before the workflow packages it.

## Documentation catalogue

The versioned contract is in `FutureMUDLibrary/Documentation`. The website links the database-free contract source file directly rather than referencing the full engine library, so its deployment does not carry Entity Framework, MySQL, cryptography, or design-time dependencies. Schema version 1 contains engine/source metadata and five code-backed families:

- command help, including command words, module, permission, audience, administrator text, and conditional variants;
- grouped FutureProg functions and overloads, including parameter names, parameter types, optional parameter help, return type, category, contexts, and general help;
- FutureProg variable dot-reference properties;
- collection extension functions;
- item-component type blurbs and builder help.

`MudSharp --export-documentation <output-path> --source-revision <sha>` runs before normal boot setup. It initializes static registries and the component registration manager, but does not read connection configuration, create boot markers, start TCP listeners, or connect to MySQL. Lists and overloads are sorted, slugs derive from names rather than list positions, and the output file is replaced atomically. A fixed timestamp and revision produce deterministic content. The debug legacy HTML writers consume this same catalogue.

Database-authored help and seeder-profile-specific content are intentionally excluded. The website reads `/var/lib/futuremud-web/documentation/live/catalogue.json`, validates the schema, and reloads it when the file changes. Sanitised, sorted section projections, slug lookup, and filter options are cached per catalogue instance with bounded size and expiry. Public query/filter values are length-bounded; result pages render at most 100 entries and 256 values per filter, even for the accepted 50,000-entry catalogue ceiling. Help text is treated as plain text: MXP tags are removed, known FutureMUD foreground ANSI SGR sequences and colour markers are converted to a fixed CSS allowlist, unknown ANSI instructions are removed, and all other characters are HTML encoded. The complete `#0`-`#O` engine marker palette and canonical Telnet foreground/reset sequences are mapped; FutureProg function, type, variable, keyword, and text colours use the engine's exact dark-mode RGB values.

Detail pages preserve catalogue structure rather than flattening every family into one preformatted block. Command default, administrator, and conditional help render as separate compact variants; FutureProg overloads render as syntax-coloured signatures with context chips and parameter tables; type properties render in a property/return-type/help table; collection extensions show their calling shape and return contract; and item-component blurbs are separated from builder help. Schema-1 catalogues published before per-parameter help was added remain readable: their combined overload help is shown and the parameter table identifies descriptions as part of that function text. No schema-version bump is required for this additive field.

## Product and release contract

`FutureMUD.Web/Configuration/release-products.json` is the central product manifest. It owns tag prefixes, project/version sources, runtime matrices, packaging scripts, retirement state, archive names, test projects, and the Engine documentation requirement. `singleFile` and `includeNativeLibrariesForSelfExtract` are explicit per product: normal stable releases bundle managed and native dependencies into the app host, embed symbols, and deliberately disable trimming because FutureMUD uses reflection-heavy registries. Product content such as Markdown, SQL snapshots, and application settings remains alongside the executable when required. Stable tags must carry an exact three-part project version and point to the exact merged commit containing that version:

- `engine-vX.Y.Z`
- `seeder-vX.Y.Z`
- `discordbot-vX.Y.Z`
- `terrainplanner-vX.Y.Z`
- `mudclient-vX.Y.Z`

The release workflow publishes Windows x64 and the declared Linux x64/ARM64 variants. macOS is not advertised. Matrix jobs test and package independently. Secretless jobs exercise the complete upload/promote flow against a temporary website store; a fresh production-environment job then downloads the verified workflow artifacts and runs only the publisher script captured from protected `master`. Release-tag input, manifest values, project paths, runtime matrices, and commit ancestry are independently allowlisted before outputs are produced. Releases are tag-driven only; the historical backfill workflow is a fixed tag-to-commit allowlist and is not a nightly or general-purpose publishing path. Retired products remain in the public catalogue so their final download stays reachable, but the publishing store rejects new releases and the tag workflow omits their prefixes. `terrainapi` is the first retired product; its API now ships inside `terrainplanner`.

The complete human and Codex procedure is documented in [FutureMUD Release Process](./FutureMUD_Release_Process.md).

## Publishing protocol and storage

Publishing endpoints are under `/api/publishing/v1`. The create operation is idempotent for product, version, and source commit. An upload reports received chunks and accepts 32 MiB chunks with exact `Content-Range` and SHA-256 `Digest` headers. Duplicate identical chunks are harmless; conflicting chunks, ranges, sizes, file names, products, runtimes, and hashes are rejected. Completion assembles to a private candidate and verifies both byte count and full SHA-256 before validation.

The bearer token itself is never stored. Production configuration supplies its hexadecimal SHA-256, startup validation rejects malformed hashes, request authentication hashes the presented value, and comparison uses `CryptographicOperations.FixedTimeEquals`. Routing and the client-address-partitioned application limiter run before publishing authentication, bounding wrong-bearer traffic without allowing one address to exhaust another address's quota. Authentication then runs before JSON model binding or request-body parsing and ignores unmatched publishing-prefix paths. Create metadata is capped at 64 KiB while artifact chunks retain the 32 MiB protocol limit. Publishing also has a separate Nginx rate limit, fixed filename/identifier allowlists, a 4 GiB per-binary-artifact ceiling, a 32 MiB documentation ceiling with nested-entry/string/total-text bounds, and mount-aware free-space checks before draft creation, chunk writes, assembly, and documentation activation. Security allowlists and `Content-Range` parsing use absolute whole-string anchors, so an otherwise valid identifier, version, digest, commit, filename, or range cannot carry a trailing line terminator. Log fields derived from requests or persisted manifests encode every Unicode line ending as visible `\n` text before reaching a provider.

Storage is rooted at `/var/lib/futuremud-web`:

```
staging/{uploadId}
releases/live/{product}
releases/previous/{product}
documentation/live
```

Promotion renames directories on the same filesystem. A process-wide mutation lock serialises creation, promotion and cleanup across product-shared paths. Ref-counted upload locks serialise draft mutations and retire after the last holder. A storage-allocation lock serialises each capacity check with its chunk, assembly or documentation write. Versions increase monotonically and a published version cannot be replaced. This preserves the cache-integrity promise of immutable versioned URLs.

The origin retains one current release per product, including all supported platform archives and any signed update manifest. The previous release and documentation remain available for rollback while promotion is in progress. Documentation is prepared before public mutation. Once commit begins, request cancellation cannot interrupt it. At startup the write-through phase journal rolls a prepared transaction back or completes a committed transaction. The store removes the superseded release, replaced documentation and duplicate uploaded chunks after commit and journal removal. Status receipts remain available for publisher retries. Unfinished drafts and receipts expire after 24 hours of inactivity.

Cleanup runs at startup and hourly. It retries failed deletions and clears legacy copies when the replacement is present. It leaves recovery data alone if initialisation failed or a journal is outstanding. Stale partial assemblies are removed before retry capacity checks. This coordination assumes a single website writer. Multiple processes sharing a data root would require an operating-system, filesystem or database lock. Website application deployments have a separate readiness and rollback policy in the [deployment guide](../../FutureMUD.Web/Deployment/README.md#deploy-helper-behavior-and-recovery).

Versioned downloads enable byte ranges, attachment disposition, strong SHA-derived ETags, immutable one-year caching, publication time, and checksum response headers. A request filename is rejected if it contains a parent reference or either path separator; the selected product, version, and artifact must exactly match the validated persisted manifest; and the filesystem path is then reconstructed from that stored identity, normalized, and checked to remain below the product's live directory. `.sha256` endpoints provide verification text. `/downloads/{product}/latest/{runtime}` is a no-store redirect to the versioned archive.

The public Downloads page presents each product with one aligned release header and a responsive artifact grid. Runtime, archive size, download action, and checksum action stay grouped per artifact; desktop layouts use the available width while mobile layouts collapse without depending on anonymous nested-grid placement.

## Security model and trust boundaries

The threat model assumes an attacker knows the complete repository and deployment design. Security must therefore come from authenticated capabilities, strict validation, immutable revisions, least privilege, and host/edge controls rather than obscurity. The public application has no account, session, database, arbitrary upload, outbound-request, or raw-HTML surface. `AllowedHosts`, canonical redirects, no permissive CORS policy, attachment downloads, response hardening headers, and a restrictive content-security policy constrain the public HTTP surface.

Publishing is the principal application capability. A bearer holder can create, upload, validate, promote, and abandon releases for every product, so the production token must be generated from at least 256 bits of cryptographically secure randomness, stored only as a GitHub production-environment secret, and rotated after any suspected runner, maintainer, or host compromise. Authorization failures and promotions should be monitored. A future trust-boundary upgrade should replace or supplement the shared bearer with GitHub OIDC claim validation and signed release manifests/attestations; separate upload and promote capabilities are also desirable.

GitHub Actions treats repository/tag code as untrusted before production authorization. Action references are full commit SHAs; checkout credentials are not persisted; GitHub context values enter scripts only through environment variables; tag, commit ancestry, product, path, runtime, and manifest values are hard-allowlisted. Compilation, tests, packaging, and end-to-end smoke publishing run without production credentials. Fresh production jobs consume short-lived workflow artifacts and execute deployment/publishing logic captured from protected `master`. Product-level concurrency prevents routine and backfill publications racing each other. Repository rulesets, CODEOWNERS, release-tag restrictions, production-environment reviewers, secret scanning, and push protection remain required GitHub-side controls.

The website project must remain independent of the engine/database dependency graph. A regression test and CI dependency-boundary scan enforce the linked documentation-contract seam. Dependabot covers Actions and both website NuGet projects; the website security workflow performs low-severity NuGet audit enforcement, dependency review, Release tests, and CodeQL on pull requests, protected-branch changes, a weekly schedule, and manual dispatch.

Secret values, data-protection keys, production appsettings, environment files, private keys/certificates, and local infrastructure state are ignored beneath `FutureMUD.Web`. Production values belong in `/etc/futuremud-web/environment`, GitHub environment secrets, Cloudflare scoped tokens, or AWS IAM/SSM facilities. Neither repository configuration nor logs may contain a bearer token, private key, AWS credential, Cloudflare token, origin address intended to remain private, or authorization header.

## Hosting and operations

Kestrel listens only on `127.0.0.1:5070` under a hardened systemd unit. The service has an empty capability set, read-only system/home views, private devices/tmp, namespace/kernel/proc restrictions, and write access only to `/var/lib/futuremud-web`. The broad forwarded-header environment switch is deliberately absent: application code trusts only loopback Nginx.

Nginx terminates origin TLS 1.2/1.3, rejects unknown hosts, restores `CF-Connecting-IP` only from the versioned official Cloudflare CIDRs, overwrites the forwarded address, compresses public text, applies short public timeouts, and grants the publishing path its separate 34 MiB/long-upload policy. The default body limit is 1 MiB. Nginx hides upstream HSTS/cache fields and emits one consistent one-year `includeSubDomains` HSTS policy without preload. Cloudflare must proxy both hostnames using Full (strict), enforce minimum edge TLS 1.2, authenticate/restrict origin access, and bypass cache for publishing and health routes.

Website deployment is independent of product publishing. Install the ASP.NET Core 11 runtime on the website host before merging the framework upgrade because the master deployment is framework-dependent. Changes to the web project, Markdown, or shared documentation contract run the website tests and publish `linux-x64` without secrets. A fresh production-environment job downloads the one-day workflow artifact, transfers it through a restricted SSH account, and invokes the root-owned helper with one exact commit SHA. The helper atomically claims the upload out of the deployment user's directory, seals and hashes a root-owned copy, bounds archive type/path/count/compressed/expanded sizes and free space, extracts to a new read-only release, atomically switches `/opt/futuremud-web/current`, restarts, health-checks, rolls back on failure or signal, and prunes old releases without deleting active/rollback targets. Secrets remain in GitHub environments and `/etc/futuremud-web/environment`; logs go to journald and never include authorization headers. The stronger planned architecture is GitHub OIDC plus S3/SSM so no public SSH or long-lived deploy key is required.


## Update an Engine or Discord Bot installation in place

Run the updater from the directory containing the published executable, as the account that normally runs it. For a ZIP that predates the updater, copy [Update-FutureMUD.ps1](../../scripts/Update-FutureMUD.ps1) or [update-futuremud.py](../../scripts/update-futuremud.py) beside the executable first. The script identifies the product from `MudSharp` or `DiscordBotCore`. If both are present, specify the product explicitly.

1. Back up the installation and, before upgrading the engine, the database. Check the release notes for runtime requirements and migrations.
2. Preview with `-Check` or `--check`. This downloads and verifies the latest stable archive and lists the files that would change. It leaves running processes alone.
3. For the engine, shut the game down cleanly without rebooting and wait for the launcher to exit. For a standalone bot, leave it running if you want it restarted. For a supervised bot, stop it through its service manager first and start it the same way afterwards.
4. Run the update without the check flag. Start the engine with your usual launcher. Check the reported version and, for the bot, confirm it reconnects to Discord and the game.

Windows x64, using Windows PowerShell 5.1 or later, from the engine directory:

```powershell
.\Update-FutureMUD.ps1 -Product engine -Check
.\Update-FutureMUD.ps1 -Product engine
```

Linux, using Python 3.8 or later, from the Discord bot directory:

```bash
python3 update-futuremud.py --product discordbot --check
python3 update-futuremud.py --product discordbot
```

Both scripts accept either `engine` or `discordbot`. Use `-InstallRoot` or `--install-root` to target a different directory. Linux x64 supports both products. Linux ARM64 supports the engine only.

Each update checks the downloaded ZIP against the website's `X-Checksum-SHA256` header before stopping a process or changing release files. The scripts replace only the executable, the packaged readme or font licence and the platform updater. They leave game configuration, start scripts, bot settings and account links in place. If the engine's default `Binaries` directory already contains a staged engine, the updater refreshes that copy too, because the generated launcher reapplies it on every start. Operators with a custom staging directory must keep their launcher and staging contents in sync.

The scripts refuse to stop a running engine. They stop only a standalone bot matching the installation's executable path and restart it in the installation directory. Run the bot with its settings and account links there. A stopped bot stays stopped. Unchanged files require no restart. Replacement failures or an immediate bot exit trigger file rollback. This cannot undo database migrations.

## In-engine updater

From Engine 2.0.0, `DEBUG UPDATE` downloads the no-store latest redirect for the host runtime (`/downloads/engine/latest/win-x64`, `/downloads/engine/latest/linux-x64`, or `/downloads/engine/latest/linux-arm64`) and fails closed on unsupported platforms. The command verifies the response SHA-256, rejects archive entries that escape its configured binary directory, and stages the release for the restart script to apply. It uses `AppContext.BaseDirectory`, which remains valid for single-file applications.

The implementor-only `EngineUpdateBinariesPath` static configuration selects that staging directory. Its default is `Binaries`, resolved relative to `AppContext.BaseDirectory`, which preserves the generated-launcher layout. The owner can set it with `EDITSTATICCONFIG EngineUpdateBinariesPath` to another relative directory or an absolute path only when the restart script has been customised to apply updates from the same location. Lower administrator ranks see a security placeholder and cannot redirect update extraction.

The DatabaseSeeder writes a versioned `Start-MUD.bat` or `Start-MUD.sh` in that installation directory. Both launchers apply a staged `Binaries` payload before starting the engine, honour `BOOTING` and `STOP-REBOOTING`, attempt the engine at most 100 times with a five-second delay between unexpected exits, and return a failing exit code for boot failures, missing engines, failed updates, or exhausted retries. The Unix launcher resolves its own directory and uses owner-only read/write/execute permissions (0700), because it contains database connection details. New files receive that mode at creation; generated files being updated are restricted before writing, and rerunning the seeder also repairs permissions on unchanged generated launchers. Run the seeder and game as the same service/operator account. The Windows launcher quotes all install paths. Seeder-owned launchers are upgraded when their version marker or the recognised legacy template is present. A script without either marker is treated as customised and preserved, including its operator-selected permissions; remove or rename it before rerunning the seeder to regenerate it.
