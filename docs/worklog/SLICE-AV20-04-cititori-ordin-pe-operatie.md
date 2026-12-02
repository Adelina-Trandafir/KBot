# SLICE-AV20-04 — locurile din server care citeau ordinul dupa operatie (02.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §4 (ultima fraza: «se revad locurile care citesc ordinul dupa operatie»). Continuarea lui [AV20-03](SLICE-AV20-03-burse-tabele.md),
dupa ce `UK_TZ_OPuri_Oper` a devenit index simplu. Sub-felie data de Adelina in continuarea lui AV20 (02.12.2026).

## Ce s-a facut

Cu mai multe ordine pe o operatie de plata, un `JOIN TZ_OPuri ON IdOper` dubla randul operatiei, iar o stergere a unui ordin ar fi sters operatia de sub celelalte.

- `routes/avacont/modificare_date/operatii/citire.py` (`SQL_OPERATII`, citit de lista, de stergere si de salarii): ordinul se leaga prin **primul** ordin al operatiei
  (`MIN(IdOP)`), deci un rand pe operatie ca pana acum; coloana noua `NrOrdine` numara ordinele operatiei.
- `NoteC_reguli.motiv_stergere`: o plata cu mai mult de un ordin nu se sterge din «Modificare operatii» / salarii («Plata are N ordine de plata (burse) si nu se
  sterge de aici»); se va sterge din pagina Burse (plan §9 pasul 4).
- `NoteC_plati.sterge_plata`: aceeasi regula si pe server (`PlatiEroare`, cod `PLATA_CU_MAI_MULTE_ORDINE`), ca o stergere pe alta cale sa nu ajunga la o eroare de cheie straina.
- `NoteC_editor.py`: ordinul operatiei se citeste cu `ORDER BY IdOP LIMIT 1` (determinist pentru `stare`); orice ordin inchide editorul, ca pana acum.
- `routes/admin_cli/facturi_plati_cui.py` (comanda de citire KBotAdmin): ordinul vine dintr-o grupare pe operatie (`MIN(NrOP)`), ca plata sa nu apara de mai multe ori.

Verificate si lasate neschimbate: `NoteC_contari_calcul.py` si `facturi_plati.py` (leaga dupa `IdOP`, nu dupa operatie), `NoteC_editor.py` linia cu `EXISTS ... p.IdOper = o.IdOper` (doar existenta).

## Fisiere atinse

`PYTHON/routes/avacont/modificare_date/operatii/citire.py`, `PYTHON/routes/avacont/introducere_date/operatii/NoteC_reguli.py`, `NoteC_plati.py`, `NoteC_editor.py`,
`PYTHON/routes/admin_cli/facturi_plati_cui.py`, acest worklog, statusul.

## Verificare

- `py_compile` pe cele cinci fisiere: fara erori. Fara teste scrise sau rulate; nimic rulat pe baza de date; server nepublicat; nevazut pe ecran.

## Ramas / de stiut

- `NrOP`, `DataOP`, `IdOPME` si «confirmat prin extras» din lista arata **primul** ordin al operatiei; pentru o plata de burse lista nu arata toate ordinele (ea nu se sterge de acolo oricum).
- Blocarea unei plati cu mai multe ordine (OPME / extras de cont) pe fiecare ordin se hotaraste la pasul de salvare / stergere din Burse.
- Server de impins de mana. Nicio schimbare vizibila afara de cele doua mesaje de refuz, care apar doar pentru plati de burse (inexistente inca): fara ajutor.
