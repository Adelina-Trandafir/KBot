# SLICE-ME09-03 — KBotAdmin «Tabele»: link printr-o cheie catre alta baza (02.12.2026)

## Ce s-a schimbat si de ce

O coloana cu cheie catre un tabel din alta baza (`Parteneri.IdFurnizor` -> `AVACONT_COMUN.Furnizori`, `IdUnitate` -> `Unitati`) nu era desenata ca link:
`LinksOf` cerea ca baza tintei sa fie cea incarcata (`InLoadedDb`). Acum o cheie care duce in alta baza este link; un clic deschide tabelul tintei
filtrat pe valoarea celulei, ca la celelalte linkuri, cu istoric ◀ ▶ (pasul tine minte baza lui).


- `NavNode.Db` (gol = baza incarcata; un pas ramane in baza parintelui daca linkul nu spune alta), `LinkTarget.Db` (legenda arata `Baza.Tabel.coloana`).
- **Arborele principal urmeaza linkul (cererea operatorului):** cand tabelul tintei e in `AVACONT_COMUN`, arborele din stanga selecteaza «TOATE BAZELE» si pagina arata tabelele bazei comune, cu tabelul tintei ales; la intoarcere (◀ ▶, lista de pasi) se reselecteaza baza anterioara. `AdminContext.RequestSelection` + evenimentul `SelectionRequested` (MainForm selecteaza nodul fara sa declanseze `TakeSelection`), `FollowDbAsync` in `DbBrowserView` (istoricul se pastreaza: `_followingLink` sare peste `ClearGrids`). O schimbare facuta de operator in arbore goleste istoricul ca inainte.
- Citirea (`ViewArgs`), memoria (`CacheKey`), listele de valori (`FetchValuesAsync`), celulele mari (`OpenFetchedAsync`) si «Reincarca» folosesc baza
  pasului, nu pe cea incarcata.
- Linkurile INAPOI (tabele care arata spre cel deschis) raman numai in baza tabelului deschis: `Furnizori` e tinta in zeci de baze.
- Serverul nu s-a schimbat: `db-table` / `db-distinct` primesc deja `AVACONT_COMUN` (citire).

## Fisiere atinse

`KBotAdmin/Views/DbBrowserView.vb`, `KBotAdmin/Core/AdminContext.vb`, `KBotAdmin/MainForm.vb`.

## Verificare

`dotnet build KBotAdmin/KBotAdmin.vbproj`: 0 erori. Nerulat, nevazut pe ecran.

## Ramas

De probat: clic pe `IdFurnizor` dintr-o baza de unitate; tabelul `Furnizori` apare filtrat, iar ◀ revine. Cu arborele in vederea pe conturi («dupa utilizator») selectia nu se muta (nodul bazei nu exista acolo), dar pagina citeste tot din baza pasului.
