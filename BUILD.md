# CRT installer 1.1

Run Build.ps1 from a local development checkout on 64-bit Windows with .NET Framework 4.8. The EXE in out embeds Mono.Cecil and the exact v1.0 HMCRT helper. Ship the EXE with README.txt and Dependencies/Mono.Cecil-LICENSE.txt. The helper sources are included for reference. Building the installer uses the pinned DLL and requires no game files.

## Reuse

Core contains Steam discovery, the form and verified file operations. Implement Profile using HellMaiden/Profile.cs as an example. Supply game identifiers, relative paths, original hashes, payload hashes, mode names and hints, a default index and optional UI scaling. Build receives verified original bytes and embedded payloads. Replace the desired dictionary entries in memory. Keep each game's backup folder unique. Update Program.cs profile, mutex and version, then adjust Build.ps1 inputs, resources, hashes and output. Test against disposable game copies.

## Regression test

Compile Tests/CrtTests.cs with Framework csc /out:CrtTests.exe /r:Hell-Maiden-CRT.exe beside the built EXE. Run only in a scratch directory containing a disposable game copy at Steam Library [test]/Hell Maiden. The test restores that copy if patched. Supply v1.0 reference DLLs named {mode}-{filename} for Assembly-CSharp.dll and UnityEngine.UI.dll at Bars 75%, Stretch 95% and Adaptive 100%. The test creates a fresh temporary Steam library per run. Never distribute those fixtures.
