# Hell Maiden CRT Fix

Unofficial Windows patch for playing **Hell Maiden** on a 4:3 display. It restores missing 4:3 resolution choices, adjusts movie playback, and keeps the painted edges of loading screens visible.

**[Download v1.0 for Windows](https://github.com/Funcrafter4/Hell-Maiden-CRT-Fix/releases/download/v1.0/Hell-Maiden-CRT-1.0.zip)** · [Installation details](src/README.txt)

Use the named ZIP under Releases. GitHub's automatic source archives require a build.

## Install

1. Close the game and extract the entire ZIP outside the game folder.
2. In Steam, right-click **Hell Maiden** and select **Manage → Browse local files**.
3. Run **Hell-Maiden-CRT.cmd** from the extracted folder. Press Enter to browse, or paste the path to the game folder or Hell Maiden.exe.
4. Choose **3 — Adaptive** and press Enter for **100% UI** as a starting point.
5. Start the game and check **Display Resolution**. Select a supported 4:3 mode such as 1024×768, 1280×960 or 1600×1200. For borderless play, match the desktop resolution.

**Tested setup** — Samsung SyncMaster 957MB at 1280×960 and 94 Hz, with Adaptive and 100% UI.

The installer checks for a compatible Windows Steam build and refuses unknown game DLLs.

## Movie and UI options

| Option | Result |
| --- | --- |
| 1 — Bars | Keeps movie proportions and leaves black space where needed. |
| 2 — Stretch | Fills the screen. Widescreen images look narrower. |
| 3 — Adaptive | Detects symmetrical dark borders, crops them and stretches the remaining picture to 4:3. |
| 4 — Restore | Restores the original game DLLs and removes the helper. |

Adaptive may briefly show bars at scene changes or crop very dark scenes incorrectly. Try Bars or Stretch if playback stutters. The title loop keeps its original layout. Loading art retains its proportions with black space above and below. The patch does not replace artwork, movies or audio.

UI scaling is independent of movie mode. At 100% the original Unity UI library is used. Smaller values down to 75% reduce screen-scaled menus and HUD elements.

## Change settings or uninstall

Keep **HM-CRT-backup** in your game directory. Close the game and rerun the launcher to change options or choose **4 — Restore**. Restore before updating the game or applying another mod that edits the same files. If Steam already updated the game, avoid restoring older DLLs over newer ones. See [recovery instructions](src/README.txt).

## Build from source

Use Windows with PowerShell, the 64-bit .NET Framework C# compiler and an original compatible installation of Hell Maiden. From the repository root run

~~~powershell
.\Build.ps1 -Game "<game folder>"
~~~

The script references the installed Unity libraries, downloads Mono.Cecil 0.11.6 from NuGet, checks its SHA-256 and creates a local installer in **build/Hell-Maiden-CRT**. Use **-CecilPackage** for an offline copy of the NuGet package. The script does not patch the game. Run **Test-Borders.ps1** in PowerShell 7 for synthetic border detection tests.

A local build has its own helper checksum. Restore with the installer that applied the patch before switching between local and published builds.
