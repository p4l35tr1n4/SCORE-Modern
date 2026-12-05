# SCORE Modern

Windows application for legacy SCORE music engraving files. Core **0.3.67 RC3**, build **2427**; shared managed DLL source **0.3.61.4**.

RC3 includes compatibility, engraving, viewport, editing and part-extraction corrections, including key and meter state, rest consolidation, cues, transposition and part resources. Legacy PAGE and SCORLAS remain available. SCOR4 differences are selected in Preferences.

## Build

```powershell
& .\ScoreModern\Build.ps1 -OutputDirectory (Join-Path $PWD 'build')
```

The default build compiles the updated DLL from ScoreReverseEngineering/NativeFragments. Binaries contains the historical RC3 release executable and DLL 0.3.61.2; those compiled artifacts were not replaced by this source-only update. Publication sources use portable startup defaults and a generic legacy version label. Copyright and attribution notices are retained.

See the [technical manual](ScoreModern/TechnicalManual/README.md), [SCOR4 chapter](ScoreModern/TechnicalManual/07-scor4.md), [DLL guide](ScoreModern/TechnicalManual/06-dll-integration.md) and [API reference](ScoreModern/TechnicalManual/DLL-API.md). The binary package includes README, Help and TechnicalManual only alongside the executable and DLL.

The recovered compatibility domains and remaining limits are described in the manual; RC3 does not claim exhaustive equivalence for all original parameter combinations. The unspecified later PAGE4 4.01 transposition correction remains uncertified.

## Shared DLL source update

The application source remains SCORE Modern Core 0.3.67 RC3, build 2427. The shared DLL source is updated independently to 0.3.61.4, including recovered compatibility corrections, SCOR4 conditional editing and the public ScoreBASIC engine API. No ScoreModernX application source, SMX editor UI, ScorMod/MusicXML application modules, binaries or new release assets are part of this update. Build both the Core application and DLL from source together to use the updated library.
