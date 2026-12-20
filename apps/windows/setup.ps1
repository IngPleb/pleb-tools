[CmdletBinding()]
param(
    [ValidateSet('Both','MacControls','AppExpose')]
    [string]$Tool,
    [ValidateSet('Standard','Swapped','Keep')]
    [string]$Layout,
    [switch]$Preview,
    [switch]$Uninstall
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Read-Selection {
    param([string]$Prompt, [string[]]$Choices)
    do {
        $answer = Read-Host $Prompt
        if (!$answer) { return $Choices[0] }
        if ($answer -match '^[1-3]$') { return $Choices[[int]$answer - 1] }
        Write-Host 'Enter 1, 2 or 3. Press Ctrl+C to cancel.'
    } while ($true)
}

function Test-DesktopSdk {
    if (!(Get-Command dotnet.exe -ErrorAction SilentlyContinue)) { return $false }
    return (dotnet.exe --list-sdks) -match '^10\.' -and
        (dotnet.exe --list-runtimes) -match '^Microsoft.WindowsDesktop.App 10\.'
}

Write-Host 'Pleb Tools for Windows'
if (!$Tool) {
    $Tool = if ($Preview) { 'Both' } else {
        Read-Selection '1 Both [default]   2 Mac Controls   3 App Expose' @('Both','MacControls','AppExpose')
    }
}
$action = if ($Uninstall) { 'Uninstall' } else { 'Install' }
$plans = @()
if ($Tool -ne 'AppExpose') {
    $options = @{ Action = $action }
    if (!$Uninstall) {
        Write-Host 'Mac Controls swaps Y/Z and remaps the OEM layout key. Option provides the symbol layer.'
        if (!$Layout -and !$Preview) {
            $Layout = Read-Selection 'Command key? 1 Keep [Left Win on first install]   2 Left Win   3 Left Alt' @('Keep','Standard','Swapped')
        }
        if ($Layout -and $Layout -ne 'Keep') { $options.ModifierLayout = $Layout }
    }
    $plans += @{ Path = 'mac-controls\setup.ps1'; Options = $options }
}
if ($Tool -ne 'MacControls') {
    $plans += @{ Path = 'app-expose\setup.ps1'; Options = @{ Action = $action } }
}
foreach ($plan in $plans) {
    $options = $plan.Options
    & (Join-Path $PSScriptRoot $plan.Path) @options
}
if (!$Uninstall -and !(Test-DesktopSdk)) {
    $help = 'Install the .NET 10 SDK for Windows from https://dotnet.microsoft.com/download/dotnet/10.0 and reopen setup.cmd.'
    if ($Preview) { Write-Warning $help; return }
    if (!(Get-Command winget.exe -ErrorAction SilentlyContinue) -or
        (Read-Host 'Install the .NET 10 SDK with winget? [y/N]') -ne 'y') { throw $help }
    winget.exe install --id Microsoft.DotNet.SDK.10 --exact --source winget
    if ($LASTEXITCODE -ne 0) { throw $help }
    $env:Path = "$env:ProgramFiles\dotnet;$env:Path"
    if (!(Test-DesktopSdk)) { throw $help }
}
if ($Preview) { return }
if ((Read-Host "$action $Tool for this Windows account? [y/N]") -ne 'y') {
    Write-Host 'Cancelled. No apps changed.'
    return
}
foreach ($plan in $plans) {
    $options = $plan.Options
    & (Join-Path $PSScriptRoot $plan.Path) @options -Apply
}
