# SLICE-AV25-07 - Fereastra «Finantare.Org»: versiuni, valori, «Descarca buget», «Actualizeaza buget KBOT»

Cererea Adelinei (16.12.2026). Slice automat (clasificatii = AVnn). Plan: `docs/PLANS/PLAN_AV25_07_FEREASTRA_FINANTARE.md`.
Ajutor 0000-271.

## Ce s-a schimbat si de ce

Inainte, butonul pornea direct robotul si arata diferentele doar pentru versiunile aduse atunci: fara versiuni noi nu aparea
nimic, iar diferentele nepreluate nu mai reveneau.

- Butonul «Finantare.Org» deschide `FinantareBugetForm`; `FinantareDiferenteForm` si butonul «Preia» au fost scoase.
- Arbore: versiunile anului, primul rand «Diferente»; initial doar documentele cu influente, din butonul antetului «TOATE
  documentele» / «DOAR influentele».
- Grila: data, SS, clasificatie, Trim. 1-4, Total (valorile de pe site). Rosu cand K-BOT are mai putin, verde cand are mai mult;
  tooltip tabelar (ORG, K-BOT, diferenta) doar pe valorile diferite. Grupare pe SS si Clasificatie. Trim. 1-4 si Total au
  acelasi procent, «Clasificatie» ia restul. Butonul din antetul «Total»: doar randurile cu valori diferite de zero sau toate
  (implicit toate).
- Ribbon: «Descarca buget» (robot, salvare, recitire) si «Actualizeaza buget KBOT» (apare doar cand se poate scrie ceva;
  scrie randurile bifate de pe ecran prin ruta de preluare existenta, AV25-06).

## Reguli

- Influenta = versiunea minus versiunea anterioara (ORG), pe clasificatie si trimestru. Fisier doar cu influente (antet
  «Influente Trimestrul»): influenta este chiar valoarea; felul se tine in `ORG_Buget.TipBug`. Versiunile salvate fara fel:
  o linie de rectificare pe zero = neschimbata, altfel versiune minus anterioara.
- Initialul se compara cu ultima versiune de buget din K-BOT si se scrie de la data spusa de operator
  (`FinantareDataBugetForm`, propusa: ultima versiune din K-BOT), ca bugetul de 1/12 sa poata ramane.
- Rectificarea se scrie cu influenta si se cauta in K-BOT dupa numarul documentului; cand niciunul nu se potriveste,
  rectificarile scrise de mana (`SursaValori <> 2`) de la data versiunii sunt aceeasi rectificare: valori egale = nimic de
  scris, valori diferite = rand fara bifa.
- Acelasi document (sau aceeasi data la initial) in mai multe versiuni, pe aceeasi clasificatie: randul nu se poate bifa.
- Veniturile se arata, nu se compara.

## Fisiere

Server: `PYTHON/routes/forexe/finantare_buget_trim.py` (ruta GET `/api/forexe/finantare/bugete-trim/linii?an=`, camp `fel`).
Client: `KBot.Domain/Finantare/FinantareComparatie.vb`, `FinantareExcel.vb`, `FinantareTrim.vb`; `KBot.Api/IFinantareApi.vb`,
`ApiClient.FinantareTrim.vb`; `KBot.App/Avacont/Nomenclatoare/FinantareBugetForm(.Designer).vb`,
`FinantareDataBugetForm(.Designer).vb`, `FinantareClasificatiiFlow.vb` (doar descarcare si salvare), `ClasificatiiForm.vb`,
`ClasificatiiBugetView.vb`, `Avacont/AvacontMain.vb`, `AvacontMain.Designer.vb`.
Ajutor: `contabil/nomenclatoare/clasificatii.md`, `contabil/setari.md`.

## Verificare

`dotnet build` pe KBot.App (folder separat): 0 erori, 0 avertismente. `ast.parse` curat pe fisierul Python. Confirmat de
Adelina dupa proba (`/ssh`, 16.12.2026).

## Ramas

- Scrierile de buget initial facute inainte de intrebarea despre data (pe 01.01) au putut inlocui un rand de 1/12; valorile
  vechi sunt in jurnalul bazei. Randurile de rectificare deja dublate se sterg de mana din Clasificatii.
