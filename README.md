# HugsLib — RimWorld 1.7 Waylith Log Fix

A small add-on compatibility patch for the original [HugsLib](https://steamcommunity.com/sharedfiles/filedetails/?id=818773962) by UnlimitedHugs.

Waylith stores the current game log at `Logs/Player.log` below RimWorld's persistent data directory. HugsLib 12.0.0 checks the former root-level `Player.log` path, so opening or publishing the log can fail. This patch makes `HugsLibUtility.TryGetLogFilePath()` fall back to the Waylith location.

## Requirements and load order

1. Harmony
2. Original HugsLib
3. HugsLib — RimWorld 1.7 Waylith Log Fix

Do not use this add-on with WorldLeader's legacy full HugsLib replacement. If that replacement's compatibility assembly is detected, this add-on logs a warning and does not install its Harmony patch.

## Verification

Version 1.0.0 was successfully load-tested in RimWorld 1.7 Waylith with Harmony and the original HugsLib. No startup errors were observed. The patch remains intentionally limited to correcting HugsLib's current log-file path lookup.

## Build

```powershell
dotnet build HugsLib.WaylithLogFix.csproj -c Release
```

The runtime output is `1.7/Assemblies/WorldLeader.HugsLibWaylithLogFix.dll`. The project intentionally does not redistribute `HugsLib.dll` or any other HugsLib runtime content.

## Credits

- HugsLib was created by UnlimitedHugs: https://github.com/UnlimitedHugs/RimworldHugsLib
- Harmony was created by Andreas Pardeike: https://github.com/pardeike/Harmony

## License

The compatibility patch source in this repository is released under the MIT License. HugsLib and Harmony remain under their respective licenses.
