param([switch]$Watch)
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$base = 'https://wordspace-english-practice.almondbat4096.chatgpt.site/windows'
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

function Publish-Version {
    $snapshot = Get-SourceStamp
    $previous = [Version]((Invoke-RestMethod "$base/version" -TimeoutSec 30).Trim())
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
    $signature = $key.SignData([Text.Encoding]::UTF8.GetBytes($message),'SHA256')
    $headers = @{'X-Version'=[string]$version; 'X-SHA256'=$hash; 'X-Signature'=[Convert]::ToBase64String($signature)}
    $null = Invoke-WebRequest "$base/upload" -UseBasicParsing -Method Put -InFile $exe -ContentType 'application/octet-stream' -Headers $headers -TimeoutSec 600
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
    foreach ($name in @('Version.cs','Wordspace.exe')) {
        $file = Join-Path $work $name
        if ([IO.File]::Exists($file)) { [IO.File]::Delete($file) }
    }
    if (![IO.Directory]::GetFileSystemEntries($work).Length) { [IO.Directory]::Delete($work) }
}

