# Transport cadre în KBOT

**SLICE-SC01-02 · 7 decembrie 2026**

## Introducere date → Transport cadre

Fereastra WinForms folosește sesiunea KBOT și subunitatea din AVACONT. Arborele afișează lunile anului în ordine descrescătoare și grupurile de decont. În dreapta, `KBotNavList` comută între **Prezență** și **Deconturi**. Editorul se deschide din coloana **Fișă** sau cu **Adaugă**. Persoanele se caută după nume în nomenclatorul `Persoane` al instituției.

În **Prezență** se introduc zilele din program, prezența la unitate, concediul și suspendarea. Grila calculează celelalte absențe. În **Deconturi** se introduc segmentul, documentul, numărul de zile aferente și tipul de decont. Pot exista mai multe documente sau segmente pentru aceeași persoană. Suma se calculează în WinForms și se recalculează pe server la salvare. Butonul din dreapta nodului lunii oferă reîncărcarea și închiderea lunii. La închidere se consemnează hotărârea consiliului de administrație, iar luna devine disponibilă pentru consultare cu sumele și tarifele folosite.

Pentru o rută din alt județ sau care lipsește din catalog, operatorul alege **Introducere manuală** la **Sursa tarifului** și completează localitățile în **Ruta efectuată**, împreună cu documentul justificativ și valoarea lui. La autoturism completează și valoarea documentată a abonamentului de referință. **Catalog CJ Prahova** rămâne disponibil ca sursă pentru traseele publicate.

## Regula aplicată și regulamentul CJ Prahova

Dispoziția președintelui CJ Prahova nr. 194/23.01.2024 se aplică personalului aparatului de specialitate, administratorului public și personalului cabinetelor demnitarilor CJ. Pentru personalul didactic, calculul urmează art. 7 din normele HG 569/2015. Sunt comune evidența cererii și a documentelor, legătura cu pontajul și excluderea din decont a concediului și suspendării. Pentru autoturismul folosit de cadrele didactice, baza este abonamentul pentru ruta respectivă sau pentru o distanță similară, iar bonurile de carburant trebuie să acopere decontul calculat. Formula de 7,5 l/100 km din art. 7 alin. (3) al regulamentului CJ privește personalul CJ. [Regulamentul CJ Prahova](../../Surse/Regulament-decontare-cheltuieli-deplasare.pdf), [Normele HG 569/2015, art. 7](https://legislatie.juridice.ro/act/7716dacac18c)

Abonamentele și referința pentru autoturism se proporționează cu zilele eligibile raportate la zilele de bază justificate de operator pentru document. Pentru un abonament săptămânal, se introduc zilele aferente perioadei lui. Biletele se introduc la valoarea documentelor aferente zilelor efectiv eligibile, cu una dintre excepțiile din art. 7 alin. (3). Pentru tren alternativ se introduce și plafonul de clasa a II-a din transportul feroviar public. Eligibilitatea, actele și fundamentarea zilelor de bază sunt responsabilitatea instituției care aprobă decontul.

## Catalogul de tarife și instalare

Catalogul comun stochează grupă, traseu, stații, publicație și produs. Matricea inițială stochează prețuri în bani, iar o ediție ulterioară stochează valorile noi la pozițiile modificate. Se reutilizează stațiile și matricele identice. API-ul citește lista traseelor, apoi stațiile unui traseu ales și, la cerere, tariful unui singur segment. Decontul salvat păstrează valoarea, identificatorul matricei, ediția și referința la documentul tarifar. [Sursa CJ Prahova](https://cjph.ro/tarife-bilete-abonamente-lunare-si-abonamente-elevi/), [Catalogul de intrare](../../Surse/TRANSPORT/date-kbot/index.json)

**SLICE-SC01-03 · DDL în KBOTADMIN → Interogare pe SURSA**

1. Deschideți `SC01_02_01_catalog.sql` cu numele `SC01_03_NAVETA_CATALOG_COMUN`. Apăsați **Vezi (nu execută)**, apoi **Execută**. Cele patru tabele se creează direct în `AVACONT_COMUN`. Pentru acest fișier fluxul se încheie la **Execută**. Ecranul clasifică instrucțiunile `EXECUTE IMMEDIATE` ca date, deoarece verificarea structurii lui caută doar în `AVACONT_SURSA`. Tabelele comune se pot consulta în **Tabele → AVACONT_COMUN**. [SC01_02_01_catalog.sql](../../sql/AVACONT/IntroducereDate/TransportCadre/SC01_02_01_catalog.sql)
2. Deschideți `SC01_02_02_unitate.sql` cu numele `SC01_03_NAVETA_LUNI_SURSA`. Apăsați **Vezi (nu execută)**, apoi **Execută**. Selectați această interogare în istoric și apăsați **Sincronizează unitățile**. Se propagă tabela `NavetaCadre_Luni`. `Persoane` și configurația subunităților trebuie să existe deja pentru funcționarea modulului. [SC01_02_02_unitate.sql](../../sql/AVACONT/IntroducereDate/TransportCadre/SC01_02_02_unitate.sql)

**Încărcarea tarifelor prin SSH**

Încărcați publicările în `AVACONT_COMUN` în ordine cronologică, deoarece diferențele din noiembrie pot referi matricele din octombrie. [Octombrie 2026](../../sql/AVACONT/IntroducereDate/TransportCadre/Seed/SC01_02_Prahova_2026-10_r1.sql), [Noiembrie 2026](../../sql/AVACONT/IntroducereDate/TransportCadre/Seed/SC01_02_Prahova_2026-11_r1.sql)

Pentru o lună nouă, pregătiți fișierele în formatul `date-kbot`, păstrând lunile premergătoare în index pentru ca generatorul să poată folosi prețurile deja publicate. Generatorul scrie fișiere SQL și poate fi rulat fără conectare la MariaDB. Pentru o publicație corectată, indicați o revizie nouă prin `--revizie AAAA-LL=N` și păstrați în catalogul comun reviziile folosite de deconturile salvate. [Generatorul SQL](../../PYTHON/scripts/naveta_catalog_sql.py)
