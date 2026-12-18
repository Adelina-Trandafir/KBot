# SLICE-KM01-02 — view-ul ramane pe ecran la click in arborele principal

## What changed and why

Operator: a click on a tree node looked like the whole view reloaded. Cause: `SetContext` hid the
content (`ShowEmpty` with a loading message) and showed it again when the server answered. Now the
layout stays, the data of the previous angajament is cleared at once and the new data fills it.
The full-view message stays only for «no data» and errors. `Reincarca` (reload after a save) is
unchanged. E-Factura did not hide its content, so it is unchanged.

## Files touched (`src/KBot.App`)

- `KBotForm/Views`: RezervariView, ReceptiiView, PlatiView, OrdView, NoteCabView, IstoricView,
  ExtraseView, SumarView, NoteCab/CabNoteVizualizarePage
- `Views/Comune`: DdfView, Ddf/DdfFileBrowser

## Test results

`dotnet build src/KBot.App` — 0 warnings, 0 errors. No tests run.

## Left unverified or deferred

- Not run and not seen on screen.
- Status: `KBOT_STATUS_KM.md` and the index line in `KBOT_STATUS.md` not written yet.
- Help (next free 0000-273): not written. No topic mentions the removed loading messages.
