# PLAN 0097-18 - un singur mesaj pentru unitate / an / subunitate (bara de titlu)

Cererea operatorului (18.12.2026): cand se schimba unitatea, E-Factura nu se actualizeaza. Un sistem unitar prin
care schimbarea valorilor din bara de titlu (unitate, an, subunitate) ajunge la TOATE ferestrele abonate:
E-Factura, Extrase, Clasificatii si ce mai e nevoie.

Planul nu tine progresul; progresul e in `state/KBOT_STATUS_0090-0099.md`, linia 0097-18.

## 1. Ce exista azi (citit in cod)

| Ce | Unde | Ce face |
|----|------|---------|
| `SessionContext.PeriodChanged` | `KBot.Common/SessionContext.vb` | Mesaj la schimbarea anului sau subunitatii (`SelectSubunit`). **Nu** anunta unitatea. |
| `SubunitPicked` | `ISubunitHost`, `IPlanContHost`, `KbotForm.Subunit.vb` | Al doilea mesaj pentru aceeasi subunitate (Plan de conturi, «Contari»). |
| Schimbarea unitatii | `KbotForm.Units.vb` `SchimbaUnitateaAsync` | `Populate` (fara mesaj) + `DeschideUnitateaCurentaAsync` (reincarca doar shell-ul: ani, subunitati, setari, arbore). |
| An in E-Factura | `FacturiCumparareForm`, `FacturiVanzareForm`, `VerconForm`, `EFacturaTree`, `KeReceptiiView` | Anul intra o singura data prin constructor / `Initialize` si ramane. |
| Extrase | `ExtraseForm.Load` -> `panel.Reincarca()` | Citeste o data, la deschidere. |
| Abonati la `PeriodChanged` | 5 pagini Avacont (Clasificatii bugetare, Clasificatii venituri, Plan de conturi, Sablon operatii, Sablon salarii, Modificare operatii) | Fiecare cu `AddHandler`/`RemoveHandler` scrise de mana. |
| Pagini care doar CITESC sesiunea (an / sursa / subunitate) si nu asculta | ~25 fisiere Avacont (Operatii, OPuri, Salarii, Burse, Dispozitii, Naveta, Parteneri...) | Vezi sectiunea 6. |

Riscul: dupa schimbarea unitatii, token-ul arata deja spre baza noua. O pagina deschisa ramasa pe date vechi afiseaza
unitatea veche, dar salveaza in cea noua.

## 2. Mesajul unic

`SessionContext.ContextChanged` (`EventHandler(Of ContextChangedEventArgs)`):

- `Kinds` (`ContextKinds`, Flags): `Unit`, `Year`, `Subunit` (se pot combina);
- valorile noi: `DbName`, `NumeUnitate`, `An`, `Choice`;
- valorile vechi pentru ce s-a schimbat (`OldAn`, `OldChoice`, `OldDbName`), ca o pagina sa poata decide.

`PeriodChanged` dispare (nume vechi): cei 6 abonati trec pe `ContextChanged` fara sa-si schimbe comportamentul
(reactioneaza la `Year` / `Subunit` ca pana acum).

**Un singur mesaj pe operatie.** `SessionContext.HoldEvents()` returneaza un `IDisposable`: cat timp e deschis,
`Populate` / `SelectSubunit` NU declanseaza nimic, iar la inchidere iese UN mesaj cu totul adunat (ce difera fata
de starea de la inceput). Folosit de `SchimbaUnitateaAsync`: mesajul pleaca dupa ce anii, subunitatile, setarile si
arborele noii unitati sunt citite - paginile gasesc contextul complet, nu pe jumatate. Aceeasi regula si la schimbarea
anului din bara (an + arbore). Daca unitatea nu are perioade, mesajul `Unit` pleaca oricum.

`Populate` nu mai e locul unde se «schimba» unitatea pentru abonati: doar memoreaza ca `DbName` e altul.

## 3. Abonarea: o singura cale

1. **`IContextAware`** (pagini gazduite in `AvacontMain`): `Function OnContextChangedAsync(e) As Task` si
   `Function CanFollowAsync(kinds) As Task(Of Boolean)`. Raspunsul din `OnContextChangedAsync` vine prin
   `ContextReaction`: `Reloaded` / `Closes` / `Ignores`.
2. **`AvacontMain` abonat o singura data** la `ContextChanged`; parcurge `_pages` (cele puse deoparte inclusiv) si
   shell-ul, nu fiecare pagina cu `AddHandler`-ul ei. Pagina nu se mai poate «uita» sa se desabonze.
3. **Ferestrele cu sesiune proprie** (`PopupPeriod`: modale / maximizate) isi pastreaza abonamentul, prin ajutorul
   `ContextSubscription.Attach(control, session, handler)` (se leaga la `HandleCreated`, se desface la `Disposed`,
   ruleaza pe firul UI).
4. **Plasa de siguranta:** dupa un mesaj `Unit`, orice pagina care nu implementeaza `IContextAware` si nu e
   marcata «independenta de unitate» (Setari, Ajutor, jurnal) se inchide cu un mesaj clar. Nu mai ramane niciodata
   o pagina cu datele altei unitati.
5. `ISubunitHost.SubunitPicked` / `IPlanContHost.SubunitPicked` se muta pe `ContextChanged`; evenimentul vechi
   dispare dupa ce «Contari» si Plan de conturi trec (un singur mecanism).

## 4. Inainte de schimbare (date nesalvate)

`CapBar_SelectorChanged` (unitate) si `CapBar_PeriodChanged` (an) intreaba mai intai paginile cu
`CanFollowAsync`: pagina cu ceva nesalvat afiseaza intrebarea ei (Salveaza / Renunta / Anuleaza prin
`KBotMessage`). La Anuleaza, selectorul ramane unde era si nimic nu se schimba. Dupa ce toate pagini
raspund «da», schimbarea merge. Asa nu se mai pierde nimic si nu se ajunge in situatia «token-ul e pe baza noua,
pagina e pe cea veche».

## 5. Ce face fiecare pagina (propunere; de confirmat de operator)

| Pagina | Unit | An | Subunitate |
|--------|------|----|------------|
| E-Factura Vanzare / Primite / Vercon / Receptii | reincarca | reincarca (anul nou intra in `EFacturaTree`, `KeReceptiiView`, `FacturiCumparareView`; titlul si referinta din istoric se schimba) | ignora (doar «Contari» o foloseste) |
| E-Factura «Contari» | reincarca | reincarca | urmeaza (ca azi) |
| Extrase | reincarca | ignora | ignora |
| Clasificatii bugetare / venituri | reincarca | ca azi | ca azi |
| Plan de conturi, Sabloane, Modificare operatii | reincarca | ca azi | ca azi |
| Operatii, OPuri, Salarii, Burse, Dispozitii, Naveta, Parteneri | se verifica una cate una (sectiunea 6) | idem | idem |
| Setari / Ajutor / jurnale | ignora | ignora | ignora |

Pagina cu date nesalvate: vezi sectiunea 4. Pagina ale carei date nu au sens in alta unitate: `Closes`, cu mesaj.

## 6. Pasi (ordinea de lucru, fiecare incheiat cu build curat)

1. `ContextChanged`, `ContextKinds`, `ContextChangedEventArgs`, `HoldEvents` in `SessionContext`; cei 6 abonati
   si `PopupPeriod` trec pe el; `PeriodChanged` sters. Comportament identic cu azi.
2. `SchimbaUnitateaAsync` si schimbarea anului din bara pun `HoldEvents`; mesajul `Unit` pleaca la sfarsit.
3. `IContextAware` + `ContextReaction` + dispecerul din `AvacontMain` + plasa de siguranta (pagina neinregistrata
   se inchide la `Unit`).
4. E-Factura: anul si unitatea devin schimbabile (`SetYear` pe `EFacturaTree`, `KeReceptiiView`,
   `FacturiCumparareView`, `FacturiVanzareForm`, `VerconForm`); titlurile; referinta din istoricul de machete se
   inlocuieste (`NotePageOpen` stie deja sa inchida linia veche la schimbarea anului).
5. Extrase si Clasificatii pe `IContextAware`.
6. `CanFollowAsync` + intrebarea inainte de schimbare (sectiunea 4).
7. Inventar: cele ~25 pagini care citesc sesiunea - fiecare e clasata (reincarca / inchide / ignora) si trecuta
   in tabelul din worklog. Ce nu e acoperit in trecerea aceasta ramane la «Open threads», nu se ascunde.
8. `SubunitPicked` se muta pe `ContextChanged` («Contari», Plan de conturi); evenimentul vechi dispare.
9. Ajutor: sectiunea despre bara de titlu (schimbarea unitatii / anului) cu eticheta `0097-18`; procedura in
   `docs/HELP_SYSTEM.md` §4 (sub-slice 0000-NN dat de operator, sau «Ajutor de actualizat» in 0000 Open threads).

## 7. Reguli de cod (din CLAUDE.md)

- `Option Strict On`, fara `Namespace`, engleza in cod, ASCII in nume si comentarii; romana cu diacritice doar in
  textele pe care le citeste operatorul (`KBotMessage`).
- Parametri si variabile noi cu prefix `k_`.
- Handler-ele de UI: log + swallow (`GlobalErrorLog.Write`); metodele de graniță risca: log + `Throw`.
  Un handler al mesajului nu arunca niciodata (documentat pe eveniment).
- Orice mesaj catre operator prin `KBotMessage.Show`.
- Fisiere cu parti noi (`*.Context.vb`): `<Compile Update>` cu `SubType Code` + `DependentUpon` in `.vbproj`.
- Fisiere sub ~700 de linii, impartite pe responsabilitati.
- Fara teste scrise sau rulate (regula operatorului); doar build al `src`. Copii + `undo.ps1` in `_undo/0097-18/`
  inainte de prima modificare (fara Git).

## 8. Presupuneri de confirmat

- La schimbarea UNITATII, paginile de lucru E-Factura se **reincarca singure** pe unitatea noua (nu se inchid).
- Un mesaj `Unit` inseamna si «an / subunitate noi», chiar daca valorile arata la fel (alta unitate, alt catalog).
- Schimbarea e refuzata (selectorul se intoarce) cat timp o pagina are date nesalvate si operatorul zice «Anuleaza».

## 9. Neacoperit / de verificat

- Nu am citit inca cele ~25 de pagini Avacont care doar citesc sesiunea; clasarea lor e pasul 7.
- Nu am citit `FacturiVanzareForm.Arbore.vb` / `.Trimitere.vb`: cat de usor intra anul nou in arbore si in lista.
- `PeriodChanged` apare in 12 fisiere din tot `src` (verificat 18.12.2026), niciunul in `KBot.Tray`; in plus fata de
  cei 6 abonati din sectiunea 1 sunt `KbotForm.Machete.vb` (comentariu), `KbotForm.Periods.vb` / `KbotForm.Subunit.vb`
  (nume de handler) si `VerconRapoarteForm.vb` (metoda proprie `PeriodChanged()`, nu mesajul sesiunii).
