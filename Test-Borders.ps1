$ErrorActionPreference='Stop'
Add-Type -Path "$PSScriptRoot\HellMaiden\BorderTracker.cs"
$t=[BorderTracker]::new()
foreach($case in '20,0','0,0','0,10','20,10','0,0'){
 $x,$y=$case.Split(',') | ForEach-Object {[int]$_}
 $a=[byte[]]::new(14400)
 for($i=$y;$i -lt 90-$y;$i++){[Array]::Fill[byte]($a,125,160*$i+$x,160-2*$x)}
 $t.Sample($a);$t.Sample($a)
 if("$($t.X),$($t.Y)" -ne $case){throw "failed $case"}
 $t.Sample([byte[]]::new(14400))
 if("$($t.X),$($t.Y)" -ne $case){throw "fade failed"}
 "OK $case"
}

