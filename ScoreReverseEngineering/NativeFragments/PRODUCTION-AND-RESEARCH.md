# Production and research ownership

Updated 8 December 2026 during the non-playback SCORE/SCOR4 recovery batch.

A source-file inventory is not a count of recovered original routines. The explicit build source list determines production inclusion. Proof executables and independent arithmetic models deliberately remain outside the application DLL.

| Research module | Purpose and production counterpart |
| --- | --- |
| `IndependentFlagArithmetic` | Independent arithmetic/condition-code oracle for comparison tests. It supplies no engraving operation. |
| `VerticalRasterFlagsModel`, `HorizontalRasterFlagsModel`, `SlopedRasterFlagsModel`, `EqualStepRasterFlagsModel` | Independent raster flag models. Tests compare effects; production drawing follows the integrated vector/raster routines. Adding these models to the DLL would not recover another caller. |
| `ScanParameterPreparation` | Bounded projection of SCORE 3.11 27A1:049D–05C3. Requires the caller's accessible adjacent words; does not recreate an entire DOS frame. Current item/context preparation is integrated in `NativeNotationView` and the page/document context producers. |
| `ScanP8Conversion` | Finite numeric projection of 27A1:057D–05B8. Does not deliver exceptional x87 flags/stack state. Staff P8/P10 geometry is integrated in structural vectors and `NativePageHeight`; H/HS uses measured screen bounds. |
| `VectorMinimumScan` | Minimum-only projection of 27A1:05C8–0667. Production H/HS scans integrated drawing vectors, signed staff guides and displayed staff numbers, also computing the upper bound. This helper alone cannot replace that caller. |

`NativeRawArrayDiagnostics` distinguishes tracked physical storage from labelled logical reconstructions. Loading a file verifies contiguous parameter storage. Supported tracked edits preserve explicitly measured histories. When a history is unverified, strict DPY refuses to describe regenerated vectors as original memory. The opt-in logical-array view identifies its reconstruction in every continued page. Saving and reloading establishes the new file's contiguous storage; it does not recover the old DOS scratch history.

Short-record neighbour reads, stale TAB tails, item-zero overruns, nonfinite conversion exceptions and physical BIOS/FPU state require separate evidence. They are not a licence to corrupt a Windows score or relabel constructed bytes as a DOS capture. MIDI playback is outside the recovery batch.
