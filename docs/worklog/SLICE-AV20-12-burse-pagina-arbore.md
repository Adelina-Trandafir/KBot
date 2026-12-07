# SLICE-AV20-12 - pagina «Burse» refacuta: arbore, clasificatie in combo cu grupuri, liste de sabloane, fara bara de stare (03.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §8 (schita paginii inlocuita de aceasta). Dupa [AV20-09](SLICE-AV20-09-burse-salvare.md) / [AV20-10](SLICE-AV20-10-burse-eliminare.md).
Cerere: Adelina, 03.12.2026 (schita lipita in chat); felia a ales-o ea («alege tu urmatorul AV liber» -> AV20-12 si AV20-13).

## Ce s-a facut

- **Structura** (`BursePage.Designer.vb` rescris): stanga sus **arbore** (`AdvancedTreeControl`: «Toate bursele» > luna/an > banca, fara label), dreapta sus **DGV beneficiari** (fara label, coloane procentuale, antet cu filtrare/sortare,
  «Banca» doar cat timp nu e aleasa o banca, «Luna» doar pe «Toate bursele», subsol cu suma si legenda «Total burse {luna/an} / {banca}»); un rand cu **«Clasificatia» + combo** (stanga) si cele doua bife
  **«OP / Beneficiar»** / **«Operatii / Beneficiar»** (dreapta); jos, **doua liste de sabloane** (o coloana, fara subsol, titlurile «Sabloane Evidentiere» / «Sabloane Plata») si **tabelele documentelor** ca la «Facturi si plati»
  («Numar O.P.», «Data O.P.», «Nota contabila», «Documente», «Explicatie O.P.», «Valoare», in plus coloanele optionale «Cod angajament» / «Cod indicator»). **Dispar**: bara de stare, toate label-urile de deasupra tabelelor, combo-ul de partener,
  codul client, IBAN-ul, codul de angajament si «Bifeaza dupa explicatie».
- **Arborele**: tooltip cu tabel pe fiecare nod (anul, luna, banca cu partenerul asociat si sumele); pe banca, buton la hover cu meniu, primul punct **«Partener asociat»** (AV20-13). Selectia nodului alege ce citeste tabelul:
  anul, luna sau banca. **«Salveaza» merge numai pe banca**; bifele exista numai pe banca.
- **Clasificatia**: acelasi combo cu grupuri ca la «Sabloane salarii» (`KBotComboBox` cu `KBotComboGroupedItem`, `GroupsStartCollapsed`): grupul = forma de invatamant (capitol.subcapitol, cu numele din `DefaClsfF`).
  **Ultima clasificatie folosita se tine** (`AppSettings.BurseClasificatie`, pe utilizator, si dupa repornire) si se ofera la deschidere.
- **Sabloanele**: liste ca la «Facturi si plati» (un clic alege, un clic pe cel ales scoate; un singur sablon de un fel se alege singur); tabelul ramane gol pana la alegerea sablonului.
- **Mesaje**: fara bara de stare. Avertismentele si erorile prin `KBotMessage`; ce era informativ (citirea, rezumatul salvarii, al scoaterii, al importului) s-a dus in `mesaje_operator.log`. Intrebarile (luna noua, parteneri noi, confirmarea scoaterii) raman.
- **Server** (`burse/burse.py`): `GET /api/avacont/burse/arbore` (luni cu bancile lor si partenerul asociat), `GET .../beneficiari` cu luna si banca optionale (fara luna: tot anul; randurile poarta luna si banca), `GET .../forme`. In `NoteC_burse.py`: cand banca are mai multe coduri
  de angajament si niciunul in vigoare, se accepta codul scris pe randul de plata. Clientul: `GetBurseArboreAsync`, `GetBurseBeneficiariAsync` (luna / banca optionale), `GetBurseFormeAsync`; scoase `GetBurseContextAsync` / `GetBurseBanciAsync` (nefolosite acum).

- **Iconita «Burse» in bara verticala** a ferestrei «Operatii contabile» (cerere Adelina, 03.12.2026): `Surse/ICONS/Burse.png` copiata ca resursa `burse` (`Resources/burse.png`, `Resources.resx`, `Resources.Designer.vb`), pusa pe elementul «Burse» din `OperatiiSabloaneForm.Designer.vb` (inainte folosea iconita cardului). Lunile din arbore sunt ordonate de la cea mai noua la cea mai veche.

- **Banca operata in intregime** (cerere Adelina, 03.12.2026): la alegerea ei in arbore pagina arata clasificatia folosita, sabloanele alese (marcate in liste), cele doua documente (nota, data, numar, valoare, ordine, beneficiar la modul C) si modul de lucru (cele doua bife), totul doar de citit. Serverul: `GET /api/avacont/burse/operatii` (`burse.py`); clientul: `GetBurseOperatiiAsync`, `BurseOperatie`; pagina: `ShowSavedAsync` / `LeaveViewing` in `BursePage.Salvare.vb`. O banca cu burse operate SI neoperate ramane in modul de operare (nu arata operatiile salvate).

## Fisiere atinse

Noi: nimic in afara de [AV20-13](SLICE-AV20-13-burse-partener-banca.md). Modificate: `BursePage.Designer.vb`, `BursePage.vb`, `BursePage.Salvare.vb`, `BursePage.Elimina.vb`, `BurseImportForm.vb` (rezumatul importului in log), `BurseInfo.vb`, `IBurseApi.vb`, `ApiClient.Burse.vb`,
`AppSettings.vb`, `burse.py`, `NoteC_burse.py`, ajutorul (`operatii.md`).

## Verificare

Build `KBot.App` (iesire in alt director, aplicatia rula si bloca `bin`): 0 erori, 0 avertismente; `py_compile` pe serverul atins. **NERULAT, NEVAZUT PE ECRAN**: arborele, tooltip-urile, combo-ul cu grupuri, coloanele procentuale, ascunderea coloanelor si
casetele de bifat pe un grid fara `ReadOnlyGrid` nu au fost deschise; serverul nu e publicat.

## Ramas / de stiut

- **Ajutor**: sectiunea `Burse` rescrisa, etichetata `AV20-12, AV20-13`; sub-felia de ajutor este **0000-206** (data de Adelina, 03.12.2026), vezi [0000-206](SLICE-0000-206-ajutor-burse-pagina.md). Fara capturi.
- Coloana «Luna» pe «Toate bursele» nu era in schita; am pus-o ca sa se vada luna fiecarui rand cand randurile vin din mai multe luni.
- Fereastra de import are inca propria linie de indicatii (nu e pagina).
- Numarul provizoriu al ordinului se vede numai cand banca are partener asociat (il da serverul pe partener).
- Controlul comun pentru «Facturi si plati» + «Burse» (liste de sabloane, tabelul de plata) nu s-a facut: ar atinge pagina «Facturi si plati»; propus ca felie separata dupa ce ambele sunt probate.
