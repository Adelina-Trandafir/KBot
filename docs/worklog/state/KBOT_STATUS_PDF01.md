# K-BOT — STATUS, familia PDF01 (controlul PDF al aplicației)

Everything recorded about each slice. The index in `../KBOT_STATUS.md` says what each slice is.

---

## PDF01 — PDFV2 devine controlul PDF implicit

Operator, 10.12.2026: experimentul PDFV2 (`src/KBot.Controls/PdfV2/`, note în `PDFV-01.md`) a mers în banc; aplicația îl folosește
în locul lui `AcroPdfViewer`, iar vechiul control și fereastra găzduită sunt deprecated. Slice-urile: `PDFnn-mm`.

| Slice | Name | Status | Worklog |
|------:|------|--------|---------|
| PDF01-01 | `ReaderHostPreview` (DDF, ORD, nota CAB, factura E-Factura) pe `PdfV2Viewer`; motorul PDF și opțiunile ferestrei găzduite ascunse din Setări › Documente; lista alertelor închise automat versiunea 3 (două texte F1135); `AcroPdfViewer` / `AdobeReaderHost` deprecated (ajutor 0000-250) | GATA pe cod (build 0/0), neprobat în aplicație | [PDF01-01](../SLICE-PDF01-01-pdfv2-controlul-implicit.md) |
| PDF01-02 | Previzualizarea atașamentelor DDF (`DdfFisierPreview`) pe `PdfV2Viewer` | GATA pe cod (build 0/0), neprobat în aplicație | [PDF01-02](../SLICE-PDF01-02-fisiere-atasate-pe-pdfv2.md) |
| PDF01-03 | Fereastra «Editare vizuală a semnăturii CFPP» (`CfpSignatureForm`, modală, butoane în ribbon, machetă pe rol / titular / variantă) + coloanele Titular / Varianta / Număr sigiliu și butonul «Macheta semnăturii…» în «Semnare DDF» (SQL de mână, ruta `ddf_flux.py` cu catalog, API); scoase `CfpStampForm` și butonul din Setări; ajutor 0000-273 | GATA pe cod (build 0/0; ruta probată pe baza locală), neprobată pe ecran; SQL-ul și serverul nerulate | [PDF01-03](../SLICE-PDF01-03-semnatura-cfpp-fereastra-noua.md) |

Next free: PDF01-04

### Open threads — PDF01

- **PDF01-03, de făcut de operator:** scriptul `sql/PDF01_03_ddf_comp_rol_semnatura.sql` pe SURSA + «Sincronizează unitățile»; urcarea lui `ddf_flux.py` și a catalogului SQL. De probat pe ecran: tabelul «Semnare DDF» cu coloanele noi, Designer-ul ferestrei cu `SplitContainer`, butoanele din ribbon, «Config. în Adobe», Ctrl+Z / Ctrl+Y.

- De probat în aplicație: DDF, ORD, nota CAB (semnare, «Salvare ca» preluat, blocarea după salvare, schimbarea reviziei), factura
  E-Factura (caseta «Salvează» a K-BOT), atașamente PDF una după alta.
- `LockAfterSave` e `False` în PDFV2; valoarea pentru producție (aplicația veche bloca Adobe după salvare) se hotărăște după probă.
- De șters după ce PDFV2 a rulat în producție: `AcroPdfViewer*`, `AdobeReaderHost` și `_host` din `ReaderHostPreview`, `AdobeGazduireForm`,
  `AppSettings.AcroPdfFreshControl`, controalele ascunse din Setări, bancurile `AdobeLock` / `PdfSigning` / `ActiveXPdf`.
- `PdfV2Tests.vb` (jurnalul `pdfv2.log` și piesele de banc) rămâne în `KBot.Controls`; ce rămâne la înlocuirea jurnalului e în `PDFV-01.md`.
- Ajutorul: captura `avansat-documente` (Setări › Documente) de refăcut.
