function Resolve-HellMaidenFolder([string]$InputPath){
 $p=$InputPath.Trim().Trim('"')
 if(!$p){throw 'No game folder selected.'}
 $item=Get-Item -LiteralPath $p -ErrorAction Stop
 if(!$item.PSIsContainer -and $item.Name -eq 'Hell Maiden.exe'){$item=Get-Item -LiteralPath $item.DirectoryName}
 if(!$item.PSIsContainer -or $item.PSProvider.Name -ne 'FileSystem'){throw 'Select the Hell Maiden game folder.'}
 foreach($file in 'Hell Maiden.exe','Hell Maiden_Data\Managed\Assembly-CSharp.dll','Hell Maiden_Data\Managed\UnityEngine.UI.dll'){
  if(!(Test-Path -LiteralPath (Join-Path $item.FullName $file) -PathType Leaf)){throw "Missing $file. Select the folder containing Hell Maiden.exe."}
 }
 return $item.FullName
}

