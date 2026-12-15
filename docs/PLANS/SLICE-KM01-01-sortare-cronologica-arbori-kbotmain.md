# SLICE-KM01-01 — Sortarea cronologică a arborilor din KBOT Main

## Comportament propus

În filele Istoric, Rezervări, Recepții, Plăți, Extrase, DDF, Ordonanțări și Note CAB, fiecare grup de noduri cu același părinte se afișează de la data cea mai recentă la cea mai veche. Regula se aplică atât nodurilor intermediare, cât și frunzelor, pentru toate lunile și toți anii. De exemplu, februarie 2026 apare înainte de ianuarie 2026, iar ianuarie 2026 înainte de decembrie 2025.

Excepțiile cerute sunt arborele principal al angajamentelor și E-Factura. Domeniul propus este cel al filelor găzduite în KBOT Main. Ferestrele separate lansate din aplicație, precum Istoric robot și Asocieri, necesită confirmarea domeniului dacă trebuie incluse.

## Implementare propusă

Refolosesc construcția existentă a fiecărui arbore. Pentru luni, ordonez pe cheia an–lună derivată din data sursă. Pentru zile și documente, ordonez pe câmpurile de dată, inclusiv ora acolo unde face parte din data afișată. Etichetele rămân cele afișate astăzi.

| Arbore | Chei de sortare propuse |
| --- | --- |
| Istoric | Luna și ziua din `DataFx`. |
| Rezervări | Luna și ziua de afișare a rezervării, cu regula existentă de grupare pentru rezervarea inițială. |
| Recepții | Luna și data recepției, apoi ora ultimului antet pentru recepțiile din aceeași zi. În «Instantanee neașezate», data instantaneului. |
| Plăți | Luna și ziua după data bancară când este disponibilă, cu data plății ca alternativă. |
| Extrase | Luna și ziua după datele folosite deja la grupare. Operațiunile folosesc data bancară, iar un antet fără operațiuni datate folosește data extrasului. |
| DDF | Luna și data reviziei (`DataRev`). |
| Ordonanțări | Luna și data ordonanțării (`DataOrd`). |
| Note CAB | Luna și data notei (`NoteDate`). |

Ordinea se aplică în construcția nodurilor, astfel încât să fie aceeași la încărcare, filtrare și reîmprospătare. Nodurile «Toate…» își păstrează poziția. Grupurile «Fără dată» vin după cele datate. Pentru date egale, folosesc o departajare vizibilă deja disponibilă, cum ar fi numărul documentului, sau păstrez ordinea de intrare dacă datele nu oferă o departajare relevantă.

Pentru vederile partajate, inclusiv `ExtrasePanel` și vederile DDF, Ordonanțări și Note CAB folosite și în Director, activez ordinea descrescătoare din KBOT Main. Modificarea vizează inserarea nodurilor și a frunzelor. Ordinea grilelor, calculele și alegerea documentului care primește o acțiune își păstrează regulile actuale.
