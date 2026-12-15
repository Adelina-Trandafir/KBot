# SLICE-SC01-13 — Transport cadre: «Traseu» tastat, autoturism pe localitate, oraș din buletin, document din nomenclator, casete fără aer vertical, toate butoanele în ribbon

Cererea operatorului, 15.12.2026 (slice dat de operator: SC01-13).

## Ce s-a schimbat și de ce
1. **«Traseu» se poate tasta**, după denumire și după numărul rutei (`NavetaTariffForm`: `cmbTraseu` editabil, `FindAsYouType`; la fel stațiile).
2. **Autoturism propriu**: în loc de traseu se aleg **localitatea de plecare** (pornește de la orașul din buletin al persoanei) și **localitatea de sosire**,
   apoi produsul; serverul găsește traseul cu **tariful cel mai mic** între ele (nomenclatorul are tarife în lei, nu kilometri; tariful ține loc de
   distanță, ales de operator). Rute noi `GET /statii` și `GET /drum-scurt` (`catalog.station_names`, `catalog.shortest`).
3. **Oraș din buletin**, separat: coloană nouă `Persoane.Oras` (script `SC01_13_01_persoane_oras.sql`), casetă în «Persoană nouă», coloană în
   «Nomenclatoare > Persoane», citit în pontaj (`oras`) ca să-l primească fișa decontului.
4. **Toate casetele text** din ferestrele de transport: `TextPadding = (8, 0, 8, 0)` în Designer (fără aer vertical; textul nu se mai taie).
5. **Document justificativ**: cu tarif din catalog se completează singur din nomenclatorul CJ Prahova (luna, traseul, stațiile, fișierul, pagina) și este
   numai de citit.
6. **Toate butoanele în ribbon**: dialogurile n-au subsol (Approval, NewMonth, Person, Presence, Expense, Tariff); «Salvare» / «Renunță» sunt
   butoanele standard (`NavetaDialogRibbon`), iar «Alege tarif», «Caută», «Citește tariful» și, în fereastra principală, «Adaugă pontaj / decont»
   și «Reîncarcă» sunt butoane noi în `AvacontMain` (chei `naveta_*`); «Salvează» al lunii este «Salvare». Dialogurile se deschid prin
   `AvacontMain.ShowModalAsync`, ca «Nomenclatoare».

## Fișiere
- `PYTHON/routes/avacont/introducere_date/transport_cadre/` — `routes.py`, `catalog.py`, `storage.py`
- `sql/AVACONT/IntroducereDate/TransportCadre/SC01_13_01_persoane_oras.sql` (nou)
- `src/KBot.Domain/.../NavetaCadre.vb`, `src/KBot.Api/.../ApiClient.NavetaCadre.vb`
- `src/KBot.App/Avacont/IntroducereDate/TransportCadre/` — `NavetaUi.vb` (+ `NavetaDialogRibbon`), toate cele opt ferestre (cod + Designer),
  `NavetaCadreForm.*`, `Views/NavetaPersoaneView.*`, `Views/NavetaNewMonthForm.*`
- `src/KBot.App/Avacont/AvacontMain.Designer.vb`, `AvacontMain.vb` (cinci butoane noi, chei în `ViewGroupKeys`)
- Ajutor: `HelpContent/contabil/nomenclatoare/transport-cadre.md` ([0000-269](SLICE-0000-269-ajutor-transport-cadre-ribbon-oras.md))

## Rezultate
Build `KBot.App` (Debug, într-un folder separat) 0 avertismente / 0 erori; `py_compile` pe cele trei fișiere Python. Fără teste (regula operatorului).

## Nerulat / nevăzut / deschis
- **SQL nerulat**: `SC01_13_01_persoane_oras.sql` pe TOATE BAZELE, înainte de a publica serverul (pontajul citește `Persoane.Oras`); apoi «Triggere» în KBotAdmin pentru `Persoane`.
- Server nepublicat; aplicația nu a fost rulată: butoanele din ribbon pe dialoguri, scurtăturile și «traseul cel mai scurt» sunt neprobate.
- Persoanele existente n-au oraș (NULL): la autoturism localitatea de plecare se alege atunci din listă. Nu există încă o fereastră de modificare a unei persoane.
- Potrivirea orașului cu o stație (fără diacritice, egal sau «începe cu») doar propune; operatorul vede și poate schimba alegerea.
- Fără debugger/bancul DevHarness dialogurile n-au butoane (ribbon-ul e al `AvacontMain`), ca «Nomenclatoare».

## Corectură (15.12.2026): butoanele paginii
După ce «Transport cadre» a devenit pagină, «Persoană nouă», «Nomenclatoare», «Adaugă pontaj / decont» și «Reîncarcă» nu mai porneau nimic: o pagină își primește butoanele din ribbon printr-o listă de chei din `AvacontMain.Ribbon_ItemClicked`, iar cheile `naveta_*` lipseau din ea. Adăugate acolo.

## Excepție (15.12.2026): «Adaugă lună»
Fereastra «Adaugă lună» (`NavetaNewMonthForm`) are din nou butoanele ei, «Renunță» (stânga) și «Salvează» (dreapta), cu iconițele din ribbon (`Everaldo_..._cancel`, `save_32`), scoase din ribbon; fereastra a crescut la 320 px lățime. Celelalte dialoguri rămân pe ribbon.

## Completare (15.12.2026): «Transport cadre» devine view simplu
Cererea operatorului: fereastra popup de transport devine view simplu. `NavetaCadreForm` nu se mai deschide prin `ShowModalAsync`, ci ca **pagină**
a ferestrei principale (`ShowMachetaPage`, ca «Modificare operații»): una singură, rămâne deschisă când treci la altă pagină, se închide cu «Închide»
din ribbon. Dialogurile ei (pontaj, decont, tarif, persoană, lună, hotărâre CA, «Nomenclatoare») rămân modale peste pagină.
- `KbotForm.TransportCadre.vb`: `DeschideTransportCadre` (Sub); aceeași pagină se readuce în față dacă unitatea, anul și subunitatea sunt aceleași,
  altfel se închide (cu întrebarea despre modificări nesalvate) și se deschide una nouă.
- `KbotForm.Machete.vb`: tipul `transport_cadre` înregistrat în registru (istoric); `AvacontMain.vb`: butonul din ribbon prin `OpenRegistered`.
- Pe «Toate»: fără `PopupSubunitPicker` (era pentru bara ferestrei); pagina avertizează, desface lista de subunități din bara aplicației și își citește
  lunile după alegerea făcută acolo (`NavetaCadreForm`: `MainBar_SelectorChanged`). După alegere pagina rămâne pe acea subunitate chiar dacă bara se schimbă.
- Build `KBot.App` 0 avertismente / 0 erori; neprobat pe ecran. Ajutorul `transport-cadre.md` actualizat (0000-269).
