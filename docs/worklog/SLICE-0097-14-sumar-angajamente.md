# SLICE-0097-14 — «Sumar Angajamente»: istoricul listei angajamentelor active din FOREXE, comparat cu K-BOT

Cererea operatorului (04.12.2026). Plan: `docs/PLANS/PLAN_SUMAR_ANGAJAMENTE.md`.

## What changed and why

Un buton nou în **ribbon**, fila «Angajamente», grupul «Navigare», lângă «Lista angajamentelor» (cheia `sumar_angajamente`), care deschide «Sumar Angajamente» ca pagină a ferestrei principale (`SumarAngajamentePage` găzduiește vederea `SumarAngajamenteView`; nu e fereastră separată). Nu depinde de angajamentul ales în arbore. *(Prima variantă, o intrare în bara din stânga a shell-ului, a fost greșită și scoasă în aceeași zi. A doua variantă arăta doar ultimul Excel, fără păstrare: respinsă de operator, lista trebuie să aibă istoric.)*

- **Robotul** (`adlop - Sumar Angajamente.wfl`, rulat ca sarcină a cozii robotului după FIECARE conectare reușită, înaintea actualizării automate): apasă linkul «Afișare informații complete angajamente active» (după text, fragmente fără diacritice), apoi «Export XLS»; fișierul se salvează în `<AppDir>\Downloads\SumarAngajamente\informatii_complete_angajamente_active.xlsx` (fișierul vechi se șterge înainte).
- **Aplicația** citește fișierul direct (`XlsxReader`) și trimite liniile serverului, **și când pagina nu e deschisă**; verifică întâi forma (anteturile de pe rândurile 1-2), altfel refuză cu un mesaj, nu citește coloane greșite. Un eșec la citire / păstrare se spune operatorului (o versiune nepăstrată e o gaură în istoric).
- **Serverul, istoric** (`sumar_angajamente_versiuni.py`; tabele `FX_SumarAng_Versiuni` + `FX_SumarAng_Linii`, `sql/0097_14_sumar_angajamente_versiuni.sql`): lista primită se compară cu ultima versiune (amprentă SHA-256 a conținutului sortat). Identică → nicio versiune nouă, doar `UltimaVerificare` a ultimei se mută. Diferită (linie adăugată, scoasă sau cu alte cifre / texte) → versiune nouă (`NrVersiune` + 1, fără goluri) cu toate liniile și cu numărul de linii adăugate / scoase / modificate. Ultima versiune se blochează (`FOR UPDATE`) în tranzacție. Un text mai lung decât coloana sau aceeași pereche de două ori se refuză (400), nu se taie.
- **Serverul, K-BOT azi** (`POST /api/forexe/sumar-angajamente`, doar citire): per (angajament, indicator), bugetul clasificației azi (ultima variantă + rectificările, `budget_on_day`) și sumele de rezervări / recepții / plăți ale «Sumar».
- **Pagina**: în stânga un arbore (panou redimensionabil) cu versiunile, cea curentă îngroșată, tooltip cu data, ultima verificare, numărul de linii și ce s-a schimbat față de precedenta; în dreapta liniile versiunii alese. Pe **versiunea curentă**: semn «Buget», semn «Oper.», butonul «Sincronizează» pe rând (descărcarea completă a angajamentului prin coada robotului), «Descarcă din nou» sus. Pe o **versiune veche** doar partea FOREXE (coloanele K-BOT, semnele și butonul sunt ascunse): K-BOT-ul de azi nu spune nimic despre ziua aceea. După o păstrare, arborele se citește din nou; cine privește o versiune veche rămâne pe ea.
- Semnele sunt desenate din paleta temei (eroare / avertisment); nicio culoare scrisă în cod.

## Files touched

`sql/0097_14_sumar_angajamente_versiuni.sql` (nou); `PYTHON/routes/forexe/sumar_angajamente.py` (nou), `sumar_angajamente_versiuni.py` (nou), `__init__.py`;
`src/KBot.Domain/SumarAngajamente.vb` (nou); `src/KBot.Api/ISumarAngajamenteApi.vb`, `ApiClient.SumarAngajamente.vb`, `ApiClient.SumarAngajamenteVersiuni.vb` (noi);
`src/KBot.Forexe/Workflows/adlop - Sumar Angajamente.wfl` (nou), `WorkflowCatalog.vb`, `JobBuilder.vb`, `KBot.Forexe.vbproj`;
`src/KBot.App/Forexe/Robot/ForexeController.vb`;
`src/KBot.App/KBotForm/Views/SumarAngajamenteView.vb` + `.Designer.vb`, `SumarAngajamentePage.vb` + `.Designer.vb`, `SumarAngajamenteExcel.vb`, `SumarAngajamenteCompare.vb` (noi);
`src/KBot.App/KBotForm/Robot/KbotForm.SumarAngajamente.vb` (nou), `KbotForm.Parallel.vb`, `Documents/KbotForm.Machete.vb`, `Avacont/AvacontMain.Designer.vb` + `AvacontMain.vb` (butonul), `KBot.App.vbproj`;
FileVersion: KBot.Forexe 1.0.27.0 → 1.0.28.0, KBot.Api 1.0.33.0 → 1.0.34.0, KBot.Domain 1.2.23.0 → 1.2.24.0 (KBot.App: la publicare, prin `push-update.ps1`).

## Test results

`dotnet build src\KBot.App\KBot.App.vbproj` (ieșire într-un folder separat, aplicația rulând): **0 avertismente, 0 erori**. `py_compile` pe ambele rute: curat. Nimic rulat (aplicație, FOREXE, server, bază de date); fără teste scrise.

## Unverified / deferred

- **Tabelele nu sunt create și serverul nu e deployat** (operatorul le pune de mână, `sql/0097_14_...sql` pe fiecare bază de unitate și pe `AVACONT_SURSA`, apoi serverul). Până atunci pagina spune că istoricul nu poate fi păstrat (409 cu numele fișierului). Rutele de istoric nu au fost rulate pe baza reală: tranzacția, blocarea ultimei versiuni și numărarea diferențelor sunt citite, nu probate.
- **Nerulat pe FOREXE**: selectorul linkului (`a:has-text('informa'):has-text('complete'):has-text('angajamente active')`) și al butonului (`button[name='download']:has-text('Export XLS')`), plus acțiunea `Download` cu `saveFolder` dintr-o variabilă, nu au fost văzute pe pagina reală.
- **Ce înseamnă «s-a modificat»** (decis aici, de confirmat): orice diferență de pe o linie (text sau sumă la bani) sau o linie în plus / în minus; numărul de ordine din Excel nu se compară. Schimbările dintre două conectări apar la prima conectare următoare.
- **Maparea cifrelor** (de confirmat cu operatorul): rezervări = «Credit bugetar rezervat definitiv — An curent»; recepții = ani precedenți + an curent; plăți = Trezor + Non-Trezor, ani precedenți + an curent; comparate cu sumele din «Sumar» (nefiltrate pe an).
- Un angajament care lipsește din K-BOT apare cu semnul «Oper.», fără buton activ (întâi «Descarcă angajamente NOI»).
- Nu am verificat pe ecran înfățișarea (arbore, semne, lățimi de coloane, butonul din ribbon, pagina).
- **Înregistrarea în registrul de deployment** (făcută o dată, cu 28 de fișiere) este **depășită**: fișierele s-au schimbat și au apărut fișiere noi (`sql/0097_14_...`, `sumar_angajamente_versiuni.py`, `ApiClient.SumarAngajamenteVersiuni.vb`); se refac după proba operatorului.
- **Ajutor**: în `0000-208` (subiect `contabil/vederi/sumar-angajamente.md`, număr dat de operator); captura `sumar-angajamente` de făcut.
- Nicio operațiune git.
