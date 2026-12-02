# SLICE-AV20-08 — pagina «Burse» si fereastra de import (02.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §8 si §9 pasul 2 (partea de ecran). Dupa [AV20-07](SLICE-AV20-07-burse-client-baza.md) (API, Excel) si
[AV20-06](SLICE-AV20-06-burse-server-citire-import.md) (server). Cerere: «pagina de burse completa» (Adelina, 02.12.2026).

Ipoteza de lucru (spusa in chat): «completa» = citirea (luni, banci, beneficiari) **si** importul din Excel cu butonul din ribbon. **Salvarea operatiilor** (evidentiere, plata, OP, parteneri noi),
cele trei moduri A / B / C si eliminarea beneficiarilor sunt pasii 3 si 4 din plan si NU sunt aici.

## Ce s-a facut

- **Pagina `BursePage`** (`KBot.App/Avacont/IntroducereDate/Burse/`: `BursePage.vb`, `.Designer.vb`, `.Ribbon.vb`), a patra pagina din «Operatii contabile» (element «Burse» in bara verticala):
  stanga sus lunile anului (luna, burse, operate, total), stanga jos bancile lunii (banca, burse, de operat, suma de operat), dreapta beneficiarii bancii (nr., titular, copil, CNP, IBAN, suma, cu total in subsol), jos linia de stare.
  Se deschide pe ultima luna si pe prima banca; un clic pe o luna sau pe o banca citeste din nou. Un raspuns care vine dupa un clic mai nou este lasat. Implementeaza `ISablonRibbonPage`: nimic de salvat, deci inchiderea ferestrei nu intreaba.
- **Fereastra `BurseImportForm`** (`.vb` + `.Designer.vb`, `KBotThemedForm`, ca «Stat nou de salarii»): luna (2 cifre, implicit luna de azi) si anul (4 cifre, anul de lucru), fisierul (`OpenFileDialog`, `.xlsx`),
  tabelul foilor (Preia, Foaia, Randuri, Total, Conventie, Observatii). Foile ascunse nu apar; o foaie fara antetul modelului sau fara randuri nu se poate bifa si spune de ce. Butoanele: «Renunta» la stanga, «Importa» la dreapta.
- **Refuzul serverului** (`BurseImportRefuzatException`): mesaj prin `KBotMessage.Show` (nu banda rosie, nu coloana de erori) care incepe cu «IMPORTUL NU S-A FACUT.», spune cate randuri sunt gresite si ca nu s-a scris nimic, apoi listeaza foaia, randul, coloana, valoarea si
  motivul (primele 25; restul numarate). Fereastra ramane deschisa ca operatorul sa aleaga din nou fisierul corectat. La succes: un mesaj cu burse noi / deja existente / cu suma zero, apoi pagina citeste din nou si deschide luna importata.
- **Butonul «Importa Excel»** in ribbonul ferestrei principale (cheia `operatii_burse_importa`, `OperatiiRibbon.KeyImportBurse`): vizibil numai pe pagina Burse; «Salveaza» / «Renunta» sunt ascunse acolo.
- **Legaturi**: `OperatiiSabloaneForm` primeste `IBurseApi` (constructor, `KbotForm.Operatii.vb`), pagina `pageBurse` si elementul `burse` in `.Designer.vb`, `KbotForm`-ul trimite `IBurseApi` din `ApiClient`.
- **Ajutor**: sectiunea `## Burse` in `HelpContent/contabil/nomenclatoare/operatii.md` (pagina, importul, regula «totul sau nimic»), cu eticheta `AV20-08`; `screens` si `keywords` completate.

## Fisiere atinse

Noi: `BursePage.vb`, `BursePage.Designer.vb`, `BursePage.Ribbon.vb`, `BurseImportForm.vb`, `BurseImportForm.Designer.vb` (toate in `Avacont/IntroducereDate/Burse/`), acest worklog.
Modificate: `OperatiiSabloaneForm.vb` / `.Designer.vb` / `.Ribbon.vb`, `OperatiiRibbon.vb`, `KbotForm.Operatii.vb`, `AvacontMain.Designer.vb`, `AvacontMain.vb`, `KBot.App.vbproj` (`BursePage.Ribbon.vb`, SubType Code),
`HelpContent/contabil/nomenclatoare/operatii.md`, statusul.

## Verificare

- `dotnet build src/KBot.App/KBot.App.vbproj`: 0 erori, fara avertismente.
- `tools\HelpCheck\Check-Help.ps1`: nu semnaleaza nimic la `operatii.md`; scriptul iese cu eroare din cauza altor fisiere de ajutor (etichete lipsa sau felii necunoscute), nemodificate aici.
- NEVAZUT PE ECRAN, nerulat: pagina, fereastra de import si butonul din ribbon nu au fost deschise; dimensiunile (scrise la 144 dpi), culorile si alinierea sunt ca la paginile vecine, dar nu confirmate. Nici serverul nu e publicat si scriptul AV20-03 trebuie rulat, altfel pagina primeste o eroare de la server.

## Ramas / de stiut

- **Imaginile ajutorului**: sectiunea nu are capturi (fara `capture:`); se fac din «Capturi pentru ajutor» dupa ce ecranele sunt vazute.
- **Sub-felia de ajutor `0000-NN`**: CLAUDE.md cere sa fie inregistrata ca `0000-NN`; numarul nu l-am luat singur, asteapta de la Adelina (pana atunci eticheta este `AV20-08`).
- **Partenerul bancii** nu se alege in fereastra de import (D4 il punea pe foaie): pagina il va cere la salvarea operatiilor (pasul 3), unde exista lista de parteneri. Bifa «Conventie» se pastreaza pe banca.
- **Legarea coloanelor pe unitate** (D11) si **fisiere cu structura necunoscuta** (D12): ramase; antetul trebuie sa fie cel din model.
- Coloana «De operat» si totalurile nu au culori sau pictograme: starea «operat» se vede acum numai prin numarul de burse de operat.
