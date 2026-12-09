# SLICE-ADB0-06 - capcana ferestrelor Adobe doar pe lista de documente

## Ce s-a schimbat si de ce

Operator, 09.12.2026: capcana pentru ferestre (`AdobeSaveTrap`: «Salvare ca» preluat, alerte de script inchise, raspunsul
«Nu» la «salvati modificarile?») era pornita MEREU in `ReaderHostPreview`, pentru orice PDF. Acum e activa doar pe o LISTA
de documente, in care se mai adauga la nevoie: DDF, ORD, nota corectie CAB.

- `src/KBot.App/Adobe/AdobeTrapDocuments.vb` (nou): lista `Kinds` (valori `PdfDocKind`: `Ddf`, `Ord`, `Nc`) si
  `IsTrapped(sesiune)`. Un document e pe lista cand are sesiune de semnare si tipul ei e in `Kinds`. Pentru a adauga un
  document: o valoare in `Kinds`, nimic altceva.
- `ReaderHostPreview.vb`: scos `_host.SaveTrapEnabled = True` din constructor; `ShowDocument` aprinde capcana la
  documentele din lista (ambele motoare), iar pentru cele din afara listei o opreste: fereastra gazduita imediat (dupa
  `Detach`), ActiveX dupa incarcare (ca raspunsul la «salvati modificarile?» al documentului inlocuit sa fie inca dat).
  `EnsureAcroSurface` creeaza controlul cu capcana dupa lista.
- Decizia operatorului (intrebata): documentele din afara listei raman FARA capcana, complet. Pierd caseta K-BOT
  «Salveaza» (`UserChoosesSave`): factura PDF primita, rapoartele Vercon si Adechit. Proprietatea ramane in cod, fara efect
  cat timp capcana e oprita.
- OPME (cerere operator, 09.12.2026, inca nefacut): `PdfDocKind.Opme = 3` (`PendingPdfUploads.vb`) si intrare in `Kinds`,
  ca sa fie stiut. Fara efect pana ce OPME arata un PDF cu sesiune de semnare de acest tip. Ramane de scris: ruta de
  upload, `DocType`, `KindLabel` (acum arunca «Unknown PDF family» pentru el).
- Ajutor: 0000-248 (factura PDF primita, `contabil/efactura/index.md`).

## Fisiere

`src/KBot.App/Adobe/AdobeTrapDocuments.vb` (nou), `src/KBot.App/Views/Comune/Ddf/ReaderHostPreview.vb`,
`src/KBot.App/HelpContent/contabil/efactura/index.md`.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`): 0 erori, 0 avertismente.

## Neverificat sau amanat

- Neprobat in aplicatie: DDF/ORD/nota CAB trebuie sa semneze ca pana acum; factura primita, Vercon, Adechit: Adobe isi arata
  propria fereastra «Salvare ca».
- Un DDF/ORD/nota fara sesiune de semnare (nimic de semnat, fisier pe care K-BOT nu-l semneaza) nu mai are capcana.
- `DdfFisierPreview` nu folosea capcana si ramane neschimbat. Bancurile (`HarnessTests`) isi pastreaza capcana doar daca
  seteaza `Signing` cu un tip din lista (toate o fac).
