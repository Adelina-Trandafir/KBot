# SLICE-VC04-08 — Reconectare în VERCON și ADECHIT fără pierderea lucrului

11.12.2026 — **Implementat local; nerulat, nevăzut în browser.** Plan: [SLICE-VC04-08](../plans/SLICE-VC04-08-reconectare-vercon-adechit.md). Doar JavaScript, CSS și ajutor; nicio rută Python nu s-a schimbat.

## Ce s-a schimbat și de ce

La expirarea sesiunii, pagina nu mai pleacă la portal (ceea ce închidea formularele și pierdea datele). Peste pagină apare **un singur** dialog modal, pe tot ecranul, în care operatorul se autentifică din nou. Formularul, grilele și dialogurile deschise rămân montate dedesubt.

- **Dialog comun** `utils/session-reconnect.js` (+ `css/session-reconnect.css`): parola, apoi codul de pe e-mail, pe aceleași rute ca portalul (`/api/portal/login`, `/verifica`, același `trust` din browser). E-mailul vine completat și blocat. `sessionLost()` dă tuturor apelanților aceeași promisiune, deci o expirare văzută de temporizator și de mai multe cereri deschide un singur dialog. Escape nu îl închide.
- **Ce se verifică înainte să se deblocheze pagina:** același cont (altfel sesiunea nouă se închide), aceeași unitate (se redeschide prin `/api/portal/unit`, care reface verificarea accesului), apoi verificarea paginii: VERCON și Inventar citesc contextul pentru aceeași subunitate și gestiune; ADECHIT citește anii subunității. Orice refuz închide sesiunea nouă și lasă pagina blocată, cu datele păstrate. Tokenul nou se scrie în `sessionStorage` abia după aceste verificări.
- **Temporizatorul** (`adechit/session.js`, folosit și de Inventar): cu opțiunea `recover` se oprește la expirare (fără sondare, fără ascultători, fără avertisment), iar la `app:session-resumed` pornește **o singură** rulare nouă. Fără `recover` rămâne ieșirea veche (demo local). Textele avertismentelor spun acum că la expirare se cere reautentificarea și datele rămân în pagină.
- **Cereri** (`vercon/api.js`, `vercon-inventar/api.js`, `adechit/app.js`): un 401 așteaptă dialogul. O citire (GET) se repetă o dată cu tokenul nou. O scriere NU se retrimite: apare «Sesiunea a fost reluată. Operațiunea nu a fost trimisă; repetați-o.» (`reason SESSION_RESUMED`). Descărcările (`vercon/documents.js`, `adechit fetchOutput`) se repetă o dată.
- **Salvare** (`vercon/save.js`): un 401 nu aplică nimic; după reconectare mesajul cere să apeși din nou **Salvează**. O salvare cu rezultat necunoscut își păstrează cheia, iar `reconcile()` repetă o dată citirea după reconectare. În Inventar, un 401 la «Trimite în VERCON» nu șterge starea «necunoscut» de dinainte.
- **Rezervarea gestiunii** (`vercon/lock.js`): bătăile de inimă se opresc cât timp dialogul e deschis. După reconectare se verifică rezervarea pentru aceeași subunitate și gestiune; dacă a expirat se redobândește (fără preluare). Dacă gestiunea e ocupată de altcineva, datele rămân, serverul refuză scrierile, iar pagina reîncearcă în liniște la fiecare treime de ttl și anunță când o redobândește. Preluarea de la altă filă rămâne cu confirmarea existentă.
- **Ajutor:** `help/vercon.json` și `help/adechit.json`, secțiunea «Timerul și expirarea sesiunii» (rândul «Timp expirat», pașii «Cum continuați lucrul», nota despre gestiune ocupată).

## Fișiere

Noi: `PYTHON/static/js/utils/session-reconnect.js`, `PYTHON/static/css/session-reconnect.css`.
Modificate: `js/adechit/session.js`, `js/adechit/app.js`, `js/vercon/api.js`, `js/vercon/app.js`, `js/vercon/lock.js`, `js/vercon/save.js`, `js/vercon/documents.js`, `js/vercon-inventar/api.js`, `js/vercon-inventar/app.js`, `js/vercon-inventar/actions.js`, `static/help/vercon.json`, `static/help/adechit.json`.

## Rezultate verificări

Verificat doar sintaxa (`node --check` pe module ES). Nimic rulat în browser, nicio probă cu sesiune expirată.

## Nerezolvat / amânat

- **Proba** se face la cererea Adelinei: NIR/bon în lucru la expirare; ADECHIT cu formular completat parțial; parolă/cod greșit; alt cont; cont fără acces la unitate; gestiune luată între timp; expirare simultană (temporizator + cereri); salvare întreruptă.
- **Certificatul digital** nu e oferit în dialog: paginile VERCON/ADECHIT nu au `portal-cert-origin` (certificatul se cere doar pe gazda dedicată din nginx). Se reconectează cu parola și codul.
- **Ieșirile din arie** rămân cum erau: reîncărcarea/închiderea filei, deconectarea voluntară, ADECHIT Părinți (`adechit/parents.js`), chatul (`chat/client.js`), ferestrele de print/PDF deschise separat (`report-excel.js`).
- Nu s-a verificat dacă fișierele de ajutor au capturi de ecran de reînnoit (dialogul nou nu are captură).
- `adechit/app.js` depășea deja ~1000 de linii înainte (1156 acum); împărțirea lui nu face parte din acest slice.
