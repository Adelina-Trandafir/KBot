# SLICE-ADB0-01 - Adobe blocat cat timp se salveaza si pleaca documentul

## Ce s-a schimbat si de ce

Operator, 08.12.2026: intre «Salvare» in Adobe si raspunsul serverului trec cateva secunde; o a doua apasare schimba
fisierul dupa semnatura. De cand capcana «Salvare ca» prinde caseta, Adobe nu mai primeste mouse si tastatura.

- `KBot.Controls/Adobe/AdobeSaveLock.vb` (nou): dezactiveaza panoul care tine Adobe (`EnableWindow`), cel mult 30 s.
- `AdobeSaveTrap`: eveniment nou `Saving`, ridicat inainte de completarea numelui. Nu se ridica la salvarea de la
  inchidere si nici cand operatorul alege fisierul (vizualizatorul E-Factura).
- Ambele moduri de afisare (`AdobeReaderHost`, `AcroPdfViewer`) folosesc blocarea; Ctrl+S trimis de K-BOT trece prin ea.
- Deblocare: raspunsul serverului, oricare (`PdfSigningSession.Settled`); fisier fara nimic de trimis (3 s fara alta
  scriere); salvare anulata; schimbarea documentului; 30 s; imediat, cand documentul nu are sesiune de semnare.
- Documentul ramane vizibil; nu apare nimic nou pe ecran.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`, cu proiectele de care depinde): 0 erori, 0 avertismente.

## Neverificat sau amanat

- Neprobat in program, in niciunul din cele doua moduri de afisare: ca Adobe chiar nu mai primeste clic si Ctrl+S,
  ca fereastra de PIN a tokenului ramane folosibila si ca Ctrl+S trimis de K-BOT dupa semnatura inca ajunge.
- Daca PIN-ul se scrie dupa mai mult de 30 s, Adobe e deja deblocat.
