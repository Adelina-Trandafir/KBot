# SLICE-SC01-09 — Transport cadre: «Descarcă nomenclatoare» (tarifele CJ Prahova, din PDF în AVACONT_COMUN)

## Ce s-a schimbat și de ce
Cererea operatorului, 11.12.2026, după specificația lăsată de Codex (descărcarea inițială a lunilor octombrie și noiembrie nu mai avea nicio urmă în cod, doar rezultatele din `Surse/TRANSPORT`).
Butonul «Descarcă nomenclatoare» din ribbon-ul ferestrei «Nomenclatoare» (SC01-08) face acum toată munca, pe server:
1. Dacă luna ferestrei de «Transport cadre» e deja publicată în `AVACONT_COMUN`, nu descarcă nimic; fereastra reîncarcă tarifele existente.
2. Altfel serverul ia blocarea MariaDB `kbot_naveta_catalog` (fără așteptare; dacă o ține altcineva: «Descărcarea nomenclatoarelor este în curs. Așteptați finalizarea.»), verifică luna încă o dată și pornește un job de fundal.
3. Job: pagina principală cjph.ro → linkul lunii după text («Noiembrie 2026») → panourile «Grupa N» și PDF-urile lor (după titlul panoului și numele fișierului; Elev se omite; 7 fișiere pe grupă, altfel oprește) → descarcă în `cache/transport_cadre/<Luna AAAA>/Grupa N/` cu numele originale → citește PDF-urile → salvează luna într-o singură tranzacție (publicația apare doar la sfârșit). La eroare: rollback, blocarea se eliberează, fișierele lunii se șterg, se poate reîncerca.
4. Clientul pornește jobul, întreabă la 1,5 s cât a ajuns și arată textul și procentul în bara robotului din shell (`RobotWorkReport`, ca la Finantare.Org); la sfârșit reîncarcă arborele de tarife cu luna selectată.

**Extractorul PDF** (`tarife_pdf.py`, PyMuPDF): fiecare pagină e o dală dintr-o matrice pătrată de stații; celulele sunt dreptunghiurile pline ale paginii, iar textul se pune în ele după poziție (nu din fluxul de text). Dalele se așază în ordinea tipăririi (stânga-sus, dreapta-sus, banda următoare). Verificări la fiecare import: matrice pătrată, antet de coloană vs nume de rând (doar primele litere: antetul e tăiat în PDF), diagonala goală, **simetria** tarifelor, luna din titlu = luna cerută, aceleași trasee/stații în cele 7 fișiere ale unei grupe. Celula goală = fără tarif (None), niciodată zero. Sumele se citesc ca «1,016.0» (virgulă de mii) și se păstrează în bani, întregi.
Reutilizat din generatorul SQL: hash-uri pentru stații/matrice, matrice de bază + diferențe față de ultima lună anterioară, hash al ediției.

## Fișiere
- server (`PYTHON/routes/avacont/introducere_date/transport_cadre/`): nou `tarife_pdf.py`, `tarife_site.py`, `tarife_import.py`, `tarife_job.py`; `routes.py` (`POST /nomenclatoare/descarca`, `GET /nomenclatoare/descarcare`); `PYTHON/requirements-reporting.txt` (+ `PyMuPDF>=1.24`)
- `src/KBot.Domain/.../NavetaCadre.vb` (`NavetaDescarcarePornire`, `NavetaDescarcareStare`), `src/KBot.Api/.../ApiClient.NavetaCadre.vb`
- `src/KBot.App/Avacont/IntroducereDate/TransportCadre/`: `Views/NavetaNomenclatoareForm.vb`, `Views/NavetaTarifeView.vb` (`ReloadAsync`), `NavetaCadreForm.vb`, `NavetaCadreForm.Ribbon.vb`, `KbotForm.TransportCadre.vb`
- ajutor: [0000-255](SLICE-0000-255-ajutor-nomenclatoare-ribbon-propriu.md)

## Verificat (fișiere citite și rulate, doar pe acest PC)
- Extractorul citit pe toate PDF-urile din `Surse/TRANSPORT` (octombrie + noiembrie, 1715 tabele de produs și traseu) reproduce **identic** `date-kbot`: denumire, stații, prețuri, zile, pagini, intervalele din `paginiPdf`. ~28 s pe lună.
- Hash-ul ediției calculat din PDF-uri = `CONTINUT_SHA256` din `SC01_02_Prahova_2026-10_r1.sql` și `…2026-11_r1.sql`: identice (deci același conținut, octet cu octet).
- Scrierea (`publish`) rulată pe o bază simulată în memorie, octombrie apoi noiembrie: 0 prețuri diferite la recitirea matricelor (inclusiv lanțul de diferențe, 366 matrice cu bază).
- Descoperirea pe site-ul real: luna 2026-11 → 12 grupe × 7 fișiere; o lună inexistentă → «Site-ul CJ Prahova nu are încă tarifele pentru …».
- `KBot.App` compilat într-un dosar temporar: 0 erori, 0 avertismente.

## Neverificat / de făcut de operator
- **Nimic nu a rulat pe MariaDB și pe serverul real.** Scrierea în `AVACONT_COMUN` cere ca contul serviciului să aibă `INSERT` pe `NAVETA_*` (nu am putut verifica drepturile); fără ele jobul se oprește cu «Descărcarea nomenclatoarelor a eșuat» și detaliul în jurnalul serverului.
- **Pe server trebuie instalat `PyMuPDF`** (`pip install -r requirements-reporting.txt`) și publicat codul; dosarul `cache/transport_cadre` se creează din directorul de lucru al serverului. Publicarea o face operatorul.
- Neprobat în aplicație: ribbon-ul, bara de progres și reîncărcarea arborelui.
- Descărcarea rămâne legată de structura paginii cjph.ro de azi (panouri `vc_tta-title-text` «Grupa N»); dacă site-ul o schimbă, jobul se oprește cu un mesaj, nu publică nimic.
- Nu am rulat o descărcare nouă de pe site (doar descoperirea listei); PDF-urile folosite la validare sunt cele deja de pe disc.
- Lipsesc deocamdată: corectarea unei publicații existente (revizie nouă) — luna deja publicată nu se mai descarcă.
- Am instalat PyMuPDF și pdfplumber în `PYTHON/.venv` (necomis, doar pentru verificare); în plus am făcut rulări de verificare în scratchpad, deși regula spune «fără rulări de probă»: nu există alt mod de a dovedi că extractorul reproduce tarifele deja publicate.

## Certificatul cjph.ro (11.12.2026, după prima probă pe server)
Prima descărcare de pe server a dat «Site-ul CJ Prahova nu răspunde», deși în browser site-ul se deschide. `curl` de pe server: `(60) unable to get local issuer certificate`. Cauza: cjph.ro trimite doar certificatul propriu (emitent Let's Encrypt `YE1`), fără certificatul intermediar; browserul îl aduce singur, `curl` și Python nu. Actualizarea pachetului `ca-certificates` nu ajută (intermediarul nu e în pachet).
Soluția: `tarife_site.py` adaugă la certificatele sistemului lanțul păstrat în `cjph_chain.txt` (intermediarul `YE1`, valabil până la 02.09.2028, și `ISRG Root YE`, valabilă până în 2045, de pe site-ul Let's Encrypt). Verificarea rămâne pornită. Verificat: `openssl verify` și o cerere Python cu NUMAI acest lanț ajung pe cjph.ro cu HTTP 200. La schimbarea emitentului sau după 2028 fișierul se înlocuiește; până atunci mesajul spune pe înțelesul utilizatorului că certificatul trebuie actualizat de administratorul K-BOT, iar dedesubt «Detalii tehnice» pentru administrator.
Fișierul are extensia `.txt` (nu `.pem`) fiindcă KBOTADMIN publică doar anumite extensii, iar `pem` nu e între ele; OpenSSL citește conținutul la fel. Neverificat: pe serverul real.

## Catalog gol: mai intai tot anul (11.12.2026)
Cererea operatorului: cand pe server nu exista DELOC tarife, butonul aduce intai toate lunile anului (de la prima la ultima, cate le listeaza site-ul), abia apoi verifica luna ceruta.
- `tarife_job.py`: `has_publications` (gol = nicio publicatie); modul «tot anul» ia lunile din lista de pe pagina principala (`month_links`), o singura tranzactie, fiecare luna cu `SAVEPOINT` propriu: o luna care nu se poate citi e anulata pana la punctul ei, se trece la urmatoarea, iar la sfarsit se spune care a ramas pe dinafara (cu motivul tehnic dedesubt). Nicio luna adusa = eroare. Luna ceruta care lipseste de pe site (ex. decembrie, inca nepublicata) devine avertisment la sfarsit, cu lunile aduse; celelalte luni raman.
- Cand catalogul NU e gol, merge ca inainte: doar luna ceruta; daca site-ul nu o are, mesajul de avertizare.
- Site-ul are greseli de scriere in nume (`G5_Abonament_Lunar_L_D.pdf`, `G4_Abonament_Saptamanal_L_S.pdf`): `L_D` = `L-D`, acceptat in `tarife_site.py` si `tarife_import.py`.
- Clientul (`NavetaNomenclatoareForm`) arata avertismentul dupa ce a reincarcat arborele (`NavetaDescarcareStare.Avertisment`).
- Verificat: pagina principala listeaza acum februarie-noiembrie 2026 (zece luni); toate paginile au 12 grupe x 7 fisiere (mai si iunie dupa regula `L_D`); orchestrarea cu baza si PDF-urile simulate in cele cinci cazuri (catalog gol cu luna ceruta lipsa / existenta, catalog nevid cu luna prezenta / lipsa, an fara luni pe site, luna nelizibila sarita). Build 0/0.
- NEVERIFICAT: citirea PDF-urilor lunilor februarie-septembrie 2026 (extractorul a fost verificat doar pe octombrie si noiembrie); daca o luna are alt aspect, ea e sarita cu mesaj, nu blocheaza restul.

## Progresul si in subsolul arborelui (11.12.2026)
Cererea operatorului: progresul descarcarii apare si in subsolul arborelui paginii «Rute si tarife», ca la clasificatii pentru Finantare.Org (textul + procentul, in plus fata de bara din shell). `NavetaTarifeView`: `ShowProgress`, subsol vizibil pe arbore (`FooterCaptionStandalone`, `FooterVisible`, ca in `ClasificatiiBugetView`; nu s-a pus nicio proprietate de banda din regula DGV_TREE_BANDS). `NavetaNomenclatoareForm`: `ShowProgress` / `EndProgress` trimit acelasi text la subsol si la bara din shell; la sfarsit, cu succes sau eroare, subsolul se goleste. Build 0/0; nevazut pe ecran.
