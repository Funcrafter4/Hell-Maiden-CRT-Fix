param([ValidateSet('Bars','Stretch','Adaptive','Restore')][string]$Mode='Bars',
 [ValidateRange(75,100)][int]$UI=100,
 [Parameter(Mandatory=$true)][string]$Game)
$ErrorActionPreference='Stop'
. "$PSScriptRoot\GameFolder.ps1"
$Game=Resolve-HellMaidenFolder $Game
$dir=Join-Path $Game 'Hell Maiden_Data\Managed'
if(Get-Process 'Hell Maiden' -ErrorAction SilentlyContinue){throw 'Close Hell Maiden first.'}
$backup=Join-Path $Game 'HM-CRT-backup'
$main='Assembly-CSharp.dll'
$uiFile='UnityEngine.UI.dll'
$helper='HMCRT.dll'
$expected=@{$main='2984D28AECFA5441416302492CC54E3E89C321B1E20C64ED446A85435E3D45D3';$uiFile='E0B03B8529B7F7B8EB3C3B804F37F3B9968A91204452CC153D1DA9464D6867BA'}

function FileHash($p){(Get-FileHash -LiteralPath $p).Hash}
$state="$backup\installed.txt"
$known=@()
if(Test-Path -LiteralPath $state){$known=@(Get-Content -LiteralPath $state)}
$helperHash='A36400E28E41F9A382E41D34BF02984A6F8212F1C7FD4977AD50E20FC7F33B94'
$foundHelper=Test-Path -LiteralPath "$dir\$helper"
if($foundHelper -and (FileHash "$dir\$helper") -notin $helperHash,'0A3A4935676BA6E639B6B4BB414DDB64E42C08124F64B0AA7517552D97D9336A','41E785501F612FAE46937283FC4303EB617485C4CE8170F5EC80B5D07DC10E57'){throw 'Unrecognized helper DLL'}
foreach($f in $main,$uiFile){
 $current=FileHash "$dir\$f"
 if($current -ne $expected[$f] -and $current -notin $known){throw "Unsupported build or modified $f. No changes made."}
 if(Test-Path -LiteralPath "$backup\$f"){
  if((FileHash "$backup\$f") -ne $expected[$f]){throw "Invalid original backup for $f."}
 }elseif($current -ne $expected[$f] -or $Mode -eq 'Restore'){throw "Missing original backup for $f."}
}
if($Mode -ne 'Restore'){
 if((FileHash "$PSScriptRoot\$helper") -ne $helperHash -or (FileHash "$PSScriptRoot\Mono.Cecil.dll") -ne 'C41BDB9FFD3C5F6E17D2382C1012D73703E035E3F1100245FDD4E08C8DC6EB5B'){throw 'Package files changed. Extract a fresh copy.'}
 [void][IO.Directory]::CreateDirectory($backup)
 foreach($f in $main,$uiFile){
  if(!(Test-Path -LiteralPath "$backup\$f")){[IO.File]::Copy("$dir\$f","$backup\$f")}
  if((FileHash "$backup\$f") -ne $expected[$f]){throw "Backup failed for $f"}
 }
 $stage=Join-Path $backup 'stage'
 [void][IO.Directory]::CreateDirectory($stage)
 Add-Type -LiteralPath "$PSScriptRoot\Mono.Cecil.dll"
 $resolver=New-Object Mono.Cecil.DefaultAssemblyResolver
 $resolver.AddSearchDirectory($dir)
 $resolver.AddSearchDirectory("$PSScriptRoot")
 $read=New-Object Mono.Cecil.ReaderParameters
 $read.AssemblyResolver=$resolver
 function ReadModule($file){[Mono.Cecil.ModuleDefinition]::ReadModule($file,$read)}
 $mod=ReadModule "$backup\$main"
 $screen=$mod.Types | Where-Object Name -eq ScreenSettingsHelper
 $filter=$screen.NestedTypes.Methods | Where-Object Name -eq '<GetAvailableResolutions>b__13_0'
 $filter.Body.Instructions.Clear()
 $il=$filter.Body.GetILProcessor()
 $il.Emit([Mono.Cecil.Cil.OpCodes]::Ldc_I4_1)
 $il.Emit([Mono.Cecil.Cil.OpCodes]::Ret)
 $ctor=$screen.Methods | Where-Object Name -eq '.ctor'
 $floats=@($ctor.Body.Instructions | Where-Object {$_.OpCode.Name -eq 'ldc.r4'})
 if($floats.Count -ne 2){throw 'Ratio constructor changed'}
 $floats[0].Operand=[single]4
 $floats[1].Operand=[single]3
 $movie=$mod.Types | Where-Object Name -eq CinematicPlayer
 $lib=ReadModule "$PSScriptRoot\$helper"
 $fit=$mod.ImportReference(($lib.GetType('HMCRT').Methods | Where-Object Name -eq Fit))
 $late=New-Object Mono.Cecil.MethodDefinition('LateUpdate',[Mono.Cecil.MethodAttributes]::Private,$mod.TypeSystem.Void)
 $movie.Methods.Add($late)
 $il=$late.Body.GetILProcessor()
 # Mark the decorative title loop before prewarming it.
 $flag=New-Object Mono.Cecil.FieldDefinition('HMCRTTitle',[Mono.Cecil.FieldAttributes]::Assembly,$mod.TypeSystem.Boolean)
 $movie.Fields.Add($flag)
 $title=$mod.Types | Where-Object Name -eq TitleScreenMenuView
 $init=$title.Methods | Where-Object Name -eq Init
 $warm=$init.Body.Instructions | Where-Object {$_.OpCode.Name -eq 'callvirt' -and $_.Operand.Name -eq 'PreWarm' -and $_.Previous.Operand.Name -eq 'titleVideo'}
 if(@($warm).Count -ne 1){throw 'Unexpected title video setup'}
 $edit=$init.Body.GetILProcessor()
 $edit.InsertBefore($warm,$edit.Create([Mono.Cecil.Cil.OpCodes]::Dup))
 $edit.InsertBefore($warm,$edit.Create([Mono.Cecil.Cil.OpCodes]::Ldc_I4_1))
 $edit.InsertBefore($warm,$edit.Create([Mono.Cecil.Cil.OpCodes]::Stfld,$flag))
 $skip=$il.Create([Mono.Cecil.Cil.OpCodes]::Ret)
 $il.Emit([Mono.Cecil.Cil.OpCodes]::Ldarg_0)
 $il.Emit([Mono.Cecil.Cil.OpCodes]::Ldfld,$flag)
 $il.Emit([Mono.Cecil.Cil.OpCodes]::Brtrue,$skip)
 foreach($field in 'rawImage','VideoPlayer'){
  $il.Emit([Mono.Cecil.Cil.OpCodes]::Ldarg_0)
  $il.Emit([Mono.Cecil.Cil.OpCodes]::Ldfld,[Mono.Cecil.FieldReference]($movie.Fields | Where-Object Name -eq $field))
 }
 if($Mode -eq 'Adaptive'){$il.Emit([Mono.Cecil.Cil.OpCodes]::Ldc_I4_2)}elseif($Mode -eq 'Bars'){$il.Emit([Mono.Cecil.Cil.OpCodes]::Ldc_I4_1)}else{$il.Emit([Mono.Cecil.Cil.OpCodes]::Ldc_I4_0)}
 $il.Emit([Mono.Cecil.Cil.OpCodes]::Call,$fit)
 $il.Emit([Mono.Cecil.Cil.OpCodes]::Ret)
 $il.Append($skip)
 # Only the loading prefab receives the extra callback.
 $loading=$mod.GetType('LoadingScreenBackground')
 if(!$loading -or ($loading.Methods.Name -contains 'LateUpdate')){throw 'Unexpected loading screen type'}
 $layout=$mod.ImportReference(($lib.GetType('Loading31').Methods | Where-Object Name -eq Fit))
 $update=New-Object Mono.Cecil.MethodDefinition('LateUpdate',[Mono.Cecil.MethodAttributes]::Private,$mod.TypeSystem.Void)
 $loading.Methods.Add($update)
 $body=$update.Body.GetILProcessor()
 $body.Emit([Mono.Cecil.Cil.OpCodes]::Ldarg_0)
 $body.Emit([Mono.Cecil.Cil.OpCodes]::Call,$layout)
 $body.Emit([Mono.Cecil.Cil.OpCodes]::Ret)
 $mod.Write("$stage\$main")
 $mod.Dispose()
 $lib.Dispose()
 if($UI -eq 100){Copy-Item -LiteralPath "$backup\$uiFile" "$stage\$uiFile" -Force}else{
 $u=ReadModule "$backup\$uiFile"
 $scaler=$u.GetType('UnityEngine.UI.CanvasScaler').Methods | Where-Object Name -eq HandleScaleWithScreenSize
 $il=$scaler.Body.GetILProcessor()
 $call=$scaler.Body.Instructions | Where-Object {$_.OpCode.Name -eq 'call' -and $_.Operand.Name -eq 'SetScaleFactor'}
 $il.InsertBefore($call,$il.Create([Mono.Cecil.Cil.OpCodes]::Ldc_R4,[single]($UI/100.0)))
 $il.InsertBefore($call,$il.Create([Mono.Cecil.Cil.OpCodes]::Mul))
 $u.Write("$stage\$uiFile")
 $u.Dispose()
 }
 $resolver.Dispose()

 $known+=@( (FileHash "$stage\$main"), (FileHash "$stage\$uiFile") )
 $known | Select-Object -Unique | Set-Content -LiteralPath $state
 [IO.File]::Copy("$PSScriptRoot\$helper","$stage\$helper",$true)
}else{$stage=$backup}
$rollback=Join-Path $backup 'previous'
[void][IO.Directory]::CreateDirectory($rollback)
$changed=@()
foreach($f in $helper,$uiFile,$main){
 if(Test-Path -LiteralPath "$dir\$f"){[IO.File]::Copy("$dir\$f","$rollback\$f",$true)}
}
try{
 foreach($f in $helper,$uiFile,$main){
  if($Mode -eq 'Restore' -and $f -eq $helper){continue}
  $hash=FileHash "$stage\$f"
  if((Test-Path -LiteralPath "$dir\$f") -and (FileHash "$dir\$f") -eq $hash){continue}
  $changed+=$f
  [IO.File]::Copy("$stage\$f","$dir\$f",$true)
  if((FileHash "$dir\$f") -ne $hash){throw "Failed verification for $f"}
 }
 if($Mode -eq 'Restore' -and $foundHelper){Remove-Item -LiteralPath "$dir\$helper"}
}catch{
 $problem=$_
 foreach($f in $changed){
  if($f -eq $helper -and !$foundHelper){[IO.File]::Delete("$dir\$f")}
  else{[IO.File]::Copy("$rollback\$f","$dir\$f",$true)}
 }
 throw $problem
}
Write-Host "Verified $Mode installation." -ForegroundColor Green

