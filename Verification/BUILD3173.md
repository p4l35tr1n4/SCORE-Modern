# Core build 3173 verification

Verified 7 December 2026 from the anonymised publication checkout.

- Application: SCORE Modern 0.3.67 RC3, build 3173.
- Core DLL file/product version: 0.3.61.5. Assembly version remains 0.0.0.0.
- Both executable and DLL compiled together using the default build script.
- No ScoreBASIC source is included in the core build; reflection confirmed no
  ScoreBASIC types in the resulting DLL. Original SCOR4 conditional editing is
  retained, with 50 public DLL conditional-editing checks passing.

All 20 executable regression groups passed: the following ten groups ran under
both SCORE 3.11 and SCOR4 interface profiles.

| Group | Coverage |
| --- | --- |
| MUS | Exact file round-trip, parameter edit, new document |
| Text | Text metrics and layout regression checks |
| Slurs | 32 fixture files; 52 slur/slide records; both render modes |
| Beams | 32 exact round-trips; 111 ordinary beams; both render modes |
| Classic shell | Input, editing, copy, abort, undo and viewport checks |
| Startup | Editor creation, sample open, display and close |
| Integrated UI | Rulers, coordinate mapping, palette and menu ordering |
| Zoom/framing | 216 transitions and 24 edit/selection/abort workflows per profile |
| PNG | Actual executable rendering of the fixture |
| EPS | Actual executable export of the fixture |

The tests used retained SCORE fixtures and external font/library resources.
Personal paths, settings, licensed input resources and binary test outputs are
not published. These checks do not claim exhaustive original-program
equivalence. The corrected height-layout implementation is retained from the
previously verified core rebuild.

This source update excludes the SMX application and editor UI. Core and SMX now
have distinct DLL build inputs: the core DLL deliberately omits ScoreBASIC and
must not be used as an SMX replacement DLL.
