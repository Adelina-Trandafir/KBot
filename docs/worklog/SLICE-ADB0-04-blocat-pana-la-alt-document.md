# SLICE-ADB0-04 - dupa «Salvare», Adobe ramane blocat pana se deschide alt document

## Ce s-a schimbat si de ce

Operator, 08.12.2026: dupa primul clic pe «Salvare» NIMIC nu mai ajunge la control. In jurnalul bancului blocarea tinea,
dar deblocarea la raspunsul serverului (0,1 s) lasa urmatorul clic sa salveze din nou si sa schimbe fisierul semnat.

- Nu mai deblocheaza: raspunsul serverului, «nimic de trimis», limita de 30 s, schimbarea sesiunii de semnare.
- Deblocheaza doar: inchiderea documentului sau deschiderea altuia; o salvare oprita de K-BOT (nu s-a scris nimic).
- Scoase: `PdfSigningSession.Settled` (cu asteptarea de 3 s), `HoldSaveLock`, cronometrul de 30 s.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`): 0 erori, 0 avertismente.

## Neverificat sau amanat

- Neprobat. Alegerea ACELUIASI document din arbore nu il redeschide (pagina nu reincarca aceeasi cale).
- K-BOT afla de «Salvare» cand Adobe deschide caseta de salvare; cat e deschisa caseta, Adobe se blocheaza singur.
