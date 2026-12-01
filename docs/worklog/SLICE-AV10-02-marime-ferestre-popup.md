# SLICE-AV10-02 -- marimea ferestrelor popup

01.12.2026, cererea Adelinei: ferestrele «Parteneri», «Plan de conturi», «Clasificatii», «Operatii» si «Sabloane» pornesc la marimea
ferestrei «Operatii», care e si minima indiferent de spatiu; pe verticala nu se suprapun peste ribbon, stanga - dreapta pastreaza
minimul. Continua proba AV10-01.

## Ce s-a schimbat

- Designer, toate cinci: `MinimumSize` 1900x1000 (la 144 dpi); `PlanContForm` si `ClasificatiiForm` primesc si `ClientSize` 1900x1000.
- Nou: `Avacont/IKeepsMinimumWidth.vb`, marcaj pe cele cinci ferestre. `AvacontMain.Modal.vb` (`FitModal`) nu le taie latimea sub
  minim; `AvacontMain.Maximized.vb` (`MaximizedArea`) le lasa mai late decat zona paginilor si le muta spre stanga doar cat sa
  ramana pe ecran. Inaltimea se taie ca inainte. Celelalte ferestre modale sunt neschimbate.
- Ajutor: `contabil.fereastra` (eticheta `AV10-02`).

## Teste

- `dotnet build src/KBot.App/KBot.App.vbproj -t:Compile`: 0 avertismente, 0 erori. Compilarea completa nu a putut copia in `bin`
  (K-BOT rula din Visual Studio).
- Nimic rulat si nimic vazut pe ecran.

## Anulare

`_undo/AV10-02/undo.ps1`. Pentru a anula si AV10-01, se ruleaza intai acesta, apoi `_undo/AV10-01/undo.ps1`.
