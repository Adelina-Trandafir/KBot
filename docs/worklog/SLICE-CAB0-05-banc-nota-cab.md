# SLICE-CAB0-05 - banc de proba pentru nota de corectie CAB

## Ce s-a schimbat si de ce

Cererea operatorului (08.12.2026): de aflat unde se strica semnarea unei note facute de K-BOT. Plan:
[PLAN_BANC_NOTA_CAB](../PLANS/PLAN_BANC_NOTA_CAB.md).

- Banc nou in DevHarness > Adobe/PDF (doar Debug, doar `000_DEMO`): fluxul de azi; formular salvat de Adobe in care se
  scriu numai datele; XML generat si fisier ales de operator; redeschidere din tabela de proba.
- Documentele semnate merg numai in `KBOT_BANC_PDF`. Sesiunea de semnare lucreaza cu IDNC negat, ca sa nu atinga
  copiile din `PdfDeIncarcat` ale aplicatiei.
- Jurnalul bancului: `<AppDir>\Logs\banc_nota_cab.log`.
- Proba 2 ia sablonul pregatit de operator de pe server (`GET /api/mfp/templates/cab`, fisierul `CAB_V*.pdf`), cu
  alegere de pe calculator cand serverul nu il da. La scriere dispar randurile fictive din date, din `form` si din
  `f1135.xml` atasat.
- Aplicatia obisnuita nu se schimba: `CabNotePdf.FillDataOnly` e chemata doar de banc.

## Fisiere

`KBot.App/HarnessTests`: `CabNoteHarnessTest.vb`, `CabNoteHarnessForm.vb`, `CabNoteHarnessForm.Designer.vb`,
`CabNoteBenchReport.vb` (noi), `RecordingPdfApi.vb`. `KBot.App.vbproj`. `KBot.Xfa`: `CabNotePdf.vb`,
`XfaSignedDocument.vb` (trei ajutoare devin `Friend`), `Config.vb`, `TemplateDownloader.vb` (tipul `CAB`).
`PYTHON/routes/mfp.py` (ruta noua; de publicat).

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`): fara erori.

## Neverificat sau amanat

- Probat de operator (08.12.2026): proba 2, semnatura 1, redeschidere de pe server, semnatura 2; si cu mai multe randuri.
- Urmarea in aplicatie: CAB0-07.
