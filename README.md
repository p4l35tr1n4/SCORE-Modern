# SCORE Modern

Windows application for legacy SCORE music engraving files. Core **0.4.0 RC4**, build **3383**; managed Core DLL **0.3.61.11**.

RC4 includes the latest verified DAT display, retained control, text, drawing-resource and cache corrections, alongside the existing engraving, editing, printer, PAGE and SCORLAS workflows. SCOR4 differences are selected in Preferences. The completed finite DAT verification scope excludes unavailable resource cases; it does not claim exhaustive equivalence for all original parameter combinations. The unspecified later PAGE4 4.01 transposition correction remains uncertified.

Build 3383 keeps the view still for fully visible selections and follows clipped selections. Zoom centres the active item.

## Build

```powershell
& .\ScoreModern\Build.ps1 -OutputDirectory (Join-Path $PWD 'build')
```

The default build compiles the Core DLL from `ScoreReverseEngineering/NativeFragments`. Build the application and DLL together. Windows and the .NET Framework C# compiler are required. Licensed SCORE resources and fonts must be supplied separately.

See the [Programmer's Manual](ScoreModern/TechnicalManual/README.md), [SCOR4 chapter](ScoreModern/TechnicalManual/07-scor4.md), [DLL guide](ScoreModern/TechnicalManual/06-dll-integration.md), [API reference](ScoreModern/TechnicalManual/DLL-API.md) and [DAT help](ScoreModern/Help/Topics/DAT.md).

## Publication scope

Only Core application and Core DLL source, build inputs, documentation and source assets are published. Extension application and scripting implementation, compiled binaries, releases, user settings, fonts, and licensed SCORE resources are excluded.
