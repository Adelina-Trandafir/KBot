# SLICE-0097-18 - un singur mesaj pentru unitate / an / subunitate (bara de titlu)

**Inchis 18.12.2026, dupa ce operatorul l-a rulat si l-a verificat.**

Cererea operatorului (18.12.2026): schimbarea unitatii nu actualiza E-Factura. Plan: `docs/PLANS/PLAN_CONTEXT_CAPBAR.md`
(presupunerile din sectiunea 8 confirmate de operator).

## Ce s-a schimbat si de ce

Cauza (citita in cod): schimbarea unitatii nu declansa niciun mesaj (`Populate` tacea), iar paginile E-Factura luau anul o
singura data din constructor; token-ul arata deja spre baza noua, deci o pagina ramasa deschisa arata unitatea veche si salveaza
in cea noua.

- `SessionContext.ContextChanged` (inlocuieste `PeriodChanged`): `ContextChangedEventArgs` cu `Kinds` (`ContextKinds`: Unit / Year /
  Subunit, flags; un mesaj de unitate poarta mereu si Year + Subunit), valorile noi si cele vechi.
- `SessionContext.HoldEvents()`: cat timp scope-ul e deschis nu pleaca nimic; la inchidere pleaca UN mesaj cu tot ce difera fata
  de starea de la deschidere. Folosit la schimbarea unitatii (`SchimbaUnitateaAsync`), la schimbarea anului din bara si in
  `ChangeYearAsync` (machete): paginile aud mesajul cand catalogul, subunitatile, setarile si arborele sunt la locul lor.
- `IContextAware` / `ContextReaction` / `IContextIndependent` (`Avacont/IContextAware.vb`) si `AvacontMain.Context.vb`: fereastra
  principala asculta mesajul O SINGURA DATA si il da fiecarei pagini deschise (si celor puse deoparte).
  - `Rebuilds`: pagina se inchide si se deschide din nou prin registrul de machete, pe unitatea / anul nou; pagina care era in fata
    revine in fata, cea pusa deoparte ramane deoparte.
  - Inainte de schimbarea unitatii / anului (`ConfirmContextChangeAsync`, chemat din `SchimbaUnitateaAsync` si din handlerul
    anului) fiecare pagina `IContextAware` e intrebata (`CanFollowAsync`); o pagina care nu e nici `IContextAware`, nici
    `IContextIndependent` se inchide inainte de schimbarea UNITATII; daca nu se inchide (modificari nesalvate), schimbarea e
    refuzata cu mesaj, selectorul ramane unde era.
- Pagini `IContextAware` (Rebuilds la Unit sau Year): `FacturiForm` (Vanzare; `CanFollowAsync` = intrebarea ei Da/Nu/Anuleaza pe
  factura nesalvata), `FacturiCumparareForm`, `VerconForm`, `ExtraseForm`. `HelpForm` si `IstoricVersiuniPage` = `IContextIndependent`.
- Cei 6 abonati vechi (`ClasificatiiVenituriView`, `ClasificatiiBugetView`, `PlanContForm`, `SablonOperatiiView`,
  `SablonSalariiView`, `ModificareOperatiiForm`) si `PopupPeriod` au trecut pe `ContextChanged`, cu acelasi comportament.
- Clasificatiile (`ClasificatiiForm`) si ferestrele cu `PopupPeriod` sunt modale: selectorii barii sunt blocati cat ele sunt
  deschise, deci unitatea nu se poate schimba sub ele; raman legate prin sesiunea lor proprie.
- Ajutor: `HelpContent/contabil/autentificare.md`, sectiunea «După conectare: anul și subunitatea» (eticheta 0097-18).
  Sub-slice `0000-NN` nu a fost dat de operator: de numerotat.

## Fisiere atinse

`src/KBot.Common/SessionContext.vb`; `src/KBot.App/Avacont/IContextAware.vb` (nou), `AvacontMain.Context.vb` (nou, `<Compile Update>`
in `KBot.App.vbproj`), `AvacontMain.vb`, `PopupPeriod.vb`; `KBotForm/KbotForm.Units.vb`, `KbotForm.Periods.vb`,
`Documents/KbotForm.Machete.vb`; `EFactura/Forms/FacturiVanzareForm.vb`, `FacturiCumparareForm.vb`, `VerconForm.vb`;
`Views/Comune/ExtraseForm.vb`; `EFactura/Forms/FacturiVanzareForm.vb` (si inchiderea ferestrei a doua); `Help/HelpForm.vb`, `KBotForm/Views/IstoricVersiuniPage.vb`; cei 6 abonati de mai sus;
`HelpContent/contabil/autentificare.md`. Anulare: `_undo/0097-18/undo.ps1`.

## Teste

Fara teste scrise sau rulate (regula operatorului). `dotnet build src/KBot.App/KBot.App.vbproj -c Debug`: 0 erori, 0 avertismente.
Nimic rulat, nimic vazut pe ecran.

## Neverificat / amanat

- **Nerulat pe ecran:** redeschiderea paginilor E-Factura / Extrase la schimbarea unitatii si a anului; ordinea paginilor
  (cea din fata ramane in fata); intrebarea pe factura nesalvata; mesajul «Fereastra ... nu s-a inchis».
- **Pasul 8 din plan amanat:** `ISubunitHost.SubunitPicked` / `IPlanContHost.SubunitPicked` raman (Plan de conturi, «Contari»);
  subunitatea ajunge deci pe doua cai pana se muta si ele pe `ContextChanged`.
- **Pasul 7 din plan - citit (18.12.2026):** toate fisierele Avacont care citesc `An` / `SourceFilter` / `IdSubunitate` / `SectorSursa`
  au fost deschise si clasate:
  - **ferestre modale** (`KBotModalForm`, deschise cu `ShowModalAsync`; cat sunt deschise, copiii ferestrei principale sunt dezactivati,
    deci unitatea / anul nu se pot schimba sub ele): PlanContForm, SabloaneForm, JurnaleForm, DispozitiiForm, OpuriForm, OperatiiSabloaneForm,
    NotaManualaForm, BurseStatForm, ClasificatiiForm. Paginile din ele (OpuriPage, FacturiPlatiPage, OperatiiDiversePage, SalariiPage,
    BursePage) sunt UserControl-uri ale acestor ferestre; ferestrele ajutatoare (BurseImportForm, SalariiDocumentForm, SalariiStatNouForm) se
    deschid din ele. Nu s-a schimbat nimic.
  - **pagini gazduite** (`ShowPage`): ModificareOperatiiForm (se aude singura de an / subunitate; la unitate e inchisa de plasa de siguranta)
    si NavetaCadreForm (Transport cadre; clasa e modala dar e deschisa ca pagina; la redeschidere isi verifica singura baza / anul /
    subunitatea; la unitate e inchisa de plasa de siguranta; la an / subunitate ramane cum era - SC01-13).
  - **in sine, fara pagini:** AvacontMain.Sidebar (eticheta din panoul lateral), PopupSubunitPicker, KbotForm.* (verificari la deschidere).
  - **Gasit si reparat:** meniul «Unitate» al ferestrei E-Factura Vanzare deschide o a doua fereastra de facturi primite cu `Show(Me)` (nu e
    pagina, nu e modala): ar fi ramas deschisa pe unitatea veche dupa redeschiderea paginii. `FacturiForm_FormClosed` o inchide acum.
  - **Alte ferestre fara modalitate** (`Show(Me)`): «Informatii interne» (se reface singura la golirea arborelui, `KbotForm.Tree.vb`),
    consola / istoricul FOREXE, coada robotului. Coada robotului NU e legata de unitate in cod (`RobotQueue` n-are DbName): joburile ei
    in asteptare nu sunt golite la schimbarea unitatii. **Neverificat ce se intampla cu ele; de hotarat de operator** (nu e atins).
  - **Director** (`DirectorForm`, `DeSemnatRestransForm`): are propriul `Populate` si propria schimbare de unitate; nu e atins.
- `FacturiCumparareForm` / `VerconForm` nu intreaba nimic la inchidere (cum nici azi); un draft de «Contari» nesalvat s-ar pierde la
  redeschidere. De verificat cu operatorul.
- Schimbarea in firul de executie: mesajul pleaca pe firul UI (toate apelurile sunt din UI).

## Corectura mesajelor (18.12.2026, cererea operatorului: nicio eroare tacuta, mesaje in romana normala)

- `AvacontMain.Context.vb`: o pagina care nu se poate reincarca dupa schimbare se inchide SI operatorul primeste mesaj; inainte doar se inchidea.
- `KbotForm.Periods.vb`: verificarea de dinaintea schimbarii anului arata mesaj daca esueaza, iar `CapBar_PeriodChanged` arata mesaj la orice esec; inainte esecul doar se scria in jurnal.
- Anulare: `KbotForm.Units.vb` si `KbotForm.Periods.vb` au fost adaugate la `_undo/0097-18` abia acum (copiile originale luate din `git show HEAD`, fisierele nefiind modificate in git inainte de lucru).
