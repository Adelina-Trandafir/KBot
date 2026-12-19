# SLICE-ADB0-08 — Editor grafic CFP

Stare: aprobat de Adelina, 18.12.2026.

Se continuă ADB0-07. Editorul va înlocui previzualizarea fixă din `CfpStampForm` și va fi disponibil atât în Setări, cât și prin harness-ul ORD local existent.

## Soluțiile refolosite

- `KBotGraphView` oferă conversia coordonatelor, zoomul în jurul cursorului și deplasarea suprafeței. Noul control folosește același mecanism de zoom.
- `PropertyGrid` și `InstalledFontNameConverter` sunt deja folosite în `ThemeEditorForm` și `ThemeOptionsForm`. Se folosesc pentru proprietățile elementului selectat.
- `CfpStampPdf` rămâne generatorul PDF și consumă geometria editată.

## Editorul

- Control nou `KBotGraphicEditor` în `KBot.Controls`, cu model `KBotGraphicLayout` și elemente triunghi/text. Canvas-ul alb reprezintă documentul vectorial, cu coordonate în pt, X spre dreapta și Y spre jos. Pentru text, coordonata Y reprezintă linia de bază; cifra are aliniere centrală.
- Selecție prin click și din lista elementelor. Drag cu mouse-ul modifică exclusiv poziția. Rotița și valoarea procentuală modifică zoomul în jurul cursorului, iar «Încadrează» revine la vedere integrală. Tragerea suprafeței libere permite pan.
- Triunghi: poziție, dimensiuni, culoare și grosime. Cifra și cele patru texte: poziție, font, mărime, culoare, bold, italic, subliniere și aliniere.
- Macheta inițială reproduce propunerile ADB0-07, inclusiv cele patru rânduri.
- Aceleași trasee vectoriale desenează editorul și PDF-ul prin conversie în operații PDF. Fontul se redă prin contururile lui instalate, astfel încât exportul este vectorial și aspectul nu depinde de fonturi instalate la destinatar.
- Macheta se salvează local pentru reutilizare în directorul de setări disponibil deja (`SetariFoldere.DirectorSetari`), în `cfp_stamp_layout.json`. Există o machetă de desen reutilizabilă per utilizator Windows. Se persistă geometria și stilul, iar textele provin din formularul curent. «Salvează macheta» salvează explicit; configurarea reușită a profilului Adobe salvează și macheta. «Macheta implicită» permite reluarea desenului inițial.
- Evenimentele WinForms și operațiile de desenare sunt protejate cu `Try/Catch`, jurnalizare `GlobalErrorLog` și rezultate normale pentru date previzibil invalide.

Proba se face în harness-ul existent, la solicitarea explicită a Adelinei. Nicio comandă de test sau compilare nu este lansată de agent în această lucrare.

## Implementare

`KBotGraphicLayout.vb` și `KBotGraphicEditor.vb` sunt în `src/KBot.Controls/GraphicEditor`. `CfpStampForm` integrează editorul și sheet-ul de proprietăți, cu panouri redimensionabile, iar `CfpStampLayoutStore` și `CfpStampPdf` folosesc același model pentru salvare și export. Pozițiile textului și ale cifrei sunt ancore de linie de bază, în pt. Dacă un element depășește marginea paginii, exportul raportează elementul exact în formular, înainte de a scrie fișierul. Proba vizuală și compilarea rămân de făcut la solicitarea Adelinei.

Prima probă vizuală a arătat că sheet-ul rămânea alb în tema întunecată. `CfpStampForm.OnThemeChanged` folosește acum paleta curentă, după modelul existent `ThemeEditorForm` / `SetariTemaView`, pentru fundal, text, categorii, separatori, zona de ajutor și selecție. Corecția se aplică la deschiderea formularului și la schimbarea temei.

## Raportul graficii în rubrica Adobe

Proba Adelinei arată o rubrică cu raport interior de aproximativ 5:1. Pagina graficii era 250 × 40 pt (6,25:1), iar încadrarea proporțională din Adobe lăsa spațiu vertical. Editorul include acum «Raport rubrică (L/Î)», implicit 5,00. La acest raport pagina exportată are 250 × 50 pt. Pozițiile și stilurile machetei salvate sunt păstrate, iar desenul este scalat vertical identic în previzualizare și PDF. Coordonatele mouse-ului sunt convertite înapoi în spațiul machetei. Machetele salvate înainte de introducerea raportului preiau valoarea 5,00 la încărcare; aceasta poate fi ajustată și salvată pentru rubrici cu alte proporții. Profilul Adobe se actualizează folosind comanda de configurare existentă și aspectul se aplică la următoarea semnare. Marginea proprie a rubricii din Adobe rămâne dependentă de formular.

## Editarea prin tastatură

Cu editorul focalizat și un element selectat, săgețile deplasează elementul cu 0,5 pt, iar Ctrl + săgeți cu 0,1 pt. Shift + săgeți modifică dimensiunea cu 0,5 pt, iar Ctrl + Shift + săgeți cu 0,1 pt. La triunghi, stânga/dreapta micșorează/mărește lățimea, iar sus/jos micșorează/mărește înălțimea. La text și cifră, Shift + sus/dreapta mărește fontul, iar Shift + jos/stânga îl micșorează. Proprietățile se actualizează imediat; comenzile folosesc coordonatele machetei, independente de zoom. Selectarea din lista elementelor transferă focusul în editor.

## Undo/Redo

Ctrl + Z anulează ultima modificare a machetei și Ctrl + Y o reface. `CfpStampForm` păstrează în memorie stările geometriei și stilului prin serializarea existentă din `CfpStampLayoutStore`. Se înregistrează fiecare editare prin tastatură, fiecare tragere completă cu mouse-ul, modificările din proprietăți, raportul rubricii și revenirea la macheta implicită. O modificare nouă după Undo elimină istoricul Redo. La restaurare se păstrează selecția și zoomul manual. Zoomul, deplasarea suprafeței, selecția și textele introduse în antet nu intră în istoric. Salvarea și configurarea Adobe folosesc macheta curentă; istoricul există pe durata deschiderii formularului.

## Varianta cu textul semnăturii Adobe

Se poate alege din același formular între grafică integrală și grafică în stânga cu textul semnăturii în dreapta. Varianta 2 are un canvas grafic de 125 × 40 pt în coordonatele editorului (250 × 40 pt cu tot cu zona de previzualizare). Raportul rubricii rămâne raportul întreg, iar exportul la raportul implicit 5:1 are 125 × 50 pt. Triunghiul, cifra și cele patru rânduri din stânga rămân editabile. Titularul CFP este ascuns, iar mențiunea CONTROL FINANCIAR PREVENTIV PROPRIU este împărțită pe două rânduri. În dreapta este afișat un exemplu de text; Adobe completează efectiv numele din certificat și data cu ora și fusul orar, conform opțiunii aprobate de Adelina. Formatul datei semnăturii native Adobe nu poate fi separat de oră. [Documentația Adobe privind aspectele semnăturii](https://www.adobe.com/devnet-docs/acrobatetk/tools/DigSigDC/appearances.html) · [Răspuns Adobe privind schimbarea formatului datei](https://community.adobe.com/questions-12/date-format-in-sign-with-certificate-1514371).

Se păstrează un singur design activ și același nume de profil Adobe. Configuratorul actualizează profilul găsit și activează sau dezactivează Name și Date în funcție de variantă. Macheta locală existentă stochează varianta aleasă; fișierele salvate anterior sunt citite ca varianta 1. Schimbarea variantei încarcă macheta implicită corespunzătoare, păstrează raportul rubricii și intră în istoricul Undo/Redo. Nu se creează un al doilea profil cu sufix de variantă.

## Tratarea erorilor

La cererea Adelinei, protecția `Try/Catch` este extinsă la operațiile de automatizare Adobe, inclusiv comenzile UI Automation individuale, căutările cu așteptare și callback-urile native. Eșecurile raportează operația concretă și mesajul excepției, iar așteptarea reîncearcă atunci când Adobe reconstruiește un element. Editorul, schimbarea machetei, istoricul Undo/Redo, serializarea, desenarea vectorială în PDF, eliberarea resurselor și evenimentele harness-ului jurnalizează erorile în `GlobalErrorLog`. Erorile de serializare nu înlocuiesc starea salvată sau intrarea validă din istoric. Revocarea sau eșecul unei operații păstrează comenzile formularului utilizabile, inclusiv la finalizarea operației asincrone.

## Rotația elementelor

Fiecare element are proprietatea `RotationDegrees` (Unghi, în grade), implicit zero. Rotația se aplică individual în jurul centrului conturului elementului, în coordonatele fizice ale paginii de ieșire. `KBotGraphicLayout.CreateElementPath` produce același contur rotit pentru editor, selecția cu mouse-ul și exportul PDF, ținând cont de raportul rubricii. Unghiul este salvat în macheta existentă și inclus în istoricul Undo/Redo; machetele anterioare păstrează unghiul zero. Ajutorul editorului actual `CfpSignatureForm` explică proprietatea.

Elementul selectat afișează un contur de selecție orientat la unghiul său și un mâner rotund. Tragerea mânerului rotește doar acel element, cu precizia de 0,1°, folosind același centru ca exportul PDF. `ElementRotated` actualizează proprietățile pe durata tragerii, iar `EditCompleted` înregistrează o singură modificare Undo/Redo la încheierea gestului. Dimensiunea mânerului este independentă de zoom.

## Redimensionare și compunerea liberă a machetei

- Colțurile pătrate ale selecției redimensionează elementul cu colțul opus fix, inclusiv după rotire. Textul păstrează proporțiile prin modificarea fontului; linia are două mânere la capete și lungime proprie. Alt + săgeți rotește cu 1°, Alt + Shift + săgeți cu 0,1°. O redimensionare continuă cu mouse-ul intră ca un singur pas Undo/Redo.
- Proprietatea «Text» permite conținut personalizat pentru orice text din desen. «Text automat» revine la valoarea preluată de la formular pentru câmpurile predefinite, păstrând legăturile existente. Textul personalizat se serializează și se exportă identic cu previzualizarea.
- `CfpSignatureForm` oferă «Adaugă element…» cu Text, Linie, Triunghi, Cerc și un buton de eliminare pentru elementele adăugate. `KBotGraphicLayout.AdditionalElements` este o colecție ordonată, cu tipul fiecărui element serializat. Câmpurile predefinite și machetele vechi rămân compatibile. Toate elementele folosesc același contur vectorial pentru editor și PDF, inclusiv grosimea, culoarea, rotația și dimensiunile. Inserarea/eliminarea și editările de text sunt incluse în istoricul existent.

## Meniurile contextuale ale editorului

Click dreapta pe un element selectează elementul și deschide `CustomPopup` cu Copiază, Lipește, Duplică și Șterge. Copierea folosește clipboardul Windows cu format dedicat KBOT, păstrând geometria, stilul și textul vizibil. Lipirea și duplicarea creează elemente independente, cu identificatori unici. Ștergerea elimină elementele suplimentare, iar câmpurile predefinite sunt marcate ca șterse și omise la desen/export, păstrând compatibilitatea machetelor și istoricul Undo/Redo.

Click dreapta pe fundalul editorului, inclusiv în afara zonei albe, deschide `CustomPopup` cu Adaugă element, Lipește, Raport semnătură (5/1 și 6.2/1), Zoom (introducere numerică) și Centrează. Submeniul Adaugă element folosește mecanismul `CustomPopup`, cu Text, Linie, Triunghi și Cerc. Elementul nou sau lipit este poziționat lângă locul clickului, în zona grafică disponibilă. Lipește este disponibil când clipboardul conține un element grafic KBOT. Pictogramele indicate de Adelina sunt copiate din `Surse/ICONS` în resursele aplicației și înregistrate în `Resources.resx` / `Resources.Designer.vb`.

Cu editorul grafic focalizat, Ctrl + C, Ctrl + V, Ctrl + D și Del folosesc comenzile de copiere, lipire, duplicare și ștergere ale meniului contextual. Lipirea din tastatură deplasează copia cu 2 pt față de poziția copiată, în limitele machetei. Câmpurile de editare a proprietăților păstrează comenzile lor native de text.

## Selecție multiplă și aliniere

Ctrl + click adaugă sau scoate elemente din selecție. Ultimul element selectat este referința, marcată cu contur continuu. Celelalte au contur întrerupt. Clickul și clickul dreapta pe un membru păstrează grupul, iar tragerea și săgețile deplasează grupul împreună. Panoul de proprietăți afișează referința. Meniul contextual de grup conține Centrează (orizontal/vertical), Aliniază (dreapta/stânga/sus/jos), Aceeași înălțime și Aceeași lățime, cu pictogramele indicate de Adelina.

Comenzile folosesc conturul rotit al fiecărui element, extins cu grosimea conturului, și păstrează poziția referinței. Egalizarea textului și a formelor rotite oblic păstrează proporțiile, iar formele aliniate cu axele își modifică dimensiunea cerută. Linia perpendiculară pe axa cerută își poate modifica grosimea. Dacă o dimensiune nu poate fi egalată, se restabilește întregul grup. Fiecare comandă și fiecare deplasare a grupului formează o singură modificare Undo/Redo. Selecția se reface după cheile elementelor la restaurarea machetei. Comenzile de rotire individuală, redimensionare individuală, copiere, duplicare și ștergere se folosesc cu un singur element selectat.

## Câmpurile automate ale textului

Fiecare element text, inclusiv cele adăugate ulterior, are proprietatea «Tip câmp automat» cu Numele unității, Numele semnatarului și Numărul ștampilei. «Text automat» activează/preia câmpul ales, iar textul manual rămâne stocat pentru revenirea la modul manual. Machetele vechi preiau sursele corespunzătoare pentru instituție, titular și cifră; mențiunile fixe devin text manual. Alegerea se salvează și se folosește la export, Undo/Redo, copiere și inserarea în alte machete. Descrierile proprietăților X, Y, Text și Text automat sunt actualizate conform cererii Adelinei.

`KBotGraphicTextDescriptionProvider` face proprietățile din sheet editabile în funcție de modul textului: «Text» în modul manual și «Tip câmp automat» în modul automat. Schimbarea modului actualizează imediat starea ambelor proprietăți.

Meniul zonei albe conține și «Centrează», cu pictograma `center.png`, care folosește `FitToView`. Banda de deasupra desenului, inclusiv titlul, și comenzile de zoom, raport, centrare, adăugare și ștergere din formular au fost eliminate. Editorul ocupă integral panoul de desen; selectorul elementului și proprietățile rămân în panoul din dreapta. Comenzile eliminate sunt disponibile prin meniurile contextuale și combinațiile de taste existente.

Meniul de fundal se deschide prin click dreapta pe întreaga suprafață a editorului, inclusiv în afara paginii desenului. Un element este identificat numai în zona grafică vizibilă; în rest se folosește meniul de fundal. Elementele adăugate din afara paginii sunt poziționate în limitele machetei.
