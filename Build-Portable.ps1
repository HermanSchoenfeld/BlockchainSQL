[CmdletBinding()]
param(
	[string]$OutputDirectory = (Join-Path $PSScriptRoot 'artifacts/portable'),
	[bool]$UseSphere10FrameworkSource = $true,
	[string]$Sphere10FrameworkVersion
)

$ErrorActionPreference = 'Stop'
$publishDirectory = [IO.Path]::GetFullPath($OutputDirectory)
$referenceArguments = @("-p:UseSphere10FrameworkSource=$($UseSphere10FrameworkSource.ToString().ToLowerInvariant())", '-p:BuildRevision=0')
if ($Sphere10FrameworkVersion) {
	$referenceArguments += "-p:Sphere10FrameworkVersion=$Sphere10FrameworkVersion"
}

& dotnet publish (Join-Path $PSScriptRoot 'BlockchainSQL.Server/BlockchainSQL.Server.csproj') -c Release -p:PublishProfile=portable --output $publishDirectory @referenceArguments
if ($LASTEXITCODE -ne 0) {
	throw 'BlockchainSQL.Server publish failed.'
}

& dotnet publish (Join-Path $PSScriptRoot 'BlockchainSQL.Web/BlockchainSQL.Web.csproj') -c Release -p:PublishProfile=portable --output (Join-Path $publishDirectory 'web') @referenceArguments
if ($LASTEXITCODE -ne 0) {
	throw 'BlockchainSQL.Web publish failed.'
}

# The GPL requires its text to go with the program
Copy-Item (Join-Path $PSScriptRoot 'LICENSE'), (Join-Path $PSScriptRoot 'COPYRIGHT') -Destination $publishDirectory

Write-Output "Published BlockchainSQL Server and Web to $publishDirectory"
