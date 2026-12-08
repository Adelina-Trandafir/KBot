# SLICE-CAB0-03 - «Salvează rândul» in «Operatiuni necorelate»

## Ce s-a schimbat si de ce

Cererea operatorului (08.12.2026): salvare si pentru un singur rand, nu doar «Salvează tot».

- «Salvează rândul» este activ cand randul ales este complet; il salveaza ca nota separata, cu numarul randului.
- Randul pleaca din tabel, fereastra ramane deschisa (se inchide dupa ultimul rand).
- Alte randuri cu acelasi numar de nota primesc urmatorul numar liber, dupa o intrebare Da/Nu.
- Acelasi numar pe angajamente diferite: nu se salveaza nimic (regula existenta).
- Dupa ce un rand pleaca din tabel (si la «Omite rândul»), bifele celorlalte raman afisate.
- Un PDF care nu se poate face dupa salvare este avertisment, nu oprire.
- Cat se salveaza, tabelul, casutele si «Ieșire» sunt inactive.

Serverul nu se schimba (`note-cab/lot` primeste si o singura nota).

## Fisiere

`KBot.App`: `KBotForm/Views/NoteCab/CabNoteForm.vb`, `CabNoteForm.Save.vb` (nou), `CabNoteForm.Designer.vb`, `KBot.App.vbproj`.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`, aplicatia era deschisa): fara erori.

## Neverificat

Nimic rulat sau vazut pe ecran. Tooltip-ul de la «Salvează tot» spune inca ca intreaba de incarcarea in CAB (ramas de la
0088-09, neatins).
