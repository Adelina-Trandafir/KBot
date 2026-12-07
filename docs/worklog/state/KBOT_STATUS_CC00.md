# K-BOT - STATUS, slice family CC00 (the classification combo)

Opened by the operator on 06.12.2026 («slice nou: CC00-01»). One control for choosing a classification, used everywhere a classification combo is needed.

## Registry

| Slice | Name | Status | Worklog | Notes |
|------:|------|--------|---------|-------|
| CC00-01 | **`ClasificatiiCombo`:** a `KBotComboBox` whose list is the tree of the «Clasificatii» window (capitol > subcapitol > titlu > articol > classification); opens on the current classification (no event), folds at a level, finds by code and by name, face shows code / code + name / name, automatic list width, keeps each window's own order; also the cell editor of a grid column (`KBotDataColumn.ClasificatiiSettings`). Used in NotaManuala, Burse, FacturiPlati, Contari (e-factura) and the grid columns of DDF Sectiunea A, Sabloane operatii, Receptii KE | **INCHIS 06.12.2026** (build 0/0; the operator ran it: «arata ok») | [CC00-01](../SLICE-CC00-01-clasificatii-combo.md) | Controls 1.86.1.3; undo in `_undo/CC00-01/`; control doc `src/KBot.Controls/Combo/ClasificatiiCombo.md`. Not replaced on purpose: PlanCont `cboClsfF` / `cboClsfE` (functional / economic parts), `DdfEditLinieAForm.cmbClasificatie` (masked text), `CabNoteForm.cmbIndicator` |

## Open threads

- Confirmed by the operator (06.12.2026): DDF Sectiunea A, template lines, receptions lines (KE), Contari, harness, scaling 125 / 150 %. Not looked at: a plain combo column of a grid, the group-header combo of the grid, combos with grouped items (Vercon, Parteneri) - they share the changed list and grid editor.
- The shared names of the upper levels (`ClasificatiiNamesCache`) were not checked against the server: if the read fails the headers show codes only.
- Help: nothing to record (operator, 06.12.2026).
