#Requires -Version 5.1
<#
.SYNOPSIS
Updates a Windows x64 FutureMUD Engine or Discord Bot release in place.
.DESCRIPTION
Run beside MudSharp.exe or DiscordBotCore.exe as the installation owner.
Stop the game and its launcher first. An active standalone bot is restarted.
Use -Check to verify and preview a download without replacing files.
#>
[CmdletBinding()]
param(
	[ValidateSet('engine', 'discordbot')][string]$Product,
	[string]$InstallRoot,
	[switch]$Check
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
if (!$InstallRoot) { $InstallRoot = $PSScriptRoot }
$root = (Get-Item -LiteralPath $InstallRoot).FullName
$executables = @{ engine = 'MudSharp.exe'; discordbot = 'DiscordBotCore.exe' }
if (!$Product) {
	$found = @($executables.Keys | Where-Object { Test-Path -LiteralPath (Join-Path $root $executables[$_]) -PathType Leaf })
	if ($found.Count -ne 1) { throw 'Specify -Product engine or -Product discordbot and the correct -InstallRoot.' }
	$Product = $found[0]
}
$Product = $Product.ToLowerInvariant()
$exe = $executables[$Product]
$binary = Join-Path $root $exe
if (!(Test-Path -LiteralPath $binary -PathType Leaf)) { throw "Missing $binary. This updater requires an existing installation." }
if (($env:PROCESSOR_ARCHITEW6432, $env:PROCESSOR_ARCHITECTURE) -notcontains 'AMD64') { throw 'Only Windows x64 is supported.' }

function Get-InstalledProcess {
	Get-Process -Name ([IO.Path]::GetFileNameWithoutExtension($exe)) -ErrorAction SilentlyContinue |
		Where-Object { $_.Path -eq $binary }
}

function Start-InstalledBot {
	$bot = Start-Process -FilePath $binary -WorkingDirectory $root -WindowStyle Hidden -PassThru
	if ($bot.WaitForExit(2000)) { throw "Discord bot exited during startup. Check the bot logs in $root." }
}

function Install-VerifiedFiles([string]$Archive, [string]$Work) {
	Add-Type -AssemblyName System.IO.Compression.FileSystem
	$targets = @($root)
	# Start-MUD copies the staged release back into the game directory on every start.
	if ($Product -eq 'engine' -and (Test-Path -LiteralPath "$root\Binaries\$exe" -PathType Leaf)) {
		$targets += Join-Path $root 'Binaries'
	}
	$extra = if ($Product -eq 'engine') { 'Readme.txt' } else { 'Assets/Spleen-LICENSE.txt' }
	$files = @($extra, 'Update-FutureMUD.ps1', $exe)
	$changes = @()
	$zip = [IO.Compression.ZipFile]::OpenRead($Archive)
	try {
		foreach ($name in $files) {
			# Use only fixed release paths, never local settings or paths supplied by the ZIP.
			$entries = @($zip.Entries | Where-Object { $_.FullName.Replace('\','/') -eq $name })
			if (!$entries.Count -and $name -ne $exe) { continue }
			if ($entries.Count -ne 1 -or !$entries[0].Length) { throw "Missing, empty or duplicate release file: $name" }
			$source = Join-Path $Work ([IO.Path]::GetFileName($name))
			[IO.Compression.ZipFileExtensions]::ExtractToFile($entries[0], $source)
			$hash = (Get-FileHash -LiteralPath $source).Hash
			foreach ($target in $targets) {
				$path = Join-Path $target $name
				$parent = Split-Path -Parent $path
				foreach ($item in @($target, $parent, $path)) {
					if ($item -ne $root -and (Test-Path -LiteralPath $item) -and
						((Get-Item -LiteralPath $item -Force).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
						throw "Refusing to update a linked path: $item"
					}
				}
				if (Test-Path -LiteralPath $path -PathType Container) { throw "Expected a file at $path." }
				if ((Test-Path -LiteralPath $path) -and (Get-FileHash -LiteralPath $path).Hash -eq $hash) { continue }
				$stage = Join-Path $Work "new-$($changes.Count)"
				[IO.File]::Copy($source, $stage)
				$changes += [pscustomobject]@{ Path = $path; Stage = $stage; Backup = "$stage.old" }
			}
		}
	} finally {
		$zip.Dispose()
	}

	if (!$changes.Count) { Write-Host "$Product is up to date."; return }
	foreach ($change in $changes) { Write-Host "Update $($change.Path)" }
	if ($Check) { Write-Host 'Check only. Nothing installed.'; return }

	$running = @(Get-InstalledProcess)
	if ($running.Count -and $Product -eq 'engine') { throw 'Stop the game cleanly and exit its launcher before updating.' }
	if ($running.Count -gt 1) { throw 'Multiple bots use this installation. Stop them manually first.' }
	if ($running.Count) {
		if (!(Test-Path -LiteralPath "$root\settings.json" -PathType Leaf)) { throw 'Missing settings.json. Stop the bot and restart it from its normal working directory.' }
		Stop-Process -InputObject $running[0] -ErrorAction Stop
		if (!$running[0].WaitForExit(15000)) { throw 'The Discord bot did not stop.' }
	}

	$installed = [Collections.Stack]::new()
	try {
		foreach ($change in $changes) {
			[IO.Directory]::CreateDirectory((Split-Path -Parent $change.Path)) | Out-Null
			if ([IO.File]::Exists($change.Path)) {
				[IO.File]::Replace($change.Stage, $change.Path, $change.Backup)
			} else {
				[IO.File]::Move($change.Stage, $change.Path)
			}
			$installed.Push($change)
		}
		if ($running.Count) { Start-InstalledBot }
	} catch {
		$failure = $_
		foreach ($change in $installed) {
			if ([IO.File]::Exists($change.Backup)) {
				[IO.File]::Replace($change.Backup, $change.Path, $change.Stage)
			} else {
				[IO.File]::Move($change.Path, $change.Stage)
			}
		}
		if ($running.Count) { Start-InstalledBot }
		throw $failure
	}
	Write-Host "Updated $Product in $root."
}

$work = Join-Path $root ('.futuremud-update-' + [guid]::NewGuid().ToString('N'))
$complete = $false
New-Item -ItemType Directory -Path $work | Out-Null
try {
	$archive = Join-Path $work 'release.zip'
	$uri = "https://futuremud.com/downloads/$Product/latest/win-x64"
	Add-Type -AssemblyName System.Net.Http
	$response = $null
	$client = [Net.Http.HttpClient]::new()
	try {
		$response = $client.GetAsync($uri, [Net.Http.HttpCompletionOption]::ResponseHeadersRead).GetAwaiter().GetResult()
		$response.EnsureSuccessStatusCode() | Out-Null
		$expected = $response.Headers.GetValues('X-Checksum-SHA256') | Select-Object -First 1
		$stream = [IO.File]::Create($archive)
		try { $response.Content.CopyToAsync($stream).GetAwaiter().GetResult() | Out-Null }
		finally { $stream.Dispose() }
	} finally {
		if ($response) { $response.Dispose() }
		$client.Dispose()
	}
	if ($expected -notmatch '^[a-fA-F0-9]{64}$' -or (Get-FileHash -LiteralPath $archive).Hash -ne $expected) {
		throw 'Missing or incorrect release SHA-256. No files were installed.'
	}
	Install-VerifiedFiles $archive $work
	$complete = $true
} finally {
	if (!$complete -and (Get-ChildItem -LiteralPath $work -Filter '*.old')) {
		Write-Warning "Previous files retained in $work."
	} else {
		Remove-Item -LiteralPath $work -Recurse -Force
	}
}
