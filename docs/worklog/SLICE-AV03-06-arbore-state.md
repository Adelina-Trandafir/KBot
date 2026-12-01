# SLICE-AV03-06 - pagina «Salarii»: arborele statelor (partea intai)

Data: 30.11.2026. Cerere: combinarea paginii cu Access `Salarii2019`; schita aprobata; felia: «Da, AV03-06»; cele 7
diferente fata de Access aprobate: «Da, toate». Ajutor: 0000-197. Partea a doua (documentele si operatiile) NU e facuta.

## Ce s-a scris
- Server `salarii/stat_arbore.py` (sumele si starile arborelui, ca `Salarii2021` / `PopTree_Salarii2019`),
  `stat_gestiune.py` (redenumire, stergere), `stat.py`: `context` da statele din toti anii; rute noi
  `stat/redenumeste`, `stat/sterge` (in tranzactia `NoteC.salvare`).
- Client: `SalariiStatArbore`, `ISalariiApi` (+2 metode), `ApiClient.Salarii.vb`.
- Pagina: arbore in stanga (`SalariiPage.Arbore.vb`, nou, cu intrare in vbproj); «Forma», «Stat» si «Incarca stat» au
  iesit; ribbon «Stat nou», «Modifica denumire», «Sterge stat» (`OperatiiRibbon`, `AvacontMain`); caseta de stat are
  forma si modul de redenumire.

## Diferente fata de Access (aprobate 30.11.2026)
1. O singura pagina; dupa salvare statul ramane deschis.
2. PN comparat cu zecimalele statului (Access rotunjea la leu); zecimalele sunt ale fiecarui stat.
3. Forma statului nou se alege in caseta; arborele arata doar formele cu state.
4. Fara meniu de clic dreapta; butoanele sunt in ribbon.
5. Clic pe forma sau luna nu inchide statul deschis.
6. Arborele arata toti anii.
7. Intrebarea de stergere fara fraza despre operatii; stat cu plati EDUSAL = refuz.

## Alegeri facute in cod, de confirmat
- Actiunile «Modifica denumire» si «Sterge stat» lucreaza pe statul DESCHIS; un clic pe un fel din arbore lasa
  selectia pe statul deschis.
- Intrebarea «Il salvati?» apare doar cand se pierde ceva (stat nou sau modificat); «Renunta» pe un stat neschimbat
  il inchide fara intrebare.
- La parasirea unui stat modificat pentru redenumire, intrebarea de salvare vine inaintea casetei.
- Coloanele grilelor au fost ingustate (arborele ocupa 440 la 144 dpi).

## Partea a doua: documentele si operatiile (30.11.2026, diferentele aprobate «Da, toate»)
- Server `salarii/documente.py` + `documente_rute.py`: randurile ramase (~SQL `*_Nou`), documentele, generarea
  (`SalariiSavDoc2019`), stergerea operatiei / documentului. `NoteC_editor.py`: o operatie legata de un stat se poate
  modifica in editor (nu si documentul ei). `avacont/__init__.py`: importul rutelor.
- Client: `SalariiDocumenteInfo.vb`, `ApiClient.SalariiDocumente.vb`, `SalariiPage.Operatii.vb`, `SalariiDocumentForm`;
  ribbon «Adauga document», «Modifica operatie», «Sterge operatie», «Sterge document».
- Diferente aprobate: modificarea operatiei in «Nota manuala»; stergerea cu regulile K-BOT, nota ramane; «Curent» peste
  rest cu avertisment; explicatia intreaga; numerele de angajament si ordonantare goale. Mai devreme: documente fara
  limita, fara 8067 / «Data FX», DDF si ordonantare mai tarziu.
- NEFACUT: «Modifica document» (in codul Access nu pare sa poata salva: randurile unui document existent nu au «S» si
  «DePlata»); asteapta hotararea operatorului.
- Mesaj: intrebarea de stergere a documentului fara ultima fraza din Access («datele ... pierdute pe vecie»).
- Verificare: build 0/0 (in dosar separat, K-BOT era pornit); Python doar sintaxa; nimic rulat.

## Observatiile operatorului dupa proba (30.11.2026)
- Banda de sus (caseta «Explicatie» si eticheta statului) a iesit: explicatia se schimba cu «Modifica denumire»; un
  stat nou e numit in randul de stare.
- Partenerii arata doar codul; denumirea partenerului si a contului apar la mouse pe celula (serverul le trimite
  separat: `partdebitden`, `partcreditden`, `contdebitden`, `contcreditden`).
- Iconita de stare a randului la 16 x 16; coloanele tabelelor in sistemul de latimi cu procente.

## Reparat in trecere
Fereastra nu asculta schimbarile de ribbon ale paginii «Salarii» (greseala din AV03-04): «Salveaza» / «Renunta» nu se
actualizau dupa starea paginii.

## Verificare
- `dotnet build src/KBot.App/KBot.App.vbproj`: 0 erori, 0 avertismente.
- Python: doar `ast.parse` pe `salarii/`.
- Aplicatia NU a fost pornita; nimic rulat pe server sau pe vreo baza.

## Neverificat / deschis
- Interogarile noi si stergerea nu au rulat pe nicio baza.
- Asezarea (latimi, iconite in arbore) de vazut pe ecran.
- Partea a doua: documente si operatii contabile (lista diferentelor inainte de cod).
- Nimic salvat in git.

## Dupa proba (30.11.2026)
- Subsolul tabelului de jos: total de coloana ca la ANG (VA fara randurile CM, ca in Access; PN o singura suma, primul rand cu suma).
  Control: `KBotDataColumn.AggregateRowFilter` (randurile numarate de agregat; Nothing = toate).
- Bara de sus (inaltimea antetului arborelui, doar la stat salvat): «Stat Salarii» / «Operatii Contabile»; operatiile in ACELEASI doua tabele
  (hotarat: documentele din dreapta barei urmeaza tabelul activ; «Document nou» intr-o fereastra). Pe ecran o bara, in cod doua navlist-uri
  alaturate (un navlist are o singura selectie). `gridNou` mutat in `SalariiDocumentForm`; `gridDoc`, `tlyOperatii`, `lblStareOp` scoase.
- Verificare: build 0/0 (in dosar separat); nerulat.

## Barele cu documente (30.11.2026, «m-am sucit»)
- View-ul cu operatii este ASCUNS, nu sters (`SalariiPage.OperationsViewEnabled = False`; `.Operatii.vb`, bara `tlySus`).
- Doua bare (`SalariiPage.Documente.vb`): sus «Angajamente» + documentele ANG; sub ANG, langa VA/PC/PN, documentele felului. Meniu pe document
  (modifica, sterge); «+» cu tooltip, ultimul din dreapta. Articolul ales scris sub tabelul de jos.
- «Modifica document» (hotarat: antet si randuri): server `documente.modifica` + ruta `documente/modifica`; pe loc; suma 0 = operatia stearsa; rand
  adaugat = operatie noua; refuz la luna inchisa si la operatii platite / cu ordonantare; jurnalul si compartimentul schimbate trec pe toate operatiile,
  data pe cele care aveau data documentului; nota ramasa goala ramane; numai documente din anul de lucru. In fereastra: suma scrisa bifeaza randul,
  stergerile cerute se confirma.
- Iconita randului: verde / portocaliu / rosu dupa cat este inregistrat; arbore: spatii si iconita ANG (`Resources/Ang.png`).
- Verificare: build 0/0 (in dosar separat); Python doar sintaxa; nimic rulat.
