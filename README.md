# Hell Maiden CRT Fix

Unofficial Windows patch for playing **Hell Maiden** on a 4:3 display. It restores missing 4:3 resolution choices, adjusts movie playback, and keeps the painted edges of loading screens visible.

**[Download v1.1 for Windows](https://github.com/Funcrafter4/Hell-Maiden-CRT-Fix/releases/download/v1.1/Hell-Maiden-CRT-1.1.zip)** · [Installation details](README.txt)

Use the named ZIP under Releases. GitHub's automatic source archives require a build.

## Install

1. Close the game and extract the entire ZIP outside the game folder.
2. Run **Hell-Maiden-CRT.exe**. Check the detected Steam folder or use **Browse** to select the folder containing Hell Maiden.exe.
3. Choose your settings and click **Apply patch**. The defaults are **Adaptive** and **100% UI**.
4. Start the game and check **Display Resolution**. Select a supported 4:3 mode such as 1024×768, 1280×960 or 1600×1200. For borderless play, match the desktop resolution.

**Tested setup** — Samsung SyncMaster 957MB at 1280×960 and 94 Hz, with Adaptive and 100% UI.

The installer checks for a compatible Windows Steam build and refuses unknown game DLLs.

## Movie and UI options

| Option | Result |
| --- | --- |
| Bars | Keeps movie proportions and leaves black space where needed. |
| Stretch | Fills the screen. Widescreen images look narrower. |
| Adaptive | Detects symmetrical dark borders, crops them and stretches the remaining picture to 4:3. |
| Restore originals | Restores the original game DLLs and removes the helper. |

Adaptive may briefly show bars at scene changes or crop very dark scenes incorrectly. Try Bars or Stretch if playback stutters. The title loop keeps its original layout. Loading art retains its proportions with black space above and below. The patch does not replace artwork, movies or audio.

UI scaling is independent of movie mode. At 100% the original Unity UI library is used. Smaller values down to 75% reduce screen-scaled menus and HUD elements.

## Change settings or uninstall

Keep **HM-CRT-backup** in your game folder. Close the game and run the installer again to apply different settings or choose **Restore originals**. The installer opens with default settings each time. Backups from v1.0 still work.

Restore before updating the game or installing another mod that edits the same files. If Steam has already updated the game, avoid copying older DLLs over the new ones.

## Build from source

Run **Build.ps1** from the repository root on 64-bit Windows with .NET Framework 4.8. The installer embeds the original v1.0 rendering helper and Mono.Cecil 0.11.6. Run **Test-Borders.ps1** in PowerShell 7 for synthetic border detection tests. See [build and regression tests](BUILD.md) and the [Mono.Cecil license](Dependencies/Mono.Cecil-LICENSE.txt).
