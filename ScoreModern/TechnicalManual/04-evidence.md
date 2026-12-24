# 04. Verification and limits

See [SCORE 4.01 evidence and limits](07-scor4.md#evidence-and-limits) for the SCOR4 profile's reference tests.

Read each result at the boundary it measured. A match at a stored coordinate word establishes that value for the tested route. A matching rendered image establishes the outcome at the tested raster configuration. Equal EPS appearance alone does not establish the same record order, packed fields, numeric literals, or storage contents.

| Evidence | Where to look | What to compare |
| --- | --- | --- |
| Executable spans, entry and exit states | [reverse-engineering decisions](../../ScoreReverseEngineering/ANALYSIS-DECISIONS.md), [coordinate recovery](../../ScoreReverseEngineering/CoordinateConverterAnalysis/README.md), [clipping faults](../../ScoreReverseEngineering/ClippingFlagsFaultAnalysis/README.md) | Original instruction span, raw inputs/outputs, flags, external DOS or BIOS effects |
| Item and layout output | [engraving root causes](../../ScoreReverseEngineering/EngravingRootCauses/README.md), [step 5 layout verification](../STEP-5-VERIFICATION.md) | Stored records, working tables and exact control route |
| DOS display | [DAT consumers](../../ScoreReverseEngineering/DatConsumerAnalysis/README.md), [DAT display modes](../../ScoreReverseEngineering/DatDisplayModes/README.md) | Raw vectors, DOS raster viewport and display state at the specified zoom |
| Glyph/text processing | [vector text integration](../../ScoreReverseEngineering/VectorTextIntegration/README.md), [FONTCONV constants](../../ScoreReverseEngineering/FontconvAnalysis/decoded-constants.json) | Bank and font version, code mapping, metrics, resulting placements and contours |
| Windows application pairing | [SCORE Modern compatibility help](../Help/Topics/COMPAT.md) | Option values and relevant differences between executable-matching and documented paths |

To reproduce an output comparison, retain the exact input bytes, selected LIB and external font versions, active PREF and PRINT settings, operation sequence, mode, and zoom or print parameters. For module-level investigation, start with the source's declared arguments. Follow the caller to determine which staff table, scratch state, and original arithmetic environment supplied them. Compare values at each indicated store or narrowing operation, including their raw bits. Preserve overlay-relative address labels as evidence labels.

Open boundaries include the unobserved WinScore large word-count variant, unverified or corrupt buffer histories, full x87 status/exception equivalence for the mathematical projections, hardware-dependent BIOS/raster side effects outside measured contexts, and executable paths or control combinations without recovery evidence. F5 playback, physical MIDI timing, and native Windows display extensions have their own scopes. The current layout and drawing modules contain guards at those boundaries. The appendices identify exact recovered literals and implementation code. Data supplied by an external font or a user drawing varies by installation and must come from that installation when reproducing its output.


## SCOR4 shared-DLL release verification

See [the verification report](../SCOR4-IMPLEMENTATION-VERIFICATION.md) for original vertex/record comparisons, unchanged classic pixels, both-application integration and explicit limits.

## Non-playback recovery review — 8 December 2026

The recovery-completion batch distinguishes reachable engraving gaps from unused research helpers and original fault histories. Its version-qualified ledger is `SCORE-SCOR4-RECOVERY-COMPLETION-BATCH.json` in the SMX project root; the original observations and isolated builds are retained under `work/recovery-completion-20261208`. This is a source revision following the documented release baseline, not an installed release.

The new observations cover SCOR4 key-bearing presets and selected notes under overlapping/partial beams; shared H/HS staff controls; unused rest, meter, key, clef and barline words; text-head attachments and their converter state; command-file recovery after input errors; additional input-position words; EDI unused tails; and fresh native PAGE ranges and partial bars. Screen-vector comparisons and printer comparisons are independent. PAGE comparisons exclude only its explicitly unwritten footer word. DPY physical histories remain distinct from labelled logical reconstructions.

A recovered screen path does not establish printer fidelity. In particular, original F6 fails while printing the measured ordinary-articulation text alias, and the negative-P11 alias fixture loses its note transform in original EPS. Both print combinations retain an explicit guard; their DAT routes are independently compared. Bare RM's unusable zero-width behavior, invalid input histories, hardware-dependent effects, and unclassified executable entries are reported as boundaries. MIDI playback remains outside this batch.


## DAT completion review — 12 December 2026

The reconciled D01–D18 batch is recorded in `work/dat-completion-20261212`. Its original-backed comparisons distinguish scalar-reader policy, special meter dispatch, SCOR4 screen verticals, retained display centring, packed zoom, text directories, alias attachments, finite auxiliary matrices, rest and arc boundaries, reset replies, number formatting, high barlines, resource histories and fault boundaries. The batch ledger records exact final build identities and pass/fail results; this paragraph is not a blanket equivalence claim.

Screen and printer acceptance remain separate. Resource-policy rejections do not establish unavailable font geometry. The ten-slot font history and named-bank FIFO are separate caches. The named-bank reader compares five-byte names; its measured resident limits are 18 banks, 180 directory entries and 12000 words. Source records survive load-time filename replies and retained-only controls unchanged.

Original wave/dash probes stop after a bounded number of requests. They demonstrate lack of numeric progress without letting the guest exhaust its array. A sloped-dash probe returns with an infinite working slope. Reserved-command coordinates and initial arc indices outside the trigonometric table remain invalid-storage boundaries. Existing capacity-handler and raster-divide proofs retain their own scopes; a register-level fault proof is not automatically a natural musical-input witness.

The Help topic [DAT display boundaries](../Help/Topics/DAT.md) gives the practical interpretation. The final reconciliation supersedes historical missing-feature lists only for its declared fixtures and dispositions. FM41/FM50 identity deferrals remain explicit.
