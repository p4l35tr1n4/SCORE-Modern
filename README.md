# SCORE Modern

Windows application for legacy SCORE music engraving files. Core **0.3.67 RC3**, build **3173**; managed core DLL source **0.3.61.11**.

RC3 includes compatibility, engraving, viewport, editing and part-extraction corrections, including key and meter state, rest consolidation, cues, transposition and part resources. Legacy PAGE and SCORLAS remain available. SCOR4 differences are selected in Preferences.

## Build

```powershell
& .\ScoreModern\Build.ps1 -OutputDirectory (Join-Path $PWD 'build')
```

The default build compiles the core DLL from ScoreReverseEngineering/NativeFragments. This repository publishes source only. Publication sources use portable startup defaults and a generic legacy version label. Copyright and attribution notices are retained.

See the [technical manual](ScoreModern/TechnicalManual/README.md), [SCOR4 chapter](ScoreModern/TechnicalManual/07-scor4.md), [DLL guide](ScoreModern/TechnicalManual/06-dll-integration.md) and [API reference](ScoreModern/TechnicalManual/DLL-API.md).

The recovered compatibility domains and remaining limits are described in the manual; RC3 does not claim exhaustive equivalence for all original parameter combinations. The unspecified later PAGE4 4.01 transposition correction remains uncertified.

## Core source update — 9 December 2026

The application source retains the 0.3.67 RC3 / build 3173 release baseline and includes later verified recovery and compatibility corrections. This is a source update, not a new binary release.

Core DLL 0.3.61.11 includes the later SCOR4 beam/stem interpolation, finite retained input-tail handling and meter-control domain corrections, in addition to the earlier height-layout and conditional-editing work. The core application also includes the corresponding DAT/vector, editing, printer/text and PAGE integration updates.

ScoreBASIC and SMX application source remain excluded. Build the core application and its `ScoreModern.dll` together; `ScoreModernX.dll` is maintained separately. Only source, build inputs, documentation and source assets are published; generated binaries, releases, user settings, fonts and SCORE data are excluded. Machine-specific paths and private identity fingerprints are omitted. Copyright and attribution notices are retained.
