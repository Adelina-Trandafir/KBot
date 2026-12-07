# SLICE-MB01-01 — Documente de semnat pe telefon

Implementare aprobată. Aplicația se află în `PYTHON/KbotMobil`. Parametrii noi ai slice-ului folosesc prefixul `v_`, la cererea Adelinei.

## Ecranul propus

Aplicație web instalabilă de pe serverul KBOT, cu pictogramă pe ecranul principal în Android și iPhone. La deschidere citește situația curentă și afișează numărul de documente care așteaptă semnătura contului. Pentru fiecare DDF afișează obiectul, codul și revizia, unitatea, data și ora creării și rolul autorului. Lista se ordonează după data reală a creării, cu cele mai recente documente primele. Dacă unele unități nu au putut fi citite, aplicația semnalează că lista este incompletă.

## Refolosire

- Lista DDF din `PYTHON/routes/forexe/ddf_flux.py` stabilește documentele de semnat după rolul contului în fiecare unitate. Refolosim aceeași logică pentru ecranul mobil. Pentru documentele vechi ale directorului folosim și lista din `PYTHON/routes/forexe/ddf_director.py`, cu eliminarea dublurilor după unitate și revizie, ca în `src/KBot.Tray/TrayChecker.vb`.
- Portalul KBOT are deja autentificarea web și sesiunile în `PYTHON/routes/portal/portal.py`, cu parola contului și confirmarea pe e-mail conform regulilor existente. Ecranul mobil folosește infrastructura portalului. Accesul la listă se verifică separat pe baza rolurilor din fluxul DDF. Intrarea în portalul KBOT complet este limitată în prezent la Contabil și Director.
- Pentru conectarea biometrică propunem o cheie de acces WebAuthn, activată după autentificarea cu contul KBOT. Telefonul confirmă conectarea cu amprentă, Face ID sau codul de deblocare, în funcție de dispozitiv. Serverul păstrează cheia publică asociată contului. Opțiunea cu parolă rămâne disponibilă.

## Datele documentului

În schema demonstrativă, `FX_DDF_REV.DataAdugare` este data și ora înregistrării reviziei, iar `DataRev` este data documentului. Ecranul mobil folosește data înregistrării când este disponibilă și documentul a fost creat în KBOT.

Lista serverului și schema reviziilor consultată nu conțin autorul creării. Propunem să înregistrăm, la prima salvare, contul și rolul lui în unitate. Documentele vechi fără o sursă certă afișează «Autor neînregistrat». Rolul din `DeSemnat` indică semnatarul următor. Dacă este necesară o modificare de schemă, scriptul SQL se livrează pentru execuție manuală.

## Notificări opționale

- Setarea «Primește notificări» este inițial oprită. Utilizatorul o activează pe fiecare telefon, iar telefonul cere permisiunea. Aplicația primește notificări Web Push și când este închisă. Pe iPhone, aplicația web se adaugă mai întâi pe ecranul principal și necesită iOS 16.4 sau o versiune ulterioară.
- Serverul verifică aproximativ o dată pe minut lista DDF a conturilor abonate și trimite Web Push pentru documentele ajunse la semnat între verificări, după prima salvare sau după semnarea etapei anterioare. Refolosește regulile DDF și drepturile pe unitate. În cazul unei erori de livrare, reîncearcă și refolosește același identificator cât timp setul de documente noi este același.
- Mesajul afișat pe telefon este «Ai documente de semnat în KBOT». La atingere se deschide lista, iar aplicația cere autentificarea dacă sesiunea a expirat. Dezactivarea oprește notificările pe telefonul respectiv. Deconectarea explicită desprinde acel telefon de cont.
