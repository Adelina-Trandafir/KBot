# SLICE-ME01-46 - solduri initiale: pasi bifati implicit, doua tabele

Data: 29.11.2026. Cereri: «am nevoie sa se autobifeze cu celelalte randuri»; «sparte in 2 tabele:
TZ_Solduri_Conturi si TZ_Solduri_Parteneri», «eliminata» coloana `PartenerKey`. Utilizare:
[README AVC.Migrator](../../src/AVC.Migrator/README.md).

## Cauza

- Pasii «Solduri initiale pe conturi» si «Solduri initiale pe parteneri» porneau nebifati (ME01-43), iar fiecare
  «Citeste unitatile bifate» reface pasii, deci bifa pusa inainte se pierdea. Soldurile ramaneau nemigrate.
- `TZ_SoldInitial` tinea ambele feluri de solduri si avea nevoie de coloana calculata `PartenerKey` pentru cheia unica.

## Ce s-a facut

- `AvcSoldContStep`, `AvcParteneriSiStep`: pornesc bifati, ca restul pasilor. Se pot debifa din grila.
- Script nou `sql/AVACONT/Configurari/PlanCont/ME01_46_solduri_conturi_parteneri.sql` (numai `AVACONT_SURSA`):
  `TZ_Solduri_Conturi` (unic pe an + cont), `TZ_Solduri_Parteneri` (partener obligatoriu, unic pe an + cont +
  partener), ambele cu `CreatedAt` / `UpdatedAt`; scoate `TZ_SoldInitial` din sablon.
- `AV01_04_conturi_sursa.sql` nu mai creeaza `TZ_SoldInitial`; `AV01_04c_soldinitial_rulaje.sql` nu se mai ruleaza.
- Server: `solduri.py`, `solduri_parteneri.py`, `modificare_date/operatii/lista.py` (soldul partenerului),
  `conturi.py` (stergerea contului numeste ambele tabele). Campurile JSON sunt neschimbate.
- `AVC.Migrator`: cei doi pasi scriu in tabelele noi; mesajele trimit la scriptul nou.
- `KBot.Domain`: numai comentarii.

## Randurile existente

Nu se muta. Bazele unitatilor isi pastreaza `TZ_SoldInitial` cu randurile ei (sincronizarea SAFE nu sterge nimic);
codul nu o mai citeste. «Golire date contabile» goleste si tabelele noi (prefix `TZ_`).

## Ordinea la punere in functiune, pe alta baza

1. Scriptul pe `AVACONT_SURSA`.
2. «Sincronizare schema», SAFE, pe bazele unitatilor.
3. Serverul (cele cinci fisiere Python), impreuna cu pasul 2: codul vechi scrie in tabela veche, cel nou cere tabelele noi.
4. Migrarea cu `AVC.Migrator` nou.

## Test

- `dotnet build` pentru `AVC.Migrator.vbproj` (cu `KBot.Domain`): 0 erori, 0 avertismente.
- 29.11.2026, operator: script rulat, publicat si probat («am facut tot»); migrarea conturilor si a soldurilor
  inchisa, datele par sa fi ajuns corect.

## De stiut

- Un blocaj al soldurilor pe conturi (cont lipsa, sold negativ, acelasi simbol in doua randuri) opreste migrarea
  si cand soldurile nu au fost bifate de mana.
