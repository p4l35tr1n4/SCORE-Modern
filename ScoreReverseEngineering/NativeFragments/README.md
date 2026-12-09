> Historical scope note (8 December 2026): the opening selector-only account below describes the first reconstruction milestone. It is not the current integration status. The current build selects 174 production modules; proof drivers and independent comparison models remain outside the DLL. See [production and research ownership](PRODUCTION-AND-RESEARCH.md) and the version-qualified recovery batch for present coverage. The original observations below are retained as dated evidence.

﻿# Runtime-checked native fragments

`ScoreModern.dll` is a .NET Framework library containing the isolated C# fragments documented below. It is a reconstruction test artifact, not a new SCORE application release. It has not been integrated into the Windows prototype.

The fragment covers only the conditional three-word DS copy in original overlay 8 at `2796:02D6`, instruction offsets `22` through `43`. The caller supplies the complete 64 KiB segment, signed state word and direction flag. It supplies no default data segment or direction-flag assumption. No original library assets are embedded.

`SelectorCopyProof.cs` reads the original SCORE.EXE externally, checks its hash, extracts the relevant bytes directly from overlay eight, and executes that original instruction block in a constrained interpreter. Unsupported instructions fail the test. The compiled native translation is compared with that execution for every 16-bit state word, both direction flags and two memory patterns: 262,144 cases. Results are in `verification.txt`.

`SelectorRoutine.cs` additionally translates the full selector's control flow, parameter reads, DS word-copy effects and outgoing stack-word arguments. It exposes incoming memory/context and unported callees through `ISelectorContext`; no formatting implementation or context defaults are supplied. The repeated parameter read is retained. This remains a semantic fragment, not a complete 16-bit ABI adapter.

`SelectorRoutineProof.cs` interprets the original 106-byte routine with explicit callee test doubles. Argument counts are read from the original caller's following `ADD SP,n` instructions. It compares ordered data-access events, call targets and argument words, returned-AX forwarding, and DS memory with the compiled translation. All 262,240 cases pass: the full state sweep plus cases where the two parameter reads differ, both direction flags, two memory patterns and four callee return values. Results are in `routine-verification.txt`.

These interpreter tests provide model-based comparisons against the recovered bytes. They are not recordings from execution of SCORE under DOS. Callee effects are test doubles, not inferred original behavior. Complete register/flag state, physical stack aliasing, interrupts and the real incoming context remain outside the native interface. No GUI behavior or original routine's displayed output is certified.

The comparison covers copy decisions and DS memory contents. It excludes physical stack writes/aliasing, register/flag state at a routine boundary, interrupts, formatting calls, and caller behavior. The test does not certify the complete original routine or application equivalence. The native API's argument validation is a harness boundary, not recovered SCORE behavior.

To rebuild the library, run `Build-Fragments.ps1`, which compiles the explicit fragment source list with the .NET Framework compiler. Compile each proof source separately as a console executable referencing that library. Put the library beside the proof executable. The copy/selector interpreter proofs read the original SCORE.EXE externally; runtime proofs additionally use the retained machine captures under `work`. No original executable, overlay or library resource is embedded in the fragment.

## Additional comparisons with original runtime execution

These tests use actual original SCORE debugger captures, separately from the earlier interpreter-only comparisons.

`BiosKeyReader.cs` translates the BIOS-result/output-byte effects of the original 23-byte root routine at `16FA:0841`. With measured AX=`011B`, the original writes ASCII `1B` at `871E:AC5E` and scan code `01` at `871E:AC5C`. The compiled fragment reproduces the entire 65,536-byte DS snapshot; all other bytes remain unchanged. `BiosKeyReaderProof.cs` also passes 196,608 interpreter cases across all key words with distinct, identical and physically aliased output pointers. See `keyboard-verification.txt`.

`SelectorRuntimeProof.cs` compares compiled selector cases 2 and 3 with measured DF=0 and argument `871E:D85A`. The original stops at first formatter entry `272C:2AC6`; the native proof stops at its external-call interface without inventing a callee result. Target and all three stack-word arguments match. Each case compares 65,520 DS bytes, excluding exactly 16 known physical stack bytes belonging to the selector's saved frame, arguments and far return address. State 3 changes `Rhythm` to `Marks ` identically. See `selector-runtime-verification.txt`.

Evidence summaries are in adjacent `Debugger/keyboard-reader-runtime-verification.json` and `Debugger/selector-runtime-verification.json`. Complete ABI behavior, original BIOS-device semantics, Windows key mapping, physical timing and formatter implementations remain unverified. The fragments remain outside the Windows application.


## Formatter word writer

`FormatterWordWriter.cs` translates the DS memory effects of the original 78-byte routine `1F08:2A4B`. It reads DS:D988, writes one low byte for signed 32-bit values in [-120,120], otherwise writes 7F followed by the low and high argument words, then stores the updated cursor at DS:D988. The context supplies memory access semantics. No stack/register/flag ABI adapter or GUI integration is supplied.

`FormatterWordWriterProof.cs` checks the exact original bytes and 393,216 comparisons against the recovered comparison branches: every low word for high words 0000, 0001, 7FFF, 8000, FFFE and FFFF, across seven cursor layouts including overlap with DS:D988. It also compares the normal-workflow value 9 with an actual original execution.

The project owner explicitly authorized synthetic original-runtime boundary tests -121, -120, 120 and 121. Each used a fresh VM and changed only the four stack argument bytes at the verified helper entry, then stopped at its return. `FormatterWordRuntimeProof.cs` reproduces all 65,532 checked DS bytes in every case. Exactly four bytes written by the original PUSH BP/PUSH SI are excluded; other stack bytes remain checked. The four test VMs were closed afterward. This establishes no normal-workflow reachability of synthetic arguments.

Results and retained snapshots are in `../FormatterAnalysis/word-writer-verification.json` and `../FormatterAnalysis/WordWriterRuntime`. The updated DLL has zero embedded resources. The numeric converter data/result translation has since been added with the limits below; full formatter, drawing consumer and complete application equivalence remain unverified.


## Numeric converter data/result translation

`NumericConverter.cs` ports original `1F08:1BD7` and the character helper at `1F08:1C95`. Its interface supplies segmented byte reads and status-word writes; its result exposes AX, DX and the written status value. Arithmetic, word wrapping and status branches follow the original instructions. It supplies no host number parser, default DS assumption or complete stack/register/flag ABI adapter.

`NumericInstructionProof.cs` independently interprets all 215 original instruction bytes and compares AX/DX, status and non-stack memory across 212,433 cases. Coverage includes all one/two-byte strings, decimal values -65536..65536, prefixes 0..40, malformed and large strings, status/input aliasing and input-offset wrap. These are model comparisons, not DOS executions for every input.

`NumericRuntimeProof.cs` additionally matches six original debugger captures: untouched original text `24`, explicitly approved synthetic formatter text `(121)` reaching converter text `121`, and the approved temporary converter strings `-121`, `16#FF`, `2147483648`, `12X`. Return words/status and all 65,526 or 65,524 checked DS bytes agree. Excluded bytes are the exact ten frame/sign PUSH bytes and, on paths calling the character helper, two near-call return bytes. Full snapshots, the approved provisional calling-convention model and scope are in `../FormatterAnalysis/NumericConverter`.

Compile the two numeric proof sources separately, referencing the fragment DLL. The instruction proof takes the unpacked main image and a retained 215-byte original runtime code capture. The runtime proof is driven by `work/verify_numeric_runtime.py`, whose arguments come from the recorded entry/return reports. The updated DLL has zero embedded resources. No numeric converter behavior has entered the Windows GUI.


## Consumer context saver

`ConsumerContextSaver.cs` translates the data/result effects of the original 42-byte helper `18B9:233E`. It reads the far destination pointer from the measured entry stack, then writes the entry BP, DI, SI, SP, the return IP/CS read from that stack, and entry DS, in the original order. The return value is zero. Return-address reads deliberately occur after the first four writes, preserving the original ordering when destination and stack overlap.

`ConsumerContextProof.cs` independently decodes the original instructions and compares ordered memory operations and final word memory in 524,288 model cases: every BP word across eight destination layouts, including stack word overlap and a physically aliased segment. Other entry words vary through deterministic full-word patterns. A separate byte adapter compares the actual original execution at `20DD:233E`; all 65,536 DS bytes agree, with zero exclusions, including the odd-address context destination `871E:6293`.

This is a data/result fragment, not a complete register/flag/physical-stack adapter. No setjmp, exception or nonlocal-return interpretation is assigned. No consumer/callback drawing behavior is ported on this evidence. `consumer-context-verification.txt` and `../ConsumerAnalysis` retain the results and snapshots. The DLL still embeds zero resources.


## Parameter-word reader block

`ParameterWordReader.cs` translates data effects of original block `1F08:36E0..370A`. Its context exposes explicit segmented byte/word reads and word writes. It preserves the original memory-access order: load the local far cursor, increment its offset in memory, read and sign-extend the source byte, write the two destination words, test the written byte, and on 7F reload the possibly aliased cursor, read two source words before either destination write, then add four to the current cursor. The returned word is the updated SI. No global segment defaults or complete register/flag/stack ABI are supplied.

`ParameterWordReaderProof.cs` decodes the exact 43 bytes independently. All 526,336 cases pass, including every initial byte and 65,536 extended word pairs across eight cursor/destination layouts. Ordered reads/writes and final byte memory agree, including overlap and a physically aliased segment. These extended-reader cases are model comparisons, not new DOS execution captures.

The actual original 09 parameter in the generated Rhythm buffer supplies an additional runtime comparison: all 65,536 DS bytes, local cursor and updated SI match without exclusions. The native block is checked independently of the full data helper, whose Ghidra decompilation still fails. `parameter-reader-verification.txt` and `../CallbackAnalysis` retain results and snapshots. The downstream span/display routine remains unported; the GUI is unchanged and the DLL has zero embedded resources.


## Span buffering blocks

`DirectionalStringBlocks.cs` ports the two seven-byte blocks at `1F08:00EF` (fill) and `1F08:0115` (copy). Its explicit segmented-memory adapter preserves word read-before-write operations, direction-flag index updates and the final odd byte. It returns affected index/count words, not complete flags/ABI state. Do not replace its overlapping-copy behavior with host memmove semantics.

`DirectionalStringProof.cs` compares both blocks with independent original-instruction interpreters in 147,584 cases, covering zero/odd/even/large counts, both DF values, all fill words, overlap and physically aliased segment layouts. Actual original fill count 1 and copy count 9 additionally match every captured DS/ES byte (131,072 per case) and affected index/count words, with no exclusions. The actual recordings have DF clear; DF-set and other cases remain model tests. Hardware address-limit/exception and interrupt behavior are not supplied by this interface.

`SpanBookkeeping.cs` translates the 24-byte data/index block `1F08:011F..0136`. It preserves the source-argument update, descriptor count update, remaining SI subtraction, signed-positive DI branch and the later descriptor-pointer re-read. `SpanBookkeepingProof.cs` passes 524,288 instruction comparisons across every DI word and eight pointer/descriptor alias layouts. The recorded nine-byte case matches all 65,536 DS bytes and updated SI, without exclusions.

Results are in `directional-string-verification.txt`, `span-bookkeeping-verification.txt` and `../SpanOutputAnalysis`. The complete output routine, its capacity-exhausted callee and buffer-to-display path remain unported. No GUI behavior changed; the updated DLL embeds zero resources.


## Prefix call preparation and output count

`PrefixWritePreparation.cs` translates original `1F08:33FA..3458`, including its prologue, local handle byte, prefix selection, outgoing argument pushes and external far-call frame. Entry segments/register words and memory are explicit. It retains external data pointers (DS:6391 / DS:638B), embeds no control strings, and stops at the external call boundary. Its result exposes AX/BP/SP/SI/DI and the relative callee target; it is not a complete flags/return-path adapter or DOS I/O implementation.

`PrefixPreparationProof.cs` compares the 95 original bytes with an independent instruction interpreter in 524,288 cases (all prefix/handle bytes and eight frame/descriptor/segment layouts, including ordered memory and stack wrapping). The original plus-prefix case matches every DS byte, including physical stack/local/far-call writes, and all exposed register words, with no exclusions.

`OutputCountAdvance.cs` translates `1F08:4863..486C`, preserving the stack argument read, signed CWD extension, low-word addition and ordered high-word ADC. `OutputCountProof.cs` passes 1,048,576 instruction comparisons across every count word, four counter patterns and four alias layouts. Original success and the separately approved simulated short/error continuations each match every DS byte and AX/DX, with no exclusions.

See `prefix-preparation-verification.txt`, `output-count-verification.txt` and `../DosOutputAnalysis`. Three approved simulated-return VMs were stopped at the approved return/error boundaries, captured and closed; the unmodified primary session is restored. These simulations do not establish real hardware-failure effects. Full kernel/error/display and GUI integration remain unfinished; the DLL has zero embedded resources.


## Screen-hook decision blocks

`ScreenHookDecisions.cs` ports three projections of original interrupt handler `16FA:0235`: the 35-byte forward/probe gate at 023F, 16-byte scroll decision at 0270, and ten-byte saved-word update at 029A. It uses explicit memory adapters and preserves the original signed byte comparisons, LF bypass, conditional memory reads and high-byte decrement/wrap. It does not introduce fixed window bounds. It does not supply the surrounding STI/CLD, interrupt frame/flags, BIOS calls, final far forwarding or a native glyph/graphics renderer.

`ScreenHookProof.cs` verifies the original unpacked main hash, interprets the three blocks independently and passes 1,132,544 model comparisons: 534,528 gate cases, 532,480 decision cases and all 65,536 saved words. Five natural/simulated original-runtime comparisons also pass, each checking all 65,536 DS bytes and its projected branch/result with no exclusions. Recorded paths cover an AH03 forward gate, an AH0E probe gate, a natural no-scroll decision, the approved simulated boundary decision and its saved-word update.

The fresh simulated fixture changes only DX after the verified cursor query, checks all other recorded registers and complete DS/SS snapshots unchanged by the patch, executes the original BIOS scroll/set-cursor requests, and stops before final character forwarding. It is not a physical cursor/timing claim. Raw plane-2 bytes did not change in this particular fixture, so it is not used as a visible pixel-scroll or full rendering proof. Full evidence, original vectors, source decoding provenance and limits are in `../ScreenHookAnalysis`; the test VM was closed and the primary restored at `1F1E:02A5`. The GUI remains unchanged and the DLL has zero embedded resources.

## Screen-hook restoration and forwarding

`ScreenHookForwarding.cs` translates the nine bytes at relative 16FA:02A5..02AD: four ordered stack-word POP reads and a far-pointer read through CS:01CC. It exposes restored DX/CX/BX/DS/SP and the target CS:IP. It does not execute the BIOS, IRET or supply a complete interrupt/flags ABI.

`ScreenForwardProof.cs` passes 524,288 independent original-instruction comparisons covering word patterns, eight frame/vector alias layouts, stack-offset wrapping and read order. The natural S capture additionally matches all exposed words/target and all 131,072 captured stack/code bytes unchanged, with zero exclusions. See `screen-forward-runtime-verification.json` and `../BiosCharacterAnalysis`. The DLL was rebuilt successfully and contains zero embedded resources. GUI integration remains unfinished.

## Character-output decision blocks

`CharacterOutputDecisions.cs` ports relative 16FA:0748..0754 and 0770..077F as explicit AL/BX/branch/read projections. It preserves signed-byte comparisons and conditional DS:4B98/DS:8164 reads, with no assigned alternate-flag meaning. `CharacterDecisionProof.cs` passes 1,576,960 original-instruction comparisons and two original-runtime comparisons, each checking all 131,072 DS/ES capture bytes unchanged and AL/BX/branch with zero exclusions. Model coverage is distinct from natural runtime coverage. Full flags/BIOS/rendering/return ABI remain outside the port. The rebuilt DLL contains zero embedded resources; GUI integration is unfinished. Evidence is in ../CharacterOutputAnalysis and character-decision-verification.txt.

The separately approved synthetic DS:8164=1/space fixture now verifies the alternate gate's other branch in the original VM. CharacterAlternateRuntimeProof.cs checks exact code, AL/BX/branch and every DS byte, plus captured ES alias, with no exclusions. Results are in character-alternate-runtime-verification.txt and ../CharacterOutputAnalysis/simulated-alternate. Character decisions now have three runtime block comparisons in addition to 1,576,960 model cases. The word's meaning remains unassigned and the original's five BIOS calls are evidence, not a native BIOS implementation.

## Alternate character-output sequence

`CharacterAlternateOutput.cs` translates the 50 bytes at relative 16FA:0780..07B1, ending at 07BA before the epilogue. It preserves the explicit AX stack save/read, five BIOS request preparations, byte-sized register updates and DL wrap. AX/BX/CX/DX/SS/SP and word memory are explicit; the callback supplies each BIOS effect. No BIOS register preservation is assumed. This is not a full CPU/interrupt/flags adapter or renderer, and no meaning is assigned to DS:8164.

`CharacterAlternateProof.cs` passes 262,144 independent original-instruction comparisons: all AX/DX/SP words across four explicitly scripted BIOS-effect patterns, including replacement of the saved stack word, segment/stack changes, ordered reads/writes/calls and wrapping. These are model tests with callee doubles, not original DOS executions of every case.

`CharacterAlternateOutputRuntimeProof.cs` uses a repeated, previously approved fresh-VM word=1/queued-space fixture, now captured before and after every BIOS call. All 50 live code bytes, five request/return word states, exit words and 393,216 stack-segment byte comparisons pass. At each request, the harness explicitly supplies six recorded interrupt-frame bytes; after each call it supplies the measured BIOS return registers and memory. Those external effects are replay inputs, not implemented native behavior. This checks native sequencing and stack effects at the stated boundaries, not complete flags/BIOS/rendering equivalence.

See character-alternate-output-verification.txt and ../CharacterOutputAnalysis/alternate-output-replay. The explicit-source library build succeeds with zero embedded resources. The fresh VM was closed and primary restored at 1F1E:090F. GUI integration remains unfinished.

## Character entry and return frames

`CharacterOutputFrame.cs` translates seven bytes at relative 16FA:073B..0741 and five bytes at 07BA..07BE. Enter preserves the ordered BP/DI stack writes, frame-pointer assignment and far argument's offset/segment reads through SS. Leave preserves four ordered stack reads and the RETF 4 stack advance. Interfaces expose only the changed/result words and explicit memory, not a full CPU ABI.

`CharacterFrameProof.cs` passes 524,288 independent original-instruction comparisons across word patterns, every SP offset, wrapping and ordered frame effects. Exact-boundary original-runtime checks also pass for entry and return: all projected words and all 65,536 stack bytes per case, without exclusions. Entry was captured before its BIOS query in a repeat of the already approved fresh-VM fixture; return uses the prior measured pre-epilogue/return snapshots. Hardware address-limit exceptions, complete flags, interrupts and unrelated register contracts are not supplied.

Results are in character-frame-verification.txt and ../CharacterOutputAnalysis/frame-boundaries. The library's explicit-source build passes with zero embedded resources. Test processes were verified and closed; primary restored at 1F1E:090F. The fragments have not yet been composed into a complete native character routine or integrated into the GUI.

## Composed character routine (latest)

`CharacterOutputRoutine.cs` composes the explicit word/memory/control effects of relative 16FA:073B..07BE: entry frame, initial BIOS cursor query, signed backspace and alternate decisions, all three output branches, and far return. It reuses CharacterOutputFrame, CharacterOutputDecisions and CharacterAlternateOutput. Its BIOS callback exposes all modeled register words (AX/BX/CX/DX/SI/DI/BP/DS/ES/SS/SP) and original return offsets; no preservation of those words is assumed. CS:IP is returned explicitly from the original frame. Complete CPU flags, interrupt frames/exceptions and BIOS implementation remain outside the interface.

`CharacterRoutineProof.cs` compares the composition with an independent instruction interpreter in 139,264 cases: all character bytes, four flag words, signed cursor pairs, all SP offsets, aliasing and four explicit BIOS-effect patterns. All three output branches are covered in the model. Callee effects remain test doubles, not original DOS executions of every case.

`CharacterRoutineRuntimeProof.cs` matches the full composed alternate path against a new repeat of the previously approved word=1/space fixture: all 132 live span bytes, six BIOS request/return word states, far-return/result words and 524,288 stack/data byte comparisons. The harness supplies six recorded interrupt-frame bytes per call, measured BIOS effects, and the exact permitted test patch at the 0770 second-character-read boundary. These supplied effects are not native BIOS or rendering behavior. Runtime composition coverage is currently this alternate path; prior ordinary/left-edge evidence remains block/path evidence, not an unperformed composed-runtime test.

See character-routine-verification.txt and ../CharacterOutputAnalysis/composed-routine-replay. The rebuilt DLL passes both proofs and has zero embedded resources. The fresh VM was closed and primary restored at 1F1E:090F. The earlier statement that composition is outstanding is superseded by this section; full CPU/BIOS/rendering and GUI integration remain outstanding.

## All three composed paths checked (latest verification)

The composed routine now has three full original-runtime replays: natural ordinary space (two direct BIOS calls, 196,608 stack/data byte comparisons), the previously approved simulated left-edge backspace (three direct calls, 262,144 comparisons), and the approved word=1 alternate state (six direct calls, 524,288 comparisons). Each checks the 132 live span bytes, all modeled request/return/result words and the measured far return. These are three specific fixtures, not exhaustive original runtime coverage.

The generalized CharacterRoutineRuntimeProof supports ordinary, cursor and flag replay modes. Ordinary applies no state patch. Cursor supplies the exact previously approved DL-only change after the first query; complete DS/SS captures remain unchanged by that patch. Flag supplies the approved word patch at 0770. Every mode supplies recorded interrupt-frame bytes and measured BIOS effects as external harness inputs; no native BIOS/rendering equivalence is claimed.

One nested AH03 stop inside the ordinary path's external SCORE video hook is retained in raw evidence and classified by its measured return frame 1F1E:026F; it is not counted as a direct call from the character routine. See ../CharacterOutputAnalysis/composed-ordinary/callee-internal-stops.json. This classification changes replay boundaries, not the captured evidence.

All three replays pass with the existing native library; the 139,264 instruction-model result is unchanged. The primary's test space was followed by backspace without line submission. The separate left-edge test VM was verified and closed; primary restored and checked at 1F1E:090F. GUI remains unchanged. Earlier alternate-only runtime-coverage notes are superseded by this section.

## String-output loop

StringOutputRoutine.cs ports relative 16FA:06F6..0712 as an explicit word/memory/control projection. It retains zero-byte termination, memory rereads, wrapping DI increments, ordered argument/far-call stack writes and far return. Relocated caller/callee segments are explicit inputs. Character-callee effects are external; an unexpected callee return target is exposed and stops the wrapper instead of being interpreted further. No host encoding or full CPU/flags/interrupt ABI is assigned.

StringOutputProof passes 265,216 independent original-instruction comparisons with explicit callee doubles. StringOutputRuntimeProof additionally matches the original's 79-byte function-key label sequence: 29 relocated live code bytes, all 79 argument pointers and call/return word states, final far return/results and 5,242,880 stack/data byte comparisons. Outgoing call frames are supplied by the native loop itself; character effects are measured replay inputs. Results: string-output-verification.txt and ../StringOutputAnalysis/README.md.

The rebuilt library passes both proofs and contains zero resources. No GUI behavior changed; full string-to-native-character/BIOS/rendering integration remains unfinished. The separate test VM was closed and primary restored at 1F1E:090F.

## DAT text-table word lookup

DatTextLookup.cs translates relative 020F:04C3..04D4 as AX/DX/BX and ordered-read effects, retaining 16-bit shifts and address wrapping without adding bounds checks, character meaning or floating-point policy. DatTextLookupProof passes 262,144 original-instruction comparisons and one natural original font-word-98 case, checking live bytes, AX/DX/BX and all 65,536 unchanged DS bytes with zero exclusions. The four selected bytes match external DAT offset 2900 and the later original destination store. Model out-of-range inputs are not certified original workflows.

Evidence: dat-text-lookup-verification.txt and ../DatConsumerAnalysis/README.md. A separate original consumer of two four-byte tables and one two-byte table is captured without assigning its command/symbol semantics. The library rebuild succeeds with zero resources; native arithmetic/rendering and GUI integration remain unfinished. The fresh test VM was closed and primary restored at 1F1E:090F.

## Buffered point-word append

PointBufferAppend.cs translates 93 bytes at relative 0C25:07EB..0847 after original conversion/clamps and before its epilogue. It retains the signed input-word branch, positive marker encoding +8044h, buffer/count word updates, wrapping and all ordered pointer/data rereads. Its interface supplies explicit memory and DS/SS/BP; no marker names, float conversion, capacity policy or complete CPU/ABI/rendering is supplied.

PointBufferProof passes 524,288 independent instruction comparisons and two natural runtime cases, each matching exact code, AX/BX/SI/ES and 196,608 captured segment bytes including aliases with zero exclusions. One case is linked directly from the mapped DAT array: file offset 9514 word 0001 becomes marker 8045h and count 20 becomes 22. The other comes from a different shared caller. Both original cases use positive word 0001; other words remain model tests. See point-buffer-verification.txt and ../PointBufferAnalysis/README.md.

The library rebuild passes with zero embedded resources. Fresh test processes were closed and primary restored at 1F1E:090F. Graphics-driver interpretation and GUI integration remain unfinished.

## Buffered marker and driver control

BufferedDrawControl.cs ports three projections: 13 bytes of marker decode at relative 1BF3:0041, 12 bytes of signed low-byte dispatch at 1807:0738 and 11 bytes of saved-position update at 1807:0B1C. Fields are method-specific; DecodeMarker's default CX is not an original register value, and UpdatePosition supplies no branch result. Full flags, interrupts, far jumps/returns and rasterizer are outside the interface.

BufferedDrawProof passes 786,432 instruction comparisons plus three original-runtime block checks, each matching live code, projected results and every DS byte with no exclusions. The natural original decodes 8045h to 1, moves the saved position to (20,433) without changing the compared plane, then mode 0 draws to (620,433). The complete 38,400-byte plane comparison matches an inclusive horizontal OR line: 601 bits across 76 bytes. This is one actual driver path, not all clipping/modes or a native renderer. See buffered-draw-verification.txt and ../BufferedDrawingAnalysis/README.md.

Library rebuild passes with zero resources. Test processes closed and primary restored at 1F1E:090F. GUI and native graphics integration remain unfinished.

### Horizontal raster instruction block

HorizontalRaster.cs ports original relative 1807:0AC6..0B15 (80 live-verified bytes), retaining word wrapping, ordered memory effects, endpoint swapping, row lookup and masks. The library proof passes 671,744 independent instruction-model comparisons. One natural debugger line (20,433) to (620,433) additionally matches six result words, all 65,536 DS bytes and all 65,536 plane-2 bytes, with 76 OR effects and 601 changed bits.

The external OrByte adapter is explicit: the captured fixture uses plane-2 byte OR, without claiming arbitrary VGA bus or other-plane equivalence. Successful byte-DIV paths only are covered; faults, flags, full ABI, clipping and other line cases remain unverified/unported. No CPU video-MMIO reads were introduced. Evidence: HorizontalRasterAnalysis/README.md, runtime/raster-verification.json and NativeFragments/horizontal-raster-verification.txt. Library rebuild passes with zero resources. Fresh processes checked and closed; primary restored at 1F1E:090F. GUI unchanged; native high-resolution rendering and exact rebuild remain unfinished.

### Vertical raster block

VerticalRaster.cs ports relative 1807:0A96..0AC4, the 47 instruction bytes before an unexecuted padding NOP at 0AC5. A fresh original GET of PRACTICE.MUS naturally reaches runtime 202B:0A96 with x=5, first row=412 and last row=422. The live 48-byte capture (including padding) matches the recovered executable. Seven result words, all 65,536 DS bytes and all 65,536 plane-2 bytes match the native block. Eleven OR effects change ten bits: one destination pixel was already set. Row-table entries are checked against the actual captured rows.

The independent instruction interpreter passes 20,480 model cases covering 640 columns, masks, wrapping, positive/negative row strides and data/video aliases. Model cases use ordinary RAM byte OR; the runtime fixture uses an explicit plane-2 OR adapter. General VGA bus/other-plane behavior, byte-DIV faults, full flags/ABI, clipping and other line shapes remain outside this projection. No synthetic application-state patch or CPU video-MMIO read was introduced. Evidence: VerticalRasterAnalysis/README.md and runtime/raster-verification.json. Library rebuilt with zero embedded resources; fresh test processes identity-checked and closed; primary debugger restored at 1F1E:090F. GUI unchanged, native 4K renderer and exact application rebuild unfinished.

### Sloped raster block: both stepping loops

SlopedRaster.cs ports relative 1807:09B8..0A3C, 133 bytes including both exits to 0B16. Two natural executions after documented GET match seven result words, all 65,536 DS bytes and all 65,536 plane-2 bytes each. The first has step words 2 and 2, taking the signed >= loop; the second has words 1 and 2, taking the signed < loop. Captured endpoint words are (3,414)/(5,412) and (29,424)/(30,422). Each performs three OR effects; respectively three and two bits change. Code comparison accounts only for the two original far-jump segment relocations.

Independent instruction interpretation passes 20,480 model comparisons covering 640 columns, both loops, masks, wrapping, row strides and data/video aliases. Model cases use ordinary RAM OR; original fixtures use the explicit plane-2 adapter. No synthetic drawing-state patches or CPU video-MMIO reads were introduced. General VGA bus/other-plane behavior, faults, flags/full ABI, endpoint preparation and clipping remain outside this fragment. Evidence: SlopedRasterAnalysis/README.md and both runtime raster-verification.json files. Library rebuilt with zero resources; fresh processes identity-checked and closed; primary restored at 1F1E:090F. GUI unchanged; exact application rebuild and native 4K integration remain unfinished.

### Equal-step block: approved synthetic debugger verification

Following explicit user approval, a fresh VM reached verified relative 1807:0981 and changed only DX from 0002 to BX=FFFE. All other captured registers and all 65,536 DS/SS bytes remained unchanged by the patch. The original then reached 0A3D and executed its non-greater endpoint branch through 0B16. The native block matches seven result words, all DS bytes and all plane-2 bytes, with three OR effects and three changed bits. This synthetic condition does not establish normal workflow use, or original execution of the other direction branch.

EqualStepRaster.cs is now included in the isolated native library. It passes 20,480 independent instruction-model comparisons, covering both direction branches. Arbitrary VGA bus semantics, faults, flags/full ABI, clipping/preparation and natural reachability remain outside the proof. Library rebuilt with zero resources. Fresh VM identity-checked and closed; primary restored at 1F1E:090F. GUI unchanged. Evidence: EqualStepRasterAnalysis/synthetic-runtime/patch-verification.json, raster-verification.json and README.md. This supersedes the earlier draft-only status without changing the recorded negative natural-fixture observations.

### Line preparation before clipping

LinePreparation.cs ports relative 1807:074C..078B, 64 original bytes after the stack pushes and before clipping. It preserves ordered endpoint copies, stride-word initialization, ES selection, signed SUB/JGE outcome and conditional word exchanges. The signed branch accounts for subtraction overflow; it is not a test of the wrapped difference alone.

Independent instruction interpretation passes 262,144 cases: every old-Y word paired with new-Y 0000/7FFF/8000/FFFF, varying X and segment words. Seven consecutive natural debugger cases cover both swap outcomes. Each matches all 64 live bytes, six result words and all 65,536 DS bytes; original SI/BP/DS/SS/SP/CS also remain unchanged. No synthetic state changes or video reads were introduced. Flags/full ABI, preceding pushes, clipping and complete driver behavior remain outside this fragment.

Evidence: LinePreparationAnalysis/README.md, runtime/preparation-verification.json and NativeFragments/line-preparation-verification.txt. Library rebuilt with zero resources; fresh VM identity-checked and closed; primary restored at 1F1E:090F. GUI unchanged; exact application rebuild and native 4K integration unfinished.

### Clipping block: native normal-return projection completed

LineClipping.cs now includes the whole relative 1807:078C..0980 block in the isolated native DLL. It preserves literal threshold/replacement words, signed comparisons including overflow, ordered word effects, integer IMUL/IDIV results and four exit targets. Independent interpretation passes 100,000 prepared-line comparisons (zero fault cases in that set). All 48 natural fixtures pass against the rebuilt DLL.

All nine explicitly approved synthetic boundary fixtures also pass, each in a distinct fresh VM. They cover the proposed four X crossings, two Y crossings, rejection, horizontal and vertical cases. Every case matches six result words, exit, all 65,536 DS bytes and all 501 relocated code bytes. The exact four-register/four-endpoint-word patch scope is independently recomputed from full DS/SS captures, accounting for physical aliasing. All other captured register and memory values match the allowed pre-execution patch contract. Synthetic fixtures establish synthetic behavior only; full original instruction-outcome coverage, CPU flags, divide-fault ABI and nontermination remain unverified. Projection guard/unsupported-fault exceptions are not original policy.

Native library rebuilt with zero embedded resources. All nine test VMs identity-checked and closed; primary restored and checked at 1F1E:090F. Evidence: LineClippingAnalysis/README.md and synthetic-runtime/patch-audit-and-results.json. This supersedes the clipping draft status. GUI remains unchanged; complete driver integration, native 4K rendering and exact application behavior remain unfinished.

### Clipping CPU flags and divide-error delivery completed within measured real-mode scope

LineClipping.ExecuteWithFlags returns full normal-exit EFLAGS; 100,000 independent instruction-model cases and all 57 existing original fixtures (48 natural, 9 approved synthetic) match without masking flags. ClippingCpu composes clipping with real-mode divide-error delivery instead of the earlier unsupported-fault boundary. A separate 100,000 wide-word composition proof passes 98,185 normal returns and 1,815 modeled divide-error deliveries, with zero iteration exclusions. SignedDivide16 passes 262,144 BigInteger classification/quotient/remainder comparisons. Successful standalone IDIV arithmetic flags are explicitly marked undefined.

Ten original fault deliveries pass all recorded registers/full flags and complete DS/SS views: four approved fault types, four handler continuations, one trap-flag case and one Enter-response case. Handler vector is measured as 20DD:2C66; six-byte frame contains faulting IP 08D3, CS 202B and original flags. TF-clear inputs 7212 become 7012; TF-set input 7312 is saved intact and handler flags become 7012, reaching vector zero first. Exact patch scope is audited; no assumed next-IP fault return. Emulator stack push order and normal-core undefined IMUL flag policy are explicitly supported by pinned DOSBox-X v2026.10.01 primary source; original pre-IDIV state/full flags also match an independent instruction replay. This is not physical-CPU undefined-flag equivalence.

All four continued original handlers issue observed DOS CR/LF output and reach BIOS INT16 AX=1100. In the separately approved single-Enter fixture, one queued 1C0D leads to DOS INT21 AX=4CFF; stopped before executing that termination request. Other keys and timing are not established. Handler execution is verified as original-runtime evidence; the Windows GUI/error presentation and complete runtime library are not integrated or claimed ported. Ten fresh VMs identity-checked and closed; primary restored at 1F1E:090F. Native library rebuilt with zero resources. Evidence: ClippingFlagsFaultAnalysis/README.md and three runtime verification reports. This supersedes prior flags/divide-fault limitations for the stated scope, not protected mode or arbitrary CPU configurations.

### Post-shutdown line driver composition

The old paused debugger process did not survive shutdown. Its session metadata was retained; its unsaved editor state was not inferred or reconstructed. A new original SCORE VM loaded the existing PRACTICE.MUS through the documented G fixture and now remains paused at 2417:0074 after a measured far return.

RasterDispatch.cs adds original relative 1807:0981..09B7 (55 bytes), preserving ordered word exchanges, signed comparisons and full exit flags. It passes 262,144 independent instruction-model comparisons, two new natural swap outcomes and the previously approved archived synthetic equality condition. No new synthetic patch was introduced.

LineDriverBody.cs now composes the verified selector, stack pushes, preparation, clipping, dispatch, pixel loops, stack restoration, saved-position update and optional normal RETF. Twelve natural complete body executions match all thirteen word registers/PC, preserved control flags and every captured DS/SS/plane2 byte (196,608 view bytes per case, with DS/SS alias consistency checked). Cases include vertical, sloped, horizontal and skip-raster paths. Two further comparisons include normal RETF, matching the measured return CS:IP and four-byte SP advance. All 1,008 live bytes from 0738 through 0B27 match the recovered original with MZ relocations applied.

Video byte-OR effects still use the explicit plane2 fixture adapter. Body-wide raster arithmetic flags are not projected; Known/DefinedEFlagsMask exposes only preserved non-arithmetic bits for normal returns. General VGA bus equivalence, all driver branches, other calling environments and the native 4K WYSIWYG GUI remain unfinished. The fault path delegates to the previously verified clipping CPU component; no new original whole-driver fault fixture is claimed. Library rebuilt with zero resources; GUI unchanged. Evidence: LineDriverAnalysis/README.md, dispatch-runtime/dispatch-verification.json and body-runtime/body-verification.json.

### Whole line-driver arithmetic flags completed with explicit VGA result contract

LineDriverBody.ExecuteWithFlags and ExecuteThroughReturnWithFlags now return full EFLAGS. RasterStatusFlags and per-raster ExecuteWithFlags methods implement the final arithmetic/logic flag effects; legacy partial/word-only APIs remain explicit. Independent arithmetic checks pass 983,296 cases. Four raster instruction interpreters pass 733,184 full-flag cases (ordinary RAM OR models, not original VGA executions).

Original comparisons pass twelve full bodies and three extended far returns, all with complete EFLAGS (no mask), thirteen register words/PC and complete DS/SS/plane2 views. Eleven historical nonhorizontal bodies and two returns are reused; the newly approved instrumented horizontal body adds one body and one return. Historical horizontal body case 8 is not silently counted as a full-flags proof because its CPU-visible operand was not recorded. Four additional original raster checkpoints match all flags, including the previously approved synthetic equality condition.

The horizontal final OR now requires IByteOrResultMemory.OrByteAndGetResult: actual CPU-visible ALU result, not assumed display-plane data. Paired fresh-VM tests were explicitly approved. The instrumented case performs exactly one debugger byte read at ES:DI before original OR, reading 00; mask F8 produces CPU result F8 and full observed EFLAGS 7282. Untouched baseline and instrumented case match all five recorded register/flag boundaries and complete plane2 snapshots. Three DS/SS bytes differ between VMs at BF64/CDD8/CDDE; all differences are retained without assigning meaning, and each VM's DS is unchanged across the OR. Complete cross-VM memory or hidden-latch equality is not claimed. Pinned DOSBox-X source supports read-mode semantics and its logical AF=0 policy; no arbitrary VGA bus or physical-CPU undefined-flag equivalence is claimed.

Library rebuilt with zero resources, legacy body regression checks pass, both paired VMs identity-checked/closed and preserved active debugger restored at 2417:0074. Evidence: WholeRoutineFlagsAnalysis/README.md and verification reports. This supersedes earlier whole-driver flag limitations within the documented normal-return reference scope. New end-to-end rejection/equality/fault driver fixtures are not claimed; existing component proofs retain their scope. GUI/4K integration remain unfinished.

### Finite binary32 coordinate conversion helper

CoordinateConversion.cs ports the measured finite-input path through relative 18B9:0C70..0CA2 and optional far return, with explicit x87 effects rather than a guessed host rounding mode. Existing read-only Ghidra disassembly identifies an eight-byte integer temporary; live runtime code and original stack writes confirm it. The original saves control word 1370, stores 1F70 after OR AH,0C, executes the conversion and reloads the saved word. AX/DX return the low 32 bits of the eight-byte integer. Arbitrary x87-80 inputs, status/tag/exception semantics, invalid input policy and caller clamping remain outside this fragment.

Four natural integer inputs and all eight explicitly approved synthetic finite inputs pass native body and far-return comparisons (24 checks): all thirteen word registers/full EFLAGS and complete DS/SS views. Observed fractions: +/-0.5 -> 0, +/-1.75 -> +/-1, +/-32768.75 -> +/-32768. +2147483648 stores that signed64 value and returns 80000000; -2147483904 stores that signed64 value and returns 7FFFFF00. These synthetic results establish no normal-workflow validity or higher-level clamp policy. FPU TOP advances once and entry values match exact source float32 bits; complete FPU status behavior is not ported.

Independent instruction interpretation passes 262,144 helper/frame/flag cases with external FPU effects. Independent BigInteger comparison passes 1,048,576 binary32 numeric cases, with unsupported inputs explicitly classified as outside the projection rather than original error behavior. Library rebuilt with zero resources.

One negative-boundary test was blocked before FLD by the exact patch audit: bare CF was parsed by the debugger as its carry-flag expression instead of byte CF. The failed attempt was closed and retained, not counted as a conversion. The retry uses unambiguous leading-zero byte tokens, passes its full patch audit and completes. The same formatting fix was applied to bios_queue_key.py; read-only EV 0AF 0CF 0DF verifies numeric token parsing. No application behavior was inferred from the failed fixture. All test VMs identity-checked/closed; primary restored at 2417:0074. Evidence: CoordinateConverterAnalysis/README.md and coordinate-conversion-runtime-verification.json. GUI unchanged; caller clamps, general x87 behavior and native 4K integration unfinished.

### Converted-word clamping block completed

CoordinateWordClamp.cs ports relative 0C25:0792..07EA (89 bytes) with literal working-word semantics, ordered reads/writes and full exit EFLAGS. It does not assign geometric roles to the two values. The first signed32 word pair is limited to -32600..32760. The second has an upper limit of 32750; no lower clamp is added. At exact first upper threshold the original enters its write block even though bytes stay equal, while the exact second threshold skips its write block.

Independent instruction interpretation passes 524,288 comparisons across all high/low word values under eight layouts. All eight natural and nine explicitly approved synthetic original cases pass against the rebuilt DLL: complete EFLAGS, unchanged word registers, all 89 live bytes and full DS/SS views. Each synthetic case uses a distinct fresh VM and independently audited eight-byte patch only. Original write-entry breakpoints verify inclusive/strict decisions; signed32 extremes and negative second values are recorded without assigning workflow validity. No new x87 or video behavior is assumed.

Evidence: CoordinateClampAnalysis/README.md and coordinate-clamp-runtime-verification.json. Library rebuilt with zero resources. Natural and synthetic VMs identity-checked/closed; preserved debugger restored at 2417:0074. The coordinate helper, this clamp and append component remain separately verified; a complete combined caller, capacity handling, general x87 status/fault behavior and native 4K integration remain unfinished. GUI unchanged.

### Complete normal finite buffered-point caller

BufferedPointCaller.cs connects entry/prologue, signed capacity gate, both source float32 loads, both verified conversion helpers, converted-word clamps, buffer append, epilogue and RETF 0C. Eight natural original calls from two measured caller returns (1CCA:0F05 and 0CC1:04F2) match the native body and return (sixteen checks): all thirteen word registers/full EFLAGS, complete DS/SS/two-buffer views and aliased physical contents. Each comparison covers 262,144 view bytes, not distinct physical bytes. All 253 live caller bytes match the recovered image after MZ relocation and the two measured runtime FPU-prefix fixes.

PointBufferAppend.ExecuteWithFlags now preserves carry from the final SHL SI,1 through the final INC AX, while projecting all other exit arithmetic flags. It passes 524,288 instruction-model cases with the prior alias layouts and two archived original full-flag append fixtures. Existing word-only API regression passes. The extracted caller entry/capacity gate passes 262,144 instruction-model cases; its capacity-callee branch is explicitly an unresolved request at 0764 for callee 084F, not a guessed drain/error policy. Capacity-handler runtime execution remains unverified.

The live caller-prefix check rejected a draft extra WAIT: executed prefixes at 076F/0782 are NOP,ES before FLD, rather than a separate WAIT opcode. The native request sequence was corrected to match those measured bytes before publication. General x87 status/exception/80-bit behavior remains delegated through explicit FPU effects; only the tested normal finite path is claimed.

Library rebuilt with zero resources; fresh VM identity-checked/closed; preserved debugger restored at 2417:0074. Evidence: BufferedPointCallerAnalysis/README.md and natural-runtime/caller-verification.json. GUI and native 4K integration remain unfinished. This supersedes prior statements that conversion/clamp/append were only separately composed, within the stated normal-path scope.


CapacityMessageHandler.cs and BufferedPointCaller capacity-effects APIs now cover the measured handler/caller control flow. Six original fixture checks pass with explicit recorded external callee effects. See ../CapacityHandlerAnalysis/README.md for scope and reproduction.


CapacityFollowup.cs implements only the debugger-measured route, retaining explicit effects for all four calls. Unexecuted branches return UnverifiedBranch. Two full CPU/DS/SS fixture checks pass. See ../CapacityFollowupAnalysis/README.md.


CapacityFollowup branch extension: unequal entry cleanup and both polling loops now implemented from debugger captures. Zero at 0B85 repeats key status at 0B77. Eight full CPU/DS/SS fixture checks pass; external callee effects remain explicit. Supersedes the earlier UnverifiedBranch limitation for these branches. See ../CapacityBranchAnalysis/README.md.


CapacityDeviceCallees.cs implements verified key-status/poll instruction bodies and far returns with explicit INT 16h/33h effects. Eight original fixture checks cover both status outcomes and zero/nonzero gate. See ../CapacityDeviceAnalysis/README.md.


CapacityKeyReader.cs extends the earlier byte-only reader with full word-register/flags/stack and RETF8 projection. Two original Enter fixtures pass, with BIOS effects explicit. See ../CapacityKeyReaderAnalysis/README.md.


CapacityStringOutput.cs extends string output to full word-register/flags/stack projection. Two original prompt fixtures verify 29 character call pairs and RETF4. Character effects explicit. See ../CapacityStringAnalysis/README.md.


CapacityFollowupNativeEffects connects the verified native callees. Four integrated Enter/poll fixture checks pass; only INT16/INT33 and character-output effects are replayed. See ../CapacityIntegratedAnalysis/README.md.


CapacityMessageNativeEffects connects enclosing message handler and native follow-up. Three integrated fixtures cover handler body/return and point-caller capacity comparison through RETF0C. Character/BIOS effects remain explicit. See ../CapacityMessageIntegratedAnalysis/README.md.


CapacityCharacterOutput.cs and CapacityCharacterNativeEffects extend character handling to full word registers/EFLAGS/stack. Ten original/synthetic-path fixture checks pass. INT10/its nested SCORE hook remain explicit; full caller integration not yet captured. See ../CapacityCharacterAnalysis/README.md.


CapacityMessageNativeEffects.CreateWithNativeCharacters composes all verified nested bodies including character output. Three integrated handler/caller checks pass across 70 character calls; only 140 INT10 and three INT16 effects replayed. See ../CapacityNativeCharacterAnalysis/README.md.


ScreenHookRoutine.cs supplies the full 121-byte screen-hook body through saved-vector transfer. Four full CPU/DS/SS fixtures pass with explicit nested INT10 effects. Entry interrupt frame and destination BIOS/IRET remain external. See ../ScreenHookRoutineAnalysis/README.md.


ScreenHookInterrupt.cs constructs measured real-mode INT10 entry and dispatches recursive native screen hooks. Six full CPU/DS/SS checks pass. Only saved BIOS destination and its IRET-return effects replayed; IRET itself and full capacity integration still external. See ../ScreenHookInterruptAnalysis/README.md.


Mode12Video.cs adds measured display services, plane2 oracle/cell sinks, external VGA-font reader and pinned real-mode IRET. 36 original service/return cases and three fully native capacity-output path cases pass full-state comparisons. NativeOutputBatchProof retains only keyboard effects; NativeOutputWindowsProof feeds the same path into the Windows renderer. Font bytes are external analysis inputs and never library resources. See ../NativeVideoServicesAnalysis and ../NativeOutputDisplayBatch. Exact score engraving remains unfinished.

PackedDrawingWord.cs: verified relative 14A6:0E9C..0EC6 arithmetic/data projection; three original full-DS comparisons and all signed-word model values pass. No flags, x87, symbol identity or GUI geometry claim. Evidence: ../NotationCoordinateOriginsAnalysis/.

ItemDrawingDispatch.cs: first-table route/data projection at relative 12DD:0542..0554. Reads supplied original table; no embedded targets. Exhaustive word branch/read checks and two original note/beam routes pass. CPU flags, full ABI and secondary table excluded. Evidence: ../NoteBeamBranchAnalysis/.

BeamBufferEdit.cs ports relative 00FD:0632..06C3 with complete integer registers and flags. Two original successful edit paths pass full state and all memory-view comparisons. Guard branches are instruction-derived but not runtime-tested here. Evidence: ../BeamBufferEditAnalysis/.

BeamGeometry.cs, BufferedCoordinateDecode.cs and BufferedBeamLinePipeline.cs add the native beam geometry and composed decoder/driver path. 44 original print records / 78 polygons match all coordinate bits; eight original screen invocations match full state/raster through RETF. Four fresh-VM guard cases extend BeamBufferEdit. Windows integration is under ScoreModern/NativeBeamDisplay.cs. See ../BeamRebuildBatch/README.md; general x87, tremolos and tuplet glyph output are not certified by this batch.

TextParameterPreparation and TextConverterFontState: finite Code16 parameter/spacing/font-word projection verified with TextMetricArithmetic by 3,535 exact comparisons. Not yet wired into the native renderer; see ../RestrictedTextNumericAnalysis/README.md for scope and error outcomes.

PrimitiveTextGeometry: finite packed-DAT scale/origin/point projection from14A6:0E26..0EEE, with external words and constants supplied by callers. Native integration and exact vertex/operation proofs are in ../VectorTextIntegration/README.md; no full x87 state/exception equivalence claim.
