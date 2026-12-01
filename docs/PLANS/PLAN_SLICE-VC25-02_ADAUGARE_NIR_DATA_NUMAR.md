# SLICE-VC25-02 — Data și numărul la Adăugare NIR

## Comportamentul cerut

1. La deschiderea formularului, **Data facturii** și **Data NIR** sunt completate automat, ca acum. Operatorul selectează furnizorul și introduce numărul facturii.
2. Când operatorul schimbă **Data facturii**, **Data NIR** preia aceeași dată. Formularul cere automat o propunere de număr pentru data rezultată.
3. Când operatorul schimbă direct **Data NIR**, **Data facturii** își păstrează valoarea. **Data NIR** trebuie să fie egală cu sau ulterioară datei facturii. Dacă data este admisă, formularul cere automat o propunere de număr pentru ea.

## Propunerea numărului după schimbarea datei

Se folosește seria existentă a subunității și gestiunii pentru anul datei NIR. La fiecare schimbare admisă de dată, formularul înlocuiește perechea curentă număr–subnumăr cu propunerea primită de la server.

| Situație | Număr propus |
| --- | --- |
| Există documente la o dată ulterioară și încape un întreg liber în interval | Următorul întreg liber |
| Există documente la o dată ulterioară, intervalul nu mai are un întreg liber și există loc pentru un subnumăr | Următorul număr liber cu subnumăr. Formularul îl completează automat, fără eroare de interval. |
| Nu există documente la o dată ulterioară | Ultimul număr întreg din serie plus unu, cu subnumărul zero. Pentru o serie goală, numărul 1. |

Între **272** și **273**, propunerea poate fi **272,1**, dacă este următoarea poziție liberă. Dacă între **272** și **274** este liber **273**, propunerea este **273**.

## Implementare propusă

1. În `docs.js`, limităm aceste reguli la modul **Adăugare NIR**. Refolosim sincronizarea existentă dinspre **Data facturii** spre **Data NIR**. La schimbarea directă a datei NIR, verificăm limita față de data facturii înainte de a cere numărul.
2. În `document-number.js`, refolosim cererea de propunere `/number` și completarea perechii număr–subnumăr. La schimbarea datei, cererea pleacă fără numărul anterior și cu subnumărul zero. Răspunsul se aplică numai dacă aparține datei curente din ciornă.
3. În `receipt_number.py`, refolosim seria, limitele cronologice și căutarea după perechea număr–subnumăr. Adaptăm propunerea pentru **Adăugare NIR** ca să aleagă un întreg liber înaintea unui subnumăr și să folosească ultimul întreg plus unu la capătul seriei. Validarea ciornei și salvarea folosesc data rezultată. Pe traseul de adăugare, serverul aplică și regula **Data NIR ≥ Data facturii**.

Planul acoperă schimbările de dată și propunerea de număr din formularul **Adăugare NIR**.
