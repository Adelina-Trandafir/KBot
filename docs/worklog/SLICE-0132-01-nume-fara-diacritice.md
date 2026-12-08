# SLICE-0132-01 - niciun fisier sau folder salvat de K-BOT nu are diacritice

## Ce s-a schimbat si de ce

Regula operatorului (08.12.2026): numele de fisiere si foldere salvate de K-BOT nu au diacritice; litera cu semn devine
litera simpla. Pornire: o ordonantare semnata, pusa in folderul unui partener cu «Ş», ramanea pagina gri in K-BOT,
desi acelasi fisier se deschidea in Adobe cu dublu-click.

- Functia comuna: `KBot.Domain/AsciiNames.vb` (`Fold` pentru un nume, `FilePath` pentru calea aleasa intr-o fereastra:
  schimba doar numele fisierului, folderul ales ramane; daca numele nou e ocupat, adauga «(2)»).
- Folderele pe partener DDF / ORD (`DdfAntet.NormalizeazaNume`) si zona de lucru (`TempPdfStore.PathFor`).
- Toate ferestrele «Salveaza» (numele propus si cel scris de operator), copiile temporare ale atasamentelor,
  E-Factura, rapoartele, descarcarile robotului, fisierele interne (rezultate, capturi, teme, jurnalul arborelui).
- Numele trimise pe server raman cum erau (ex. `PdfFisier` la extrase, care intra in amprenta fisierului).

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`, cu proiectele de care depinde): 0 erori, 0 avertismente.

## Neverificat sau amanat

- Probat de operator (08.12.2026): documentul semnat se vede din nou in K-BOT.
- Folderele vechi cu diacritice raman pe disc; copia semnata se descarca din nou de pe server in folderul nou.
- Un folder deja existent, ales de operator sau configurat in setari, nu se redenumeste.
- Bancurile de proba, `AVC.Migrator` si `KBot.DevHarness` nu au fost schimbate.
- Ajutorul nu descrie numele fisierelor: nimic de actualizat.
