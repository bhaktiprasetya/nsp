# Deploy only XD11 objects on an existing database. Uses Windows authentication.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Server,
    [Parameter(Mandatory)][string]$Database,
    [Parameter(Mandatory)][string]$SecurityDatabase
)
$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$objects = @(
    'dbo/Views/VW_XD11_CONTROL.sql',
    'dbo/Stored Procedures/SP_XD11_SEARCH.sql',
    'dbo/Stored Procedures/SP_XD11_EXPAND.sql',
    'dbo/Stored Procedures/SP_XD11_CHANGE.sql'
)
# SSDT requires CREATE in project source. Use CREATE OR ALTER for repeat deployments.
$batches = @('SET XACT_ABORT ON', 'BEGIN TRANSACTION', (Get-Content (Join-Path $PSScriptRoot 'Migrate_XD11_ChangeOrderNumber.sql') -Raw))
foreach ($object in $objects) {
    $source = Get-Content (Join-Path $project $object) -Raw
    $batches += $source -replace '^CREATE ', 'CREATE OR ALTER '
}
$batches += 'COMMIT TRANSACTION'
($batches -join "`r`nGO`r`n") | sqlcmd -S $Server -E -I -d $Database -b
if ($LASTEXITCODE) { throw 'XD11 application database deployment failed.' }
sqlcmd -S $Server -E -d $SecurityDatabase -b -i (Join-Path $project '../GLOBAL_SC/Insert_XD11_Menu.sql')
if ($LASTEXITCODE) { throw 'XD11 menu deployment failed.' }
