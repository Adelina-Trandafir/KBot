# SLICE-ADB0-05 - dupa semnare, K-BOT spune de ce Adobe ramane blocat

## Ce s-a schimbat si de ce

Operator, 08.12.2026: fluxul din ADB0-04 ramane. Jurnalul bancului a indus in eroare («K-BOT nu afla de salvare»);
linia sa explice blocarea, iar utilizatorul sa primeasca un mesaj.

- Linia din jurnal la blocare (`AdobeSaveLock.Engage`) spune ca blocarea e voita si cat tine.
- `SigningMessages.ShowOutcome(..., k_reopenFromTree)`: la `Uploaded` / `Queued`, mesajul spune ca documentul a fost
  semnat in aceasta sesiune si se redeschide din arbore. DDF (nu si fara arbore, la director), ORD, nota CAB.
- Nota CAB: un clic stanga pe nota tocmai semnata nu o redeschidea (`_reopenOnClick` in `NoteCabView`). La DDF si ORD
  clicul pe acelasi nod reincarca deja documentul (citit in cod).
- Bancul: pasul 3 rescris, o linie dupa `Uploaded`, acelasi mesaj ca aplicatia.
- Acelasi mesaj la ORICE clic pe documentul blocat, pana se inchide (operator): `ReaderHostPreview.SignedNotice.vb`
  prinde clicul pe suprafata (Windows trimite parintelui clicul facut pe un copil dezactivat);
  `PdfSigningSession.ReopenFromTree` spune care ferestre au arbore.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`): 0 erori, 0 avertismente.

## Neverificat sau amanat

- Neprobat. Redeschiderea din arbore (DDF, ORD, nota CAB) e doar citita in cod.
- «Salvare» fara semnatura noua blocheaza la fel, dar fara mesaj.
