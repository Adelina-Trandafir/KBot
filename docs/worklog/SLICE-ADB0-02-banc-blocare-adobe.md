# SLICE-ADB0-02 - banc de proba pentru Adobe blocat la «Salvare»

## Ce s-a schimbat si de ce

Operator, 08.12.2026: blocarea din ADB0-01 NU a blocat. Fereastra de proba pe ordonantare, dupa modelul de la nota CAB
(DevHarness > Adobe/PDF > «Adobe blocat la «Salvare» — ordonanțare»), doar pe 000_DEMO.

- `HarnessTests/AdobeLockHarnessForm` (+ `AdobeLockHarnessTest`): vizualizatorul si sesiunea de semnare reale; trimiterea
  merge in `KBOT_BANC_PDF` si sesiunea o asteapta. «Blocheaza acum» probeaza blocarea fara salvare. Jurnal:
  `Logs\banc_adobe_blocare.log`.
- `KBot.Controls/Adobe/AdobeLockProbe` (nou, doar pentru banc): ce fereastra ar primi clicul si tastele.
- Fiecare deblocare isi scrie motivul in jurnalul Adobe.
- Gaura inchisa: daca ceva debloca Adobe cat era deschisa caseta «Salvare ca», ramanea deblocat; acum se blocheaza la loc
  dupa salvare.
- `RecordingPdfApi.ForAwaitedUploads`: trimitere asteptata de sesiune.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`): 0 erori, 0 avertismente.

## Neverificat sau amanat

- Bancul nu a fost pornit.
- Cauza pentru care nu s-a blocat NU e stabilita; o spune jurnalul bancului.
