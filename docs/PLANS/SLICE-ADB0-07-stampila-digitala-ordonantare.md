# SLICE-ADB0-07 — Ștampilă digitală CFP pe ordonanțarea de plată

Stare: implementare autorizată, 18.12.2026. Configurarea automată și bancul local sunt implementate. Compatibilitatea cu dialogurile Adobe din instalarea Adelinei rămâne de probat în banc.

## 1. Rezultatul urmărit

În dreptul semnăturii CFP propriu din PDF-ul ordonanțării de plată apare o reprezentare grafică a sigiliului personal, inspirată de ștampila triunghiulară din fotografia furnizată. Imaginea este inclusă de Adobe în document la aplicarea semnăturii nr. 3.

Persoana desemnată acordă viza folosind certificatul său, în rubrica deja existentă a formularului Ministerului Finanțelor. La decizia Adelinei din 18.12.2026, aspectul vizibil conține denumirea instituției, mențiunea vizei CFP și numărul sigiliului. Titularul și data se consultă în detaliile semnăturii Adobe.

Temeiul este pct. 4.3 din normele OMFP 923/2014, în forma modificată prin Ordinul MF 455/2026. Viza electronică include informațiile sigiliului personal și este acordată prin semnătura electronică a persoanei desemnate, în condițiile normelor și procedurilor proprii. Ordinul precizează informațiile necesare, fără a impune conturul triunghiular pentru afișarea electronică. [Ordinul 455/2026](https://static.anaf.ro/static/10/Anaf/legislatie/OMF_455_2026.pdf)

## 2. Sistemele existente și limita formularului

| Componentă existentă | Utilizare în acest plan |
| --- | --- |
| `OrdPdfGenerator.vb` și `KBot.Xfa/XfaWriter.vb` | Generează PDF-ul XFA oficial din șablonul MF. |
| `OrdView.EnsureSigning` | Deschide sesiunea de semnare pentru documentul și unitatea selectate. |
| `OrdDocumentPage.MountIfVisible` și `ReaderHostPreview` | Afișează PDF-ul în Adobe, inclusiv rubricile de semnare. |
| `PdfSigningSession` | Detectează semnătura după salvarea Adobe, actualizează PDF-ul și îl încarcă pe server prin circuitul actual. |
| `PdfSignatures.Read` și `AdobeUtils.ClassifySigner` | Identifică rubrica semnată. Pentru ORD, câmpurile 3 și 4 sunt grupate sub rolul `CD`. |
| `SessionContext.NumeUnitate`, `DbName`, `CF` | Identitatea unității active, disponibilă deja în aplicație. |
| `SetariAplicatieView` | Pagina are deja opțiunile Adobe. Este locul propus pentru comanda de configurare a aspectului CFP. |
| `AdobeWindowProbe`, `AdobeNativeMethods`, `AdobeReaderHost`, `AdobeProductInfo` | Detectează produsul Adobe, ferestrele și controalele sale. Mecanismele vor fi refolosite pentru automatizarea dialogurilor de preferințe. |
| `OpPdfWriter`, `FacturaPdf`, `FacturaPrimitaPdf` | Exemple existente de generare PDF în aplicație prin iTextSharp, inclusiv fonturi încorporate cu diacritice. |
| Adobe Reader | Poate importa o grafică PDF într-un aspect de semnătură, memora aspectul și permite alegerea lui la semnare. |

Nu am găsit în KBOT un generator al graficii CFP sau o configurare de aspect per câmp de semnare. Propun refolosirea aspectelor Adobe și completarea sistemului cu un generator mic în aplicație.

Formularul A1.0.11 din `Surse/ETAPE ORDONANTARE/Etapa3_fullXDP.xml` definește `SubformSemnaturaCD.SignatureField3` cu lățimea 82,55 mm, înălțimea 9 mm și margini interioare de 1 mm. Spațiul este alungit. O reproducere literală a sigiliului triunghiular, inclusiv toate textele în interior, ar fi prea mică pentru citire.

De asemenea, încercarea din `docs/worklog/SLICE-0078-17-semnare-itext9-incercare.md` a arătat că semnarea programatică a unui XFA în afara Adobe ridică probleme de validare și nu rulează scripturile de succesiune a semnăturilor. Continuăm cu motorul Adobe.

## 3. Aspectul propus

Grafică vectorială fără fundal, într-un format orizontal. În stânga apare triunghiul albastru cu numărul sigiliului. În dreapta sunt patru rânduri: denumirea instituției în negru, titularul CFP în albastru, «VIZAT PENTRU» și «CONTROL FINANCIAR PREVENTIV PROPRIU».

Schiță orientativă a conținutului, privit mărit (numărul 1 și instituția provin din fotografie):

```text
┌──────────────────────────────────────────────────────────────┐
│     /\       GRĂDINIȚA CU P.P. NR. 47                         │
│    /  \      [NUMELE TITULARULUI CFP]                         │
│   / 1  \     VIZAT PENTRU                                    │
│  /______\    CONTROL FINANCIAR PREVENTIV PROPRIU             │
└──────────────────────────────────────────────────────────────┘
```

Chenarul dreptunghiular exemplifică spațiul câmpului. În PDF se desenează doar marcajul și textul graficii. Mențiunea va fi redată integral, pe rânduri dacă este necesar. Folosirea abrevierei în schiță simplifică ilustrația.

Desenul folosește un format de 250 × 40 pt, apropiat de proporția zonei vizibile a semnăturii. Triunghiul de 60 × 38 pt este poziționat la 1 pt de marginile stângă, superioară și inferioară. Denumirea instituției folosește culoarea neagră și fontul mențiunii «VIZAT PENTRU». Numele titularului este albastru, cu 2 pt mai mare și subliniat. Fiecare dintre cele patru rânduri folosește o singură linie; pentru denumirile lungi, mărimea comună a textului se reduce uniform, păstrând diferența de 2 pt. Lizibilitatea la dimensiunea reală va fi probată de Adelina pe formular.

## 4. Modificările de cod propuse

### A. Generatorul PDF al graficii sigiliului

Fișier nou propus `src/KBot.App/Documents/Signing/CfpStampPdf.vb`.

Clasă cu o singură operație principală, orientativ:

```vb
Public Shared Function Write(p_path As String,
                             p_institution As String,
                             p_holder As String,
                             p_number As String) As String
```

- Primește denumirea instituției, numele titularului CFP și numărul confirmat al sigiliului, ca text pentru a păstra eventualele zerouri inițiale.
- Folosește `iTextSharp.text.Document`, `PdfWriter` și operațiile de desen vectorial, disponibile deja în proiect. Un font înglobat va reda diacriticele, urmând mecanismul de încărcare a fonturilor folosit de generatoarele PDF existente.
- Desenează linia triunghiului, numărul și textele la dimensiuni proporționale, inclusiv pentru instituții cu denumiri lungi. Dacă nu se încadrează la dimensiunea minimă lizibilă, anunță utilizatorul înainte de export.
- Produce un PDF cu o singură pagină, decupat la dimensiunea desenului, care se poate importa în Adobe ca grafică. Fișierul conține elementele fixe ale aspectului. Identitatea titularului și data rămân în obiectul semnăturii Adobe la fiecare semnare.
- Fișierul este utilizabil și pentru reconfigurarea Adobe, de exemplu la mutarea pe alt calculator.

### B. Comanda de pregătire a aspectului în Setări

În `SetariAplicatieView.vb` și fișierele designer/resurse aferente, lângă opțiunile Adobe existente, se adaugă butonul «Configurează ștampila CFP…». `SetariForm.vb` îi furnizează `SessionContext`, așa cum face deja la celelalte pagini dependente de unitate.

Dialog nou propus `src/KBot.App/Setari/Dialogs/CfpStampForm.vb` cu designer și resurse.

- Denumirea instituției precompletată din `SessionContext.NumeUnitate`, cu posibilitate de ajustare a scrierii pentru afișare. Identitatea unității la deschidere este reținută pentru a evita confuzia dacă se schimbă unitatea.
- Numele titularului CFP este completat explicit într-un câmp distinct de instituție.
- Numărul sigiliului completat explicit de titularul vizei.
- Previzualizare a graficii, cu aceeași compoziție ca exportul PDF.
- «Exportă PDF» folosește un `SaveFileDialog`, la fel ca exportul existent din setările jurnalului. Numele de fișier propus include identificatorul unității și numărul sigiliului, astfel încât grafica mai multor instituții să poată fi diferențiată.
- «Configurează în Adobe» generează grafică PDF și apelează mecanismul de configurare automată descris mai jos. Exportul separat rămâne disponibil pentru utilizarea manuală a graficii.

### C. Configurarea automată și aplicarea prin Adobe Reader

Obiectivul este ca utilizatorul să confirme configurația în dialogul KBOT, iar KBOT să creeze sau să actualizeze aspectul în Adobe. Utilizatorul nu mai parcurge manual meniurile Adobe pentru configurarea inițială.

Fișier nou propus `src/KBot.Controls/Adobe/AdobeSignatureAppearanceInstaller.vb`. Interfața orientativă a componentei este:

```vb
Public Shared Async Function ConfigureAsync(p_profileName As String,
                                            p_graphicPdfPath As String,
                                            p_report As Action(Of String),
                                            p_cancellationToken As CancellationToken) As Task(Of String)
```

Primul mecanism propus este automatizarea dialogurilor native Adobe. Există deja în KBOT infrastructură de identificare și operare a ferestrelor Adobe prin `AdobeWindowProbe`, `AdobeNativeMethods` și `AdobeSaveTrap`. Refolosim identificarea ferestrelor și controalelor, fără a folosi capcana de salvare propriu-zisă pentru acest flux. Unde dialogul nu expune controale Win32, se investighează Windows UI Automation și modelele de accesibilitate ale Adobe-ului instalat.

La apăsarea «Configurează în Adobe», componenta:

1. Identifică produsul Adobe și fereastra în care se poate face configurarea, fără o semnare în desfășurare. Corelează dialogurile cu instanța Adobe vizată.
2. Deschide preferințele și lista aspectelor: Signatures → Creation & Appearance → More.
3. Generează un nume stabil de profil pe baza instituției și a numărului sigiliului. Dacă există exact acel profil, îl actualizează. Dacă lipsește, creează unul nou. Aspectele celorlalți utilizatori sau ale altor instituții rămân disponibile.
4. Configurează titlul, «Imported graphic» și calea graficii generate. Dezactivează câmpurile Name și Date și celelalte elemente de text și grafice implicite în acel profil, pentru a folosi rubrica întreagă la desen.
5. Salvează folosind butoanele Adobe și recitește lista/previzualizarea pentru a confirma că profilul apare și are opțiunile cerute.
6. Închide doar dialogurile de configurare deschise în cadrul operației. Raportează numele profilului instalat sau pasul exact la care configurarea nu a putut fi efectuată. O reluare începe prin căutarea profilului existent, pentru a evita duplicatele.

KBOT va lucra cu identificarea controalelor și stării dialogului, nu cu poziții fixe pe ecran. Dacă un control nu poate fi identificat, configurarea se oprește în acel punct și oferă posibilitatea configurării manuale. Accesibilitatea controalelor din Preferences pe versiunile Adobe folosite în KBOT trebuie demonstrată înainte de a considera automatizarea funcțională.

Adobe memorează aspectele în fișierul local `appearances.acrodata`. Documentația Adobe descrie distribuirea acestui fișier către utilizatori, dar înlocuirea lui integrală ar risca să înlăture aspectele deja create. API-ul JavaScript permite citirea numelor aspectelor, iar SDK-ul nativ include operații de administrare a aspectelor prin plug-in-uri. Crearea completă, dintr-o aplicație externă WinForms, nu este disponibilă printr-un API JavaScript documentat. Nu este necesară dezvoltarea unui plug-in dacă automatizarea dialogurilor funcționează.

Referințe [Adobe Custom Signature Appearances](https://www.adobe.com/devnet-docs/acrobatetk/tools/DigSigDC/appearances.html), [Adobe Customization Wizard](https://www.adobe.com/devnet-docs/acrobatetk/tools/Wizard/filesfolders.html), [Adobe SDK DigSig](https://opensource.adobe.com/dc-acrobat-sdk-docs/acrobatsdk/apireference/Digital_Signatures/DigSig.html).

Pașii de mai jos reprezintă configurația pe care KBOT trebuie să o automatizeze și instrucțiunile pentru utilizarea manuală dacă automatizarea nu se poate încheia:

1. Preferences → Signatures → Creation & Appearance → More → New.
2. Numele profilului conține CFP, instituția și numărul sigiliului.
3. La Configure Graphic → Imported graphic se importă PDF-ul creat de KBOT.
4. La Configure Text se dezactivează Name, Date și celelalte elemente. Logo-ul Adobe se dezactivează pentru acest profil.
5. Se salvează aspectul în Adobe.

La utilizare, titularul deschide ordonanțarea în KBOT, alege rubrica CFP propriu (semnătura nr. 3), selectează profilul CFP al instituției și confirmă semnarea cu certificatul său. Adobe include aspectul în PDF în timpul semnării. În celelalte rubrici utilizatorii aleg aspectele lor obișnuite.

Data din obiectul semnăturii se consultă în proprietățile semnăturii Adobe. Jurnalul KBOT extrage deja data semnăturii potrivit regulilor sale, inclusiv marca temporală dacă există.

Referință pentru configurație și comportament [Adobe Custom Signature Appearances](https://www.adobe.com/devnet-docs/acrobatetk/tools/DigSigDC/appearances.html).

### D. Reutilizarea circuitului după semnare în KBOT

```mermaid
flowchart TD
  A[Setări KBOT - configurează ștampilă CFP] --> B[KBOT creează sau actualizează profilul în Adobe]
  C[Ordonanțare existentă cu semnăturile 1 și 2] --> D[Adobe - câmpul CFP nr. 3]
  B --> D
  D --> E[Alege profilul CFP și semnează cu certificatul]
  E --> F[Adobe salvează PDF-ul semnat]
  F --> G[PdfSigningSession detectează salvarea]
  G --> H[PdfSignatures identifică noul câmp]
  H --> I[PDF și jurnal încărcate prin API-ul existent]
  I --> J[Poate continua la ordonator]
```

Fluxul folosește `OrdView`, `OrdDocumentPage`, `ReaderHostPreview`, `PdfSigningSession`, `PdfSignatures`, salvarea în cache și încărcarea server deja implementate. Generatorul graficii funcționează separat de generarea ordonanțării. PDF-ul documentului este scris prin mecanismul de semnare Adobe.

## 5. Limita automatizării și opțiunea pentru etapa următoare

Configurarea inițială automată din secțiunea 4C și alegerea profilului în momentul semnării sunt operații distincte. În acest plan KBOT generează grafica și configurează profilul, iar titularul alege explicit aspectul la semnare. Alegerea explicită este importantă mai ales când un titular folosește mai multe numere de sigiliu sau lucrează pentru mai multe unități.

Pentru selectarea automată doar în `SignatureField3`, documentația SDK Adobe oferă proprietăți precum `appearanceFilter` și `SignatureInfo.appearance`, dar configurarea seed values din JavaScript nu este disponibilă în Reader, iar câmpul din formularul MF este XFA dinamic. Aplicabilitatea automată în această combinație, cu semnăturile precedente și următoare, rămâne neconfirmată. [Referință SDK Adobe](https://opensource.adobe.com/dc-acrobat-sdk-docs/library/jsapiref/JS_API_AcroJS.html)

Dacă se dorește eliminarea selecției manuale, direcția respectivă se discută după o probă a variantei native. Ar trebui demonstrată o metodă de alegere automată a profilului pe câmp, fără a folosi un logo de fundal global pentru toate semnăturile. `SignatureLogo.pdf` din profilul Adobe este comun tuturor aspectelor potrivit documentației Adobe, deci nu oferă selectivitatea necesară pentru această cerere.

## 6. Fișiere și întinderea intervenției

| Fișier | Schimbare propusă |
| --- | --- |
| `src/KBot.App/Documents/Signing/CfpStampPdf.vb` | Desen și export PDF al graficii. |
| `src/KBot.App/Setari/Dialogs/CfpStampForm.vb`, `.Designer.vb` | Dialog de pregătire, previzualizare și pornirea configurării automate. |
| `src/KBot.Controls/Adobe/AdobeSignatureAppearanceInstaller.vb` | Automatizarea configurării profilului Adobe prin dialogurile native, după confirmarea accesibilității controalelor. |
| `src/KBot.App/Setari/Views/SetariAplicatieView.vb`, `.Designer.vb` | Comanda de acces din zona Adobe. |
| `src/KBot.App/Setari/SetariForm.vb` | Pasarea contextului unității în pagina de setări, pentru precompletare. |
| `src/KBot.App/HarnessTests/CfpStampHarnessTest.vb`, `CfpStampHarnessForm.vb`, `CfpStampHarnessForm.Designer.vb` | Banc DEBUG «Ștampilă CFP — configurare Adobe și ordonanțare locală», cu vizualizatorul PDFV2, copie locală și raport de semnături. |
| `src/KBot.Controls/KBot.Controls.vbproj`, `src/KBot.App/KBot.App.vbproj` | Referința Windows UI Automation în Controls și versiunile componentelor conform convenției proiectului. |

Etapa este una WinForms, locală. Nu necesită tabele MariaDB, solicitări noi către API sau schimbarea șablonului oficial XFA. Funcționalitatea de CFD (câmp 4), documentele de fundamentare și semnăturile celorlalte rubrici sunt în afara scopului acestui slice.

## 7. Criterii de acceptare pentru o probă ulterioară

La solicitarea Adelinei, folosind un exemplar de probă, se urmăresc următoarele:

- Grafica din rubrica de 82,55 × 9 mm este lizibilă și ocupă întreaga zonă disponibilă. Numele titularului și data semnării se pot citi în proprietățile semnăturii Adobe.
- Se semnează succesiv câmpurile 1 și 2, apoi CFP propriu cu aspectul dedicat, apoi ordonatorul cu aspectul său obișnuit. Semnăturile sunt validate în Adobe și ordonanțarea continuă conform scripturilor formularului.
- După redeschiderea PDF-ului, inclusiv pe un alt calculator, grafica și textul CFP apar în documentul semnat.
- Salvarea și încărcarea rămân în circuitul existent, iar semnătura 3 apare corect în jurnal.
- Pentru două instituții și două numere de sigiliu se folosesc profilurile distincte corespunzătoare, cu numele din certificatul efectiv ales.
- Configurarea pornită din KBOT creează profilul, îl lasă disponibil după repornirea Adobe și permite actualizarea lui fără duplicate. Aspectele preexistente și numele acestora se păstrează; o indisponibilitate a dialogului Adobe este raportată explicit.

## 8. Bancul local implementat

În DevHarness → Adobe/PDF → «Ștampilă CFP — configurare Adobe și ordonanțare locală (ADB0-07)» se deschide formularul de probă. Comanda «Configurează ștampila CFP…» folosește chiar dialogul de producție. Comanda «Deschide ORD local…» face o copie distinctă a fișierului în `TempPdf`, iar `PdfV2Viewer` folosește exact copia. «Redeschide copia» permite semnarea succesivă, iar «Recitește semnăturile» afișează raportul existent `PdfSignatureReport` privind câmpurile, titularul/data și integritatea semnăturilor PDF. Bancul nu folosește un API și nu necesită autentificare.

Automatizarea dialogurilor Adobe scrie diagnosticul în `Logs/adobe_preview.log` și în jurnalul bancului. Când Adobe nu expune un control necesar, se afișează etapa nereușită și calea graficii generate. Alegerea aspectului în câmpul 3 și semnarea rămân operații efectuate de titular în Adobe.

Prima probă a Adelinei, 18.12.2026, a oprit generarea și previzualizarea graficii la encodarea `windows-1252` solicitată intern de iTextSharp. Corecția înregistrează `CodePagesEncodingProvider` înainte de încărcarea fontului, urmând mecanismul existent în `OpPdfWriter`, și afișează calea graficii numai după generarea reușită. Corecția așteaptă proba operatorului. Agentul nu a rulat build-uri sau teste.

A doua probă a semnalat oprirea debuggerului la expirarea căutării unui control Adobe. Configuratorul returnează acum un mesaj de rezultat pentru lipsa controalelor, expirarea așteptării, anulare și incompatibilitățile de automatizare. Formularul afișează mesajul în starea lui, în jurnal și prin `KBotMessage.Show`. Fluxul se oprește la primul pas nereușit, fără a încerca acțiunile următoare și fără a arunca o excepție pentru aceste rezultate previzibile.

A treia probă a ajuns în `Creation and Appearance Preferences` în Acrobat 26.3.22210.0. Jurnalul UI Automation arată `ControlType.Tree | Appearances` și intrări `ControlType.TreeItem`. Selectorul colecției de aspecte acceptă acum și acest arbore. Următoarea probă trebuie să confirme deschiderea editorului «New…» și importul graficii.

A patra probă a deschis `Configure Signature Appearance` și `Select Picture`, dar căutarea butonului Open a expirat. Selectorul nativ de fișiere folosește acum completarea și recitirea casetei de nume, confirmarea `WM_COMMAND/IDOK` deja folosită de PDFV2, precum și detectarea închiderii selectorului. În `Select Picture` se recitește calea graficii înainte de OK.

Proba următoare a confirmat că Adobe a aplicat aspectul CFP ales din selectorul `Appearance`. La cererea Adelinei, desenul a fost schimbat din 114 × 22 pt în 96 × 32 pt, proporție apropiată de jumătatea grafică a câmpului Adobe. Triunghiul de 30 × 30 pt și numărul mărit sunt afișate lângă textul redistribuit. Se actualizează profilul existent prin «Configurează în Adobe» înaintea semnării unui exemplar nou.

După proba vizuală următoare, Adelina a ales explicit ca desenul să umple rubrica, cu numele și data disponibile în detaliile semnăturii. Grafica devine 192 × 40 pt, cu triunghi de 60 × 38 pt, text Arial Bold redistribuit și număr mărit. Configuratorul dezactivează și recitește opțiunile Name și Date pentru profilul CFP. Rezultatul vizual așteaptă proba operatorului.

Proba a confirmat grafica pe întreaga rubrică. La cererea Adelinei, lățimea desenului devine 250 pt, triunghiul își păstrează dimensiunile și este aliniat la stânga, iar textul vizei ocupă două rânduri, cu denumirea instituției mărită cu 1 pt și subliniată. Macheta a fost prezentată în conversație înaintea următoarei probe Adobe.

Adelina a cerut un rând negru distinct pentru denumirea instituției, deasupra numelui titularului. Numele titularului devine 10,4 pt la mărimea nominală, cu sublinierea păstrată. Dialogul are acum câmpuri separate «Instituția» și «Titular CFP». Numele scris în grafică este cel configurat explicit; identitatea certificatului efectiv folosit rămâne disponibilă în proprietățile semnăturii. A fost prezentată macheta actualizată; proba în Adobe rămâne la operator.

La cererea Adelinei, după confirmarea salvării repetate cu succes, recitirea profilului din preferințe este dezactivată prin `p_verifyAfterSave = False` în `AdobeSignatureAppearanceInstaller`. Funcția `VerifySavedProfile` rămâne disponibilă pentru reactivare. Configuratorul continuă să confirme închiderea dialogurilor de salvare și apoi închide fereastra Adobe deschisă pentru PDF-ul grafic, folosind mecanismul existent `AdobeWindowTeardown` în modul `CloseWindow`. Este vizată fereastra identificată prin fișierul temporar CFP; rezultatul închiderii este jurnalizat.
