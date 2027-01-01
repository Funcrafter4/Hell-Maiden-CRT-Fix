$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if((Get-FileHash Dependencies\Mono.Cecil.dll).Hash -ne 'C41BDB9FFD3C5F6E17D2382C1012D73703E035E3F1100245FDD4E08C8DC6EB5B'){throw "Check Cecil"}
if((Get-FileHash Dependencies\HMCRT.dll).Hash -ne 'A36400E28E41F9A382E41D34BF02984A6F8212F1C7FD4977AD50E20FC7F33B94'){throw "Check helper"}
New-Item -ItemType Directory -Force out | Out-Null
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /win32manifest:app.manifest /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:Dependencies\Mono.Cecil.dll /resource:Dependencies\Mono.Cecil.dll,Mono.Cecil.dll /resource:Dependencies\HMCRT.dll,HMCRT.dll /out:out\Hell-Maiden-CRT.exe Core\*.cs HellMaiden\Profile.cs Program.cs
if($LASTEXITCODE){throw "Compilation failed"}
