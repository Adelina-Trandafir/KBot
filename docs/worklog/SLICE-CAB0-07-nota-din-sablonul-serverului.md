# SLICE-CAB0-07 - nota CAB se face in formularul pregatit de pe server

## Ce s-a schimbat si de ce

O nota facuta in formularul gol incorporat nu mai putea fi semnata a doua oara dupa inchidere. Pe bancul CAB0-05
operatorul a aratat ca formularul salvat intai de Adobe (cu randuri fictive) merge: semnatura 1, inchidere, redeschidere
de pe server, semnatura 2; si cu mai multe randuri (operator, 08.12.2026).

- `CabNoteFiles.Generate` (salvare, «Genereaza», «Trimite in CAB») ia formularul `CAB_V*.pdf` de pe server
  (`GET /api/mfp/templates/cab`) si scrie nota cu `CabNotePdf.FillDataOnly`.
- Fara formular de pe server: eroare, fara intoarcere la metoda veche.
- Metoda veche (`CabNotePdf.Build`) ramane doar pentru proba 1 a bancului.
- Formularul se pastreaza pe calculator dupa nume (`c:avacontcache`): un formular schimbat trebuie sa aiba alt nume.

## Fisiere

`KBot.App`: `KBotForm/Views/NoteCab/CabNoteFiles.vb`, `HarnessTests/CabNoteHarnessForm*.vb`. `KBot.Xfa` 1.5.1.0:
`CabNotePdf.vb`, `Config.vb`, `TemplateDownloader.vb`.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`): fara erori.

## Neverificat sau amanat

- Generarea din aplicatie (nu din banc) neincercata.
- Trimiterea in CAB a unei note facute asa: neincercata.
- Notele deja semnate cu metoda veche raman cum sunt.
- Salvarea automata dupa semnare: propusa, neaprobata.
