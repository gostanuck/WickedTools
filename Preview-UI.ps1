[CmdletBinding()]
param(
    [ValidateSet('Open','Test','Capture','Compare','Probe','Smoke')] [string]$Mode='Open',
    [string]$OutputDirectory,
    [string]$DotNet
)
$ErrorActionPreference='Stop'
if (!$DotNet) {
    $local=Join-Path $PSScriptRoot '.wicked-local/dotnet6/dotnet.exe'
    $DotNet=if(Test-Path -LiteralPath $local){$local}else{'dotnet'}
}
if (!$OutputDirectory) { $OutputDirectory=Join-Path $PSScriptRoot '.wicked-local/ui-preview' }
if ($Mode -eq 'Compare' -and [IO.Path]::GetFullPath($OutputDirectory).TrimEnd('\','/') -eq
    (Join-Path $PSScriptRoot 'docs\ux-ui-audit\screenshots\after')){throw 'Use a separate comparison directory'}
$project=Join-Path $PSScriptRoot 'tests/WickedTools.Preview'
$priorHome=$env:DOTNET_CLI_HOME
try {
    if (!$priorHome){$env:DOTNET_CLI_HOME=Join-Path $PSScriptRoot '.wicked-local/cli'}
    & $DotNet build $project --nologo -p:UseSharedCompilation=false
    if($LASTEXITCODE -ne 0){throw 'Preview build failed'}
    $arguments=@(switch($Mode) {
        'Probe' {'--probe'}
        'Smoke' {'--smoke'}
        'Test' {'--test'}
        'Open' {}
        default {$OutputDirectory}
    })
    & $DotNet (Join-Path $project 'bin/Debug/net6.0-windows/WickedTools.Preview.dll') @arguments
    if($LASTEXITCODE -ne 0){throw "Preview failed ($LASTEXITCODE)"}
    if($Mode -in 'Capture','Compare'){
        $rows=Import-Csv -LiteralPath (Join-Path $OutputDirectory 'frames.csv')
        if($rows.Where({[int]$_.fitWarnings -gt 0}).Count -gt 0){throw 'Text fit warnings. See frames.csv.'}
        Write-Output "$($rows.Count) frames in $OutputDirectory"
    }
    if($Mode -eq 'Compare'){
        $gold=Join-Path $PSScriptRoot 'docs/ux-ui-audit/screenshots/after'
        $changes=foreach($file in (Get-ChildItem -LiteralPath $gold -Filter '*.png')){
            $actual=Join-Path $OutputDirectory $file.Name
            if((Get-FileHash -LiteralPath $actual).Hash -ne (Get-FileHash -LiteralPath $file.FullName).Hash){$file.Name}
        }
        if($changes){throw "Review changed frames: $($changes -join ', ')"}
        Write-Output 'All reference PNG hashes match'
    }
} finally { $env:DOTNET_CLI_HOME=$priorHome }
