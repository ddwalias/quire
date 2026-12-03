# Lane: Quire.Calculation, EfiioCsharp, EfisixsigmaImpl, Componentsmgd, Controls.Worksheet (haiku, 20261204)

- Owner: Claude worker task_eb5b625aeda4 (coordinator `orca_session_id:fdd6235e-0c22-404c-a221-3b766724035d`).
- Branch `feature/haiku-calc-20261203`, rebased on main `8be1ba14c`; landed with `lane_merge.py`.

## Landed (Release IL PASS for each project's batch)

| Project | Members | Commit on main | Release IL |
|---|---|---|---|
| Quire.EfiioCsharp | `Descriptor.Dimension` (get/set), `Descriptor(string,int,int)`, `Descriptor(int,int,int,int)`, `MakeA1Dimension`, `MakeR1C1Dimension`; `Properties.Resources` designer members (fields, `ResourceManager`, `Culture`, `template`, `template1`, ctor) | `6e8a57c93` | PASS, 100 checked |
| Quire.Componentsmgd | `VSDataValue` `GetSubmatrix`, `SetSubmatrix`, `Load(IStream)`, `Load(IStream,bool)`, `Save(IStream,bool)`, `Save(IStream,bool,bool)`; `McxComponent.FixInputs` | `74225f67b` | PASS, 109 checked |
| Quire.EfisixsigmaImpl | `DOE.FractFact.FractFact(string,bool)` parked (see below); `Efi.Sixsigma.fractfact_` parked; `DOE.MonteCarlo.Sample_` parked | `7570ec315` | PASS, 207 checked |
| Quire.Controls.Worksheet | `PageBreakCommand` field declarations moved from generated stubs to the hand-written partial (no IL of their own) | `a95b04a06` | PASS, 3132 checked |

Quire.Calculation: no open unblocked stubs; its 8 `MirrorBlocked` markers were not re-verified in this lane.

## Parks (recorded, with reasons in code)

- `DOE.FractFact.FractFact(string,bool)`: entry counts and branches match; Mathcad's loop index is in local slot 3 and the element in slot 5 (with an int at slot 1), while Roslyn's slot reuse puts the index in slot 5. Tried idiomatic `foreach`, an index loop over a copy, and an early `int` declaration.
- `Efi.Sixsigma.fractfact_`: Mathcad keeps the `uint` nfacts value on the evaluation stack across the `IsDimOf` check and the q computation, and shares one `MatVal` local for both out-variable calls. C# cannot express the stack-held value.
- `DOE.MonteCarlo.Sample_`: Mathcad loads `m_G` before storing `m_nomvals` into a local and passes that local to `Apply`, so the call target stays on the stack across the store. Two extra instructions in Roslyn output.

## Remaining (not attempted in this lane)

- Quire.EfiioCsharp `XL` (`XL()`, `GetWorksheetNodes`, `updateStringTable`, `SetWorksheetContents`, `writeExcelInIsolatedContext`, `setXmlNodeValue`, `EstablishWorksheetContext`): about 400 lines of Mathcad source.
- Quire.EfisixsigmaImpl open stubs: `DOE.Utils()` (about 8.5 KB of table-initializing IL), `DOE.Anova` (`anovaTable`, `l2rmap`, `anova_interactions(string[])`, `anova_interactions(int)`, `effect_ssb_subtotal`), `DOE.DoeAnlyz` (`BlocksInfo`, `FindDuplicates`), `DOE.Effects.general_interaction_effect`, `DOE.Polyfit` (`.ctor`, `Multidfit`, `getFitStatistics`). Earlier lanes recorded parks for several of these (`lane-efi-doe-haiku-a.md`); they were not re-verified here.
- Quire.Controls.Worksheet open unblocked stubs: `WorksheetViewModel.DirectionalMoveHandler(Direction, Vector)` and `HandleItemAddedWithoutNotification`. The 23 `MirrorBlocked` markers were not re-verified in this lane.

## Notes

- The FractFact constructor's `foreach` over the copied array was rewritten as an index loop (same IL entry count, different local slot); the parked variant keeps that shape.
- `MixedMode/*/x64` build intermediates from release gates are now ignored on main (`8be1ba14c`).
