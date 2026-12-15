---
id: contabil.ord.editor
title: Editorul de ordonanțare
part: contabil
order: 72
parent: contabil.vederi.ord
screens: OrdEditForm, OrdBeneficiariPage, OrdDocumentePage, OrdAtasamentePage, OrdTextForm
keywords: editor ordonantare, beneficiari, documente justificative, atasamente, imagini, salveaza ordonantarea, cod fiscal, iban
open: view:ord
---
<!-- slice: 0049, 0049-02, 0113, 0113-01 -->
Editorul **«Ordonanțare de plată»** se deschide, ca fereastră a lui, cu bara lui de titlu, mai mică decât spațiul de
lucru, la o ordonanțare nouă și la «Modifică ordonanțarea». Cât e deschis nu poți lucra în fereastra principală.

<!-- capture: ord-editor | caption: Editorul de ordonanțare, pagina «Beneficiari» | goto: view:ord | prepare: Clic dreapta pe o ordonanțare din arbore › «Modifică ordonanțarea». | redo: 2026-12-14 18:00 | why: RBB0-01: butoanele de adaugare / modificare / salvare / renuntare si import / export stau in ribbon in grupurile «EDITARE» si «Import / Export»; ORD0-02: editorul nu mai are butoane jos, «Salvează» stă în dreapta ribbonului; 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor; 0114-05: arborii nu mai au iconita de descarcare a extraselor (cea cu cardul din lista angajamentelor a plecat; descarcarea e butonul din ribbon); 0113-01: editorul e din nou o fereastră cu bara lui de titlu și cu «Renunță», mai mică decât spațiul de lucru, nu o pagină a ferestrei principale -->

**Sus** e antetul: codul angajamentului, obiectul DDF, **numărul** (la o ordonanțare nouă: «se
alocă la salvare»), **data** și totalul. Data e cea care se scrie în document; plățile acoperite
rămân cele ale zilei pentru care s-a generat ordonanțarea.

Dacă la generare ceva lipsește (o clasificație, de exemplu) sau ziua are peste 25 de parteneri,
avertismentul apare sus, de la început.

## Beneficiari
<!-- slice: 0049, 0049-02, AV19-01, 0000-202, AV19-05, 0000-204 -->

- Lista din stânga: beneficiarii ordonanțării. Pentru cel ales vezi și completezi **denumirea,
  codul fiscal, contul IBAN și banca**. Contul se alege din lista conturilor partenerului (banca vine odată cu el)
  sau se scrie. La o ordonanțare generată din recepție se propune contul **implicit** al partenerului (sau singurul);
  dacă are mai multe și niciunul implicit, îl alegi.
- **Plătit către** — apare când furnizorul beneficiarului are **beneficiari ai plății** trecuți în «Parteneri» (de exemplu o poprire). Primul rând este emitentul facturii, apoi vin beneficiarii lui. Nimic nu se alege singur; alegerea schimbă **denumirea, codul fiscal și conturile oferite**, iar contul și banca se aleg din nou.
- **Partener** — partenerul din nomenclator care corespunde beneficiarului; completează codul
  fiscal și contul, dacă sunt goale.
- Grila: rândurile de plată ale beneficiarului (clasificație, explicație, recepții, plăți
  anterioare, valoare, rămas), cu **TOTAL** jos.
- **«Grupează pe clasificații»** — bifat, lista din stânga arată clasificațiile, iar grila contul
  IBAN; nebifat, lista arată beneficiarii, iar grila codul SSI.

## Documente justificative
<!-- slice: 0049, 0049-02, 0000-179 -->

- Primul rând al listei, **«< TOȚI BENEFICIARII >»**, ține documentele comune întregii
  ordonanțări. Un beneficiar anume arată și documentele lui, și pe cele comune. Cu un singur
  beneficiar, rândul acesta lipsește.
- **«Adaugă rând»** cere textul documentului (de exemplu factura) și îl pune pe beneficiarul
  selectat; pe «< TOȚI BENEFICIARII >» textul se dă tuturor, câte o copie fiecăruia.
- **«Adaugă fișier»** anexează unul sau mai multe fișiere la beneficiarul selectat.
- **✕** de la capătul unui rând text îl șterge; **«Șterge fișierul»** îl șterge pe cel ales. Un
  document comun nu se poate șterge de pe un beneficiar anume: se șterge de pe «< TOȚI BENEFICIARII >».

**Cel puțin un rând text trebuie să existe**, altfel ordonanțarea nu se poate salva.

## Atașamente
<!-- slice: 0049 -->

Imaginile atașate ordonanțării:

- **«Adaugă»** — alegi una sau mai multe imagini de pe disc;
- **«Lipește»** — pune imaginea din memoria temporară (de exemplu o captură de ecran copiată);
- **«Șterge»** — scoate imaginea; dispare de pe server la următoarea salvare.

Imaginile se încarcă pe server **după** salvarea ordonanțării.

## Salvarea
<!-- slice: 0049, 0049-02, 0113, 0113-01, ORD0-02, 0000-264, RBB0-01, 0000-268 -->

Editorul nu are butoane în partea de jos. Cât e deschis, **«Salvare»** stă în **dreapta ribbonului** ferestrei
principale, în grupul «Ordonanțare», lângă **«Închide»**.

**«Salvare»** verifică întâi tot și, dacă lipsește ceva, spune **toate** problemele
deodată: data, compartimentul, CUAL, denumirea / codul fiscal / contul unui beneficiar,
clasificația sau unitatea unui rând de plată, legătura cu documentul de fundamentare, rândul text.
Cu totul în regulă, K-BOT întreabă «Salvez datele?» și scrie ordonanțarea **dintr-o dată**: ori se
salvează toată, ori nimic.

Dacă o imagine nu se poate încărca după salvare, ordonanțarea **rămâne salvată** și K-BOT spune ce
imagine lipsește; o adaugi din nou cu «Modifică ordonanțarea».

**«Închide»** (sau X-ul din bara de titlu a editorului) închide editorul fără să salveze nimic.
