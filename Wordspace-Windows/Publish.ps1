param([switch]$Watch)
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$base = 'https://wordspace-english-practice.almondbat4096.chatgpt.site/windows'
$ghRepo = 'almaprel88-rgb/wordspace'
$src = Join-Path $PSScriptRoot 'src'
$stateDir = Join-Path $env:LOCALAPPDATA 'Wordspace\Publisher'
[void][IO.Directory]::CreateDirectory($stateDir)
$stateFile = Join-Path $stateDir 'published-source.txt'
$work = Join-Path ([IO.Path]::GetTempPath()) ('Wordspace-release-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($work)
$params = [Security.Cryptography.CspParameters]::new(24)
$params.KeyContainerName = 'Wordspace Release 1'
$params.Flags = [Security.Cryptography.CspProviderFlags]::UseExistingKey
$key = [Security.Cryptography.RSACryptoServiceProvider]::new($params)

function Get-SourceStamp {
    $items = @(Get-ChildItem -LiteralPath $src -File) + @(Get-Item -LiteralPath (Join-Path $PSScriptRoot 'build.cmd'))
    ($items | Sort-Object Name | ForEach-Object { $_.Name + ':' + $_.Length + ':' + $_.LastWriteTimeUtc.Ticks }) -join '|'
}

function Get-LatestPublishedVersion {
    $best = [version]'0.0.0.0'
    try {
        $v = [version]((Invoke-RestMethod "$base/version" -TimeoutSec 20).Trim())
        if ($v -gt $best) { $best = $v }
    } catch { }
    try {
        $rel = Invoke-RestMethod "https://github.com/$ghRepo/releases/latest/download/release.json" -TimeoutSec 20
        if ($rel -and $rel.version) {
            $v = [version]$rel.version
            if ($v -gt $best) { $best = $v }
        }
    } catch { }
    return $best
}

function Publish-Version {
    $snapshot = Get-SourceStamp
    $previous = Get-LatestPublishedVersion
    $floor = [version]([regex]::Match([IO.File]::ReadAllText((Join-Path $src 'Version.cs')), '\d+\.\d+\.\d+\.\d+').Value)
    $version = if ($previous -lt $floor) { $floor } else { [version]::new($previous.Major,$previous.Minor,($previous.Build+1),0) }
    $env:WORDSPACE_VERSION_SOURCE = Join-Path $work 'Version.cs'
    [IO.File]::WriteAllText($env:WORDSPACE_VERSION_SOURCE, ('[assembly: System.Reflection.AssemblyVersion("' + $version + '")]'))
    $exe = Join-Path $work 'Wordspace.exe'
    & (Join-Path $PSScriptRoot 'build.cmd') $exe
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
    if ([Reflection.AssemblyName]::GetAssemblyName($exe).Version -ne $version) { throw 'Build version mismatch' }
    $size = (Get-Item -LiteralPath $exe).Length
    $sha = [Security.Cryptography.SHA256]::Create()
    $stream = [IO.File]::OpenRead($exe)
    try { $hash = [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-','').ToLowerInvariant() }
    finally { $stream.Dispose(); $sha.Dispose() }
    $message = [string]$version + [char]10 + $size + [char]10 + $hash
    $signature = [Convert]::ToBase64String($key.SignData([Text.Encoding]::UTF8.GetBytes($message),'SHA256'))

    $manifestPath = Join-Path $work 'release.json'
    $manifestJson = '{"version":"' + $version + '","hash":"' + $hash + '","size":' + $size + ',"signature":"' + $signature + '"}'
    [IO.File]::WriteAllText($manifestPath, $manifestJson, [Text.UTF8Encoding]::new($false))

    $publishedAnywhere = $false
    $curl = Get-Command curl.exe -ErrorAction SilentlyContinue
    try {
        if ($curl) {
            & $curl.Source -sS --fail --connect-timeout 10 --max-time 35 -X PUT -T $exe `
                -H 'Content-Type: application/octet-stream' `
                -H "X-Version: $version" `
                -H "X-SHA256: $hash" `
                -H "X-Signature: $signature" `
                "$base/upload"
            if ($LASTEXITCODE -ne 0) { throw "curl exit $LASTEXITCODE" }
        } else {
            $headers = @{'X-Version'=[string]$version; 'X-SHA256'=$hash; 'X-Signature'=$signature}
            $null = Invoke-WebRequest "$base/upload" -UseBasicParsing -Method Put -InFile $exe -ContentType 'application/octet-stream' -Headers $headers -TimeoutSec 120
        }
        $publishedAnywhere = $true
        Write-Output ("Uploaded to chatgpt.site: Wordspace {0}" -f $version)
    } catch {
        Write-Warning ("chatgpt.site upload skipped/failed: {0}" -f $_)
    }

    $gh = Get-Command gh -ErrorAction SilentlyContinue
    if ($gh) {
        $tag = "v$version"
        $notes = "Wordspace $version для Windows (автообновление + прямая загрузка без VPN)."
        & $gh.Source release create $tag $exe $manifestPath --repo $ghRepo --title "Wordspace $version" --notes $notes --latest 2>$null
        if ($LASTEXITCODE -ne 0) {
            & $gh.Source release upload $tag $exe $manifestPath --repo $ghRepo --clobber
            if ($LASTEXITCODE -eq 0) {
                & $gh.Source release edit $tag --repo $ghRepo --latest
            }
        }
        if ($LASTEXITCODE -eq 0) {
            $publishedAnywhere = $true
            Write-Output ("Published to GitHub Releases: {0}" -f $tag)
        } else {
            Write-Warning ("GitHub release upload failed for {0}" -f $tag)
        }
    }

    if (!$publishedAnywhere) { throw 'Failed to publish to both chatgpt.site and GitHub Releases' }
    Write-Output ("Published Wordspace {0}, SHA256 {1}" -f $version,$hash)
    [IO.File]::WriteAllText($stateFile,$snapshot)
    $installed = Join-Path $PSScriptRoot 'Wordspace.exe'
    $stage = Join-Path $PSScriptRoot ('.wordspace-' + [guid]::NewGuid().ToString('N') + '.tmp')
    try {
        [IO.File]::Copy($exe,$stage)
        if ([IO.File]::Exists($installed)) {
            $backup = Join-Path $work ('previous-'+$version+'.exe')
            [IO.File]::Replace($stage,$installed,$backup)
            [IO.File]::Delete($backup)
        }
        else { [IO.File]::Move($stage,$installed) }
    } catch [IO.IOException] { Write-Warning 'Local application is busy. The published version is available on the download page.' }
    finally { if ([IO.File]::Exists($stage)) { [IO.File]::Delete($stage) } }
}

try {
    if (!$Watch) { Publish-Version; return }
    $mutex = [Threading.Mutex]::new($false,'Local\Wordspace.SourcePublisher')
    if (!$mutex.WaitOne(0)) { return }
    try {
        $last = if ([IO.File]::Exists($stateFile)) { [IO.File]::ReadAllText($stateFile) } else { '' }
        while ($true) {
            Start-Sleep -Seconds 3
            $stamp = Get-SourceStamp
            if ($stamp -eq $last) { continue }
            Start-Sleep -Seconds 3
            if ((Get-SourceStamp) -ne $stamp) { continue }
            try { Publish-Version; $last = $stamp }
            catch { Write-Warning $_; Start-Sleep -Seconds 60 }
        }
    } finally { $mutex.ReleaseMutex(); $mutex.Dispose() }
} finally {
    $key.Dispose()
    foreach ($name in @('Version.cs','Wordspace.exe','release.json')) {
        $file = Join-Path $work $name
        if ([IO.File]::Exists($file)) { [IO.File]::Delete($file) }
    }
    if (![IO.Directory]::GetFileSystemEntries($work).Length) { [IO.Directory]::Delete($work) }
}
