# Puts the API on the server. Values are read from a file outside the repository and are never printed.
#   -Step check      names what is missing in the file and connects to both databases. Changes nothing.
#   -Step database   applies waiting migrations, and copies the market the first time. Old tables stay as they are.
#   -Step package    builds the files of the site into -Out.
#   -Step backup     downloads the files that run on the server now, next to the settings file.
#   -Step site       uploads the package. This replaces the running API.
param(
    [Parameter(Mandatory)][ValidateSet('check', 'database', 'package', 'backup', 'site')][string]$Step,
    [Parameter(Mandatory)][string]$Settings,
    [string]$Out = (Join-Path (Split-Path $Settings) 'package')
)
$ErrorActionPreference = 'Stop'
$repository = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$publisher = Join-Path $repository 'backend\tools\Meezan.Publish'

if ((Resolve-Path $Settings).Path.StartsWith($repository, 'OrdinalIgnoreCase')) { throw 'Keep the settings file outside the repository.' }

$lines = @(Get-Content $Settings -Encoding utf8)
$values = [ordered]@{}
foreach ($line in $lines) {
    if ($line -match '^\s*([A-Za-z_][A-Za-z0-9_]*)=(.*)$') { $values[$Matches[1]] = $Matches[2].Trim() }
}

if (-not $values['Session__SigningKey']) {
    $bytes = New-Object byte[] 48
    $random = [Security.Cryptography.RandomNumberGenerator]::Create()
    $random.GetBytes($bytes)
    $random.Dispose()
    $values['Session__SigningKey'] = [Convert]::ToBase64String($bytes)
    $kept = @($lines | Where-Object { $_ -notmatch '^\s*Session__SigningKey=' }) + "Session__SigningKey=$($values['Session__SigningKey'])"
    [IO.File]::WriteAllLines((Resolve-Path $Settings).Path, $kept)
    'A signing key was made and saved in the settings file. Keep it: a new one signs everybody out.'
}

$optional = @('Google__ClientIds__0')
$needed = switch ($Step) {
    { $_ -in 'check', 'database' } { 'MeezanStorage__Sql', 'MeezanStorage__Mongo', 'MeezanStorage__MongoDatabase' }
    { $_ -in 'backup', 'site' } { 'WEBDEPLOY_PASSWORD' }
    default { $values.Keys }
}
$missing = @($needed | Where-Object { -not $values[$_] -and $_ -notin $optional })
if ($missing.Count) { throw "Still empty in the settings file: $($missing -join ', ')" }

function Invoke-Publisher([string[]]$Flags) {
    foreach ($name in 'MeezanStorage__Sql', 'MeezanStorage__Mongo', 'MeezanStorage__MongoDatabase') { [Environment]::SetEnvironmentVariable($name, $values[$name], 'Process') }
    try {
        & dotnet run --project $publisher -c Release -v q -- @Flags
        if ($LASTEXITCODE) { throw 'The database step stopped.' }
    }
    finally {
        foreach ($name in 'MeezanStorage__Sql', 'MeezanStorage__Mongo', 'MeezanStorage__MongoDatabase') { [Environment]::SetEnvironmentVariable($name, $null, 'Process') }
    }
}

if ($Step -eq 'check') { Invoke-Publisher @('--allow-remote') }
if ($Step -eq 'database') { Invoke-Publisher @('--allow-remote', '--i-understand') }

if ($Step -eq 'package') {
    if (Test-Path $Out) { Remove-Item $Out -Recurse -Force -Confirm:$false }
    & dotnet publish (Join-Path $repository 'backend\src\Meezan.WebApi') -c Release -o $Out -v q --nologo
    if ($LASTEXITCODE) { throw 'The build failed.' }
    Get-ChildItem $Out -Filter 'appsettings.*.json' | Remove-Item -Force -Confirm:$false

    # The server reads its settings from here. IIS never serves this file.
    $writer = [Xml.XmlWriter]::Create((Join-Path $Out 'web.config'), (New-Object Xml.XmlWriterSettings -Property @{ Indent = $true }))
    foreach ($name in 'configuration', 'location', 'system.webServer', 'handlers', 'add') {
        $writer.WriteStartElement($name)
        if ($name -eq 'location') { $writer.WriteAttributeString('path', '.'); $writer.WriteAttributeString('inheritInChildApplications', 'false') }
    }
    foreach ($pair in ('name', 'aspNetCore'), ('path', '*'), ('verb', '*'), ('modules', 'AspNetCoreModuleV2'), ('resourceType', 'Unspecified')) { $writer.WriteAttributeString($pair[0], $pair[1]) }
    $writer.WriteEndElement(); $writer.WriteEndElement()
    $writer.WriteStartElement('aspNetCore')
    foreach ($pair in ('processPath', 'dotnet'), ('arguments', '.\Meezan.WebApi.dll'), ('stdoutLogEnabled', 'false'), ('stdoutLogFile', '.\logs\stdout'), ('hostingModel', 'inprocess')) { $writer.WriteAttributeString($pair[0], $pair[1]) }
    $writer.WriteStartElement('environmentVariables')
    $all = [ordered]@{ ASPNETCORE_ENVIRONMENT = 'Production' }
    foreach ($name in $values.Keys) { if ($name -ne 'WEBDEPLOY_PASSWORD' -and $values[$name]) { $all[$name] = $values[$name] } }
    foreach ($name in $all.Keys) {
        $writer.WriteStartElement('environmentVariable')
        $writer.WriteAttributeString('name', $name); $writer.WriteAttributeString('value', $all[$name])
        $writer.WriteEndElement()
    }
    $writer.WriteEndDocument(); $writer.Dispose()
    "Package ready: $((Get-ChildItem $Out -Recurse -File).Count) files."
}

if ($Step -in 'backup', 'site') {
    [xml]$profile = Get-Content (Join-Path $repository 'backend\src\Meezan.WebApi\Properties\PublishProfiles\site93513-WebDeploy.pubxml')
    $server = $profile.Project.PropertyGroup
    $remote = "contentPath='$($server.DeployIisAppPath)',computerName='https://$($server.MSDeployServiceURL):8172/msdeploy.axd?site=$($server.DeployIisAppPath)',userName='$($server.UserName)',password='$($values['WEBDEPLOY_PASSWORD'])',authType='Basic'"
    if ($Step -eq 'backup') {
        $folder = Join-Path (Split-Path (Resolve-Path $Settings).Path) "site-before-$(Get-Date -Format yyyyMMdd-HHmmss)"
        New-Item -ItemType Directory $folder | Out-Null
        $rules = @("-source:$remote", "-dest:contentPath='$folder'")
    }
    else {
        if (-not (Test-Path (Join-Path $Out 'web.config'))) { throw 'Run -Step package first.' }
        # Files that are only on the server stay there.
        $rules = @("-source:contentPath='$Out'", "-dest:$remote", '-enableRule:AppOffline', '-enableRule:DoNotDeleteRule')
    }

    # The password is taken out of anything msdeploy prints.
    & "$env:ProgramFiles\IIS\Microsoft Web Deploy V3\msdeploy.exe" -verb:sync @rules -allowUntrusted -retryAttempts:3 |
        ForEach-Object { "$_".Replace($values['WEBDEPLOY_PASSWORD'], '***') } | Select-Object -Last 4
    if ($LASTEXITCODE) { throw 'Web Deploy failed.' }
}
