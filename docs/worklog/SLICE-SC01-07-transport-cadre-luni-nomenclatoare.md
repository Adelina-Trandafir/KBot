# SLICE-SC01-07 — Transport cadre: luni, nomenclatoare, meniul rândului

## Ce s-a schimbat și de ce
Cererea operatorului, 07.12.2026.
- Arborele arată doar lunile adăugate (cele care au rând în `NavetaCadre_Luni`).
- Ribbon, dreapta: «Adaugă lună» (luna după ultima; fără nicio lună, operatorul o scrie într-o fereastră mică). Luna se creează printr-o salvare goală la versiunea 0.
- Ribbon, dreapta: «Nomenclatoare» — «Rute și tarife» (arbore an / lună, trasee, prețuri pe perechi de stații) și «Persoane». Doar citire.
- Bara «Prezență» / «Deconturi»: 30 px logici (cât cea din facturile primite), andocată, scoasă din rândurile tabelului.
- Rând de grilă: trei linii în ultima coloană, cu meniul «Fișă» / «Șterge»; coloana «✕» a dispărut din cele două grile. Tip nou de buton în control: `KBotButtonKind.Options`.

## Fișiere
- `src/KBot.Controls/DataView/`: `KBotButtonKind.vb`, `KBotDataColumn.vb`, `KBotDataView.CellButton.vb`, `KBotDataView.md`
- `.../TransportCadre/`: `NavetaCadreForm{,.Rows,.Ribbon,.Designer}.vb`; nou `Views/Naveta{NewMonth,Nomenclatoare}Form{,.Designer}.vb`, `Views/Naveta{Tarife,Persoane}View{,.Designer}.vb`
- `AvacontMain.vb`, `AvacontMain.Designer.vb`
- `src/KBot.Domain/.../NavetaCadre.vb`, `src/KBot.Api/.../ApiClient.NavetaCadre.vb`
- server: `PYTHON/routes/avacont/introducere_date/transport_cadre/{routes,catalog}.py`
- ajutor: [0000-218](SLICE-0000-218-ajutor-transport-cadre-luni-nomenclatoare.md)

## Teste
`KBot.App` compilat în dosar temporar: 0 erori, 0 avertismente. Fișierele de server: verificare de sintaxă.

## Neverificat
Aspectul și comportamentul: aplicația nu a fost pornită. Server nepublicat: «Nomenclatoare» cere rutele noi (`publicatii`, `tarife-traseu`, `nomenclator-persoane`). Cauza pentru care rândurile fixe ale vechiului tabel nu se măreau la 150% nu a fost urmărită.
