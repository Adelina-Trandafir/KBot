# SLICE-VC04-08 — Reconectare în VERCON și ADECHIT fără pierderea lucrului

## Rezultatul dorit

La expirarea sesiunii, aplicația afișează un dialog de reconectare care acoperă tot ecranul. Formularul și datele introduse rămân în pagina deschisă. După autentificarea cu același cont și verificarea accesului la aceeași unitate, dialogul se închide și operatorul continuă în formularul în care lucra. Se păstrează rândurile noi și modificate, valorile din câmpul activ, selecția și contextul documentului. Se păstrează și ferestrele de lucru din pagină.

Aria propusă cuprinde VERCON, inclusiv Inventar Excel, și ADECHIT pentru operatori. Păstrarea datelor acoperă expirarea sesiunii cât timp fila rămâne deschisă. Datele de lucru rămân în memoria filei. Reîncărcarea și închiderea filei, deconectarea voluntară și ADECHIT Părinți sunt în afara acestui flux.

## Ce refolosim

- `PYTHON/static/js/adechit/session.js` urmărește deja expirarea în ambele aplicații și în Inventar Excel. La expirare, temporizatorul declanșează ieșirea definitivă prin `PYTHON/static/js/utils/session-exit.js`. Separăm expirarea recuperabilă de deconectarea voluntară, deoarece ieșirea definitivă închide inclusiv dialogurile cu date nesalvate.
- `PYTHON/static/js/portal/portal.js` și `PYTHON/static/js/portal/certificat.js` conțin autentificarea existentă. Refactorizăm partea reutilizabilă pentru dialog și folosim aceleași rute, aceiași factori de autentificare și aceleași reguli de acces ale portalului. Formularul actual duce utilizatorul mai departe în portal. Dialogul trebuie să facă autentificarea fără a naviga din pagina de lucru.
- `PYTHON/static/js/vercon/lock.js` gestionează rezervarea gestiunii. `PYTHON/static/js/vercon/save.js` păstrează cheia unei salvări cu rezultat necunoscut și permite verificarea ei. Le folosim la reluarea editării și a salvării.

## Pașii propuși

1. **Deschidem un singur dialog la expirare.** Temporizatorul și răspunsurile de sesiune expirată din cererile de lucru, inclusiv salvările, descărcările și cererile de menținere a rezervării, intră în același flux. La expirare, dialogul acoperă și blochează interacțiunile cu pagina. Formularul, grilele și dialogurile deschise rămân montate. Oprim temporizatorul și cererile protejate de fundal până la reconectare. Actualizăm avertismentele de dinainte de expirare ca să descrie noul comportament.
2. **Reconectăm operatorul în aceeași filă.** Dialogul folosește autentificarea portalului și afișează erorile acolo, cu posibilitatea de a încerca din nou. Verificăm identitatea din sesiunea nouă și redeschidem exact unitatea din pagina de lucru numai dacă accesul este încă permis. Dacă autentificarea eșuează, contul diferă sau accesul la contextul inițial a fost retras, pagina rămâne blocată, cu datele păstrate în memorie.
3. **Restabilim accesul la formular.** După validarea contextului, cererile aplicației folosesc tokenul nou. Repornim temporizatorul și activitățile de fundal oprite, fără a reinițializa ecranul. În VERCON verificăm rezervarea pentru aceeași subunitate și gestiune și încercăm să o redobândim dacă a expirat. Dacă gestiunea este ocupată, operatorul vede mesajul și își păstrează datele, iar salvarea rămâne blocată până poate obține rezervarea. Preluarea de la altă filă rămâne supusă confirmării existente. După închiderea dialogului revenim la formularul și câmpul active, dacă mai sunt disponibile.
4. **Reluăm salvarea în siguranță.** Dacă serverul a refuzat salvarea din cauza sesiunii expirate, operatorul poate apăsa din nou **Salvează** după reconectare. Când răspunsul lipsește și rezultatul este necunoscut, folosim verificarea după cheia salvării acolo unde există. Celelalte scrieri cu rezultat incert cer verificarea rezultatului înainte de o nouă încercare. Reconectarea nu trimite automat din nou scrieri. Regulile de conflict și verificare a versiunii documentului se aplică și după reconectare.

## Criterii de acceptare

- La un NIR, un bon sau o listă în curs de editare, expirarea acoperă întreaga pagină. După reconectare apar același document, toate rândurile introduse, valoarea din celula activă și selecția anterioară.
- În ADECHIT, expirarea cu un formular deschis și completat parțial permite revenirea la același formular, în același context, cu datele completate.
- O parolă sau un cod greșit permite o nouă încercare fără pierderea datelor. Un alt cont și un cont care a pierdut accesul la unitate nu pot debloca formularul.
- Dacă rezervarea VERCON a expirat sau a fost luată între timp, datele rămân disponibile. Salvarea e posibilă după redobândirea rezervării și trecerea verificărilor de conflict existente.
- Expirarea detectată simultan de temporizator și de mai multe cereri produce un singur dialog. După reconectare există un singur temporizator activ. O salvare întreruptă nu creează un al doilea document.

Proba se face după implementare, la cererea Adelinei.
