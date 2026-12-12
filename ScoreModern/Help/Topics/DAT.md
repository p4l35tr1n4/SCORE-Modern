# Original DAT display: supported boundaries

DAT is SCORE's screen drawing system. It is separate from the print-oriented display. A match in one display does not prove a match in the other.

## Numbers, meters and shapes

The special time-signature selectors above 90 follow SCORE's symbol selection, including selector 128. Selector 90 remains a numeric signature. SCOR4's vertical line with P6=0 and P7=-5 draws as a straight vertical segment; SCORE 3.11 keeps its separate wave interpretation.

The extended DAT tests cover additional retained controls on meters, library symbols, ornaments, shapes and standalone numbers. Retained means that the value stays in the score but does not change the measured drawing. It does not mean that every value or every combination has been verified. Shape P15 is a real horizontal offset.

For elliptical arcs, a step between -180 and -1 selects SCORE's dashed-arc construction. A fractional step that truncates to zero uses a one-degree step. The initial angle must lie within the angle table after SCORE's single negative-angle adjustment. Initial angles outside that table remain rejected. Long arcs can cross zero repeatedly within the checked capacity limit.

Standalone numbers retain SCORE's special formatting: -2 is a full stop, -1 is a slash, 1000 is `:00`, 1001 is A, and 1027 is an opening square bracket. These are compatibility selectors, not ordinary signed-number printing. Additional fractional font and enclosure selectors are accepted only in the tested DAT cases; the printed route has separate checks.

## Resource names and redraws

In the original DAT view, named drawing banks can remain resident after their disk file changes. The first five filename characters identify the resident bank. Use distinct prefixes when you want independent banks. Changing the resource selection creates a new resource revision; ordinary redraws retain the measured resident-bank behaviour. Modern and printed resource reading remain separate.

The original named-bank limits are 18 banks, 180 glyph-directory entries and 12,000 coordinate words. The oldest bank is removed when a limit is exceeded. Short drive-qualified and relative paths in the original six-byte filename field use the corresponding Windows drive/current directory; DOS emulator mount letters are not automatically remapped. Font metrics have their own ten-slot history. These compatibility caches do not authorize a substitute for missing font metrics.

When a loaded Code11 or Code15 item requests a new filename, a replacement applies to its working drawing. Cancelling leaves that item undrawn for the current load. Its saved filename and reset control stay unchanged. Editing a filename is a separate operation that can change the stored record.

## Zoom and empty items

In the original DOS viewport, `Z 220` is the packed form for size 2 and horizontal position 20. The vertical position follows SCORE's packed formula. `Z 220.5` retains the fractional horizontal position. Additional position arguments do not override the packed positions. Packed sizes outside the checked range are rejected.

`Z 0` with additional arguments follows the application's rebuild route. Centring an invisible final item can depend on retained display storage. The application uses that storage only when its history is known; it reports an unsupported history rather than inventing a position.

## Safe limits

Single-pair SCORE 3.11 console edits use the recovered scalar reader. A long numeric suffix can make original SCORE change an unrelated parameter as well as the requested one. The application rejects those ambiguous tokens without changing the score. This restriction does not reduce the precision of direct numeric grid entry.

A wave or dash spacing too small to advance at its current position is rejected immediately. Infinite slopes, reserved drawing-command coordinates, nonfinite values and excessive drawing capacity remain protected. Thickness checks count both coordinates and drawing markers against the 31,000-slot display bank, rather than imposing a smaller point-count cutoff. The original-invalid-state option does not authorize corrupting Windows memory.

Missing font metrics are reported explicitly. In particular, the unresolved FM41/FM50 font identities remain deferred. Runtime checks and finite original comparisons establish the documented cases, not universal equality for arbitrary packed controls or damaged files.

See [view choices](VIEW.md), [zoom](Z.md), [user drawings](CODE11.md), [shapes](CODE12.md), [included PostScript](CODE15.md) and [text](CODE16.md).
