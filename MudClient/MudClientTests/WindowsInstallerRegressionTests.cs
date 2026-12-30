namespace MudClientTests;

public class WindowsInstallerRegressionTests
{
	private static string InstallerScript => File.ReadAllText(
		Path.Combine(AppContext.BaseDirectory, "DeploymentScripts", "Install-MudClient.ps1"));
	private static string UpdaterScript => File.ReadAllText(
		Path.Combine(AppContext.BaseDirectory, "DeploymentScripts", "Update-MudClient.ps1"));
	private static string CommonScriptPath => Path.Combine(
		AppContext.BaseDirectory, "DeploymentScripts", "MudClientDeployment.Common.ps1");
	private static string ProxyProgram => File.ReadAllText(
		Path.Combine(AppContext.BaseDirectory, "SourceFiles", "MudWebSocketProxy.Program.cs"));
	private static string ProxyServiceInstaller => File.ReadAllText(
		Path.Combine(AppContext.BaseDirectory, "DeploymentScripts", "install-mudclient-proxy.ps1"));

	[Fact]
	public void RollbackGuardsOptionalPathsAndPreservesTheActivationError()
	{
		RunIsolatedPowerShell("Install-MudClient.ps1", InstallerAstHarness +
			"""
			$InstallRoot = $root
			$location = Get-TestPipeline 'Set-Location' '$InstallRoot'
			& ([scriptblock]::Create($location))
			if ((Get-Location).Path -ne $InstallRoot) { throw 'Installer working directory was not moved.' }
			Invoke-Expression (Get-TestFunction 'Invoke-MudClientRollbackStep')
			$matches = @($ast.FindAll({ param($n)
			    $n -is [System.Management.Automation.Language.TryStatementAst] -and
			    $n.CatchClauses.Count -gt 0 -and $n.CatchClauses[0].Extent.Text.Contains('$activationError')
			}, $true))
			if ($matches.Count -ne 1) { throw 'Could not isolate activation rollback.' }
			$rollback = [scriptblock]::Create('try { throw ''activation-failed'' } catch ' + $matches[0].CatchClauses[0].Body.Extent.Text)
			function Remove-MudClientPath { param($Path) }
			function Remove-MudClientFile { param($Path) throw 'Unexpected file removal.' }
			function Wait-ForMudClientServiceRemoval { throw 'Simulated rollback failure.' }
			function New-Item { param($ItemType, $Path, $Target) $script:links += $Path }
			function Unblock-File { param($LiteralPath, $ErrorAction) $script:unblocks += $LiteralPath }
			function Register-ScheduledTask { throw 'Unexpected scheduled task registration.' }
			function Start-ScheduledTask { throw 'Unexpected scheduled task start.' }
			function Unregister-ScheduledTask { throw 'Unexpected scheduled task removal.' }
			$previousTarget = Join-Path $root 'previous'
			$currentPath = Join-Path $root 'current'
			$releaseServiceInstaller = Join-Path $root 'missing-new.ps1'
			$existingService = $true
			$legacyTask = $null
			$createCaddyTask = $false
			$caddyFileCreated = $false
			$script:unblocks = @()
			foreach ($existingServiceInstaller in @($null, (Join-Path $root 'missing-old.ps1'), (Join-Path $root 'old.ps1'))) {
			    $script:links = @()
			    try {
			        & $rollback
			        throw 'Rollback unexpectedly returned.'
			    }
			    catch {
			        if ($_.Exception.Message -ne 'activation-failed') { throw }
			    }
			    if ($script:links.Count -ne 3) { throw 'Rollback did not continue restoring links.' }
			}
			if ($script:unblocks.Count -ne 1) { throw 'Rollback attempted an absent service installer.' }
			if (-not (Test-Path -LiteralPath (Join-Path $root 'service-attempt'))) { throw 'Existing service installer was not attempted.' }
			""", root =>
				System.IO.File.WriteAllText(Path.Combine(root, "old.ps1"),
					"[System.IO.File]::WriteAllText((Join-Path $env:MUD_TEST_ROOT 'service-attempt'), 'yes'); throw 'service failed'"));
	}

	[Fact]
	public void MigrationRecognisesAndCompletesAnInterruptedLegacyMove()
	{
		var script = File.ReadAllText(CommonScriptPath);

		Assert.Contains("$resumableLegacyPath = $existingLegacyPaths", script, StringComparison.Ordinal);
		Assert.Contains("($hasFlatProxy -or $hasLegacyProxy)", script, StringComparison.Ordinal);
		Assert.Contains("($hasFlatWeb -or $hasLegacyWeb)", script, StringComparison.Ordinal);
	}

	[Fact]
	public void MigrationResumesAProxyMoveWhenTheWebFolderWasAlreadyPreserved()
	{
		if (!OperatingSystem.IsWindows()) { return; }

		var testRoot = Path.Combine(Path.GetTempPath(), $"mudclient-migration-{Guid.NewGuid():N}");
		var installRoot = Path.Combine(testRoot, "install");
		var releaseRoot = Path.Combine(installRoot, "releases");
		var legacyRoot = Path.Combine(releaseRoot, "legacy-20260804000000000");
		Directory.CreateDirectory(Path.Combine(installRoot, "proxy"));
		Directory.CreateDirectory(Path.Combine(legacyRoot, "web"));
		File.WriteAllText(Path.Combine(installRoot, "proxy", "appsettings.json"), "proxy-settings");
		File.WriteAllText(Path.Combine(legacyRoot, "web", "marker.txt"), "legacy-web");

		try
		{
			var command = $". '{EscapePowerShell(CommonScriptPath)}'; " +
				$"$result = Move-MudClientLegacyInstallation -InstallRoot '{EscapePowerShell(installRoot)}' -ReleaseRoot '{EscapePowerShell(releaseRoot)}' -Migrate; " +
				"Write-Output $result";
			var startInfo = new System.Diagnostics.ProcessStartInfo("powershell.exe")
			{
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false
			};
			startInfo.ArgumentList.Add("-NoProfile");
			startInfo.ArgumentList.Add("-Command");
			startInfo.ArgumentList.Add(command);
			using var process = System.Diagnostics.Process.Start(startInfo)!;
			var output = process.StandardOutput.ReadToEnd().Trim();
			var error = process.StandardError.ReadToEnd();
			process.WaitForExit();

			Assert.True(process.ExitCode == 0, error);
			Assert.Equal(legacyRoot, output, ignoreCase: true);
			Assert.False(Directory.Exists(Path.Combine(installRoot, "proxy")));
			Assert.Equal("proxy-settings", File.ReadAllText(Path.Combine(legacyRoot, "proxy", "appsettings.json")));
			Assert.Equal("legacy-web", File.ReadAllText(Path.Combine(legacyRoot, "web", "marker.txt")));
		}
		finally
		{
			Directory.Delete(testRoot, recursive: true);
		}
	}

	[Fact]
	public void InstallerRestagesAnInactiveReleaseLeftByAFailedAttempt()
	{
		var script = InstallerScript;

		Assert.Contains("throw \"Release $version is already active.\"", script, StringComparison.Ordinal);
		Assert.Contains("Remove-MudClientPath -Path $releasePath", script, StringComparison.Ordinal);
	}

	[Fact]
	public void UpdaterCapturesManifestVerificationOutputBeforeReturningTheManifestPath()
	{
		var output = RunIsolatedPowerShell("Update-MudClient.ps1", InstallerAstHarness +
			"""
			$InstallRoot = $root
			$location = Get-TestPipeline 'Set-Location' '$InstallRoot'
			& ([scriptblock]::Create($location))
			if ((Get-Location).Path -ne $InstallRoot) { throw 'Updater working directory was not moved.' }
			function Invoke-WebRequest { param($Uri, $OutFile) [System.IO.File]::WriteAllText($OutFile, '{}') }
			$deploymentTool = Join-Path $root 'verify.ps1'
			Invoke-Expression (Get-TestFunction 'Get-SignedLatestManifest')
			$env:MUD_VERIFY_EXIT = '0'
			$result = @(Get-SignedLatestManifest -Directory $root)
			if ($result.Count -ne 1 -or $result[0] -ne (Join-Path $root 'update-manifest.json')) {
			    throw 'Manifest function returned verification output on the pipeline.'
			}
			$env:MUD_VERIFY_EXIT = '1'
			try {
			    $null = Get-SignedLatestManifest -Directory $root
			    throw 'Invalid signature was accepted.'
			}
			catch {
			    if ($_.Exception.Message -notlike '*failed signature validation*') { throw }
			    Write-Output 'invalid manifest rejected'
			}
			""", root =>
				System.IO.File.WriteAllText(Path.Combine(root, "verify.ps1"),
					"if ($args[0] -ne 'verify-manifest') { exit 23 }\nWrite-Output 'verification-output'\nexit ([int]$env:MUD_VERIFY_EXIT)"));
		Assert.Contains("verification-output", output, StringComparison.Ordinal);
	}

	[Fact]
	public void InstallerStopsTheLegacyProxyBeforeMovingItsDirectory()
	{
		var script = InstallerScript;
		var findLegacyTask = script.IndexOf("$legacyTask = Get-ScheduledTask", StringComparison.Ordinal);
		var stopLegacyTask = script.IndexOf("Stop-ScheduledTask -TaskName $legacyTaskName", StringComparison.Ordinal);
		var stopLegacyProcess = script.IndexOf("Stop-MudClientLegacyProxyProcess -ProxyRoot $legacyProxy", StringComparison.Ordinal);
		var moveLegacyInstallation = script.IndexOf("$legacyReleasePath = Move-MudClientLegacyInstallation", StringComparison.Ordinal);

		Assert.True(findLegacyTask >= 0);
		Assert.True(stopLegacyTask > findLegacyTask);
		Assert.True(stopLegacyProcess > stopLegacyTask);
		Assert.True(moveLegacyInstallation > stopLegacyProcess);
		Assert.Contains("if ($legacyTaskWasRunning) { Start-ScheduledTask -TaskName $legacyTaskName }", script, StringComparison.Ordinal);
		Assert.Contains("Register-ScheduledTask -TaskName $legacyTaskName -Xml $legacyTaskXml -Force", script, StringComparison.Ordinal);
	}

	[Fact]
	public void InstallerPreservesDeploymentBrandingAssetsAcrossReleases()
	{
		RunIsolatedPowerShell("Install-MudClient.ps1", InstallerAstHarness +
			"""
			$installLocation = Get-TestPipeline 'Set-Location' '$InstallRoot'
			$InstallRoot = Join-Path $root 'install'
			[void][System.IO.Directory]::CreateDirectory($InstallRoot)
			& ([scriptblock]::Create($installLocation))
			if ((Get-Location).Path -ne $InstallRoot) { throw 'Installer did not leave the current release directory.' }

			$ConfigRoot = Join-Path $root 'config'
			$configWebRoot = Join-Path $ConfigRoot 'web'
			$legacyReleasePath = Join-Path $root 'legacy'
			$legacyAssets = Join-Path $legacyReleasePath 'web/wwwroot/custom'
			[void][System.IO.Directory]::CreateDirectory($legacyAssets)
			[void][System.IO.Directory]::CreateDirectory($configWebRoot)
			[System.IO.File]::WriteAllText((Join-Path $legacyAssets 'brand.txt'), 'legacy branding')
			$legacy = @((Get-TestAssignment 'legacyCustomAssets'), (Get-TestConditional '$legacyCustomAssets')) -join [Environment]::NewLine
			& ([scriptblock]::Create($legacy))
			$custom = Join-Path $configWebRoot 'custom'
			$brand = Join-Path $custom 'brand.txt'
			if ([System.IO.File]::ReadAllText($brand) -ne 'legacy branding') { throw 'Legacy branding was not migrated.' }
			[System.IO.File]::WriteAllText($brand, 'operator branding')
			& ([scriptblock]::Create($legacy))
			if ([System.IO.File]::ReadAllText($brand) -ne 'operator branding') { throw 'Legacy migration overwrote configured branding.' }

			$releasePath = Join-Path $root 'release'
			$releaseAssets = Join-Path $releasePath 'web/wwwroot/custom'
			[void][System.IO.Directory]::CreateDirectory($releaseAssets)
			[System.IO.File]::WriteAllText((Join-Path $releaseAssets 'brand.txt'), 'packaged branding')
			$deploy = @(
			    (Get-TestAssignment 'customWebAssets')
			    (Get-TestAssignment 'releaseCustomWebAssets')
			    (Get-TestConditional '$customWebAssets')
			    (Get-TestPipeline 'New-Item' '$releaseCustomWebAssets')
			    (Get-TestPipeline 'Get-ChildItem' '$customWebAssets')
			) -join [Environment]::NewLine
			& ([scriptblock]::Create($deploy))
			if ([System.IO.File]::ReadAllText((Join-Path $releaseAssets 'brand.txt')) -ne 'operator branding') {
			    throw 'Release did not receive configured branding.'
			}
			if ([System.IO.File]::ReadAllText($brand) -ne 'operator branding') { throw 'Deployment changed configured branding.' }
			$ConfigRoot = Join-Path $root 'fresh-config'
			[void][System.IO.Directory]::CreateDirectory((Join-Path $ConfigRoot 'web'))
			[System.IO.File]::WriteAllText((Join-Path $releaseAssets 'brand.txt'), 'new default')
			& ([scriptblock]::Create($deploy))
			if ([System.IO.File]::ReadAllText((Join-Path $ConfigRoot 'web/custom/brand.txt')) -ne 'new default') {
			    throw 'Initial deployment did not seed packaged branding.'
			}
			""");
	}

	[Fact]
	public void ProxyConfiguresTheWindowsServiceLifetimeAndEventLog()
	{
		var program = ProxyProgram;

		Assert.Contains("builder.Services.AddWindowsService", program, StringComparison.Ordinal);
		Assert.Contains("options.ServiceName = \"MudClientProxy\"", program, StringComparison.Ordinal);
		Assert.Contains("logging.AddEventLog", program, StringComparison.Ordinal);
		Assert.Contains("validateSettingsOnly", program, StringComparison.Ordinal);
	}

	[Fact]
	public void ServiceInstallerValidatesSettingsBeforeRegisteringTheService()
	{
		var script = ProxyServiceInstaller;
		var validation = script.IndexOf("--validate-settings true", StringComparison.Ordinal);
		var registration = script.IndexOf("New-Service", StringComparison.Ordinal);

		Assert.True(validation >= 0);
		Assert.True(registration > validation);
	}

	[Fact]
	public void LegacyProxyStopHelperOnlyTargetsTheLegacyProxyDirectory()
	{
		var script = File.ReadAllText(CommonScriptPath);

		Assert.Contains("Get-Process -Name 'MudWebSocketProxy'", script, StringComparison.Ordinal);
		Assert.Contains("[System.StringComparison]::OrdinalIgnoreCase", script, StringComparison.Ordinal);
		Assert.Contains("$legacyProcesses | Stop-Process -Force", script, StringComparison.Ordinal);
	}

	[Fact]
	public void LegacyProxyStopHelperTerminatesOnlyAProxyUnderTheMigratedDirectory()
	{
		if (!OperatingSystem.IsWindows()) { return; }

		var testRoot = Path.Combine(Path.GetTempPath(), $"mudclient-proxy-stop-{Guid.NewGuid():N}");
		var legacyProxyRoot = Path.Combine(testRoot, "install", "proxy");
		var unrelatedProxyRoot = Path.Combine(testRoot, "unrelated", "proxy");
		Directory.CreateDirectory(legacyProxyRoot);
		Directory.CreateDirectory(unrelatedProxyRoot);
		var commandProcessor = Environment.GetEnvironmentVariable("ComSpec") ?? Path.Combine(Environment.SystemDirectory, "cmd.exe");
		var legacyExecutable = Path.Combine(legacyProxyRoot, "MudWebSocketProxy.exe");
		var unrelatedExecutable = Path.Combine(unrelatedProxyRoot, "MudWebSocketProxy.exe");
		File.Copy(commandProcessor, legacyExecutable);
		File.Copy(commandProcessor, unrelatedExecutable);
		using var legacyProcess = StartWaitingProcess(legacyExecutable);
		using var unrelatedProcess = StartWaitingProcess(unrelatedExecutable);

		try
		{
			var command = $". '{EscapePowerShell(CommonScriptPath)}'; " +
				$"Stop-MudClientLegacyProxyProcess -ProxyRoot '{EscapePowerShell(legacyProxyRoot)}' -TimeoutSeconds 10";
			var startInfo = new System.Diagnostics.ProcessStartInfo("powershell.exe")
			{
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false
			};
			startInfo.ArgumentList.Add("-NoProfile");
			startInfo.ArgumentList.Add("-Command");
			startInfo.ArgumentList.Add(command);
			using var helperProcess = System.Diagnostics.Process.Start(startInfo)!;
			var error = helperProcess.StandardError.ReadToEnd();
			helperProcess.WaitForExit();

			Assert.True(helperProcess.ExitCode == 0, error);
			Assert.True(legacyProcess.WaitForExit(5_000));
			Assert.False(unrelatedProcess.HasExited);
		}
		finally
		{
			StopProcess(unrelatedProcess);
			StopProcess(legacyProcess);
			Directory.Delete(testRoot, recursive: true);
		}
	}

	private const string InstallerAstHarness = """
		$ErrorActionPreference = 'Stop'
		$WarningPreference = 'SilentlyContinue'
		$tokens = $null
		$parseErrors = $null
		$ast = [System.Management.Automation.Language.Parser]::ParseFile($env:MUD_TEST_SCRIPT, [ref]$tokens, [ref]$parseErrors)
		if ($parseErrors.Count) { throw 'Deployment script could not be parsed.' }
		$root = $env:MUD_TEST_ROOT
		function Get-TestAssignment([string]$name) {
		    $matches = @($ast.FindAll({ param($n)
		        $n -is [System.Management.Automation.Language.AssignmentStatementAst] -and
		        $n.Left -is [System.Management.Automation.Language.VariableExpressionAst] -and
		        $n.Left.VariablePath.UserPath -eq $name
		    }, $true))
		    if ($matches.Count -ne 1) { throw "Expected one assignment for $name." }
		    $matches[0].Extent.Text
		}
		function Get-TestConditional([string]$variable) {
		    $matches = @($ast.FindAll({ param($n)
		        $n -is [System.Management.Automation.Language.IfStatementAst] -and
		        $n.Clauses[0].Item1.Extent.Text.Contains($variable)
		    }, $true))
		    if ($matches.Count -ne 1) { throw "Expected one conditional for $variable." }
		    $matches[0].Extent.Text
		}
		function Get-TestPipeline([string]$command, [string]$variable) {
		    $matches = @($ast.FindAll({ param($n)
		        $n -is [System.Management.Automation.Language.PipelineAst] -and
		        $n.PipelineElements[0] -is [System.Management.Automation.Language.CommandAst] -and
		        $n.PipelineElements[0].GetCommandName() -eq $command -and
		        $n.Extent.Text.Contains($variable)
		    }, $true))
		    if ($matches.Count -ne 1) { throw "Expected one $command pipeline for $variable." }
		    $matches[0].Extent.Text
		}
		function Get-TestFunction([string]$name) {
		    $matches = @($ast.FindAll({ param($n)
		        $n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name
		    }, $true))
		    if ($matches.Count -ne 1) { throw "Expected one function $name." }
		    $matches[0].Extent.Text
		}
		""" + "\n";

	private static string RunIsolatedPowerShell(string scriptName, string script, Action<string>? prepare = null)
	{
		var root = Directory.CreateTempSubdirectory("mudclient-installer-test-").FullName;
		try
		{
			prepare?.Invoke(root);
			var startInfo = new System.Diagnostics.ProcessStartInfo(OperatingSystem.IsWindows() ? "powershell.exe" : "pwsh")
			{
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			startInfo.Environment["MUD_TEST_ROOT"] = root;
			startInfo.Environment["MUD_TEST_SCRIPT"] = Path.Combine(AppContext.BaseDirectory, "DeploymentScripts", scriptName);
			startInfo.ArgumentList.Add("-NoProfile");
			startInfo.ArgumentList.Add("-NonInteractive");
			startInfo.ArgumentList.Add("-ExecutionPolicy");
			startInfo.ArgumentList.Add("Bypass");
			startInfo.ArgumentList.Add("-OutputFormat");
			startInfo.ArgumentList.Add("Text");
			startInfo.ArgumentList.Add("-EncodedCommand");
			startInfo.ArgumentList.Add(Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(script)));
			using var process = System.Diagnostics.Process.Start(startInfo)!;
			var output = process.StandardOutput.ReadToEndAsync();
			var error = process.StandardError.ReadToEndAsync();
			if (!process.WaitForExit(15_000))
			{
				process.Kill(entireProcessTree: true);
				process.WaitForExit();
				throw new TimeoutException("Isolated installer check timed out.");
			}
			Assert.True(process.ExitCode == 0, error.GetAwaiter().GetResult());
			return output.GetAwaiter().GetResult();
		}
		finally
		{
			Directory.Delete(root, recursive: true);
		}
	}

	private static System.Diagnostics.Process StartWaitingProcess(string executable)
	{
		var startInfo = new System.Diagnostics.ProcessStartInfo(executable)
		{
			CreateNoWindow = true,
			RedirectStandardInput = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false
		};
		startInfo.ArgumentList.Add("/d");
		startInfo.ArgumentList.Add("/q");
		return System.Diagnostics.Process.Start(startInfo)!;
	}

	private static void StopProcess(System.Diagnostics.Process process)
	{
		if (process.HasExited) { return; }
		process.Kill(entireProcessTree: true);
		process.WaitForExit();
	}

	private static string EscapePowerShell(string value) => value.Replace("'", "''", StringComparison.Ordinal);
}
