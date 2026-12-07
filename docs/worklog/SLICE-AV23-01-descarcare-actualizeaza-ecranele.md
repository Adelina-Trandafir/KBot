# SLICE-AV23-01 — orice descarcare din FOREXE actualizeaza ecranele deschise

Cererea operatorului (07.12.2026): «orice descarcare din forexe (prin orice flux) trebuie sa actualizeze toate machetele deschise
(cum ar fi sumarul)».

## Ce s-a schimbat si de ce

- Inainte, dupa o descarcare se reincarcau arborele si vederea de pe ecran. «Sumar angajamente» (in «Sumar» fara angajament selectat si in
  fereastra lui) ramanea cu cifrele K-BOT vechi; dupa extrase se reincarcau doar ecranele de extrase.
- Un singur loc (`KbotForm.DataRefresh.vb`): `DataChangeBus` (exista din 0126-05) spune ce a scris o cerere reusita, iar sfarsitul sarcinii
  din coada robotului spune cand se recitesc ecranele. La o descarcare a mai multor angajamente, deci, o singura data, la sfarsit.
- La sfarsitul sarcinii: arborele + vederea activa (numai daca descarcarea nu le-a reincarcat deja), paginile de receptii din E-Factura,
  fereastra «Extrase de cont», sumarul angajamentelor (cifrele K-BOT, pe loc, fara schimbarea versiunii alese).
- Neatinse intentionat: editoarele (DDF, ordonantare, asociere, nota CAB), ca sa nu se piarda ce a scris operatorul.
- Butonul «Descarca extrase» nu mai reincarca singur; o face locul central.

## Completare: asocierile receptiilor (07.12.2026)

Cererea operatorului: «cand se actualizeaza asocierile receptii sa se actualizeze si macheta sumar daca e deschisa».

- Editorul de legaturi deschis de mana si «refacerea receptiilor din istoric» salveaza in afara cozii robotului, deci locul central nu le
  vedea. Dupa salvare cheama acum `RefreshSumarViews` (`KbotForm.Receptii.vb`).
- Editorul: arborele si sumarul se reincarca si cand fereastra e inchisa fara OK, daca s-a salvat ceva din ea (corectie de valoare).
  Inainte nu se reincarca nimic in acel caz.

## Completare: reanalizarea rezervarilor si bugetul (07.12.2026)

Verificat in codul serverului ce schimba cifrele sumarului. DDF (salvare / stergere) si repararea legaturilor de rezervari: nu (doar
legaturi). «Reanalizeaza rezervarile» (rescrie `R_Valoare`), bugetul / rectificarea si adaugarea unei clasificatii: da.

- Dupa reanalizare: `RefreshSumarViews` (`KbotForm.Ddf.vb`).
- Dupa salvarea unui buget: `DataKinds.Buget` din `DataChangeBus` recitește sumarul, de oriunde ar veni.
- `clasificatii/adauga` are acum regula in `DataChangeBus.Classify` (Buget + Angajamente).

## Fisiere

- `src/KBot.App/KBotForm/Documents/KbotForm.Receptii.vb`
- `src/KBot.App/KBotForm/Documents/KbotForm.Ddf.vb`
- `src/KBot.Common/DataChangeBus.vb`

- `src/KBot.App/KBotForm/Robot/KbotForm.DataRefresh.vb` (nou) + intrarea din `KBot.App.vbproj`
- `src/KBot.App/KBotForm/Robot/KbotForm.RobotQueue.vb` — legare / dezlegare
- `src/KBot.App/KBotForm/Navigation/KbotForm.Tree.vb` — tine minte ce scrieri contine arborele afisat
- `src/KBot.App/KBotForm/Views/SumarAngajamenteView.vb` — `RefreshKbotAsync`, `ApplyKbot` (folosit si de sincronizarea unui rand)
- `src/KBot.App/KBotForm/Operations/KbotForm.Extrase.vb`
- `src/KBot.App/EFactura/Views/FacturiCumparare/IKeRobot.vb` — comentariu (cod gol = orice angajament)

## Rezultate

`dotnet build src\KBot.App\KBot.App.vbproj`: 0 erori, 0 avertismente. Fara teste (regula proiectului).

## Neverificat / amanat

- Nimic rulat, nevazut pe ecran.
- Graficul rezervarilor, daca e deschis in timpul unei descarcari, nu se redeseneaza (necitit, necuprins).
- Ajutorul: nescris (numarul 0000-NN nu a fost dat); subiectul e trecut la «Ajutor de actualizat».
