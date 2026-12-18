# K-BOT — STATUS, slice family TTRN (KBotTextTree, arborele de text preformatat)

Cererea operatorului 18.12.2026. Numerotare TTRN-01, TTRN-02, … **Next free: TTRN-03.** Plan: `docs/PLANS/PLAN_TEXTTREE.md`.

## Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| TTRN-01 | **`KBotTextTree` + «Istoric versiuni»**: control de citire desenat de noi (Header / Title / Subtitle / Content, triunghi, indent, fonturi pe nivel, selectie pe litere, Ctrl+C simplu si Ctrl+Shift+C cu indent, meniul «Restrânge / Desfă» pe spatiul gol) | **INCHIS 18.12.2026**; aspect vazut de Adelina pe ecran | `SLICE-TTRN-01-arbore-text-noutati.md` | `src/KBot.Controls/TextTree/`; ajutor `contabil.actualizare` |
| TTRN-02 | **Acelasi arbore in «Acasa», in fereastra de actualizare si in «Ce e nou?»**: `KBotTextTreeKind.Plain`, `ReleaseNotesText.FillTree(blocks)` | **INCHIS 18.12.2026**; aspect vazut de Adelina pe ecran | `SLICE-TTRN-02-arbore-acasa-si-actualizare.md` | `AcasaPage`, `UpdateOfferForm`; ajutor `contabil.acasa` / `contabil.actualizare` |

## Current focus

Niciunul: familia e inchisa.

## Open threads

- Selectia pe litere, copierea, meniul de pe spatiul gol, schema intunecata, DPI mare, cardul din «Acasa»: rulate si verificate de operator (18.12.2026).
- Ajutor de actualizat: capturile `istoric-versiuni` si `acasa` (arata inca RichTextBox); sub-slice `0000-NN` nealocat.
- `FileVersion` din `KBot.App` nebumpat (il intreaba `push-update.ps1`).
