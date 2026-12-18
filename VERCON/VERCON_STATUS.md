# VERCON — status (registru separat, ca ADECHIT_STATUS)

## SLICE-VC27-03 — Contul conectat ascuns din antet — 18.12.2026

**IMPLEMENTAT LOCAL.** Adresa contului nu se mai afișează în antet; rămâne în meniul siglei V. Nevăzut în browser, nepublicat. [Worklog VC27-03](../docs/worklog/SLICE-VC27-03-context-ascuns-din-antet.md)

## SLICE-VC27-02 — Sigla V: efect clar la hover — 18.12.2026

**IMPLEMENTAT LOCAL.** Efectul de la trecerea mouse-ului peste sigla V nu se vedea (chenarul albastru comun dispărea pe fundalul albastru); acum sigla are, fără chenar, o umbră albastru deschis mai mare cu 2 px decât cea comună, și la tastatură. Nevăzut în browser, nepublicat. [Worklog VC27-02](../docs/worklog/SLICE-VC27-02-sigla-hover-inel-alb.md)

## SLICE-VC27-01 — Sigla V fără text lângă ea — 18.12.2026

**IMPLEMENTAT LOCAL.** În bara de sus a aplicațiilor VERCON se scoate textul «VERCON» de după iconiță; iconița rămâne singurul obiect de click. Nevăzut în browser, nepublicat. [Worklog VC27-01](../docs/worklog/SLICE-VC27-01-sigla-fara-text-vercon.md)

## SLICE-VC19-02 — Amortizare: mesajul pentru un activ din altă gestiune — 17.12.2026

**GATA, PUBLICAT.** În locul unei erori interne apare «Activul nu aparține gestiunii la data aleasă.». Probat doar cu date forțate, nu din aplicație. [Worklog VC19-02](../docs/worklog/SLICE-VC19-02-mesaj-amortizare-activ-strain.md)

## SLICE-VC09-19 — Modificarea unei facturi storno — 17.12.2026

**GATA, PUBLICAT.** Salvarea unei facturi storno modificate nu se mai oprește cu eroare. Probat pe `000_DEMO` (tranzacție anulată), nu din browser. [Worklog VC09-19](../docs/worklog/SLICE-VC09-19-modificarea-facturii-storno.md)

## SLICE-VC24-06 — Așezarea paginii Listă de alimente — 14.12.2026

**IMPLEMENTAT LOCAL.** Comentariile pe rândul etichetei, bonurile asociate aliniate jos cu tabelul cu depășiri, fără fâșie goală la mese. Proba vizuală și publicarea sunt în așteptare. [Worklog VC24-06](../docs/worklog/SLICE-VC24-06-asezare-lista-alimente.md).

## SLICE-VC08-28 — Orice funcție SQL în sursele rapoartelor — 16.12.2026

**IMPLEMENTAT LOCAL.** Interogările rapoartelor VERCON acceptă orice funcție SQL. Fișierul se copiază de mână pe server. [Worklog VC08-28](../docs/worklog/SLICE-VC08-28-substr-in-interogarile-rapoartelor.md).

## SLICE-VC08-27 — Căutare în arborii documentelor — 14.12.2026

**IMPLEMENTAT LOCAL.** Casetă de căutare deasupra arborilor din **NIR**, **Bon Consum**, **Bon Predare** și **Bon Transfer**, după furnizor / primitor și după numele produselor. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC08-27](../docs/worklog/SLICE-VC08-27-cautare-in-arborii-documentelor.md).

## SLICE-VC26-02 — Rapoarte cu peste 1000 de poziții bifate — 14.12.2026

**IMPLEMENTAT LOCAL.** Limita selecțiilor din rapoarte crește de la 1000 la 20000, cu mesaj clar la depășire. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC26-02](../docs/worklog/SLICE-VC26-02-selectii-mari-in-rapoarte.md).

## SLICE-VC06-45 — Selectorul de cont din Produse la OI și MF — 09.12.2026

**IMPLEMENTAT LOCAL.** Conturile OIF și MFF sunt excluse din selectorul „Categorie / cont” din Produse și respinse la crearea unui produs sau la schimbarea contului. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC06-45](../docs/worklog/SLICE-VC06-45-produse-fara-conturi-oif-mff.md).

## SLICE-VC08-26 — Conturile în antetul bonului de consum — 09.12.2026

**IMPLEMENTAT LOCAL.** Caseta de titlu a bonului de consum afișează conturile cu font mai mic, câte unul pe rând, în previzualizare și exporturi. Proba vizuală și publicarea sunt în așteptare. [Worklog VC08-26](../docs/worklog/SLICE-VC08-26-conturi-antet-bon-consum.md).

## SLICE-VC26-01 — Catalogul rapoartelor VERCON — 02.12.2026

**IMPLEMENTAT LOCAL.** Catalog comun în `VC_SFP` și `VC_SFP_OPTIUNI`, editor cu drag-and-drop și salvare în lot în pagina **KBOTADMIN → VERCON → Catalog rapoarte** și selecția listelor de alimente direct la rădăcină în **Rapoarte** online. Buildul și proba acestei revizii sunt în așteptare. [Worklog VC26-01](../docs/worklog/SLICE-VC26-01-catalog-rapoarte-vercon.md).

## SLICE-VC08-25 — Păstrarea derulării la selecția unui nod în VERCON — 02.12.2026

**IMPLEMENTAT LOCAL.** Arborii din **Lista de alimente** și **Stocuri** păstrează poziția verticală la selectarea unui nod, prin actualizare în același control. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC08-25](../docs/worklog/SLICE-VC08-25-pozitie-derulare-arbori-vercon.md).

## SLICE-VC24-05 — Casetă de semnătură în antetul Listei de alimente — 02.12.2026

**IMPLEMENTAT LOCAL.** Subunitatea apare în stânga, sub datele unității. În dreapta, chenarul **Sef de compartiment** lasă spațiu pentru semnătură. Proba vizuală și publicarea sunt în așteptare. [Worklog VC24-05](../docs/worklog/SLICE-VC24-05-antet-lista-alimente-semnatura.md).

## SLICE-VC16-07 — Verificarea numărului NIR la salvare — 02.12.2026

**IMPLEMENTAT LOCAL.** Fereastra **Schimbă număr NIR** verifică valoarea introdusă numai la salvare. **Propune Număr** completează câmpul la cerere. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC16-07](../docs/worklog/SLICE-VC16-07-validare-numar-nir-la-salvare.md).

## SLICE-VC16-06 — Renumerotarea NIR-ului asociat cu e-Factura — 02.12.2026

**IMPLEMENTAT LOCAL.** Comanda **Schimbă număr NIR** funcționează și pentru asocierile cu e-Factura pe rânduri. Salvarea actualizează versiunea NIR-ului și versiunea din asocierile sale valide în aceeași tranzacție. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC16-06](../docs/worklog/SLICE-VC16-06-renumerotare-nir-cu-asocieri-efactura.md).

## SLICE-VC16-05 — Schimbarea numărului NIR preluat din e-Factura — 02.12.2026

**IMPLEMENTAT LOCAL.** Comanda **Schimbă număr NIR** este disponibilă și pentru NIR-urile preluate direct din e-Factura. Legătura cu factura se păstrează la salvare. NIR-urile asociate pe poziții rămân blocate pentru renumerotare. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC16-05](../docs/worklog/SLICE-VC16-05-schimba-numar-nir-efactura.md).

## SLICE-VC04-07 — Expirarea sesiunii VERCON cu formular deschis — 26.11.2026

**IMPLEMENTAT LOCAL.** Cererea periodică verifică dacă sesiunea este valabilă și prelungește doar rezervarea gestiunii. Sesiunea poate expira după intervalul configurat de inactivitate chiar cu formularul deschis. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC04-07](../docs/worklog/SLICE-VC04-07-expirarea-sesiunii-vercon.md).

## SLICE-VC25-03 — Poziția câmpurilor facturii la Adăugare NIR — 26.11.2026

**IMPLEMENTAT LOCAL.** Coloana **Număr factură / Data facturii** apare înaintea coloanei **Număr NIR / Data NIR** în formularul de adăugare. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC25-03](../docs/worklog/SLICE-VC25-03-adaugare-nir-pozitie-factura.md).

## SLICE-VC25-02 — Data și numărul la Adăugare NIR — 26.11.2026

**IMPLEMENTAT LOCAL.** Schimbarea datei facturii actualizează Data NIR. Schimbarea Datei NIR păstrează data facturii și cere o dată egală cu sau ulterioară. După schimbarea datei se propune automat un întreg liber, un subnumăr liber dacă intervalul impune asta sau ultimul întreg plus unu la capătul seriei. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC25-02](../docs/worklog/SLICE-VC25-02-adaugare-nir-data-numar.md).

## SLICE-VC24-04 — Schimbarea bonurilor atașate listei de alimente — 25.11.2026

**IMPLEMENTAT LOCAL.** Meniul listei salvate deschide selectorul de bonuri cu selecție multiplă. Data unui bon nou atașat trebuie să fie cel mult data listei, iar bonurile atașate altor liste sunt excluse. Salvarea fără bonuri cere confirmare prin avertisment. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC24-04](../docs/worklog/SLICE-VC24-04-schimba-bonurile-listei.md).

## SLICE-VC25-01 — Macheta notei de comandă — 24.11.2026

**IMPLEMENTAT LOCAL.** Nota de comandă folosește formularul din fotografie în orientare peisaj și este disponibilă și pentru obiecte de inventar și mijloace fixe. Ultimul rând afișează totalul valoric al comenzii pentru fiecare furnizor. Macheta anterioară este păstrată inactivă. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC25-01](../docs/worklog/SLICE-VC25-01-nota-de-comanda.md).

## SLICE-VC24-03 — Contorul după schimbarea ultimului număr — 24.11.2026

**IMPLEMENTAT LOCAL.** La renumerotarea celui mai mare număr dintr-o serie de bonuri sau liste, contorul preia maximul activ rămas. De exemplu, după schimbarea ultimei liste din 10 în 9, următorul număr automat este 10. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC24-03](../docs/worklog/SLICE-VC24-03-contor-dupa-renumerotare.md).

## SLICE-VC24-02 — Afișarea numărului propus la Liste Alimente — 24.11.2026

**IMPLEMENTAT LOCAL.** În lista nouă, **Număr listă** afișează următorul număr orientativ din seria gestiunii și a exercițiului. Cu câmpul gol, serverul atribuie numărul final la salvare. Proba în aplicație și publicarea sunt în așteptare. [Worklog VC24-02](../docs/worklog/SLICE-VC24-02-afisare-numar-propus-lista-alimente.md).

## SLICE-VC20-03 — Numerotare și selecție produse la Bonuri Retur — 24.11.2026

**IMPLEMENTAT LOCAL.** La un retur nou, **Număr BX** se completează la alegerea bonului de origine și se recalculează la schimbarea datei, în ordinea cronologică a seriei. Produsele se pot selecta direct din listă, iar cursorul trece la **Cantitate**. Teste nerulate și nepublicat. [Worklog VC20-03](../docs/worklog/SLICE-VC20-03-numerotare-si-selectie-produse-retur.md).

## SLICE-VC24-01 — Număr listă de alimente și retur din BC asociat — 20.11.2026

**IMPLEMENTAT LOCAL.** În arborele listelor salvate, **Modifică număr** verifică unicitatea și ordinea datelor în exercițiul deschis. Selectorul de retur include și BC-urile asociate listelor. Salvarea BX actualizează consumul net al listei și soldurile de depășiri și economii de la lista afectată încolo. Nereprodus în aplicație și nepublicat. [Worklog VC24-01](../docs/worklog/SLICE-VC24-01-numar-lista-alimente-si-retur.md).

## SLICE-VC23-01 — Mesajul despre numărul NIR/FCS se actualizează la schimbarea datei sau a numărului — 19.11.2026

**IMPLEMENTAT LOCAL.** Mesajul roșu din bara de stare a machetei NIR/FCS («Numărul trebuie să fie mai mare decât …») dispare acum la prima verificare reușită a numărului: după schimbarea datei (NIR sau factură) ori după corectarea numărului. Alte erori din bara de stare nu sunt atinse. Serverul neschimbat. Verificat doar sintaxa JS; nevăzut pe ecran, nepublicat. [Worklog VC23-01](../docs/worklog/SLICE-VC23-01-mesaj-numar-nir-se-actualizeaza.md).

## SLICE-VC22-01 — Golire gestiune OI/MF: bonuri PTC + consumuri + NIR (KBotAdmin › Comenzi) — 18.11.2026

**IMPLEMENTAT LOCAL.** O comandă nouă sub VERCON, «Golire gestiune OI/MF»: se scriu anii în casetă, «Rulează» face analiza (doar citire: numără pe tabelă, spune ce oprește), iar dacă totul e în regulă butonul devine «Rulează ștergerea» (confirmare, o tranzacție, Jurnal). Șterge pentru o gestiune OI/MF, în toți anii sau în anii aleși: BP/BT/BS cu registrul OI, toate consumurile (BC, BR) și NIR-urile cu legăturile lor (inclusiv E-Factura); contoarele goale revin la 0. Verificat doar `py_compile` și build KBotAdmin; **nerulat pe nicio bază**, nepublicat. [Worklog VC22-01](../docs/worklog/SLICE-VC22-01-golire-gestiune-oi-mf.md).

## SLICE-VC21-01 — Clase comune de butoane OK1 / Cancel / OK2 — 18.11.2026

**IMPLEMENTAT LOCAL.** Componentul `static/js/components/dialog-button/` (CSS + JS): trei roluri cu etichetă configurabilă — OK1 (acțiunea principală, fundal plin), Cancel (renunțare / închidere, neutru), OK2 (acțiune suplimentară, contur accent); rând `.k-dialog-buttons` cu Cancel în stânga și OK1 în dreapta; teme light/dark. Montat în fereastra «Produs din eFactura» («Renunță» = Cancel, «Salvează» = OK1) și în toate mesajele din `confirm-box.js` (confirmare, motiv, număr, notificare, alegere; cele pornite de grile): «Nu» = Cancel, «Da» = OK1, acțiunea suplimentară din notificare = OK2; avertizările păstrează butonul principal roșu. `confirm-box.js` / `confirm-box.css` încă neînregistrate pentru publicare. Verificat doar sintaxa JS; nevăzut pe ecran, nepublicat. [Worklog VC21-01](../docs/worklog/SLICE-VC21-01-butoane-ok1-ok2-cancel.md).

## SLICE-VC20-02 — Bon de retur: «+» în arbore și editare pe loc ca la BC / FCS — 18.11.2026

**IMPLEMENTAT LOCAL.** La Bonuri de retur: «+» în antetul arborelui; returul se editează în pagină (nu popup), cu «Bonul returnat» combo cu tastare (doar bonurile cu produse de returnat, fără cele de pe liste de alimente), tabel clasic cu rând gol ca la FCS, fără «+ Adaugă rând» și «Previzualizează»; în arbore, grupările și «Modifică număr» ca la BC. Verificat doar sintaxa; nevăzut pe ecran, nepublicat. [Worklog VC20-02](../docs/worklog/SLICE-VC20-02-br-plus-in-antetul-arborelui.md).

## SLICE-VC20-01 — Adăugarea furnizorilor (ANAF) în macheta Furnizori și furnizorul nou din e-Factura — 18.11.2026

**IMPLEMENTAT LOCAL.** În Configurări → Furnizori (Parteneri), «+» lângă titlul formularului: formularul se golește, lista se dezactivează, Cod partener primește următorul cod liber, iar la pierderea focusului din Cod fiscal se verifică duplicatul (toate unitățile clientului) și datele se iau din ANAF; «Renunță» / «Salvează» apar numai după «+». Nu se ating codurile de angajament și soldurile. Contabilul poate trimite la Vercon și o factură de la un furnizor nou; la «NIR din e-Factura…» furnizorul apare ca «(nou)» și se adaugă (ANAF) la salvarea NIR-ului. Prima variantă (pagină separată) a fost retrasă. Verificat doar sintaxa; nerulat în aplicație, nepublicat. [Worklog VC20-01](../docs/worklog/SLICE-VC20-01-adauga-furnizor-anaf.md).

## SLICE-VC16-04 — Schimbă număr NIR din lista documentelor — 17.11.2026

Popup-ul include **Propune Număr**, lângă câmp: cere propunerea pentru data NIR-ului din `receipt_number.py`, prin ruta existentă, și doar completează câmpul. Versiunea curentă a fost confirmată de Adelina prin `$ssh` la 17.11.2026, pentru înregistrare.

**CONFIRMAT DE ADELINA PRIN `$ssh`.** Validarea și atribuirea numerelor NIR/FCS sunt centralizate în `receipt_number.py`, folosit de formular, ciornă, repartizare, salvare, inventar și schimbarea numărului. Vecinii se aleg după cele mai apropiate date: cazul 79 / 17.09 / 81 permite 80. Numărul rămâne editabil; popup-ul nu mai afișează textele despre citirea condițiilor și redeschidere. Algoritmul separat `nir_number.py` și validările paralele au fost eliminate. Agentul nu a rulat teste și nu a publicat. Ștergerea fișierului vechi de pe server rămâne separată de registrul de deployment, care acceptă numai fișiere existente. [Worklog VC16-04](../docs/worklog/SLICE-VC16-04-schimba-numar-nir.md).

## SLICE-VC16-03 — «Modifică furnizor» la NIR, în orice perioadă — 13.11.2026

**IMPLEMENTAT LOCAL.** Meniul ⋮ al unui NIR oferă «Modifică furnizor»: se schimbă numai furnizorul (și al FCS-urilor recepției și al facturii comune, dacă nu o folosesc alte recepții), inclusiv într-un exercițiu închis. Refuzat la NIR anulat, NIR asociat cu eFactură și factură comună partajată. Verificat doar sintaxa; nerulat în aplicație, nepublicat. [Worklog VC16-03](../docs/worklog/SLICE-VC16-03-nir-modifica-furnizor-orice-perioada.md).

## SLICE-VC19-01 — Raport Amortizare: fără «Stare», valori și pentru bunurile nepredate — 13.11.2026

**IMPLEMENTAT LOCAL.** Raportul nu mai are coloana «Stare»; valoarea lunară apare mereu; pentru un bun nepredat luni folosite = DF, cumulat = DF × lunar, valoare rămasă = valoare − cumulat. Presupunere: cumulat nepredat = DF × lunar. Raportul grupează pe clasificare cu totaluri în subsol; raport nou «Centralizator amortizări» (o linie pe clasificare); bunurile intrate după data raportului nu mai sunt incluse (notă în raport). Verificat doar prin citire; nerulat, teste nerulate (`test_vc08_depreciation.py` trebuie actualizat), nepublicat. [Worklog VC19-01](../docs/worklog/SLICE-VC19-01-amortizare-nepredat-fara-stare.md).

## SLICE-VC18-01 — Gestionari: salvare la schimbarea rândului, fără mesaj — 13.11.2026

**IMPLEMENTAT LOCAL.** În Configurări → Clienți / Gestionari rândul se salvează doar când treci pe alt rând (sau din ⋮ → Salvează rândul), fără «Se salvează…» / «Salvat.». Verificat doar sintaxa; nerulat în aplicație, nepublicat. [Worklog VC18-01](../docs/worklog/SLICE-VC18-01-gestionari-salvare-la-schimbarea-randului.md).

## SLICE-VC17-01 — Raport bancă (ADECHIT): data extrasului — 13.11.2026

**IMPLEMENTAT LOCAL.** În Raport bancă, coloana «Data» (și intervalul, ordinea, subtotalul zilnic) arată data extrasului la care e asociată plata, nu data plății; fără asociere rămâne data plății. Verificat doar sintaxa; SQL nerulat, nepublicat. [Worklog VC17-01](../docs/worklog/SLICE-VC17-01-raport-banca-data-extras.md).

## SLICE-VC16-02 — «Modifică număr» la BC, BP, BT, BS — 12.11.2026

**IMPLEMENTAT LOCAL.** Meniul ⋮ al bonurilor din luna în curs oferă «Modifică număr»: se schimbă numai numărul, cu verificare pe server (ordine cronologică, număr liber, pe cont la BC când gestiunea numerotează pe cont). Verificat doar sintaxa; nerulat în aplicație, nepublicat. [Worklog VC16-02](../docs/worklog/SLICE-VC16-02-modifica-numar-bonuri.md).

## SLICE-VC16-01 — Reparat «twins.warn is not a function» — 12.11.2026

**IMPLEMENTAT LOCAL.** Salvarea NIR / FCS nu mai dă eroarea: `invoiceTwins` returnează acum obiectul `{ warn }`, cum așteaptă `docs.js`. Corectiv la VC14-05. Verificat doar sintaxa; nerulat în aplicație, nepublicat. [Worklog VC16-01](../docs/worklog/SLICE-VC16-01-twins-warn-nu-este-functie.md).

## SLICE-VC14-05 — Număr de factură dublu și asocierea cu facturi storno — 12.11.2026

**IMPLEMENTAT LOCAL.** La salvarea unui NIR / FCS și la asocierea cu eFactura, un număr de factură care există deja la același furnizor dă o avertizare prin sistemul de mesaje (nu blochează). eFacturile se pot asocia și cu facturi storno (FCS), atât note de credit cât și facturi normale cu cantitate negativă; nota de credit se trimite acum din K-BOT. Verificat doar sintaxa; nerulat, nepublicat. [Worklog VC14-05](../docs/worklog/SLICE-VC14-05-numar-factura-dublu-si-asociere-storno.md).

## SLICE-VC14-04 — Anularea arhivează și șterge documentul — 12.11.2026

**IMPLEMENTAT LOCAL.** NIR, FCS, BC, BR, BP, BT, BS, BU și listele de alimente anulate sunt copiate într-o arhivă (`VC_ArhivaAnulate`) și șterse din tabele: nu mai apar în arbori, iar numărul lor se eliberează. Comandă KBotAdmin pentru cele deja anulate. DDL `sql/VC14_04_ARHIVA_ANULATE.sql` de aplicat de mână înainte. Verificat doar sintaxa; nerulat, nepublicat. [Worklog VC14-04](../docs/worklog/SLICE-VC14-04-anulare-arhiveaza-si-sterge.md).

## SLICE-VC15-01 — Reparat «changeEfactura is not defined» — 10.11.2026

**IMPLEMENTAT LOCAL.** Meniul NIR (Asociază eFactura…, înlocuire, eliminare) nu mai dă eroarea: `docs.js` construiește acum `changeEfactura`. Verificat doar sintaxa; nerulat în aplicație, nepublicat. [Worklog VC15-01](../docs/worklog/SLICE-VC15-01-changeefactura-nedefinit.md).

## SLICE-VC14-03 — Macheta și meniul BU — 11.11.2026

**IMPLEMENTAT LOCAL.** Intrarea BU apare în Fluxuri la cel puțin două subunități active. Macheta este pagina Bon Transfer, cu în plus unitatea (și gestiunea) de destinație și primitorul opțional. Verificat doar sintaxa; nerulat în aplicație, nepublicat. [Worklog VC14-03](../docs/worklog/SLICE-VC14-03-macheta-si-meniu-bu.md).

## SLICE-VC14-02 — Documente și evidență BU — 09.11.2026

**IMPLEMENTAT LOCAL.** BU înregistrează ieșirea în sursă și creează în destinație NIR-ul, plus BP și BC când este ales un primitor. Evidența urmărește transferul în rapoartele OI/MF. DDL pregătit pentru aplicare manuală. [Worklog VC14-02](../docs/worklog/SLICE-VC14-02-documente-si-evidenta-bu.md).

## SLICE-VC14-01 — Retragerea fluxului anterior — 09.11.2026

**IMPLEMENTAT LOCAL.** Intrările și rapoartele de magazie au fost restabilite. BP și BT obișnuite lucrează în gestiunea curentă. [Worklog VC14-01](../docs/worklog/SLICE-VC14-01-retragere-flux-intre-subunitati.md).

## SLICE-VC13-01 — Validare comună pentru stocul de magazie — 09.11.2026

**IMPLEMENTAT LOCAL.** Validările cronologice de magazie, inclusiv simularea NIR, folosesc același validator, cu soldul de la sfârșitul lunii anterioare lunii în lucru. Proba și publicarea sunt în așteptare. [Worklog VC13-01](../docs/worklog/SLICE-VC13-01-validare-comuna-stoc-magazie.md).

## SLICE-VC06-42 — Înlocuirea și eliminarea asocierilor NIR–eFactura — 09.11.2026

**CONFIRMAT DE ADELINA PRIN `$cm`.** Meniul NIR grupează comenzile eFactura. Pentru un NIR asociat, înlocuirea se salvează într-o singură tranzacție, iar eliminarea redeschide cantitățile eliberate. Facturile cu toate legăturile expirate reintră în lista de preluare. [Worklog VC06-42](../docs/worklog/SLICE-VC06-42-inlocuire-eliminare-asociere-nir-efactura.md).

## SLICE-VC06-41 — Filtrul de afișare în NIR din eFactura — 09.11.2026

**CONFIRMAT DE ADELINA PRIN `$cm`.** Butonul „Afișare: Active” deschide opțiunile Active, Inactive și Toate și când grila nu are o celulă în editare. [Worklog VC06-41](../docs/worklog/SLICE-VC06-41-filtru-nir-din-efactura.md).

## SLICE-VC09-18 — Mișcările produsului din rapoartele OI și MF — 09.11.2026

**IMPLEMENTAT LOCAL.** Clickul pe produs în raport deschide mișcările variantei la OI/MF și fișa de magazie la Materiale/Alimente. Fără probe sau teste executate. [Worklog VC09-18](../docs/worklog/SLICE-VC09-18-miscari-produs-din-rapoarte-oi-mf.md).

## SLICE-VC04-06 — Mesaj pentru sesiunea de lucru a gestiunii — 09.11.2026

**IMPLEMENTAT LOCAL.** Mesajul afișat la refuzul operațiunii distinge accesul exclusiv activ al altui utilizator de o sesiune de lucru expirată sau invalidă. [Worklog VC04-06](../docs/worklog/SLICE-VC04-06-mesaj-sesiune-gestiune.md).

## SLICE-VC08-23 — Bifarea arborelui din Rapoarte Online — 07.11.2026

**VERIFICAT DE ADELINA LA 07.11.2026.** Prima bifare cu „Selectează TOATE” încarcă arborele printr-o singură cerere. La bifarea unei ramuri OI/MF, calculele de selecție se restrâng la ramura vizată. Animația existentă din Rapoarte acoperă arborele în timpul încărcării. Adelina a confirmat explicit înregistrarea celor 12 fișiere proprii, inclusiv documentația. [Worklog VC08-23](../docs/worklog/SLICE-VC08-23-rapoarte-bifare-arbore.md).

## SLICE-VC08-22 — Căutare în casete: pauză editabilă, minimum 2 caractere — 06.11.2026

**ÎNREGISTRAT PENTRU SERVER, DUPĂ VERIFICAREA ADELINEI (06.11.2026).** Casetele VERCON care caută la tastare (liste de alegere, copaci, nomenclatoare, Furnizori, CPV, selecția rapoartelor) pornesc căutarea după cel puțin 2 caractere, fără spații, și după o pauză de 0,3 s, editabilă din «Setări căutare» (meniul sigla V). Grilele DGV nu sunt atinse; opțiunea nouă `minSearchIgnoreSpaces` păstrează comportamentul ADECHIT. [Worklog VC08-22](../docs/worklog/SLICE-VC08-22-cautare-casete-debounce-minim-2.md). Agentul a verificat doar sintaxa JS și logica setării, în Node; proba în browser a făcut-o Adelina. Cele 20 de fișiere de server (JS și `vercon.json`) sunt înregistrate prin `tools/Register-DeploymentTask.ps1`; documentația nu se înregistrează. Fără teste, SQL, publicare sau Git de către agent.

## SLICE-VC12-09 — Antet standard și context comun cu VERCON — 06.11.2026

**VERIFICAT DE ADELINA ȘI ÎNREGISTRAT PENTRU SERVER (06.11.2026).** Inventarul păstrează numai bara Excel/butoane și folosește antetul standard VERCON, cu selectoarele și meniurile comune. Unitatea este cea deschisă în portal, iar gestiunea/subgestiunea se păstrează la navigarea între pagini și reîncărcare, cu rezolvare pe server. Selectorul suplimentar de cont apare numai pentru mai multe conturi OIM active; contul unic este implicit și ascuns. Fără cont OIM activ sau cu subgestiune de alt tip nu se citește inventarul. [Worklog VC12-09](../docs/worklog/SLICE-VC12-09-inventar-antet-context-vercon.md). Fără teste, verificări de execuție, browser, build, SQL, publicare sau Git executate de agent. Cele 13 fișiere proprii, inclusiv documentația, sunt înregistrate după confirmarea explicită «inregistreaza fisierele. am verificat».

## SLICE-VC08-21 — Filtre DGV: bife, căutare în text și debounce — 06.11.2026

**VERIFICAT DE ADELINA, ÎNREGISTRAT PENTRU SERVER (06.11.2026).** În grilele VERCON și VERCON Inventar, tastarea debifează toate valorile, iar golirea căutării le bifează pe toate. Lista caută «conține» de la 3 caractere, după 300 ms de pauză; cu 1–2 caractere se afișează lista fără restrângere, debifată. Activare prin opțiune în constructorii VERCON, cu păstrarea comportamentului celorlalte aplicații. [Worklog VC08-21](../docs/worklog/SLICE-VC08-21-dgv-cautare-bife-si-debounce.md). Adelina a confirmat explicit «inregistreaza fisierele. am verificat»; toate cele șase fișiere proprii, inclusiv documentația, sunt înregistrate. Fără teste, verificări de execuție, browser, SQL, publicare sau Git executate de agent.

## SLICE-VC12-08 — Grile compacte, footere și separator redimensionabil — 06.11.2026

**VERIFICAT DE ADELINA ȘI ÎNREGISTRAT PENTRU SERVER (06.11.2026).** Coloanele NrCrt/Ordinea sunt reduse cu 20%, Cant cu 50%, PU cu 30%, iar denumirile primesc spațiul rămas. Numărul rândurilor afișate este în footer sub Denumire și se actualizează la filtrare. Grila de asocieri poate fi redimensionată pe verticală prin separatorul dintre cele două zone, cu mouse-ul/pointerul sau tastatura. [Worklog VC12-08](../docs/worklog/SLICE-VC12-08-inventar-grile-latimi-splitter.md). Fără teste, verificări de execuție, browser, SQL, publicare sau Git executate de agent. Cele opt fișiere proprii, inclusiv documentația, sunt înregistrate după confirmarea explicită «inregistreaza fisierele. am verificat».

## SLICE-VC12-07 — Detalii pentru rândurile Excel omise — 06.11.2026

**ÎNREGISTRAT PENTRU SERVER DUPĂ CONFIRMAREA ADELINEI (06.11.2026).** Mesajul erorilor de citire arată acum, pentru fiecare rând sărit, denumirea, UM și prețul citite din Excel, alături de rând, NrCrt și motiv. Valorile nule/absente/goale se afișează ca «lipsă», fără conversie numerică; zero este păstrat. Citirea celorlalte poziții continuă. [Worklog VC12-07](../docs/worklog/SLICE-VC12-07-inventar-detalii-randuri-omise.md). Fără teste, verificări de execuție, browser, SQL, publicare sau Git executate de agent. Toate fișierele proprii din worklog, inclusiv documentația, sunt înregistrate după confirmarea explicită «inregistreaza fisierele. am verificat» și cererea de completare a înregistrărilor lipsă ale inventarului.

## SLICE-VC12-06 — Erori de citire pe rând, fără oprirea datelor valide — 06.11.2026

**ÎNREGISTRAT PENTRU SERVER DUPĂ CONFIRMAREA ADELINEI (06.11.2026).** La cererea Adelinei, rândurile Excel cu date lipsă/invalide sunt sărite, iar restul se încarcă normal. Diagnosticele sunt întoarse separat și afișate agregat, cu nivel eroare/roșu, prin sistemul comun de mesaje, după popularea grilelor. Detaliile de eroare nu mai sunt scrise în pagină. Dacă toate pozițiile OI sunt invalide, grilele rămân goale și trimiterea este indisponibilă. [Worklog VC12-06](../docs/worklog/SLICE-VC12-06-inventar-citire-erori-pe-rand.md). Fără teste, verificări de execuție, browser, SQL, publicare sau Git executate de agent. Toate fișierele proprii din worklog, inclusiv documentația, sunt înregistrate după confirmarea explicită «inregistreaza fisierele. am verificat» și cererea de completare a înregistrărilor lipsă ale inventarului.

## SLICE-VC12-05 — Dropdown-uri în miniaplicația de inventar — 06.11.2026

**ÎNREGISTRAT PENTRU SERVER DUPĂ CONFIRMAREA ADELINEI (06.11.2026).** Pentru eroarea `Cannot read properties of undefined (reading 'getNext')` raportată de Adelina, pagina de inventar încarcă acum `z-max.js` înaintea modulului aplicației. Astfel este definit `window.ZIndexManager`, dependența controlului custom Combobox la deschiderea listei. Fără modificări ale controalelor comune sau API-urilor. [Worklog VC12-05](../docs/worklog/SLICE-VC12-05-inventar-combobox-zindex.md). Se republică doar HTML-ul și se reîncarcă pagina. Fără teste, browser, SQL, publicare sau Git executate de agent. Toate fișierele proprii din worklog, inclusiv documentația, sunt înregistrate după confirmarea explicită «inregistreaza fisierele. am verificat» și cererea de completare a înregistrărilor lipsă ale inventarului.

## SLICE-VC12-04 — Miniaplicație web de inventar, exclusiv OI — 06.11.2026

**ÎNREGISTRAT PENTRU SERVER DUPĂ CONFIRMAREA ADELINEI (06.11.2026).** Pagină separată `/vercon-inventar`, cu autentificarea VERCON Online, controalele custom și grile Excel/VERCON alăturate. Toți candidații provin din `VC_ProduseP`, cu intrări înainte de 01.01.2026 și cantitate la 31.12.2025, magazie plus folosință. Asocieri parțiale, avertizare PU la două zecimale, listă de asocieri și trimitere atomică/idempotentă: corecții documentate pentru informații diferite și stoc inițial pentru resturile Excel. Pozițiile identice sunt păstrate. La precizarea expresă a Adelinei, MF sunt omise și refuzate pe server; nu există funcții MF în miniaplicație. [Worklog VC12-04](../docs/worklog/SLICE-VC12-04-inventar-web-asocieri.md). Fără teste, verificări de execuție, browser, SQL, publicare sau Git executate de agent. Toate fișierele proprii din worklog, inclusiv documentația, sunt înregistrate după confirmarea explicită «inregistreaza fisierele. am verificat» și cererea de completare a înregistrărilor lipsă ale inventarului.

## SLICE-VC12-03 — Candidați exclusiv din ProduseP — 06.11.2026

**ÎNREGISTRAT PENTRU SERVER DUPĂ CONFIRMAREA ADELINEI (06.11.2026).** La precizarea Adelinei, comparația inventarului folosește exclusiv rândurile existente în `VC_ProduseP`; `VC_Produse` furnizează denumirea, UM și contul prin JOIN. Eliminată includerea produselor fără rând în `ProduseP` și identitatea lor artificială. Fiecare candidat are codul, prețul și `IdProdus` din varianta reală, în contextul selectat. [Worklog VC12-03](../docs/worklog/SLICE-VC12-03-comparatie-exclusiv-produsep.md). Corecție doar Python, fără recompilare KBOTADMIN necesară. Fără teste, verificări de execuție, SQL, publicare sau Git executate de agent. Toate fișierele proprii din worklog, inclusiv documentația, sunt înregistrate după confirmarea explicită «inregistreaza fisierele. am verificat» și cererea de completare a înregistrărilor lipsă ale inventarului.

## SLICE-VC12-02 — Tranzacție MariaDB pentru comparația inventarului — 06.11.2026

**ÎNREGISTRAT PENTRU SERVER DUPĂ CONFIRMAREA ADELINEI (06.11.2026).** Pentru eroarea raportată de Adelina `MySQL server version (5, 5, 5) does not support this feature`, comparația pornește tranzacția prin sintaxa MariaDB transmisă de cursor, evitând verificarea versiunii MySQL pentru `readonly=True` din Connector/Python. Se păstrează READ ONLY și snapshot-ul consistent, cu izolare REPEATABLE READ. [Worklog VC12-02](../docs/worklog/SLICE-VC12-02-comparatie-inventar-tranzactie-mariadb.md). Corecție doar Python, fără recompilare KBOTADMIN necesară. Fără teste, verificări de execuție, SQL, publicare sau Git executate de agent. Toate fișierele proprii din worklog, inclusiv documentația, sunt înregistrate după confirmarea explicită «inregistreaza fisierele. am verificat» și cererea de completare a înregistrărilor lipsă ale inventarului.

## SLICE-VC12-01 — Comparație inventar Excel în KBOTADMIN — 06.11.2026

**ÎNREGISTRAT PENTRU SERVER DUPĂ CONFIRMAREA ADELINEI (06.11.2026).** Funcție separată de comparație pentru baza și Gestiune / Subgestiune / Cont alese: reader local pentru macheta inventarului, separare MF/OI, candidați după cod, denumire și preț cu TVA, ambiguități și export CSV. Fără import, modificări MariaDB sau calcul de stoc istoric. Analiza foii `scoala 2025`: 8 MF și 575 OI. [Worklog VC12-01](../docs/worklog/SLICE-VC12-01-comparatie-inventar-excel.md). Nu s-au executat compilare, teste, conexiuni la baze de date/SSH, SQL, publicare sau Git. Toate fișierele proprii din worklog, inclusiv documentația, sunt înregistrate după confirmarea explicită «inregistreaza fisierele. am verificat» și cererea de completare a înregistrărilor lipsă ale inventarului.

## SLICE-VC06-40 — Fără informare la recalcularea prețului — 05.11.2026

**ÎNREGISTRAT PENTRU SERVER, LA CEREREA ADELINEI.** Eliminat mesajul despre recalcularea prețului din valoarea facturii și cantitatea primită, în editorul NIR din eFactura. Recalcularea automată și păstrarea prețului introdus manual rămân neschimbate. [Worklog VC06-40](../docs/worklog/SLICE-VC06-40-fara-informare-recalculare-pret.md). La 05.11.2026, după confirmarea verificării/validării și cererea de înregistrare, Adelina a indicat și fișierul VERCON rămas «FĂRĂ GIT». Sunt înregistrate toate cele patru fișiere proprii ale VC06-40, separat de lotul ADECHIT. Fără teste, verificări de execuție, SQL, publicare ori Git executate de agent.

## SLICE-VC08-20 — Data NIR/factură și inventar pe primitori — 05.11.2026

**TESTAT DE ADELINA, ÎNREGISTRAT PENTRU SERVER.** Schimbarea Datei NIR completează Data facturii cu aceeași dată când aceasta este editabilă; facturile comune deja legate păstrează blocarea existentă. Listele de inventar OI/MF grupează primitorul înaintea conturilor, încep pagină nouă la fiecare primitor următor și adaugă semnăturile după pozițiile și subtotalurile fiecăruia. Totalul general rămâne separat după listele semnate. Adaptare în memorie inclusiv pentru machetele salvate, cu model comun pentru listare/PDF/Excel. [Worklog VC08-20](../docs/worklog/SLICE-VC08-20-date-nir-inventar-primitori.md). La 05.11.2026, Adelina a confirmat «am testat. inregistreaza fisierele»; toate cele șapte fișiere proprii, inclusiv ajutorul și documentația, sunt înregistrate. Fără teste sau verificări de execuție, SQL, publicare ori Git executate de agent.

## SLICE-VC06-39 — «Rezolvă Acum» în informarea facturilor eFactura — 03.11.2026

**TESTAT DE ADELINA (OK), ÎNREGISTRAT PENTRU SERVER.** Informarea «Facturi eFactura de preluat» are butonul «Rezolvă Acum» în stânga, care închide mesajul și deschide comanda existentă «NIR din e-Factura…». «Am înțeles» rămâne în dreapta. [Worklog VC06-39](../docs/worklog/SLICE-VC06-39-rezolva-acum-din-informarea-efactura.md). Adelina a confirmat «merge. inregistreaza» la 03.11.2026; toate cele opt fișiere proprii sunt înregistrate. Fără teste automate, publicare sau Git executat de agent.

Completare ulterioară, 03.11.2026: ajutorul VERCON descrie «Rezolvă Acum», poziția butoanelor și deschiderea directă a ferestrei. La cererea explicită a Adelinei privind închiderea și pentru `vercon.json`, ajutorul și cele trei fișiere de documentație aferente sunt înregistrate pentru SLICE-VC06-39. Fără teste sau publicare executate de agent.

## SLICE-VC06-38 — Fereastra «Produs din eFactura» la «FOLOSEȘTE DENUMIREA DIN EFACTURA» — 03.11.2026

**TESTAT DE ADELINA (OK), ÎNREGISTRAT PENTRU SERVER.** La alegerea acestei opțiuni pe o linie de NIR din eFactura se deschide o fereastră mică: denumire (pe mai multe rânduri) și UM editabile, CPV din factură doar-citire (fără CPV: tastat sau ales din nomenclator), nota contabilului. «Renunță» lasă rândul neschimbat, «Salvează» trece datele pe rând. Elementul e mereu primul în listă (nod `pinned` în arbori). [Worklog VC06-38](../docs/worklog/SLICE-VC06-38-fereastra-produs-din-efactura.md)

## SLICE-VC06-37 — Comisie implicită; nota contabilului în fereastra CPV; clic pe altă celulă cu lista deschisă — 03.11.2026

**TESTAT DE ADELINA (OK), ÎNREGISTRAT PENTRU SERVER.** Singura comisie a gestiunii e aleasă implicit la NIR nou. Fereastra CPV a produselor din NIR-urile din eFactura are căutările la 25% fiecare, una lângă alta, și nota contabilului (doar-citire, selectabilă) în dreapta. Grila nu mai judecă rândul («Rând incomplet») când clicul pe altă celulă nimerește stratul listei deschise; cu lista deschisă primul clic pe Cantitate doar o închide. [Worklog VC06-37](../docs/worklog/SLICE-VC06-37-comisie-implicita-nota-contabil-in-cpv.md)

## SLICE-VC06-36 — Denumirea din factura primită se poate selecta și copia — 03.11.2026

**TESTAT DE ADELINA (OK), ÎNREGISTRAT PENTRU SERVER.** Coloana «Din factura primită» se deschide la clic într-o casetă doar-citire (selectare și copiere); nu se modifică și nu e oprire pentru Tab/Enter/săgeți. Opțiune nouă în grila comună: `readOnlyEditor`. [Worklog VC06-36](../docs/worklog/SLICE-VC06-36-denumire-din-factura-selectabila.md)

## SLICE-VC06-35 — NIR din eFactura: doar nota contabilului; «FOLOSEȘTE DENUMIREA DIN EFACTURA» — 03.11.2026

**TESTAT DE ADELINA (OK), ÎNREGISTRAT PENTRU SERVER.** La preluarea din eFactura rămâne în bara de stare doar nota contabilului. Primul element din arborele de produse al rândului e «FOLOSEȘTE DENUMIREA DIN EFACTURA»: produs nou cu denumirea și UM din factură, cu CPV din factură dacă există (cod complet din nomenclator, trimis de server), altfel se cere. UM se ia exact cum e salvată în factură (fără mapare). [Worklog VC06-35](../docs/worklog/SLICE-VC06-35-nir-din-efactura-fara-mesaj-ciorna-si-denumire-din-efactura.md)

## SLICE-VC06-34 — NIR din eFactura: cantitate primită cu preț recalculat; Disponibil imediat la bonurile PTC — 03.11.2026

**TESTAT DE ADELINA (OK), ÎNREGISTRAT PENTRU SERVER (4 fișiere).** La NIR preluat din eFactura, schimbarea cantității primite recalculează prețul din valoarea netă a liniei facturii (preț scris manual = nu se mai atinge). La Bonul de predare, «Disponibil» se completează la alegerea produsului, nu după părăsirea celulei Cantitate; BT/BS aveau deja comportamentul. [Worklog VC06-34](../docs/worklog/SLICE-VC06-34-nir-din-efactura-cantitate-primita-si-disponibil-ptc.md). Fără teste automate sau publicare de mine.

## SLICE-VC06-33 — Parteneri unici după cod fiscal — 03.11.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT; MESAJ ȘI FIȘIERE ÎNREGISTRATE LA CERERE EXPLICITĂ.** Pagina Furnizori (Parteneri) afișează un singur rând pentru fiecare cod fiscal normalizat, independent de înregistrările aferente IdUnitate. Nu expune copiile, unitățile sau numărul lor. Rândurile fără cod fiscal rămân separate; sortarea este după texte în română și selecția se păstrează după cod fiscal la reîmprospătare. Numai proiecția listei este grupată; înregistrările din tabelă și operațiile de actualizare nu sunt extinse la alte rânduri. La cererea din 03.11.2026 s-au înregistrat numai cele trei fișiere pentru server modificate în VC06-33, fără reînregistrarea slice-urilor anterioare. [Worklog VC06-33](../docs/worklog/SLICE-VC06-33-parteneri-o-singura-aparitie-pe-cod-fiscal.md), inclusiv mesajul publicării. Fără teste, verificări automate de execuție, browser, SQL, ANAF, SSH, publicare sau Git executat.

## SLICE-VC06-32 — Data NIR/factură: zecimal automat și câmpuri dezactivate — 03.11.2026

Actualizare metadate 03.11.2026: pentru cele 10 fișiere de aplicație rămase necomise din captura utilizatorului, versiunile locale/server coincid; evidența debugging este goală. La cererea explicită s-au refăcut înregistrările cu motivele VC06-31/32 (18 înregistrări, 10 fișiere distincte), fără jurnalul de rulare. Sunt pregătite pentru **Scanează → Trimite**, cu **Publicare debugging debifată**, din KBOTADMIN. Citire SSH și stare Git limitate la fișierele proprii; fără commit, transfer, restart sau Git local. Detalii în worklog.

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT; MESAJE ȘI FIȘIERE ÎNREGISTRATE LA CERERE EXPLICITĂ.** Înlocuiește comportamentul intermediar VC06-31 conform corecției explicite: la schimbarea Datei NIR/facturii, dacă există alt NIR ulterior se calculează automat următorul subnumăr zecimal disponibil, se afișează caseta zecimală și se dezactivează ambele câmpuri. Regula se aplică și numerelor manuale și editării datelor unui NIR existent. Fără NIR ulterior, valorile curente rămân neschimbate și câmpurile sunt editabile; numai numărul gol primește propunere inițială. Serverul reverifică perechea la salvare. La 03.11.2026, mesajele și versiunile pentru server au fost înregistrate: 11 fișiere distincte, 20 de înregistrări pentru VC06-31/32. [Worklog VC06-32](../docs/worklog/SLICE-VC06-32-nir-zecimal-automat-blocat-dupa-data.md). Fără teste, compilare, verificări automate de execuție, browser, SQL, SSH, publicare sau Git executat.

## SLICE-VC06-31 — Inserare NIR: număr și subnumăr după dată — 03.11.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT, NEÎNREGISTRAT PENTRU GIT.** NIR-ul nou cu numerotare automată recalculează numărul/subnumărul când se schimbă Data NIR, folosind aceeași regulă de inserare ca FCS. Validarea și salvarea, inclusiv pentru mai multe destinații, folosesc aceeași poziție în serie. Numerele manuale și cele salvate se păstrează; cronologia și protecția stocului rămân active. [Worklog VC06-31](../docs/worklog/SLICE-VC06-31-inserare-nir-numar-dupa-data.md), cu fișierele și motivul pregătite. Fără teste, compilare, verificări automate, browser, SQL, SSH, publicare sau înregistrare. Modificările ulterioare înregistrării VC06-28/29/30 necesită o nouă confirmare explicită.

## SLICE-VC06-30 — Editare BC: stocul ultimei luni închise — 03.11.2026

Regula a fost extinsă la toate validările cronologice de magazie în [VC13-01](../docs/worklog/SLICE-VC13-01-validare-comuna-stoc-magazie.md).

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT ÎN ACEST TASK; ÎNREGISTRAT LA CERERE EXPLICITĂ.** Conform clarificării utilizatorului, ultima lună închisă este luna calendaristică anterioară lunii active. Editarea BC pornește de la soldul de la sfârșitul ei și verifică luna activă și mișcările ulterioare, fără revalidarea deficitelor temporare din lunile vechi. Soldul inițial negativ este semnalat explicit. Numai `edit_bc` folosește noul control; celelalte operații rămân neschimbate. [Worklog VC06-30](../docs/worklog/SLICE-VC06-30-bc-stoc-ultima-luna-inchisa.md). La 03.11.2026 au fost înregistrate numai fișierele proprii care ajung pe server, conform cererii: 4 pentru VC06-30, 23 pentru VC06-29 și 1 pentru VC06-28 (25 distincte, cu motive separate pentru fișierele comune). Fără teste, compilare, verificări automate, SQL, SSH, publicare, restart sau Git în etapa de înregistrare.

## SLICE-VC06-29 — Stoc după data NIR — 02.11.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Data NIR (`VC_NIR.Data`) determină cronologia intrărilor/stornărilor în registrul comun, disponibil, validări, fișe, balanțe, selecții de perioadă, ajustări, surse FCS și evenimentele de recepție/storno MF. Data facturii rămâne informația facturii. Sursele de rapoarte salvate sunt adaptate în memorie; exporturile vechi dependente cer regenerare. Utilizatorul confirmă manual că deficitul APA 19L provine din mutarea datei NIR după un consum. [Worklog VC06-29](../docs/worklog/SLICE-VC06-29-stoc-dupa-data-nir.md). Fără teste, compilare, verificări automate de execuție, browser, SQL, modificări ale datelor istorice, DDL sau publicare.

## SLICE-VC06-28 — Luna activă: ultima lună cu date — 02.11.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Pentru modificarea BC în Alimente, luna activă este cea mai recentă lună cu liste sau bonuri de consum neanulate; o listă mai veche nu mai ascunde bonurile mai recente. Materiale păstrează ultima lună cu BC neanulate. Calcul pe gestiune, pe toate exercițiile, fără fallback la calendar; mesaj explicit „ultima lună cu date”. [Worklog VC06-28](../docs/worklog/SLICE-VC06-28-luna-activa-ultima-luna-cu-date.md). Fără teste, verificări automate, browser, build, SQL sau publicare.

Actualizare 02.11.2026, la cererea explicită de verificare: **COD PREZENT PE SERVER, DIAGNOSTIC CONFIRMAT PRIN CITIRE ȘI PROBĂ IZOLATĂ.** Funcțiile relevante coincid local/server. Eroarea APA 19L, −4 la 19.05.2026, provine dintr-un deficit deja prezent în datele salvate. Controlul istoric existent poate bloca inclusiv editări care nu agravează deficitul; nu a fost modificat în acest slice. Consultate jurnalul serverului și mișcările produsului într-o tranzacție READ ONLY; fără scrieri în bază, modificări ale codului aplicației, salvare de probă, publicare sau restart. Detalii în worklog.

## SLICE-VC09-17 — Alinierea chenarului de hover cu grila — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Conturul de 2px este centrat pe marginea rândului, iar stratul interactiv folosește 100% din suprafața de conținut a paginii, ca și canvasul. Fără translații fixe ale rândurilor; exporturile se păstrează. [Worklog VC09-17](../docs/worklog/SLICE-VC09-17-aliniere-chenar-hover-cu-grila.md). Fără teste, browser, build, SQL sau publicare; analiză din cod și captura utilizatorului.

## SLICE-VC09-16 — Chenar de hover mai vizibil — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Chenarul rândului devine 2px, albastru opac, în interiorul rândului. [Worklog VC09-16](../docs/worklog/SLICE-VC09-16-chenar-hover-mai-vizibil.md). Fără teste, verificări automate, browser, build, SQL sau publicare.

## SLICE-VC09-15 — Chenar subtil pe întregul rând la hover în raport — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Previzualizarea interactivă VERCON marchează dreptunghiul real al rândului, după paginare, cu un chenar albastru discret de 1px la hover/focus. Toate coloanele produsului sunt incluse; secțiunile paralele rămân independente. Exporturile rămân fără linkuri și fără chenar. [Worklog VC09-15](../docs/worklog/SLICE-VC09-15-chenar-hover-rand-produs-raport.md). Fără teste, verificări automate, browser, PDF de probă, SQL sau publicare.

## SLICE-VC09-14 — Alinierea clickului pe produs cu rândul PDF — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Modelul de dimensiuni al paginii PDF revine la `content-box` strict în previzualizarea interactivă VERCON: bordurile nu mai micșorează canvasul față de coordonatele adnotărilor. Fără deplasări fixe; exporturile fără linkuri se păstrează. [Worklog VC09-14](../docs/worklog/SLICE-VC09-14-aliniere-click-produse-pdf.md). Fără teste, verificări automate, browser, PDF de probă, SQL sau publicare.

## SLICE-VC09-13 — Balanță fără tooltip/subliniere; export fără linkuri — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Fișa rămâne accesibilă din previzualizare, fără tooltip sau sublinierea produselor. Descărcarea și tipărirea folosesc PDF fără linkuri interne; Excel elimină și el acțiunile din model. Regenerarea perioadei actualizează împreună previzualizarea și sursa exportului. [Worklog VC09-13](../docs/worklog/SLICE-VC09-13-raport-fara-tooltip-si-export-fara-linkuri.md). Fără teste, verificări automate, browser, PDF de probă, SQL sau publicare.

## SLICE-VC09-12 — Fișa din raport: popup 840px, mai scurt, cu Închide vizibil — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Lățime dublată față de regula comună de 420px, limitată la ecran; înălțime 67,5% din viewportul aplicației. Antet/subsol fixe, grilă proporțională în spațiul rămas, fără hscroll în popup; Închide vizibil. Clickul în exterior închide numai fișa. [Worklog VC09-12](../docs/worklog/SLICE-VC09-12-popup-fisa-dimensiuni-si-inchidere.md). Fără teste, verificări automate, browser, capturi noi, SQL sau publicare.

## SLICE-VC09-11 — Click pe produs în raport → fișă de magazie în popup — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Denumirile rândurilor cu o singură variantă devin linkuri în PDF-ul afișat în aplicație. Clickul încarcă fișa de magazie într-un popup cu contextul/perioada raportului, SI, mișcări, rulaje nete și solduri, fără regenerarea PDF-ului principal. Totalurile și agregările cu variante multiple nu primesc link arbitrar. Rapoarte și documente salvate, inclusiv NIR/FCS și schimbarea perioadei; ciornele locale rămân separate. [Worklog VC09-11](../docs/worklog/SLICE-VC09-11-raport-link-fisa-magazie-popup.md). Fără teste, build, verificări automate, PDF de probă, browser, HTTP, SQL sau publicare. Necesită actualizare server/resurse web și regenerarea rapoartelor.

## SLICE-VC09-10 — Balanță: fără rânduri cu solduri și rulaje nete zero — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Corectare explicită a regulii VC09-09: documentele compensate nu păstrează rândul dacă SI, Intrări nete, Ieșiri nete și SF sunt toate zero. Soldurile sau rulajele nete nenule îl păstrează. Filtrarea se aplică raportului comun ecran/PDF/Excel și previzualizării din Stocuri; opțiunea explicită „Afișează FĂRĂ mișcări” rămâne disponibilă. Versiune model 2, necesită regenerarea balanțelor. [Worklog VC09-10](../docs/worklog/SLICE-VC09-10-balanta-fara-randuri-net-zero.md). Fără teste, build, verificări automate, browser, SQL sau publicare.

## SLICE-VC09-09 — Retururi: prețuri recuperate; storno/retur în coloanele corecte ale balanței — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** VRC.Migrator 0.3.15.0 recuperează zecimalele și pentru `IesiriRetur.PUTVA`. Comanda devine **Preturi storno si retur VERCON**, cu verificare și reparare pentru ambele tipuri pe întreaga bază selectată, revizii, audit/Jurnal. Balanța și previzualizarea folosesc **Intrări = NIR − storno**, **Ieșiri = consum − retur**, pentru cantități și valori, cu soldul păstrat. Produsele cu mișcări compensate la net zero rămân în Balanță; exporturile vechi de rulaje cer regenerare. [Worklog VC09-09](../docs/worklog/SLICE-VC09-09-retururi-si-rulaje-balanta.md). Fără build, teste, verificări automate, date reale, SQL executat sau publicare.

## SLICE-VC09-08 — Aceeași pierdere de zecimale la bonurile de retur — 30.10.2026

**ANALIZAT ÎN SCHEMĂ ȘI COD.** `IesiriRetur.PUTVA` este tot Long în Access; migratorul îl copiază fără recuperarea zecimalelor. Access citește prețul variantei în formular/raport, în timp ce VERCON derivă valoarea BR din prețul documentului migrat. Bonurile de consum au PUTVA Double; retururile noi din web folosesc prețul BC sursă, fără conversia la întreg. Comanda VC09-07 și recuperarea din migrator acoperă încă numai storno. [Worklog VC09-08](../docs/worklog/SLICE-VC09-08-analiza-preturi-bonuri-retur.md). Fără modificări funcționale, teste, build, date reale, SQL executat sau publicare; numărul retururilor afectate nu a fost măsurat.

## SLICE-VC09-07 — KBotAdmin: prețuri storno pe întreaga bază selectată — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** În Comenzi: **Prețuri storno VERCON**, fără IdProdus, pentru toate gestiunile/exercițiile bazei selectate; sumar, diferențe cu preț actual/propus și buton **Repară** pentru toate rotunjirile eligibile. Repararea recitește datele, confirmă proveniența din migrator, folosește o tranzacție cu audit/Jurnal și crește reviziile liniilor/documentelor. Cazurile neexplicate, modificate sau anulate rămân pentru analiză. Fișierele SQL pentru produsul individual au fost retrase. [Worklog VC09-07](../docs/worklog/SLICE-VC09-07-kbotadmin-preturi-storno.md). Fără build, teste, verificări automate, rulare, SQL sau publicare; necesită actualizarea serverului și recompilarea KBotAdmin.

## SLICE-VC09-06 — Prețul storno și analiza balanței — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** VRC.Migrator 0.3.14.0 recuperează zecimalele pierdute de `IntrariStorno.PUTVA` (Long în Access) din varianta aceleiași surse/gestiuni, numai la rotunjire compatibilă; N20 pentru corecții, N21 pentru diferențe neexplicate. Fișierele SQL specifice produsului, pregătite și nerulate, au fost retrase și înlocuite de comanda generală VC09-07. Sursa standard a balanței include deja storno; motivul absenței din raportul efectiv rămâne neconfirmat. [Worklog VC09-06](../docs/worklog/SLICE-VC09-06-storno-pret-si-balanta.md). Fără build, teste, verificări automate, browser sau operații MariaDB.

## SLICE-WB02-01 — Certificat digital pentru Administrator — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Meniul siglei V include „Înrolează Certificat Digital” deasupra „Setări tooltip”, numai pentru Administratorul unității curente pe calculator. Pagina comună de înrolare verifică rolul la fiecare apel și reutilizează mTLS din portal. Ajutorul este actualizat. [Worklog WB02-01](../docs/worklog/SLICE-WB02-01-certificat-digital-administrator.md). Fără teste, verificări automate, browser, HTTP sau SQL.

## SLICE-VC06-27 — Rolul corect: Administrator — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Utilizatorul a corectat denumirea rolului: Administrator, nu Gestionar. Restricția de combinare și mesajul aferent folosesc rolul corect; disponibilitatea sincronizării ANAF din VC06-26 se păstrează. [Worklog VC06-27](../docs/worklog/SLICE-VC06-27-rol-corect-administrator.md). Fără teste, verificări automate, browser, HTTP sau SQL.

## SLICE-VC06-26 — Sincronizarea ANAF disponibilă în lista furnizorilor — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Opțiunea ANAF este disponibilă tuturor utilizatorilor cu acces VR la listă, fără condiția rolului Gestionar. Restricțiile de câmp și drepturile existente de combinare se păstrează. [Worklog VC06-26](../docs/worklog/SLICE-VC06-26-furnizori-anaf-disponibil.md). Fără teste, verificări automate, browser, HTTP sau SQL.

## SLICE-VC06-25 — Furnizori: antetul coloanei de opțiuni — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Corecție după captura care arată persistența hscroll: eliminat paddingul de 44px din antetul fix de 36px al opțiunilor și aplicate regulile de încadrare ale nomenclatoarelor. [Worklog VC06-25](../docs/worklog/SLICE-VC06-25-furnizori-antet-optiuni-fara-overflow.md). Fără teste, verificări automate, browser, HTTP sau SQL; rezultat neprobat vizual.

## SLICE-VC06-24 — Furnizori: coloane DGV proporționale — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Grila folosește `proportionalWidths: true` pentru încadrarea coloanelor în spațiul disponibil, cu opțiunile la lățime fixă. [Worklog VC06-24](../docs/worklog/SLICE-VC06-24-furnizori-coloane-proportionale.md). Fără teste, verificări automate, browser, HTTP sau SQL.

## SLICE-VC06-23 — Furnizori: layout și opțiunea ANAF în DGV — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Căutarea deasupra DGV-ului, aliniată la dreapta acestuia; Cod fiscal sub Cod partener; Adresă ultimul câmp; meniu CUSTOM `⋮` pe rând cu singura opțiune „Sincronizează cu ANAF”. [Worklog VC06-23](../docs/worklog/SLICE-VC06-23-furnizori-layout-optiuni-anaf.md). Fără teste, verificări automate, browser, HTTP sau SQL.

## SLICE-VC06-22 — Gestionar: furnizori și actualizare numai prin ANAF — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Pagina Furnizori folosește layout-ul nomenclatoarelor și controalele CUSTOM. Gestionarul poate actualiza prin ANAF sau salva numai CodFiscal după confirmarea explicită „negăsit”; alte editări și combinarea partenerilor sunt refuzate. [Worklog VC06-22](../docs/worklog/SLICE-VC06-22-gestionari-parteneri-anaf.md). Fără teste, verificări automate, browser, HTTP sau SQL; fără schimbări de schemă.

## SLICE-VC06-21 — Data NIR după data facturii — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Schimbarea datei facturii în editor actualizează automat data NIR și parcurge validările existente; un refuz restaurează ambele date. [Worklog VC06-21](../docs/worklog/SLICE-VC06-21-data-nir-dupa-data-facturii.md). Fără teste, verificări automate, browser, HTTP sau SQL.

## SLICE-VC07-09 — Data listelor de alimente între vecine — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Data unei liste mai vechi poate fi corectată între vecinele active, păstrând ordinea cronologică și numerică la egalitate de dată. Corecțiile porțiilor păstrează restricția ultimei luni active. [Worklog VC07-09](../docs/worklog/SLICE-VC07-09-data-listelor-intre-vecine.md). Fără teste, verificări automate, browser, HTTP sau SQL.

## SLICE-VC06-20 — NIR: adaos pozitiv fără blocaj pentru deficit istoric — 30.10.2026

**IMPLEMENTAT_LOCAL, NERULAT, NEPUBLICAT.** Validarea ciornei și controlul de la salvarea editării verifică stocul numai pentru variantele a căror contribuție cumulată este redusă. Intrările pozitive nu mai sunt blocate de un deficit cronologic existent. [Worklog VC06-20](../docs/worklog/SLICE-VC06-20-nir-adaos-pozitiv-fara-blocaj-istoric.md). Fără teste, verificări automate, HTTP sau operații MariaDB.

## Jurnalele VERCON-2026-… regrupate pe felii — 23.10.2026

Jurnalele numite `VERCON-2026-10-12-*` și `VERCON-2026-10-23-*` erau de fapt subfelii VC. Au fost separate pe logică (furnizori CF, tooltip/comisii, DGV/listă) și redenumite `SLICE-VCxx-yy-*`; legăturile din `implementare_vercon_v2.md`, din acest registru și din documentele VERCON au fost actualizate.

În tabel, **Confirmat 23.10** înseamnă **TESTAT, RULAT, PUBLICAT**, confirmat de operator la 23.10.2026; DOCUMENTAT și excepția SCRIS LOCAL, NEPUBLICAT păstrează sensurile lor distincte.

| Subfelie | Livrabile | Stare |
|---|---|---|
| SLICE-VC00-06 | Corecții mockupuri și fluxuri (12.10.2026); [worklog](../docs/worklog/SLICE-VC00-06-corectii-mockupuri-si-fluxuri.md) | **DOCUMENTAT** |
| SLICE-VC00-07 | Corecții mockupuri, revizia 2 (12.10.2026); [worklog](../docs/worklog/SLICE-VC00-06-corectii-mockupuri-si-fluxuri.md#slice-vc00-07) | **DOCUMENTAT** |
| SLICE-VC03-07 | Migrare fiscală din KBotAdmin / Interogări unice; [worklog](../docs/worklog/SLICE-VC03-07-migrare-fiscala-kbotadmin-interogari-unice.md) | **Confirmat 23.10** |
| SLICE-VC03-08 | Diagnostic NIR_FARA_CF după rularea utilizatorului; [worklog](../docs/worklog/SLICE-VC03-07-migrare-fiscala-kbotadmin-interogari-unice.md#slice-vc03-08) | **Confirmat 23.10** |
| SLICE-VC03-09 | Migrare CF v2: documentele istorice fără CF nu blochează baza; [worklog](../docs/worklog/SLICE-VC03-07-migrare-fiscala-kbotadmin-interogari-unice.md#slice-vc03-09) | **Confirmat 23.10** |
| SLICE-VC03-10 | Migrare CF v3: ignoră partenerii Ascuns=1; [worklog](../docs/worklog/SLICE-VC03-07-migrare-fiscala-kbotadmin-interogari-unice.md#slice-vc03-10) | **Confirmat 23.10** |
| SLICE-VC05-11 | VRC.Migrator: aceeași identitate fiscală ca VERCON online (0.3.12.0); [worklog](../docs/worklog/SLICE-VC05-11-vrc-migrator-identitate-fiscala.md) | **SCRIS LOCAL, NEPUBLICAT** (singura excepție) |
| SLICE-VC06-09 | BC în luna activă, stoc protejat și istoric cu motiv; [worklog](../docs/worklog/SLICE-VC06-09-bc-luna-activa-stoc-si-istoric.md) | **Confirmat 23.10** |
| SLICE-VC06-10 | Salvarea comisiilor la ieșirea de pe rând; [worklog](../docs/worklog/SLICE-VC06-01-nomenclatoare-si-configurarea-gestiunii.md#slice-vc06-10) | **Confirmat 23.10** |
| SLICE-VC06-11 | Asociere NIR manual cu eFactura, parțial, drag and drop; [worklog](../docs/worklog/SLICE-VC06-11-efactura-asociere-nir-partiala.md) | **Confirmat 23.10** |
| SLICE-VC06-12 | NIR: asociere în popup și grupare inițială pe furnizori; [worklog](../docs/worklog/SLICE-VC06-12-nir-popup-asociere-si-grupare-furnizori.md) | **Confirmat 23.10** |
| SLICE-VC06-13 | eFactura: DGV și cantități automate la asociere; [worklog](../docs/worklog/SLICE-VC06-11-efactura-asociere-nir-partiala.md#slice-vc06-13) | **Confirmat 23.10** |
| SLICE-VC06-14 | eFactura: grile sursă, țintă vizibilă, memorare implicită; [worklog](../docs/worklog/SLICE-VC06-11-efactura-asociere-nir-partiala.md#slice-vc06-14) | **Confirmat 23.10** |
| SLICE-VC06-15 | Informare la intrarea în gestiune și facturi inactive; [worklog](../docs/worklog/SLICE-VC06-15-efactura-informare-inactive.md) | **Confirmat 23.10** |
| SLICE-VC06-16 | eFactura: overflow, NIR asociat protejat, afișare PDF; [worklog](../docs/worklog/SLICE-VC06-11-efactura-asociere-nir-partiala.md#slice-vc06-16) | **Confirmat 23.10** |
| SLICE-VC06-17 | eFactura: ComboBox custom și încărcare automată; [worklog](../docs/worklog/SLICE-VC06-11-efactura-asociere-nir-partiala.md#slice-vc06-17) | **Confirmat 23.10** |
| SLICE-VC06-18 | VERCON online: furnizori exclusiv prin cod fiscal; [worklog](../docs/worklog/SLICE-VC06-18-furnizori-exclusiv-cod-fiscal.md) | **Confirmat 23.10** |
| SLICE-VC06-19 | Bonuri: grupare în popup, numerotare pe cont la materiale, fereastra Setări gestiune cu numerele curente, numere de bon cu prefix (BC 13, BX 13, BP 13, BS 13, BT 13); interogare unică de refacere; [worklog](../docs/worklog/SLICE-VC06-19-bc-grupare-popup-si-numerotare-pe-cont.md) | **SCRIS LOCAL, NEPUBLICAT** (doar sintaxa verificată; SQL nerulat) |
| SLICE-VC07-06 | Numărul copiilor în orice listă din ultima lună; [worklog](../docs/worklog/SLICE-VC07-06-copii-liste-ultima-luna.md) | **Confirmat 23.10** |
| SLICE-VC07-07 | Lista Alimente: ordinea și alinierea butoanelor; [worklog](../docs/worklog/SLICE-VC07-07-lista-butoane-actiuni.md) | **Confirmat 23.10** |
| SLICE-VC07-08 | Lista de alimente compactă, fără mesaj permanent; [worklog](../docs/worklog/SLICE-VC07-07-lista-butoane-actiuni.md#slice-vc07-08) | **Confirmat 23.10** |
| SLICE-VC08-11 | Rapoarte OI: structura de referință și selecția MF; [worklog](../docs/worklog/SLICE-VC08-11-rapoarte-oi-structura-si-selectie.md) | **Confirmat 23.10** |
| SLICE-VC08-12 | Antet comun pentru bonuri P/T/C și Consum; [worklog](../docs/worklog/SLICE-VC08-12-antet-comun-bonuri.md) | **Confirmat 23.10** |
| SLICE-VC08-13 | Balanță OI, generare bonuri și selecție pe primitor; [worklog](../docs/worklog/SLICE-VC08-13-corectii-balanta-oi-bonuri-primitori.md) | **Confirmat 23.10** |
| SLICE-VC08-14 | Corecție HTTP 500 la generarea rapoartelor; [worklog](../docs/worklog/SLICE-VC08-14-generare-http-500-parametri.md) | **Confirmat 23.10** |
| SLICE-VC08-15 | Tooltipuri în arbori; [worklog](../docs/worklog/SLICE-VC08-15-tooltip-arbori.md) | **Confirmat 23.10** |
| SLICE-VC08-16 | Ordonare după tip și prețuri istorice în rapoarte; [worklog](../docs/worklog/SLICE-VC08-16-ordonare-tipuri-si-preturi-istorice.md) | **Confirmat 23.10** |
| SLICE-VC08-17 | Fișa de magazie: mai multe produse și prețuri; [worklog](../docs/worklog/SLICE-VC08-17-fisa-magazie-selectie-multipla.md) | **Confirmat 23.10** |
| SLICE-VC08-18 | Mesaje între acțiunile din footer; [worklog](../docs/worklog/SLICE-VC08-18-status-intre-actiuni.md) | **Confirmat 23.10** |
| SLICE-VC08-19 | Mesaje în dialogul comun, eliminarea vc-message; [worklog](../docs/worklog/SLICE-VC08-19-mesaje-dialog-comun.md) | **Confirmat 23.10** |

## SLICE-VC09-05 — Reglare registru OI, produs completat la migrare — 21.10.2026

**Confirmat de operator la 23.10.2026: TESTAT, RULAT, PUBLICAT.** [Worklogul VC09-05](../docs/worklog/SLICE-VC09-05-reglare-registru-oi-si-produs-la-migrare.md) păstrează separat implementarea/probele locale din 21.10, confirmarea ulterioară și cazurile fără rezultat individual consemnat. Datele deja migrate se reglează din fereastra explicită, fără deschidere automată.

## Migrator: storno fără NIR părinte ignorat — 19.10.2026

Stare la 19.10: **IMPLEMENTAT ÎN SURSE, NERULAT**, fără teste/build/import, interogări sau modificări de schemă/date; necesita recompilare. Regula 0.3.10.0, N15/SkippedRows și delimitarea față de orfanii deja migrați: [README VRC](VRC.Migrator/README.md).

## Migrator: recuperare IDBO pentru bon refăcut — 19.10.2026

Stare la 19.10: **IMPLEMENTAT ÎN SURSE, NERULAT**; fără teste, build sau import pentru codul nou, fără modificări de schemă, Access sau date MariaDB; necesita recompilare. Diagnosticul Access a fost numai citire, solicitată de utilizator. Regula 0.3.9.0, unicitatea candidatului, N14/X17 și exemplul IDOI 1576: [registrul OI/MF](REGISTRU_OI_MF.md).

## Registrul OI/MF și migrator 0.3.7.0 — 18.10.2026

Stare la 18.10: **IMPLEMENTAT ÎN SURSE, NERULAT**, decizie P/T/C confirmată; fără repararea automată a datelor deja migrate. [Registrul OI/MF](REGISTRU_OI_MF.md) păstrează identitatea/proveniența, rollbackul ToolVersion și corecția cu versiunea executabilului 0.3.7.0. Atunci necesita recompilare și nu exista confirmare a importului după corecție; asistentul nu rulase teste, build, aplicație, migrator sau interogări MariaDB. Etapele ulterioare sunt datate separat.

## VC06-04 — documente migrate fără sursă, 18.10.2026

Stare la 18.10: **IMPLEMENTAT ÎN SURSE, NERULAT**. [VC06-04](../docs/worklog/SLICE-VC06-04-br-si-fcs.md) păstrează regulile retur/storno, validările, efectul distinct asupra stocului, criteriile de acceptare NERULATE și limitele; ajutorul web includea fluxurile noi. Decizia OI/MF a fost ulterior confirmată și implementată în surse. Fără teste/build, verificări automate, browser/HTTP, SQL sau schimbări de schemă pentru acea corecție.

## VC06-06 — implementarea noului editor NIR, 16.10.2026

Stare inițială la 16.10: **IMPLEMENTAT ÎN SURSE, NERULAT**, fără teste/build, browser sau SQL; fără validare pe server ori acceptare vizuală. Contractul adoptat: [D01–D11](DECIZII_DESCHISE.md#g-decizii-nir-și-contul-produsului--16102026-slice-vc06-06), [implementarea NIR](FACTURI_NIR_IMPLEMENTARE.md); evoluția și probele ulterioare, distincte de starea inițială: [VC06-06](../docs/worklog/SLICE-VC06-06-facturi-comune-corectii-nir-si-schema-unica.md). Importul Access nu se schimbă prin acest flux; rădăcinile UI folosesc SubunitId/GestiuneId existente.

## Revizie infrastructură schemă — 16.10.2026

VRC.Migrator reutilizează `KBot.Migrator.TargetSchema.Load` și `WriteOrder.Derive` pentru schema reală și ordinea FK. Maparea Access este `import_map.json`, generată de `tools/import_map.js`, fără tipuri SQL/nulabilitate pentru țintă. Sursa structurii este AVACONT_SURSA de pe server; DDL-urile noi sunt incrementale, aplicate manual și sincronizate separat. Eliminat scriptul complet generat `sql/VC_AVACONT_SURSA.sql`, generatorul său `tools/ddl.js` și fragmentele de creare. Referințele la acestea și la `target_schema.json` din registrul istoric de mai jos descriu livrările vechi. `VC_Golire.sql` rămâne un script istoric cu listă fixă, fără regenerare și fără rol de descriere a schemei actuale.

Stare revizie: **IMPLEMENTAT ÎN SURSE**, fără build, teste, verificări automate sau rulare MariaDB. Validarea pe server din 12.10 nu certifică această revizie.

**Reper istoric din 12.10.2026, anterior confirmărilor din 23.10 de mai sus** (corecții mockupuri/documentație UI). Stari folosite (PLAN §Reguli de implementare): PLANIFICAT, IN_LUCRU, IMPLEMENTAT_LOCAL, VERIFICAT_LOCAL, VALIDAT_SERVER, ACCEPTAT. Un document scris sau un build trecut nu este validare. **Singurul lucru validat pe server este transferul VC05 pe 000_DEMO (12.10.2026); nimic nu este ACCEPTAT.**

## Corecții vizuale și fluxuri — 12.10.2026

Sursa: [Corectii_mockup-uri_01](MOCKUPURI/Corectii_mockup-uri_01/) și mesajul ulterior cu cinci atașamente, **revizia 2**. NIR este referința unică pentru toate grilele, fără padding mare; o listă de alimente poate avea mai multe BC-uri, în DGV cu valori per rând și total general. [FLUXURI_UI](FLUXURI_UI.md), PLAN, DECIZII, MAPARE, CONTRACT_CALCULE și PROBE_BROWSER sunt aliniate; SCHEMA_VC/DICTIONAR_DATE disting schema Access de cardinalitatea țintă solicitată. Acoperire vizuală în [indexul v2](MOCKUPURI/2026-10-12-corectate-v2/INDEX.md): consultare/editor, popup BC, predare și casare. Stocuri, NIR și Rapoarte sunt păstrate identic. Stare: **DOCUMENTAT**; PNG-urile nu certifică implementarea sau probele browser/API. DDL și generatorul sunt aliniate la 1:N (12.10.2026, `uq_LegBCLA_IdBonConsum`; în Access era 1=1, funcționalitate nouă); `VC_LegBCLA` 1:N aplicată pe AVACONT_SURSA și pe cele 20 de DC-uri (12.10.2026, confirmat de operator); regulile listă–BC sunt în `PYTHON/routes/vercon/lista_bc.py` (doar sintaxa verificată, nerulat, fără rute); restul VC07-01 rămâne PLANIFICAT. [Worklog v2](../docs/worklog/SLICE-VC00-06-corectii-mockupuri-si-fluxuri.md#slice-vc00-07).

Regula numerotarii: feliile VC00-VC09, subfeliile `SLICE-VCxx-yy`; worklog in `docs/worklog/SLICE-VCxx-yy-*.md`. Documentatia: [PLAN](PLAN_IMPLEMENTARE.md) · [DETECTIE_VBA](DETECTIE_VBA.md) · [decizii](DECIZII_DESCHISE.md).

## Felia VC00 — reguli si mapare

| Subfelie | Livrabile | Stare | Dovada / limita |
|---|---|---|---|
| SLICE-VC00-01 | [MANIFEST_SURSE](MANIFEST_SURSE.md), [INVENTAR_OBIECTE](INVENTAR_OBIECTE.md) (377 obiecte, o singura dispozitie fiecare) | **VERIFICAT_LOCAL** | Hash-uri SHA-256 identice la inceput si sfarsit (runda 2: `tz_Alimente` nu s'a putut recalcula, deschis de MSACCESS al utilizatorului); schema citita read-only. Clasificare statica, completata cu referentii fiecarui obiect nelamurit (`tools/referenti.js`), ribbonul si meniul SFP primite: dupa runda 3: 0 DE-CLARIFICAT, 13 INLOCUIT-PARTENERI-KBOT, 8 NEREFERIT-NEPORTAT; lipseste frontendul (3 rapoarte MF; `.tmpl` nu se portează) |
| SLICE-VC00-02 | [DICTIONAR_DATE](DICTIONAR_DATE.md) (tabele, 26 relatii business, abateri de schema, legaturi logice) | **VERIFICAT_LOCAL** | Generat din TZ_SCHEMA + dump DAO read-only al celor 3 baze; tipurile tinta sunt propuneri (DDL = VC03-02) |
| SLICE-VC00-03 | [CONTRACT_CALCULE](CONTRACT_CALCULE.md): `ZEC`/`SCARA` pe gestiune, linie/total, N01/N02, servicii, etaloane | **VERIFICAT_LOCAL** (partea cu dovezi) / IMPLEMENTAT_LOCAL | Probe agregate pe bazele reale (4 scripturi). Etaloanele E01, E04-E10, E13-E17 sunt sintetice; rotunjirea calculelor documentelor noi (HALF_EVEN) este propunere de verificat la VC08-05; afisarea rotunjeste in sus (decis) |
| SLICE-VC00-04 | 101 schite PNG + [INDEX](SCHITE/INDEX.md) + trasabilitate pe control, [MAPARE_ACCESS_WEB](MAPARE_ACCESS_WEB.md) (ribbon, reguli din cod, intrarea VaerCon), [RAPOARTE](RAPOARTE.md) (meniul SFP) | **VERIFICAT_LOCAL** (vizual + automat) | Toate cele 101 imagini privite individual; un defect de randare (dimensiuni lipsa) corectat; dupa corectie doar 26 reprivite una cate una, restul acoperite de verificare automata (23 controale de dimensiune 0 in export). Nu reprezinta functionalitate implementata |
| SLICE-VC00-05 | [DECIZII_DESCHISE](DECIZII_DESCHISE.md), acest status, worklogs | **IMPLEMENTAT_LOCAL** | Runda 3 (Q1-Q12) integrata: nu mai exista intrebari deschise cerute utilizatorului; ramase nesolicitate: D12, `Cant=0`, `AnDate=2100`, baze `tz_aaaa` lipsa, atribut DAO 8192 |

## Felii VC01-VC09

| Subfelie | Livrabile | Stare | Dovada / limita |
|---|---|---|---|
| SLICE-VC01-01 | pachetul `PYTHON/routes/vercon/` (blueprint, `/api/vercon/context`), inregistrare in `main.py`, motor numeric pur `numeric.py` (endpoint-ul `/api/vercon/status` a devenit `/api/vercon/context`); [worklog](../docs/worklog/SLICE-VC01-01-pachetul-vercon.md) | **IMPLEMENTAT_LOCAL** | Nerulat si netestat (fara teste la cerere); manifestul de publicare neinspectat |
| SLICE-VC01-02 | `static/vercon.html`, `js/vercon/*`, ruta `/vercon`, meniuri activate; [worklog](../docs/worklog/SLICE-VC01-01-pachetul-vercon.md#slice-vc01-02) | **IMPLEMENTAT_LOCAL** | Nerulat, nepreviazut; pagina si ciclul de viata |
| SLICE-VC01-03 | `diagnostics.py`, `connection.py`, garda cu unitate + drept; [worklog](../docs/worklog/SLICE-VC01-01-pachetul-vercon.md#slice-vc01-03) | **IMPLEMENTAT_LOCAL** | Nerulat, nepreviazut; sesiune, log, conexiuni |
| SLICE-VC01-04 | `VERCON/tools/preview.py` + fixture, intrare `vercon-preview`; [worklog](../docs/worklog/SLICE-VC01-04-preview-reproductibil.md) | **IMPLEMENTAT_LOCAL** | Nerulat, nepreviazut; preview |
| SLICE-VC01-05 | `js/vercon/documents.js`, [INTEGRARE_SISTEME](INTEGRARE_SISTEME.md); [worklog](../docs/worklog/SLICE-VC01-05-integrarea-documentelor-si-schemelor.md) | **IMPLEMENTAT_LOCAL** | Nerulat, nepreviazut; documente si scheme |
| SLICE-VC02-01 | `routes/vercon/context.py`, `/api/vercon/context`, selectoare + bara de context; [worklog](../docs/worklog/SLICE-VC02-01-alegerea-contextului.md) | **IMPLEMENTAT_LOCAL** | Doar sintaxa verificata; nerulat |
| SLICE-VC02-02 | `capabilities.py`, `/forms/<f>/open`, `/gestiune/type`, meniu; [worklog](../docs/worklog/SLICE-VC02-01-alegerea-contextului.md#slice-vc02-02) | **IMPLEMENTAT_LOCAL** | Doar sintaxa verificata; nerulat |
| SLICE-VC02-03 | `fields.js`, `draft.js`, `editor.js`; [worklog](../docs/worklog/SLICE-VC02-01-alegerea-contextului.md#slice-vc02-03) | **IMPLEMENTAT_LOCAL** | Doar sintaxa verificata; nerulat |
| SLICE-VC02-04 | `save.js` + stand-in de salvare in preview; [worklog](../docs/worklog/SLICE-VC02-01-alegerea-contextului.md#slice-vc02-04) | **IMPLEMENTAT_LOCAL** | Doar sintaxa verificata; nerulat |
| SLICE-VC02-05 | [PROBE_BROWSER](PROBE_ACCES.md#probe-browser) (neexecutat); ajutor nescris; [worklog](../docs/worklog/SLICE-VC02-01-alegerea-contextului.md#slice-vc02-05) | **PLANIFICAT** | Nicio proba rulata |
| SLICE-VC03-01 | `sql/VC_AVACONT_SURSA.sql`; [worklog](../docs/worklog/SLICE-VC03-01-ierarhia-si-politica-anuala.md#slice-vc03-01) | **IMPLEMENTAT_LOCAL** | Scripturi scrise; nimic aplicat pe MariaDB, nicio proba rulata |
| SLICE-VC03-02 | `sql/VC_AVACONT_SURSA.sql` (generat de `tools/ddl.js`), [SCHEMA_VC](SCHEMA_VC.md); [worklog](../docs/worklog/SLICE-VC03-01-ierarhia-si-politica-anuala.md#slice-vc03-02) | **IMPLEMENTAT_LOCAL** | Scripturi scrise; nimic aplicat pe MariaDB, nicio proba rulata |
| SLICE-VC03-03 | `sql/VC_AVACONT_SURSA.sql`; [worklog](../docs/worklog/SLICE-VC03-01-ierarhia-si-politica-anuala.md#slice-vc03-03) | **IMPLEMENTAT_LOCAL** | Scripturi scrise; nimic aplicat pe MariaDB, nicio proba rulata |
| SLICE-VC03-04 | `VC_Settings`, `VC_Numbering` (in VC_03); [worklog](../docs/worklog/SLICE-VC03-01-ierarhia-si-politica-anuala.md#slice-vc03-04) | **IMPLEMENTAT_LOCAL** | Scripturi scrise; nimic aplicat pe MariaDB, nicio proba rulata |
| SLICE-VC03-05 | `sql/VC_00_preflight.sql`, `sql/VC_99_probe.sql`, `sql/VC_Reguli_DC.sql`; [worklog](../docs/worklog/SLICE-VC03-05-aplicare-sincronizare-proba.md) | **IMPLEMENTAT_LOCAL** | Scripturi scrise; nimic aplicat pe MariaDB, nicio proba rulata |
| SLICE-VC03-06 | `sql/VC_Golire.sql` (generat de `tools/ddl.js`); [worklog](../docs/worklog/SLICE-VC03-06-golire-tabele-vc.md) | **IMPLEMENTAT_LOCAL** | Golește toate tabelele `VC_*` ca să se poată reface o migrare; nerulat de mine; nu atinge `Parteneri` |
| SLICE-VC04-01 | `operations.py`, `sql/VC04_01_roluri_vr.sql`; [worklog](../docs/worklog/SLICE-VC04-01-matricea-operatiilor-vr.md) | **IMPLEMENTAT_LOCAL** | Doar sintaxa verificata; nerulat |
| SLICE-VC04-02 | `scoped()` + `repository.py` + `tables.py`; [worklog](../docs/worklog/SLICE-VC04-01-matricea-operatiilor-vr.md#slice-vc04-02) | **IMPLEMENTAT_LOCAL** | Doar sintaxa verificata; nerulat |
| SLICE-VC04-03 | `sql/VC04_03_privilegii_migrator.sql` (sablon); [worklog](../docs/worklog/SLICE-VC04-01-matricea-operatiilor-vr.md#slice-vc04-03) | **IMPLEMENTAT_LOCAL** | Doar sintaxa verificata; nerulat |
| SLICE-VC04-04 | `lock.py`, `js/vercon/lock.js`, rute `/lock/*`; [worklog](../docs/worklog/SLICE-VC04-01-matricea-operatiilor-vr.md#slice-vc04-04) | **IMPLEMENTAT_LOCAL** | Doar sintaxa verificata; nerulat |
| SLICE-VC04-05 | [PROBE_ACCES](PROBE_ACCES.md) (parțial executat); [worklog](../docs/worklog/SLICE-VC04-01-matricea-operatiilor-vr.md#slice-vc04-05) | **IN_LUCRU** | Probele de apel direct rulate pe preview (peste 40 de apeluri, 2 defecte gasite si reparate); restul neexecutat; nimic pe MariaDB/roluri reale |
| SLICE-VC05-01 | `VERCON/VRC.Migrator` (reader read-only + profilare + raport), `tools/expected.js`; [worklog](../docs/worklog/SLICE-VC05-01-reader-si-profilare.md) | **IMPLEMENTAT_LOCAL** | Compilat curat; **rulat de operator pe tz_2025 si tz_2026 (047_GR47) la 12.10.2026**: hash stabil, schema conforma; raman MF/OI si baza fara Ver |
| SLICE-VC05-02 | `VrcPlan.vb`, grila de asociere din formular; [worklog](../docs/worklog/SLICE-VC05-02-planul-si-formularul-de-asociere.md) | **VALIDAT_SERVER** (000_DEMO) | Plan complet pe tz_2025 + tz_2026 (047_GR47), despărțire pe conturi Alimente/Materiale; rulat de operator |
| SLICE-VC05-03 | `VrcRunner.vb`, `VrcConvert.vb`, `target_schema.json` (generat de `tools/ddl.js`); [worklog](../docs/worklog/SLICE-VC05-03-writer-atomic-si-maparea-cheilor.md) | **VALIDAT_SERVER** (000_DEMO) | COMMIT confirmat 12.10.2026, ImportId 2, ~5 s: 719/556 NIR, 3.080/2.480 intrări, 580/525 bonuri, 6.642/5.146 ieșiri. Neprobat: OI/MF, grupurile OI, alte DC-uri |
| SLICE-VC05-04 | stări, oprire, jurnal, Diagnostic; [worklog](../docs/worklog/SLICE-VC05-03-writer-atomic-si-maparea-cheilor.md#slice-vc05-04) | **IMPLEMENTAT_LOCAL** | Rollback după blocaj verificat în rulări reale; **neprobate, ignorate la cererea operatorului (12.10.2026)**: Oprește în timpul transferului, COMMIT fără răspuns, refuzul după marker |
| SLICE-VC05-05 | reconciliere înainte de COMMIT, raport; [worklog](../docs/worklog/SLICE-VC05-03-writer-atomic-si-maparea-cheilor.md#slice-vc05-05) | **VALIDAT_SERVER** (000_DEMO) | Numărători și sume egale pe toate cele 42 de tabele/context-uri; **neprobat, ignorat la cererea operatorului (12.10.2026)**: diferența introdusă deliberat |
| SLICE-VC05-06 | `VrcAnaf.vb`, `VrcPartnersForm.vb`, `KBotDataView.HeaderClick`; [worklog](../docs/worklog/SLICE-VC05-06-parteneri-din-anaf.md) | **VALIDAT_SERVER** (000_DEMO) | 13 parteneri din ANAF adăugați și confirmați; bifarea SS per furnizor (click pe titlu = toți). Fereastra nevăzută de mine pe ecran |
| SLICE-VC05-07 | `VrcPartnerStore.AddInTransaction`, `VrcPlan.NewPartners`; [worklog](../docs/worklog/SLICE-VC05-06-parteneri-din-anaf.md#slice-vc05-07) | **VALIDAT_SERVER** (000_DEMO) | Partenerii se scriu în aceeași tranzacție cu transferul (cad odată cu el); **neprobat, ignorat la cererea operatorului (12.10.2026)**: eșec provocat după inserare |
| SLICE-VC05-08 | `Parteneri.Provenienta` (`sql/Parteneri_Provenienta.sql`), rutele Parteneri; [worklog](../docs/worklog/SLICE-VC05-08-coloana-parteneri-provenienta.md) | **IMPLEMENTAT_LOCAL** | Compilat; **ALTER + sincronizare rulate de operator (12.10.2026)**; rutele Python deployate (confirmat de operator, 12.10.2026). Valori: MIGRARE_VERCON, manual, avacont; gol = migrare_kbot |
| SLICE-VC05-09 | `VrcMigratorForm`, `VrcRunResult.Verdict`; [worklog](../docs/worklog/SLICE-VC05-09-rezultat-colorat-si-ordinea-butoanelor.md) | **IMPLEMENTAT_LOCAL** | Rezultat verde / portocaliu / roșu + propoziție la începutul raportului; «Citește» sub «Alege folder»; verificat pe ecran de operator (12.10.2026) |
| SLICE-VC05-10 | `VrcMigratorForm` («+ Adaugă Baza Date…» selector de fișiere, coloana Folder, rotunjire la 4 zecimale în loc de blocaj); [worklog](../docs/worklog/SLICE-VC05-10-adauga-baza-date-mai-multe-foldere.md) | **IMPLEMENTAT_LOCAL** | Fișiere din mai multe foldere (Alimente / Materiale / OI / MF); compilat curat, nerulat, nevăzut. Regulile planului pe mai multe foldere neverificate |
| SLICE-VC06-01 | `provider.py` (provider real VC_*), `nomenclatoare.py`, `nom_routes.py`, `js/vercon/nomenclatoare.js`; [worklog](../docs/worklog/SLICE-VC06-01-nomenclatoare-si-configurarea-gestiunii.md) | **IMPLEMENTAT_LOCAL** | Categorii, produse + variante de pret, clienti/gestionari, TVA, comisii, setari (zecimale/scara); inactivare, revizie, RequestKey, audit. Doar sintaxa verificata; nerulat, nevazut pe ecran, nimic pe MariaDB |
| SLICE-VC06-02 | `protocol.py`, `documents.py`, `doc_routes.py`, `js/vercon/docs.js`; [worklog](../docs/worklog/SLICE-VC06-02-fc-nir-si-extensia-mf.md) | **IMPLEMENTAT_LOCAL** | NIR cu calcul pe server, N01/N02, numerotare, extensie MF (activ = varianta + ProduseM), arbore furnizor → data → factura. Doar sintaxa verificata; nerulat |
| SLICE-VC06-03 | BC + `protocol.check_timeline`, disponibil la data; [worklog](../docs/worklog/SLICE-VC06-03-bc-si-controlul-disponibilului.md) | **IMPLEMENTAT_LOCAL** | BC, stoc negativ interzis pe zile in aceeasi tranzactie, disponibil informativ. Doar sintaxa verificata; nerulat |
| SLICE-VC06-04 | BR (retur) si FCS (storno); [worklog](../docs/worklog/SLICE-VC06-04-br-si-fcs.md) | **IMPLEMENTAT_LOCAL** | Retur/storno partial si multiplu, cantitati eligibile, pret din documentul sursa. Doar sintaxa verificata; nerulat |
| SLICE-VC06-05 | editare/anulare/istoric; [worklog](../docs/worklog/SLICE-VC06-05-editare-anulare-si-traseul-documentului.md) | **IMPLEMENTAT_LOCAL** | Revizie, perioada inchisa, motiv la anulare, dependente, audit. Doar sintaxa verificata; nerulat |
| SLICE-VC06-06 | Facturi comune, corecții AUTO, validări NIR și schemă unică; [worklog](../docs/worklog/SLICE-VC06-06-facturi-comune-corectii-nir-si-schema-unica.md) | **IMPLEMENTAT_LOCAL** | Extensie 16.10.2026; cod și DDL manual pregătite. Fără build, teste, verificări automate, browser sau SQL. VRC folosește infrastructura KBot.Migrator; schema nu se creează automat |
| SLICE-VC06-07 / 08 | NIR din facturile primite prin e-Factura: `efactura_queue.py`, `efactura-intake.js`, `docs.js`, `vercon-efactura.css`; [worklog 07](../docs/worklog/SLICE-VC06-07-nir-din-efactura-lista-si-completare.md), [worklog 08](../docs/worklog/SLICE-VC06-07-nir-din-efactura-lista-si-completare.md#slice-vc06-08); plan [EV_PLAN](../docs/EV_PLAN.md) | **IMPLEMENTAT_LOCAL** | 21.10.2026: lista facturilor trimise de contabil din K-BOT, completarea ciornei (furnizor, factură, valoare, conturi propuse, linii fără produs), returnarea cu motiv, închiderea trimiterii în tranzacția NIR-ului. Doar sintaxa verificată (py_compile, node --check); nerulat, fără browser/SQL. Cere `sql/EV_01_primite_vercon.sql` rulat și serverul K-BOT 00EF-45 |
| SLICE-VC07-01 | `lista.py`, `js/vercon/lista.js`, nomenclator Feluri; [worklog](../docs/worklog/SLICE-VC07-01-lista-alimente.md) | **IMPLEMENTAT_LOCAL** | Lista cu mese, feluri si mai multe BC-uri (1:N), popup Alege B.C., salvare atomica, anulare care elibereaza bonurile. Retetarul neimplementat. Doar sintaxa verificata; nerulat |
| SLICE-VC07-02 | `oi.py` (BP), registrul OI, `docs.js`; [worklog](../docs/worklog/SLICE-VC07-02-oi-predare-si-registrul-detinatorului.md) | **IMPLEMENTAT_LOCAL** | Predare = BC creat (stoc) + OI_Predare + registru (detinere), fara dublare; id-uri noi dintr-un contor. Doar sintaxa verificata; nerulat |
| SLICE-VC07-03 | `oi.py` (BT, BS); [worklog](../docs/worklog/SLICE-VC07-02-oi-predare-si-registrul-detinatorului.md#slice-vc07-03) | **IMPLEMENTAT_LOCAL** | Transfer net zero si casare pe loturi, cantitate eligibila, pret pozitiv. Doar sintaxa verificata; nerulat |
| SLICE-VC07-04 | `mf.py`, `js/vercon/mf.js`; [worklog](../docs/worklog/SLICE-VC07-04-evidenta-mf.md) | **IMPLEMENTAT_LOCAL** | Registru MF: active, detinator, casat, editare DNF/DF cu revizie, valoare lunara recalculata. Doar sintaxa verificata; nerulat |
| SLICE-VC07-05 | [PROBE_VC07](PROBE_ACCES.md#probe-vc07); [worklog](../docs/worklog/SLICE-VC07-05-verificare-end-to-end-pe-tipuri.md) | **PLANIFICAT** | Matricea de 18 scenarii scrisa, nimic executat; scenariile OI/MF sunt sintetice |
| SLICE-VC08-01 | `stock_source.py`, `stock.py`, `stock_routes.py`, `js/vercon/stock.js`; [worklog](../docs/worklog/SLICE-VC08-01-motor-stoc-si-balante.md) | **IMPLEMENTAT_LOCAL** | SI/rulaje/SF/fișă pe variantă/deținător, disponibil draft, N07–N09 în motor; 10 probe sintetice și fixture Chromium trecute. Fără MariaDB/deploy. Furnizor = proveniență explicită, fără FIFO |
| SLICE-VC08-02 | `depreciation.py`, `depreciation_source.py`, `depreciation_read.py`, `js/vercon/depreciation.js`; [worklog](../docs/worklog/SLICE-VC08-02-motor-amortizare.md) | **IMPLEMENTAT_LOCAL** | Lunile calendaristice/DF, rest ultima lună, sursele valorii lunare, transfer/casare, diagnostice și dialog MF. 11 probe sintetice pregătite, nerulate. Proiecție cu parametri curenți; cantitățile ambigue diagnosticate. Fără teste/browser/SQL/MariaDB |

Restul (9 subfelii) PLANIFICAT, plus VC02-05; VC04-05 este in lucru. VC05-04/05/07: cazurile neprobate (Oprește, eșec după parteneri, diferență la reconciliere) sunt ignorate la cererea operatorului (12.10.2026). VC05-01 a fost rulat pe tz_2025/tz_2026 (047_GR47, profilare); VC05-02, 03, 05, 06 si 07 au fost rulate de operator pe 000_DEMO (COMMIT confirmat); VC05-04, 08 si 09 sunt scrise si compilate, **neprobate**.

## Urmatorul pas

Actualizare 13.10.2026: **VC08-03 Materiale/Alimente IMPLEMENTAT_LOCAL, NERULAT**; vezi [worklog](../docs/worklog/SLICE-VC08-03-rapoarte-magazie-alimente.md). Generare ecran/PDF/Excel, SQL și antet/subsol per unitate în KbotAdmin, editor vizual de bază și infrastructură Excel comună în `PYTHON/reporting/excel_widths.py`. Rapoarte OI/MF amânate. Fără teste/build/browser/SQL sau paritate validată. VC08-04/05 rămân separat, iar VC08 nu este declarat încheiat. Referirea de mai jos la VC08-03 ca pas curent precedă această actualizare.

Continuarea curentă după VC08-02: **VC08-03 — catalogul și generarea rapoartelor incluse**. CSS-ul modular și regula de ~1000 linii/modul sunt în `PYTHON/AGENTS.md`. Verificările locale trecute aparțin CSS/VC08-01; VC08-02 este nerulat. Integrarea MariaDB rămâne nevalidată.

1. Nu exista raspunsuri cerute. Atribuirea fisierelor (folder, subunitate, tip, DC) o face operatorul in migrator, la import.
2. Fara dependente deschise: rularea preflight + probe pe o baza de test MariaDB (VC03-05), reader/profilare VC05-01 (doar citire), DDL VC03-01.

## Reproducere

```powershell
node VERCON\tools\inventar.js
powershell -NoProfile -ExecutionPolicy Bypass -File VERCON\tools\dump_schema.ps1
node VERCON\tools\dictionar.js
node VERCON\tools\schite.js
powershell -NoProfile -ExecutionPolicy Bypass -File VERCON\tools\schite_render.ps1
node VERCON\tools\mapare.js
```

Scripturile citesc doar `VERCON_ACCESS` (care este ignorat de Git); iesirile intermediare sunt in `VERCON/tools/out/`.

**Corectie 12.10.2026 — stocul pe cont:** un produs apartine unui cont si pe un document stau numai produsele contului lui (NIR, BC, BP); pagina ofera doar acele produse, serverul le refuza pe celelalte; BP are etichetele conturilor corectate (Cont de intrare / Cont primitor). Vezi worklog VC06-03 si VC07-02. Doar sintaxa verificata; nerulat.
