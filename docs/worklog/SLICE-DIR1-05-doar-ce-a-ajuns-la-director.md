# SLICE-DIR1-05 - the director sees only what has reached them

## What changed and why

Operator, 08.12.2026: (1) the director sees a DDF / ORD ONLY while it waits for their signature (and, answered the same day,
afterwards once signed), never before, and cannot generate them; (2) the CAB correction note (see CAB0-08) is signed by the
director first. Adapt both the director's K-BOT and the tray.

- Server, `GET /api/forexe/ddf` and `GET /api/forexe/ord`: a director session gets only the documents that reached them
  (`ddf_flux_core.ddf_a_ajuns_la_director` / `ord_a_ajuns_la_director`). ORD = PDF on the server with AB and CD signed.
- Server, `.../ddf/director/de-semnat`: also `ordonantari` (AB + CD, no Ordonator) and `note_cab`.
- Client list item `DdfDeSemnat` has a `Kind` (ddf / ord / nc); the tray request carries it.
- «Documente de semnat» (DirectorForm): column «Tip», one view per kind (DdfView, OrdView, NoteCabView, tree hidden).
- DDF / ORD views: no «Generează documentul» button and no generation for a director.
- Tray: lists the three kinds; sets `TemplateDownloader.TokenProvider` (it was never set there, so no document could be made
  from the tray, section A of a Secretar included).

- Tray, same day (approved by the operator): a click on a document of another unit moves the tray's session to that unit,
  opens the window there and moves back when it closes (`TrayChecker.SwitchToUnitAsync`, `SignerWindows.OpenAsync`). A unit
  where the role is not Director / Administrator / Secretar is not opened (a message says so). Before, the window opened
  without the document, or on another document with the same key.

- Same day, operator: the director is always on «Toate» and cannot change it. (1) The director's source filter is fixed on
  «Toate» and the title bar draws no source / subunit selector (`KbotForm.Periods`, `KbotForm.Subunit`). (2) «Documente de semnat» (K-BOT and tray) holds the
  documents of every unit of the director, with a «Unitate» column; picking one of another unit moves the session there
  (`/api/auth/switch-unit`) and closing moves it back. The ribbon button counts every unit.
- CAB0-08 follow-up: for a director an unsigned note's PDF is made again at every opening, because the work copy's name
  has no unit in it.

- Same day, operator: a signed PDF whose upload failed (`PdfDeIncarcat`) now remembers its unit and is shown and sent only
  there (`ISessionUnit`, `PendingPdfUploads`, `PdfSigningSession`); a signing session whose window left the unit before the
  upload keeps the copy instead of sending it. The retry at start skips other units' copies.

## Files touched

PYTHON/routes/forexe: ddf_flux_core.py, ddf_director.py, ord.py. KBot.Api: IDdfSendApi.vb, ApiClient.DdfSend.vb.
KBot.Common/TrayRequest.vb. KBot.App: Director/DirectorForm(.Designer).vb, Director/DirectorMode.vb,
KBotForm/Integrations/KbotForm.Director.vb, KBotForm/Views/OrdView.vb, KBotForm/Views/Ord/OrdDocumentPage.vb,
Views/Comune/DdfView.vb, Views/Comune/Ddf/{DdfDocumentPage,ReaderHostPreview}.vb. KBot.Tray: TrayContext.vb,
SignerWindows.vb, DocumentsToast.vb, TrayChecker.vb. Also KBotForm/KbotForm.{Periods,Subunit}.vb, KBotForm/Views/NoteCabView.vb, Documents/Signing/{PendingPdfUploads,
PdfSigningSession,SigningMessages}.vb, KBot.Api/ApiClient.Unit.vb. Help 0000-233. FileVersion: Api 1.0.38.0, Common 1.5.18.0, Tray 1.0.3.0.

## Test results

`dotnet build` of KBot.Tray (builds KBot.App too): 0 warnings, 0 errors. `py_compile` of the three Python files: clean.
No tests run, nothing seen on screen, no query run against a database.

## Left unverified or deferred

- The server must be published by the operator BEFORE the new app is of use (an old server sends no ORD / notes).
- `PYTHON/tests/test_forexe_ddf_director.py` fakes only the revisions query; its route test would now try real
  connections. Not changed (no test code without being asked).
- A signed copy kept before this change has no unit in it and is treated as before (any unit with the same key).
- A director's DDF without a Semnatura written by K-BOT (older documents) is not shown to them any more.
