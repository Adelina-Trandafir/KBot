# Catalog de decizie pentru marcatorii SQL {{…}}

SLICE-SQ01-08 · Propunere pentru revizie

**423 de marcatori · 1203 de apariții · 658 de interogări · 25 grupe.**

Propunerile privesc eticheta din catalog și, unde expresia este un identificator simplu, o posibilă redenumire locală în Python. O etichetă comună păstrează pentru fiecare apariție expresia originală, interogarea, poziția în șablon și sursa. Dacă rezolvarea diferă după apel, păstrează și apelul. Include schema, tabela și coloana când rezultă din cod sau regula care le alege la rulare. Parametrii SQL își păstrează tipurile, ordinea și legăturile existente.

- **Etichetă** indică un candidat pentru numele comun al grupei. În Python, redenumirea este locală și folosește prefixul ` p_ `.
- **Regulă comună** indică un helper reutilizabil, cu argumentele exacte păstrate pe apel.
- **Regulă pe apel** indică o formă similară care cere aceeași verificare a cardinalității și a valorilor legate înainte de automatizare.
- **Pe caz** indică o expresie pentru care trebuie stabilite rolul și rezolvarea pe fiecare utilizare.
- **Păstrează** indică o formă deja interpretată de motorul existent.

În tabele, **A/I** înseamnă apariții / interogări distincte. Simbolul **◇** marchează poziția expresiei într-un extras scurt de SQL. Arăt până la două contexte reprezentative, iar inventarul de referință păstrează toate locurile. [Inventarul complet](SLICE-SQ01-07-marcatori-sql-aplicatii.md) · [Catalogul JSON](../PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json)

## Exemple care schimbă decizia

| Marcator | Ce se vede în cod | Propunere |
|---|---|---|
| ` {{coloana}} ` în FOREXE | ` _numara_copiii ` filtrează după ` IDREV ` la ștergerea reviziei și după ` IDDF ` la ștergerea documentului. Tabela vine din lista funcției. [ddf_edit.py:2409](../PYTHON/routes/forexe/ddf_edit.py#L2409) | ` {{COLOANA}} ` cu regula după apel. În Python, argumentul poate deveni ` p_coloana `. |
| ` {{coloana}} ` în lista de subunități | ` _sql_lista ` folosește ` S.SursaCont ` dacă rubrica există în baza aleasă și expresia ` NULL ` în cealaltă ramură. [subunitati.py:53](../PYTHON/routes/avacont/configurari/plan_cont/subunitati.py#L53) | ` {{PROIECTIE_SQL}} ` cu regula de existență a coloanei. |
| ` {{_coloana(fel)}} ` în salarii | În ` TZ_Oper `, helperul alege ` IdSalarii ` pentru ` ANG ` și ` IdSalariiLinie ` pentru celelalte valori. [documente.py:37](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L37) | ` {{COLOANA}} ` cu helperul și argumentul păstrate. |
| ` {{COMMON_DB}} ` | Constanta este ` AVACONT_COMUN ` în utilitarul comun de acces la baze. [database.py:38](../PYTHON/utils/database.py#L38) | ` {{SCHEMA_SQL}} ` cu schema comună explicită în aceste utilizări. |
| ` {{not_project("C.IdUnitate")}} ` și ` {{not_project("Clasificatii.IdUnitate")}} ` | Același helper verifică dacă unitatea indicată de rând este marcată ca proiect. Argumentul este coloana calificată. [unitati_proiect.py:15](../PYTHON/utils/unitati_proiect.py#L15) | ` {{FILTRU_UNITATE_PROIECT}} ` cu argumentul exact. |
| ` {{fara_receptii_sterse("H", "%s")}} ` | Helperul folosește aliasul ` H ` și data de referință legată la ` %s `. Forma fără al doilea argument are o altă regulă temporală. [prelucrare_helpers.py:448](../PYTHON/routes/forexe/prelucrare_helpers.py#L448) | ` {{FILTRU_RECEPTII_ACTIVE}} ` cu aliasul, limita temporală și bindul păstrate. |
| ` {{TABLE:VC_NIR}} ` | Rezolvarea în motorul de rapoarte folosește numele ` VC_NIR ` din marker, împreună cu contextul raportului. [report_query.py:91](../PYTHON/routes/vercon/report_query.py#L91) | Păstrează forma. |

## Propuneri pe grupe

| Grup | Marcatori | Nume propus | Decizie de pornire |
|---|---:|---|---|
| [Nume de coloană](#nume-de-coloan%C4%83) | 10 | ` {{COLOANA}} ` | Etichetă |
| [Chei și coloane de identificare](#chei-%C8%99i-coloane-de-identificare) | 13 | ` {{COLOANA_CHEIE}} ` | Etichetă |
| [Liste de coloane și proiecții SELECT](#liste-de-coloane-%C8%99i-proiec%C8%9Bii-select) | 27 | ` {{PROIECTIE_SQL}} ` | Etichetă |
| [Tabele, vederi și alte obiecte SQL](#tabele-vederi-%C8%99i-alte-obiecte-sql) | 34 | ` {{OBIECT_SQL}} ` | Etichetă |
| [Tabele din rapoartele VERCON](#tabele-din-rapoartele-vercon) | 22 | ` {{TABLE:Nume}} ` | Păstrează |
| [Scheme și baze de date](#scheme-%C8%99i-baze-de-date) | 15 | ` {{SCHEMA_SQL}} ` | Etichetă |
| [Aliasuri SQL](#aliasuri-sql) | 4 | ` {{ALIAS_SQL}} ` | Etichetă |
| [Liste de parametri și liste IN](#liste-de-parametri-%C8%99i-liste-in) | 64 | ` {{LISTA_PARAMETRI}} ` | Regulă pe apel |
| [Clauze WHERE și filtre compuse](#clauze-where-%C8%99i-filtre-compuse) | 45 | ` {{FILTRU_SQL}} ` | Pe caz |
| [Contextul de unitate, subunitate și exercițiu](#contextul-de-unitate-subunitate-%C8%99i-exerci%C8%9Biu) | 13 | ` {{CONTEXT_UNITATE}} ` | Pe caz |
| [Filtrarea unităților marcate ca proiect](#filtrarea-unit%C4%83%C8%9Bilor-marcate-ca-proiect) | 2 | ` {{FILTRU_UNITATE_PROIECT}} ` | Regulă comună |
| [Filtrarea recepțiilor șterse](#filtrarea-recep%C8%9Biilor-%C8%99terse) | 3 | ` {{FILTRU_RECEPTII_ACTIVE}} ` | Regulă comună |
| [Coduri fiscale, conturi și furnizori](#coduri-fiscale-conturi-%C8%99i-furnizori) | 20 | ` {{EXPRESIE_CONT_FISCAL}} ` | Pe caz |
| [Relații FROM, JOIN și condiții ON](#rela%C8%9Bii-from-join-%C8%99i-condi%C8%9Bii-on) | 17 | ` {{RELATIE_SQL}} ` | Pe caz |
| [Blocarea rândurilor și izolarea tranzacțiilor](#blocarea-r%C3%A2ndurilor-%C8%99i-izolarea-tranzac%C8%9Biilor) | 11 | ` {{BLOCARE_TRANZACTIE}} ` | Pe caz |
| [Ordine, paginare și limite](#ordine-paginare-%C8%99i-limite) | 15 | ` {{ORDINE_PAGINARE}} ` | Pe caz |
| [Atribuiri SQL și liste SET](#atribuiri-sql-%C8%99i-liste-set) | 9 | ` {{ATRIBUIRI_SQL}} ` | Pe caz |
| [Valori INSERT și compunerea interogărilor](#valori-insert-%C8%99i-compunerea-interog%C4%83rilor) | 16 | ` {{FRAGMENT_COMPUS}} ` | Pe caz |
| [Date calendaristice și filtre pe perioadă](#date-calendaristice-%C8%99i-filtre-pe-perioad%C4%83) | 9 | ` {{DATA_PERIOADA}} ` | Pe caz |
| [Câmpuri și calcule de document](#c%C3%A2mpuri-%C8%99i-calcule-de-document) | 28 | ` {{EXPRESIE_DOCUMENT}} ` | Pe caz |
| [Stare, vizibilitate și validare](#stare-vizibilitate-%C8%99i-validare) | 18 | ` {{STARE_SQL}} ` | Pe caz |
| [Permisiuni, legături temporare și configurare SQL](#permisiuni-leg%C4%83turi-temporare-%C8%99i-configurare-sql) | 8 | ` {{CONTEXT_PERMISIUNI}} ` | Pe caz |
| [Jurnal și declanșatoare SQL](#jurnal-%C8%99i-declan%C8%99atoare-sql) | 6 | ` {{CONTEXT_JURNAL}} ` | Pe caz |
| [Filtre pentru datele de curățat în VERCON](#filtre-pentru-datele-de-cur%C4%83%C8%9Bat-%C3%AEn-vercon) | 8 | ` {{FILTRU_CURATARE_VERCON}} ` | Pe caz |
| [Filtre pe copil în ADECHIT](#filtre-pe-copil-%C3%AEn-adechit) | 6 | ` {{FILTRU_COPIL_ADECHIT}} ` | Regulă comună |

## Nume de coloană

**` {{COLOANA}} `** · Etichetă. Uniformizează formele care indică un nume de câmp. În Python, un argument local poate deveni p_coloana dacă are mereu acest rol. Păstrează calificarea și citarea identificatorului. Pentru S.SursaCont sau NULL folosește o regulă de proiecție.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{coloana}} ` | 11 / 8 · expresie Python, f-string, formatare % | Pe caz. Coloana sau proiecția, după apel | ` …OUNT(*) FROM {{tabel}} WHERE ◇ = %s ` [conturi.py:200](../PYTHON/routes/avacont/configurari/plan_cont/conturi.py#L200)<br>` SELECT o.◇ AS Id, SUM(x.Suma) AS Suma F… ` [documente.py:65](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L65) |
| ` {{column}} ` | 8 / 8 · f-string, formatare % | Etichetă | ` …{table}} WHERE {{SCOPE}} AND ◇=%s LIMIT 1 ` [vercon_bc_delete.py:100](../PYTHON/routes/admin_cli/vercon_bc_delete.py#L100)<br>`` …STINCT `{{key}}` AS doc_id, `◇` AS n FROM `{{table}}` WHERE… `` [archive.py:125](../PYTHON/routes/vercon/archive.py#L125) |
| ` {{COLUMN}} ` | 3 / 2 · f-string | Etichetă | ` UPDATE {{table}} SET ◇ = {{COLUMN}} + 1 WHERE {{key… ` [print_count.py:77](../PYTHON/routes/forexe/print_count.py#L77)<br>` SELECT ◇ FROM {{table}} WHERE {{key_c… ` [print_count.py:80](../PYTHON/routes/forexe/print_count.py#L80) |
| ` {{_coloana(fel)}} ` | 2 / 2 · expresie Python | Regulă comună. Păstrează helperul | ` …er SET Fel = %s, Platit = 1, ◇ = %s WHERE IdOper = %s ` [documente.py:238](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L238)<br>` …ataOperatie, o.Explicatie, o.◇ AS IdRand, (SELECT SUM(x.Sum… ` [documente.py:316](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L316) |
| ` {{coloana_cod_client}} ` | 1 / 1 · expresie Python | Etichetă | ` …umirePartener, CodFiscal, Tip◇ FROM Parteneri WHERE COALESC… ` [facturi_plati.py:93](../PYTHON/routes/avacont/introducere_date/operatii/facturi_plati.py#L93) |
| ` {{_q(col)}} ` | 10 / 5 · expresie Python, formatare % | Etichetă | ` …UNT(*) FROM {{target}} WHERE ◇ IS NOT NULL AND {{_q(col)}} … ` [admin_demo.py:331](../PYTHON/routes/admin_cli/admin_demo.py#L331)<br>` SELECT ◇ AS id, COUNT(*) AS n FROM {{… ` [clasificatii_dubluri.py:72](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L72) |
| ` {{_q(columns[0])}} ` | 1 / 1 · .format() | Etichetă | ` …AND t.IdProdus=%s ORDER BY t.◇ LIMIT {{ROW_LIMIT + 1}} ` [vercon_profile.py:70](../PYTHON/routes/admin_cli/vercon_profile.py#L70) |
| ` {{_quote(column)}} ` | 1 / 1 · f-string | Etichetă | ` …FROM {{_quote(table)}} WHERE ◇ = %s ` [dependente.py:77](../PYTHON/utils/dependente.py#L77) |
| ` {{k_column}} ` | 1 / 1 · f-string | Etichetă | ` SELECT CodAngajament, ◇ FROM FX_Angajamente WHERE Co… ` [card_details.py:27](../PYTHON/KbotMobil/card_details.py#L27) |
| ` {{p_columns[0]}} ` | 2 / 1 · f-string | Etichetă | ` …s}}) ON DUPLICATE KEY UPDATE ◇ = {{p_columns[0]}} ` [tarife_import.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L141) |

## Chei și coloane de identificare

**` {{COLOANA_CHEIE}} `** · Etichetă. Păstrează tabela și cheia pe fiecare apel. O cheie compusă rămâne o listă de coloane, cu ordinea păstrată.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{cheie}} ` | 6 / 6 · f-string | Etichetă | ` … AS id FROM {{tabela}} WHERE ◇ = %s AND IMG = %s LIMIT 1 ` [capturi.py:152](../PYTHON/routes/forexe/capturi.py#L152)<br>` SELECT ◇ AS k FROM {{tabela}} WHERE I… ` [ddf_edit.py:1886](../PYTHON/routes/forexe/ddf_edit.py#L1886) |
| ` {{key}} ` | 37 / 21 · .format(), f-string, formatare %, variantă de apel | Etichetă | `` …}` WHERE `SubunitId`=%s AND `◇`=%s `` [repository.py:137](../PYTHON/routes/adechit/repository.py#L137)<br>` SELECT t.◇ FROM {{table}} t WHERE t.{{k… ` [vercon_oi_golire.py:141](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L141) |
| ` {{cheie_col}} ` | 2 / 2 · f-string | Etichetă | ` …*) FROM {{SIGN_TABLE}} WHERE ◇ = %s AND Camp = %s AND DataS… ` [pdf.py:297](../PYTHON/routes/forexe/pdf.py#L297)<br>` INSERT INTO {{SIGN_TABLE}} (◇, Camp, Rol, Semnatar, DataSe… ` [pdf.py:304](../PYTHON/routes/forexe/pdf.py#L304) |
| ` {{key_col}} ` | 3 / 3 · f-string | Etichetă | ` …UMN}} = {{COLUMN}} + 1 WHERE ◇ = %s ` [print_count.py:77](../PYTHON/routes/forexe/print_count.py#L77) |
| ` {{key_column}} ` | 1 / 1 · f-string | Etichetă | `` …s)}} FROM `{{table}}` WHERE `◇` IN ({{placeholders}}){{orde… `` [angajament_dump.py:175](../PYTHON/routes/forexe/angajament_dump.py#L175) |
| ` {{id_col}} ` | 1 / 1 · f-string | Etichetă | ` SELECT ◇ AS id FROM {{tabela}} WHERE … ` [capturi.py:152](../PYTHON/routes/forexe/capturi.py#L152) |
| ` {{pk}} ` | 4 / 3 · f-string, formatare % | Pe caz. Verifică dacă sunt mai multe coloane | ` SELECT ◇ AS id, DATE({{day}}) AS day,… ` [document_order.py:17](../PYTHON/routes/vercon/document_order.py#L17)<br>` …extra}} ORDER BY {{number}}, ◇ ` [document_order.py:45](../PYTHON/routes/vercon/document_order.py#L45) |
| ` {{t.key}} ` | 1 / 1 · f-string | Etichetă | `` SELECT T.`◇` AS cheie, {{acc}} AS id_acc… `` [clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157) |
| ` {{SCHEMA[table]["key"]}} ` | 1 / 1 · f-string | Etichetă | `` …{table}}`{{where}} ORDER BY `◇` `` [repository.py:80](../PYTHON/routes/adechit/repository.py#L80) |
| ` {{spec['cheie']}} ` | 6 / 6 · f-string | Etichetă | ` …OM {{spec['parinte']}} WHERE ◇ = %s LIMIT 1 ` [pdf.py:152](../PYTHON/routes/forexe/pdf.py#L152)<br>` …ERT INTO {{spec['tabela']}} (◇, NumeFisier, Dimensiune, Sha… ` [pdf.py:581](../PYTHON/routes/forexe/pdf.py#L581) |
| ` {{spec['key']}} ` | 13 / 6 · formatare %, variantă de apel | Etichetă | `` …able']}}` WHERE {{_SC}} AND `◇`=%s `` [archive.py:75](../PYTHON/routes/vercon/archive.py#L75)<br>` SELECT t.◇ AS id,t.{{spec['num']}} AS n… ` [oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40) |
| ` {{SPEC[family]['key']}} ` | 1 / 1 · variantă de apel | Pe caz. Numai în varianta apelului | ` …s AND t.ExercitiuId=%s AND t.◇=%s ORDER BY t.ID FOR UPDATE ` [oi.py:348](../PYTHON/routes/vercon/oi.py#L348) |
| ` {{spec['parinte']}} ` | 2 / 2 · f-string | Etichetă | ` SELECT 1 FROM ◇ WHERE {{spec['cheie']}} = %s… ` [pdf.py:152](../PYTHON/routes/forexe/pdf.py#L152)<br>` UPDATE ◇ SET Semnatura = %s WHERE {{s… ` [pdf.py:614](../PYTHON/routes/forexe/pdf.py#L614) |

## Liste de coloane și proiecții SELECT

**` {{PROIECTIE_SQL}} `** · Etichetă. Uniformizează eticheta listei de câmpuri. Păstrează ordinea, aliasurile și calculele SELECT. Un nume simplu nu dovedește că lista este fixă.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{cols}} ` | 1 / 1 · formatare % | Etichetă | `` SELECT ◇ FROM `{{table}}` WHERE {{sql… `` [repository.py:52](../PYTHON/routes/vercon/repository.py#L52) |
| ` {{columns}} ` | 1 / 1 · f-string | Etichetă | ` …INTO {{FURNIZOR_TABLE}} (DC, ◇) VALUES (%s, {{marks}}) ON D… ` [facturi_store.py:53](../PYTHON/routes/efactura/facturi_store.py#L53) |
| ` {{_COLUMNS}} ` | 7 / 7 · f-string | Etichetă | ` SELECT ◇, {{_FRESH}} AS Proaspat FROM… ` [furnizori.py:63](../PYTHON/utils/furnizori.py#L63)<br>` SELECT ◇ FROM {{TABLE}} C ORDER BY C.… ` [partner_accounts.py:176](../PYTHON/utils/partner_accounts.py#L176) |
| ` {{_select_list(columns)}} ` | 1 / 1 · formatare % | Etichetă | ` SELECT ◇ FROM {{_q(db)}}.{{_q(table)}… ` [admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333) |
| ` {{', '.join(_ROW_KEYS)}} ` | 1 / 1 · f-string | Etichetă | ` …O BurseStat_Randuri (IdStat, ◇) VALUES (%s, {{', '.join(['%… ` [stat.py:108](../PYTHON/routes/avacont/introducere_date/burse_stat/stat.py#L108) |
| `` {{', '.join('`%s`' % c for c in names)}} `` | 1 / 1 · formatare % | Etichetă | `` INSERT INTO `{{table}}` (◇) VALUES ({{', '.join(['%s'] … `` [repository.py:62](../PYTHON/routes/vercon/repository.py#L62) |
| ` {{', '.join(COLUMNS)}} ` | 1 / 1 · f-string | Etichetă | ` … INTO NavetaCadre_Deconturi (◇) VALUES ({{marks}}) ` [storage.py:143](../PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py#L143) |
| ` {{', '.join(names)}} ` | 1 / 1 · f-string | Etichetă | ` INSERT INTO EF_Clienti (◇) VALUES ({{', '.join(['%s'] … ` [facturi_store.py:118](../PYTHON/routes/efactura/facturi_store.py#L118) |
| [M1](#expresii-pe-mai-multe-linii) | 4 / 4 · expresie Python | Pe caz. Păstrează expresia compusă | ` SELECT ◇ FROM Parteneri P ` [partners.py:27](../PYTHON/routes/vercon/partners.py#L27)<br>` SELECT ◇ FROM Parteneri P WHERE COALE… ` [supplier_create.py:70](../PYTHON/routes/vercon/supplier_create.py#L70) |
| `` {{','.join(f'`{k}`' for k in keys)}} `` | 1 / 1 · expresie Python | Etichetă | `` INSERT INTO `AD_{{table}}` (◇) VALUES ({{','.join(['%s'] *… `` [repository.py:144](../PYTHON/routes/adechit/repository.py#L144) |
| ` {{", ".join(_COLOANE)}} ` | 3 / 3 · expresie Python | Etichetă | ` SELECT ◇ FROM FX_SumarAng_Linii WHERE… ` [sumar_angajamente_versiuni.py:235](../PYTHON/routes/forexe/sumar_angajamente_versiuni.py#L235)<br>` …_SumarAng_Linii (IdVersiune, ◇) VALUES (%s, {{", ".join(["%… ` [sumar_angajamente_versiuni.py:250](../PYTHON/routes/forexe/sumar_angajamente_versiuni.py#L250) |
| ` {{", ".join(_q(c) for c in pk)}} ` | 1 / 1 · expresie Python | Etichetă | ` ORDER BY ◇ ` [admin_dbview.py:236](../PYTHON/routes/admin_cli/admin_dbview.py#L236) |
| ` {{", ".join(_q(c["name"]) for c in cols)}} ` | 1 / 1 · formatare % | Etichetă | ` …ET_DB)}}.{{_q(t["table"])}} (◇) SELECT {{", ".join(exprs)}}… ` [admin_demo.py:285](../PYTHON/routes/admin_cli/admin_demo.py#L285) |
| ` {{", ".join(CLIENT_COLUMNS)}} ` | 2 / 2 · expresie Python | Etichetă | ` SELECT ◇ FROM EF_Clienti ` [facturi_store.py:100](../PYTHON/routes/efactura/facturi_store.py#L100) |
| ` {{", ".join(coloane)}} ` | 1 / 1 · formatare % | Etichetă | ` INSERT INTO {{tabela}} (◇) VALUES ({{", ".join(["%s"] … ` [finantare_buget_trim.py:356](../PYTHON/routes/forexe/finantare_buget_trim.py#L356) |
| ` {{", ".join(COLUMNS)}} ` | 2 / 2 · expresie Python | Etichetă | ` SELECT ◇ FROM EF_Token WHERE DC = %s ` [token_store.py:36](../PYTHON/routes/efactura/token_store.py#L36) |
| ` {{", ".join(exprs)}} ` | 1 / 1 · formatare % | Etichetă | ` …"]) for c in cols)}}) SELECT ◇ FROM {{_q(src)}}.{{_q(t["tab… ` [admin_demo.py:285](../PYTHON/routes/admin_cli/admin_demo.py#L285) |
| `` {{", ".join(f"`{c}`" for c in entry["pk"])}} `` | 1 / 1 · expresie Python | Etichetă | ` ORDER BY ◇ ` [angajament_dump.py:174](../PYTHON/routes/forexe/angajament_dump.py#L174) |
| ` {{", ".join(FURNIZOR_COLUMNS)}} ` | 1 / 1 · expresie Python | Etichetă | ` SELECT ◇ FROM AVACONT_COMUN.Unitati_D… ` [facturi_store.py:43](../PYTHON/routes/efactura/facturi_store.py#L43) |
| ` {{", ".join(LINIE_COLUMNS)}} ` | 1 / 1 · expresie Python | Etichetă | ` SELECT ◇ FROM EF_FacturiLinii WHERE I… ` [facturi_store.py:167](../PYTHON/routes/efactura/facturi_store.py#L167) |
| ` {{",".join(_q(c) for c in pick)}} ` | 1 / 1 · expresie Python | Etichetă | ` SELECT ◇ FROM FX_Angajamente WHERE Co… ` [angajament_stergere.py:139](../PYTHON/routes/admin_cli/angajament_stergere.py#L139) |
| ` {{campuri_autor}} ` | 1 / 1 · f-string | Etichetă | ` SELECT r.IDREV, {{data}}, ◇ FROM FX_DDF_REV r {{legatura… ` [authors.py:41](../PYTHON/KbotMobil/authors.py#L41) |
| ` {{names}} ` | 2 / 2 · f-string | Etichetă | ` …O {{COMMON_DB}}.{{p_table}} (◇) VALUES ({{marks}}) ON DUPLI… ` [tarife_import.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L141)<br>` … 'IdClsf' AND TABLE_NAME IN (◇) AND COLUMN_COMMENT LIKE '%{… ` [clsf_pair.py:182](../PYTHON/utils/clsf_pair.py#L182) |
| ` {{select}} ` | 3 / 3 · .format(), f-string, formatare % | Etichetă | ` SELECT ◇ FROM {{_q(db)}}.{{_q(table)}… ` [admin_dbview.py:532](../PYTHON/routes/admin_cli/admin_dbview.py#L532)<br>` SELECT t.*◇ FROM {{_q(table)}} t{{join}}… ` [vercon_profile.py:70](../PYTHON/routes/admin_cli/vercon_profile.py#L70) |
| ` {{q}} ` | 2 / 1 · formatare % | Etichetă | ` SELECT ◇ FROM {{_q(db)}}.{{_q(table)}… ` [admin_dbview.py:485](../PYTHON/routes/admin_cli/admin_dbview.py#L485) |
| ` {{ord_fields_signed_sql("o")}} ` | 2 / 2 · expresie Python | Etichetă | ` …emnatura, ''), ' ', '')) = 0 ◇ ORDER BY o.DataORD, o.NrORD ` [ddf_director.py:72](../PYTHON/routes/forexe/ddf_director.py#L72)<br>` …ERE o.IDORDP IN ({{k_marks}})◇ ` [ddf_flux_core.py:303](../PYTHON/routes/forexe/ddf_flux_core.py#L303) |
| ` {{_FACTURA_SELECT}} ` | 2 / 2 · f-string | Etichetă | ` SELECT ◇, c.DenumireClient AS ClientD… ` [facturi_store.py:145](../PYTHON/routes/efactura/facturi_store.py#L145) |

## Tabele, vederi și alte obiecte SQL

**` {{OBIECT_SQL}} `** · Etichetă. Păstrează tipul obiectului, schema, numele și regula de citare. O tabelă, un view și un trigger pot avea aceeași etichetă de familie și rezolvări distincte.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{tabel}} ` | 12 / 12 · expresie Python, f-string | Etichetă | ` SELECT COUNT(*) FROM ◇ WHERE {{coloana}} = %s ` [conturi.py:200](../PYTHON/routes/avacont/configurari/plan_cont/conturi.py#L200)<br>` UPDATE ◇ SET Suma = Suma - %s WHERE I… ` [NoteC_burse_elimina.py:81](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L81) |
| ` {{tabela}} ` | 14 / 14 · f-string, formatare % | Etichetă | ` SELECT {{id_col}} AS id FROM ◇ WHERE {{cheie}} = %s AND IMG… ` [capturi.py:152](../PYTHON/routes/forexe/capturi.py#L152)<br>` UPDATE ◇ SET CodAngajament = %s WHERE… ` [ddf_trimitere.py:230](../PYTHON/routes/forexe/ddf_trimitere.py#L230) |
| ` {{table}} ` | 54 / 54 · .format(), expresie Python, f-string, formatare %, variantă de apel | Etichetă | ` SELECT d.* FROM AD_◇ d JOIN AD_Plati p ON p.IDPL=… ` [parent_statement.py:34](../PYTHON/routes/adechit/parent_statement.py#L34)<br>`` INSERT INTO `AD_◇` ({{','.join(f'`{k}`' for k … `` [repository.py:144](../PYTHON/routes/adechit/repository.py#L144) |
| ` {{TABLE}} ` | 33 / 32 · f-string | Etichetă | ` SELECT 1 FROM ◇ WHERE ID=%s AND DEST_SUBUNIT… ` [bu_links.py:49](../PYTHON/routes/vercon/bu_links.py#L49)<br>` INSERT INTO ◇ (CodFiscal, Denumire, Adresa… ` [furnizori.py:136](../PYTHON/utils/furnizori.py#L136) |
| ` {{p_table}} ` | 1 / 1 · f-string | Etichetă | ` INSERT INTO {{COMMON_DB}}.◇ ({{names}}) VALUES ({{marks}… ` [tarife_import.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L141) |
| ` {{_q(table)}} ` | 21 / 20 · .format(), expresie Python, f-string, formatare %, variantă de apel | Etichetă | ` …t(columns)}} FROM {{_q(db)}}.◇{{where}}{{_order_by(pk)}} LI… ` [admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333)<br>` TRUNCATE TABLE ◇ ` [avacont_wipe.py:79](../PYTHON/routes/admin_cli/avacont_wipe.py#L79) |
| ` {{_quote(table)}} ` | 1 / 1 · f-string | Etichetă | ` SELECT COUNT(*) AS N FROM ◇ WHERE {{_quote(column)}} = %… ` [dependente.py:77](../PYTHON/utils/dependente.py#L77) |
| ` {{_q(name)}} ` | 4 / 4 · formatare % | Pe caz. Tabelă sau trigger, după apel | ` ANALYZE TABLE {{_q(db)}}.◇ ` [admin_cli.py:412](../PYTHON/routes/admin_cli/admin_cli.py#L412)<br>` CREATE TRIGGER {{_q(db)}}.◇ {{timing}} {{event}} ON {{_q… ` [journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233) |
| ` {{_q(None, table)}} ` | 1 / 1 · f-string | Etichetă | ` UPDATE ◇ T JOIN FX_Indicatori I ON I.… ` [clsf_pair.py:114](../PYTHON/utils/clsf_pair.py#L114) |
| ` {{_q(t["n"])}} ` | 1 / 1 · formatare % | Etichetă | ` …OUNT(*) AS n FROM {{_q(db)}}.◇ ` [admin_cli.py:371](../PYTHON/routes/admin_cli/admin_cli.py#L371) |
| ` {{_q(t["table"])}} ` | 3 / 2 · formatare % | Etichetă | ` …ELETE FROM {{_q(TARGET_DB)}}.◇ ` [admin_demo.py:277](../PYTHON/routes/admin_cli/admin_demo.py#L277)<br>` …NSERT INTO {{_q(TARGET_DB)}}.◇ ({{", ".join(_q(c["name"]) f… ` [admin_demo.py:285](../PYTHON/routes/admin_cli/admin_demo.py#L285) |
| ` {{_q(view)}} ` | 1 / 1 · f-string | Etichetă | ` …ATE VIEW {{_q(TEMPLATE_DB)}}.◇ ` [provizionare.py:579](../PYTHON/routes/inregistrare/provizionare.py#L579) |
| ` {{spec['tabela']}} ` | 4 / 4 · f-string | Etichetă | ` SELECT Sha256 FROM ◇ WHERE {{spec['cheie']}} = %s… ` [pdf.py:159](../PYTHON/routes/forexe/pdf.py#L159)<br>` INSERT INTO ◇ ({{spec['cheie']}}, NumeFisi… ` [pdf.py:581](../PYTHON/routes/forexe/pdf.py#L581) |
| ` {{spec['table']}} ` | 7 / 7 · f-string, formatare %, variantă de apel | Etichetă | `` SELECT * FROM `◇` WHERE {{_SC}} AND `{{spec['… `` [archive.py:75](../PYTHON/routes/vercon/archive.py#L75)<br>` UPDATE ◇ SET Anulat=1, MotivAnulare=%… ` [oi.py:509](../PYTHON/routes/vercon/oi.py#L509) |
| ` {{SPEC[family]['table']}} ` | 1 / 1 · variantă de apel | Pe caz. Numai în varianta apelului | ` SELECT t.* FROM ◇ t WHERE t.SubunitId=%s AND t… ` [oi.py:348](../PYTHON/routes/vercon/oi.py#L348) |
| ` {{BANC_TABLE}} ` | 3 / 3 · f-string | Etichetă | `` INSERT INTO `◇` (Tip, IdDoc, NumeFisier, Pa… `` [pdf_banc.py:93](../PYTHON/routes/forexe/pdf_banc.py#L93)<br>`` …, Dimensiune, Operator FROM `◇` ORDER BY Id DESC LIMIT 500 `` [pdf_banc.py:141](../PYTHON/routes/forexe/pdf_banc.py#L141) |
| ` {{bu_links.LINES}} ` | 4 / 4 · f-string | Etichetă | ` …IUNE,l.ORIGINE_VARIANTA FROM ◇ l JOIN {{bu_links.TABLE}} t … ` [bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15)<br>` INSERT INTO ◇ (BU_ID,SURSA_VARIANTA,SURSA_… ` [bu.py:181](../PYTHON/routes/vercon/bu.py#L181) |
| ` {{bu_links.TABLE}} ` | 7 / 7 · f-string | Etichetă | ` …OM {{bu_links.LINES}} l JOIN ◇ t ON t.ID=l.BU_ID WHERE t.{{… ` [bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15)<br>` …t.DEST_BP) AS bp_number FROM ◇ t JOIN VC_Subunitati s ON s.… ` [bu_routes.py:24](../PYTHON/routes/vercon/bu_routes.py#L24) |
| ` {{CHUNK_TABLE}} ` | 3 / 3 · f-string | Etichetă | ` SELECT Sha256, Continut FROM ◇ WHERE Sha256 IN ({{marks}}) ` [pdf.py:336](../PYTHON/routes/forexe/pdf.py#L336)<br>` INSERT INTO ◇ (Sha256, Dimensiune, Continu… ` [pdf.py:367](../PYTHON/routes/forexe/pdf.py#L367) |
| ` {{FURNIZOR_TABLE}} ` | 2 / 2 · f-string | Etichetă | ` INSERT INTO ◇ (DC, {{columns}}) VALUES (%s… ` [facturi_store.py:53](../PYTHON/routes/efactura/facturi_store.py#L53) |
| ` {{furnizori.TABLE}} ` | 2 / 2 · f-string | Etichetă | ` …numire FROM {{TABLE}} B JOIN ◇ F ON F.IdFurnizor = B.IdFurn… ` [partner_beneficiari.py:22](../PYTHON/utils/partner_beneficiari.py#L22) |
| ` {{NODE_TABLE}} ` | 1 / 1 · f-string | Etichetă | ` …VALOARE AS option_value FROM ◇ AS n LEFT JOIN {{OPTION_TABL… ` [report_catalog.py:58](../PYTHON/routes/vercon/report_catalog.py#L58) |
| ` {{OPTION_TABLE}} ` | 1 / 1 · f-string | Etichetă | ` …{NODE_TABLE}} AS n LEFT JOIN ◇ AS o ON o.COD_NOD=n.COD_NOD … ` [report_catalog.py:58](../PYTHON/routes/vercon/report_catalog.py#L58) |
| ` {{persoane.TABLE}} ` | 1 / 1 · f-string | Etichetă | ` SELECT CNP FROM ◇ ` [parteneri_edit.py:261](../PYTHON/routes/forexe/parteneri_edit.py#L261) |
| ` {{sfp.NODE_TABLE}} ` | 1 / 1 · f-string | Etichetă | ` INSERT INTO ◇ (COD_NOD, COD_PARINTE, DENUM… ` [vercon_sfp.py:134](../PYTHON/routes/admin_cli/vercon_sfp.py#L134) |
| ` {{sfp.OPTION_TABLE}} ` | 2 / 2 · f-string | Etichetă | ` DELETE FROM ◇ WHERE COD_NOD=%s AND CHEIE_O… ` [vercon_sfp.py:145](../PYTHON/routes/admin_cli/vercon_sfp.py#L145)<br>` INSERT INTO ◇ (COD_NOD, CHEIE_OPTIUNE, TIP… ` [vercon_sfp.py:149](../PYTHON/routes/admin_cli/vercon_sfp.py#L149) |
| ` {{SIGN_TABLE}} ` | 2 / 2 · f-string | Etichetă | ` SELECT COUNT(*) FROM ◇ WHERE {{cheie_col}} = %s AND… ` [pdf.py:297](../PYTHON/routes/forexe/pdf.py#L297)<br>` INSERT INTO ◇ ({{cheie_col}}, Camp, Rol, S… ` [pdf.py:304](../PYTHON/routes/forexe/pdf.py#L304) |
| ` {{header}} ` | 6 / 6 · .format(), f-string, variantă de apel | Etichetă | ` …ID FROM {{lines}} {{a}} JOIN ◇ {{h}} ON {{h}}.SubunitId={{a… ` [nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)<br>` UPDATE ◇ SET Version=Version+1 WHERE … ` [vercon_storno_prices.py:220](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L220) |
| ` {{lines}} ` | 3 / 3 · .format(), f-string | Etichetă | ` SELECT DISTINCT p.ID FROM ◇ {{a}} JOIN {{header}} {{h}} … ` [nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)<br>` SELECT {{day}} AS d FROM ◇ {{alias}} JOIN {{header}} {{… ` [report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14) |
| ` {{meal[0]}} ` | 1 / 1 · .format() | Etichetă | ` …el, x.Tip, x.Explicatie FROM ◇ x JOIN VC_LABC h ON h.Subuni… ` [lista.py:78](../PYTHON/routes/vercon/lista.py#L78) |
| ` {{full}} ` | 4 / 4 · expresie Python, formatare % | Etichetă | ` …}} AS id, COUNT(*) AS n FROM ◇ WHERE {{_q(col)}} IN ({{','.… ` [clasificatii_dubluri.py:72](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L72)<br>` UPDATE IGNORE ◇ SET {{', '.join(sets)}} WHER… ` [unitati_proiect.py:365](../PYTHON/routes/admin_cli/unitati_proiect.py#L365) |
| ` {{src}} ` | 2 / 2 · f-string | Etichetă | ` … {{unit}}) AS potriviri FROM ◇ WHERE {{acc}} IS NOT NULL AN… ` [clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157)<br>` UPDATE ◇ SET T.IdClsf = (SELECT C.IDC… ` [clsf_pair.py:171](../PYTHON/utils/clsf_pair.py#L171) |
| ` {{target}} ` | 3 / 3 · formatare % | Etichetă | ` SELECT COUNT(*) AS n FROM ◇ WHERE {{where}} ` [admin_demo.py:183](../PYTHON/routes/admin_cli/admin_demo.py#L183) |
| ` {{_TARGET}} ` | 5 / 5 · formatare % | Etichetă | ` INSERT INTO ◇ SELECT {{_values(db, child, … ` [journal_triggers.py:190](../PYTHON/routes/admin_cli/journal_triggers.py#L190) |

## Tabele din rapoartele VERCON

**` {{TABLE:Nume}} `** · Păstrează. Păstrează sintaxa existentă {{TABLE:Nume}}. Motorul VERCON extrage numele și aplică regulile de acces și context ale raportului.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{TABLE:Parteneri}} ` | 2 / 1 · raport VERCON | Păstrează | ` …ntrare=n.IdIntrare LEFT JOIN ◇ p ON p.CodFiscal=n.CodParten… ` [receipts.sql:1](../PYTHON/reports/vercon/queries/receipts.sql#L1) |
| ` {{TABLE:VC_Cina}} ` | 1 / 1 · raport VERCON | Păstrează | ` …Id,i.IdFel,i.Explicatie FROM ◇ i WHERE i.IdLista=%(document… ` [food_items.sql:1](../PYTHON/reports/vercon/queries/food_items.sql#L1) |
| ` {{TABLE:VC_Clienti}} ` | 8 / 4 · raport VERCON | Păstrează | ` …nsum=h.IdBonConsum LEFT JOIN ◇ c ON c.IDC=h.IDC WHERE COALE… ` [consumption.sql:1](../PYTHON/reports/vercon/queries/consumption.sql#L1)<br>` …ver,c.Denumire AS party FROM ◇ c ORDER BY c.Denumire,c.IDC ` [oi_holders.sql:1](../PYTHON/reports/vercon/queries/oi_holders.sql#L1) |
| ` {{TABLE:VC_ComisieNIR}} ` | 1 / 1 · raport VERCON | Păstrează | ` …c.Receptie3,c.Receptie4 FROM ◇ c ` [committee.sql:1](../PYTHON/reports/vercon/queries/committee.sql#L1) |
| ` {{TABLE:VC_Dejun}} ` | 1 / 1 · raport VERCON | Păstrează | ` …Id,i.IdFel,i.Explicatie FROM ◇ i WHERE i.IdLista=%(document… ` [food_items.sql:1](../PYTHON/reports/vercon/queries/food_items.sql#L1) |
| ` {{TABLE:VC_Iesiri_H}} ` | 6 / 4 · raport VERCON | Păstrează | ` …AS value,'bc' AS family FROM ◇ h JOIN {{TABLE:VC_Iesiri}} i… ` [consumption.sql:1](../PYTHON/reports/vercon/queries/consumption.sql#L1)<br>` … {{TABLE:VC_LegBCLA}} l JOIN ◇ h ON h.IdBonConsum=l.IdBonCo… ` [food_bons.sql:1](../PYTHON/reports/vercon/queries/food_bons.sql#L1) |
| ` {{TABLE:VC_Iesiri}} ` | 3 / 3 · raport VERCON | Păstrează | ` …{{TABLE:VC_Iesiri_H}} h JOIN ◇ i ON i.IdBonConsum=h.IdBonCo… ` [consumption.sql:1](../PYTHON/reports/vercon/queries/consumption.sql#L1)<br>` …sum,i.ID,h.NumarBC,NULL FROM ◇ i JOIN {{TABLE:VC_Iesiri_H}}… ` [ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1) |
| ` {{TABLE:VC_IesiriRetur}} ` | 2 / 2 · raport VERCON | Păstrează | ` …{{TABLE:VC_Iesiri_H}} h JOIN ◇ i ON i.IdBonConsum=h.IdBonCo… ` [consumption.sql:1](../PYTHON/reports/vercon/queries/consumption.sql#L1)<br>` …sum,i.ID,h.NumarBC,NULL FROM ◇ i JOIN {{TABLE:VC_Iesiri_H}}… ` [ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1) |
| ` {{TABLE:VC_Intrari}} ` | 2 / 2 · raport VERCON | Păstrează | ` …CodPartener AS supplier FROM ◇ i JOIN {{TABLE:VC_NIR}} n ON… ` [ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1)<br>` …FROM {{TABLE:VC_NIR}} n JOIN ◇ i ON i.IdIntrare=n.IdIntrare… ` [receipts.sql:1](../PYTHON/reports/vercon/queries/receipts.sql#L1) |
| ` {{TABLE:VC_IntrariStorno}} ` | 2 / 2 · raport VERCON | Păstrează | ` …,n.NrFact,n.CodPartener FROM ◇ i JOIN {{TABLE:VC_NIR}} n ON… ` [ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1)<br>` …FROM {{TABLE:VC_NIR}} n JOIN ◇ i ON i.IdIntrare=n.IdIntrare… ` [receipts.sql:1](../PYTHON/reports/vercon/queries/receipts.sql#L1) |
| ` {{TABLE:VC_LABC}} ` | 2 / 2 · raport VERCON | Păstrează | ` …V,l.Cina_D,l.Comentarii FROM ◇ h LEFT JOIN {{TABLE:VC_Lista… ` [food_header.sql:1](../PYTHON/reports/vercon/queries/food_header.sql#L1)<br>` …h.ValoareLista AS value FROM ◇ h WHERE h.Anulat=0 ORDER BY … ` [food_history.sql:1](../PYTHON/reports/vercon/queries/food_history.sql#L1) |
| ` {{TABLE:VC_LegBCLA}} ` | 2 / 2 · raport VERCON | Păstrează | ` …,c.Denumire AS receiver FROM ◇ l JOIN {{TABLE:VC_Iesiri_H}}… ` [food_bons.sql:1](../PYTHON/reports/vercon/queries/food_bons.sql#L1)<br>` …i.ValoareCUTVA AS value FROM ◇ l JOIN {{TABLE:VC_Iesiri_H}}… ` [food_consumption.sql:1](../PYTHON/reports/vercon/queries/food_consumption.sql#L1) |
| ` {{TABLE:VC_ListaAlimente}} ` | 1 / 1 · raport VERCON | Păstrează | ` …{TABLE:VC_LABC}} h LEFT JOIN ◇ l ON l.IDLISTA=h.IdLista WHE… ` [food_header.sql:1](../PYTHON/reports/vercon/queries/food_header.sql#L1) |
| ` {{TABLE:VC_Masini}} ` | 6 / 3 · raport VERCON | Păstrează | ` … pr ON pr.ID=pp.ID LEFT JOIN ◇ m ON m.IdMasina=pr.IdMasina … ` [metadata.sql:1](../PYTHON/reports/vercon/queries/metadata.sql#L1)<br>` …ory,m.Masina AS account FROM ◇ m ORDER BY m.Masina,m.IdMasi… ` [oi_accounts.sql:1](../PYTHON/reports/vercon/queries/oi_accounts.sql#L1) |
| ` {{TABLE:VC_MicDejun}} ` | 1 / 1 · raport VERCON | Păstrează | ` …Id,i.IdFel,i.Explicatie FROM ◇ i WHERE i.IdLista=%(document… ` [food_items.sql:1](../PYTHON/reports/vercon/queries/food_items.sql#L1) |
| ` {{TABLE:VC_NIR}} ` | 4 / 2 · raport VERCON | Păstrează | ` … {{TABLE:VC_Intrari}} i JOIN ◇ n ON n.IdIntrare=i.IdIntrare… ` [ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1)<br>` …DataFc) AS invoice_date FROM ◇ n JOIN {{TABLE:VC_Intrari}} … ` [receipts.sql:1](../PYTHON/reports/vercon/queries/receipts.sql#L1) |
| ` {{TABLE:VC_OI_Casare}} ` | 2 / 2 · raport VERCON | Păstrează | ` …ID,NRBC,IDC_BC,IdMasina FROM ◇ c WHERE Anulat=0 ` [custody_ledger.sql:1](../PYTHON/reports/vercon/queries/custody_ledger.sql#L1)<br>` …TVA,o.ValoareCUTVA,'bs' FROM ◇ o LEFT JOIN {{TABLE:VC_Clien… ` [oi_documents.sql:1](../PYTHON/reports/vercon/queries/oi_documents.sql#L1) |
| ` {{TABLE:VC_OI_Predare}} ` | 2 / 2 · raport VERCON | Păstrează | ` …er,IdMasina AS category FROM ◇ p WHERE Anulat=0 UNION ALL S… ` [custody_ledger.sql:1](../PYTHON/reports/vercon/queries/custody_ledger.sql#L1)<br>` …AS value,'bp' AS family FROM ◇ o LEFT JOIN {{TABLE:VC_Clien… ` [oi_documents.sql:1](../PYTHON/reports/vercon/queries/oi_documents.sql#L1) |
| ` {{TABLE:VC_OI_Transfer}} ` | 3 / 2 · raport VERCON | Păstrează | ` …ID,NRBT,IDC_BT,IdMasina FROM ◇ t WHERE Anulat=0 UNION ALL S… ` [custody_ledger.sql:1](../PYTHON/reports/vercon/queries/custody_ledger.sql#L1)<br>` …TVA,o.ValoareCUTVA,'bt' FROM ◇ o LEFT JOIN {{TABLE:VC_Clien… ` [oi_documents.sql:1](../PYTHON/reports/vercon/queries/oi_documents.sql#L1) |
| ` {{TABLE:VC_Produse}} ` | 1 / 1 · raport VERCON | Păstrează | ` …E:VC_ProduseP}} pp LEFT JOIN ◇ pr ON pr.ID=pp.ID LEFT JOIN … ` [metadata.sql:1](../PYTHON/reports/vercon/queries/metadata.sql#L1) |
| ` {{TABLE:VC_ProduseP}} ` | 1 / 1 · raport VERCON | Păstrează | ` …ory,m.Masina AS account FROM ◇ pp LEFT JOIN {{TABLE:VC_Prod… ` [metadata.sql:1](../PYTHON/reports/vercon/queries/metadata.sql#L1) |
| ` {{TABLE:VC_Settings}} ` | 1 / 1 · raport VERCON | Păstrează | ` …s.SettingKey,s.IntValue FROM ◇ s ` [settings.sql:1](../PYTHON/reports/vercon/queries/settings.sql#L1) |

## Scheme și baze de date

**` {{SCHEMA_SQL}} `** · Etichetă. Păstrează schema concretă sau regula de alegere. Separă baza aleasă de AVACONT_COMUN, AVACONT_JURNAL și sursele folosite de fiecare comandă.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{COMMON_DB}} ` | 80 / 66 · expresie Python, f-string, formatare % | Etichetă. Păstrează schema comună | ` … FROM FX_NoteCAB n LEFT JOIN ◇.Unitati_Utilizatori u ON u.U… ` [card_details.py:44](../PYTHON/KbotMobil/card_details.py#L44)<br>`` …CT DC, NumeUnitate, CF FROM `◇`.`Unitati` `` [admin_cli.py:190](../PYTHON/routes/admin_cli/admin_cli.py#L190) |
| ` {{db}} ` | 3 / 3 · f-string | Etichetă | `` CREATE TABLE IF NOT EXISTS `◇`.`{{LEDGER}}` LIKE `{{SOURCE… `` [runner.py:253](../PYTHON/routes/one_time/runner.py#L253)<br>`` …CT Hash, Nume, RulatLa FROM `◇`.`{{LEDGER}}` WHERE Hash = %… `` [runner.py:264](../PYTHON/routes/one_time/runner.py#L264) |
| ` {{_q(db)}} ` | 12 / 11 · formatare % | Etichetă | ` SELECT COUNT(*) AS n FROM ◇.{{_q(t["n"])}} ` [admin_cli.py:371](../PYTHON/routes/admin_cli/admin_cli.py#L371)<br>` ANALYZE TABLE ◇.{{_q(name)}} ` [admin_cli.py:412](../PYTHON/routes/admin_cli/admin_cli.py#L412) |
| ` {{_q(schema)}} ` | 2 / 2 · expresie Python, formatare % | Etichetă | ` SELECT COUNT(*) AS n FROM ◇.{{_q(table)}} ` [admin_demo.py:86](../PYTHON/routes/admin_cli/admin_demo.py#L86) |
| ` {{_q(src)}} ` | 2 / 2 · formatare % | Etichetă | `` …TINCT SursaSector AS ss FROM ◇.`TZ_Subunitati` `` [admin_demo.py:188](../PYTHON/routes/admin_cli/admin_demo.py#L188) |
| ` {{_q(TARGET_DB)}} ` | 4 / 4 · formatare % | Etichetă | `` SELECT CodFiscal FROM ◇.`EF_Furnizor` LIMIT 1 `` [admin_demo.py:265](../PYTHON/routes/admin_cli/admin_demo.py#L265)<br>` INSERT INTO ◇.{{_q(t["table"])}} ({{", ".j… ` [admin_demo.py:285](../PYTHON/routes/admin_cli/admin_demo.py#L285) |
| ` {{_q(TEMPLATE_DB)}} ` | 3 / 3 · f-string | Etichetă | ` …TIME_LEDGER)}} SELECT * FROM ◇.{{_q(ONE_TIME_LEDGER)}} ` [provizionare.py:537](../PYTHON/routes/inregistrare/provizionare.py#L537)<br>` SHOW CREATE TABLE ◇.{{_q(table)}} ` [provizionare.py:562](../PYTHON/routes/inregistrare/provizionare.py#L562) |
| ` {{_q(db, 'Clasificatii')}} ` | 2 / 2 · f-string | Etichetă | ` …itate, (SELECT COUNT(*) FROM ◇ C WHERE C.IdClsfAcc = {{acc}… ` [clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157) |
| ` {{_q(db, 'FX_Indicatori')}} ` | 1 / 1 · f-string | Etichetă | ` LEFT JOIN ◇ I ON I.CodAI = T.CodAI ` [clsf_pair.py:139](../PYTHON/utils/clsf_pair.py#L139) |
| ` {{dc}} ` | 1 / 1 · f-string | Etichetă | ` DROP DATABASE ◇ ` [provizionare.py:521](../PYTHON/routes/inregistrare/provizionare.py#L521) |
| ` {{_q(dc)}} ` | 3 / 3 · f-string | Etichetă | ` CREATE DATABASE ◇ CHARACTER SET {{charset}} CO… ` [provizionare.py:520](../PYTHON/routes/inregistrare/provizionare.py#L520)<br>` INSERT INTO ◇.{{_q(ONE_TIME_LEDGER)}} SELE… ` [provizionare.py:537](../PYTHON/routes/inregistrare/provizionare.py#L537) |
| ` {{JOURNAL_DB}} ` | 7 / 7 · formatare % | Etichetă. Păstrează schema de jurnal | `` INSERT INTO `◇`.`JRN_Operations` (OpKey, St… `` [admin_ops.py:61](../PYTHON/routes/admin_cli/admin_ops.py#L61)<br>`` UPDATE `◇`.`JRN_Operations` SET EndedA… `` [admin_ops.py:83](../PYTHON/routes/admin_cli/admin_ops.py#L83) |
| ` {{jt.JOURNAL_DB}} ` | 7 / 7 · formatare % | Etichetă. Păstrează schema de jurnal | `` …, Signature, CreatedAt FROM `◇`.`JRN_TriggerRevisions` ORDE… `` [journal_page.py:63](../PYTHON/routes/admin_cli/journal_page.py#L63)<br>`` INSERT INTO `◇`.`JRN_TriggerRevisions` (Gen… `` [journal_page.py:126](../PYTHON/routes/admin_cli/journal_page.py#L126) |
| ` {{schema}} ` | 1 / 1 · f-string | Etichetă | `` GRANT SELECT, REFERENCES ON `◇`.`{{table}}` TO {{grantee}}; `` [provizionare_drepturi.py:68](../PYTHON/routes/inregistrare/provizionare_drepturi.py#L68) |
| ` {{SOURCE_DB}} ` | 3 / 3 · f-string, formatare %, variantă de apel | Etichetă | `` …ELECT Nume, Interogare FROM `◇`.`{{LEDGER}}` WHERE RulatLa … `` [journal_page.py:81](../PYTHON/routes/admin_cli/journal_page.py#L81)<br>`` … `{{db}}`.`{{LEDGER}}` LIKE `◇`.`{{LEDGER}}` `` [runner.py:253](../PYTHON/routes/one_time/runner.py#L253) |

## Aliasuri SQL

**` {{ALIAS_SQL}} `** · Etichetă. Uniformizează eticheta. Aliasul concret rămâne legat de sursa din FROM sau JOIN și de fiecare câmp care îl folosește.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{alias}} ` | 15 / 3 · .format(), f-string | Etichetă | ` ◇.IDRR = R.IDRR AND COALESCE({… ` [primite_ke.py:137](../PYTHON/routes/efactura/primite_ke.py#L137)<br>` …_ProduseP pp ON pp.SubunitId=◇.SubunitId AND pp.GestiuneId=… ` [documents.py:139](../PYTHON/routes/vercon/documents.py#L139) |
| ` {{a}} ` | 22 / 2 · .format() | Etichetă | ` …DISTINCT p.ID FROM {{lines}} ◇ JOIN {{header}} {{h}} ON {{h… ` [nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)<br>` SELECT ◇.IdProdus AS p, {{day}} AS d,… ` [stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45) |
| ` {{h}} ` | 11 / 2 · .format() | Etichetă | ` …ines}} {{a}} JOIN {{header}} ◇ ON {{h}}.SubunitId={{a}}.Sub… ` [nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)<br>` …nt AS q, '{{kind}}' AS kind, ◇.{{key}} AS document_id, {{a}… ` [stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45) |
| ` {{head}} ` | 5 / 1 · f-string | Etichetă | ` …}} {{alias}} JOIN {{header}} ◇ ON {{head}}.SubunitId={{alia… ` [report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14) |

## Liste de parametri și liste IN

**` {{LISTA_PARAMETRI}} `** · Regulă pe apel. Reutilizează generatorul de marcaje doar pentru liste cu bind demonstrat. Păstrează cardinalitatea, ordinea valorilor și regula listei goale. Verifică separat listele care inserează deja valori sau clauze.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{marks}} ` | 36 / 31 · .format(), expresie Python, f-string, formatare % | Regulă pe apel | ` ….IDS<>%s AND p.SubunitId IN (◇) AND ` [parent_identity.py:123](../PYTHON/routes/adechit/parent_identity.py#L123)<br>` …, '.join(COLUMNS)}}) VALUES (◇) ` [storage.py:143](../PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py#L143) |
| ` {{marcaje}} ` | 4 / 4 · f-string | Regulă pe apel | ` …D An = %s AND IdCont NOT IN (◇) ` [solduri_parteneri.py:198](../PYTHON/routes/avacont/configurari/plan_cont/solduri_parteneri.py#L198)<br>` …ente WHERE CodAngajament IN (◇) ` [angajamente.py:240](../PYTHON/routes/forexe/angajamente.py#L240) |
| ` {{locuri}} ` | 5 / 5 · f-string, variantă de apel | Pe caz. Verifică forma listei | ` …bela}} WHERE {{coloana}} IN (◇) ` [ord_edit.py:1639](../PYTHON/routes/forexe/ord_edit.py#L1639)<br>` …T Prelucrat = 1 WHERE ID IN (◇) ` [prelucrare_pasi.py:1740](../PYTHON/routes/forexe/prelucrare_pasi.py#L1740) |
| ` {{placeholders}} ` | 1 / 1 · f-string | Regulă pe apel | `` …` WHERE `{{key_column}}` IN (◇){{order}} `` [angajament_dump.py:175](../PYTHON/routes/forexe/angajament_dump.py#L175) |
| ` {{parametri}} ` | 1 / 1 · f-string | Pe caz. Verifică forma listei | ` …legatura}} WHERE r.IDREV IN (◇) ` [authors.py:41](../PYTHON/KbotMobil/authors.py#L41) |
| ` {{k_marks}} ` | 3 / 3 · f-string | Regulă pe apel | ` …ente WHERE CodAngajament IN (◇) ` [card_details.py:27](../PYTHON/KbotMobil/card_details.py#L27)<br>` … FX_ORD o WHERE o.IDORDP IN (◇){{ord_fields_signed_sql("o")… ` [ddf_flux_core.py:303](../PYTHON/routes/forexe/ddf_flux_core.py#L303) |
| ` {{_in_clause(len(coduri))}} ` | 1 / 1 · f-string | Regulă pe apel | ` …ente WHERE CodAngajament IN (◇) ` [sumar_angajamente.py:114](../PYTHON/routes/forexe/sumar_angajamente.py#L114) |
| ` {{_marcaje(articole)}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …n_SalariiLinie WHERE IDS IN (◇) ORDER BY IDS, Tip, Ordine, … ` [stat_incarcare.py:82](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L82) |
| ` {{_marcaje(ids)}} ` | 2 / 2 · expresie Python | Regulă pe apel | ` …rteneri WHERE IdPartener IN (◇) ` [stat_incarcare.py:181](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L181) |
| ` {{_marcaje(randuri)}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …er o WHERE o.{{coloana}} IN (◇) ORDER BY o.IdOper ` [stat_incarcare.py:172](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L172) |
| ` {{_marks(ids)}} ` | 1 / 1 · formatare % | Regulă pe apel | ` AND INTRARE_ID IN (◇) ` [archive.py:61](../PYTHON/routes/vercon/archive.py#L61) |
| ` {{_marks(len(ids_oper))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …peratii WHERE IdOperatie IN (◇) GROUP BY IdOperatie ` [NoteC_plati.py:166](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L166) |
| ` {{_marks(len(ids_primita))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …dClsf) WHERE e.IdPrimita IN (◇) ORDER BY e.IdPrimita, e.IdO… ` [NoteC_plati.py:115](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L115) |
| ` {{_marks(len(ids))}} ` | 8 / 8 · expresie Python, formatare % | Regulă pe apel | ` …IdBanca = %s AND IdBursa IN (◇) FOR UPDATE ` [NoteC_burse_elimina.py:28](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L28)<br>` …IdBanca = %s AND IdBursa IN (◇) ORDER BY NrCrt, IdBursa FOR… ` [NoteC_burse.py:79](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse.py#L79) |
| ` {{_marks(len(ordine))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …M Burse_Opuri WHERE IdOP IN (◇) ` [NoteC_burse_elimina.py:98](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L98) |
| ` {{_marks(len(parte))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …IT 1)) WHERE l.IdPrimita IN (◇) AND COALESCE(R.Sters, 0) = … ` [NoteC_plati.py:217](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L217) |
| ` {{_marks(len(scoase_aici))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …ND Tip = 'E' AND IdBursa IN (◇) ` [NoteC_burse_elimina.py:168](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L168) |
| ` {{_marks(len(scoase))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …ND Tip = 'P' AND IdBursa IN (◇) ` [NoteC_burse_elimina.py:129](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L129) |
| ` {{_marks(part)}} ` | 1 / 1 · formatare % | Regulă pe apel | ` …full}} WHERE {{_q(col)}} IN (◇) GROUP BY {{_q(col)}} ` [unitati_proiect.py:175](../PYTHON/routes/admin_cli/unitati_proiect.py#L175) |
| ` {{', '.join(['%s'] * len(_ROW_KEYS))}} ` | 1 / 1 · f-string | Regulă pe apel | ` …in(_ROW_KEYS)}}) VALUES (%s, ◇) ` [stat.py:108](../PYTHON/routes/avacont/introducere_date/burse_stat/stat.py#L108) |
| ` {{', '.join(['%s'] * len(names))}} ` | 2 / 2 · f-string, formatare % | Regulă pe apel | ` …{', '.join(names)}}) VALUES (◇) ` [facturi_store.py:118](../PYTHON/routes/efactura/facturi_store.py#L118)<br>` …c for c in names)}}) VALUES (◇) ` [repository.py:62](../PYTHON/routes/vercon/repository.py#L62) |
| ` {{','.join(['%s'] * len(batch))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …citiuId=%s AND IdIntrare IN (◇) ` [report_receipt_dates.py:47](../PYTHON/routes/vercon/report_receipt_dates.py#L47) |
| ` {{','.join(['%s'] * len(hashes))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …','duplicat') AND SHA256 IN (◇) ` [extras_intake.py:249](../PYTHON/routes/adechit/extras_intake.py#L249) |
| ` {{','.join(['%s'] * len(idrevs))}} ` | 2 / 2 · expresie Python | Regulă pe apel | ` … WHERE IDDF=%s AND IDREV IN (◇) ` [ddf_headers.py:484](../PYTHON/routes/admin_cli/ddf_headers.py#L484) |
| ` {{','.join(['%s'] * len(ids))}} ` | 2 / 2 · expresie Python, formatare % | Regulă pe apel | ` …f.LOCALA=0 AND nf.NIR_ID IN (◇) ` [receipt_invoice_view.py:68](../PYTHON/routes/vercon/receipt_invoice_view.py#L68)<br>` AND n.IdIntrare IN (◇) ` [receipt_tree.py:43](../PYTHON/routes/vercon/receipt_tree.py#L43) |
| ` {{','.join(['%s'] * len(keys))}} ` | 1 / 1 · expresie Python | Regulă pe apel | `` …`' for k in keys)}}) VALUES (◇) `` [repository.py:144](../PYTHON/routes/adechit/repository.py#L144) |
| ` {{','.join(['%s'] * len(owned))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …I WHERE FACTURA_LINIE_ID IN (◇) AND NIR_FACTURA_ID<>%s LIMI… ` [invoices.py:275](../PYTHON/routes/vercon/invoices.py#L275) |
| ` {{','.join(['%s'] * len(part))}} ` | 2 / 2 · expresie Python | Regulă pe apel | ` …full}} WHERE {{_q(col)}} IN (◇) GROUP BY {{_q(col)}} ` [clasificatii_dubluri.py:72](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L72) |
| ` {{','.join(['%s'] * len(plan['idrhs']))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …=%s AND IDRR=%s AND IDRH IN (◇) ` [receptii_lanturi.py:369](../PYTHON/routes/admin_cli/receptii_lanturi.py#L369) |
| ` {{','.join(['%s'] * len(prefixes))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …UN.CPV WHERE LEFT(CPV,8) IN (◇) ` [efactura_product_cpv.py:29](../PYTHON/routes/vercon/efactura_product_cpv.py#L29) |
| ` {{','.join(['%s'] * len(sending_ids))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …CIERI WHERE ID_TRIMITERE IN (◇) ` [efactura_receipts.py:34](../PYTHON/routes/vercon/efactura_receipts.py#L34) |
| ` {{','.join(['%s'] * len(skip))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` AND n.IdIntrare NOT IN (◇) ` [invoice_twins.py:39](../PYTHON/routes/vercon/invoice_twins.py#L39) |
| ` {{','.join(['%s'] * len(spellings))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …ercitiuId=%s AND NumarBC IN (◇) AND COALESCE(Retur,0)=%s AN… ` [documents.py:296](../PYTHON/routes/vercon/documents.py#L296) |
| ` {{','.join(['%s'] * len(variants))}} ` | 2 / 2 · expresie Python | Regulă pe apel | ` … o.Cant>0 AND o.IdProdus IN (◇) ` [receipt_mf_edit.py:15](../PYTHON/routes/vercon/receipt_mf_edit.py#L15) |
| ` {{','.join(['%s'] * len(wanted))}} ` | 3 / 3 · expresie Python | Regulă pe apel | ` …SCHEMA=%s AND TABLE_NAME IN (◇)) OR (TABLE_SCHEMA=%s AND TA… ` [ddf_headers.py:449](../PYTHON/routes/admin_cli/ddf_headers.py#L449)<br>` …UN.CPV WHERE LEFT(CPV,8) IN (◇) ` [efactura_queue.py:180](../PYTHON/routes/vercon/efactura_queue.py#L180) |
| ` {{'%s'}} ` | 2 / 1 · formatare % | Regulă pe apel | ` …ATABASE() AND TABLE_NAME IN (◇,{{'%s'}}) ` [vercon_oi_golire.py:129](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L129) |
| ` {{", ".join(["%s"] * len(_COLOANE))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …oin(_COLOANE)}}) VALUES (%s, ◇) ` [sumar_angajamente_versiuni.py:250](../PYTHON/routes/forexe/sumar_angajamente_versiuni.py#L250) |
| ` {{", ".join(["%s"] * len(chunk))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …ptii l WHERE l.IdPrimita IN (◇) GROUP BY l.IdPrimita, IDRR)… ` [primite.py:203](../PYTHON/routes/efactura/primite.py#L203) |
| ` {{", ".join(["%s"] * len(clean))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …ente WHERE CodAngajament IN (◇) ` [primite_ke_propuneri.py:113](../PYTHON/routes/efactura/primite_ke_propuneri.py#L113) |
| ` {{", ".join(["%s"] * len(codes))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …ente WHERE CodAngajament IN (◇) ` [primite_ke.py:296](../PYTHON/routes/efactura/primite_ke.py#L296) |
| ` {{", ".join(["%s"] * len(cods))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …ente WHERE CodAngajament IN (◇) ` [primite_ke_propuneri.py:121](../PYTHON/routes/efactura/primite_ke_propuneri.py#L121) |
| ` {{", ".join(["%s"] * len(coloane))}} ` | 1 / 1 · formatare % | Regulă pe apel | ` …, ".join(coloane)}}) VALUES (◇) ` [finantare_buget_trim.py:356](../PYTHON/routes/forexe/finantare_buget_trim.py#L356) |
| ` {{", ".join(["%s"] * len(conturi_istorice))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` OR IdCont IN (◇) ` [note_manuale.py:57](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L57) |
| ` {{", ".join(["%s"] * len(cpv))}} ` | 2 / 1 · formatare % | Regulă pe apel | ` … Expl FROM CPV WHERE CPV IN (◇) OR LEFT(CPV, 8) IN ({{", ".… ` [primite.py:275](../PYTHON/routes/efactura/primite.py#L275) |
| ` {{", ".join(["%s"] * len(id_cai))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …RE DbName = %s AND IdCai IN (◇) ` [provizionare.py:641](../PYTHON/routes/inregistrare/provizionare.py#L641) |
| ` {{", ".join(["%s"] * len(idexf))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` … = e.IDFXH WHERE h.IDEXF IN (◇) AND e.NrDoc REGEXP '^DB[0-9… ` [extrase.py:653](../PYTHON/routes/forexe/extrase.py#L653) |
| ` {{", ".join(["%s"] * len(ids_oper))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` … d.IdNota WHERE o.IdOper IN (◇) AND o.Tip = 'E' AND n.IdSub… ` [NoteC_facturi_plati.py:49](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_facturi_plati.py#L49) |
| ` {{", ".join(["%s"] * len(ids_plata))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …OM TZ_OPuri WHERE IdOper IN (◇) GROUP BY IdOper ` [burse.py:181](../PYTHON/routes/avacont/introducere_date/burse/burse.py#L181) |
| ` {{", ".join(["%s"] * len(ids))}} ` | 7 / 7 · expresie Python, variantă de apel | Regulă pe apel | ` …TZ_PlanCont WHERE IdCont IN (◇) AND NOT ((ClsfF IS NULL OR … ` [NoteC_reguli.py:155](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_reguli.py#L155)<br>` …p.Activ = 1 AND p.IdCont IN (◇) ` [documente.py:194](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L194) |
| ` {{", ".join(["%s"] * len(names))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …HEMA = %s AND TABLE_NAME IN (◇) ` [setari.py:58](../PYTHON/routes/setari.py#L58) |
| ` {{", ".join(["%s"] * len(parteneri_istorici))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` OR IdPartener IN (◇) ` [note_manuale.py:62](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L62) |
| ` {{", ".join(["%s"] * len(pleaca))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …sal WHERE IdSalariiLinie IN (◇) GROUP BY IdSalariiLinie ` [stat_salvare.py:110](../PYTHON/routes/avacont/introducere_date/salarii/stat_salvare.py#L110) |
| ` {{", ".join(["%s"] * len(um))}} ` | 1 / 1 · formatare % | Regulă pe apel | ` …tie FROM EF_UM WHERE Cod IN (◇) ` [primite.py:283](../PYTHON/routes/efactura/primite.py#L283) |
| ` {{",".join(["%s"] * len(wanted))}} ` | 1 / 1 · expresie Python | Regulă pe apel | ` …SCHEMA=%s AND TABLE_NAME IN (◇)) OR (TABLE_SCHEMA=%s AND TA… ` [angajament_stergere.py:169](../PYTHON/routes/admin_cli/angajament_stergere.py#L169) |
| ` {{", ".join(["%s"] * len(vizibile))}} ` | 1 / 1 · variantă de apel | Regulă pe apel | ` …r.IDREV WHERE r.DeSemnat IN (◇) ORDER BY r.DataRev, d.CodAn… ` [ddf_flux.py:60](../PYTHON/routes/forexe/ddf_flux.py#L60) |
| ` {{"I.IdClsf IN (" + ", ".join(["%s"] * len(ids)) + ")"}} ` | 1 / 1 · variantă de apel | Regulă pe apel | ` …OALESCE(A.Ascuns, 0) = 0 AND ◇ ORDER BY I.CodAngajament, I.… ` [clasificatii_edit.py:489](../PYTHON/routes/forexe/clasificatii_edit.py#L489) |
| ` {{attendance}} ` | 1 / 1 · f-string | Pe caz. Verifică forma listei | ` …ubunitId={{sub}} AND IDZ IN (◇) ` [repository.py:101](../PYTHON/routes/adechit/repository.py#L101) |
| ` {{listed}} ` | 2 / 2 · .format() | Pe caz. Verifică forma listei | ` …ND Anulat=0 AND IdProdus IN (◇) ` [depreciation_source.py:41](../PYTHON/routes/vercon/depreciation_source.py#L41) |
| ` {{people}} ` | 1 / 1 · f-string | Pe caz. Verifică forma listei | ` …ubunitId={{sub}} AND IDP IN (◇) ` [repository.py:100](../PYTHON/routes/adechit/repository.py#L100) |
| ` {{s2}} ` | 2 / 2 · f-string | Pe caz. Verifică forma listei | ` …V_ATT_IMG WHERE IdRevAtt IN (◇) ` [rezervari_legaturi.py:204](../PYTHON/routes/forexe/rezervari_legaturi.py#L204) |
| ` {{sabloane_lg}} ` | 1 / 1 · f-string | Pe caz. Verifică forma listei | ` …AreDDF = TRUE WHERE IDRZ IN (◇) ` [ddf_edit.py:2283](../PYTHON/routes/forexe/ddf_edit.py#L2283) |
| ` {{sabloane_rz}} ` | 1 / 1 · f-string | Pe caz. Verifică forma listei | ` … FX_Rezervari WHERE IDRZ IN (◇) ` [ddf_edit.py:2271](../PYTHON/routes/forexe/ddf_edit.py#L2271) |
| ` {{sabloane}} ` | 5 / 5 · f-string | Pe caz. Verifică forma listei | ` …lasificatii WHERE IDClsf IN (◇) ` [ddf_edit.py:1823](../PYTHON/routes/forexe/ddf_edit.py#L1823)<br>` …neri WHERE IdDdfPartener IN (◇) ` [ddf_parteneri.py:218](../PYTHON/routes/forexe/ddf_parteneri.py#L218) |
| ` {{semne}} ` | 2 / 2 · expresie Python, f-string | Pe caz. Verifică forma listei | ` …ificatii WHERE IdUnitate IN (◇) AND SS = %s AND Titlu <> %s… ` [reguli.py:129](../PYTHON/routes/avacont/introducere_date/dispozitii/reguli.py#L129)<br>` …ET Omis = %s WHERE IDFXP IN (◇) AND (CodAngajament IS NULL … ` [operatiuni.py:344](../PYTHON/routes/forexe/operatiuni.py#L344) |

## Clauze WHERE și filtre compuse

**` {{FILTRU_SQL}} `** · Pe caz. Păstrează condiția, operatorii, parantezele și dacă fragmentul include WHERE sau AND. Notează separat când se adaugă parametri.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{where}} ` | 29 / 29 · expresie Python, f-string, formatare %, variantă de apel | Pe caz | `` SELECT * FROM `AD_{{table}}`◇ ORDER BY `{{SCHEMA[table]["k… `` [repository.py:80](../PYTHON/routes/adechit/repository.py#L80)<br>` …REPORTATE WHERE SUBUNIT_ID=%s◇ ORDER BY AN_START ` [repository.py:186](../PYTHON/routes/adechit/repository.py#L186) |
| ` {{wsql}} ` | 2 / 2 · formatare % | Pe caz | ` … '.join(assignments)}} WHERE ◇ ` [repository.py:76](../PYTHON/routes/vercon/repository.py#L76) |
| ` {{filtru}} ` | 5 / 5 · f-string, variantă de apel | Pe caz | ` …mitere FROM FX_DDF_REV WHERE ◇ FOR UPDATE ` [ddf_edit.py:1933](../PYTHON/routes/forexe/ddf_edit.py#L1933)<br>` …rezor AND K.NrDoc = O.NrDoc) ◇ ORDER BY O.DataPlata, O.IDFX… ` [operatiuni.py:291](../PYTHON/routes/forexe/operatiuni.py#L291) |
| ` {{conditie}} ` | 4 / 4 · expresie Python | Pe caz | ` … b.IdBanca = c.IdBanca WHERE ◇ ORDER BY l.Luna, b.Banca, c.… ` [burse.py:244](../PYTHON/routes/avacont/introducere_date/burse/burse.py#L244)<br>` …Subunitate = %s AND n.An = %s◇ ` [lista.py:126](../PYTHON/routes/avacont/modificare_date/operatii/lista.py#L126) |
| ` {{condition}} ` | 3 / 3 · expresie Python, f-string | Pe caz | ` …_CHILDREN FROM NODES c WHERE ◇ ORDER BY c.CPV ` [cpv_catalog.py:37](../PYTHON/routes/vercon/cpv_catalog.py#L37)<br>` …MNS}} FROM {{TABLE}} C WHERE ◇ ORDER BY C.IdCont ` [partner_accounts.py:260](../PYTHON/utils/partner_accounts.py#L260) |
| ` {{clause}} ` | 2 / 2 · expresie Python, f-string | Pe caz | ` …XF WHERE a.SUBUNIT_ID=%s AND ◇ ORDER BY f.DataExtras, e.IDF… ` [bank_associations.py:310](../PYTHON/routes/adechit/bank_associations.py#L310)<br>` … WHERE SubunitId={{sub}} AND ◇ ` [repository.py:112](../PYTHON/routes/adechit/repository.py#L112) |
| ` {{predicate}} ` | 1 / 1 · .format() | Pe caz | ` …uId=%(e)s AND n.Anulat=0 AND ◇ AND i.IdProdus IN ({{listed}… ` [depreciation_source.py:49](../PYTHON/routes/vercon/depreciation_source.py#L49) |
| ` {{_loose_where(clsf)}} ` | 2 / 2 · formatare % | Pe caz | ` …S n FROM {{_q(table)}} WHERE ◇ ` [unitati_proiect.py:227](../PYTHON/routes/admin_cli/unitati_proiect.py#L227) |
| ` {{' AND '.join(clauses)}} ` | 2 / 2 · expresie Python | Pe caz | ` …) s ON s.IDFXE=e.IDFXE WHERE ◇ ORDER BY e.IDFXE DESC LIMIT … ` [bank_associations.py:81](../PYTHON/routes/adechit/bank_associations.py#L81)<br>` …odFiscal=f.CodPartener WHERE ◇ ORDER BY f.DATA DESC,f.ID DE… ` [invoices.py:111](../PYTHON/routes/vercon/invoices.py#L111) |
| ` {{' AND '.join(filters)}} ` | 1 / 1 · expresie Python | Pe caz | ` WHERE ◇ ` [vercon_efactura.py:73](../PYTHON/utils/vercon_efactura.py#L73) |
| ` {{' AND '.join(predicates)}} ` | 1 / 1 · expresie Python | Pe caz | ` …nt}}) report_selection WHERE ◇ ` [report_query.py:115](../PYTHON/routes/vercon/report_query.py#L115) |
| ` {{' OR '.join(where)}} ` | 1 / 1 · expresie Python | Pe caz | ` …*) AS n FROM {{table}} WHERE ◇ ` [ddf_headers.py:187](../PYTHON/routes/admin_cli/ddf_headers.py#L187) |
| `` {{''.join(f' AND `{key}`=%s' for key in filters)}} `` | 1 / 1 · expresie Python | Pe caz | `` WHERE `SubunitId`=%s◇ `` [repository.py:79](../PYTHON/routes/adechit/repository.py#L79) |
| ` {{'AND ' + ' AND '.join(filters) + ' ' if filters else ''}} ` | 1 / 1 · condiție Python | Pe caz | ` …re IN ('TRIMISA','PRELUATA') ◇ORDER BY t.DataTrimis DESC, p… ` [efactura_queue.py:105](../PYTHON/routes/vercon/efactura_queue.py#L105) |
| ` {{'WHERE ' + ' AND '.join(filters) if filters else ''}} ` | 1 / 1 · condiție Python | Pe caz | ` …IR_ID AND st.ID=a.INTRARE_ID ◇ ` [vercon_efactura.py:55](../PYTHON/utils/vercon_efactura.py#L55) |
| ` {{" AND " + condition if condition else ""}} ` | 1 / 1 · condiție Python | Pe caz | ` …; IF IFNULL(@jrn_skip, 0) = 0◇ THEN {{"".join(" %s;\n" % s … ` [journal_triggers.py:202](../PYTHON/routes/admin_cli/journal_triggers.py#L202) |
| ` {{" AND ".join("%s = %%s" % _q(c) for c in pk)}} ` | 1 / 1 · expresie Python | Pe caz | ` WHERE ◇ ` [admin_dbview.py:522](../PYTHON/routes/admin_cli/admin_dbview.py#L522) |
| ` {{" AND ".join(main_where_parts)}} ` | 1 / 1 · expresie Python | Pe caz | ` …ent = FI.CodAngajament WHERE ◇ GROUP BY FA.CodAngajament, F… ` [angajamente.py:145](../PYTHON/routes/forexe/angajamente.py#L145) |
| ` {{" AND ".join(parts)}} ` | 1 / 1 · expresie Python | Pe caz | ` WHERE ◇ ` [admin_dbview.py:260](../PYTHON/routes/admin_cli/admin_dbview.py#L260) |
| ` {{" AND ".join(where)}} ` | 2 / 2 · expresie Python, formatare % | Pe caz | `` …{COMMON_DB}}`.`Jurnal` WHERE ◇ ORDER BY Id DESC LIMIT {{lim… `` [admin_cli.py:898](../PYTHON/routes/admin_cli/admin_cli.py#L898)<br>` …dSol = p.IdSol{{link}} WHERE ◇ ORDER BY p.DataFact DESC, p.… ` [primite.py:163](../PYTHON/routes/efactura/primite.py#L163) |
| ` {{" AND I.CodAI = %s" if one_ai else ""}} ` | 1 / 1 · condiție Python | Pe caz | ` …IS NOT NULL AND I.IdClsf <> 0◇ ` [clsf_pair.py:114](../PYTHON/utils/clsf_pair.py#L114) |
| ` {{"TRIM(CNP)=%s" if by_cnp else "IDP=%s"}} ` | 1 / 1 · condiție Python | Pe caz | ` …Nume FROM AD_Platitori WHERE ◇ ` [adechit_muta_plata.py:215](../PYTHON/routes/admin_cli/adechit_muta_plata.py#L215) |
| ` {{cond[0]}} ` | 1 / 1 · expresie Python | Pe caz | ` …ETE FROM {{_q(table)}} WHERE ◇ ` [angajament_stergere.py:223](../PYTHON/routes/admin_cli/angajament_stergere.py#L223) |
| ` {{conditie_cont}} ` | 1 / 1 · expresie Python | Pe caz | ` …rsaSector = %s AND Activ = 1)◇ ` [note_manuale.py:58](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L58) |
| ` {{conditie_partener}} ` | 1 / 1 · expresie Python | Pe caz | ` …{NoteC.SQL_UNITATI_SURSEI}}))◇ ` [note_manuale.py:63](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L63) |
| ` {{extra}} ` | 5 / 5 · .format(), expresie Python, formatare % | Pe caz | ` …=%(s)s AND m.GestiuneId=%(g)s◇ ORDER BY m.IdProdus,m.RowId ` [depreciation_source.py:14](../PYTHON/routes/vercon/depreciation_source.py#L14)<br>` …mireP, pr.UM, x.Cant, x.PUTVA◇ FROM {{table}} x {{_name_joi… ` [documents.py:222](../PYTHON/routes/vercon/documents.py#L222) |
| ` {{filtru_idrh}} ` | 1 / 1 · expresie Python | Pe caz | ` … IS NOT NULL AND I.IMG <> '' ◇ ORDER BY I.IDRDC DESC LIMIT … ` [ord_edit.py:862](../PYTHON/routes/forexe/ord_edit.py#L862) |
| ` {{orphan_where_extra}} ` | 1 / 1 · expresie Python | Pe caz | ` … IS NOT NULL) AND FA.DC = %s ◇) AS T ORDER BY O, Descriere ` [angajamente.py:145](../PYTHON/routes/forexe/angajamente.py#L145) |
| ` {{where_cod.format('FX_Receptii_R')}} ` | 1 / 1 · transformare Python | Pe caz | ` …i_R WHERE COALESCE(Sters,0)=0◇ ORDER BY CodAngajament,DataR… ` [receptii_lanturi.py:104](../PYTHON/routes/admin_cli/receptii_lanturi.py#L104) |
| ` {{where_cod.format('FX_Receptii_RHR')}} ` | 1 / 1 · transformare Python | Pe caz | ` …ii_RHR WHERE IDRR IS NOT NULL◇ ORDER BY IDRHR ` [receptii_lanturi.py:107](../PYTHON/routes/admin_cli/receptii_lanturi.py#L107) |
| ` {{where_cod.format('H')}} ` | 2 / 2 · transformare Python | Pe caz | ` …tii L WHERE L.IDRH = H.IDRH))◇ ORDER BY H.DataH,H.IDRH ` [receptii_lanturi.py:115](../PYTHON/routes/admin_cli/receptii_lanturi.py#L115) |
| ` {{_ANTETE_FILTRU_COD if cod is not None else ""}} ` | 1 / 1 · variantă de apel | Pe caz | ` …ase_F F ON F.IDEXF = H.IDEXF ◇ORDER BY F.DataExtras, Clsf, … ` [extrase_lista.py:173](../PYTHON/routes/forexe/extrase_lista.py#L173) |
| ` {{_OPERATIUNI_FILTRU_COD if cod is not None else ""}} ` | 1 / 1 · variantă de apel | Pe caz | ` …m, E.CodAI FROM FX_Extrase E ◇ORDER BY E.DataBanca, E.IDFXE ` [extrase_lista.py:177](../PYTHON/routes/forexe/extrase_lista.py#L177) |
| ` {{filtru_antet}} ` | 1 / 1 · variantă de apel | Pe caz | ` …nt, IDDF, Program FROM FX_DDF◇ ` [ddf_program.py:132](../PYTHON/routes/forexe/ddf_program.py#L132) |
| ` {{filtru_c.replace("R.", "P.")}} ` | 1 / 1 · variantă de apel | Pe caz | ` … AND P.Data_plata IS NOT NULL◇ GROUP BY P.CodAngajament, P.… ` [receptii_cumulat.py:148](../PYTHON/routes/forexe/receptii_cumulat.py#L148) |
| ` {{filtru_r}} ` | 2 / 2 · variantă de apel | Pe caz | ` … AND R_Definitiva IS NOT NULL◇ ` [receptii_cumulat.py:130](../PYTHON/routes/forexe/receptii_cumulat.py#L130)<br>` … IS NOT NULL AND R.AreDDF = 1◇ ORDER BY R.IDREV, R.DataReze… ` [rezervari_legaturi.py:100](../PYTHON/routes/forexe/rezervari_legaturi.py#L100) |
| ` {{filtru_sa}} ` | 1 / 1 · variantă de apel | Pe caz | ` …r) AS Suma FROM FX_DDF_REV_SA◇ GROUP BY IDREV, IdClsf ` [rezervari_legaturi.py:105](../PYTHON/routes/forexe/rezervari_legaturi.py#L105) |
| ` {{_cond_h("H4")}} ` | 1 / 1 · expresie Python | Pe caz | ` … FROM FX_Receptii_H H4 WHERE ◇ ORDER BY H4.DataH DESC, H4.N… ` [primite_ke.py:146](../PYTHON/routes/efactura/primite_ke.py#L146) |
| ` {{c_ddf[0]}} ` | 2 / 2 · expresie Python | Pe caz | ` …EV WHERE CodAngajament=%s OR ◇ ` [angajament_stergere.py:72](../PYTHON/routes/admin_cli/angajament_stergere.py#L72)<br>` …ROM EF_PrimiteAsocieri WHERE ◇ ` [angajament_stergere.py:214](../PYTHON/routes/admin_cli/angajament_stergere.py#L214) |
| ` {{c_drop[0]}} ` | 1 / 1 · expresie Python | Pe caz | ` … v FROM FX_NoteCAB_PDF WHERE ◇ ` [angajament_stergere.py:158](../PYTHON/routes/admin_cli/angajament_stergere.py#L158) |
| ` {{c_nc[0]}} ` | 1 / 1 · expresie Python | Pe caz | ` … WHERE CodAngajament<>%s AND ◇ ` [angajament_stergere.py:155](../PYTHON/routes/admin_cli/angajament_stergere.py#L155) |
| ` {{c_rr[0]}} ` | 1 / 1 · expresie Python | Pe caz | ` …_H WHERE CodAngajament=%s OR ◇ ` [angajament_stergere.py:77](../PYTHON/routes/admin_cli/angajament_stergere.py#L77) |
| ` {{c[0]}} ` | 7 / 7 · expresie Python | Pe caz | ` … AS v FROM FX_Receptii WHERE ◇ ` [angajament_stergere.py:79](../PYTHON/routes/admin_cli/angajament_stergere.py#L79) |
| ` {{here[0][2]}} ` | 1 / 1 · expresie Python | Pe caz | ` WHERE ◇ ` [journal_triggers.py:183](../PYTHON/routes/admin_cli/journal_triggers.py#L183) |
| ` {{bots}} ` | 1 / 1 · formatare % | Pe caz | `` …zite_Site` WHERE Prima >= %s ◇ ORDER BY Prima DESC LIMIT 20… `` [admin_cli.py:914](../PYTHON/routes/admin_cli/admin_cli.py#L914) |

## Contextul de unitate, subunitate și exercițiu

**` {{CONTEXT_UNITATE}} `** · Pe caz. Păstrează tipul contextului și forma SQL. O valoare de subunitate, un identificator și un filtru complet cer rezolvări diferite.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{sub}} ` | 4 / 4 · f-string | Pe caz | ` … AD_Prezenta WHERE SubunitId=◇ AND IDL=%s AND IDG=%s ` [repository.py:99](../PYTHON/routes/adechit/repository.py#L99) |
| ` {{unit}} ` | 3 / 2 · f-string | Pe caz | ` …AS cheie, {{acc}} AS id_acc, ◇ AS id_unitate, (SELECT COUNT… ` [clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157)<br>` … = {{acc}} AND C.IdUnitate = ◇) WHERE {{acc}} IS NOT NULL A… ` [clsf_pair.py:171](../PYTHON/utils/clsf_pair.py#L171) |
| ` {{exercise}} ` | 2 / 2 · expresie Python | Pe caz | ` …ND GestiuneId=%s AND Anulat=0◇ ` [consumption_period.py:19](../PYTHON/routes/vercon/consumption_period.py#L19) |
| ` {{_IN_UNIT}} ` | 1 / 1 · f-string | Pe caz | ` …E}} WHERE CodFiscal = %s AND ◇ ` [furnizori.py:92](../PYTHON/utils/furnizori.py#L92) |
| ` {{_SC}} ` | 1 / 1 · formatare % | Pe caz | `` …OM `{{spec['table']}}` WHERE ◇ AND `{{spec['key']}}`=%s `` [archive.py:75](../PYTHON/routes/vercon/archive.py#L75) |
| ` {{SC}} ` | 1 / 1 · expresie Python | Pe caz | ` … AS d FROM VC_Iesiri_H WHERE ◇ UNION SELECT Data FROM VC_NI… ` [vercon_oi_golire.py:256](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L256) |
| ` {{SCOPE}} ` | 1 / 1 · f-string | Pe caz | ` …ELECT 1 FROM {{table}} WHERE ◇ AND {{column}}=%s LIMIT 1 ` [vercon_bc_delete.py:100](../PYTHON/routes/admin_cli/vercon_bc_delete.py#L100) |
| ` {{"" if comuna else " AND IdSubunitate = %s"}} ` | 1 / 1 · condiție Python | Pe caz | ` …HERE NrOP = %s AND IdOP <> %s◇ LIMIT 1 ` [NoteC_opuri.py:41](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py#L41) |
| ` {{"" if comuna else " WHERE IdSubunitate = %s"}} ` | 2 / 2 · condiție Python | Pe caz | ` …P), 0) + 1 AS N FROM TZ_OPuri◇ ` [NoteC_plati.py:80](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L80) |
| ` {{NoteC.SQL_UNITATI_SURSEI}} ` | 6 / 6 · expresie Python | Pe caz | ` …ns, 0) = 0 AND IdUnitate IN (◇) ORDER BY DenumirePartener, … ` [facturi_plati.py:93](../PYTHON/routes/avacont/introducere_date/operatii/facturi_plati.py#L93)<br>` …ns, 0) = 0 AND IdUnitate IN (◇)){{conditie_partener}} ` [note_manuale.py:63](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L63) |
| ` {{units_source(cursor)}} ` | 2 / 2 · expresie Python | Pe caz | ` SELECT IdUnitate FROM ◇ U WHERE Ascuns=0 ORDER BY (S… ` [bu_catalog.py:45](../PYTHON/routes/vercon/bu_catalog.py#L45) |
| ` {{' AND IdMasina=%s' if scoped is not None else ''}} ` | 1 / 1 · condiție Python | Pe caz | ` …LESCE(Retur,0)=0 AND Anulat=0◇ ` [consumption_number.py:9](../PYTHON/routes/vercon/consumption_number.py#L9) |
| ` {{oi_custody.document_where(family)}} ` | 1 / 1 · expresie Python | Pe caz | ` …tId=%s AND GestiuneId=%s AND ◇ ` [oi.py:234](../PYTHON/routes/vercon/oi.py#L234) |

## Filtrarea unităților marcate ca proiect

**` {{FILTRU_UNITATE_PROIECT}} `** · Regulă comună. Reutilizează not_project cu coloana calificată a fiecărui apel. Ambele forme produc același tip de NOT EXISTS și nu introduc parametri de bind.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{not_project("C.IdUnitate")}} ` | 4 / 3 · expresie Python | Regulă comună | ` ….ClsfSal = I.IndicatorFX AND ◇) WHERE (I.IdClsf IS NULL OR … ` [clasificatii_edit.py:757](../PYTHON/routes/forexe/clasificatii_edit.py#L757)<br>` …RE I.CodAngajament = %s) AND ◇ ORDER BY C.Clsf ` [ddf_edit.py:1179](../PYTHON/routes/forexe/ddf_edit.py#L1179) |
| ` {{not_project("Clasificatii.IdUnitate")}} ` | 10 / 10 · expresie Python | Regulă comună | ` …mire FROM Clasificatii WHERE ◇ ORDER BY SS, Clsf ` [sablon_operatii.py:108](../PYTHON/routes/avacont/configurari/sablon_operatii/sablon_operatii.py#L108)<br>` …WHERE IdSubunitate = %s) AND ◇ ORDER BY IDClsf LIMIT 1 ` [sablon_operatii.py:338](../PYTHON/routes/avacont/configurari/sablon_operatii/sablon_operatii.py#L338) |

## Filtrarea recepțiilor șterse

**` {{FILTRU_RECEPTII_ACTIVE}} `** · Regulă comună. Reutilizează fara_receptii_sterse cu aliasul și limita temporală din apel. Forma cu %s păstrează parametrul de dată, în poziția lui.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{fara_receptii_sterse("H", "%s")}} ` | 1 / 1 · expresie Python | Regulă comună cu bind pentru dată | ` …0 AND DATE(R.Data) <= %s AND ◇ GROUP BY R.CodIndicator ` [ord_edit.py:300](../PYTHON/routes/forexe/ord_edit.py#L300) |
| ` {{fara_receptii_sterse("H")}} ` | 3 / 3 · expresie Python | Regulă comună | ` …COALESCE(H.Sters, 0) = 0 AND ◇ AND R.CodIndicator IS NOT NU… ` [receptii_cumulat.py:62](../PYTHON/routes/forexe/receptii_cumulat.py#L62)<br>` …ks}}) AND (H.IDRH IS NULL OR ◇) GROUP BY FR.CodAngajament, … ` [sumar_angajamente.py:63](../PYTHON/routes/forexe/sumar_angajamente.py#L63) |
| ` {{fara_receptii_sterse("lh")}} ` | 2 / 2 · expresie Python | Regulă comună | ` …(lh.EsteStergere, 0) = 0 AND ◇ AND EXISTS (SELECT 1 FROM FX… ` [tree.py:53](../PYTHON/routes/forexe/tree.py#L53) |

## Coduri fiscale, conturi și furnizori

**` {{EXPRESIE_CONT_FISCAL}} `** · Pe caz. Păstrează separat codul fiscal normalizat, coloana de cont și relația către furnizor. Verifică helperul concret înainte de a propune o regulă comună.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{_fiscal_sql("p.CodFiscal")}} ` | 2 / 2 · expresie Python | Pe caz | ` …TOR ', ') AS ss FROM (SELECT ◇ AS cui, p.DenumirePartener A… ` [facturi_plati_cui.py:100](../PYTHON/routes/admin_cli/facturi_plati_cui.py#L100)<br>` …dUnitate = p.IdUnitate WHERE ◇ = %s AND COALESCE(TRIM(p.Tip… ` [facturi_plati_cui.py:124](../PYTHON/routes/admin_cli/facturi_plati_cui.py#L124) |
| ` {{associations.fiscal_sql("p.CodFiscal")}} ` | 1 / 1 · expresie Python | Pe caz | ` …scuns FROM Parteneri p WHERE ◇ = %s ORDER BY (COALESCE(p.As… ` [primite_parteneri.py:24](../PYTHON/routes/efactura/primite_parteneri.py#L24) |
| ` {{fiscal_sql('f.CuiNormalizat')}} ` | 1 / 1 · expresie Python | Pe caz | ` …LLIF({{supplier}},'')=NULLIF(◇,'') AND t.Stare IN ('TRIMISA… ` [vercon_efactura.py:55](../PYTHON/utils/vercon_efactura.py#L55) |
| ` {{fiscal}} ` | 2 / 1 · expresie Python | Pe caz | ` SELECT ◇ AS CodFiscal,p.DenumireParte… ` [vercon_suppliers.py:50](../PYTHON/utils/vercon_suppliers.py#L50) |
| ` {{partner_links.fiscal_sql('CodFiscal')}} ` | 1 / 1 · f-string | Pe caz | ` …OALESCE(Tip, '')) <> '2' AND ◇ = %s ` [parteneri_edit.py:411](../PYTHON/routes/forexe/parteneri_edit.py#L411) |
| ` {{partner_links.fiscal_sql('P.CodFiscal')}} ` | 1 / 1 · f-string | Pe caz | ` …iscal_sql('Q.CodFiscal')}} = ◇) AS Altele FROM Parteneri P … ` [parteneri_edit.py:147](../PYTHON/routes/forexe/parteneri_edit.py#L147) |
| ` {{partner_links.fiscal_sql('Q.CodFiscal')}} ` | 1 / 1 · f-string | Pe caz | ` …E(Q.CodFiscal, '') <> '' AND ◇ = {{partner_links.fiscal_sql… ` [parteneri_edit.py:147](../PYTHON/routes/forexe/parteneri_edit.py#L147) |
| ` {{partner_links.fiscal_sql("CodFiscal")}} ` | 1 / 1 · expresie Python | Pe caz | ` … COALESCE(Ascuns, 0) = 0 AND ◇ = %s ORDER BY IdPartener LIM… ` [ord_edit.py:1051](../PYTHON/routes/forexe/ord_edit.py#L1051) |
| ` {{partner_links.fiscal_sql("P.CodFiscal")}} ` | 3 / 3 · expresie Python | Pe caz | ` …Partener OR SA.CodPartener = ◇)) ORDER BY P.CodPartener ` [angajament_dump.py:106](../PYTHON/routes/forexe/angajament_dump.py#L106)<br>` …(P.CodFiscal, '') <> '' AND (◇ IN ( SELECT CodPartener FROM… ` [parteneri_edit.py:108](../PYTHON/routes/forexe/parteneri_edit.py#L108) |
| ` {{_norm_sql(col)}} ` | 1 / 1 · formatare % | Pe caz | ` …UNT(*) FROM {{target}} WHERE ◇ = %s ` [admin_demo.py:333](../PYTHON/routes/admin_cli/admin_demo.py#L333) |
| ` {{acc}} ` | 7 / 2 · f-string | Pe caz | `` …LECT T.`{{t.key}}` AS cheie, ◇ AS id_acc, {{unit}} AS id_un… `` [clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157)<br>` …ii')}} C WHERE C.IdClsfAcc = ◇ AND C.IdUnitate = {{unit}}) … ` [clsf_pair.py:171](../PYTHON/utils/clsf_pair.py#L171) |
| ` {{default_account_sql('p', 'Banca')}} ` | 1 / 1 · expresie Python | Pe caz | ` …l('p', 'IBAN')}} AS ContIBAN,◇ AS Banca,p.Ascuns,p.Tip FROM… ` [vercon_suppliers.py:50](../PYTHON/utils/vercon_suppliers.py#L50) |
| ` {{default_account_sql('p', 'IBAN')}} ` | 1 / 1 · expresie Python | Pe caz | ` …,p.DenumirePartener,p.Adresa,◇ AS ContIBAN,{{default_accoun… ` [vercon_suppliers.py:50](../PYTHON/utils/vercon_suppliers.py#L50) |
| ` {{supplier}} ` | 5 / 5 · .format(), expresie Python | Pe caz | ` SELECT n.*,◇ AS EF_CUI FROM VC_NIR n WHER… ` [efactura_association.py:24](../PYTHON/routes/vercon/efactura_association.py#L24)<br>` …c<>'STOC_INITIAL' AND NULLIF(◇,'')=%s AND REPLACE(UPPER(TRI… ` [invoice_twins.py:33](../PYTHON/routes/vercon/invoice_twins.py#L33) |
| ` {{suppliers.relation()}} ` | 5 / 5 · expresie Python | Pe caz | ` …ener FROM VC_NIR n LEFT JOIN ◇ p ON p.CodFiscal=n.CodParten… ` [documents.py:148](../PYTHON/routes/vercon/documents.py#L148)<br>` (SELECT p.* FROM ◇ p WHERE p.CodFiscal IN (SELE… ` [report_query.py:95](../PYTHON/routes/vercon/report_query.py#L95) |
| ` {{suppliers.relation(False)}} ` | 1 / 1 · expresie Python | Pe caz | ` …umirePartener, p.Ascuns FROM ◇ p ` [supplier_merge.py:72](../PYTHON/routes/vercon/supplier_merge.py#L72) |
| ` {{suppliers.relation(True)}} ` | 1 / 1 · expresie Python | Pe caz | ` SELECT p.* FROM ◇ p ORDER BY p.DenumirePartene… ` [receipt_choices.py:15](../PYTHON/routes/vercon/receipt_choices.py#L15) |
| ` {{suppliers.sql('CodFiscal')}} ` | 4 / 4 · expresie Python | Pe caz | ` … Ascuns FROM Parteneri WHERE ◇=%s ORDER BY (COALESCE(Ascuns… ` [supplier_create.py:43](../PYTHON/routes/vercon/supplier_create.py#L43)<br>` …IM(COALESCE(Tip,''))='1' AND ◇=%s ` [supplier_create.py:70](../PYTHON/routes/vercon/supplier_create.py#L70) |
| ` {{match('C')}} ` | 1 / 1 · f-string | Pe caz | ` …umn}} FROM {{TABLE}} C WHERE ◇ AND (C.Implicit <> 0 OR (SEL… ` [partner_accounts.py:250](../PYTHON/utils/partner_accounts.py#L250) |
| ` {{match('C2')}} ` | 1 / 1 · f-string | Pe caz | ` …BAN) FROM {{TABLE}} C2 WHERE ◇) = 1) ORDER BY C.Implicit DE… ` [partner_accounts.py:250](../PYTHON/utils/partner_accounts.py#L250) |

## Relații FROM, JOIN și condiții ON

**` {{RELATIE_SQL}} `** · Pe caz. Păstrează rolul FROM, JOIN sau ON, tipul relației, aliasurile și condiția de legare. Grupează pentru navigare înainte de a schimba textul.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{_FROM}} ` | 3 / 3 · expresie Python | Pe caz | ` … AS party, COUNT(*) AS total ◇ GROUP BY n.CodPartener ORDER… ` [receipt_tree.py:21](../PYTHON/routes/vercon/receipt_tree.py#L21) |
| ` {{receipt_tree._FROM}} ` | 1 / 1 · expresie Python | Pe caz | ` …n.FurnizorV,''), '') AS name ◇ ` [document_search.py:43](../PYTHON/routes/vercon/document_search.py#L43) |
| ` {{join}} ` | 1 / 1 · .format() | Pe caz | ` …select}} FROM {{_q(table)}} t◇ WHERE t.SubunitId=%s AND t.G… ` [vercon_profile.py:70](../PYTHON/routes/admin_cli/vercon_profile.py#L70) |
| ` {{on}} ` | 1 / 1 · formatare % | Pe caz | ` …}} a JOIN {{_q(table)}} b ON ◇ WHERE a.IdClsf=%s ` [unitati_proiect.py:188](../PYTHON/routes/admin_cli/unitati_proiect.py#L188) |
| ` {{_name_join('i')}} ` | 3 / 3 · expresie Python | Pe caz | ` …eP AS name FROM VC_Intrari i ◇ WHERE i.SubunitId=%s AND i.G… ` [document_search.py:44](../PYTHON/routes/vercon/document_search.py#L44)<br>` …aloareLuna FROM VC_Intrari i ◇ LEFT JOIN VC_ProduseM m ON m… ` [documents.py:178](../PYTHON/routes/vercon/documents.py#L178) |
| ` {{_name_join('l')}} ` | 1 / 1 · expresie Python | Pe caz | ` …ireP, pr.UM FROM {{table}} l ◇ WHERE l.SubunitId=%s AND l.G… ` [oi_register_repair.py:44](../PYTHON/routes/vercon/oi_register_repair.py#L44) |
| ` {{_name_join('o')}} ` | 1 / 1 · expresie Python | Pe caz | ` …A) AS putva FROM VC_Iesiri o ◇ WHERE o.SubunitId=%s AND o.G… ` [documents.py:703](../PYTHON/routes/vercon/documents.py#L703) |
| ` {{_name_join('s')}} ` | 1 / 1 · expresie Python | Pe caz | ` …UTVA FROM VC_IntrariStorno s ◇ WHERE s.SubunitId=%s AND s.G… ` [documents.py:192](../PYTHON/routes/vercon/documents.py#L192) |
| ` {{_name_join('t')}} ` | 1 / 1 · expresie Python | Pe caz | ` …, {old} AS giver FROM {tb} t ◇ LEFT JOIN VC_Clienti c ON c.… ` [document_search.py:63](../PYTHON/routes/vercon/document_search.py#L63) |
| ` {{_name_join('x')}} ` | 2 / 2 · expresie Python | Pe caz | ` …reP AS name FROM VC_Iesiri x ◇ WHERE x.SubunitId=%s AND x.G… ` [document_search.py:54](../PYTHON/routes/vercon/document_search.py#L54)<br>` …VA{{extra}} FROM {{table}} x ◇{{account_join}} WHERE x.Subu… ` [documents.py:222](../PYTHON/routes/vercon/documents.py#L222) |
| ` {{account_join}} ` | 1 / 1 · expresie Python | Pe caz | ` …table}} x {{_name_join('x')}}◇ WHERE x.SubunitId=%s AND x.G… ` [documents.py:222](../PYTHON/routes/vercon/documents.py#L222) |
| ` {{docs._name_join('x')}} ` | 1 / 1 · expresie Python | Pe caz | ` …sion FROM VC_IntrariStorno x ◇ WHERE x.SubunitId=%s AND x.G… ` [migration_links.py:72](../PYTHON/routes/vercon/migration_links.py#L72) |
| ` {{legatura}} ` | 1 / 1 · f-string | Pe caz | ` …ri_autor}} FROM FX_DDF_REV r ◇ WHERE r.IDREV IN ({{parametr… ` [authors.py:41](../PYTHON/KbotMobil/authors.py#L41) |
| ` {{link}} ` | 1 / 1 · f-string | Pe caz | ` …Mesaje m ON m.IdSol = p.IdSol◇ WHERE {{" AND ".join(where)}… ` [primite.py:163](../PYTHON/routes/efactura/primite.py#L163) |
| ` {{source}} ` | 3 / 3 · formatare % | Pe caz | ` …", 1, rowkey, old, "NULL")}} ◇ ` [journal_triggers.py:190](../PYTHON/routes/admin_cli/journal_triggers.py#L190)<br>` SELECT COUNT(*) AS n FROM ◇ WHERE {{where}} ` [vercon_oi_golire.py:184](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L184) |
| ` {{relation(active_only)}} ` | 1 / 1 · expresie Python | Pe caz | ` SELECT * FROM ◇ p WHERE p.CodFiscal=%s ` [vercon_suppliers.py:63](../PYTHON/utils/vercon_suppliers.py#L63) |
| ` {{old_join}} ` | 1 / 1 · variantă de apel | Pe caz | ` …ND c.IDC=t.{{spec['holder']}}◇ WHERE t.SubunitId=%s AND t.G… ` [oi.py:50](../PYTHON/routes/vercon/oi.py#L50) |

## Blocarea rândurilor și izolarea tranzacțiilor

**` {{BLOCARE_TRANZACTIE}} `** · Pe caz. Formele FOR UPDATE pot avea o regulă comună cu condiția din Python. Nivelul de izolare și timeoutul au reguli proprii.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{' FOR UPDATE' if for_update else ''}} ` | 1 / 1 · formatare % | Regulă comună cu condiția din Python | `` …ROM `{{table}}` WHERE {{sql}}◇ `` [repository.py:52](../PYTHON/routes/vercon/repository.py#L52) |
| ` {{' FOR UPDATE' if lock else ''}} ` | 9 / 9 · condiție Python | Regulă comună cu condiția din Python | ` …eiptConfig WHERE SubunitId=%s◇ ` [repository.py:170](../PYTHON/routes/adechit/repository.py#L170)<br>` …ND IdBonConsum=%s ORDER BY ID◇ ` [vercon_bc_delete.py:106](../PYTHON/routes/admin_cli/vercon_bc_delete.py#L106) |
| ` {{' FOR UPDATE' if locked else ''}} ` | 2 / 2 · condiție Python | Regulă comună cu condiția din Python | ` …ND TRIM(COALESCE(Tip,''))='1'◇ ` [partners.py:74](../PYTHON/routes/vercon/partners.py#L74)<br>` …ESCE(Ascuns,0)<>0),IdPartener◇ ` [supplier_create.py:43](../PYTHON/routes/vercon/supplier_create.py#L43) |
| ` {{' FOR UPDATE' if p_lock else ''}} ` | 1 / 1 · condiție Python | Regulă comună cu condiția din Python | ` …BY n.COD_NOD, o.CHEIE_OPTIUNE◇ ` [report_catalog.py:58](../PYTHON/routes/vercon/report_catalog.py#L58) |
| ` {{" FOR UPDATE" if blocheaza else ""}} ` | 4 / 4 · condiție Python, formatare % | Regulă comună cu condiția din Python | ` … ORDER BY DataFact, IdPrimita◇ ` [NoteC_contari_ajutatoare.py:87](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_ajutatoare.py#L87)<br>` …Subunitate = %s AND n.An = %s◇ ` [NoteC_editor.py:95](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L95) |
| ` {{" FOR UPDATE" if for_update else ""}} ` | 4 / 4 · condiție Python | Regulă comună cu condiția din Python | ` …UN.Unitati_Date WHERE DC = %s◇ ` [facturi_store.py:43](../PYTHON/routes/efactura/facturi_store.py#L43)<br>` … FROM EF_TOKEN WHERE CIF = %s◇ ` [fiscolino_store.py:174](../PYTHON/routes/efactura/fiscolino_store.py#L174) |
| ` {{" FOR UPDATE" if lock else ""}} ` | 2 / 2 · condiție Python | Regulă comună cu condiția din Python | ` …ORDER BY r.NumeElev, r.IdRand◇ ` [preluare.py:29](../PYTHON/routes/avacont/introducere_date/burse_stat/preluare.py#L29)<br>` …at = %s AND IdSubunitate = %s◇ ` [stat.py:51](../PYTHON/routes/avacont/introducere_date/burse_stat/stat.py#L51) |
| ` {{" FOR UPDATE" if p_lock else ""}} ` | 1 / 1 · condiție Python | Regulă comună cu condiția din Python | ` …Subunitate = %s AND Luna = %s◇ ` [storage.py:23](../PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py#L23) |
| ` {{blocare}} ` | 6 / 6 · expresie Python | Pe caz | ` …Document = %s ORDER BY IdOper◇ ` [NoteC_editor.py:113](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L113)<br>` …er = %s ORDER BY IdOP LIMIT 1◇ ` [NoteC_editor.py:129](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L129) |
| ` {{'READ COMMITTED' if write else 'REPEATABLE READ'}} ` | 1 / 1 · condiție Python | Pe caz | ` … TRANSACTION ISOLATION LEVEL ◇ ` [inventory_routes.py:25](../PYTHON/routes/vercon/inventory_routes.py#L25) |
| ` {{LOCK_WAIT_SECONDS}} ` | 2 / 2 · formatare % | Pe caz | ` … SESSION lock_wait_timeout = ◇ ` [journal_triggers.py:319](../PYTHON/routes/admin_cli/journal_triggers.py#L319) |

## Ordine, paginare și limite

**` {{ORDINE_PAGINARE}} `** · Pe caz. Înregistrează distinct cheia de sortare, direcția, limita și offsetul. Rotunjirile și expresiile de forma limit + 1 își păstrează semnificația.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{order}} ` | 2 / 2 · f-string, formatare % | Pe caz | ` …re}} GROUP BY {{q}} ORDER BY ◇ LIMIT {{limit + 1}} ` [admin_dbview.py:485](../PYTHON/routes/admin_cli/admin_dbview.py#L485)<br>`` …lumn}}` IN ({{placeholders}})◇ `` [angajament_dump.py:175](../PYTHON/routes/forexe/angajament_dump.py#L175) |
| ` {{_order_by(pk)}} ` | 1 / 1 · formatare % | Pe caz | ` …(db)}}.{{_q(table)}}{{where}}◇ LIMIT {{limit + 1}} OFFSET {… ` [admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333) |
| ` {{direction}} ` | 1 / 1 · f-string | Pe caz | ` …{where}} ORDER BY M.ID_MESAJ ◇ LIMIT %s ` [repository.py:111](../PYTHON/routes/chat/repository.py#L111) |
| ` {{_LIMIT}} ` | 1 / 1 · formatare % | Pe caz | ` …DESC, n.IdIntrare DESC LIMIT ◇ ` [invoice_twins.py:41](../PYTHON/routes/vercon/invoice_twins.py#L41) |
| ` {{limit}} ` | 2 / 2 · formatare % | Pe caz | ` …re)}} ORDER BY Id DESC LIMIT ◇ ` [admin_cli.py:898](../PYTHON/routes/admin_cli/admin_cli.py#L898)<br>` …}} ORDER BY IdRow DESC LIMIT ◇ ` [journal_page.py:290](../PYTHON/routes/admin_cli/journal_page.py#L290) |
| ` {{limit + 1}} ` | 3 / 3 · formatare % | Pe caz | ` …ere}}{{_order_by(pk)}} LIMIT ◇ OFFSET {{offset}} ` [admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333)<br>` …T SESSION sql_select_limit = ◇ ` [admin_query.py:316](../PYTHON/routes/admin_cli/admin_query.py#L316) |
| ` {{ROW_LIMIT + 1}} ` | 1 / 1 · .format() | Pe caz | ` …Y t.{{_q(columns[0])}} LIMIT ◇ ` [vercon_profile.py:70](../PYTHON/routes/admin_cli/vercon_profile.py#L70) |
| ` {{args.offset}} ` | 1 / 1 · formatare % | Pe caz | ` LIMIT 1 OFFSET ◇ ` [admin_dbview.py:527](../PYTHON/routes/admin_cli/admin_dbview.py#L527) |
| ` {{offset}} ` | 1 / 1 · formatare % | Pe caz | ` …} LIMIT {{limit + 1}} OFFSET ◇ ` [admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333) |
| ` {{LIMITA_PARTENERI}} ` | 1 / 1 · f-string | Pe caz | ` …Y MIN(E.platitor_nume) LIMIT ◇ ` [ord_edit.py:362](../PYTHON/routes/forexe/ord_edit.py#L362) |
| ` {{MAX_ANGAJAMENTE}} ` | 1 / 1 · f-string | Pe caz | ` …R BY a.DataCreare DESC LIMIT ◇ ` [primite_ke.py:383](../PYTHON/routes/efactura/primite_ke.py#L383) |
| ` {{MAX_DDF}} ` | 1 / 1 · f-string | Pe caz | ` …} ORDER BY d.IDDF DESC LIMIT ◇ ` [primite.py:454](../PYTHON/routes/efactura/primite.py#L454) |
| ` {{MAX_LIST}} ` | 1 / 1 · f-string | Pe caz | ` …DESC, p.IdPrimita DESC LIMIT ◇ ` [primite.py:163](../PYTHON/routes/efactura/primite.py#L163) |
| ` {{STATEMENT_SECONDS}} ` | 3 / 3 · formatare % | Pe caz | ` …SESSION max_statement_time = ◇ ` [admin_exec.py:86](../PYTHON/routes/admin_cli/admin_exec.py#L86) |
| ` {{VALUE_MAX}} ` | 2 / 1 · formatare % | Pe caz | ` …wKey, OpKey, LEFT(OldValues, ◇) AS o, LEFT(NewValues, {{VAL… ` [journal_page.py:290](../PYTHON/routes/admin_cli/journal_page.py#L290) |

## Atribuiri SQL și liste SET

**` {{ATRIBUIRI_SQL}} `** · Pe caz. Păstrează coloanele, expresia din dreapta și bindurile în ordinea exactă a listei SET.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{assignments}} ` | 2 / 2 · f-string | Pe caz | ` UPDATE BurseStat_Randuri SET ◇ WHERE IdRand = %s ` [stat.py:111](../PYTHON/routes/avacont/introducere_date/burse_stat/stat.py#L111)<br>` …TE NavetaCadre_Deconturi SET ◇ WHERE IdDecont = %s ` [storage.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py#L141) |
| ` {{', '.join(assignments)}} ` | 1 / 1 · formatare % | Pe caz | `` UPDATE `{{table}}` SET ◇ WHERE {{wsql}} `` [repository.py:76](../PYTHON/routes/vercon/repository.py#L76) |
| ` {{', '.join(name + ' = %s' for name in names)}} ` | 1 / 1 · f-string | Pe caz | ` UPDATE EF_Clienti SET ◇ WHERE IdClient = %s ` [facturi_store.py:125](../PYTHON/routes/efactura/facturi_store.py#L125) |
| ` {{', '.join(sets)}} ` | 1 / 1 · formatare % | Pe caz | ` UPDATE IGNORE {{full}} SET ◇ WHERE {{_q(col)}}=%s ` [unitati_proiect.py:365](../PYTHON/routes/admin_cli/unitati_proiect.py#L365) |
| `` {{','.join(f'`{k}`=%s' for k in changes)}} `` | 1 / 1 · expresie Python | Pe caz | `` UPDATE `AD_{{table}}` SET ◇, Version=Version+1 WHERE `Su… `` [repository.py:152](../PYTHON/routes/adechit/repository.py#L152) |
| ` {{", ".join("%s = %%s" % c for c in _COLOANE_SUME)}} ` | 1 / 1 · formatare % | Pe caz | ` UPDATE {{tabela}} SET ◇ WHERE IdLinie = %s ` [finantare_buget_trim.py:359](../PYTHON/routes/forexe/finantare_buget_trim.py#L359) |
| ` {{", ".join(sets)}} ` | 1 / 1 · expresie Python | Pe caz | ` UPDATE FX_Angajamente SET ◇ WHERE CodAngajament = %s ` [prelucrare.py:236](../PYTHON/routes/forexe/prelucrare.py#L236) |
| ` {{", REFRESH_EXPIRA_LA=UTC_TIMESTAMP()" if needs_authorization else ""}} ` | 1 / 1 · condiție Python | Pe caz | ` …IMA_EROARE_LA=UTC_TIMESTAMP()◇ WHERE CIF=%s ` [fiscolino_store.py:205](../PYTHON/routes/efactura/fiscolino_store.py#L205) |
| ` {{updates}} ` | 1 / 1 · f-string | Pe caz | ` …s}}) ON DUPLICATE KEY UPDATE ◇ ` [facturi_store.py:53](../PYTHON/routes/efactura/facturi_store.py#L53) |

## Valori INSERT și compunerea interogărilor

**` {{FRAGMENT_COMPUS}} `** · Pe caz. Păstrează forma rezultatului fiecărui constructor. O listă INSERT, o interogare completă și un UNION au contracte diferite.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{_values(db, child, "M", 1, rowkey, old, new)}} ` | 1 / 1 · formatare % | Pe caz | ` …SERT INTO {{_TARGET}} SELECT ◇ {{source}} ` [journal_triggers.py:193](../PYTHON/routes/admin_cli/journal_triggers.py#L193) |
| ` {{_values(db, child, "S", 1, rowkey, old, "NULL")}} ` | 1 / 1 · formatare % | Pe caz | ` …SERT INTO {{_TARGET}} SELECT ◇ {{source}} ` [journal_triggers.py:190](../PYTHON/routes/admin_cli/journal_triggers.py#L190) |
| ` {{_values(db, name, "A", 0, _json("NEW", t.pk), "NULL", _json("NEW", t.kept))}} ` | 1 / 1 · formatare % | Pe caz | ` …ERT INTO {{_TARGET}} VALUES (◇) ` [journal_triggers.py:246](../PYTHON/routes/admin_cli/journal_triggers.py#L246) |
| ` {{_values(db, name, "M", 0, _json("NEW", t.pk), _json("OLD", t.kept), _json("NEW", t.kept))}} ` | 1 / 1 · formatare % | Pe caz | ` …ERT INTO {{_TARGET}} VALUES (◇) ` [journal_triggers.py:249](../PYTHON/routes/admin_cli/journal_triggers.py#L249) |
| ` {{_values(db, name, "S", 0, _json("OLD", t.pk), _json("OLD", t.kept), "NULL")}} ` | 1 / 1 · formatare % | Pe caz | ` …ERT INTO {{_TARGET}} VALUES (◇) ` [journal_triggers.py:253](../PYTHON/routes/admin_cli/journal_triggers.py#L253) |
| ` {{' UNION '.join(batches)}} ` | 1 / 1 · expresie Python | Pe caz | ` …GestiuneId=%s AND o.IDBO IN (◇) AND NOT {{reg_sql}} ` [vercon_oi_golire.py:235](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L235) |
| ` {{' UNION ALL '.join(statements)}} ` | 1 / 1 · expresie Python | Pe caz | ` …te, MAX(d) AS max_date FROM (◇) history WHERE d IS NOT NULL… ` [report_period.py:30](../PYTHON/routes/vercon/report_period.py#L30) |
| ` {{', '.join(parts)}} ` | 1 / 1 · f-string | Pe caz | `` SELECT ◇ FROM `{{table}}` WHERE `{{ke… `` [angajament_dump.py:175](../PYTHON/routes/forexe/angajament_dump.py#L175) |
| ` {{"".join("    %s;\n" % s for s in statements)}} ` | 1 / 1 · expresie Python | Pe caz | ` … if condition else ""}} THEN ◇ END IF; END ` [journal_triggers.py:202](../PYTHON/routes/admin_cli/journal_triggers.py#L202) |
| ` {{SOURCE_SELECT}} ` | 2 / 2 · expresie Python | Pe caz | ` SELECT ◇, DATE(f.DataExtras) AS DataE… ` [bank_associations.py:81](../PYTHON/routes/adechit/bank_associations.py#L81) |
| ` {{sql}} ` | 1 / 1 · formatare % | Pe caz | `` …ols}} FROM `{{table}}` WHERE ◇{{' FOR UPDATE' if for_update… `` [repository.py:52](../PYTHON/routes/vercon/repository.py#L52) |
| ` {{statement}} ` | 1 / 1 · expresie Python | Pe caz | ` SELECT * FROM (◇) report_selection WHERE {{' … ` [report_query.py:115](../PYTHON/routes/vercon/report_query.py#L115) |
| ` {{rows}} ` | 1 / 1 · expresie Python | Pe caz | ` …E(r.Tip,'')) AS CF_ROW FROM (◇) r) fiscal_partners WHERE CF… ` [vercon_suppliers.py:53](../PYTHON/utils/vercon_suppliers.py#L53) |
| ` {{body}} ` | 1 / 1 · formatare % | Pe caz | ` …}.{{_q(table)}} FOR EACH ROW ◇ ` [journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233) |
| ` {{tail}} ` | 1 / 1 · formatare % | Pe caz | ` …(db)}}.{{_q(table)}}{{where}}◇ ` [admin_dbview.py:532](../PYTHON/routes/admin_cli/admin_dbview.py#L532) |
| ` {{old_sql}} ` | 1 / 1 · variantă de apel | Pe caz | ` …n_sum, COUNT(*) AS line_count◇ FROM {{spec['table']}} t LEF… ` [oi.py:50](../PYTHON/routes/vercon/oi.py#L50) |

## Date calendaristice și filtre pe perioadă

**` {{DATA_PERIOADA}} `** · Pe caz. Stabilește pentru fiecare apariție dacă este coloană de dată, expresie calendaristică sau filtru. Păstrează limitele și bindurile de perioadă.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{data}} ` | 1 / 1 · f-string | Pe caz | ` SELECT r.IDREV, ◇, {{campuri_autor}} FROM FX_D… ` [authors.py:41](../PYTHON/KbotMobil/authors.py#L41) |
| ` {{day}} ` | 13 / 11 · .format(), f-string, variantă de apel | Pe caz | `` …odus,'{{kind}}' AS kind,DATE(◇) AS `date`,Cant AS quantity,… `` [depreciation_source.py:41](../PYTHON/routes/vercon/depreciation_source.py#L41)<br>` … {{a}}.ExercitiuId=%(e)s AND ◇>=%(start)s AND {{day}}<%(end… ` [nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17) |
| ` {{date}} ` | 5 / 3 · variantă de apel | Pe caz | ` …ument, {{number}} AS number, ◇ AS day, {{holder}} AS holder… ` [vercon_profile.py:109](../PYTHON/routes/admin_cli/vercon_profile.py#L109)<br>` …VA,Cant,{{number}} AS number,◇ AS day FROM {{table}} WHERE … ` [oi_accounts.py:125](../PYTHON/routes/vercon/oi_accounts.py#L125) |
| ` {{spec['date']}} ` | 5 / 3 · f-string, variantă de apel | Pe caz | ` SELECT DATE(◇) AS d FROM {{spec['table']}}… ` [report_period.py:21](../PYTHON/routes/vercon/report_period.py#L21)<br>` …ec['num']}} AS number,DATE(t.◇) AS day,{{giver}} AS giver_i… ` [oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40) |
| ` {{date_limit}} ` | 1 / 1 · expresie Python | Pe caz | ` …dBonConsum AND l.IdLista<>%s)◇ ORDER BY h.DataBC DESC ` [lista.py:98](../PYTHON/routes/vercon/lista.py#L98) |
| ` {{_year_in('p.DATABP', years)[0]}} ` | 1 / 1 · expresie Python | Pe caz | ` …=%s AND p.Expl REGEXP %s AND ◇ ` [vercon_oi_golire.py:204](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L204) |
| ` {{_year_in('p.DATABT', years)[0]}} ` | 1 / 1 · expresie Python | Pe caz | ` …=%s AND p.NRBT REGEXP %s AND ◇ ` [vercon_oi_golire.py:201](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L201) |
| ` {{"AND YEAR(d.Data) = %s " if an else ""}} ` | 1 / 1 · condiție Python | Pe caz | ` …sp WHERE d.IdSubunitate = %s ◇ GROUP BY d.IdDisp, d.Numar, … ` [routes.py:105](../PYTHON/routes/avacont/introducere_date/dispozitii/routes.py#L105) |
| ` {{year_sql.replace(date, 't.' + date)}} ` | 2 / 2 · formatare % | Pe caz | ` …d=%s AND t.GestiuneId=%s AND ◇ ` [vercon_oi_golire.py:141](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L141) |

## Câmpuri și calcule de document

**` {{EXPRESIE_DOCUMENT}} `** · Pe caz. Păstrează familia documentului și rolul expresiei. Numărul, cantitatea, valoarea și titularul se pot calcula diferit.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{number}} ` | 11 / 10 · .format(), f-string, variantă de apel | Pe caz | ` …AS id, DATE({{day}}) AS day, ◇ AS number FROM {{table}} WHE… ` [document_order.py:17](../PYTHON/routes/vercon/document_order.py#L17)<br>` …D Anulat=0{{extra}} ORDER BY ◇, {{pk}} ` [document_order.py:45](../PYTHON/routes/vercon/document_order.py#L45) |
| ` {{spec['num']}} ` | 4 / 3 · variantă de apel | Pe caz | ` …CT t.{{spec['key']}} AS id,t.◇ AS number,DATE(t.{{spec['dat… ` [oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40)<br>` SELECT DISTINCT ◇ AS number,{{spec['key']}} AS… ` [oi_number.py:9](../PYTHON/routes/vercon/oi_number.py#L9) |
| ` {{document}} ` | 1 / 1 · variantă de apel | Pe caz | ` SELECT ID,◇ AS document,{{holder}} AS ho… ` [oi_accounts.py:125](../PYTHON/routes/vercon/oi_accounts.py#L125) |
| ` {{kind}} ` | 4 / 4 · .format() | Pe caz | `` SELECT IdProdus,'◇' AS kind,DATE({{day}}) AS `d… `` [depreciation_source.py:41](../PYTHON/routes/vercon/depreciation_source.py#L41)<br>` …, {{sign}}*{{a}}.Cant AS q, '◇' AS kind, {{h}}.{{key}} AS d… ` [stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45) |
| ` {{family}} ` | 1 / 1 · variantă de apel | Pe caz | ` SELECT '◇' AS family,s.ID AS line,s.Su… ` [vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63) |
| ` {{1 if family == 'br' else 0}} ` | 1 / 1 · .format() | Pe caz | ` …ulat=0 AND COALESCE(Retur,0)=◇ ` [number_change.py:55](../PYTHON/routes/vercon/number_change.py#L55) |
| ` {{spec['holder']}} ` | 3 / 2 · .format(), variantă de apel | Pe caz | ` AND (t.◇=%s ` [oi_context.py:31](../PYTHON/routes/vercon/oi_context.py#L31)<br>` …{spec['date']}}) AS d, MIN(t.◇) AS holder_id, MIN(c.Denumir… ` [oi.py:50](../PYTHON/routes/vercon/oi.py#L50) |
| ` {{holder}} ` | 3 / 3 · .format(), variantă de apel | Pe caz | ` …AS number, NULL AS supplier, ◇ AS holder, IdMasina AS categ… ` [stock_source.py:78](../PYTHON/routes/vercon/stock_source.py#L78)<br>` … AS number, {{date}} AS day, ◇ AS holder, Cant, PUTVA, Anul… ` [vercon_profile.py:109](../PYTHON/routes/admin_cli/vercon_profile.py#L109) |
| ` {{giver}} ` | 2 / 1 · variantă de apel | Pe caz | ` …E(t.{{spec['date']}}) AS day,◇ AS giver_id,{{receiver}} AS … ` [oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40) |
| ` {{receiver}} ` | 2 / 1 · variantă de apel | Pe caz | ` …AS day,{{giver}} AS giver_id,◇ AS receiver_id,MIN(cg.Denumi… ` [oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40) |
| ` {{parties}} ` | 1 / 1 · variantă de apel | Pe caz | ` …]}},DATE(t.{{spec['date']}}),◇ ` [oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40) |
| ` {{quantity}} ` | 1 / 1 · variantă de apel | Pe caz | ` SELECT COUNT(*) AS n◇ FROM {{_q(table)}} WHERE Sub… ` [vercon_profile.py:167](../PYTHON/routes/admin_cli/vercon_profile.py#L167) |
| ` {{valoare}} ` | 1 / 1 · variantă de apel | Pe caz | ` ….Val_AngLeg AS R_Definitiva, ◇ AS R_Valoare, H.Val_Rezervar… ` [prelucrare_pasi.py:587](../PYTHON/routes/forexe/prelucrare_pasi.py#L587) |
| ` {{delta}} ` | 1 / 1 · f-string | Pe caz | ` …bu,CASE WHEN t.ANULAT=0 THEN ◇ ELSE 0 END AS delta,t.DEST_N… ` [bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15) |
| ` {{fraction}} ` | 1 / 1 · f-string | Pe caz | ` … AS bp,n.Numar AS nir_number,◇ AS nir_sub,(SELECT MIN(b.NRB… ` [bu_routes.py:24](../PYTHON/routes/vercon/bu_routes.py#L24) |
| ` {{side}} ` | 3 / 1 · f-string | Pe caz | ` SELECT l.◇_VARIANTA AS variant,t.DATA_B… ` [bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15) |
| ` {{sign}} ` | 2 / 2 · .format() | Pe caz | ` …IdProdus AS p, {{day}} AS d, ◇*{{a}}.Cant AS q, '{{kind}}' … ` [stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45) |
| ` {{_NET_BON_VALUE}} ` | 3 / 3 · f-string | Pe caz | ` …Consum, h.NumarBC, h.DataBC, ◇ AS ValoareBC, h.Anulat, c.De… ` [lista.py:61](../PYTHON/routes/vercon/lista.py#L61) |
| ` {{_TOTAL}} ` | 2 / 2 · f-string | Pe caz | ` …ireClient AS ClientDenumire, ◇ AS Total FROM EF_Facturi f I… ` [facturi_store.py:145](../PYTHON/routes/efactura/facturi_store.py#L145)<br>` SELECT {{_FACTURA_SELECT}}, ◇ AS Total FROM EF_Facturi f W… ` [facturi_store.py:161](../PYTHON/routes/efactura/facturi_store.py#L161) |
| ` {{_TIPURI_REZERVARE_SQL}} ` | 1 / 1 · f-string | Pe caz | ` …relucrat = 0 AND TipRand IN (◇) ` [prelucrare_pasi.py:1715](../PYTHON/routes/forexe/prelucrare_pasi.py#L1715) |
| ` {{', Bucati' if chunked else ''}} ` | 1 / 1 · f-string | Pe caz | ` … Sha256, Dimensiune, Continut◇ FROM {{spec['tabela']}} WHER… ` [pdf.py:447](../PYTHON/routes/forexe/pdf.py#L447) |
| ` {{'NULL' if storno else 'i.ValoareCUTVA'}} ` | 1 / 1 · condiție Python | Pe caz | ` …ID,i.IdProdus,i.Cant,i.PUTVA,◇ AS ValoareCUTVA,p.ID AS PROD… ` [efactura_association.py:97](../PYTHON/routes/vercon/efactura_association.py#L97) |
| ` {{NoteC.SQL_PLATI_PE_EVIDENTA}} ` | 3 / 3 · expresie Python | Pe caz | ` SELECT ◇ AS N FROM TZ_Oper o JOIN TZ_… ` [NoteC_editor.py:132](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L132)<br>` …N 1 ELSE 0 END) AS OPExtras, ◇ AS PlatiPeEvidenta, (SELECT … ` [citire.py:18](../PYTHON/routes/avacont/modificare_date/operatii/citire.py#L18) |
| ` {{sent_line_sql('t.IdTrimitere', 'l.IdLinie')}} ` | 2 / 2 · expresie Python | Pe caz | ` …a WHERE t.IdTrimitere=%s AND ◇ ` [vercon_efactura.py:80](../PYTHON/utils/vercon_efactura.py#L80) |
| ` {{shared.sent_line_sql('%s', 'l.IdLinie')}} ` | 2 / 2 · expresie Python | Pe caz | ` …i l WHERE l.IdPrimita=%s AND ◇ ` [efactura_association.py:140](../PYTHON/routes/vercon/efactura_association.py#L140) |
| ` {{ddf_print_sql(cursor, db_name)}} ` | 1 / 1 · variantă de apel | Pe caz | ` … = r.IDREV) AS AreRezervari, ◇ AS PrintCount, {{desemnat_sq… ` [ddf.py:293](../PYTHON/routes/forexe/ddf.py#L293) |
| ` {{pdf_sha}} ` | 1 / 1 · variantă de apel | Pe caz | ` … F.NumeFisier, F.CaleFisier, ◇ AS PdfSha FROM FX_Extrase_H … ` [extrase_lista.py:173](../PYTHON/routes/forexe/extrase_lista.py#L173) |
| [M2](#expresii-pe-mai-multe-linii) | 1 / 1 · transformare Python | Pe caz | ` ◇ ` [document_search.py:63](../PYTHON/routes/vercon/document_search.py#L63) |

## Stare, vizibilitate și validare

**` {{STARE_SQL}} `** · Pe caz. Păstrează diferența dintre un câmp, un calcul de stare și un predicat condițional. Documentează condiția de activare pentru fiecare.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{_ACTIVE_BY_CF}} ` | 1 / 1 · f-string | Pe caz | ` …, {{_ACTIVE_BY_ID}} AS ById, ◇ AS ByCf, (SELECT COUNT(*) FR… ` [parteneri_edit.py:147](../PYTHON/routes/forexe/parteneri_edit.py#L147) |
| ` {{_ACTIVE_BY_ID}} ` | 4 / 4 · f-string | Pe caz | ` …Tip, P.Ascuns, P.IdFurnizor, ◇ AS ActivId, {{_ACTIVE}} AS A… ` [parteneri_edit.py:120](../PYTHON/routes/forexe/parteneri_edit.py#L120) |
| ` {{_ACTIVE}} ` | 3 / 3 · f-string | Pe caz | ` …{_ACTIVE_BY_ID}} AS ActivId, ◇ AS Activ FROM Parteneri P LE… ` [parteneri_edit.py:120](../PYTHON/routes/forexe/parteneri_edit.py#L120) |
| ` {{_FRESH}} ` | 1 / 1 · f-string | Pe caz | ` SELECT {{_COLUMNS}}, ◇ AS Proaspat FROM {{TABLE}} W… ` [furnizori.py:63](../PYTHON/utils/furnizori.py#L63) |
| ` {{_KMATCH}} ` | 2 / 1 · f-string | Pe caz | ` SELECT ◇ AS KMatch FROM FX_Plati P JO… ` [ord_edit.py:362](../PYTHON/routes/forexe/ord_edit.py#L362) |
| ` {{' AND COALESCE(p.Ascuns,0)=0' if active_only else ''}} ` | 1 / 1 · condiție Python | Pe caz | ` …teneri p WHERE {{fiscal}}<>''◇ ` [vercon_suppliers.py:50](../PYTHON/utils/vercon_suppliers.py#L50) |
| ` {{'' if cancelled else 'AND t.ANULAT=0'}} ` | 1 / 1 · condiție Python | Pe caz | ` …ORIGINE_VARIANTA IS NOT NULL ◇ ` [bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15) |
| ` {{1 if doar_omise else 0}} ` | 1 / 1 · f-string | Pe caz | ` AND O.Omis = ◇ ` [operatiuni.py:290](../PYTHON/routes/forexe/operatiuni.py#L290) |
| ` {{hidden}} ` | 1 / 1 · expresie Python | Pe caz | ` …_Grupe g WHERE g.SubunitId=%s◇ AND EXISTS (SELECT 1 FROM AD… ` [repository.py:86](../PYTHON/routes/adechit/repository.py#L86) |
| ` {{valid}} ` | 3 / 3 · .format(), f-string | Pe caz | ` …rt)s AND {{day}}<%(end)s AND ◇ ` [nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)<br>` …{{alias}}.ExercitiuId=%s AND ◇ ` [report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14) |
| ` {{cancelled}} ` | 2 / 2 · variantă de apel | Pe caz | ` …_price, s.Version AS version,◇ AS cancelled,pp.PUTVA AS new… ` [vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)<br>` ….Cant=%s AND pp.PUTVA=%s AND ◇=0 AND n.Anulat=0 AND n.{{fla… ` [vercon_storno_prices.py:193](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L193) |
| ` {{desemnat_sql}} ` | 1 / 1 · variantă de apel | Pe caz | ` …r, db_name)}} AS PrintCount, ◇ AS DeSemnat FROM FX_DDF_REV … ` [ddf.py:293](../PYTHON/routes/forexe/ddf.py#L293) |
| ` {{flag}} ` | 3 / 3 · variantă de apel | Pe caz | ` …AS number,n.{{day}} AS day,n.◇ AS correction_flag,n.Anulat … ` [vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)<br>` …led}}=0 AND n.Anulat=0 AND n.◇=1 AND n.Version=%s ` [vercon_storno_prices.py:193](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L193) |
| ` {{imported}} ` | 1 / 1 · variantă de apel | Pe caz | ` …, g.GestiuneId AS found_gest,◇ AS imported FROM {{table}} s… ` [vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63) |
| ` {{stare_sql}} ` | 1 / 1 · variantă de apel | Pe caz | ` …, p.Dimensiune, p.DataModif, ◇ AS StareTrimitere, EXISTS (S… ` [ddf.py:293](../PYTHON/routes/forexe/ddf.py#L293) |
| ` {{stare}} ` | 1 / 1 · variantă de apel | Pe caz | ` … ON p.IDREV = r.IDREV WHERE (◇ OR COALESCE(r.Incarcat, 0) =… ` [ddf_director.py:134](../PYTHON/routes/forexe/ddf_director.py#L134) |
| ` {{_LEVEL}} ` | 3 / 3 · expresie Python | Pe caz | ` … NODES AS (SELECT CPV, Expl, ◇ AS LVL FROM AVACONT_COMUN.CP… ` [cpv_catalog.py:11](../PYTHON/routes/vercon/cpv_catalog.py#L11) |
| ` {{CONVERTED_TAG}} ` | 1 / 1 · f-string | Pe caz | ` …}) AND COLUMN_COMMENT LIKE '%◇%' ` [clsf_pair.py:182](../PYTHON/utils/clsf_pair.py#L182) |

## Permisiuni, legături temporare și configurare SQL

**` {{CONTEXT_PERMISIUNI}} `** · Pe caz. Păstrează separat obiectele de permisiuni, identitatea, durata și configurarea SQL. Revizuiește comanda completă înainte de înlocuire.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{_GRANT_PROCEDURE}} ` | 1 / 1 · f-string | Pe caz | ` CALL ◇(%s, %s) ` [provizionare.py:718](../PYTHON/routes/inregistrare/provizionare.py#L718) |
| ` {{', '.join(rights)}} ` | 1 / 1 · formatare % | Pe caz | ` GRANT ◇ ON {{_q(db)}}.{{_q(table)}} … ` [privilege_policy.py:144](../PYTHON/routes/admin_cli/privilege_policy.py#L144) |
| ` {{grantee}} ` | 1 / 1 · f-string | Pe caz | `` … `{{schema}}`.`{{table}}` TO ◇; `` [provizionare_drepturi.py:68](../PYTHON/routes/inregistrare/provizionare_drepturi.py#L68) |
| ` {{int(LINK_TTL_HOURS)}} ` | 1 / 1 · f-string | Pe caz | ` …olaExpira = NOW() + INTERVAL ◇ HOUR WHERE IdCerere = %s ` [provizionare.py:743](../PYTHON/routes/inregistrare/provizionare.py#L743) |
| ` {{section}} ` | 1 / 1 · expresie Python | Pe caz | `` …Rol=ur.IdRol AND r.Sectiune='◇' JOIN `%s`.`Roluri_Operatii`… `` [privilege_policy.py:66](../PYTHON/routes/admin_cli/privilege_policy.py#L66) |
| ` {{charset}} ` | 1 / 1 · f-string | Pe caz | ` …ASE {{_q(dc)}} CHARACTER SET ◇ COLLATE {{collation}} ` [provizionare.py:520](../PYTHON/routes/inregistrare/provizionare.py#L520) |
| ` {{collation}} ` | 1 / 1 · f-string | Pe caz | ` …CTER SET {{charset}} COLLATE ◇ ` [provizionare.py:520](../PYTHON/routes/inregistrare/provizionare.py#L520) |
| ` {{email}} ` | 1 / 1 · f-string | Pe caz | ` DROP USER ◇ ` [provizionare.py:712](../PYTHON/routes/inregistrare/provizionare.py#L712) |

## Jurnal și declanșatoare SQL

**` {{CONTEXT_JURNAL}} `** · Pe caz. Păstrează obiectul de jurnal, evenimentul și momentul triggerului pe fiecare apel. Un nume citat poate fi un tabel sau un trigger, după context.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{_q(LEDGER)}} ` | 1 / 1 · formatare % | Pe caz | ` …, Interogare FROM {{_q(db)}}.◇ ORDER BY RulatLa DESC ` [admin_source.py:30](../PYTHON/routes/admin_cli/admin_source.py#L30) |
| ` {{_q(ONCE_LEDGER)}} ` | 1 / 1 · formatare % | Pe caz | ` …, Interogare FROM {{_q(db)}}.◇ ORDER BY RulatLa DESC ` [admin_cli.py:953](../PYTHON/routes/admin_cli/admin_cli.py#L953) |
| ` {{_q(ONE_TIME_LEDGER)}} ` | 2 / 1 · f-string | Pe caz | ` INSERT INTO {{_q(dc)}}.◇ SELECT * FROM {{_q(TEMPLATE_… ` [provizionare.py:537](../PYTHON/routes/inregistrare/provizionare.py#L537) |
| ` {{LEDGER}} ` | 6 / 5 · f-string, formatare % | Pe caz | `` …rogare FROM `{{SOURCE_DB}}`.`◇` WHERE RulatLa > %s ORDER BY… `` [journal_page.py:81](../PYTHON/routes/admin_cli/journal_page.py#L81)<br>`` …ABLE IF NOT EXISTS `{{db}}`.`◇` LIKE `{{SOURCE_DB}}`.`{{LED… `` [runner.py:253](../PYTHON/routes/one_time/runner.py#L253) |
| ` {{event}} ` | 1 / 1 · formatare % | Pe caz | ` …b)}}.{{_q(name)}} {{timing}} ◇ ON {{_q(db)}}.{{_q(table)}} … ` [journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233) |
| ` {{timing}} ` | 1 / 1 · formatare % | Pe caz | ` …GGER {{_q(db)}}.{{_q(name)}} ◇ {{event}} ON {{_q(db)}}.{{_q… ` [journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233) |

## Filtre pentru datele de curățat în VERCON

**` {{FILTRU_CURATARE_VERCON}} `** · Pe caz. Păstrează tabelul țintă și sensul filtrului pentru fiecare operație. Verifică separat expresiile care păstrează rânduri și cele care selectează rânduri la ștergere.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{gone_b}} ` | 1 / 1 · expresie Python | Pe caz | ` …iuneId=%s AND {{keep_b}} AND ◇ ` [vercon_oi_golire.py:215](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L215) |
| ` {{gone_n}} ` | 1 / 1 · expresie Python | Pe caz | ` …iuneId=%s AND {{keep_n}} AND ◇ ` [vercon_oi_golire.py:218](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L218) |
| ` {{keep_b}} ` | 1 / 1 · expresie Python | Pe caz | ` …d=%s AND k.GestiuneId=%s AND ◇ AND {{gone_b}} ` [vercon_oi_golire.py:215](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L215) |
| ` {{keep_n}} ` | 1 / 1 · expresie Python | Pe caz | ` …d=%s AND k.GestiuneId=%s AND ◇ AND {{gone_n}} ` [vercon_oi_golire.py:218](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L218) |
| ` {{pb}} ` | 3 / 2 · expresie Python | Pe caz | ` …d=%s AND h.GestiuneId=%s AND ◇ ` [vercon_oi_golire.py:207](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L207) |
| ` {{pn}} ` | 1 / 1 · expresie Python | Pe caz | ` …s AND n.NrFact REGEXP %s AND ◇ ` [vercon_oi_golire.py:203](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L203) |
| ` {{pp}} ` | 2 / 1 · expresie Python | Pe caz | ` …%s AND p.GestiuneId=%s AND ((◇ AND NOT ({{pb}})) OR (NOT ({… ` [vercon_oi_golire.py:223](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L223) |
| ` {{reg_sql}} ` | 1 / 1 · expresie Python | Pe caz | ` …N '.join(batches)}}) AND NOT ◇ ` [vercon_oi_golire.py:235](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L235) |

## Filtre pe copil în ADECHIT

**` {{FILTRU_COPIL_ADECHIT}} `** · Regulă comună. Păstrează helperul _kid și aliasul cerut de fiecare apel. Verifică pe apel și bindurile cerute de helper.

| Marcator actual | A/I și origine | Decizie propusă | Context SQL și sursă |
|---|---|---|---|
| ` {{_kid("b")}} ` | 1 / 1 · expresie Python | Regulă comună | ` …unitId AND l.IDL=b.IDL WHERE ◇ ORDER BY l.Anul, l.Luna, b.I… ` [adechit_copil.py:125](../PYTHON/routes/admin_cli/adechit_copil.py#L125) |
| ` {{_kid("i")}} ` | 1 / 1 · expresie Python | Regulă comună | ` …d AND gn.IDG=i.IDG_Nou WHERE ◇ ORDER BY i.Data, i.IDI ` [adechit_copil.py:109](../PYTHON/routes/admin_cli/adechit_copil.py#L109) |
| ` {{_kid("ps")}} ` | 2 / 2 · expresie Python | Regulă comună | ` …OM AD_Platitori_sub ps WHERE ◇ ORDER BY ps.SubunitId, ps.ID… ` [adechit_copil.py:95](../PYTHON/routes/admin_cli/adechit_copil.py#L95) |
| ` {{_kid("r")}} ` | 1 / 1 · expresie Python | Regulă comună | ` …unitId AND l.IDL=r.IDL WHERE ◇ ORDER BY r.Data, r.IDR ` [adechit_copil.py:161](../PYTHON/routes/admin_cli/adechit_copil.py#L161) |
| ` {{_kid("t")}} ` | 1 / 1 · expresie Python | Regulă comună | ` …nitId AND ps.IDS=t.IDS WHERE ◇ ORDER BY t.Data, t.IDPL ` [adechit_copil.py:134](../PYTHON/routes/admin_cli/adechit_copil.py#L134) |
| ` {{_kid("z")}} ` | 1 / 1 · expresie Python | Regulă comună | ` …unitId AND v.IDV=z.IDV WHERE ◇ ORDER BY l.Anul, l.Luna, z.I… ` [adechit_copil.py:117](../PYTHON/routes/admin_cli/adechit_copil.py#L117) |

## Expresii pe mai multe linii

**M1**

~~~text
{{','.join(accounts.default_account_sql('P', _ACCOUNT[c]) + ' AS ' + c if c in _ACCOUNT else c
                                for c in _COLUMNS)}}
~~~

**M2**

~~~text
{{('SELECT DISTINCT t.{k} AS id, pr.DenumireP AS name, c.Denumire AS holder, {old} AS giver FROM {tb} t ' + _name_join('t') +
           ' LEFT JOIN VC_Clienti c ON c.SubunitId=t.SubunitId AND c.GestiuneId=t.GestiuneId AND c.IDC=t.{h}{oj} '
           'WHERE t.SubunitId=%s AND t.GestiuneId=%s AND t.ExercitiuId=%s AND t.{k} IS NOT NULL AND t.{k}<>0 AND t.Anulat=0').format(
        k=spec['key'], h=spec['holder'], tb=spec['table'], old='co.Denumire' if old else 'NULL',
        oj=' LEFT JOIN VC_Clienti co ON co.SubunitId=t.SubunitId AND co.GestiuneId=t.GestiuneId AND co.IDC=t.IDC_OLD' if old else '')}}
~~~
