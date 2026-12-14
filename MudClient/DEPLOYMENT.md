# FutureMUD Web MUD Client deployment

The client is published through the FutureMUD product release flow and downloaded from [futuremud.com/downloads](https://futuremud.com/downloads). Each MUD operator hosts it for their own game; futuremud.com publishes the release package but does not run the proxy for individual games.

If you are setting this up for the first time on a Windows game server hosted in AWS, start with the [plain-English Windows and AWS guide](Deployment/Windows_AWS_Web_Client_Guide.md). It explains the small amount of web-server terminology, uses safe placeholder values rather than a live game's infrastructure, and includes a verification and rollback checklist.

This project deploys as two pieces:

- `web/` is the Blazor WebAssembly client. Serve `web/wwwroot` from a normal HTTPS web address.
- `proxy/` is the ASP.NET Core websocket-to-telnet proxy. Run it on the same server, bound to `127.0.0.1`, and reverse-proxy `/ws` to it.

Recommended production shape:

```text
Browser -> https://play.example.com -> static Blazor files
Browser -> wss://play.example.com/ws -> local proxy on 127.0.0.1:5000 -> local MUD on 127.0.0.1:4000
```

Only ports `80` and `443` should be public. Keep the proxy port private to the server.

## Host requirements

- A running FutureMUD instance reachable from the host. The recommended configuration keeps both services on one machine and uses `127.0.0.1:4000`.
- A public DNS hostname pointing at the client host, plus inbound TCP ports 80 and 443 for HTTPS. Do not expose the Telnet listener or proxy port.
- Administrator/root access to configure the proxy service and reverse proxy, and a current WebSocket-capable browser for players.
- The appropriate `win-x64`, `linux-x64`, or `linux-arm64` release package.

The proxy is self-contained, so the deployed host does **not** need a separate .NET runtime.

Linux additionally requires systemd, bash, curl, unzip, and Caddy v2 managed by systemd. Windows requires an Administrator PowerShell session and Caddy v2. Caddy is deliberately an explicit prerequisite: it owns automatic HTTPS and must not be silently installed or overwrite an operator's existing web-server configuration.

## One-time migration and automated upgrades

MudClient 1.2.0 is the first release with a safe upgrade layout. Its release files are immutable under `releases/<version>`; on Linux they remain root-owned and are not writable by the `mudclient` proxy account because root invokes the updater and verification tools from the active release. `current`, `web`, and `proxy` stay at stable paths so an upgrade does not alter Caddy, DNS, TLS, firewall, MUD, or database configuration. Operator settings are moved to `/etc/mudclient` on Linux and `%ProgramData%\FutureMUD\MudClient` on Windows.

To migrate an existing 1.0.1 or 1.1.0 Linux installation, download and extract the 1.4.0 archive once, then run the installer with the original archive:

~~~bash
unzip mudclient-1.4.0-linux-x64.zip -d /tmp/mudclient-1.4.0
sudo bash /tmp/mudclient-1.4.0/mudclient-1.4.0-linux-x64/deploy/linux/install-mudclient.sh \
  --archive "$PWD/mudclient-1.4.0-linux-x64.zip" --migrate
~~~

The command keeps the old release as a rollback target, copies proxy and browser settings to durable locations, and retains the existing Caddy configuration. It briefly restarts only the private proxy, so connected browser sessions disconnect and can reconnect; the MUD itself is not restarted.

For every later update, run one command as root:

~~~bash
sudo /opt/mudclient/current/deploy/linux/update-mudclient.sh
~~~

Use `--check` to inspect the signed latest manifest without changing files, or `--rollback` to activate the previous local release. The updater verifies an Ed25519-signed manifest and archive SHA-256 before staging, preserves two prior releases, and restores the prior release if the proxy health check fails.

On Windows, extract the 1.4.0 archive once and run this from an elevated PowerShell window:

~~~powershell
& 'C:\staging\mudclient-1.4.0-win-x64\deploy\windows\Install-MudClient.ps1' `
  -ArchivePath 'C:\Users\Administrator\Downloads\mudclient-1.4.0-win-x64.zip' -Migrate
~~~

Version 1.3.2 retains the resilient 1.2.0-1.2.4 migration path. It stops the legacy proxy scheduled task and any remaining proxy process before moving the old directories, completes a partially moved legacy `proxy`/`web` pair, reuses the preserved legacy release, and replaces an inactive staged copy before retrying. It also supplies the required .NET Windows Service lifetime for the native `MudClientProxy` service. If activation fails, the legacy task is restored to its previous running state, rollback warnings are reported separately, and the original activation error remains visible.

If a failed earlier migration left stale `current`, `web`, or `proxy` links, stop the proxy and remove only those reparse points before retrying. This does not remove ordinary configuration directories:

~~~powershell
$installRoot = 'C:\MudClient'
Stop-Service -Name MudClientProxy -Force -ErrorAction SilentlyContinue
foreach ($name in @('current', 'web', 'proxy')) {
  $path = Join-Path $installRoot $name
  $item = Get-Item -LiteralPath $path -Force -ErrorAction SilentlyContinue
  if ($item -and (($item.Attributes -band [System.IO.FileAttributes]::ReparsePoint) -ne 0)) {
    & cmd.exe /d /c "rmdir /q `"$path`""
  }
}
~~~

Later Windows updates use:

~~~powershell
& 'C:\MudClient\current\deploy\windows\Update-MudClient.ps1'
~~~

`-Check` and `-Rollback` are the equivalent diagnostic and local rollback actions. The migration replaces the old proxy scheduled task with the `MudClientProxy` Windows Service but leaves the Caddy task and Caddyfile untouched.

## Linux automated first install

After verifying the website's published SHA-256 checksum, extract the downloaded package to `/opt/mudclient` and run the installer from that directory:

~~~bash
unzip mudclient-1.4.0-linux-x64.zip -d /tmp/mudclient-package
sudo bash /tmp/mudclient-package/mudclient-1.4.0-linux-x64/deploy/linux/install-mudclient.sh \
  --archive "$PWD/mudclient-1.4.0-linux-x64.zip" --domain play.example.com
~~~

The script creates the unprivileged proxy service, writes the exact trusted public origin, adds an isolated Caddy site fragment, validates Caddy before reload, and checks the private health endpoint. The selected domain must already resolve to the host. To connect to a MUD on a private network rather than the same machine:

~~~bash
sudo bash /tmp/mudclient-package/mudclient-1.4.0-linux-x64/deploy/linux/install-mudclient.sh \
  --archive "$PWD/mudclient-1.4.0-linux-x64.zip" --domain play.example.com --mud-host 10.0.0.20 --mud-port 4000
~~~

Use `CADDY_CONFIG` and `CADDY_FRAGMENTS_DIR` for nonstandard Caddyfile locations. The installer saves `.before-mudclient-install` backups of the files it changes; review those and take a normal deployment backup before upgrading an existing installation.

## Automated tests

The [MudClient Tests workflow](../.github/workflows/mudclient-tests.yml) runs the existing client, WebSocket proxy and deployment test suite in Release on Windows and Linux. Pull requests and `master` pushes trigger it when `MudClient/`, shared build/package configuration, the default test settings or the workflow itself change. Merge queues and manual dispatches also run both platforms. Each job uses `MudClient/global.json` and retains TRX results for 14 days, including results produced by failed test runs.

To run the same tests locally, start in `MudClient/` with the SDK selected by `global.json`. The test build does not require the WebAssembly tools used for optimized publishing:

```text
dotnet restore MudClientTests/MudClientTests.csproj -m:1 -p:RestoreBuildInParallel=false -p:NuGetAudit=true
dotnet test MudClientTests/MudClientTests.csproj -c Release --no-restore -m:1
```

These tests supplement the release qualification below. They do not exercise a deployed browser session or certify a live server upgrade.

## Build A Release

The production release is created by an annotated `mudclient-v<version>` tag in the FutureMUD repository. The normal product workflow installs the WebAssembly build tools, fails closed if NuGet advisory data is unavailable or any direct/transitive dependency is vulnerable, runs the client tests, produces self-contained Windows x64, Linux x64, and Linux ARM64 packages, smoke-publishes them to a temporary website host, and promotes the validated archives to futuremud.com.

You can also build a local package from a machine with the .NET 11 SDK. For optimized Blazor WebAssembly output, install the WebAssembly build tools once before publishing:

```powershell
dotnet workload install wasm-tools
```

```powershell
.\scripts\Publish-ProductPackage.ps1 -RuntimeIdentifier win-x64 -Version 1.4.0
```

```bash
bash scripts/publish-release.sh linux-x64
```

## Configure The Package

Unzip the release package on the server. The examples below use `/opt/mudclient` on Linux and `C:\MudClient` on Windows.

During a first install, edit the durable proxy configuration at `/etc/mudclient/proxy/appsettings.json` on Linux or `%ProgramData%\FutureMUD\MudClient\proxy\appsettings.json` on Windows:

```json
{
  "MudServer": {
    "Address": "127.0.0.1",
    "Port": "4000",
	"SendProxyProtocol": true
  },
  "WebSocketServer": {
    "Path": "/ws",
	"RequireOrigin": true,
    "AllowedOrigins": [
      "https://play.example.com"
    ]
	},
	"ProxyLimits": {
	  "MaximumConcurrentConnections": 200,
	  "MaximumConnectionsPerIp": 20,
	  "MaximumClientMessageBytes": 65536,
	  "MaximumClientMessagesPerSecond": 30,
	  "MaximumClientBytesPerSecond": 131072,
	  "MaximumMudBytesPerSecond": 2097152,
	  "MudConnectionTimeoutSeconds": 10
  }
}
```

Set `MudServer` to the telnet address and port as seen from the web server. For the intended same-server install, keep `127.0.0.1`.

Keep `SendProxyProtocol` enabled. The proxy sends the real browser address to the MUD before Telnet traffic begins, so the MUD's database-backed `Bans` table, connection flood limit, and registration-IP checks remain the single source of truth for both Telnet and WebSocket users. The MUD trusts PROXY headers only from addresses listed on the optional third line of `Connection.config`. Existing two-line files trust `127.0.0.1` and `::1` for compatibility with the recommended same-host deployment. To use a proxy on another private host, add only that host's exact address; use a blank third line to disable PROXY headers entirely.

`SendProxyProtocol` defaults to `true` when an older durable proxy settings file does not contain the key. Upgrade the FutureMUD engine before this proxy release; older engines do not understand the identity header.

```text
0.0.0.0
4000
127.0.0.1,::1
```

Set `AllowedOrigins` to the exact public web origin. Use `http://...` only for local testing; production should be `https://...`.

Keep `RequireOrigin` enabled in production. It rejects originless WebSocket upgrades as well as browser origins not listed in `AllowedOrigins`. The proxy also applies global and per-address connection ceilings, a MUD connect timeout, a maximum client message size, per-connection client message/byte rates, and a generous MUD-to-browser output ceiling. The packaged defaults accommodate normal play and the client's paced multi-line sender; raise them only after reviewing the public-edge capacity and abuse implications.

The Blazor client defaults to:

```json
{
  "WebSocketServer": {
    "Endpoint": "/ws"
  }
}
```

That is the easiest production setup because the browser automatically turns it into `wss://your-site/ws` when the page is served over HTTPS.

### Custom title, icon, and styling

See [Customise your Web MUD Client theme](https://futuremud.com/client-themes) for a walkthrough for players and site operators.

**Players** can open **Settings → Appearance** and preview a different title, tagline, colour profile, accent, title style, banner position or icon. Choose **Save** to keep these preferences in this browser. **Cancel** or Escape discards the draft. **Use site appearance → Save** removes the personal overrides without changing aliases, hotkeys or display settings. **Reset all** also resets those other settings.

The picker accepts PNG, JPEG and WebP files up to 8 MiB each. The browser scales them to a maximum edge of 1,600 pixels for banners or 192 for icons. If the encoded copy is still too large or browser storage is full, try a smaller file. Images stay in browser storage. Use **Hide banner** for more room to read. Colour profiles style the interface and plain transcript text. The game still controls ANSI colours.

**Operators** can set defaults for everyone without rebuilding. Merge the following example into the public `web/wwwroot/appsettings.json`, keeping your own WebSocket endpoint. Place your own banner and icon in the public `custom/` directory or omit those fields.

```json
{
  "ClientBranding": {
    "Title": "Port Meridian",
    "Tagline": "West Quay",
    "IconUrl": "custom/anchor.svg",
    "BannerUrl": "custom/harbour.jpg",
    "AboutText": "A city at the edge of the sea.",
    "Profile": "Aurora",
    "Accent": "#63f5d3"
  },
  "WebSocketServer": {
    "Endpoint": "/ws"
  }
}
```

- Set `Title` and `IconUrl` for the header, browser tab and About panel. `Tagline` and `AboutText` are plain text. Keep all secrets out of this public file.
- Use local relative asset paths. Put your own artwork under `custom/`. Choose a wide banner with the subject near the centre-right and room for the title on the left. The header crops to fit each screen by default. To keep the entire image visible, enable **Show full scene** or set `FitBanner` to `true`. This takes precedence over the banner position. Omit `BannerUrl` for a compact header.
- Choose `Harbour` (default), `Aurora`, `Ember`, `Gilt`, `Moonlight` or `Contrast`. Override any of `Background`, `Surface`, `Text` and `Accent` with six-digit hex colours such as `#102932`. Keep the background and panels dark so that game output stays legible. Invalid colours fall back to the profile.
- Use `TitleStyle` to choose `Sans` (default) or `Serif`. Set `BannerPosition` to a whole number between 0 (top) and 100 (bottom) to adjust the crop. Omit the setting for the responsive default.
- For additional styling, `web/wwwroot/custom/custom.css` loads last. Profile colours are set on the client itself and take precedence over inherited `:root` values. The included stylesheet has a background example.

The installers preserve these files across upgrades in:

- Linux: `/etc/mudclient/web/appsettings.json` and `/etc/mudclient/web/custom/`
- Windows: `%ProgramData%\FutureMUD\MudClient\web\appsettings.json` and `%ProgramData%\FutureMUD\MudClient\web\custom\`

For an already active installation, edit the durable copies and then copy them into the active web root so the change takes effect immediately. Future upgrades will continue to start from the durable copies:

```bash
sudo cp -p /etc/mudclient/web/appsettings.json /opt/mudclient/web/wwwroot/appsettings.json
sudo cp -a /etc/mudclient/web/custom/. /opt/mudclient/web/wwwroot/custom/
```

```powershell
$config = "$env:ProgramData\FutureMUD\MudClient\web"
Copy-Item -LiteralPath "$config\appsettings.json" -Destination 'C:\MudClient\web\wwwroot\appsettings.json' -Force
Get-ChildItem -LiteralPath "$config\custom" -Force | Copy-Item -Destination 'C:\MudClient\web\wwwroot\custom' -Recurse -Force
```

Reload the browser client after changing the configuration or CSS. Use a hard refresh if the old icon or stylesheet is still cached.

The supplied Caddy and Nginx examples restrict framing and browser capabilities, set a no-referrer policy, prevent content-type sniffing, and use a Content Security Policy compatible with Blazor WebAssembly and FutureMUD ANSI/MXP output. Preserve those headers when integrating the client into an existing site. The proxy should remain bound to loopback so only the trusted local reverse proxy can supply forwarded client addresses.

### Quick Login

Open **Settings > Aliases**. For the standard FutureMUD menu, enter a lowercase **l** as the initial command and your account name as the username. Leave the initial command empty if the game is already asking for an account name.

- **This tab only** is the default. Type or autofill a password, then choose **Save**. Reloading the tab clears the client's copy.
- **Save or update in browser** asks the browser's password manager to save the entered username and password when you choose **Save**. Accept the browser's prompt if it appears. The browser controls whether to retain the entry.
- **Use a saved browser password** works with an existing entry for this site. Press **Login** and select the exact saved username. Cancelling or choosing another account sends nothing. To forget a saved password, delete the entry in your browser. Resetting the client only clears its preferences.

Direct integration requires a top-level secure page, a same-host and same-port WSS proxy, and browser support for [PasswordCredential](https://developer.mozilla.org/en-US/docs/Web/API/PasswordCredential). Local development can use loopback HTTP and WS. Where direct access is unavailable, select **This tab only** and use manual entry or password manager autofill.

The client stores the username, initial command and storage preference locally. It discards legacy passwords in those preferences. Never put a password in a command, hotkey or ordinary alias. When sending a username and password, Login waits up to ten seconds for the standard FutureMUD password prompt before sending the password as a single hidden command. For a customised prompt, log in manually.

The client can load a UTF-8 text file of up to 1 MiB into the command box for review. It never sends a selected file automatically. Newline stacking then sends at the configured pace (100 ms by default), while Quick Login waits 750 ms between its initial command and username. The client and proxy both cap batch/message sizes and rates; these are safety controls, not substitutes for normal FutureMUD account and command permissions.

## Linux Service

The installer creates the unprivileged `mudclient` account and `mudclient-proxy.service`. It launches the stable `proxy` path with `--settings /etc/mudclient/proxy/appsettings.json`; never copy a package over `/opt/mudclient` or hand-edit that generated service during a normal update. The service listens on `http://127.0.0.1:5000`.

## Web Server

Caddy is the simplest cross-platform option. Copy `deploy/Caddyfile`, replace the domain and install path, then run or reload Caddy.

Linux administrators who prefer Nginx can copy `deploy/linux/nginx-mudclient.conf`, replace the domain and install path, enable the site, and add TLS with their normal certificate tooling.

After the web server is running, check:

```bash
curl http://127.0.0.1:5000/health
```

Then open the public web address and connect from the client.

## Windows Service

The installer creates the native `MudClientProxy` service and passes `%ProgramData%\FutureMUD\MudClient\proxy\appsettings.json` as its external settings file. Do not create a scheduled task for the proxy. If the service needs a manual restart after an operator configuration change, use `Restart-Service MudClientProxy` from an elevated PowerShell prompt.

Use the persistent `C:\MudClient\deploy\windows\Caddyfile` as the matching static-file and websocket reverse-proxy example for Caddy on Windows. Its stable web and proxy paths do not change during normal updates.

## Troubleshooting

- If clickable commands, keyboard shortcuts or automatic scrolling fail to initialise, the client warns you and continues connecting. Type commands or scroll manually until you can refresh the page. If command input registration fails, check that the deployed `js/mudclient.js` matches the client build before reconnecting.
- A cursor positioning failure does not retry a sent command. If **Save log** reports a download error, check browser permissions and try again. A browser can also silently block a download.

- If the page loads but connecting fails immediately, confirm the durable proxy `appsettings.json` public origin exactly matches the browser address.
- If `/health` fails locally, check the proxy service logs first.
- If `/health` works but the MUD connection fails, verify the MUD is listening on the configured `MudServer` address and port from the web server.
- If HTTPS is enabled, keep the browser endpoint as `/ws`; do not hardcode `ws://` from a secure page.
