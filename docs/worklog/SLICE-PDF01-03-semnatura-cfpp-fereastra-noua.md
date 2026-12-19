# SLICE-PDF01-03 - fereastra «Editare vizuala a semnaturii CFPP»

## Ce s-a schimbat si de ce

Operator, 19.12.2026: editorul grafic al stampilei CFP (`CfpStampForm`, ADB0-07/08) devine o fereastra modala a ferestrei principale,
cu capbar custom (cu «?»), butoanele in ribbon-ul principal (capatul din dreapta) si o singura macheta pe rol / titular / varianta.
Schita aprobata: `docs/PLANS/schita_config_semnaturi.html`.

- Fereastra noua `CfpSignatureForm` (`KBotModalForm`, `IViewRibbon`, `IRibbonActionsView`): parametri unitate, rol, titular,
  varianta (1 = grafica integrala, 2 = grafica si semnatura Adobe), numar sigiliu.
  - Pe macheta: banda «EDITARE VIZUALA A SEMNATURII CFPP» cu A = Zoom (combo), B = Raport 5 / 1 sau 6,2 / 1 (combo),
    C = Centreaza (buton doar cu icoana); desenul (`KBotGraphicEditor`); arborele cu explicatii (`KBotTextTree`); combo-ul
    elementelor lipit de proprietati (`PropertyGrid`). Panouri redimensionabile (`SplitContainer`): stanga / dreapta si desen / explicatii.
  - In ribbon: «Macheta implicita» (`cfp_macheta_implicita`) si «Config. in Adobe» (`cfp_config_adobe`), butoane noi in
    `RightGroup` din `AvacontMain.Designer.vb`; «Salvare» e comanda implicita a ribbon-ului (`std_salvare`), activa numai cand
    macheta s-a schimbat.
  - Fara linie de stare si fara caseta de export (Export PDF era numai pentru teste). Mesaje numai prin `KBotMessage`.
  - Se pastreaza Ctrl+Z / Ctrl+Y si configurarea Adobe (`AdobeSignatureAppearanceInstaller`), cu oprirea ei la inchidere.
- `CfpStampLayoutStore`: `KeyFor(unitate, rol, titular, varianta)` (ASCII) si `Load` / `Save` cu cheie; fisierul fara cheie
  (`cfp_stamp_layout.json`) ramane cel vechi.
- Scos: `CfpStampForm` (+ Designer) si butonul «Configureaza stampila CFP…» din Setari > Aplicatie > Documente
  (`SetariAplicatieView`). Bancul `CfpStampHarnessForm` deschide fereastra noua cu valori de proba.

## Fisiere

`src/KBot.App/Setari/Dialogs/CfpSignatureForm.vb`, `.Designer.vb`, `.Ribbon.vb` (noi); `Documents/Signing/CfpStampLayoutStore.vb`;
`Avacont/AvacontMain.Designer.vb`; `Setari/Views/SetariAplicatieView.vb` + `.Designer.vb`; `HarnessTests/CfpStampHarnessForm.vb`;
`KBot.App.vbproj` (intrare `Compile Update` pentru `.Ribbon.vb`); sterse `CfpStampForm.vb` / `.Designer.vb`;
schita `docs/PLANS/schita_config_semnaturi.html`.

## Partea a doua: intrarea din «Semnare DDF», serverul si API-ul

- `sql/PDF01_03_ddf_comp_rol_semnatura.sql` (de rulat de mana pe SURSA, apoi «Sincronizeaza unitatile»): coloanele `Titular`, `Varianta`,
  `NumarSigiliu` in `FX_DDF_COMP_ROL`. NERULAT pe serverul real.
- `PYTHON/routes/forexe/ddf_flux.py` (GET / PUT `comp-rol`): cursor `dictionary=True`, citire pe nume, interogarile in constante
  (`_SQL_COMP_ROL_CITIRE`, `_SQL_COMP_ROL_INSERARE`), campurile noi `titular`, `varianta` (0 / 1 / 2), `numar_sigiliu` pe fir; validari
  (lungimi, varianta); fara coloane (script nerulat) raspunde 409 cu mesaj. Catalogul SQL (`SLICE-SQ01-02`) re-ancorat pentru cele 6 intrari ale
  fisierului (amprente, coordonate, locurile de apel; INSERT-ul cu 5 parametri) si `KBotAdmin/Json/sql_blocate.json` regenerat (doua interogari
  citite dupa pozitie nu mai sunt blocate). `tools/Check-SqlCatalog.ps1`: la zi.
- Probat pe baza LOCALA (WSL, `000_DEMO`), prin handlerele rutelor, fara server pornit: fara coloane -> 409; scriptul de doua ori; GET; PUT cu
  campuri noi si GET inapoi; refuzuri 400 (varianta 3, rol necunoscut, dublura, titular / numar prea lungi) care nu schimba tabela. Tabela locala
  era GOALA (si `FX_DDF` la fel), deci "aceleasi raspunsuri ca vechiul cod" s-a vazut doar pe liste goale. Randurile si coloanele au fost aduse la loc.
- `KBot.Api`: `DdfCompRolRand` (+ `Titular`, `Varianta`, `NumarSigiliu`) si clasele de pe fir din `ApiClient.DdfSend`.
- `SetariSemnareDdfView` (+ Designer): coloanele Titular (text), Varianta (combo: «1 — Grafica integrala» / «2 — Grafica si semnatura Adobe» /
  «(nesetat)»), Numar sigiliu (text) si coloana-buton «Macheta semnaturii…»; salvarea le trimite; butonul cere rol, titular, varianta si numar
  (spune ce lipseste) si deschide `CfpSignatureForm` prin `AvacontMain.ShowModalAsync`. `SetariUnitateView` da view-ului sesiunea (numele unitatii).
- Ajutor (0000-273): topic nou `contabil.ddf.semnatura-cfpp` (`screens: CfpSignatureForm`), sectiunea «Semnare DDF» din `contabil/setari.md`.

Fisiere in plus: `sql/PDF01_03_ddf_comp_rol_semnatura.sql`, `PYTHON/routes/forexe/ddf_flux.py`, `PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json`,
`KBotAdmin/Json/sql_blocate.json`, `src/KBot.Api/IDdfSendApi.vb`, `src/KBot.Api/ApiClient.DdfSend.vb`, `SetariSemnareDdfView.vb` + `.Designer.vb`,
`SetariUnitateView.vb`, `HelpContent/contabil/ddf/semnatura-cfpp.md`, `HelpContent/contabil/setari.md`, `HelpContent/help-version.txt`.

## Teste

Fara teste scrise. Compilare `KBot.App`: 0 erori, 0 avertismente. Rutele: verificari pe baza locala, descrise mai sus.

## Neverificat sau amanat

- NEPROBAT pe ecran: tabelul cu coloanele noi si butonul, deschiderea ferestrei (Designer scris de mana cu `SplitContainer`: un build curat nu dovedeste
  ca se deschide), butoanele din ribbon, «Config. in Adobe», Ctrl+Z / Ctrl+Y.
- De facut de operator: scriptul SQL pe SURSA + sincronizarea; urcarea `ddf_flux.py` si a catalogului (Publicare). Pana atunci, pe server, tabelul arata
  eroarea 409 / vechiul raspuns fara campurile noi.
- Macheta salvata e pe PC-ul operatorului (`cfp_stamp_layout_<unitate>__<rol>__<titular>__v<varianta>.json`), nu pe server; macheta veche globala
  (`cfp_stamp_layout.json`) nu mai e folosita.
- Capturi: nu am facut nicio captura noua; `contabil.ddf.semnatura-cfpp` nu are poze.
- Pictograme: «Macheta implicita» foloseste `reset_graphics` (`Surse/ICONS/reset_graphics.png`, copiat in `src/KBot.App/Resources` si trecut in `Resources.resx` / `Resources.Designer.vb`), «Config. in Adobe» `settings`, «Centreaza» `expand_24`.

## Corectii dupa prima proba pe ecran (19.12.2026)

- Setari: scos butonul «Inchide» de jos (`SetariForm`; ramane linia de stare, pe care o folosesc toate paginile); «Reincarca» si «Salveaza» din "Semnare DDF" sunt in ribbon (cheia noua `setari_semnare_reincarca` in `RightGroup`, «Salvare» = comanda standard prin `SetariUnitateView`); butonul de pe rand e coloana-buton fara chenar (`KBotButtonKind.Sync`, pictograma `doc_semnat`).
- «Nu s-a salvat»: serverul vechi (SQL-ul si `ddf_flux.py` nepuse) arunca in tacere Titular / Varianta / Numar. Acum raspunsul GET are `coloane_semnatura`; fara el, la citire apare un mesaj de avertizare; dupa salvare tabelul se citeste din nou de pe server; un rand cu titular / varianta / numar dar fara rol nu mai e ignorat in tacere (mesaj, nu se salveaza). Catalogul SQL re-ancorat din nou.

- Butoanele «Macheta implicita» si «Config. in Adobe» nu se vedeau in ribbon: cheile lor lipseau din `ViewGroupKeys` (`AvacontMain.vb`). Adaugate (`CfpSignatureForm.KeyDefault`, `KeyAdobe`).
- Desenul si explicatiile (`splitLeft`): jumatate-jumatate (`SplitterDistance` 322 din 650), ca in captura operatorului.
- Neverificat din nou pe ecran.
