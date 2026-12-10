---
id: avansat.documente
title: Documente: PDF, Word, Excel
part: avansat
order: 10
parent: avansat
screens: SetariAplicatieView.cboAdobeMotor, SetariAplicatieView.btnAdobeGazduire, SetariAplicatieView.chkAdobeClasic, SetariAplicatieView.chkAcroTrace, SetariAplicatieView.chkAcroNou, SetariAplicatieView.btnMesajeAdobe, SetariAplicatieView.cboExcelRibbon, AdobeGazduireForm, AdobeMesajeForm
keywords: adobe, pdf, activex, fereastra gazduita, acropdf, excel, panglica, mesaje javascript, previzualizare
open: setari:aplicatie
---
<!-- slice: 0072, 0072-01 -->
Fila **Documente** din **Setări › Aplicație** alege cum afișează K-BOT documentele în ferestrele
lui: PDF-urile DDF și ORD, atașamentele Word și Excel.

<!-- capture: avansat-documente | caption: Setări › Aplicație, fila «Documente» | goto: setari:aplicatie | prepare: Alegeți fila «Documente» din pagina «Aplicație». -->

## PDF — cum se afișează
<!-- slice: 0072-01, 0078-05, 0078-10, ADB0-03, PDF01-01 -->

PDF-urile (DDF, ORD, nota CAB, factura, atașamentele) se afișează mereu cu controlul Adobe din interiorul K-BOT, cu barele
ascunse prin modul citire (Ctrl+H). Nu mai e nimic de ales în Setări: fereastra Adobe mutată în panoul K-BOT
(«fereastra găzduită») nu se mai folosește.

Semnarea documentelor se face în Adobe.

**Adobe pornește în interfața clasică** — bifat: la deschiderea unui PDF, K-BOT pune Adobe pe
interfața clasică (bara din dreapta, meniurile vechi). Valoarea ta din Adobe se pune la loc când
închizi K-BOT sau când debifezi, deci Adobe-ul tău obișnuit nu se schimbă. Se aplică de la
următorul document deschis; un Adobe deja pornit rămâne cum era.
<!-- slice: 0078-10 -->

## Mesaje de script Adobe
<!-- slice: 0078-03 -->

Adobe arată uneori mesaje «Warning: JavaScript Window» fără importanță. **Mesaje de script
Adobe...** ține lista celor pe care K-BOT le închide singur (câte o expresie pe rând; literele
mari și mici nu contează). Orice mesaj care nu se potrivește rămâne pe ecran.

- Caseta **Probă** verifică pe loc textul unui mesaj față de listă. Textul exact al unui mesaj
  îl găsești în jurnalul Adobe (`adobe_preview.log`).
- **Lista implicită** pune la loc lista livrată cu K-BOT; **Salvează** o păstrează.

## Excel — cum se ascunde panglica
<!-- slice: 0072 -->

- **Macro**: Excel își ascunde singur panglica (o politică a calculatorului o poate refuza).
- **Fereastră**: K-BOT ascunde fereastra panglicii, ca la Word; nu poate fi refuzat.

Word are o singură metodă și nu se configurează.
