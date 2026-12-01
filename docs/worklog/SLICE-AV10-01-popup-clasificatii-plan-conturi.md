# SLICE-AV10-01 -- «Clasificatii» si «Plan de conturi» ca ferestre peste fereastra principala (popup)

01.12.2026, cererea Adelinei: «hai sa incercam view-urile clasificatii, conturi si parteneri sa le facem popwindows», apoi
«cumva sa putem da undo usor daca nu imi place». Este o **proba**: se poate anula (vezi «Anulare»).

## Ce s-a schimbat si de ce

- «Parteneri» era deja fereastra modala (0093-06): **neschimbata**.
- `ClasificatiiForm` si `PlanContForm` mostenesc acum `KBotModalForm` si se deschid cu `ShowModalAsync`, ca «Parteneri». Nu mai sunt
  pagini si nu mai intra in «Machete deschise» / istoric (`MachetaType` cu `False`). Butoanele lor din ribbon merg prin `IViewRibbon`.
- Bara de titlu a aplicatiei e blocata sub o fereastra modala, iar ambele ferestre se luau dupa sursa de acolo. De aceea fiecare are
  pe bara ei selectorul «Sursa/Sector» (cu aceleasi alegeri, inclusiv «Toate»), iar «Plan de conturi» si selectorul «Subunitate».
  Pornesc de la alegerea din fereastra principala si schimba **numai fereastra**: `PopupPeriod` tine o copie a sesiunii, pe care o
  asculta paginile (codul lor nu s-a schimbat). Anul este cel de la deschidere.
- `PlanContForm` nu mai depinde de `IPlanContHost` (interfata ramane, o foloseste `ModificareOperatiiForm`). Implementeaza
  `IPopupCaptionContext` pentru fereastra marita.
- Tutorialele de clasificatii: `ClasificatiiForm` e gazda de tutorial (`ClasificatiiForm.Tutorial.vb`); pasii care arata un buton din
  ribbon au `dim: ring`. Capturile pentru ajutor deschid «Clasificatii» dupa ce metoda se intoarce, ca la «Parteneri».
- Ajutor: `contabil.nomenclatoare.clasificatii`, `contabil.nomenclatoare.plan-conturi`, `contabil.fereastra`, panoul lateral,
  «Acasa», cele trei tutoriale `clasificatii-*`. Etichete `AV10-01`. **Nu s-a ales o sub-felie `0000-NN`** (o alege Adelina);
  `help-version.txt` si data «Ajutorul e la zi pana la» nu au fost atinse.

## Fisiere

- Nou: `src/KBot.App/Avacont/PopupPeriod.vb`, `src/KBot.App/Avacont/Nomenclatoare/ClasificatiiForm.Tutorial.vb`.
- `Avacont/Nomenclatoare/ClasificatiiForm.vb`, `.Designer.vb`
- `Avacont/Configurari/PlanCont/Views/PlanContForm.vb`, `.Designer.vb`; `Avacont/Configurari/PlanCont/KbotForm.PlanCont.vb`
- `KBotForm/Navigation/KbotForm.Nomenclatoare.vb`, `KBotForm/Documents/KbotForm.Machete.vb`, `KBotForm/Help/KbotForm.HelpCapture.vb`
- `KBot.App.vbproj`; `HelpContent/` (cele de mai sus).

## Teste

- `dotnet build src/KBot.App/KBot.App.vbproj`: reusit, 0 avertismente, 0 erori.
- Nimic rulat si nimic vazut pe ecran; nu s-au scris si nu s-au rulat teste.

## Neverificat / ramas

- De probat: deschiderea din ribbon si din meniu; butoanele din ribbon; schimbarea sursei si a subunitatii (si cu modificari
  nesalvate); fereastra marita; «Inchide» cu modificari nesalvate; cele trei tutoriale si turul «Clasificatii».
- La «Clasificatii» (pagina «Venituri»), o schimbare de sursa facuta cat pagina inca se incarca este ignorata de pagina (la fel se
  purta si inainte, cu bara aplicatiei).
- Captura `clasificatii` de refacut (marcata cu `redo:`).

## Anulare

`_undo/AV10-01/undo.ps1` pune la loc fisierele dinaintea felie si sterge fisierele noi. Un fisier modificat dupa aceasta felie este
lasat neatins si numit. Folderul `_undo/` nu se adauga in Git; se sterge cand proba este acceptata.
