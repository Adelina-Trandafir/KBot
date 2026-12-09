# SLICE-AV02-10 — Machetele OP Cod Bare și OP Multiplu

Cele două view-uri se deschid în aceeași fereastră popup custom. NavList-ul din stânga conține **OP Cod Bare** și **OP Multiplu**. Selectarea unei opțiuni afișează view-ul ales și grupul lui de comenzi în dreapta ribbon-ului ferestrei principale. Comanda **Închide** este comună.

## OP Cod Bare

În stânga view-ului sunt detaliile ordinului selectat, cu datele de emitere, ale plătitorului și ale beneficiarului. În dreapta sunt lista ordinelor salvate și secțiunea de facturi. Ribbon-ul conține **Adaugă OP**, **Modifică OP**, **Salvează OP**, **Renunță** și **Rapoarte**.

![Schiță OP Cod Bare cu NavList în stânga, detaliile ordinului și lista ordinelor salvate](SLICE-AV02-10/op-cod-bare.png)

Formularele Access folosite ca referință sunt [OPuri](../../Surse/RawExport/Forms/OPuri.txt) și [OPuri_sub](../../Surse/RawExport/Forms/OPuri_sub.txt).

## OP Multiplu

View-ul păstrează arborele OPME-urilor salvate în stânga, iar în dreapta afișează antetul documentului și grila OP-urilor incluse. **Adaugă / Elimină OP-uri** este sub grilă, în stânga totalului. **Exportă în XML** este în dreapta antetului documentului. Ribbon-ul conține **Adaugă OPME**, **Modifică**, **Șterge**, **Salvează** și **Renunță**.

![Schiță OP Multiplu cu NavList în stânga, arborele OPME, exportul lângă antet și selecția OP-urilor sub grilă](SLICE-AV02-10/op-multiplu.png)

Schița urmărește formularele Access și comanda de export. [OPME](../../Surse/RawExport/Forms/OPME.txt) · [OPME_S](../../Surse/RawExport/Forms/OPME_S.txt) · [OPME_A](../../Surse/RawExport/Forms/OPME_A.txt) · [Export XML F1129](../../Surse/RawExport/Modules/ExportXML.bas.txt#L80)

Schițele folosesc date fictive.

## Deciziile operatorului pentru OP Cod Bare (09.12.2026)

Punct de plecare: formularul Access `OPuri` (+ `OPuri_sub`), «ca în Access». Diferențele față de Access, toate aprobate:

1. **OP fără operație contabilă este permis** (rar, dar există). `TZ_OPuri.IdOper` este deja NULL-abil prin `sql/AVACONT/IntroducereDate/Operatii/ME01_46_opuri_fara_operatie.sql` (nu se scrie alt script). Citirile leagă operația cu LEFT JOIN: un INNER JOIN prin `IdOper` ar ascunde un asemenea OP.
2. **Ștergerea** se face prin coloana de ștergere a grilei, nu prin buton pe rând. Rămân regulile Access: nu se șterge un OP din OPME, nici unul dinaintea ultimei închideri.
3. **Adaugă OP** alege facturile și plata în același ecran, ca în Access (fișele Facturi asociate / neasociate / an anterior). Răspunsul din 09.12.2026: alocările se pot salva și pe un OP fără plată contabilă; `TZ_PlatiFacturi.IdPlata` devine NULL-abil prin `sql/AVACONT/IntroducereDate/Operatii/AV02_14_plati_facturi_fara_plata.sql` (nerulat).
4. **Facturi an anterior:** la începutul lui 2027 se migrează tot ce a existat în 2026, deci anul anterior va fi în aceeași bază; fila se citește din baza curentă, fără fișier separat.
5. **Cod angajament și indicator** nu se modifică din acest ecran, doar din asocierea angajamentelor cu partenerii (KBotMain). Nu există salvarea în `ParteneriAng` din Access.
6. **Explicația** urmează regula K-BOT (ASCII, fără virgulă, 1..75), nu cea din Access.
7. **Rapoarte:** doar subunitatea și anul din bara de sus (Access aduna toate bazele anilor).
8. **Partea Cont8067 / ALG** din salvarea Access rămâne afară (regula 31.10.2026).
9. **PDF-ul cu cod de bare** vine într-un sub-slice următor; întâi ecranul (listă, detalii, salvare).

## Etape

| Etapa | Conținut |
|-------|----------|
| AV02-10 | Serverul de citire: lista OP-urilor subunității și anului, detaliile unui OP, facturile asociate |
| următoarele | fereastra cu NavList + OP Cod Bare (citire), apoi Adaugă / Modifică / Salvează / Renunță / ștergere, apoi Rapoarte, apoi PDF cu cod de bare |

## Răspunsurile operatorului la Adaugă / Modifică / Salvează (09.12.2026)

Cu recomandările din discuție, în afară de:
- **Suma pe factură se scrie pe fiecare rând din tabelul de facturi**, cu limita de sus = restul de plată al operației (valoarea ei minus ce au alocat ALTE ordine; ce a alocat acest ordin se poate refolosi). Totalul ordinului este totalul rândurilor; fără facturi, suma se scrie la ordin.
- **Blocaj suplimentar:** un OP aflat pe un OPME semnat și încărcat în FOREXE nu se modifică, și nici operația contabilă legată de el nu se modifică. Starea «semnat și încărcat în FOREXE» nu există încă în baza de date (se adaugă odată cu OPME). Până atunci blochează orice OPME (regula AV02-02), deci și cele semnate; același blocaj ține închis și editorul operației plății (`NoteC_editor`).
- **IBAN plătitor:** în K-BOT nu există nicăieri codul de trezorerie al unității (`SursaCont`) și nici generatorul de IBAN; plățile din «Facturi și plăți» nu salvează IBAN-ul plătitorului. Rămâne gol la un OP nou până la sub-slice-ul PDF, când se decide sursa lui.

## DE FĂCUT la pasul OPME (cerut de operator, 09.12.2026)
- **Blocajul unui OP după starea OPME-ului:** un OP aflat pe un OPME care NU a fost semnat și încărcat în FOREXE rămâne modificabil (OP-ul și operația lui contabilă). Se blochează doar când OPME-ul a fost semnat ȘI încărcat în FOREXE. Azi (înainte de OPME) blochează orice OPME: `NoteC_plati.motiv_blocare` și regulile din `NoteC_editor`, `NoteC_reguli`, `NoteC_opuri`. La OPME: coloana/starea «semnat și încărcat în FOREXE» pe `TZ_OPME` și o singură funcție de blocaj, citită de toate.
