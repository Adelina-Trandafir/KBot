# SLICE-0097-19 - robotul isi fixeaza tinta (unitate / an / subunitate) la punerea in coada

**Inchis 18.12.2026, dupa ce operatorul l-a rulat si l-a verificat.**

Cererea operatorului (18.12.2026): robotul sa stie de la inceput unde trimite datele si sa nu fie influentat de nicio schimbare
de pe ecran. Continua 0097-18 (mesajul unic al barii de titlu).

## Ce s-a gasit (citit in cod)

Operatiile din coada citeau sesiunea LIVE in momentul scrierii (`_session.DbName`, `.An`, `.CodProgram`, `.SourceFilter`), nu la
punerea in coada. Pe server, `POST /api/forexe/angajamente/upsert` ia baza din `db_name` din cerere, dar celelalte rute (ingest
in doua faze, receptii, rezervari, extrase, note CAB) merg pe baza tokenului, iar `switch-unit` muta chiar acest token. Deci o
operatie care ar fi rulat dupa schimbarea unitatii ar fi scris in unitatea noua, oricat «stia» robotul unde vrea.

## Ce s-a schimbat

- `SessionContext.WorkSnapshot()`: copie a sesiunii in clipa aceea (identitate, unitate, an, subunitate cu sursa si program). Token-ul
  NU e inghetat: copia il citeste din sesiunea live (o reconectare tacuta ramane valabila). Copia nu ridica `ContextChanged`.
  `IsOnSourceUnit()` spune daca unitatea copiei e inca unitatea sesiunii live.
- `WorkScope` (`KBot.Common/WorkScope.vb`): `AsyncLocal` cu copia operatiei care ruleaza; `Resolve(live)` da copia, sau sesiunea
  live in afara unei operatii din coada.
- `RobotQueue`: constructor cu al treilea parametru optional `capture`; la punerea in coada ia copia, iar la rulare o pune in
  `WorkScope`. Daca unitatea s-a schimbat intre timp, sarcina NU ruleaza (`RobotTaskDroppedException` + linie in consola).
  `KbotForm` da `Function() _session.WorkSnapshot()`.
- `ForexeController`: citeste `Sess` (= `WorkScope.Resolve(_session)`) peste tot, in afara de token / `IsAuthenticated`
  (`JobBuilder.BuildListaAngajamente`, `ForexeAnswerStore`, `ForexeRunDump`, cheia listei, verificarea raspunsului). La fel `ForexeController.Parallel.vb`.
- `KbotForm`: `WorkSession` in `KbotForm.Units.vb`; trimiterea listei de angajamente noi (`KbotForm.Download.vb`, `KbotForm.ForexeWatch.vb`) citeste `WorkSession.DbName`.
- Schimbarea unitatii refuzata si cat coada are sarcini in asteptare (`RobotHasWork`), cu mesaj propriu; la fel cererea din tray
  (`KbotForm.Director.vb`).
- Ajutor: sectiune noua in `HelpContent/contabil/forexe/coada.md` (eticheta 0097-19); sub-slice `0000-NN` de numerotat.

## Fisiere atinse

`src/KBot.Common/SessionContext.vb`, `WorkScope.vb` (nou); `src/KBot.App/Forexe/Robot/RobotQueue.vb`, `ForexeController.vb`,
`ForexeController.Parallel.vb`; `KBotForm/KbotForm.vb`, `KbotForm.Units.vb`, `Robot/KbotForm.Download.vb`,
`Robot/KbotForm.ForexeWatch.vb`, `Integrations/KbotForm.Director.vb`; `HelpContent/contabil/forexe/coada.md`.
Anulare: `_undo/0097-19/undo.ps1` (INAINTE de `_undo/0097-18/undo.ps1`: ambele ating `SessionContext.vb` si `KbotForm.Units.vb`).

## Teste

Fara teste scrise (regula operatorului). Build `KBot.App`: 0 erori, 0 avertismente. Rulat si verificat de operator (18.12.2026).

## Neverificat / lasat

- Nimic rulat, nimic vazut pe ecran: coada cu doua sarcini si schimbarea anului / subunitatii intre ele; mesajul de la schimbarea unitatii; sarcina oprita.
- Locurile care nu sunt robot si raman pe sesiunea live, intentionat: editorul DDF (`KbotForm.Ddf.vb:181, 274, 327`: programul si sursa din ecranul
  din clipa deschiderii editorului), `KbotForm.DdfDelete.vb:276`, `KbotForm.SumarAngajamente.vb:83`, `KbotForm.Machete.vb`.
- `KbotForm.Console.vb:162` (butonul «Sincronizeaza» din consola) nu trece prin coada: ramane pe sesiunea live (nemodificat; nu l-am inclus
  in lista schimbarilor, `WorkSession` ar fi tot sesiunea live acolo).
- Citirile si scrierile prin API din fluxurile robotului care folosesc doar tokenul (ingest, receptii, rezervari) nu primesc unitatea din
  copie: sunt protejate doar de garda de la pornirea sarcinii si de refuzul schimbarii unitatii cat coada are ceva. Ele nu pot fi
  directionate pe alta baza fara schimbari pe server.

## Corectura mesajelor (18.12.2026)

- Mesajul de la schimbarea unitatii cat coada are operatii: forma de politete «scoateti» (era «scoti»).
