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
