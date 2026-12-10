# SLICE-0134-01 -- one function for the numbers of the documents sent to ANAF / the Treasury

## What changed and why

Operator, 10.12.2026. DDF «Fisa angajament AAB3B»: from revision 12 (27.07.2026) the last column of the table of section A
stayed empty and Adobe showed «TypeError: sumCell5.toFixed is not a function».

Cause: `DdfXmlBuilder.ToXmlNum` wrote the raw double, e.g. `76363.73000000001` (the running sum of `ValPrec` carries a binary
tail from revision 12 on). The XFA decimal field takes a value with 11 decimals as text; the form scripts
(`Cell7 = Cell5 + Cell6`, the footer `sumCell5.toFixed(2)`) then concatenate text instead of adding.

Rule (operator): every export to an ANAF document rounds to 2 decimals and follows the document's separators, and the
whole project formats those numbers in ONE place, by the kind of document.

- New `KBot.Common/DocNumbers.vb`: `DocNumbers.Text(value, DocNumberKind)` and `DocNumbers.Round2`.
  Rounding = 2 decimals, half away from zero, through `Decimal` (drops the binary tail). Dot for decimals, no thousands separator.
  - `DdfXml`, `OrdXml`: `0.00` (a zero is always `0.00`).
  - `OpPdf`: `0.00`, no zero before the dot under 1 (`.50`, `-.50`) -- the Access format the Treasury reads.
  - `NotafdWholeLei`: rounded to 2 decimals, then `Int()` (floor) -- NOTAFD.xml attributes.
  - Any other kind: `ArgumentException`.
- `DdfXmlBuilder` (form data + NOTAFD), `OrdXmlBuilder`, `OpPdfWriter` call it; their own `ToXmlNum` / `IntTrunc` /
  `AmountText` are gone.
- DDF numbers are now written with two decimals (`129705.00`, `-50.50`), where the VBA port wrote «129705» / «-50.5».
  The form's decimal field takes both.

## Files touched

`src/KBot.Common/DocNumbers.vb` (new), `src/KBot.App/Documents/Ddf/DdfXmlBuilder.vb`,
`src/KBot.App/KBotForm/Views/Ord/OrdXmlBuilder.vb`, `src/KBot.App/Avacont/IntroducereDate/Operatii/Pdf/OpPdfWriter.vb`,
`.claude/skills/slice/SKILL.md` + `Resolve-Slice.ps1` (the `/slice-nnnn-mm` rule).

## Test results

`dotnet build src\KBot.App\KBot.App.vbproj -c Debug`: 0 warnings, 0 errors. No test was run (operator rule).

## Left unverified or deferred

- Not opened in Adobe: the revisions from 12 on of AAB3B have to be generated again to see column 7 filled.
- `tests/KBot.App.Tests/DdfXmlBuilderTests.vb` still expects the old DDF text («918446», «-50.5», «1000»...); its
  expectations need the two-decimal text. Not touched, not run.
- The values already saved in `FX_DDF_REV_SA/SB` keep their binary tail in the database; only what is written to the
  documents is rounded.
- Other exports to official documents (Excel, the Python side of the wire) were not looked at.
- The `IntTrunc` of NOTAFD now floors the value rounded to 2 decimals (before: the raw double), so `75218.99999999999` gives 75219.
