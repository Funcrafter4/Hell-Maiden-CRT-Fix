param([Parameter(Mandatory=$true)][string]$Game,[string]$CecilPackage)
$ErrorActionPreference='Stop'
. "$PSScriptRoot\src\GameFolder.ps1"
$dir=Join-Path (Resolve-HellMaidenFolder $Game) 'Hell Maiden_Data\Managed'
$build=Join-Path $PSScriptRoot 'build'
$out=Join-Path $build 'Hell-Maiden-CRT'
[void][IO.Directory]::CreateDirectory($out)
Get-ChildItem -LiteralPath "$PSScriptRoot\src" -File | Where-Object Extension -in '.cs','.ps1','.txt','.cmd' | Copy-Item -Destination $out -Force
$zip=Join-Path $build 'cecil.zip'
if($CecilPackage){
 Copy-Item -LiteralPath $CecilPackage -Destination $zip -Force
}else{
 Invoke-WebRequest -UseBasicParsing 'https://api.nuget.org/v3-flatcontainer/mono.cecil/0.11.6/mono.cecil.0.11.6.nupkg' -OutFile $zip
}
if((Get-FileHash -LiteralPath $zip).Hash -ne 'D2A23832AAA948BA9A01ACC42B5726E34C5F995958F1B30D45C0E7C70B3A72D5'){throw 'Unexpected Mono.Cecil package hash'}
Expand-Archive -LiteralPath $zip -DestinationPath "$build\cecil" -Force
Copy-Item -LiteralPath "$build\cecil\lib\net40\Mono.Cecil.dll" -Destination $out -Force
$refs='mscorlib','System','System.Core','netstandard','UnityEngine.CoreModule','UnityEngine.UI','UnityEngine.UIModule','UnityEngine.VideoModule','UnityEngine.IMGUIModule','UnityEngine.AudioModule' | ForEach-Object {"/reference:$dir\$_.dll"}
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /noconfig /nostdlib /target:library "/out:$out\HMCRT.dll" $refs "$out\HMCRT.cs" "$out\BorderTracker.cs" "$out\Loading.cs"
if($LASTEXITCODE){throw 'C# compilation failed'}
# Each compilation assigns a new module ID. Pin the generated installer to this build.
$hash=(Get-FileHash -LiteralPath "$out\HMCRT.dll").Hash
$patch=Get-Content -LiteralPath "$out\Patch.ps1" -Raw
$original='A36400E28E41F9A382E41D34BF02984A6F8212F1C7FD4977AD50E20FC7F33B94'
if(!$patch.Contains($original)){throw 'Update the build script for the new release hash'}
$patch.Replace($original,$hash) | Set-Content -LiteralPath "$out\Patch.ps1" -Encoding ascii
Write-Host "Built $out"
