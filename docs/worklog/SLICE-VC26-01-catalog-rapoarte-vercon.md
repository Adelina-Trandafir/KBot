# SLICE-VC26-01 — Catalogul rapoartelor VERCON

02.12.2026 — **Implementat local.** Arborele **Tipul raportului** din VERCON Online citește structura, etichetele și ordinea numerică din `AVACONT_COMUN.VC_SFP`. La ordine egală, arborele sortează alfabetic în română. Definiția fiecărui raport se citește din `AVACONT_COMUN.VC_SFP_OPTIUNI`. Pentru definițiile care diferă între gestiuni, același cod de raport apare pe noduri cu gestiuni distincte. Rapoartele disponibile prin listare directă au definiții în catalog, inclusiv când sunt ascunse în arbore.

**Liste de alimente** deschide raportul direct. **Selectare date** afișează listele ca noduri bifabile la rădăcină, în ordine descrescătoare după dată și număr. Catalogul comun păstrează răspunsul folosit de clientul desktop. Configurația ierarhiei și opțiunea de afișare a listelor la rădăcină se aplică paginii online.

În **KBOTADMIN → VERCON → Catalog rapoarte**, arborele custom arată ramurile. Panoul din dreapta permite editarea nodului și a rândurilor de opțiuni. Se pot adăuga noduri și chei de opțiuni. La salvare, serverul verifică ierarhia, tipurile și suprapunerea gestiunilor. Versiunea citită din catalog protejează împotriva suprascrierii unei editări concurente. Tipurile de raport disponibile folosesc motoarele de raportare existente.

Scriptul [VC26_01](../../sql/VC26_01_catalog_rapoarte_vercon.sql) creează cele două tabele și încarcă datele inițiale. Se execută manual înainte de publicare. Contul folosit de server are nevoie de citire pe ambele tabele. Editorul folosește conexiunea existentă a CLI KBOTADMIN, cu drepturile de scriere pe catalog. Scriptul, buildul și proba în aplicație sunt în așteptare. Fișierele vor fi înregistrate după confirmarea explicită a probei.

Fișiere

- `sql/VC26_01_catalog_rapoarte_vercon.sql`
- `PYTHON/routes/vercon/report_catalog.py`, `report_routes.py`, `report_selection.py`, `report_order.py`, `report_service.py`, `report_store.py`, `report_mf.py`
- `PYTHON/static/js/vercon/reports.js`, `report-result.js`
- `PYTHON/routes/admin_cli/admin_cli.py`, `vercon_reports.py`, `vercon_sfp.py`
- `KBotAdmin/MainForm.vb`, `MainForm.Designer.vb`, `KBotAdmin/Views/VerconSfpView.vb`, `VerconSfpView.Designer.vb`, `KBotAdmin/KBotAdmin.vbproj`
- `src/KBot.Controls/Tree/AdvancedTreeControl.Drag.vb`, `AdvancedTreeControl.Reposition.vb`
- `AGENTS.md`
- `tools/VerconPreview/preview_server.py`
- `VERCON/VERCON_STATUS.md`, `implementare_vercon_v2.md`, `docs/worklog/SLICE-VC26-01-catalog-rapoarte-vercon.md`

## Ajustări ale editorului după prima deschidere

Arborele din KBOTADMIN are lupa și meniul de afișare în antet. Editorul deschide lista elementelor active. Meniul permite trecerea la elementele ascunse sau revenirea la toate prin debifarea filtrului ales. Părinții care ies din filtrul curent apar în cursiv pentru a păstra ierarhia, fără editor propriu în acea vedere. Fiecare nivel urmează poziția numerică `ORDINE`.

**Vizibil** și **Are copii** folosesc bifele custom. Grila de opțiuni păstrează un rând gol și folosește butonul standard de ștergere pe rândurile completate. Filtrarea păstrează accesul la rândul gol. Regula pentru grilele unde se adaugă rânduri este în `AGENTS.md`. Pictogramele existente sunt legate în proiectul KBOTADMIN. Buildul și proba ajustărilor sunt în așteptare.

Editorul a fost mutat din **Comenzi** în ribbonul **VERCON**, ca pagină KBOTADMIN. Câmpul numeric **Ordine** a fost scos. `RepositionByDND` mută nodurile sub o ramură prin tragere în centrul rândului. Opțiunea de inserare la marginile rândului permite schimbarea ordinii la orice nivel. Editările, inclusiv ordinea și mutările, rămân în memorie la navigarea între pagini. **Salvează modificările** trimite un singur lot, în tranzacția existentă. Pentru loturile care depășesc limita argumentului SSH se folosește un fișier temporar, consumat de comanda de salvare. Casetele compacte au spațierea textului preluată de la celelalte formulare KBOTADMIN. Proba vizuală și buildul sunt în așteptare.

Grila **Opțiuni** folosește banda de selectare a rândurilor din `KBotDataView` prin `ShowRowSelectors = True`. Modificarea este locală, cu proba în așteptare.
