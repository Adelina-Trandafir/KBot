# SLICE-AV04-03 - «Sabloane salarii»: liste cu denumiri, clasificatia din fereastra mica, o singura bifa CM

27.11.2026. Slice dat de operator. **ÎNCHIS funcțional. Adelina a confirmat proba în aplicație și publicarea pe server la 28.11.2026.**

## Ce s-a cerut

1. Coloana «Clasificatia» scoasa din tabelul «Angajamente»: o decide arborele. Un articol nou isi alege clasificatia intr-o
   fereastra mica cu arborele de clasificatii, la dublu clic pe ultimul nivel.
2. Conturile: lista in arbore, cu denumiri, aceeasi structura ca la «Adaugare conturi»; in celula ramane doar simbolul;
   denumirea apare cand mouse-ul sta pe celula.
3. Partenerii: lista arata si denumirea, cauta si dupa ea; in celula ramane codul; denumirea apare la mouse pe celula.
4. Nu se mai poate bifa «CM» pe mai multe randuri. Cele care vin asa raman asa si se salveaza.

## Ce face acum

- «+» pe capitol deschide `SablonSalariiClsfForm`: Titlu > Articol > Alineat din `Clasificatii` pe sursa capitolului
  (fara filtru pe capitol sau pe titlu), cu denumirile din `DefaClsfE`. Clasificatia unui articol existent nu se mai
  schimba din fereastra. Explicatia articolului nou ramane goala.
- Conturi: doua niveluri, clasa (`DefaClase`) > cont de baza (`DefaCont`). Nivelurile de clasificatie din «Plan de
  conturi» nu exista la conturile de baza.
- Parteneri: randul listei «cod - denumire» (si «XXX - partenerul operatiei»).
- Eticheta de denumire sta sub celula (`CellTooltip.OverlayCell = False`), ca sa ramana vizibil codul.
- «CM»: a doua bifa in acelasi tabel e refuzata cu mesaj care numeste randul bifat (inainte se debifa singura cealalta).
  Mai multe bife sunt primite doar daca toate sunt deja salvate; la fel pe server (`_verifica_cm`).
- O celula aleasa sau rescrisa cu acelasi text nu marcheaza articolul ca modificat si nu muta debitul retinerilor.
- Combo (`KBot.Controls`): `KBotComboGroupedItem(..., k_searchRow:=True)` cauta in textul randului; un element fara grup
  isi arata textul de rand si in lista simpla.

## Fisiere

- `PYTHON/routes/avacont/configurari/sablon_salarii/sablon_salarii.py` (trimite `clase`, `clasificatii`, `nume_clsfe`; regula CM)
- `src/KBot.Domain/Avacont/Configurari/SablonSalarii/SablonSalariiInfo.vb`,
  `src/KBot.Api/Avacont/Configurari/SablonSalarii/ApiClient.SablonSalarii.vb`
- `src/KBot.App/Avacont/Configurari/SablonSalarii/Views/`: `SablonSalariiClsfForm.vb` + `.Designer.vb` (noi),
  `SablonSalariiView.Lists.vb` (nou), `SablonSalariiView.vb`, `.Partners.vb`, `.Designer.vb`; `src/KBot.App/KBot.App.vbproj`
- `src/KBot.Controls/Combo/`: `KBotComboGroupedItem.vb`, `KBotComboBox.vb`, `KBotComboBox.DropDown.vb`, `KBotComboBox.md`
- Ajutor: `HelpContent/contabil/nomenclatoare/sabloane.md`, sectiunea «Salarii» (etichete AV04-03, 0000-188)

## Rezultate

`dotnet build src/KBot.App/KBot.App.vbproj -c Debug -o <folder temporar>`: 0 avertismente, 0 erori. Build-ul in folderul
obisnuit a picat doar la copierea DLL-urilor, blocate de KBot.App si Visual Studio deschise.

## Compatibilitate cu serverul vechi

- Cu serverul vechi lista claselor nu are denumiri,
  «+» spune ca nu exista clasificatii, iar articolele care au deja mai multe bife CM sunt refuzate la salvare.
