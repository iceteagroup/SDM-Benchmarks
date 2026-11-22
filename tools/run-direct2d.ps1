<#
.SYNOPSIS
  The former name of tools/run-windows-gpu.ps1 (Direct2D, WPF and the on-screen WPF measurement on this machine's
  GPU): runs it with the same arguments. See that script for the options.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\run-direct2d.ps1
  powershell -ExecutionPolicy Bypass -File tools\run-direct2d.ps1 -Suites UiFrame -Memory no -WpfWindow no
#>
& (Join-Path $PSScriptRoot 'run-windows-gpu.ps1') @args
exit $LASTEXITCODE
