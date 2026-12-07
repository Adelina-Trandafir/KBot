# Transport cadre în KBOT

**SLICE-SC01-02, actualizat cu SC01-04 … SC01-06 · 7 decembrie 2026**

## Introducere date → Transport cadre

Fereastră popup cu maximizare, pe sesiunea KBOT și subunitatea din AVACONT. Arborele afișează lunile anului în ordine descrescătoare și grupurile de decont. În dreapta, `KBotNavList` comută între **Prezență** și **Deconturi**. Editorul se deschide din coloana **Fișă** sau cu **Adaugă**; ștergerea se face din coloana de ștergere a tabelului. Persoanele se caută după nume în nomenclatorul `Persoane` (lista arată și CNP-ul); cine lipsește se adaugă cu **Persoană nouă** din ribbon. Operatorului i se arată numai avertismente și erori.

În **Prezență** se introduc zilele din program, prezența la unitate, concediul și suspendarea. În **Deconturi** se introduc segmentul, documentul, numărul de zile aferente, tipul de decont și, la abonamente, dacă este lunar sau săptămânal. Suma se calculează în WinForms și se recalculează pe server la salvare. La închiderea lunii se consemnează hotărârea consiliului de administrație, iar luna rămâne pentru consultare.

Pentru o rută din alt județ sau care lipsește din catalog, operatorul alege **Introducere manuală** și completează localitățile, documentul justificativ și valoarea lui; la autoturism și valoarea documentată a abonamentului de referință.

## Reguli

- Pe om și lună: un singur abonament lunar sau decont cu autoturismul. Abonamentele săptămânale pot fi mai multe.
- Un decont legat de operații contabile, de un ordin de plată sau de un extras nu se modifică și nu se șterge. Pontajul se poate schimba, cu recalculare confirmată, numai cât persoana nu are un astfel de decont.
- Autoturism cu abonament săptămânal din catalog: suma = prețul abonamentului × zilele de navetă / zilele produsului.

## Regula aplicată și regulamentul CJ Prahova

Dispoziția președintelui CJ Prahova nr. 194/23.01.2024 se aplică personalului aparatului de specialitate, administratorului public și personalului cabinetelor demnitarilor CJ. Pentru personalul didactic, calculul urmează art. 7 din normele HG 569/2015. Sunt comune evidența cererii și a documentelor, legătura cu pontajul și excluderea din decont a concediului și suspendării. Pentru autoturismul folosit de cadrele didactice, baza este abonamentul pentru ruta respectivă sau pentru o distanță similară, iar bonurile de carburant trebuie să acopere decontul calculat. Formula de 7,5 l/100 km din art. 7 alin. (3) al regulamentului CJ privește personalul CJ. [Regulamentul CJ Prahova](../../Surse/Regulament-decontare-cheltuieli-deplasare.pdf), [Normele HG 569/2015, art. 7](https://legislatie.juridice.ro/act/7716dacac18c)

Abonamentele și referința pentru autoturism se proporționează cu zilele eligibile raportate la zilele de bază justificate de operator pentru document. Biletele se introduc la valoarea documentelor aferente zilelor efectiv eligibile, cu una dintre excepțiile din art. 7 alin. (3). Pentru tren alternativ se introduce și plafonul de clasa a II-a din transportul feroviar public. Eligibilitatea, actele și fundamentarea zilelor de bază sunt responsabilitatea instituției care aprobă decontul.

## Catalogul de tarife și instalare

Catalogul comun stochează grupă, traseu, stații, publicație și produs. Matricea inițială stochează prețuri în bani, iar o ediție ulterioară stochează valorile noi la pozițiile modificate. Se reutilizează stațiile și matricele identice. [Sursa CJ Prahova](https://cjph.ro/tarife-bilete-abonamente-lunare-si-abonamente-elevi/), [Catalogul de intrare](../../Surse/TRANSPORT/date-kbot/index.json)

Ordinea de instalare:

1. [SC01_04_01_catalog_comun.sql](../../sql/AVACONT/IntroducereDate/TransportCadre/SC01_04_01_catalog_comun.sql) pe `AVACONT_COMUN` (nu prin «Interogare pe SURSA»).
2. Tarifele, în ordine cronologică: [Octombrie 2026](../../sql/AVACONT/IntroducereDate/TransportCadre/Seed/SC01_02_Prahova_2026-10_r1.sql), [Noiembrie 2026](../../sql/AVACONT/IntroducereDate/TransportCadre/Seed/SC01_02_Prahova_2026-11_r1.sql).
3. [SC01_04_02_unitate.sql](../../sql/AVACONT/IntroducereDate/TransportCadre/SC01_04_02_unitate.sql) din KBotAdmin «Interogări unice», «TOATE BAZELE».
4. Publicarea serverului, apoi aplicația.

Pentru o lună nouă, pregătiți fișierele în formatul `date-kbot`, păstrând lunile premergătoare în index pentru ca generatorul să poată folosi prețurile deja publicate. Generatorul scrie fișiere SQL și poate fi rulat fără conectare la MariaDB. Pentru o publicație corectată, indicați o revizie nouă prin `--revizie AAAA-LL=N`. [Generatorul SQL](../../PYTHON/scripts/naveta_catalog_sql.py)
