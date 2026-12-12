# SCORE Modern

Windows application for legacy SCORE music engraving files. Core **0.4.0 RC4**, build **3382**; managed Core DLL **0.3.61.11**.

RC4 includes the latest verified DAT display, retained control, text, drawing-resource and cache corrections, alongside the existing engraving, editing, printer, PAGE and SCORLAS workflows. SCOR4 differences are selected in Preferences. The completed finite DAT verification scope excludes unavailable resource cases; it does not claim exhaustive equivalence for all original parameter combinations. The unspecified later PAGE4 4.01 transposition correction remains uncertified.

## Build

```powershell
& .\ScoreModern\Build.ps1 -OutputDirectory (Join-Path $PWD 'build')
```

The default build compiles the Core DLL from `ScoreReverseEngineering/NativeFragments`. Build the application and DLL together. Windows and the .NET Framework C# compiler are required. Licensed SCORE resources and fonts must be supplied separately.

See the [Programmer's Manual](ScoreModern/TechnicalManual/README.md), [SCOR4 chapter](ScoreModern/TechnicalManual/07-scor4.md), [DLL guide](ScoreModern/TechnicalManual/06-dll-integration.md), [API reference](ScoreModern/TechnicalManual/DLL-API.md) and [DAT help](ScoreModern/Help/Topics/DAT.md).

## Publication scope

Only Core application and Core DLL source, build inputs, documentation and source assets are published. Extension application and scripting implementation, compiled binaries, releases, user settings, fonts, licensed SCORE resources and private test captures are excluded.

Publication sources use portable startup defaults and a generic legacy version label. Personal identifiers, machine-specific paths and installation identity fingerprints are removed. Copyright and third-party attribution notices remain intact. Original-runtime proof programs require separately supplied resources; their installation-specific executable digest, where needed, is supplied through `SCORE_REFERENCE_SHA256` rather than distributed in source.
