# Plan - banc de proba pentru nota de corectie CAB

Cerut de operator 08.12.2026. Felia: CAB0-05.

## Scop

De aflat de ce o nota facuta de K-BOT pierde, dupa semnare, functiile extinse din Adobe (a doua semnatura nu se mai poate
pune) si de ce o semnare nu a ajuns pe server.

## Unde

DevHarness > Adobe/PDF, doar Debug. `src/KBot.App/HarnessTests/`: `CabNoteHarnessTest.vb`, `CabNoteHarnessForm.vb` +
`.Designer.vb`. Fisierele se scot din build-ul non-Debug in `KBot.App.vbproj`.

## Fereastra

- Autentificare; orice alta baza decat `000_DEMO` este refuzata.
- Combo cu angajamentele (cod si nume).
- Arbore cu notele angajamentului ales: nota, apoi randurile cu valorile lor.
- Vizualizatorul si sesiunea de semnare folosite de aplicatie, plus jurnalul pe ecran.

## Cele trei probe, pe nota aleasa

1. **Fluxul de azi.** `CabNotePdf` ca acum. In jurnal: pachetele XFA si drepturile extinse dupa fiecare pas, fiecare
   scriere pe disc, «Save As», semnaturile, ce se incarca. Apoi redeschidere de pe server pentru semnatura 2.
2. **Protectia de la DDF.** Se porneste de la sablonul pregatit de operator, `cache/pdf_templates/CAB_V*.pdf` pe server
   (`GET /api/mfp/templates/cab`): salvat de Adobe cu doua randuri fictive, deci are deja `form` (cu suma lui) si
   `datasets`. Intr-o singura salvare adaugata: antetul si randurile din date se inlocuiesc cu ale notei, numarul de
   randuri din `form` se aduce la al notei, `f1135.xml` atasat (cu randurile fictive) se inlocuieste cu al notei.
3. **XML.** Buton «Genereaza XML»; operatorul il aduce de mana in formular («IMPORT XML») si alege in banc fisierul
   rezultat, pentru semnare, incarcare si redeschidere.

## Incarcari

Numai documente semnate, numai in tabela de proba `KBOT_BANC_PDF` (ruta `/api/forexe/banc/pdf/nc/<idnc>`, exista).
Nota reala nu se scrie. Pe server doar ruta sablonului CAB; fara SQL.

## Constatat inainte de cod

- Formularul MF gol (CAB si DDF) nu are `datasets` si nici `form`.
- `Surse/CAB+ERRRRRRR/NOTA CAB 23.pdf`, salvata de Adobe, are `form checksum=...` si `datasets`, cu sablonul neatins;
  `form` tine si randurile (doua).
