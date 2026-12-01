# SLICE-AV03-03 - serverul statului de salarii

Data: 29.11.2026. Cerere: «AV03-03 hai sa ne ocupam de asta», apoi «NU SCRII NIMIC PANA NU IMI ARATI DACA SCHIMBI CEVA FATA
DE ACCESS» si, dupa lista diferentelor, «Da, incepe». Doar server: nicio fereastra, niciun script de baza.

## Hotararile operatorului (29.11.2026)
Regula de baza: **ca in Access**; difera numai ce urmeaza. Ele inlocuiesc A2 si A3 din fisa.

- Cont: cel impartit pe clasificatie (cum cere contul de baza); daca nu exista, cel simplu (fara ClsfF si ClsfE); daca nici
  el, eroare pe rand, celelalte randuri merg. Treapta Access «doar cu forma» nu se foloseste la conturile care cer si ClsfE.
  Cont inactiv = lipsa.
- Partenerii se copiaza din sablon si raman exact asa; nimic nu se schimba fara ca utilizatorul sa stie.
- Statul nou se filtreaza ca statul existent (clasificatia exista pe forma, articolul are cel putin un PC).
- Calculul sta doar pe server. Legaturile vin din sablon (IDS, IDLVA). Contul se foloseste numai ca sa se stie care PC fara VA
  este «de rest» (debitul lui = creditul ANG, cu partenerul); celelalte PC fara VA se scriu de mana.
- PC de rest = ANG - VA - PN, si cand se scrie ANG. Se atinge doar articolul curent.
- PN: suma intra in toate randurile PN si conteaza o data; peste ANG - VA: mesajul Access si 0 pe toate.
- Orice PC se poate scrie peste, cu avertisment.
- ANG fara VA are obligatoriu exact un PC (altfel eroare pe articol).
- ANG cu suma fara nicio linie cu suma pe clasificatia lui: nu se salveaza, fara mesaj (ca in Access).
- La modificare explicatia se salveaza. Stat / sablon / operatii schimbate intre timp: refuz cu mesaj.
- Rand cu mai multe operatii: nu se schimba, nici prin calcul.
- Rand cu o operatie si alta suma: operatia primeste suma randului, dupa confirmare (si pe randuri neatinse, ca in Access).
  Comparatia: cu 2 zecimale la ban, altfel rotunjit la leu.
- Rand golit sau scris cu 0 (ANG, VA, PC, PN): operatia se sterge, cu intrebare (Access intreba doar la golirea unui VA).
  ANG ramas fara linii: se sterge si operatia lui, cu aceeasi intrebare.
- Intrebarile despre operatii se pun la schimbarea randului (raspunsul calculului), nu la salvare.
- Luna / an inchis, operatie platita sau cu ordonantare: se refuza toata salvarea.
- Se sterg doar documentele goale ale statului; nota ramasa goala ramane.
- Jurnal de operatiuni: cerut; il face operatorul in alta sesiune.
- Formularul cu un singur rand «plata numerar» in loc de grila PN: idee, nu se face acum.

## Ce s-a scris
- NOU `PYTHON/routes/avacont/introducere_date/salarii/`: `stat.py` (rutele), `stat_model.py`, `stat_incarcare.py`,
  `stat_calcul.py`, `stat_intrebari.py`, `stat_salvare.py`, `__init__.py`.
- NOU `PYTHON/routes/avacont/introducere_date/operatii/NoteC_salarii.py` (verificarea, modificarea si stergerea operatiilor
  randurilor, documentele goale ale statului); exportate din `NoteC.py`.
- `PYTHON/routes/avacont/__init__.py`: rutele noi inregistrate.
- Rutele: `GET /api/avacont/salarii/context`, `GET .../salarii/stat`, `POST .../salarii/stat/calculeaza`,
  `POST .../salarii/stat/salveaza` (formele cererilor: capul fisierului `stat.py`).
- Randurile se modifica pe loc (numerele raman). Un rand se numeste dupa sablon: `A<IDS>` (ANG), `L<IDL>` (linie).

## Impuse de tabele (spuse operatorului)
- VA / PC / PN cu suma si ANG gol: refuz (linia are nevoie de randul ANG).
- Doua PC pe aceeasi VA in sablon: eroare pe rand (cheie unica pe `IDLVA`).
- PC golit care are plati EDUSAL: refuz.
- Cont negasit: randul nu poate primi suma.

## De stiut la AV03-04 (fereastra)
- Cererile de calcul si salvare trimit toate randurile si `versiune` din incarcare.
- Raspunsul calculului poate avea `intrebare` + `confirmari`: fereastra intreaba pe loc; «Nu» = pastreaza sumele vechi si
  arunca raspunsul; «Da» = aplica sumele, tine codurile si le trimite la salvare.
- Salvarea raspunde `CONFIRMARE` numai pentru operatii despre care nu s-a intrebat (rand neatins a carui operatie are alta
  suma).
- Regula Access a explicatiei statului (cel mult 8 caractere, litere mari, implicit «SALARII»; fereastra `LA_STAT`) tine de
  fereastra; serverul primeste 1..100 (marimea coloanei).
- Totalurile articolului (`va` fara CM, `plati`, `diferit`) vin de la server.
- Dupa salvare statul se reincarca.

## Alegeri facute in cod, de confirmat
- Doua clasificatii identice pentru acelasi an si sursa (date stricate): eroare pe articol.
- O operatie cu mai multe linii de debit / credit careia i s-ar schimba suma: refuz (operatiile de salarii au cate una).
- Randurile din articolele neatinse nu se rescriu si operatiile lor nu se sterg (Access le stergea la un rand gol).

## Verificare
- Doar sintaxa (`ast.parse`, `PYTHON\.venv`) si importuri nefolosite. Nimic rulat: nici serverul, nici rutele, nicio baza.
- Datele citite pentru hotarari: copii ale `baza2026_ISJ.accdb` / `baza2026_LOCAL.accdb` si `Avacont.accdb` (mesaje).

## Neverificat / deschis
- Randul neatins cu alta suma decat operatia se intreaba la salvare (nu are schimbare de rand). Refuzul pentru luna inchisa /
  plata / ordonantare ramane la salvare.
- Rutele nu au client in K-BOT (AV03-04). Fisierele nu sunt puse pe server.
- Verificarea «un singur PC la ANG fara VA» exista doar la stat; editorul sablonului nu o face (alta felie).
- Fara ajutor: nimic vizibil utilizatorului. Nimic salvat in git.
