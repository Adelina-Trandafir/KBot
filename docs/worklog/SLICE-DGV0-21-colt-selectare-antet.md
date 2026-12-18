# SLICE-DGV0-21 — coltul benzii de selectare, in antet

Cerut de operator (18.12.2026), dupa ce banda de selectare a fost pornita pe grila de rezultate din «Interogari pe baze» (KBOTADMIN, `MultiQueryView.gridRes`).

## Ce s-a schimbat si de ce

- Pana acum antetul nu desena nimic deasupra benzii de selectare (un gol). Acum acolo e o celula de antet simpla, fara pictograma si fara text (`DrawRowSelectorCorner`, apelata din `DrawHeader`), cu aceeasi culoare de hover ca celelalte antete (`_hotSelectorCorner`, pus din `UpdateHeaderCellHover`).
- Click stanga pe colt selecteaza toate randurile din vedere (`SelectAllRows`, publica): dupa filtre, fara grupurile strânse, fara randul de adaugare; randul curent ramane, deci lista nu sare. Click dreapta nu face nimic.
- `Ctrl+C` / `Ctrl+Shift+C` copiaza ca pana acum.
- Doar pe grilele cu `ShowRowSelectors = True`.
- `KBot.Controls` 1.86.24.0. Fisiere: `KBotDataView.RowSelectors.vb`, `KBotDataView.Painting.vb`, `KBotDataView.Input.vb`, `KBotDataView.md`.
- Ajutorul: nu se schimba nimic; in program doar `SetariJurnalView` foloseste banda, iar ajutorul nu o descrie.

## Verificare

`KBotAdmin` (cu `KBot.Controls`) compileaza cu 0 erori. **Nevazut pe ecran, neprobat cu click.**
