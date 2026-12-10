# SLICE-PDF01-01 - PDFV2 devine controlul PDF implicit (DDF, ORD, nota CAB, E-Factura)

## Ce s-a schimbat si de ce

Operator, 10.12.2026: experimentul PDFV2 (`src/KBot.Controls/PdfV2/`, note in `PDFV-01.md`) a mers in banc; aplicatia
foloseste de acum PDFV2 in loc de `AcroPdfViewer`, iar vechiul control ramane doar ca «deprecated». Fereastra gazduita
(`AdobeReaderHost`) nu se mai ofera in Setari.

- `ReaderHostPreview.vb` (singurul loc care crea `AcroPdfViewer`; DDF, ORD, nota CAB si fereastra facturii E-Factura trec
  prin el): `_acro` e acum `PdfV2Viewer`, creat fara `PrimerPath`; scoase evenimentele `SaveKeysSent` / `SaveNotSent` ale
  vechiului control (Ctrl+S dupa semnatura era deja oprit, ADB0-03); `RequestSave` pe ActiveX intoarce `False`; scoasa
  inchiderea controlului la fiecare document (`AcroPdfFreshControl`: PDFV2 inlocuieste documentul pe acelasi control si
  raspunde singur la «salvati modificarile?»); golirea controlului (`Clear`, `ShowNotice`) se face prin `ClearAcro`
  (`ClearAsync`, fara blocare); motorul e mereu `ActiveXReadMode`, setarea nu se mai citeste (doar un banc il poate forta
  prin `ForcedEngine`).
- `SetariAplicatieView.vb` (Setari > Aplicatie > Documente): ascunse combo-ul «PDF - motor de previzualizare», butonul de
  optiuni al ferestrei gazduite, «ActiveX - control Adobe nou la fiecare document» si «Jurnal de diagnostic detaliat»
  (vechiul control). Raman: interfata clasica, preferintele Adobe, latimea paginii, mesajele de script Adobe, panglica Excel.
- `PdfV2Viewer`: `FitWidthAfterReadMode` (Ctrl+2, setarea «latimea paginii») e din fluxul normal si sta in `PdfV2Viewer.Keys.vb`;
  `EngageSaveLock` / `ReleaseSaveLock` publice, apelate de `ReaderHostPreview`; `LockAfterSave` ramane `False`
  (decizia pentru productie ramane de luat).
- `AcroPdfViewer.vb` si `AdobeReaderHost.vb`: marcate DEPRECATED in documentatie (fara `Obsolete`, ca sa nu apara avertismente).
- Lista alertelor inchise automat (`AppSettings.AdobeTrappedAlerts`, versiunea 3): intra «nu trebuie sa fie deschise mai multe
  pdf-uri» si «Not supported in this Acrobat configuration» (nota CAB F1135). Se adauga o singura data si la PC-urile cu
  lista deja salvata.
- `AdobeNativeMethods.vb`: `GetDefaultDialogId`, `DM_GETDEFID`, `DC_HASDEFID`, `VK_RETURN` (apasarea OK a alertelor Adobe;
  butonul are id de control 0, deci doar id-ul implicit al dialogului sau tasta Enter il inchid).

## Fisiere

`src/KBot.App/Views/Comune/Ddf/ReaderHostPreview.vb`, `src/KBot.App/Setari/Views/SetariAplicatieView.vb`,
`src/KBot.Controls/PdfV2/` (inclusiv `PdfV2Viewer.Keys.vb`, `PdfV2Viewer.SaveTrap.vb`, `PdfV2Tests.vb`, `PDFV-01.md`),
`src/KBot.Controls/Adobe/AcroPdfViewer.vb`, `AdobeReaderHost.vb`, `AdobeNativeMethods.vb`, `src/KBot.Common/AppSettings.vb`,
`src/KBot.App/HarnessTests/PdfV2Harness*.vb`. Ajutor: 0000-250.

## Teste

Fara teste. Compilare `KBot.App`: 0 erori, 0 avertismente. Banca PDFV2 a fost rulata de operator (10.12.2026) cu documente CAB,
OPME si nota contabila CAB: Ctrl+H, alertele F1135 apasate singure, Save As.

## Neverificat sau amanat

- NEPROBAT in aplicatie: DDF, ORD, nota CAB si factura E-Factura pe PDFV2 (semnare cu Save As preluat, blocarea dupa salvare,
  «Salveaza» al K-BOT la factura primita, schimbarea reviziei din arbore, inchiderea ferestrei cu document modificat).
- Cod ramas dar neatins de aplicatie: `AdobeReaderHost` si tot ce tine de el in `ReaderHostPreview` (`_host`), `AdobeGazduireForm`,
  `AcroPdfFreshControl`, vechiul `AcroPdfViewer`; se sterg dupa ce PDFV2 a rulat in productie. Bancurile `AdobeLock`,
  `PdfSigning`, `ActiveXPdf` folosesc inca motorul fortat / vechiul control.
- Jurnalul `Logs\pdfv2.log` se scrie acum si in aplicatie (pornit implicit, rotit la 10 MB); linia «PDFV2 trap pressed» ajunge
  si in `adobe_preview.log`.
