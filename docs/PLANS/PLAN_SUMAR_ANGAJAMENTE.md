# PLAN — «Sumar Angajamente» (slice 0097-14)

Cererea operatorului (04.12.2026): o pagină nouă, **«Sumar Angajamente»**, cu situația angajamentelor active,
obținută automat la conectare, care **păstrează istoricul**: un arbore în stânga cu **versiunile**, iar versiunea nouă apare
**doar când s-a schimbat ceva** față de ultima (o verificare fără nicio schimbare NU ridică versiunea).

## Ce face

1. **La conectare** (după fiecare conectare reușită la FOREXE, indiferent de setarea de actualizare automată), robotul:
   - apasă linkul din bara laterală «Afișare informații complete angajamente active» (găsit **după text**, nu după `id`: id-ul se schimbă);
   - apasă «Export XLS» (`button[name=download]`), care salvează `informatii_complete_angajamente_active.xlsx` în
     `<AppDir>\Downloads\SumarAngajamente`.
2. **Aplicația citește fișierul direct** (`XlsxReader`, fără Python) și trimite liniile serverului **chiar dacă pagina nu e deschisă**
   (istoricul nu are voie să aibă goluri).
3. **Serverul păstrează versiuni** (`FX_SumarAng_Versiuni` + `FX_SumarAng_Linii`): compară lista primită cu ultima versiune;
   - **identică** → nicio versiune nouă; doar `UltimaVerificare` a ultimei versiuni se mută la acum;
   - **diferită** (o linie în plus, o linie în minus, orice cifră sau text schimbat pe o linie) → versiune nouă (`NrVersiune` + 1) cu **toate** liniile,
     plus câte linii a adăugat / scos / modificat față de precedenta.
4. **Pagina**: în stânga un arbore cu versiunile (cea mai nouă prima, îngroșată = curentă), un panou redimensionabil; în dreapta liniile versiunii alese
   (la deschidere: cea curentă).
   - **Pe versiunea curentă** liniile sunt puse lângă K-BOT: semn «Buget» (credit bugetar FOREXE ≠ bugetul K-BOT al clasificației: **ultima variantă +
     rectificările**, `budget_on_day`, la data de azi), semn «Oper.» (rezervări / recepții / plăți diferă), ambele cu tooltip, și butonul «Sincronizează»
     pe rând (activ doar la «Oper.» și doar dacă angajamentul există în K-BOT: descărcarea completă a angajamentului prin coada robotului, ca iconița nodului).
   - **Pe o versiune veche** se vede doar ce raporta FOREXE atunci; K-BOT-ul de azi nu spune nimic despre ziua aceea, deci nu se compară nimic
     (coloanele K-BOT, semnele și butonul sunt ascunse).

## Ce se compară cu ce (decizii de citit înainte de a schimba)

### Între versiuni (ce înseamnă «s-a modificat»)

O linie = perechea (`Cod angajament`, `Indicator angajament`), fără deosebire de litere. Două liste sunt la fel când au aceleași perechi și, pe
fiecare pereche, aceleași texte și aceleași sume (la bani). Se păstrează: descriere, cod indicator, denumire indicator, program, sector, sursă,
cele două date (ca text), stare, credit bugetar, rezervări definitive, recepții, plăți. **Numărul de ordine din Excel (`Nr`) nu se păstrează**: o linie nouă la
început ar muta toate numerele și ar face o schimbare falsă. Amprenta (SHA-256 a conținutului sortat) decide rapid; diferențele se numără din linii.

### Versiunea curentă față de K-BOT

| Din Excel (FOREXE) | Cu ce din K-BOT |
|---|---|
| `Prevedere bugetară / Credit bugetar / An curent` (col. Q) | bugetul clasificației azi: ultima variantă din `Clasificatii_Buget` + rectificările datate de la începutul ei (`budget_on_day`) |
| `Rezervări definitive / Credit bugetar rezervat definitiv / An curent` (col. V) | `SUM(FX_Rezervari.R_Valoare)` pe (angajament, indicator) — aceeași sumă ca în «Sumar» |
| `Recepții`: ani precedenți + an curent (col. W+X) | `SUM(FX_Receptii.DIF)` fără recepțiile șterse — ca în «Sumar» |
| `Plăți`: Trezor + Non-Trezor, ani precedenți + an curent (col. Y+Z+AA+AB) | `SUM(FX_Plati.Suma)` — ca în «Sumar» |

Cheia unei linii = (`Cod angajament`, `Indicator angajament` — AAB, AA2…) = `FX_Indicatori.CodAngajament` + `CodIndicator`. Comparația se face la cent.
Nimic nu se filtrează pe an sau sursă: angajamentul se citește întreg, ca în exportul FOREXE.

## Piese

| Piesă | Fișier |
|---|---|
| Flux robot | `src/KBot.Forexe/Workflows/adlop - Sumar Angajamente.wfl`, `WorkflowCatalog`, `JobBuilder.BuildSumarAngajamente` |
| Descărcare | `ForexeController.DownloadSumarAngajamenteAsync` (șterge fișierul vechi înainte) |
| Tabele | `sql/0097_14_sumar_angajamente_versiuni.sql` — `FX_SumarAng_Versiuni`, `FX_SumarAng_Linii` (de rulat pe fiecare bază de unitate și pe `AVACONT_SURSA`, înainte de server) |
| Server, K-BOT azi (doar citire) | `PYTHON/routes/forexe/sumar_angajamente.py` — `POST /api/forexe/sumar-angajamente` `{coduri:[...]}` |
| Server, istoric | `PYTHON/routes/forexe/sumar_angajamente_versiuni.py` — `POST` (păstrează / marchează verificarea), `GET` (lista versiunilor), `GET /<id>` (liniile unei versiuni) |
| Client | `KBot.Api/ISumarAngajamenteApi.vb`, `ApiClient.SumarAngajamente.vb`, `ApiClient.SumarAngajamenteVersiuni.vb`; modele `KBot.Domain/SumarAngajamente.vb` |
| Citire Excel + comparație | `KBotForm/Views/SumarAngajamenteExcel.vb` (verifică forma fișierului), `SumarAngajamenteCompare.vb` |
| Vederea | `KBotForm/Views/SumarAngajamenteView.vb` + `.Designer.vb` (UserControl: arborele de versiuni + grila, `Bind(...)`) |
| Pagina | `KBotForm/Views/SumarAngajamentePage.vb` + `.Designer.vb` (pagină a ferestrei principale, găzduiește vederea); macheta `sumar_angajamente` |
| Butonul | ribbon, fila «Angajamente», grupul «Navigare», lângă «Lista angajamentelor» (`AvacontMain.Designer.vb`, cheia `sumar_angajamente`; `Ribbon_ItemClicked`) |
| Legătura cu shell-ul | `KBotForm/Robot/KbotForm.SumarAngajamente.vb` (`DeschideSumarAngajamente`, `PastreazaVersiuneaAsync`, `SumarReauthApi`); `Controller_Connected` în `KbotForm.Parallel.vb`; înregistrarea în `KbotForm.Machete.vb` |

## Limite cunoscute

- Nimic nu s-a rulat pe FOREXE: textul linkului e potrivit pe fragmente fără diacritice (`informa` + `complete` + `angajamente active`).
- Serverul nu e deployat și tabelele nu sunt create (operatorul le pune de mână); până atunci rutele răspund cu numele fișierului SQL și nu păstrează nimic.
- O versiune se păstrează doar când aplicația citește Excel-ul: schimbările de dintre două conectări apar în prima conectare următoare, nu pe zile.
- Un angajament care nu e deloc în K-BOT primește semnul «Oper.» și butonul rămâne inactiv (întâi «Descarcă angajamente NOI»).
