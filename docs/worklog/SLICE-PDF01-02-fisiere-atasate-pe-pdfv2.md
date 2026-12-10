# SLICE-PDF01-02 - previzualizarea PDF a atasamentelor DDF pe PDFV2

## Ce s-a schimbat si de ce

Operator, 10.12.2026 («trecem controlul asta ca default»): `DdfFisierPreview.vb` (atasamentele DDF: imagini, PDF, Word, Excel)
arata PDF-urile prin fereastra gazduita Adobe (`AdobeReaderHost`). Acum le arata prin `PdfV2Viewer`, ca `ReaderHostPreview`.

- `_adobe` e `PdfV2Viewer` (creat lenes, pe `pnlGazda`, fara capcana de salvare: atasamentele nu se semneaza aici).
- `ArataPdfAsync`: `ShowDocumentAsync` intoarce `AcroPdfResult`; la succes se arata panoul, altfel mesajul; indicatorul de
  ocupat se elibereaza in `Finally` (PDFV2 intoarce cand documentul e incarcat si asezat, deci `DocumentReady` nu mai trebuie).
- `InchideContainerele`: cand se pastreaza containerul Adobe nu se mai face `Detach` (urmatorul PDF inlocuieste pe cel vechi in
  acelasi vizualizator); la schimbarea containerului se face `Dispose`.
- Scoase: `OnAdobeDocumentReady`, setarile ferestrei gazduite (`AdobeHostSettings`, instanta noua) si `Relayout`.

## Fisiere

`src/KBot.App/Views/Comune/Ddf/DdfFisierPreview.vb`.

## Teste

Fara teste. Compilare `KBot.App`: 0 erori, 0 avertismente.

## Neverificat sau amanat

- NEPROBAT in aplicatie: un atasament PDF dupa altul, trecerea de la PDF la Excel / Word si inapoi, redimensionarea panoului.
- Fara ajutor nou: operatorul vede acelasi lucru (previzualizarea unui PDF).
