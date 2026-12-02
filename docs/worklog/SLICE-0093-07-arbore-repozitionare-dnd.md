# SLICE-0093-07 — Repoziționare prin drag-and-drop în AdvancedTreeControl

02.12.2026. Continuă [0093-04](SLICE-0093-04-arbore-lupa-pune-focus-in-casuta.md), dedicat controlului arbore.

- `RepositionByDND` este o proprietate din categoria **K-BOT: DND**, cu valoarea implicită `False`. Activează mutarea sub un alt nod din același arbore, inclusiv pentru selecții multiple și subarbori. Destinația se deschide după mutare. `NodeDragOver` poate refuza o mutare validă.
- `NodesRepositioned` transmite nodurile mutate, părinții anteriori, părintele nou și ierarhia încărcată după mutare, în ordinea arborelui. Gazda decide cum salvează relațiile în modelul de date.
- Copiii destinației sunt ordonați alfabetic în română pentru etichete text simple. `RepositionComparer` preia cheile reale și sensul de sortare din ecran atunci când ordinea este numerică, cronologică, descrescătoare sau bazată pe etichete compuse.
- KBot.Controls are `FileVersion` 1.85.16.1. Opțiunea este disponibilă în control pentru activare în ecranele care o folosesc.

Fișiere cu modificări de implementare și documentație

- `src/KBot.Controls/Tree/AdvancedTreeControl.Drag.vb`
- `src/KBot.Controls/Tree/AdvancedTreeControl.Reposition.vb`
- `src/KBot.Controls/Tree/AdvancedTreeControl.md`
- `src/KBot.Controls/KBot.Controls.vbproj`

Compilarea, testele și proba pe ecran nu au fost executate.
