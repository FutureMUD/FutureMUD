$ErrorActionPreference = 'Stop'
Import-Module Microsoft.PowerShell.Utility

function New-HttpFailure([int]$Status, [int]$RetryAfter = 0) {
	$statusCode = [Enum]::ToObject([Net.HttpStatusCode], $Status)
	$response = [Net.Http.HttpResponseMessage]::new($statusCode)
	if ($RetryAfter) {
		$response.Headers.RetryAfter = [Net.Http.Headers.RetryConditionHeaderValue]::new([TimeSpan]::FromSeconds($RetryAfter))
	}
	return [Microsoft.PowerShell.Commands.HttpResponseException]::new("Test HTTP $Status", $response)
}

function Invoke-RestMethod($Method, $Uri, $Headers, $ContentType, $Body) {
	$step = ([uri]$Uri).Segments[-1]
	$testCase.Requests.Add("$Method $step")
	if ($Method -eq 'Put') {
		$testCase.Chunks.Add([PSCustomObject]@{
			Range = $Headers['Content-Range']
			Digest = $Headers.Digest
			Bytes = [Convert]::ToHexString($Body)
		})
	}
	$pending = @($testCase.Failures[$step] | Where-Object { $null -ne $_ })
	if ($pending.Count) {
		$testCase.Failures[$step] = $pending | Select-Object -Skip 1
		throw $pending[0]
	}
	switch ($step) {
		'releases' { return @{ uploadId = 'draft'; receivedChunks = @{ 'win-x64' = @(0) } } }
		'promote' { return @{ product = 'itemseeder'; version = '1.2.3'; sourceCommit = $sourceCommit } }
	}
}

function Start-Sleep([double]$Seconds) {
	$testCase.Delays.Add($Seconds)
}

function Test-Publisher($Name, $Failures, $ExpectedRequests, $ExpectedDelays, $ExpectedError = '') {
	$testCase = @{
		Failures = $Failures
		Requests = [Collections.Generic.List[string]]::new()
		Chunks = [Collections.Generic.List[object]]::new()
		Delays = [Collections.Generic.List[double]]::new()
	}
	$errorMessage = ''
	try {
		$result = & $publisher -BaseUrl 'http://127.0.0.1' -Token 'test-only' -Product 'itemseeder' `
			-Version '1.2.3' -SourceCommit $sourceCommit -ArtifactDirectory $directory.FullName 3>$null
	} catch {
		$errorMessage = $_.Exception.Message
	}

	if ($errorMessage -cne $ExpectedError -or ($testCase.Requests -join ',') -cne ($ExpectedRequests -join ',') -or
	    ($testCase.Delays -join ',') -cne ($ExpectedDelays -join ',')) {
		throw "${Name}: requests [$($testCase.Requests -join ', ')], delays [$($testCase.Delays -join ', ')], error [$errorMessage]."
	}
	if (-not $ExpectedError -and $result -cne "Promoted itemseeder 1.2.3 from $sourceCommit.") {
		throw "${Name}: missing promotion receipt."
	}
	foreach ($chunk in $testCase.Chunks) {
		if ($chunk.Range -cne $expectedRange -or $chunk.Digest -cne $expectedDigest -or $chunk.Bytes -cne $expectedBytes) {
			throw "${Name}: retry changed the chunk range, digest, or bytes."
		}
	}
	Write-Output "$Name passed."
}

$publisher = Join-Path $PSScriptRoot 'Publish-WebsiteRelease.ps1'
$sourceCommit = 'a' * 40
$directory = [IO.Directory]::CreateTempSubdirectory('futuremud-publisher-test-')
$archive = Join-Path $directory.FullName 'itemseeder-1.2.3-win-x64.zip'
try {
	$tail = [byte[]]@(12, 34, 56, 78, 90)
	$length = 4MB + $tail.Length
	$bytes = [byte[]]::new($length)
	[Array]::Copy($tail, 0, $bytes, 4MB, $tail.Length)
	[IO.File]::WriteAllBytes($archive, $bytes)
	$expectedRange = "bytes $(4MB)-$($length - 1)/$length"
	$expectedDigest = 'sha-256=' + [Convert]::ToBase64String([Security.Cryptography.SHA256]::HashData($tail))
	$expectedBytes = [Convert]::ToHexString($tail)
	$connectionLost = [Net.Http.HttpRequestException]::new([Net.Http.HttpRequestError]::ConnectionError, 'Test connection loss')
	$responseEnded = [Net.Http.HttpIOException]::new([Net.Http.HttpRequestError]::ResponseEnded, 'Test truncated response')
	$timedOut = [Threading.Tasks.TaskCanceledException]::new('Test timeout', [TimeoutException]::new())
	$certificateFailure = [Net.Http.HttpRequestException]::new([Net.Http.HttpRequestError]::SecureConnectionError, 'Test certificate failure')

	Test-Publisher 'HTTP 520 retries the same chunk' @{ '1' = @(New-HttpFailure 520) } `
		@('Post releases', 'Put 1', 'Put 1', 'Post complete', 'Post promote') @(2)
	Test-Publisher 'Lost upload responses and rate limiting recover' @{
		releases = @(New-HttpFailure 503 7)
		'1' = @($connectionLost, $responseEnded, $timedOut)
		complete = @(New-HttpFailure 504)
		promote = @(New-HttpFailure 429 5)
	} (@('Post releases') * 2 + @('Put 1') * 4 + @('Post complete') * 2 + @('Post promote') * 2) @(7, 2, 4, 8, 2, 5)

	Test-Publisher 'Invalid digest stops immediately' @{ '1' = @(New-HttpFailure 422) } `
		@('Post releases', 'Put 1') @() 'Test HTTP 422'
	Test-Publisher 'Certificate failure stops immediately' @{ '1' = @($certificateFailure) } `
		@('Post releases', 'Put 1') @() 'Test certificate failure'
	Test-Publisher 'Uncertain promotion stops immediately' @{ promote = @(New-HttpFailure 520) } `
		@('Post releases', 'Put 1', 'Post complete', 'Post promote') @() 'Test HTTP 520'
	Test-Publisher 'Persistent failure exhausts the retry budget' @{ '1' = @(New-HttpFailure 520) * 6 } `
		(@('Post releases') + @('Put 1') * 6) @(2, 4, 8, 16, 32) 'Test HTTP 520'
	Test-Publisher 'Retry-After beyond two minutes stops immediately' @{ '1' = @(New-HttpFailure 503 121) } `
		@('Post releases', 'Put 1') @() 'Test HTTP 503'
} finally {
	[IO.File]::Delete($archive)
	[IO.Directory]::Delete($directory.FullName)
}
