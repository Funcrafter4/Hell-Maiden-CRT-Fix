$ErrorActionPreference='Stop'
Write-Host 'Hell Maiden  |  4:3 CRT Patch 1.0' -ForegroundColor Cyan
Write-Host 'Close Hell Maiden first. In Steam, choose Manage > Browse local files.'
Write-Host 'Select the folder containing Hell Maiden.exe or paste its path.'
$game=Read-Host 'Enter to browse, paste a path, or Q to quit'
if($game -eq 'q'){return}
if([string]::IsNullOrWhiteSpace($game)){
 Add-Type -AssemblyName System.Windows.Forms
 $picker=New-Object System.Windows.Forms.FolderBrowserDialog
 $picker.Description='Select the game folder containing Hell Maiden.exe'
 $picker.ShowNewFolderButton=$false
 try {
  if($picker.ShowDialog() -ne [System.Windows.Forms.DialogResult]::OK){return}
  $game=$picker.SelectedPath
 } finally { $picker.Dispose() }
}
. "$PSScriptRoot\GameFolder.ps1"
$game=Resolve-HellMaidenFolder $game
Write-Host "Game folder  $game" -ForegroundColor Cyan
Write-Host '1  Bars      Keep movie proportions'
Write-Host '2  Stretch   Fill the screen'
Write-Host '3  Adaptive  Detect embedded bars, then fill the screen'
Write-Host '4  Restore   Return to original game files'
$pick=Read-Host 'Choose 1-4 or press Enter to cancel'
if($pick -notin '1','2','3','4'){return}
$mode=@('Bars','Stretch','Adaptive','Restore')[([int]$pick-1)]
$scale=100
if($mode -ne 'Restore'){
 $answer=Read-Host 'UI scale 75-100 (Enter for 100)'
 if($answer -and $answer -notmatch '^(7[5-9]|[89][0-9]|100)$'){throw 'Use a whole number from 75 to 100.'}
 if($answer){$scale=[int]$answer}
}
& "$PSScriptRoot\Patch.ps1" -Mode $mode -UI $scale -Game $game
if($mode -ne 'Restore'){Write-Host 'Choose your preferred supported 4:3 resolution in the game display menu.'}
