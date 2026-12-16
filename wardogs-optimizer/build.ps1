# Builds the optimizer (Optimizer.cs) and the installer that embeds it (Setup.cs).
#   dist\VFORGE_WARDOGS_Optimizer_Setup.exe   <- the file to distribute
#   dist\VFORGE_WARDOGS_Optimizer.exe         <- portable copy of the program itself
# Usage:  powershell -ExecutionPolicy Bypass -File build.ps1 [-Test]
# -Test builds non-admin variants into obj\ that only touch a sandbox (see #if TEST).
# (ASCII only on purpose: Windows PowerShell 5.1 reads BOM-less scripts as ANSI.)
param([switch]$Test)
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$obj  = Join-Path $here 'obj'
$dist = Join-Path $here 'dist'
New-Item -ItemType Directory -Force $obj, $dist | Out-Null

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }

$level = 'requireAdministrator'; $def = @()
$app   = Join-Path $dist 'VFORGE_WARDOGS_Optimizer.exe'
$setup = Join-Path $dist 'VFORGE_WARDOGS_Optimizer_Setup.exe'
if ($Test) {
    $level = 'asInvoker'; $def = @('/define:TEST')
    $app   = Join-Path $obj 'Optimizer_TEST.exe'
    $setup = Join-Path $obj 'Setup_TEST.exe'
}
$manifest = Join-Path $obj 'app.manifest'
(Get-Content (Join-Path $here 'app.manifest') -Raw).Replace('__LEVEL__', $level) | Set-Content $manifest -Encoding UTF8

$common = @('/nologo', '/target:winexe', '/platform:anycpu', '/optimize+', '/codepage:65001',
            "/win32manifest:$manifest", '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll') + $def

& $csc @common "/out:$app" (Join-Path $here 'Optimizer.cs')
if ($LASTEXITCODE -ne 0) { throw "csc failed on Optimizer.cs ($LASTEXITCODE)" }

& $csc @common "/resource:$app,payload.exe" "/out:$setup" (Join-Path $here 'Setup.cs')
if ($LASTEXITCODE -ne 0) { throw "csc failed on Setup.cs ($LASTEXITCODE)" }

Get-Item $app, $setup | Select-Object Name, Length, LastWriteTime
