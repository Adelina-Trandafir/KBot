# AV25-07 - Fereastra «Finantare.Org» (arbore de versiuni + grila de valori)

Cererea Adelinei, 16.12.2026. Slice automat (clasificatii = AVnn).

## Cerinta

- Butonul «Finantare.Org» din ribbonul ferestrei «Clasificatii» deschide o fereastra popup (formatul proiectului): arbore cu
  versiunile, DGV cu valorile. Nu porneste robotul singur.
- Doar aceasta fereastra are in ribbon, in dreapta, «Descarca buget».
- Dupa descarcare arborele si grila se actualizeaza (daca sunt date noi).
- Daca exista diferente fata de clasificatii, apare in ribbon «Actualizeaza buget KBOT», care scrie in buget (versiunea
  initiala) sau in rectificari (rectificare).

## Server

Ruta noua in `routes/forexe/finantare_buget_trim.py`:
`GET /api/forexe/finantare/bugete-trim/linii?an=2026` - versiunile salvate ale anului, fiecare cu liniile ei
(`ORG_BugetCheltuiala` / `ORG_BugetVenit`), legate de nomenclator prin IdClsf / IdClsfV (chei, nimic ghicit). Sumele
calatoresc ca text. Doar citire.

## Client

- `KBot.Domain`: `FinantareVersiuneSalvata` / `FinantareLinieSalvata`; `FinantareComparator` compara versiunile salvate
  (nu fisierele Excel) si intoarce cate un rand pe linie, cu marcajul «difera».
- `KBot.Api`: `IFinantareApi.GetFinantareLiniiAsync`.
- `KBot.App`: `FinantareBugetForm`, `FinantareDataBugetForm`; `FinantareClasificatiiFlow` ramane doar pentru descarcare +
  salvare; `FinantareDiferenteForm` si butonul «Preia» dispar (inlocuite); ribbon: `finantare_descarca`,
  `finantare_actualizeaza`.

## Reguli de comparare

- Influenta = versiunea minus versiunea anterioara, din datele ORG.
- Initial: ultima versiune de buget din K-BOT; se scrie de la data spusa de operator.
- Rectificare: rectificarile K-BOT cu acelasi document, altfel cele scrise de mana la data versiunii.
- Acelasi document (sau aceeasi data, la initial) in mai multe versiuni ale anului, pe aceeasi clasificatie: randul nu se
  poate bifa (scrierea uneia ar inlocui-o pe cealalta).
- Veniturile se arata, nu se compara.
- Se scriu doar randurile bifate aflate pe ecran.

Ajutor: `contabil/nomenclatoare/clasificatii.md`, `contabil/setari.md`.
