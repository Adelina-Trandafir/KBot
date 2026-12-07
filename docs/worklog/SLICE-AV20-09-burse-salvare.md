# SLICE-AV20-09 - salvarea burselor: evidentiere, plata, ordine de plata (03.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §1.2, §5, §7, §8, §9 pasul 3. Dupa [AV20-08](SLICE-AV20-08-pagina-burse.md). Cerere: Adelina, 03.12.2026 («fa-le pe toate»: pasii 3, 4 si 5);
felia data de ea. AV20-02..08 au fost rulate si testate de ea in aceeasi zi (statusul lor e pus in consecinta).

## Ce s-a facut

- **Server, scrierea** (`PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse.py`, in familia `NoteC_*`): `salveaza_burse` inregistreaza, intr-o singura tranzactie (`NoteC.salvare`), evidentierea si plata IMPREUNA (niciodata una singura),
  pe bursele bifate si neoperate ale unei banci si luni. Trei moduri (doua bife ale paginii):
  **A** un OP pe contul bancii (partener si cont = banca); **B** (implicit) cate un OP pe bursa, toate pe aceeasi operatie de plata (partenerul notelor = banca, ordinul poarta titularul);
  **C** cate o evidentiere + o plata + un OP pe bursa, pe partenerul titularului; titularii fara partener in unitate primesc unul nou (`Tip 3`, CNP ca cod fiscal, persoana si contul ei), **dupa ce operatorul a spus «Da»**
  (cod de confirmare `PARTENERI_NOI`, la fel ca `LUNA_NOUA`; nu se scrie nimic pana atunci).
  Operatiile si documentele au `Tip` / `Fel` **EB** (evidentiere, document «EV. BURSE») si **PB** (plata, document «OP» cu numarul primului ordin). Legaturile se scriu in `TZ_BurseOper` (E / P) si `TZ_BurseOpuri`;
  alocarile in `TZ_PlatiFacturi` pe fiecare ordin (`aloca_pe_operatii`, evidenta = IdEvidentiere). Datele: anul de lucru, nu in luna inchisa, avertisment «luna noua».
  Textul ordinului: ASCII, fara virgula, 1..75 (`text_op`): in A textul randului de plata, in B si C explicatia fiecarei burse (fara explicatie: «Virament burse»).
  La salvare banca isi tine partenerul ales si modul (A = `Conventie`) pentru luna urmatoare (D4).
- **Server, ruta** (`burse/burse_salvare.py`, inregistrata in `avacont/__init__.py`): `POST /api/avacont/burse/salveaza`; un 409 `CONFIRMARE` poarta codul avertismentului in `confirmare`.
- **Client**: `KBot.Domain/.../Burse/BurseSalvare.vb` (cererea si rezultatul), `IBurseApi` / `ApiClient.BurseSalvare.vb` (`SalveazaBurseAsync`, `BurseConfirmareException` cu codul avertismentului; contextul si contul bancii refolosesc
  rutele «Facturi si plati»).
- **Pagina** (`BursePage.Designer.vb` rescris, `BursePage.Salvare.vb` nou): sus clasificatia, partenerul bancii, codul client, contul si codul de angajament; la beneficiari casete de bifat (toate bifate la alegerea bancii), cele doua
  bife «OP pe beneficiar» / «Operatii pe beneficiar», «Bifeaza dupa explicatie»; jos «Document evidentiere» si «Document plata» cu sabloanele clasificatiei (un singur sablon de un fel se alege singur). Numarul documentului porneste de la luna;
  numarul ordinului este provizoriu pana la salvare. «Salveaza» / «Renunta» din ribbon (`OperatiiRibbon`), cu mesajul de dupa salvare (numarul sau numerele ordinelor, partenerii noi).
- **«Parteneri interni» / «Beneficiari burse»** din fereastra «Parteneri» (plan §5.2, ceruta pentru acest pas): **existau deja** (AV19-01); nu s-a schimbat nimic.
- **Hotarari ale lui Adelina, 03.12.2026**: contul unitatii vine din macheta de conturi / unitate; BIC apare numai pe raport, din `AVACONT_COMUN.BIC`.

## Fisiere atinse

Noi: `NoteC_burse.py`, `burse/burse_salvare.py`, `BurseSalvare.vb`, `ApiClient.BurseSalvare.vb`, `BursePage.Salvare.vb`. Modificate: `NoteC.py` (importa familia), `avacont/__init__.py`, `IBurseApi.vb`, `BursePage.vb`, `BursePage.Designer.vb`,
`BursePage.Ribbon.vb`, `KBot.App.vbproj`, `OperatiiRibbon.vb`, ajutorul (vezi [0000-205](SLICE-0000-205-ajutor-burse-salvare.md)).

## Verificare

- `dotnet build src/KBot.App/KBot.App.vbproj`: 0 erori, 0 avertismente. `py_compile` pe fisierele de server atinse.
- **NERULAT, NEVAZUT PE ECRAN**: serverul nu a fost pornit si nu s-a facut nicio salvare reala; pagina nu a fost deschisa. Fara teste (regula proiectului).

## Ramas / de stiut

- **`ContUnitate` si `bBIC` raman goale pe ordin**, ca in toate celelalte fluxuri (`Contari`, `Facturi si plati`): nu am gasit unde tine macheta de conturi a unitatii pe care ai amintit-o; spune-mi unde, si o leg (la fel pentru BIC pe raport).
- **Codurile de angajament nu se tin minte** pe partener + clasificatie (plan §1.2.8): se iau din configurarea partenerului sau se scriu pe randul de plata, pentru plata respectiva.
- **Modul B**: partenerul titularului din ordin se CAUTA dupa CNP (nu se creeaza); daca nu exista, `TZ_OPuri.IdPartener` ramane gol, iar numele, CNP-ul si IBAN-ul titularului sunt scrise pe ordin.
- Codul unui partener nou: urmatorul cod numeric scurt liber (regula ferestrei de furnizori), minim trei cifre.
- OPME / tiparirea OP / XML: ramase (plan §3). Fisiere Excel cu structura necunoscuta (D12): ramase.
