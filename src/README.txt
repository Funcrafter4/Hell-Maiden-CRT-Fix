HELL MAIDEN   /   4:3 CRT PATCH   /   1.0 PORTABLE
Unofficial Windows patch for the supported Steam build

QUICK START

1. Close Hell Maiden. Extract the entire ZIP to a writable folder outside
   the game. Keep all included files together.
2. In Steam, right-click Hell Maiden and choose Manage > Browse local files.
3. Run Hell-Maiden-CRT.cmd. Press Enter to browse for that folder, or paste
   the folder path or the full path to Hell Maiden.exe. Q cancels.
4. Choose a movie mode. Press Enter at UI scale to keep 100%.
5. Start the game normally. In Display settings select your preferred
   supported 4:3 mode. Check the selection after changing the patch.

Suggested starting point: 3 (Adaptive), 100% UI.

DISPLAY SUPPORT

Choose a supported 4:3 mode such as 800x600, 1024x768, 1280x960 or 1600x1200.
For borderless play, use a matching 4:3 desktop resolution.

The game resolution menu includes all modes reported by Unity. The window
resize target is 4:3. At 4:3 the loading illustrations retain the original
framing with black space above and below. The title loop is excluded from
the movie adjustment. No game artwork, video or audio files are replaced.

MOVIES AND UI

1  Bars       Preserve widescreen movie proportions.
2  Stretch    Fill the screen. Widescreen material looks narrower.
3  Adaptive   Detect symmetrical embedded black borders, crop them, then
              fill the screen. Dark scenes can fool detection. Brief bars
              may appear at cuts. If playback stutters, try Stretch or Bars.
              Camera-only playback falls back to Stretch.
4  Restore    Return to the original game DLLs and remove the patch helper.

UI scale is independent of movie mode. 100 keeps the original Unity UI
library. Lower values (75-99) reduce screen-scaled UI, including menus.
Run the launcher again with the game closed to change options.

COMPATIBILITY AND RESTORE

Requires Windows PowerShell 5.1 and write access to the game folder.
This package is unsigned. If Windows blocks a script, review the included
source and follow your system's policy. No permanent policy change is needed.
The installer checks the two original DLL versions by SHA-256. It stops on
unknown builds or conflicting modifications. Compatibility with future game
updates is not guaranteed. No game files are included.

Keep HM-CRT-backup inside the selected game folder. Restore with option 4
before updating the game or installing another mod that edits the same DLLs.
Do not copy backups between builds. If Steam has already replaced the files,
do not force old backups onto a new build. Use Steam's file verification
to recover original game files. Steam may leave extra mod files behind.

Tested on a Samsung SyncMaster 957MB at 1280x960 and 94 Hz.
HMCRT.cs, BorderTracker.cs and Loading.cs are the source for HMCRT.dll.
The installer uses Mono.Cecil 0.11.6 under the included MIT license.
