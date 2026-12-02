# SLICE-AV20-07 — clientul burselor: partea fara ecran (02.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §8 si §9 pasul 2 (partea de client). Dupa [AV20-06](SLICE-AV20-06-burse-server-citire-import.md). Sub-felie data de Adelina (02.12.2026).

Hotarare de lucru (spusa in chat): felia face partea clientului **fara ecran** — API, modele, citirea fisierului Excel si transformarea lui in cererea de import. Pagina «Burse» (a patra
pagina din «Operatii contabile») si fereastra de import, cu butonul din ribbon, raman pentru felii urmatoare: sunt ferestre cu fisier Designer scris de mana, teme, tooltip-uri si butoane de ribbon, iar fara
sa le vad pe ecran nu le pot da drept terminate; mai bine una cate una, fiecare vazuta de tine.

## Ce s-a facut

- `KBot.Domain/Avacont/IntroducereDate/Burse/BurseInfo.vb`: modelele (luna, bancile, beneficiarii, randul / foaia / cererea / rezultatul importului, randul respins).
- `KBot.Api/Avacont/IntroducereDate/Burse/IBurseApi.vb` si `ApiClient.Burse.vb`: `GetBurseContextAsync`, `GetBurseBanciAsync`, `GetBurseBeneficiariAsync`, `ImportaBurseAsync`, cu numele de camp ale
  serverului (AV20-06). Un import refuzat de server (`400` cu `erori`) se arunca ca `BurseImportRefuzatException` cu lista randurilor; orice alt refuz, ca `ApiException`.
- `KBot.Common/XlsxReader.vb`: citeste un `.xlsx` fara nicio biblioteca (zip + XML): foile in ordinea registrului, cu cele ascunse marcate, si **textul** fiecarei celule exact cum il tine fisierul
  (nimic convertit sau rotunjit; si text partajat, text pe loc, formula-text, boolean). Merge si cu fisierul deschis in Excel. Un `.xls` vechi sau un fisier stricat da un mesaj de citit.
- `KBot.App/Avacont/IntroducereDate/Burse/BurseExcel.vb`: din foi, randurile de import: antetul gasit dupa text (fara diacritice, litere mari / mici, spatii si puncte), in orice ordine; un rand se citeste
  daca are copil sau titular (randul de total nu are); foaie ascunsa sau fara antet bun = nu se poate importa, cu antetele care lipsesc numite. Suma si CNP-ul pleaca la server ca text, neschimbate.

## Fisiere atinse

Noi: `BurseInfo.vb`, `IBurseApi.vb`, `ApiClient.Burse.vb`, `XlsxReader.vb`, `BurseExcel.vb`, acest worklog. Statusul.

## Verificare

- `dotnet build src/KBot.App/KBot.App.vbproj` (cu Api, Domain, Common): 0 avertismente, 0 erori.
- NERULAT: nici cititorul de `.xlsx` pe fisierul `demo_excel_burse.xlsx`, nici apelurile catre server; fara teste; nevazut pe ecran. Nimic din ele nu e inca folosit de vreun ecran.

## Ramas / de stiut

- **Pagina «Burse»** (felie urmatoare): al patrulea element din bara verticala a «Operatii contabile», arborele lunilor / bancilor si tabelul beneficiarilor (citire), cu `ISablonRibbonPage`.
- **Fereastra de import + butonul «Importa Excel» din ribbon** (felie urmatoare): alegerea fisierului, foile cu bifa «Preia», partenerul si «Conventie» pe foaie, rezultatul; refuzul serverului (`BurseImportRefuzatException`) arata prin
  `KBotMessage.Show` ca **importul nu s-a facut**, cu lista randurilor (foaie, rand, coloana, valoare, motiv) si fara banda rosie, cum ai hotarat.
- Legarea coloanelor tinuta pe unitate (D11) si fisiere cu structura necunoscuta (D12) raman pasi ulteriori: acum antetul trebuie sa fie cel din fisierul model.
- Ajutorul (`0000-NN`) cu pagina si fereastra, la felia lor.
