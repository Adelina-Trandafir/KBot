# Marcatorii {{…}} din catalogul SQL al aplicațiilor

SLICE-SQ01-07 · Inventar al catalogului JSON

**423 de marcatori distincți, cu 1203 de apariții în 658 de intrări ale catalogului.**

- 1101 apariții în definiții, în câmpurile ` sql.text `, ` sql.template ` și ` sql.procedure_name_template `.
- 102 apariții în variantele de la apel, din ` uses[].transformation.sql_variant.text `.
- Inventarul include numai secvențele scrise cu acolade duble. Marcatorii de bind, precum ` %s `, se află separat în ` parameters `.

Fiecare marcator este redat exact cum apare în catalog. Același nume poate avea semnificații diferite în fișiere diferite. Locurile de mai jos indică definiția din sursă sau locul apelului pentru o variantă. Când un loc are mai multe apariții, numărul este afișat lângă el. [Catalogul JSON](../PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json)

Marcatorii sunt grupați după rolul observat în SQL. Apartenența la aceeași grupă nu înseamnă că expresiile pot fi înlocuite între ele. Pentru o înlocuire concretă, consultă definiția sau apelul din sursă.

## Grupuri

| Grup | Marcatori distincți |
|---|---:|
| [Nume de coloană](#nume-de-coloan%C4%83) | 10 |
| [Chei și coloane de identificare](#chei-%C8%99i-coloane-de-identificare) | 13 |
| [Liste de coloane și proiecții SELECT](#liste-de-coloane-%C8%99i-proiec%C8%9Bii-select) | 27 |
| [Tabele, vederi și alte obiecte SQL](#tabele-vederi-%C8%99i-alte-obiecte-sql) | 34 |
| [Tabele din rapoartele VERCON](#tabele-din-rapoartele-vercon) | 22 |
| [Scheme și baze de date](#scheme-%C8%99i-baze-de-date) | 15 |
| [Aliasuri SQL](#aliasuri-sql) | 4 |
| [Liste de parametri și liste IN](#liste-de-parametri-%C8%99i-liste-in) | 64 |
| [Clauze WHERE și filtre compuse](#clauze-where-%C8%99i-filtre-compuse) | 45 |
| [Contextul de unitate, subunitate și exercițiu](#contextul-de-unitate-subunitate-%C8%99i-exerci%C8%9Biu) | 13 |
| [Filtrarea unităților marcate ca proiect](#filtrarea-unit%C4%83%C8%9Bilor-marcate-ca-proiect) | 2 |
| [Filtrarea recepțiilor șterse](#filtrarea-recep%C8%9Biilor-%C8%99terse) | 3 |
| [Coduri fiscale, conturi și furnizori](#coduri-fiscale-conturi-%C8%99i-furnizori) | 20 |
| [Relații FROM, JOIN și condiții ON](#rela%C8%9Bii-from-join-%C8%99i-condi%C8%9Bii-on) | 17 |
| [Blocarea rândurilor și izolarea tranzacțiilor](#blocarea-r%C3%A2ndurilor-%C8%99i-izolarea-tranzac%C8%9Biilor) | 11 |
| [Ordine, paginare și limite](#ordine-paginare-%C8%99i-limite) | 15 |
| [Atribuiri SQL și liste SET](#atribuiri-sql-%C8%99i-liste-set) | 9 |
| [Valori INSERT și compunerea interogărilor](#valori-insert-%C8%99i-compunerea-interog%C4%83rilor) | 16 |
| [Date calendaristice și filtre pe perioadă](#date-calendaristice-%C8%99i-filtre-pe-perioad%C4%83) | 9 |
| [Câmpuri și calcule de document](#c%C3%A2mpuri-%C8%99i-calcule-de-document) | 28 |
| [Stare, vizibilitate și validare](#stare-vizibilitate-%C8%99i-validare) | 18 |
| [Permisiuni, legături temporare și configurare SQL](#permisiuni-leg%C4%83turi-temporare-%C8%99i-configurare-sql) | 8 |
| [Jurnal și declanșatoare SQL](#jurnal-%C8%99i-declan%C8%99atoare-sql) | 6 |
| [Filtre pentru datele de curățat în VERCON](#filtre-pentru-datele-de-cur%C4%83%C8%9Bat-%C3%AEn-vercon) | 8 |
| [Filtre pe copil în ADECHIT](#filtre-pe-copil-%C3%AEn-adechit) | 6 |

## Nume de coloană

Variantele de limbă și capitalizare sunt alăturate. În catalog apar `{{coloana}}`, `{{column}}` și `{{COLUMN}}`.

### ` {{coloana}} `

Apariții în definiții **11** · în variante **0** · interogări **8**

- AVACONT · ` _folosit ` · ` sql-40ac9419de0c5e2e6a91f5d5 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/configurari/plan_cont/conturi.py:200](../PYTHON/routes/avacont/configurari/plan_cont/conturi.py#L200)
- AVACONT · ` post_cont ` · ` sql-f8701af92fcd53df4e846ce7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/configurari/plan_cont/conturi.py:260](../PYTHON/routes/avacont/configurari/plan_cont/conturi.py#L260)
- AVACONT · ` _sql_lista ` · ` sql-9876ca8afbc34ccd63f4ab66 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/configurari/plan_cont/subunitati.py:57](../PYTHON/routes/avacont/configurari/plan_cont/subunitati.py#L57)
- AVACONT · ` _inregistrat ` · ` sql-937b65f00be43a23acfa678f ` · ` sql.template ` · expresie Python · 2 apariții. [PYTHON/routes/avacont/introducere_date/salarii/documente.py:65](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L65)
- AVACONT · ` _operatii ` · ` sql-f28adcce7c4f073e0a044eb0 ` · ` sql.template ` · expresie Python · 2 apariții. [PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py:172](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L172)
- FOREXE · ` _numara_copiii ` · ` sql-97b1a59f406457600515dc49 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:2414](../PYTHON/routes/forexe/ddf_edit.py#L2414)
- FOREXE · ` _planifica ` · ` sql-cd6fe4c00841e0014cd7fd85 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/forexe/finantare_buget_trim.py:257](../PYTHON/routes/forexe/finantare_buget_trim.py#L257)
- FOREXE · ` _verifica_existenta ` · ` sql-dbf8545e961ece6f431c2c8e ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/forexe/ord_edit.py:1639](../PYTHON/routes/forexe/ord_edit.py#L1639)

### ` {{column}} `

Apariții în definiții **8** · în variante **0** · interogări **8**

- KBotAdmin · ` _blocker ` · ` sql-0f65cf3aeeed5de521b4cdc9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/admin_cli/vercon_bc_delete.py:100](../PYTHON/routes/admin_cli/vercon_bc_delete.py#L100)
- KBotAdmin · ` _holder_header ` · ` sql-753b1ef0a0874a9ccc8139b3 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/vercon_profile.py:32](../PYTHON/routes/admin_cli/vercon_profile.py#L32)
- Servicii comune K-BOT · ` default_account_sql ` · ` sql-1e86ef8cfac2cfb0821366ee ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:250](../PYTHON/utils/partner_accounts.py#L250)
- Servicii comune K-BOT · ` _merge_row_into ` · ` sql-b081e2ee290253df2a9e85ca ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:306](../PYTHON/utils/partner_accounts.py#L306)
- Servicii comune K-BOT · ` _merge_row_into ` · ` sql-9d31ae82feb9cc0b58cdf187 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:314](../PYTHON/utils/partner_accounts.py#L314)
- Servicii comune K-BOT · ` _merge_row_into ` · ` sql-b0ce3a7f8bf7368d0359afac ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:316](../PYTHON/utils/partner_accounts.py#L316)
- VERCON · ` _counter_series ` · ` sql-2dc60f9758497ad812d9a9f8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:125](../PYTHON/routes/vercon/archive.py#L125)
- VERCON · ` _next_id ` · ` sql-829cb7a9c4a2c0a55d912eff ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/oi.py:194](../PYTHON/routes/vercon/oi.py#L194)

### ` {{COLUMN}} `

Apariții în definiții **3** · în variante **0** · interogări **2**

- FOREXE · ` _bump ` · ` sql-2e48b922497691ef22014d54 ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/forexe/print_count.py:77](../PYTHON/routes/forexe/print_count.py#L77)
- FOREXE · ` _bump ` · ` sql-1c5f9503a0ddee99222f4db6 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/print_count.py:80](../PYTHON/routes/forexe/print_count.py#L80)

### ` {{_coloana(fel)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- AVACONT · ` _creeaza_operatiile ` · ` sql-330171d6ceea2d50c53683a9 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/documente.py:238](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L238)
- AVACONT · ` modifica ` · ` sql-4a32eb5c594aeffe7ea30f57 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/documente.py:316](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L316)

### ` {{coloana_cod_client}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` get_facturi_plati_context ` · ` sql-6b84c94d277e9810571602e2 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/facturi_plati.py:93](../PYTHON/routes/avacont/introducere_date/operatii/facturi_plati.py#L93)

### ` {{_q(col)}} `

Apariții în definiții **10** · în variante **0** · interogări **5**

- KBotAdmin · ` _verify ` · ` sql-d82669236d70af2e5ac2e7e9 ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/admin_demo.py:331](../PYTHON/routes/admin_cli/admin_demo.py#L331)
- KBotAdmin · ` _links ` · ` sql-efb53254df42aecd84b063b4 ` · ` sql.template ` · expresie Python · 3 apariții. [PYTHON/routes/admin_cli/clasificatii_dubluri.py:72](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L72)
- KBotAdmin · ` _held ` · ` sql-25042f6f49808f348faeddd6 ` · ` sql.template ` · formatare Python cu % · 3 apariții. [PYTHON/routes/admin_cli/unitati_proiect.py:175](../PYTHON/routes/admin_cli/unitati_proiect.py#L175)
- KBotAdmin · ` _move ` · ` sql-19a4c9ea83b3ebee53565eb9 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:365](../PYTHON/routes/admin_cli/unitati_proiect.py#L365)
- KBotAdmin · ` _move ` · ` sql-d61a3a91947776a2547f2290 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:368](../PYTHON/routes/admin_cli/unitati_proiect.py#L368)

### ` {{_q(columns[0])}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _dump ` · ` sql-aa1be91a015dc1a4c04a0848 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/admin_cli/vercon_profile.py:70](../PYTHON/routes/admin_cli/vercon_profile.py#L70)

### ` {{_quote(column)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` Dependencies.usage ` · ` sql-567c2f93ee367ee59605189b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/dependente.py:77](../PYTHON/utils/dependente.py#L77)

### ` {{k_column}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KbotMobil · ` read_commitment_names ` · ` sql-d6ae7db7e0b058e5b6184ddc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/KbotMobil/card_details.py:27](../PYTHON/KbotMobil/card_details.py#L27)

### ` {{p_columns[0]}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- AVACONT · ` _insert ` · ` sql-f393d234916b38146bd348ed ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L141)

## Chei și coloane de identificare

### ` {{cheie}} `

Apariții în definiții **6** · în variante **0** · interogări **6**

- FOREXE · ` _exista_deja ` · ` sql-db30a3a016fee384de9ed80e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/capturi.py:152](../PYTHON/routes/forexe/capturi.py#L152)
- FOREXE · ` _sterge_absentii ` · ` sql-8eee2bd5ab5de38a72f1586e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:1886](../PYTHON/routes/forexe/ddf_edit.py#L1886)
- FOREXE · ` _sterge_absentii ` · ` sql-b33a0ab80bcfd0b12fc1cd62 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:1892](../PYTHON/routes/forexe/ddf_edit.py#L1892)
- FOREXE · ` _avanseaza_contorul ` · ` sql-8f359126adc5d24e55259441 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/marcaj.py:145](../PYTHON/routes/forexe/marcaj.py#L145)
- FOREXE · ` id_marcaj_utilizabil ` · ` sql-8abc180f27d7bba935c70e10 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/marcaj.py:269](../PYTHON/routes/forexe/marcaj.py#L269)
- FOREXE · ` _sterge_absentii ` · ` sql-41ef84603bb9877a2bb3b23a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ord_edit.py:1765](../PYTHON/routes/forexe/ord_edit.py#L1765)

### ` {{key}} `

Apariții în definiții **26** · în variante **11** · interogări **21**

- ADECHIT · ` Repository.get ` · ` sql-175ac25e96c7b894cea0ff88 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:137](../PYTHON/routes/adechit/repository.py#L137)
- ADECHIT · ` Repository.update ` · ` sql-2610ad8234eb5784974fc852 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:152](../PYTHON/routes/adechit/repository.py#L152)
- ADECHIT · ` Repository.delete ` · ` sql-dfa9b979ac40a9f4827231ea ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:160](../PYTHON/routes/adechit/repository.py#L160)
- KBotAdmin · ` _register_condition ` · ` sql-b9261200986f183cd0a34294 ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/vercon_oi_golire.py:141](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L141)
- KBotAdmin · ` _blockers ` · ` sql-74b4c6b4871e3c0a54307ad2 ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/vercon_oi_golire.py:232](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L232)
- KBotAdmin · ` _oi_checks ` · ` sql-19a19068971a45254a5d1d43 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_profile.py:109](../PYTHON/routes/admin_cli/vercon_profile.py#L109)
- KBotAdmin · ` _load ` · ` sql-990bd55d073ffa5c3269785c ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 4 apariții. [PYTHON/routes/admin_cli/vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)
- KBotAdmin · ` repair ` · ` sql-1788192569ed1d9ffe076979 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 3 apariții. [PYTHON/routes/admin_cli/vercon_storno_prices.py:193](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L193)
- KBotAdmin · ` repair ` · ` sql-8261157d4cfbdfbdab3c3ef1 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:220](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L220)
- VERCON · ` _counter_series ` · ` sql-2dc60f9758497ad812d9a9f8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:125](../PYTHON/routes/vercon/archive.py#L125)
- VERCON · ` require_independent ` · ` sql-6230e344424d2e9da3cbb57a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_links.py:49](../PYTHON/routes/vercon/bu_links.py#L49)
- VERCON · ` load ` · ` sql-1ad6f486984abc37a9c354b7 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/depreciation_source.py:41](../PYTHON/routes/vercon/depreciation_source.py#L41)
- VERCON · ` _document_variants ` · ` sql-07ae5636c8a4f95b28468b9c ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/documents.py:433](../PYTHON/routes/vercon/documents.py#L433)
- VERCON · ` used_products ` · ` sql-f542816a607e01e4b2d05af3 ` · ` sql.template ` · formatare Python cu .format() · 2 apariții. [PYTHON/routes/vercon/nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)
- VERCON · ` _series ` · ` sql-14490509c37be2e67b5dc7d9 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/number_change.py:55](../PYTHON/routes/vercon/number_change.py#L55)
- VERCON · ` _series ` · ` sql-a891afd4e9c3cafd04990d46 ` · ` sql.template ` · formatare Python cu .format() · 4 apariții. [PYTHON/routes/vercon/number_change.py:62](../PYTHON/routes/vercon/number_change.py#L62)
- VERCON · ` events ` · ` sql-9298399090d1c5d55d0fc11d ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 2 apariții. [PYTHON/routes/vercon/oi_custody.py:111](../PYTHON/routes/vercon/oi_custody.py#L111)
- VERCON · ` _lines ` · ` sql-f00b6c2bbd24679fecb1521e ` · ` sql.template ` · formatare Python cu .format() · 2 apariții. [PYTHON/routes/vercon/oi_register_repair.py:44](../PYTHON/routes/vercon/oi_register_repair.py#L44)
- VERCON · ` movement_statements ` · ` sql-e2b18c566d4bb0e8a33725e1 ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/vercon/report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format() · 3 apariții. [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)
- VERCON · ` custody ` · ` sql-d7c0f0ac524b94939899ed1f ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:78](../PYTHON/routes/vercon/stock_source.py#L78)

### ` {{cheie_col}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- FOREXE · ` _record_signatures ` · ` sql-7426f506f18fadec420179c8 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:297](../PYTHON/routes/forexe/pdf.py#L297)
- FOREXE · ` _record_signatures ` · ` sql-aaf5fe496d7b9ee03fc5319c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:304](../PYTHON/routes/forexe/pdf.py#L304)

### ` {{key_col}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- FOREXE · ` _bump ` · ` sql-2e48b922497691ef22014d54 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/print_count.py:77](../PYTHON/routes/forexe/print_count.py#L77)
- FOREXE · ` _bump ` · ` sql-1c5f9503a0ddee99222f4db6 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/print_count.py:80](../PYTHON/routes/forexe/print_count.py#L80)
- FOREXE · ` _exists ` · ` sql-7c8777e93a91074004d9e2af ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/print_count.py:86](../PYTHON/routes/forexe/print_count.py#L86)

### ` {{key_column}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` build_select ` · ` sql-db07a8dcd1f482be266e214e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/angajament_dump.py:175](../PYTHON/routes/forexe/angajament_dump.py#L175)

### ` {{id_col}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` _exista_deja ` · ` sql-db30a3a016fee384de9ed80e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/capturi.py:152](../PYTHON/routes/forexe/capturi.py#L152)

### ` {{pk}} `

Apariții în definiții **4** · în variante **0** · interogări **3**

- VERCON · ` latest ` · ` sql-a0998d9982c785c5558dd2ac ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/document_order.py:17](../PYTHON/routes/vercon/document_order.py#L17)
- VERCON · ` number_neighbours ` · ` sql-9b63599522e30e54df47b89a ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/vercon/document_order.py:45](../PYTHON/routes/vercon/document_order.py#L45)
- VERCON · ` _mark_cancelled ` · ` sql-86b7bf755add5b347e580e85 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/documents.py:394](../PYTHON/routes/vercon/documents.py#L394)

### ` {{t.key}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` problem_sql ` · ` sql-a2d6e8e3229903782bd889e8 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157)

### ` {{SCHEMA[table]["key"]}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- ADECHIT · ` Repository.rows ` · ` sql-5660248b5d9ee06b565b497b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:80](../PYTHON/routes/adechit/repository.py#L80)

### ` {{spec['cheie']}} `

Apariții în definiții **6** · în variante **0** · interogări **6**

- FOREXE · ` _parinte_exista ` · ` sql-a3fdb256ae25d2dbe10541a4 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:152](../PYTHON/routes/forexe/pdf.py#L152)
- FOREXE · ` _sha_curent ` · ` sql-a0d20b53c7477bdb2b07898d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:159](../PYTHON/routes/forexe/pdf.py#L159)
- FOREXE · ` _descarca ` · ` sql-ee0254fabce3bfd59aa717dc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:447](../PYTHON/routes/forexe/pdf.py#L447)
- FOREXE · ` _incarca ` · ` sql-eb534185422b8ec545d7a827 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:581](../PYTHON/routes/forexe/pdf.py#L581)
- FOREXE · ` _incarca ` · ` sql-1926d42f89877fe23982d1a1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:599](../PYTHON/routes/forexe/pdf.py#L599)
- FOREXE · ` _incarca ` · ` sql-6250dcbde4d80e0bc7ce149e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:614](../PYTHON/routes/forexe/pdf.py#L614)

### ` {{spec['key']}} `

Apariții în definiții **1** · în variante **12** · interogări **6**

- VERCON · ` _plan ` · ` sql-3318b85c54b411a8e550dd8a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:75](../PYTHON/routes/vercon/archive.py#L75)
- VERCON · ` statement ` · ` sql-09c20ea0b474337c19dc7394 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 4 apariții. [PYTHON/routes/vercon/oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40)
- VERCON · ` check ` · ` sql-a8ae5ba7cdfbca7084f8f81a ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_number.py:9](../PYTHON/routes/vercon/oi_number.py#L9)
- VERCON · ` list_documents ` · ` sql-74b52cf86b431a1f57129405 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 5 apariții. [PYTHON/routes/vercon/oi.py:50](../PYTHON/routes/vercon/oi.py#L50)
- VERCON · ` _rows ` · ` sql-9dd634d6f02007437051afff ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:65](../PYTHON/routes/vercon/oi.py#L65)
- VERCON · ` cancel ` · ` sql-b9d9a41406889aa0532a8ca5 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:509](../PYTHON/routes/vercon/oi.py#L509)

### ` {{SPEC[family]['key']}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- VERCON · ` _load ` · ` sql-96f9d0fb354f4138737538ea ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:348](../PYTHON/routes/vercon/oi.py#L348)

### ` {{spec['parinte']}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- FOREXE · ` _parinte_exista ` · ` sql-a3fdb256ae25d2dbe10541a4 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:152](../PYTHON/routes/forexe/pdf.py#L152)
- FOREXE · ` _incarca ` · ` sql-6250dcbde4d80e0bc7ce149e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:614](../PYTHON/routes/forexe/pdf.py#L614)

## Liste de coloane și proiecții SELECT

### ` {{cols}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` ScopedRepository.select ` · ` sql-c25e0c047b9a8b47fdf9d3d8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:52](../PYTHON/routes/vercon/repository.py#L52)

### ` {{columns}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` furnizor_save ` · ` sql-8d5f0ce8ad9e214debb033d7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:53](../PYTHON/routes/efactura/facturi_store.py#L53)

### ` {{_COLUMNS}} `

Apariții în definiții **7** · în variante **0** · interogări **7**

- Servicii comune K-BOT · ` find ` · ` sql-53972dc3a9c22880d973feab ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:63](../PYTHON/utils/furnizori.py#L63)
- Servicii comune K-BOT · ` by_id ` · ` sql-2c6f10236f4791a78deb9328 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:105](../PYTHON/utils/furnizori.py#L105)
- Servicii comune K-BOT · ` all_suppliers ` · ` sql-1abdd6811e78d75ee362e79a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:112](../PYTHON/utils/furnizori.py#L112)
- Servicii comune K-BOT · ` AccountBook.__init__ ` · ` sql-b4df2f9fc298c4767f69168b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:176](../PYTHON/utils/partner_accounts.py#L176)
- Servicii comune K-BOT · nivel de modul · ` sql-242257ea01dafe07ca2b6c01 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:210](../PYTHON/utils/partner_accounts.py#L210)
- Servicii comune K-BOT · ` accounts_of_supplier ` · ` sql-e58a7ec05171d408c911dbce ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:225](../PYTHON/utils/partner_accounts.py#L225)
- Servicii comune K-BOT · ` _owned ` · ` sql-0bfad494482a1ff23076904a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:260](../PYTHON/utils/partner_accounts.py#L260)

### ` {{_select_list(columns)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _page ` · ` sql-e1cd52678d9901c055fe8b4d ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333)

### ` {{', '.join(_ROW_KEYS)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` calculate ` · ` sql-74ed37c948e56f568cb0f833 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/burse_stat/stat.py:108](../PYTHON/routes/avacont/introducere_date/burse_stat/stat.py#L108)

### `` {{', '.join('`%s`' % c for c in names)}} ``

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` ScopedRepository.insert ` · ` sql-c12e132a334f66d7a871a0ad ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:62](../PYTHON/routes/vercon/repository.py#L62)

### ` {{', '.join(COLUMNS)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _write ` · ` sql-7c3c4b2d61dd6d419c4ea8ea ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py:143](../PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py#L143)

### ` {{', '.join(names)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` client_insert ` · ` sql-7ab38c4f0f3de1dbfe16a78c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:118](../PYTHON/routes/efactura/facturi_store.py#L118)

### ` {{','.join(accounts.default_account_sql('P', _ACCOUNT[c]) + ' AS ' + c if c in _ACCOUNT else c … `

~~~text
{{','.join(accounts.default_account_sql('P', _ACCOUNT[c]) + ' AS ' + c if c in _ACCOUNT else c
                                for c in _COLUMNS)}}
~~~

Apariții în definiții **4** · în variante **0** · interogări **4**

- VERCON · nivel de modul · ` sql-1c17dba4efbf59d12c513393 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/partners.py:27](../PYTHON/routes/vercon/partners.py#L27)
- VERCON · ` _one ` · ` sql-a4befbc6083694969bf5c6e0 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/partners.py:74](../PYTHON/routes/vercon/partners.py#L74)
- VERCON · ` register.partner_list ` · ` sql-96ee93560507d7d52dde7701 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/partners.py:132](../PYTHON/routes/vercon/partners.py#L132)
- VERCON · ` _row_of ` · ` sql-097324ff51218abb75a3ef88 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_create.py:70](../PYTHON/routes/vercon/supplier_create.py#L70)

### `` {{','.join(f'`{k}`' for k in keys)}} ``

Apariții în definiții **1** · în variante **0** · interogări **1**

- ADECHIT · ` Repository.insert ` · ` sql-55ba3f2bf7043e8687f66ce4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/repository.py:144](../PYTHON/routes/adechit/repository.py#L144)

### ` {{", ".join(_COLOANE)}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- FOREXE · ` post_sumar_versiune ` · ` sql-14167baa8b484d7fbd828e0b ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/sumar_angajamente_versiuni.py:235](../PYTHON/routes/forexe/sumar_angajamente_versiuni.py#L235)
- FOREXE · ` post_sumar_versiune ` · ` sql-262b51165a8a7769ce7a7b2d ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/sumar_angajamente_versiuni.py:250](../PYTHON/routes/forexe/sumar_angajamente_versiuni.py#L250)
- FOREXE · ` get_sumar_versiune ` · ` sql-f730841527e0585eb8904b14 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/sumar_angajamente_versiuni.py:303](../PYTHON/routes/forexe/sumar_angajamente_versiuni.py#L303)

### ` {{", ".join(_q(c) for c in pk)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _order_by ` · ` sql-f79cc56b07af750f36f19078 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/admin_dbview.py:236](../PYTHON/routes/admin_cli/admin_dbview.py#L236)

### ` {{", ".join(_q(c["name"]) for c in cols)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` cmd_demo_clone ` · ` sql-2858e4dd98ace07d7814445a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:285](../PYTHON/routes/admin_cli/admin_demo.py#L285)

### ` {{", ".join(CLIENT_COLUMNS)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- e-Factura · ` clienti_list ` · ` sql-65d0d9d39e6e2da71586c8a1 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/facturi_store.py:100](../PYTHON/routes/efactura/facturi_store.py#L100)
- e-Factura · ` client_get ` · ` sql-85759e91a0f7d45e9158a968 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/facturi_store.py:112](../PYTHON/routes/efactura/facturi_store.py#L112)

### ` {{", ".join(coloane)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` post_finantare_buget_trim ` · ` sql-9e36377ec2432b8a0bef60b5 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/forexe/finantare_buget_trim.py:356](../PYTHON/routes/forexe/finantare_buget_trim.py#L356)

### ` {{", ".join(COLUMNS)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- e-Factura · nivel de modul · ` sql-1b88eb2e321ab63eacf38fa8 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/token_store.py:36](../PYTHON/routes/efactura/token_store.py#L36)
- e-Factura · ` read_row ` · ` sql-5cc6da5fd5d669c6be66a517 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/token_store.py:94](../PYTHON/routes/efactura/token_store.py#L94)

### ` {{", ".join(exprs)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` cmd_demo_clone ` · ` sql-2858e4dd98ace07d7814445a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:285](../PYTHON/routes/admin_cli/admin_demo.py#L285)

### `` {{", ".join(f"`{c}`" for c in entry["pk"])}} ``

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` build_select ` · ` sql-45e73b3f2f739316a3602134 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/angajament_dump.py:174](../PYTHON/routes/forexe/angajament_dump.py#L174)

### ` {{", ".join(FURNIZOR_COLUMNS)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` furnizor_get ` · ` sql-e508e9629e3bf84351baa2f1 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/facturi_store.py:43](../PYTHON/routes/efactura/facturi_store.py#L43)

### ` {{", ".join(LINIE_COLUMNS)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` linii_get ` · ` sql-3c7f02686a61e44fcdfe38db ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/facturi_store.py:167](../PYTHON/routes/efactura/facturi_store.py#L167)

### ` {{",".join(_q(c) for c in pick)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _identity ` · ` sql-1bfa86c5f4818af1f96ac465 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:139](../PYTHON/routes/admin_cli/angajament_stergere.py#L139)

### ` {{campuri_autor}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KbotMobil · ` citeste_metadate ` · ` sql-3d5ab85829dd68c30b5df8f9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/KbotMobil/authors.py:41](../PYTHON/KbotMobil/authors.py#L41)

### ` {{names}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- AVACONT · ` _insert ` · ` sql-f393d234916b38146bd348ed ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L141)
- Servicii comune K-BOT · ` converted_sql ` · ` sql-cd76c4c80ef0af3e4762e9ae ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:182](../PYTHON/utils/clsf_pair.py#L182)

### ` {{select}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- e-Factura · ` lista ` · ` sql-0c4203fa4ccb24c317b1dcb1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/primite.py:163](../PYTHON/routes/efactura/primite.py#L163)
- KBotAdmin · ` cmd_db_cell ` · ` sql-9950be9410745890c814d5c0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:532](../PYTHON/routes/admin_cli/admin_dbview.py#L532)
- KBotAdmin · ` _dump ` · ` sql-aa1be91a015dc1a4c04a0848 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/admin_cli/vercon_profile.py:70](../PYTHON/routes/admin_cli/vercon_profile.py#L70)

### ` {{q}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- KBotAdmin · ` cmd_db_distinct ` · ` sql-f313168ca980b012e61fcdc0 ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/admin_dbview.py:485](../PYTHON/routes/admin_cli/admin_dbview.py#L485)

### ` {{ord_fields_signed_sql("o")}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- FOREXE · nivel de modul · ` sql-99dbe062ac5d90ae2c06adcd ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/ddf_director.py:72](../PYTHON/routes/forexe/ddf_director.py#L72)
- FOREXE · ` _ords_with_fields_signed ` · ` sql-42efffe7ee9e59ba3dd91660 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/ddf_flux_core.py:303](../PYTHON/routes/forexe/ddf_flux_core.py#L303)

### ` {{_FACTURA_SELECT}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- e-Factura · ` facturi_list ` · ` sql-52bd24ce6cdb7c29e19a2392 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:145](../PYTHON/routes/efactura/facturi_store.py#L145)
- e-Factura · ` factura_get ` · ` sql-924264b15bf2383b74305456 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:161](../PYTHON/routes/efactura/facturi_store.py#L161)

## Tabele, vederi și alte obiecte SQL

### ` {{tabel}} `

Apariții în definiții **12** · în variante **0** · interogări **12**

- AVACONT · ` _folosit ` · ` sql-40ac9419de0c5e2e6a91f5d5 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/configurari/plan_cont/conturi.py:200](../PYTHON/routes/avacont/configurari/plan_cont/conturi.py#L200)
- AVACONT · ` post_cont ` · ` sql-f8701af92fcd53df4e846ce7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/configurari/plan_cont/conturi.py:260](../PYTHON/routes/avacont/configurari/plan_cont/conturi.py#L260)
- AVACONT · ` _scade ` · ` sql-215cac05bcb3734ee8ffef76 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py:78](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L78)
- AVACONT · ` _scade ` · ` sql-aa98d79e3f81f61b7507705b ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py:81](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L81)
- AVACONT · ` detalii ` · ` sql-f8eef4f8f5402008ab91f4cb ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:122](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L122)
- AVACONT · ` scrie_linii ` · ` sql-c8f92de1a339a5afb82fe06c ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:231](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L231)
- AVACONT · ` scrie_linii ` · ` sql-c97728feba321af057da8765 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:234](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L234)
- AVACONT · ` scrie_linii ` · ` sql-3bd2ae98bd3c2f3599d2c005 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:236](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L236)
- AVACONT · ` _muta_operatia ` · ` sql-bbdf2b966887493f41210de4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py:95](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py#L95)
- AVACONT · ` _muta_operatia ` · ` sql-89737f4921e2ac3c05f390df ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py:98](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py#L98)
- AVACONT · ` creeaza_operatie ` · ` sql-9461c618bbfbe65c2d968c2b ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_scriere.py:92](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_scriere.py#L92)
- AVACONT · ` _sold_partener ` · ` sql-7d80eed7812cd1afbce748d4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/modificare_date/operatii/lista.py:126](../PYTHON/routes/avacont/modificare_date/operatii/lista.py#L126)

### ` {{tabela}} `

Apariții în definiții **14** · în variante **0** · interogări **14**

- FOREXE · ` _exista_deja ` · ` sql-db30a3a016fee384de9ed80e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/capturi.py:152](../PYTHON/routes/forexe/capturi.py#L152)
- FOREXE · ` _sterge_absentii ` · ` sql-8eee2bd5ab5de38a72f1586e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:1886](../PYTHON/routes/forexe/ddf_edit.py#L1886)
- FOREXE · ` _sterge_absentii ` · ` sql-b33a0ab80bcfd0b12fc1cd62 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:1892](../PYTHON/routes/forexe/ddf_edit.py#L1892)
- FOREXE · ` _numara_copiii ` · ` sql-97b1a59f406457600515dc49 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:2414](../PYTHON/routes/forexe/ddf_edit.py#L2414)
- FOREXE · ` _schimba_codul ` · ` sql-2cd52db87a95ba3bbbe822c3 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_trimitere.py:230](../PYTHON/routes/forexe/ddf_trimitere.py#L230)
- FOREXE · ` _schimba_codul_randului ` · ` sql-7531020550539a315e924c21 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_trimitere.py:253](../PYTHON/routes/forexe/ddf_trimitere.py#L253)
- FOREXE · ` _planifica ` · ` sql-cd6fe4c00841e0014cd7fd85 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/forexe/finantare_buget_trim.py:257](../PYTHON/routes/forexe/finantare_buget_trim.py#L257)
- FOREXE · ` post_finantare_buget_trim ` · ` sql-9e36377ec2432b8a0bef60b5 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/forexe/finantare_buget_trim.py:356](../PYTHON/routes/forexe/finantare_buget_trim.py#L356)
- FOREXE · ` post_finantare_buget_trim ` · ` sql-2b28c40252d7e90d45ffc0f3 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/forexe/finantare_buget_trim.py:359](../PYTHON/routes/forexe/finantare_buget_trim.py#L359)
- FOREXE · ` _avanseaza_contorul ` · ` sql-8f359126adc5d24e55259441 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/marcaj.py:145](../PYTHON/routes/forexe/marcaj.py#L145)
- FOREXE · ` id_marcaj_utilizabil ` · ` sql-8abc180f27d7bba935c70e10 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/marcaj.py:269](../PYTHON/routes/forexe/marcaj.py#L269)
- FOREXE · ` _verifica_existenta ` · ` sql-dbf8545e961ece6f431c2c8e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ord_edit.py:1639](../PYTHON/routes/forexe/ord_edit.py#L1639)
- FOREXE · ` _sterge_absentii ` · ` sql-41ef84603bb9877a2bb3b23a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ord_edit.py:1765](../PYTHON/routes/forexe/ord_edit.py#L1765)
- FOREXE · ` _sterge_absentii ` · ` sql-094121154a10206a790a117f ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ord_edit.py:1768](../PYTHON/routes/forexe/ord_edit.py#L1768)

### ` {{table}} `

Apariții în definiții **49** · în variante **5** · interogări **54**

- ADECHIT · ` Repository.rows ` · ` sql-5660248b5d9ee06b565b497b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:80](../PYTHON/routes/adechit/repository.py#L80)
- ADECHIT · ` Repository.situation_data ` · ` sql-2bb193e02ed1824e337ff9fc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:112](../PYTHON/routes/adechit/repository.py#L112)
- ADECHIT · ` Repository.ledger_rows ` · ` sql-2214e730dc31a90b86a2f5de ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:126](../PYTHON/routes/adechit/repository.py#L126)
- ADECHIT · ` Repository.get ` · ` sql-175ac25e96c7b894cea0ff88 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:137](../PYTHON/routes/adechit/repository.py#L137)
- ADECHIT · ` Repository.insert ` · ` sql-55ba3f2bf7043e8687f66ce4 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:144](../PYTHON/routes/adechit/repository.py#L144)
- ADECHIT · ` Repository.update ` · ` sql-2610ad8234eb5784974fc852 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:152](../PYTHON/routes/adechit/repository.py#L152)
- ADECHIT · ` Repository.delete ` · ` sql-dfa9b979ac40a9f4827231ea ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:160](../PYTHON/routes/adechit/repository.py#L160)
- ADECHIT / Portalul părinților · ` child_data ` · ` sql-4a5bfdd8a80a16a5a9b6fb35 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/parent_statement.py:34](../PYTHON/routes/adechit/parent_statement.py#L34)
- FOREXE · ` build_select ` · ` sql-db07a8dcd1f482be266e214e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/angajament_dump.py:175](../PYTHON/routes/forexe/angajament_dump.py#L175)
- FOREXE · ` _bump ` · ` sql-2e48b922497691ef22014d54 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/print_count.py:77](../PYTHON/routes/forexe/print_count.py#L77)
- FOREXE · ` _bump ` · ` sql-1c5f9503a0ddee99222f4db6 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/print_count.py:80](../PYTHON/routes/forexe/print_count.py#L80)
- FOREXE · ` _exists ` · ` sql-7c8777e93a91074004d9e2af ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/print_count.py:86](../PYTHON/routes/forexe/print_count.py#L86)
- KBotAdmin · ` repair ` · ` sql-9c2dbf832e6d346fb4bc662c ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/clasificatii_dubluri.py:209](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L209)
- KBotAdmin · ` repair ` · ` sql-b45f814e752bb9799fffb036 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/clasificatii_dubluri.py:211](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L211)
- KBotAdmin · ` _count ` · ` sql-c7ddad8a7ae13653abcc1438 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:187](../PYTHON/routes/admin_cli/ddf_headers.py#L187)
- KBotAdmin · ` _rev_attached ` · ` sql-efaa8ff1e7c8b06f9fca1b4c ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:260](../PYTHON/routes/admin_cli/ddf_headers.py#L260)
- KBotAdmin · ` repair ` · ` sql-1470b970a8943c847a75b65a ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:472](../PYTHON/routes/admin_cli/ddf_headers.py#L472)
- KBotAdmin · ` repair ` · ` sql-2e34c4ea0f1f33d90d417707 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:494](../PYTHON/routes/admin_cli/ddf_headers.py#L494)
- KBotAdmin · ` _blocker ` · ` sql-0f65cf3aeeed5de521b4cdc9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/admin_cli/vercon_bc_delete.py:100](../PYTHON/routes/admin_cli/vercon_bc_delete.py#L100)
- KBotAdmin · ` _register_condition ` · ` sql-b9261200986f183cd0a34294 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/vercon_oi_golire.py:141](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L141)
- KBotAdmin · ` _blockers ` · ` sql-74b4c6b4871e3c0a54307ad2 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/vercon_oi_golire.py:232](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L232)
- KBotAdmin · ` _reset_counters.empty ` · ` sql-ffbaaaee7ebceba27c299175 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:299](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L299)
- KBotAdmin · ` _load ` · ` sql-990bd55d073ffa5c3269785c ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)
- KBotAdmin · ` repair ` · ` sql-1788192569ed1d9ffe076979 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:193](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L193)
- Portal K-BOT · ` check_references ` · ` sql-48794f4975c635834a2cba5b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare_drepturi.py:68](../PYTHON/routes/inregistrare/provizionare_drepturi.py#L68)
- Servicii comune K-BOT · ` _data_rows ` · ` sql-45651785020a6dcec6adba20 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/setari.py:67](../PYTHON/routes/setari.py#L67)
- VERCON · ` _counter_series ` · ` sql-2dc60f9758497ad812d9a9f8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:125](../PYTHON/routes/vercon/archive.py#L125)
- VERCON · ` purge ` · ` sql-103841578050d90caff8ee89 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:197](../PYTHON/routes/vercon/archive.py#L197)
- VERCON · ` purge ` · ` sql-154a5a2f0ed11ae269e7280a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:203](../PYTHON/routes/vercon/archive.py#L203)
- VERCON · ` load ` · ` sql-1ad6f486984abc37a9c354b7 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/depreciation_source.py:41](../PYTHON/routes/vercon/depreciation_source.py#L41)
- VERCON · ` load ` · ` sql-07c397ca7bc03a91bd8e6521 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/depreciation_source.py:49](../PYTHON/routes/vercon/depreciation_source.py#L49)
- VERCON · ` latest ` · ` sql-a0998d9982c785c5558dd2ac ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/document_order.py:17](../PYTHON/routes/vercon/document_order.py#L17)
- VERCON · ` number_neighbours ` · ` sql-9b63599522e30e54df47b89a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/document_order.py:45](../PYTHON/routes/vercon/document_order.py#L45)
- VERCON · ` get_document ` · ` sql-991d0e1671b82345cf266016 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/documents.py:222](../PYTHON/routes/vercon/documents.py#L222)
- VERCON · ` _mark_cancelled ` · ` sql-86b7bf755add5b347e580e85 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/documents.py:394](../PYTHON/routes/vercon/documents.py#L394)
- VERCON · ` _document_variants ` · ` sql-07ae5636c8a4f95b28468b9c ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/documents.py:433](../PYTHON/routes/vercon/documents.py#L433)
- VERCON · ` nir_lines ` · ` sql-305159b985c29e295c337bdd ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_association.py:97](../PYTHON/routes/vercon/efactura_association.py#L97)
- VERCON · ` get_document ` · ` sql-b28100f9e0253e462f1c8cbd ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/lista.py:57](../PYTHON/routes/vercon/lista.py#L57)
- VERCON · ` used_products ` · ` sql-0202ef95742a81c0a4160a5d ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/nomenclator_products.py:27](../PYTHON/routes/vercon/nomenclator_products.py#L27)
- VERCON · ` blocked_ids ` · ` sql-6702a68b4329ab2e2eca8fea ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/nomenclator_usage.py:14](../PYTHON/routes/vercon/nomenclator_usage.py#L14)
- VERCON · ` blocked_ids ` · ` sql-ec098c900a5a5024fd50a119 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/nomenclator_usage.py:23](../PYTHON/routes/vercon/nomenclator_usage.py#L23)
- VERCON · ` _series ` · ` sql-14490509c37be2e67b5dc7d9 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/number_change.py:55](../PYTHON/routes/vercon/number_change.py#L55)
- VERCON · ` _series ` · ` sql-a891afd4e9c3cafd04990d46 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/number_change.py:62](../PYTHON/routes/vercon/number_change.py#L62)
- VERCON · ` line_accounts ` · ` sql-3ae13d25400c7d8a9e2c51e2 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_accounts.py:125](../PYTHON/routes/vercon/oi_accounts.py#L125)
- VERCON · ` events ` · ` sql-9298399090d1c5d55d0fc11d ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_custody.py:111](../PYTHON/routes/vercon/oi_custody.py#L111)
- VERCON · ` _lines ` · ` sql-f00b6c2bbd24679fecb1521e ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/oi_register_repair.py:44](../PYTHON/routes/vercon/oi_register_repair.py#L44)
- VERCON · ` _next_id ` · ` sql-829cb7a9c4a2c0a55d912eff ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/oi.py:194](../PYTHON/routes/vercon/oi.py#L194)
- VERCON · ` annotate ` · ` sql-fa4d8db97d612638bbe1e3c7 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_mf_edit.py:27](../PYTHON/routes/vercon/receipt_mf_edit.py#L27)
- VERCON · ` execute.scoped ` · ` sql-9cdc578127389b3064f99283 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/report_query.py:101](../PYTHON/routes/vercon/report_query.py#L101)
- VERCON · ` ScopedRepository.select ` · ` sql-c25e0c047b9a8b47fdf9d3d8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:52](../PYTHON/routes/vercon/repository.py#L52)
- VERCON · ` ScopedRepository.insert ` · ` sql-c12e132a334f66d7a871a0ad ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:62](../PYTHON/routes/vercon/repository.py#L62)
- VERCON · ` ScopedRepository.update ` · ` sql-6917959040f7facc4bd5ff59 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:76](../PYTHON/routes/vercon/repository.py#L76)
- VERCON · ` ScopedRepository.delete ` · ` sql-1c76a3dac7b06a7476e938ec ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:84](../PYTHON/routes/vercon/repository.py#L84)
- VERCON · ` custody ` · ` sql-d7c0f0ac524b94939899ed1f ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:78](../PYTHON/routes/vercon/stock_source.py#L78)

### ` {{TABLE}} `

Apariții în definiții **33** · în variante **0** · interogări **32**

- Servicii comune K-BOT · ` find ` · ` sql-53972dc3a9c22880d973feab ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:63](../PYTHON/utils/furnizori.py#L63)
- Servicii comune K-BOT · ` id_of ` · ` sql-5b474ee081b50eadff41992c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:78](../PYTHON/utils/furnizori.py#L78)
- Servicii comune K-BOT · ` id_in_unit ` · ` sql-f0f03b8594cbc411a3129a1e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:92](../PYTHON/utils/furnizori.py#L92)
- Servicii comune K-BOT · ` by_id ` · ` sql-2c6f10236f4791a78deb9328 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:105](../PYTHON/utils/furnizori.py#L105)
- Servicii comune K-BOT · ` all_suppliers ` · ` sql-1abdd6811e78d75ee362e79a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:112](../PYTHON/utils/furnizori.py#L112)
- Servicii comune K-BOT · ` _insert ` · ` sql-34ee4007be24d699126ca3ad ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:136](../PYTHON/utils/furnizori.py#L136)
- Servicii comune K-BOT · ` write_from_answer ` · ` sql-457593005be4f0cbebb64ea1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:149](../PYTHON/utils/furnizori.py#L149)
- Servicii comune K-BOT · ` synchronize ` · ` sql-fb16d6d8d1ca059e903823f2 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:197](../PYTHON/utils/furnizori.py#L197)
- Servicii comune K-BOT · ` AccountBook.__init__ ` · ` sql-b4df2f9fc298c4767f69168b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:176](../PYTHON/utils/partner_accounts.py#L176)
- Servicii comune K-BOT · nivel de modul · ` sql-242257ea01dafe07ca2b6c01 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:210](../PYTHON/utils/partner_accounts.py#L210)
- Servicii comune K-BOT · ` accounts_of_supplier ` · ` sql-e58a7ec05171d408c911dbce ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:225](../PYTHON/utils/partner_accounts.py#L225)
- Servicii comune K-BOT · ` default_account_sql ` · ` sql-1e86ef8cfac2cfb0821366ee ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/utils/partner_accounts.py:250](../PYTHON/utils/partner_accounts.py#L250)
- Servicii comune K-BOT · ` _owned ` · ` sql-0bfad494482a1ff23076904a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:260](../PYTHON/utils/partner_accounts.py#L260)
- Servicii comune K-BOT · ` _insert ` · ` sql-91e027c4b0e8525cc93fc864 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:265](../PYTHON/utils/partner_accounts.py#L265)
- Servicii comune K-BOT · ` _only_implicit ` · ` sql-25ff592a714e86e8bb0f1ba8 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:272](../PYTHON/utils/partner_accounts.py#L272)
- Servicii comune K-BOT · ` _merge_row_into ` · ` sql-b081e2ee290253df2a9e85ca ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:306](../PYTHON/utils/partner_accounts.py#L306)
- Servicii comune K-BOT · ` _merge_row_into ` · ` sql-93496ee84d78aca184e9dbbf ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:311](../PYTHON/utils/partner_accounts.py#L311)
- Servicii comune K-BOT · ` _merge_row_into ` · ` sql-9d31ae82feb9cc0b58cdf187 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:314](../PYTHON/utils/partner_accounts.py#L314)
- Servicii comune K-BOT · ` _merge_row_into ` · ` sql-b0ce3a7f8bf7368d0359afac ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:316](../PYTHON/utils/partner_accounts.py#L316)
- Servicii comune K-BOT · ` _valid ` · ` sql-b43b4a137e0b857fb0448deb ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:342](../PYTHON/utils/partner_accounts.py#L342)
- Servicii comune K-BOT · ` save_accounts ` · ` sql-f9680d7dd4aeeafecdff8d05 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:397](../PYTHON/utils/partner_accounts.py#L397)
- Servicii comune K-BOT · ` save_accounts ` · ` sql-93d7c2a0d597c45e82bd4c4c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:405](../PYTHON/utils/partner_accounts.py#L405)
- Servicii comune K-BOT · ` delete_accounts ` · ` sql-77172493538c7528876982e7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:450](../PYTHON/utils/partner_accounts.py#L450)
- Servicii comune K-BOT · ` set_single_account ` · ` sql-f55a912207609eb54e1b93ae ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:473](../PYTHON/utils/partner_accounts.py#L473)
- Servicii comune K-BOT · ` set_single_account ` · ` sql-61b9770e14961bd45f685ea9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:476](../PYTHON/utils/partner_accounts.py#L476)
- Servicii comune K-BOT · ` of_supplier ` · ` sql-54bc6f802d37e9e89db4a0d7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_beneficiari.py:22](../PYTHON/utils/partner_beneficiari.py#L22)
- Servicii comune K-BOT · ` all_of_database ` · ` sql-bc89c51575a58dca9b27bf8e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_beneficiari.py:31](../PYTHON/utils/partner_beneficiari.py#L31)
- Servicii comune K-BOT · ` save ` · ` sql-4a95bad37aa0b42efba56b41 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_beneficiari.py:65](../PYTHON/utils/partner_beneficiari.py#L65)
- Servicii comune K-BOT · ` save ` · ` sql-9a0f57f9fc86599898bf67bf ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_beneficiari.py:69](../PYTHON/utils/partner_beneficiari.py#L69)
- Servicii comune K-BOT · ` save ` · ` sql-75b437529b831668befcff2f ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_beneficiari.py:71](../PYTHON/utils/partner_beneficiari.py#L71)
- Servicii comune K-BOT · ` ensure ` · ` sql-42e63bb2530e6cd6a2f5dbb1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/persoane.py:48](../PYTHON/utils/persoane.py#L48)
- VERCON · ` require_independent ` · ` sql-6230e344424d2e9da3cbb57a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_links.py:49](../PYTHON/routes/vercon/bu_links.py#L49)

### ` {{p_table}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _insert ` · ` sql-f393d234916b38146bd348ed ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L141)

### ` {{_q(table)}} `

Apariții în definiții **19** · în variante **2** · interogări **20**

- KBotAdmin · ` _page ` · ` sql-e1cd52678d9901c055fe8b4d ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333)
- KBotAdmin · ` cmd_db_distinct ` · ` sql-f313168ca980b012e61fcdc0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:485](../PYTHON/routes/admin_cli/admin_dbview.py#L485)
- KBotAdmin · ` cmd_db_cell ` · ` sql-9950be9410745890c814d5c0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:532](../PYTHON/routes/admin_cli/admin_dbview.py#L532)
- KBotAdmin · ` _count ` · ` sql-55c56ba599102210a4e4ad22 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:86](../PYTHON/routes/admin_cli/admin_demo.py#L86)
- KBotAdmin · ` _count ` · ` sql-99394527cc1668dd125a807a ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:189](../PYTHON/routes/admin_cli/angajament_stergere.py#L189)
- KBotAdmin · ` delete.run ` · ` sql-c02d0e80ae7058facde0a400 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:223](../PYTHON/routes/admin_cli/angajament_stergere.py#L223)
- KBotAdmin · ` _count ` · ` sql-065264486d6f51733c1ff037 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/avacont_wipe.py:52](../PYTHON/routes/admin_cli/avacont_wipe.py#L52)
- KBotAdmin · ` wipe ` · ` sql-b980bf1b55e37c511f15a26d ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/avacont_wipe.py:79](../PYTHON/routes/admin_cli/avacont_wipe.py#L79)
- KBotAdmin · ` _counts ` · ` sql-c32f7cb32731a4db0320b93e ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/clasificatii_dubluri.py:85](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L85)
- KBotAdmin · ` desired.add ` · ` sql-f00703cee75077f1c499b6ad ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233)
- KBotAdmin · ` grant_sql ` · ` sql-87409aad88e41c78f3209293 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/privilege_policy.py:144](../PYTHON/routes/admin_cli/privilege_policy.py#L144)
- KBotAdmin · ` _without_twins ` · ` sql-a1f816e2b23b9bf8153db1a5 ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/unitati_proiect.py:188](../PYTHON/routes/admin_cli/unitati_proiect.py#L188)
- KBotAdmin · ` _loose_rows ` · ` sql-2fb60962fd5342220a7a7b53 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:227](../PYTHON/routes/admin_cli/unitati_proiect.py#L227)
- KBotAdmin · ` _move ` · ` sql-68f5e06b5db40cf7a1711ac6 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:375](../PYTHON/routes/admin_cli/unitati_proiect.py#L375)
- KBotAdmin · ` _dump ` · ` sql-aa1be91a015dc1a4c04a0848 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/admin_cli/vercon_profile.py:70](../PYTHON/routes/admin_cli/vercon_profile.py#L70)
- KBotAdmin · ` _oi_checks ` · ` sql-19a19068971a45254a5d1d43 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_profile.py:109](../PYTHON/routes/admin_cli/vercon_profile.py#L109)
- KBotAdmin · ` profile ` · ` sql-b12eb1f34a4191d3363f3932 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_profile.py:167](../PYTHON/routes/admin_cli/vercon_profile.py#L167)
- KBotAdmin · ` _count ` · ` sql-481f8c9ad2d373c0c4a8fcd6 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/vercon_wipe.py:42](../PYTHON/routes/admin_cli/vercon_wipe.py#L42)
- KBotAdmin · ` wipe ` · ` sql-1dc29df5516540a549462b57 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/vercon_wipe.py:60](../PYTHON/routes/admin_cli/vercon_wipe.py#L60)
- Portal K-BOT · ` _clone_table_sql ` · ` sql-ccdfefe8441f566e05b82731 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:562](../PYTHON/routes/inregistrare/provizionare.py#L562)

### ` {{_quote(table)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` Dependencies.usage ` · ` sql-567c2f93ee367ee59605189b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/dependente.py:77](../PYTHON/utils/dependente.py#L77)

### ` {{_q(name)}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- KBotAdmin · ` _c_analyze ` · ` sql-c9050a22d99adb51aa1a2f36 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:412](../PYTHON/routes/admin_cli/admin_cli.py#L412)
- KBotAdmin · ` desired.add ` · ` sql-f00703cee75077f1c499b6ad ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233)
- KBotAdmin · ` apply ` · ` sql-d60a6651858f066cf76433f8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:326](../PYTHON/routes/admin_cli/journal_triggers.py#L326)
- KBotAdmin · ` remove ` · ` sql-03a5a6cc1facec10e52d0725 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:358](../PYTHON/routes/admin_cli/journal_triggers.py#L358)

### ` {{_q(None, table)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` fill_children_sql ` · ` sql-b51445fd89986e25d3b6a6fb ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:114](../PYTHON/utils/clsf_pair.py#L114)

### ` {{_q(t["n"])}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _c_counts ` · ` sql-b758adbad37e8fa9c9e0381a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:371](../PYTHON/routes/admin_cli/admin_cli.py#L371)

### ` {{_q(t["table"])}} `

Apariții în definiții **3** · în variante **0** · interogări **2**

- KBotAdmin · ` cmd_demo_clone ` · ` sql-441dab1c2b2a9f253c9f7daa ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:277](../PYTHON/routes/admin_cli/admin_demo.py#L277)
- KBotAdmin · ` cmd_demo_clone ` · ` sql-2858e4dd98ace07d7814445a ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/admin_demo.py:285](../PYTHON/routes/admin_cli/admin_demo.py#L285)

### ` {{_q(view)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` _clone_views ` · ` sql-e8bf252816d8580b12b15c54 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:579](../PYTHON/routes/inregistrare/provizionare.py#L579)

### ` {{spec['tabela']}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- FOREXE · ` _sha_curent ` · ` sql-a0d20b53c7477bdb2b07898d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:159](../PYTHON/routes/forexe/pdf.py#L159)
- FOREXE · ` _descarca ` · ` sql-ee0254fabce3bfd59aa717dc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:447](../PYTHON/routes/forexe/pdf.py#L447)
- FOREXE · ` _incarca ` · ` sql-eb534185422b8ec545d7a827 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:581](../PYTHON/routes/forexe/pdf.py#L581)
- FOREXE · ` _incarca ` · ` sql-1926d42f89877fe23982d1a1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:599](../PYTHON/routes/forexe/pdf.py#L599)

### ` {{spec['table']}} `

Apariții în definiții **2** · în variante **5** · interogări **7**

- VERCON · ` _plan ` · ` sql-3318b85c54b411a8e550dd8a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:75](../PYTHON/routes/vercon/archive.py#L75)
- VERCON · ` statement ` · ` sql-09c20ea0b474337c19dc7394 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40)
- VERCON · ` check ` · ` sql-a8ae5ba7cdfbca7084f8f81a ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_number.py:9](../PYTHON/routes/vercon/oi_number.py#L9)
- VERCON · ` list_documents ` · ` sql-74b52cf86b431a1f57129405 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:50](../PYTHON/routes/vercon/oi.py#L50)
- VERCON · ` _rows ` · ` sql-9dd634d6f02007437051afff ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:65](../PYTHON/routes/vercon/oi.py#L65)
- VERCON · ` cancel ` · ` sql-b9d9a41406889aa0532a8ca5 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:509](../PYTHON/routes/vercon/oi.py#L509)
- VERCON · ` movement_statements ` · ` sql-65229179b77922aac4571301 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/report_period.py:21](../PYTHON/routes/vercon/report_period.py#L21)

### ` {{SPEC[family]['table']}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- VERCON · ` _load ` · ` sql-96f9d0fb354f4138737538ea ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:348](../PYTHON/routes/vercon/oi.py#L348)

### ` {{BANC_TABLE}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- FOREXE · ` put_banc_pdf ` · ` sql-fd18df277ad6a25142cec1de ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf_banc.py:93](../PYTHON/routes/forexe/pdf_banc.py#L93)
- FOREXE · ` list_banc_pdf ` · ` sql-b00eff0b08a3d84335bf622c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf_banc.py:141](../PYTHON/routes/forexe/pdf_banc.py#L141)
- FOREXE · ` get_banc_pdf ` · ` sql-0b32b116259d1ea49f5c8521 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf_banc.py:179](../PYTHON/routes/forexe/pdf_banc.py#L179)

### ` {{bu_links.LINES}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- VERCON · ` movements ` · ` sql-c80070cd6a28755ca3ec89e9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15)
- VERCON · ` acquisition ` · ` sql-7daad50927fb6a2c701c1233 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_mf.py:94](../PYTHON/routes/vercon/bu_mf.py#L94)
- VERCON · ` create ` · ` sql-e09b41df1d160be1bc4f0be6 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu.py:181](../PYTHON/routes/vercon/bu.py#L181)
- VERCON · ` cancel ` · ` sql-9eaac9f7a39ea2eacbb56264 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu.py:223](../PYTHON/routes/vercon/bu.py#L223)

### ` {{bu_links.TABLE}} `

Apariții în definiții **7** · în variante **0** · interogări **7**

- VERCON · ` movements ` · ` sql-c80070cd6a28755ca3ec89e9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15)
- VERCON · ` acquisition ` · ` sql-7daad50927fb6a2c701c1233 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_mf.py:94](../PYTHON/routes/vercon/bu_mf.py#L94)
- VERCON · ` register.bu_context ` · ` sql-35026451919ef058ccb3232d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_routes.py:24](../PYTHON/routes/vercon/bu_routes.py#L24)
- VERCON · ` register.saved ` · ` sql-06fc2911f6f437f95a586e69 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_routes.py:66](../PYTHON/routes/vercon/bu_routes.py#L66)
- VERCON · ` create ` · ` sql-0f5af990d2854fc5006fe725 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu.py:156](../PYTHON/routes/vercon/bu.py#L156)
- VERCON · ` create ` · ` sql-1bf8473f5985bcd2d3d2a472 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu.py:180](../PYTHON/routes/vercon/bu.py#L180)
- VERCON · ` cancel ` · ` sql-c4945ea681ae0779f223f7fd ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu.py:243](../PYTHON/routes/vercon/bu.py#L243)

### ` {{CHUNK_TABLE}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- FOREXE · ` _fetch_chunks ` · ` sql-86d4af20e257ead158dde7a9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:336](../PYTHON/routes/forexe/pdf.py#L336)
- FOREXE · ` _store_chunks ` · ` sql-399cb91c0ffb4cb112e234bc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:358](../PYTHON/routes/forexe/pdf.py#L358)
- FOREXE · ` _store_chunks ` · ` sql-c9852b0c51d69c101aa65cc5 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:367](../PYTHON/routes/forexe/pdf.py#L367)

### ` {{FURNIZOR_TABLE}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- e-Factura · ` furnizor_save ` · ` sql-8d5f0ce8ad9e214debb033d7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:53](../PYTHON/routes/efactura/facturi_store.py#L53)
- e-Factura · ` furnizor_mark_anaf ` · ` sql-098d261b7f7e9874054631a0 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:68](../PYTHON/routes/efactura/facturi_store.py#L68)

### ` {{furnizori.TABLE}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- Servicii comune K-BOT · ` of_supplier ` · ` sql-54bc6f802d37e9e89db4a0d7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_beneficiari.py:22](../PYTHON/utils/partner_beneficiari.py#L22)
- Servicii comune K-BOT · ` all_of_database ` · ` sql-bc89c51575a58dca9b27bf8e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_beneficiari.py:31](../PYTHON/utils/partner_beneficiari.py#L31)

### ` {{NODE_TABLE}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` read ` · ` sql-8a0db7405c8e7baa065486db ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/report_catalog.py:58](../PYTHON/routes/vercon/report_catalog.py#L58)

### ` {{OPTION_TABLE}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` read ` · ` sql-8a0db7405c8e7baa065486db ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/report_catalog.py:58](../PYTHON/routes/vercon/report_catalog.py#L58)

### ` {{persoane.TABLE}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` _macheta_partners ` · ` sql-dafccc794eeb627167972682 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:261](../PYTHON/routes/forexe/parteneri_edit.py#L261)

### ` {{sfp.NODE_TABLE}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` write_node ` · ` sql-0026206f50169368ebe55763 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/admin_cli/vercon_sfp.py:134](../PYTHON/routes/admin_cli/vercon_sfp.py#L134)

### ` {{sfp.OPTION_TABLE}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` write_node ` · ` sql-3f05f05af534d31e71ecef26 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/admin_cli/vercon_sfp.py:145](../PYTHON/routes/admin_cli/vercon_sfp.py#L145)
- KBotAdmin · ` write_node ` · ` sql-b4fae6082a34bc064a72ba6f ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/admin_cli/vercon_sfp.py:149](../PYTHON/routes/admin_cli/vercon_sfp.py#L149)

### ` {{SIGN_TABLE}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- FOREXE · ` _record_signatures ` · ` sql-7426f506f18fadec420179c8 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:297](../PYTHON/routes/forexe/pdf.py#L297)
- FOREXE · ` _record_signatures ` · ` sql-aaf5fe496d7b9ee03fc5319c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:304](../PYTHON/routes/forexe/pdf.py#L304)

### ` {{header}} `

Apariții în definiții **3** · în variante **3** · interogări **6**

- KBotAdmin · ` _load ` · ` sql-990bd55d073ffa5c3269785c ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)
- KBotAdmin · ` repair ` · ` sql-1788192569ed1d9ffe076979 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:193](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L193)
- KBotAdmin · ` repair ` · ` sql-8261157d4cfbdfbdab3c3ef1 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:220](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L220)
- VERCON · ` used_products ` · ` sql-f542816a607e01e4b2d05af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)
- VERCON · ` movement_statements ` · ` sql-e2b18c566d4bb0e8a33725e1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)

### ` {{lines}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- VERCON · ` used_products ` · ` sql-f542816a607e01e4b2d05af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)
- VERCON · ` movement_statements ` · ` sql-e2b18c566d4bb0e8a33725e1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)

### ` {{meal[0]}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` lookups ` · ` sql-0ccbdb5fdb79d2118ce2636d ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/lista.py:78](../PYTHON/routes/vercon/lista.py#L78)

### ` {{full}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- KBotAdmin · ` _links ` · ` sql-efb53254df42aecd84b063b4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/clasificatii_dubluri.py:72](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L72)
- KBotAdmin · ` _held ` · ` sql-25042f6f49808f348faeddd6 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:175](../PYTHON/routes/admin_cli/unitati_proiect.py#L175)
- KBotAdmin · ` _move ` · ` sql-19a4c9ea83b3ebee53565eb9 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:365](../PYTHON/routes/admin_cli/unitati_proiect.py#L365)
- KBotAdmin · ` _move ` · ` sql-d61a3a91947776a2547f2290 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:368](../PYTHON/routes/admin_cli/unitati_proiect.py#L368)

### ` {{src}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- Servicii comune K-BOT · ` problem_sql ` · ` sql-a2d6e8e3229903782bd889e8 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157)
- Servicii comune K-BOT · ` fill_sql ` · ` sql-c393a34a6ed79f101868b1ec ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:171](../PYTHON/utils/clsf_pair.py#L171)

### ` {{target}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- KBotAdmin · ` build_plan ` · ` sql-99f89968583cb06d51ca336c ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:183](../PYTHON/routes/admin_cli/admin_demo.py#L183)
- KBotAdmin · ` _verify ` · ` sql-d82669236d70af2e5ac2e7e9 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:331](../PYTHON/routes/admin_cli/admin_demo.py#L331)
- KBotAdmin · ` _verify ` · ` sql-a52702123451ed7c2ba59488 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:333](../PYTHON/routes/admin_cli/admin_demo.py#L333)

### ` {{_TARGET}} `

Apariții în definiții **5** · în variante **0** · interogări **5**

- KBotAdmin · ` _cascade.walk ` · ` sql-9d692175925afa78c24c8c4b ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:190](../PYTHON/routes/admin_cli/journal_triggers.py#L190)
- KBotAdmin · ` _cascade.walk ` · ` sql-69b556b4caa7aed9413b957f ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:193](../PYTHON/routes/admin_cli/journal_triggers.py#L193)
- KBotAdmin · ` desired ` · ` sql-23b639dd58a71f27376f3e7a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:246](../PYTHON/routes/admin_cli/journal_triggers.py#L246)
- KBotAdmin · ` desired ` · ` sql-60af455fd3637f8f1e2078ab ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:249](../PYTHON/routes/admin_cli/journal_triggers.py#L249)
- KBotAdmin · ` desired ` · ` sql-7aac650c41ab236e2adc15f4 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:253](../PYTHON/routes/admin_cli/journal_triggers.py#L253)

## Tabele din rapoartele VERCON

Marcatorii de forma `{{TABLE:…}}` trimit la tabelele folosite de șabloanele de raport.

### ` {{TABLE:Parteneri}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- VERCON · nivel de modul · ` sql-4565ddd2924f061d0e8e6f18 ` · ` sql.text ` · tabelă de raport VERCON · 2 apariții. [PYTHON/reports/vercon/queries/receipts.sql:1](../PYTHON/reports/vercon/queries/receipts.sql#L1)

### ` {{TABLE:VC_Cina}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · nivel de modul · ` sql-6f879c61a1f37ccab0167b46 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_items.sql:1](../PYTHON/reports/vercon/queries/food_items.sql#L1)

### ` {{TABLE:VC_Clienti}} `

Apariții în definiții **8** · în variante **0** · interogări **4**

- VERCON · nivel de modul · ` sql-997b0a770f78397013d23fcc ` · ` sql.text ` · tabelă de raport VERCON · 2 apariții. [PYTHON/reports/vercon/queries/consumption.sql:1](../PYTHON/reports/vercon/queries/consumption.sql#L1)
- VERCON · nivel de modul · ` sql-19474010929a71b80e5f12a9 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_bons.sql:1](../PYTHON/reports/vercon/queries/food_bons.sql#L1)
- VERCON · nivel de modul · ` sql-15d6498104dd32a504dfcca2 ` · ` sql.text ` · tabelă de raport VERCON · 4 apariții. [PYTHON/reports/vercon/queries/oi_documents.sql:1](../PYTHON/reports/vercon/queries/oi_documents.sql#L1)
- VERCON · nivel de modul · ` sql-34a96d7861976d04401b47b4 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/oi_holders.sql:1](../PYTHON/reports/vercon/queries/oi_holders.sql#L1)

### ` {{TABLE:VC_ComisieNIR}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · nivel de modul · ` sql-e377653a37063eeb7c79248c ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/committee.sql:1](../PYTHON/reports/vercon/queries/committee.sql#L1)

### ` {{TABLE:VC_Dejun}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · nivel de modul · ` sql-6f879c61a1f37ccab0167b46 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_items.sql:1](../PYTHON/reports/vercon/queries/food_items.sql#L1)

### ` {{TABLE:VC_Iesiri_H}} `

Apariții în definiții **6** · în variante **0** · interogări **4**

- VERCON · nivel de modul · ` sql-997b0a770f78397013d23fcc ` · ` sql.text ` · tabelă de raport VERCON · 2 apariții. [PYTHON/reports/vercon/queries/consumption.sql:1](../PYTHON/reports/vercon/queries/consumption.sql#L1)
- VERCON · nivel de modul · ` sql-19474010929a71b80e5f12a9 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_bons.sql:1](../PYTHON/reports/vercon/queries/food_bons.sql#L1)
- VERCON · nivel de modul · ` sql-c9162bdfa9763072321e8def ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_consumption.sql:1](../PYTHON/reports/vercon/queries/food_consumption.sql#L1)
- VERCON · nivel de modul · ` sql-2b313dd26478bec7c2cdef71 ` · ` sql.text ` · tabelă de raport VERCON · 2 apariții. [PYTHON/reports/vercon/queries/ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1)

### ` {{TABLE:VC_Iesiri}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- VERCON · nivel de modul · ` sql-997b0a770f78397013d23fcc ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/consumption.sql:1](../PYTHON/reports/vercon/queries/consumption.sql#L1)
- VERCON · nivel de modul · ` sql-c9162bdfa9763072321e8def ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_consumption.sql:1](../PYTHON/reports/vercon/queries/food_consumption.sql#L1)
- VERCON · nivel de modul · ` sql-2b313dd26478bec7c2cdef71 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1)

### ` {{TABLE:VC_IesiriRetur}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · nivel de modul · ` sql-997b0a770f78397013d23fcc ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/consumption.sql:1](../PYTHON/reports/vercon/queries/consumption.sql#L1)
- VERCON · nivel de modul · ` sql-2b313dd26478bec7c2cdef71 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1)

### ` {{TABLE:VC_Intrari}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · nivel de modul · ` sql-2b313dd26478bec7c2cdef71 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1)
- VERCON · nivel de modul · ` sql-4565ddd2924f061d0e8e6f18 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/receipts.sql:1](../PYTHON/reports/vercon/queries/receipts.sql#L1)

### ` {{TABLE:VC_IntrariStorno}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · nivel de modul · ` sql-2b313dd26478bec7c2cdef71 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1)
- VERCON · nivel de modul · ` sql-4565ddd2924f061d0e8e6f18 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/receipts.sql:1](../PYTHON/reports/vercon/queries/receipts.sql#L1)

### ` {{TABLE:VC_LABC}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · nivel de modul · ` sql-2bdb35909917bf951e1291a7 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_header.sql:1](../PYTHON/reports/vercon/queries/food_header.sql#L1)
- VERCON · nivel de modul · ` sql-11ee0557d113c20f9aef2d3b ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_history.sql:1](../PYTHON/reports/vercon/queries/food_history.sql#L1)

### ` {{TABLE:VC_LegBCLA}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · nivel de modul · ` sql-19474010929a71b80e5f12a9 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_bons.sql:1](../PYTHON/reports/vercon/queries/food_bons.sql#L1)
- VERCON · nivel de modul · ` sql-c9162bdfa9763072321e8def ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_consumption.sql:1](../PYTHON/reports/vercon/queries/food_consumption.sql#L1)

### ` {{TABLE:VC_ListaAlimente}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · nivel de modul · ` sql-2bdb35909917bf951e1291a7 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_header.sql:1](../PYTHON/reports/vercon/queries/food_header.sql#L1)

### ` {{TABLE:VC_Masini}} `

Apariții în definiții **6** · în variante **0** · interogări **3**

- VERCON · nivel de modul · ` sql-c0df67fb705d6adb9d2d7319 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/metadata.sql:1](../PYTHON/reports/vercon/queries/metadata.sql#L1)
- VERCON · nivel de modul · ` sql-27df37f2db1029800d35aa82 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/oi_accounts.sql:1](../PYTHON/reports/vercon/queries/oi_accounts.sql#L1)
- VERCON · nivel de modul · ` sql-15d6498104dd32a504dfcca2 ` · ` sql.text ` · tabelă de raport VERCON · 4 apariții. [PYTHON/reports/vercon/queries/oi_documents.sql:1](../PYTHON/reports/vercon/queries/oi_documents.sql#L1)

### ` {{TABLE:VC_MicDejun}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · nivel de modul · ` sql-6f879c61a1f37ccab0167b46 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/food_items.sql:1](../PYTHON/reports/vercon/queries/food_items.sql#L1)

### ` {{TABLE:VC_NIR}} `

Apariții în definiții **4** · în variante **0** · interogări **2**

- VERCON · nivel de modul · ` sql-2b313dd26478bec7c2cdef71 ` · ` sql.text ` · tabelă de raport VERCON · 2 apariții. [PYTHON/reports/vercon/queries/ledger.sql:1](../PYTHON/reports/vercon/queries/ledger.sql#L1)
- VERCON · nivel de modul · ` sql-4565ddd2924f061d0e8e6f18 ` · ` sql.text ` · tabelă de raport VERCON · 2 apariții. [PYTHON/reports/vercon/queries/receipts.sql:1](../PYTHON/reports/vercon/queries/receipts.sql#L1)

### ` {{TABLE:VC_OI_Casare}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · nivel de modul · ` sql-e3e5c2a9bd97af0619978f0f ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/custody_ledger.sql:1](../PYTHON/reports/vercon/queries/custody_ledger.sql#L1)
- VERCON · nivel de modul · ` sql-15d6498104dd32a504dfcca2 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/oi_documents.sql:1](../PYTHON/reports/vercon/queries/oi_documents.sql#L1)

### ` {{TABLE:VC_OI_Predare}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · nivel de modul · ` sql-e3e5c2a9bd97af0619978f0f ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/custody_ledger.sql:1](../PYTHON/reports/vercon/queries/custody_ledger.sql#L1)
- VERCON · nivel de modul · ` sql-15d6498104dd32a504dfcca2 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/oi_documents.sql:1](../PYTHON/reports/vercon/queries/oi_documents.sql#L1)

### ` {{TABLE:VC_OI_Transfer}} `

Apariții în definiții **3** · în variante **0** · interogări **2**

- VERCON · nivel de modul · ` sql-e3e5c2a9bd97af0619978f0f ` · ` sql.text ` · tabelă de raport VERCON · 2 apariții. [PYTHON/reports/vercon/queries/custody_ledger.sql:1](../PYTHON/reports/vercon/queries/custody_ledger.sql#L1)
- VERCON · nivel de modul · ` sql-15d6498104dd32a504dfcca2 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/oi_documents.sql:1](../PYTHON/reports/vercon/queries/oi_documents.sql#L1)

### ` {{TABLE:VC_Produse}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · nivel de modul · ` sql-c0df67fb705d6adb9d2d7319 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/metadata.sql:1](../PYTHON/reports/vercon/queries/metadata.sql#L1)

### ` {{TABLE:VC_ProduseP}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · nivel de modul · ` sql-c0df67fb705d6adb9d2d7319 ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/metadata.sql:1](../PYTHON/reports/vercon/queries/metadata.sql#L1)

### ` {{TABLE:VC_Settings}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · nivel de modul · ` sql-7e2387b2a89ddb12f097491e ` · ` sql.text ` · tabelă de raport VERCON. [PYTHON/reports/vercon/queries/settings.sql:1](../PYTHON/reports/vercon/queries/settings.sql#L1)

## Scheme și baze de date

### ` {{COMMON_DB}} `

Apariții în definiții **80** · în variante **0** · interogări **66**

- AVACONT · nivel de modul · ` sql-f7aface931a7a3449f8419e4 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/configurari/clasificatii_venituri/clasificatii_venituri.py:80](../PYTHON/routes/avacont/configurari/clasificatii_venituri/clasificatii_venituri.py#L80)
- AVACONT · nivel de modul · ` sql-f48b95642bd03b6e82798779 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/configurari/clasificatii_venituri/clasificatii_venituri.py:82](../PYTHON/routes/avacont/configurari/clasificatii_venituri/clasificatii_venituri.py#L82)
- AVACONT · nivel de modul · ` sql-86830662de03360d7f674ef7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/configurari/clasificatii_venituri/clasificatii_venituri.py:87](../PYTHON/routes/avacont/configurari/clasificatii_venituri/clasificatii_venituri.py#L87)
- AVACONT · ` load ` · ` sql-5b1542dbd2560e7abc09448a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/burse_stat/editii.py:16](../PYTHON/routes/avacont/introducere_date/burse_stat/editii.py#L16)
- AVACONT · ` load ` · ` sql-4666c0be13cdd3c48d7714c6 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/burse_stat/editii.py:19](../PYTHON/routes/avacont/introducere_date/burse_stat/editii.py#L19)
- AVACONT · ` holidays ` · ` sql-f7c028bd31de0e54fe02164d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/burse_stat/stat.py:18](../PYTHON/routes/avacont/introducere_date/burse_stat/stat.py#L18)
- AVACONT · ` _holidays ` · ` sql-c0f4ed447d255c042c18e546 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/calendar_work.py:17](../PYTHON/routes/avacont/introducere_date/transport_cadre/calendar_work.py#L17)
- AVACONT · ` download ` · ` sql-0c366a4697ac4f0714ccae89 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/calendar_work.py:61](../PYTHON/routes/avacont/introducere_date/transport_cadre/calendar_work.py#L61)
- AVACONT · ` download ` · ` sql-a307abd29efd3a174cf5ca38 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/calendar_work.py:65](../PYTHON/routes/avacont/introducere_date/transport_cadre/calendar_work.py#L65)
- AVACONT · ` download ` · ` sql-2ed46c439aac7f31dbbf5921 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/calendar_work.py:68](../PYTHON/routes/avacont/introducere_date/transport_cadre/calendar_work.py#L68)
- AVACONT · ` routes ` · ` sql-88b4bb442eddd6a97e082c10 ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py:22](../PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py#L22)
- AVACONT · ` route ` · ` sql-aba144b4e47d3603bf7ca6cc ` · ` sql.template ` · expresie Python într-un f-string · 3 apariții. [PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py:31](../PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py#L31)
- AVACONT · ` publications ` · ` sql-165bbe946078309603415257 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py:44](../PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py#L44)
- AVACONT · ` matrix ` · ` sql-b3a244937f30d3def0ca3ded ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py:73](../PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py#L73)
- AVACONT · ` station_names ` · ` sql-07d934d2367ba6432ddbcd2a ` · ` sql.template ` · expresie Python într-un f-string · 3 apariții. [PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py:89](../PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py#L89)
- AVACONT · ` shortest ` · ` sql-fab34ff54cb197f9dbd9ad3a ` · ` sql.template ` · expresie Python într-un f-string · 3 apariții. [PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py:108](../PYTHON/routes/avacont/introducere_date/transport_cadre/catalog.py#L108)
- AVACONT · ` has_publications ` · ` sql-6b2c258e77e85f6b924f1a12 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py:100](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L100)
- AVACONT · ` month_exists ` · ` sql-4312e74c00bb15aa0db5777a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py:105](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L105)
- AVACONT · ` _previous ` · ` sql-b258841b23bf4cc47c6b21d1 ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py:126](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L126)
- AVACONT · ` _insert ` · ` sql-f393d234916b38146bd348ed ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L141)
- FOREXE · nivel de modul · ` sql-099e6c3b01b752fe449d8dca ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/clasificatii_edit.py:105](../PYTHON/routes/forexe/clasificatii_edit.py#L105)
- FOREXE · nivel de modul · ` sql-22c3281392937b75a20b32ac ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/clasificatii_edit.py:109](../PYTHON/routes/forexe/clasificatii_edit.py#L109)
- FOREXE · nivel de modul · ` sql-5ad61bfa61f3c24f60a41df1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/clasificatii_edit.py:112](../PYTHON/routes/forexe/clasificatii_edit.py#L112)
- FOREXE · nivel de modul · ` sql-f57adf74d948e04123aab08b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/clasificatii_edit.py:115](../PYTHON/routes/forexe/clasificatii_edit.py#L115)
- FOREXE · ` _Nomenclatoare._incarca_surse ` · ` sql-df1588014d10f2897241f14f ` · ` sql.template ` · expresie Python într-un f-string · 4 apariții. [PYTHON/routes/forexe/extrase.py:350](../PYTHON/routes/forexe/extrase.py#L350)
- FOREXE · nivel de modul · ` sql-6b68b85662a3919ff2b92379 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/note_cab.py:80](../PYTHON/routes/forexe/note_cab.py#L80)
- FOREXE · nivel de modul · ` sql-4f8c68e76259ae0e9ea61b4e ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/forexe/note_cab.py:83](../PYTHON/routes/forexe/note_cab.py#L83)
- FOREXE · nivel de modul · ` sql-8d2432370b40b5a70140d805 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/operatiuni.py:75](../PYTHON/routes/forexe/operatiuni.py#L75)
- FOREXE · ` incarca_dic_banci ` · ` sql-46c1ee5e432cf7454bb7f01b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ord_edit.py:258](../PYTHON/routes/forexe/ord_edit.py#L258)
- KBotAdmin · ` cmd_databases ` · ` sql-689cf06fd8379b9566b7f44a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:190](../PYTHON/routes/admin_cli/admin_cli.py#L190)
- KBotAdmin · ` cmd_databases ` · ` sql-7cc2fff48924bde3fda63732 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:192](../PYTHON/routes/admin_cli/admin_cli.py#L192)
- KBotAdmin · ` cmd_must_change ` · ` sql-f4e262bbf53839eaebce8c4b ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:234](../PYTHON/routes/admin_cli/admin_cli.py#L234)
- KBotAdmin · ` cmd_password_state ` · ` sql-205fa5bc67fde1627c24a88e ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:248](../PYTHON/routes/admin_cli/admin_cli.py#L248)
- KBotAdmin · ` cmd_clear_must_change ` · ` sql-9241610ecb42a0de81ddab18 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:265](../PYTHON/routes/admin_cli/admin_cli.py#L265)
- KBotAdmin · ` cmd_must_change_all ` · ` sql-c41cd1b7fceb925f3cdb2745 ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/admin_cli.py:276](../PYTHON/routes/admin_cli/admin_cli.py#L276)
- KBotAdmin · ` cmd_ensure_role ` · ` sql-8bf4d54b50f3e0fa6afbf60e ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:291](../PYTHON/routes/admin_cli/admin_cli.py#L291)
- KBotAdmin · ` cmd_ensure_role ` · ` sql-2900ba6a6dd5a3bce8a30ea8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:294](../PYTHON/routes/admin_cli/admin_cli.py#L294)
- KBotAdmin · ` _c_journal ` · ` sql-475e2897cfeed4b3f2515145 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:385](../PYTHON/routes/admin_cli/admin_cli.py#L385)
- KBotAdmin · ` _c_activity ` · ` sql-7f03d668d1453783a6df5b30 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:401](../PYTHON/routes/admin_cli/admin_cli.py#L401)
- KBotAdmin · ` _c_fisa_angajament ` · ` sql-1da24e26d85d7e3d3eb36e56 ` · ` sql.procedure_name_template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:428](../PYTHON/routes/admin_cli/admin_cli.py#L428)
- KBotAdmin · ` cmd_audit ` · ` sql-db24b602fb42ca25fc96be3a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:898](../PYTHON/routes/admin_cli/admin_cli.py#L898)
- KBotAdmin · ` cmd_visits ` · ` sql-26c3ce3e2084e277987d335e ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:914](../PYTHON/routes/admin_cli/admin_cli.py#L914)
- KBotAdmin · ` _journal ` · ` sql-b6a60ba151f5f0b90e764bd7 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_common.py:124](../PYTHON/routes/admin_cli/admin_common.py#L124)
- KBotAdmin · ` _unit_cf ` · ` sql-6f23dec4dd250515845e11bb ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:61](../PYTHON/routes/admin_cli/admin_demo.py#L61)
- KBotAdmin · ` build_plan ` · ` sql-43bc94174b77e82f026c8fc3 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:187](../PYTHON/routes/admin_cli/admin_demo.py#L187)
- KBotAdmin · ` cmd_accounts ` · ` sql-4d2c9c1028c4ecdda7f39bfe ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:16](../PYTHON/routes/admin_cli/admin_rights.py#L16)
- KBotAdmin · ` cmd_accounts ` · ` sql-e6943b66449bcf3d2a8ace6a ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/admin_rights.py:20](../PYTHON/routes/admin_cli/admin_rights.py#L20)
- KBotAdmin · ` cmd_roles ` · ` sql-6bc70f63a97a21e6ccf00da8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:35](../PYTHON/routes/admin_cli/admin_rights.py#L35)
- KBotAdmin · ` cmd_roles ` · ` sql-3264fba54bff6f65a659b658 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:38](../PYTHON/routes/admin_cli/admin_rights.py#L38)
- KBotAdmin · ` _link_exists ` · ` sql-a91511dccd9136fbe3e764b3 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:48](../PYTHON/routes/admin_cli/admin_rights.py#L48)
- KBotAdmin · ` _role_id ` · ` sql-f7d237d73a696213eced51af ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:53](../PYTHON/routes/admin_cli/admin_rights.py#L53)
- KBotAdmin · ` _role_codes ` · ` sql-f9c53fd304ebe194e554977a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:63](../PYTHON/routes/admin_cli/admin_rights.py#L63)
- KBotAdmin · ` cmd_grant ` · ` sql-674704a10d1b74fe02e5d7d8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:83](../PYTHON/routes/admin_cli/admin_rights.py#L83)
- KBotAdmin · ` cmd_revoke ` · ` sql-5d09e86436dcc17d73408868 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:102](../PYTHON/routes/admin_cli/admin_rights.py#L102)
- KBotAdmin · ` _kb_roles ` · ` sql-cb11f1cc60ef6d537b8fc855 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:114](../PYTHON/routes/admin_cli/admin_rights.py#L114)
- KBotAdmin · ` cmd_acct_add ` · ` sql-1d1e5e102ec545cab6d1b21c ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:133](../PYTHON/routes/admin_cli/admin_rights.py#L133)
- KBotAdmin · ` cmd_acct_role ` · ` sql-d122fc0bce343ca0ed67c317 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:151](../PYTHON/routes/admin_cli/admin_rights.py#L151)
- KBotAdmin · ` cmd_acct_remove ` · ` sql-ce16eb896b175350c48098ad ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:168](../PYTHON/routes/admin_cli/admin_rights.py#L168)
- KBotAdmin · ` cmd_acct_remove ` · ` sql-8420e90492f126bda4642eeb ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:170](../PYTHON/routes/admin_cli/admin_rights.py#L170)
- KBotAdmin · ` _unit_cui ` · ` sql-5624a46ae5aca466077fc654 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/facturi_plati_cui.py:65](../PYTHON/routes/admin_cli/facturi_plati_cui.py#L65)
- KBotAdmin · ` _unit_cui ` · ` sql-e287dddbf9a5437e1479580a ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/facturi_plati_cui.py:65](../PYTHON/routes/admin_cli/facturi_plati_cui.py#L65)
- KBotAdmin · ` build_plan ` · ` sql-0465454a8dec5cb834f133ef ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/privilege_policy.py:101](../PYTHON/routes/admin_cli/privilege_policy.py#L101)
- KBotAdmin · ` build_plan ` · ` sql-d88b55631528ed179635c578 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/privilege_policy.py:103](../PYTHON/routes/admin_cli/privilege_policy.py#L103)
- KbotMobil · ` read_note_authors ` · ` sql-1031341c42c4e4fce8e6bf8c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/KbotMobil/card_details.py:44](../PYTHON/KbotMobil/card_details.py#L44)
- Servicii comune K-BOT · nivel de modul · ` sql-3894bd2637b30f25bc819ac4 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/error_report.py:36](../PYTHON/routes/error_report.py#L36)
- Servicii comune K-BOT · nivel de modul · ` sql-7de4bc001d44855329c5f196 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/help_feedback.py:56](../PYTHON/routes/help_feedback.py#L56)

### ` {{db}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- KBotAdmin · ` ensure_ledger ` · ` sql-5799d3a44f0fa9885f7280de ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/one_time/runner.py:253](../PYTHON/routes/one_time/runner.py#L253)
- KBotAdmin · ` ledger_state ` · ` sql-29b4b4709359c6ed61779657 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/one_time/runner.py:264](../PYTHON/routes/one_time/runner.py#L264)
- KBotAdmin · ` status ` · ` sql-a08242f238ef8dd35e96b019 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/one_time/runner.py:428](../PYTHON/routes/one_time/runner.py#L428)

### ` {{_q(db)}} `

Apariții în definiții **12** · în variante **0** · interogări **11**

- KBotAdmin · ` _c_counts ` · ` sql-b758adbad37e8fa9c9e0381a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:371](../PYTHON/routes/admin_cli/admin_cli.py#L371)
- KBotAdmin · ` _c_analyze ` · ` sql-c9050a22d99adb51aa1a2f36 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:412](../PYTHON/routes/admin_cli/admin_cli.py#L412)
- KBotAdmin · ` _ledger ` · ` sql-adc8dde0754c141bf152f96a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:953](../PYTHON/routes/admin_cli/admin_cli.py#L953)
- KBotAdmin · ` _page ` · ` sql-e1cd52678d9901c055fe8b4d ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333)
- KBotAdmin · ` cmd_db_distinct ` · ` sql-f313168ca980b012e61fcdc0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:485](../PYTHON/routes/admin_cli/admin_dbview.py#L485)
- KBotAdmin · ` cmd_db_cell ` · ` sql-9950be9410745890c814d5c0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:532](../PYTHON/routes/admin_cli/admin_dbview.py#L532)
- KBotAdmin · ` _ledger ` · ` sql-9a8aa2a4f1dcd2af9bbbf23c ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_source.py:30](../PYTHON/routes/admin_cli/admin_source.py#L30)
- KBotAdmin · ` desired.add ` · ` sql-f00703cee75077f1c499b6ad ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233)
- KBotAdmin · ` apply ` · ` sql-d60a6651858f066cf76433f8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:326](../PYTHON/routes/admin_cli/journal_triggers.py#L326)
- KBotAdmin · ` remove ` · ` sql-03a5a6cc1facec10e52d0725 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:358](../PYTHON/routes/admin_cli/journal_triggers.py#L358)
- KBotAdmin · ` grant_sql ` · ` sql-87409aad88e41c78f3209293 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/privilege_policy.py:144](../PYTHON/routes/admin_cli/privilege_policy.py#L144)

### ` {{_q(schema)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` _count ` · ` sql-55c56ba599102210a4e4ad22 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:86](../PYTHON/routes/admin_cli/admin_demo.py#L86)
- KBotAdmin · ` _counts ` · ` sql-c32f7cb32731a4db0320b93e ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/clasificatii_dubluri.py:85](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L85)

### ` {{_q(src)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` build_plan ` · ` sql-63820d0fd66b1476637ce515 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:188](../PYTHON/routes/admin_cli/admin_demo.py#L188)
- KBotAdmin · ` cmd_demo_clone ` · ` sql-2858e4dd98ace07d7814445a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:285](../PYTHON/routes/admin_cli/admin_demo.py#L285)

### ` {{_q(TARGET_DB)}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- KBotAdmin · ` cmd_demo_clone ` · ` sql-403c881c6f045dcea20d5189 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:265](../PYTHON/routes/admin_cli/admin_demo.py#L265)
- KBotAdmin · ` cmd_demo_clone ` · ` sql-441dab1c2b2a9f253c9f7daa ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:277](../PYTHON/routes/admin_cli/admin_demo.py#L277)
- KBotAdmin · ` cmd_demo_clone ` · ` sql-2858e4dd98ace07d7814445a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:285](../PYTHON/routes/admin_cli/admin_demo.py#L285)
- KBotAdmin · ` cmd_demo_clone ` · ` sql-9b14587bfc249273ba9952f7 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:293](../PYTHON/routes/admin_cli/admin_demo.py#L293)

### ` {{_q(TEMPLATE_DB)}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- Portal K-BOT · ` _create_database ` · ` sql-1df68fa7333973bba90cfbbb ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:537](../PYTHON/routes/inregistrare/provizionare.py#L537)
- Portal K-BOT · ` _clone_table_sql ` · ` sql-ccdfefe8441f566e05b82731 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:562](../PYTHON/routes/inregistrare/provizionare.py#L562)
- Portal K-BOT · ` _clone_views ` · ` sql-e8bf252816d8580b12b15c54 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:579](../PYTHON/routes/inregistrare/provizionare.py#L579)

### ` {{_q(db, 'Clasificatii')}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- Servicii comune K-BOT · ` problem_sql ` · ` sql-a2d6e8e3229903782bd889e8 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157)
- Servicii comune K-BOT · ` fill_sql ` · ` sql-c393a34a6ed79f101868b1ec ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:171](../PYTHON/utils/clsf_pair.py#L171)

### ` {{_q(db, 'FX_Indicatori')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` _from_and_unit ` · ` sql-d057298320918cffa5140965 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:139](../PYTHON/utils/clsf_pair.py#L139)

### ` {{dc}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` _create_database ` · ` sql-22bcedd50db816cd363f6e38 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:521](../PYTHON/routes/inregistrare/provizionare.py#L521)

### ` {{_q(dc)}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- Portal K-BOT · ` _create_database ` · ` sql-6531b935f1433536db5d5198 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:520](../PYTHON/routes/inregistrare/provizionare.py#L520)
- Portal K-BOT · ` _create_database ` · ` sql-1df68fa7333973bba90cfbbb ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:537](../PYTHON/routes/inregistrare/provizionare.py#L537)
- Portal K-BOT · ` _drop_database ` · ` sql-0771ae9968af5195560d0500 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:788](../PYTHON/routes/inregistrare/provizionare.py#L788)

### ` {{JOURNAL_DB}} `

Apariții în definiții **7** · în variante **0** · interogări **7**

- KBotAdmin · ` begin ` · ` sql-aa4401e1fad2becbec87f7bb ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_ops.py:61](../PYTHON/routes/admin_cli/admin_ops.py#L61)
- KBotAdmin · ` end ` · ` sql-fd8d4741153ed01b17ea131c ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_ops.py:83](../PYTHON/routes/admin_cli/admin_ops.py#L83)
- KBotAdmin · ` _recorded ` · ` sql-3ea5e6e5966569740a3fab9b ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:269](../PYTHON/routes/admin_cli/journal_triggers.py#L269)
- KBotAdmin · ` apply ` · ` sql-dde31cbd57a45ad7c6b7a0cf ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:328](../PYTHON/routes/admin_cli/journal_triggers.py#L328)
- KBotAdmin · ` apply ` · ` sql-236d2c0cd03ad05262557474 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:341](../PYTHON/routes/admin_cli/journal_triggers.py#L341)
- KBotAdmin · ` apply ` · ` sql-1ab82ccb5fbe6453f15f3d7b ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:348](../PYTHON/routes/admin_cli/journal_triggers.py#L348)
- KBotAdmin · ` remove ` · ` sql-496aeb73ff2d8b2dcfbaa4f7 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:363](../PYTHON/routes/admin_cli/journal_triggers.py#L363)

### ` {{jt.JOURNAL_DB}} `

Apariții în definiții **7** · în variante **0** · interogări **7**

- KBotAdmin · ` _revisions ` · ` sql-54ee70a682c28555abc0c825 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:63](../PYTHON/routes/admin_cli/journal_page.py#L63)
- KBotAdmin · ` _current_revision ` · ` sql-3e62ebece036ea82196a0cc4 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:126](../PYTHON/routes/admin_cli/journal_page.py#L126)
- KBotAdmin · ` _applied ` · ` sql-41d80bd16255efbcc42db565 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:148](../PYTHON/routes/admin_cli/journal_page.py#L148)
- KBotAdmin · ` _recorded_counts ` · ` sql-7700c263386b1d0b49573abb ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:156](../PYTHON/routes/admin_cli/journal_page.py#L156)
- KBotAdmin · ` cmd_apply ` · ` sql-fed54c4c1bd360876d6b6b20 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:264](../PYTHON/routes/admin_cli/journal_page.py#L264)
- KBotAdmin · ` cmd_apply ` · ` sql-6e80a3db1301c1bc5ad107fa ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:266](../PYTHON/routes/admin_cli/journal_page.py#L266)
- KBotAdmin · ` cmd_rows ` · ` sql-6b59abebaa7f5c08b1c606f0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:290](../PYTHON/routes/admin_cli/journal_page.py#L290)

### ` {{schema}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` check_references ` · ` sql-48794f4975c635834a2cba5b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare_drepturi.py:68](../PYTHON/routes/inregistrare/provizionare_drepturi.py#L68)

### ` {{SOURCE_DB}} `

Apariții în definiții **2** · în variante **1** · interogări **3**

- KBotAdmin · ` _queries_touching ` · ` sql-95e260849bdc3233df6ba3cb ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:81](../PYTHON/routes/admin_cli/journal_page.py#L81)
- KBotAdmin · ` ensure_ledger ` · ` sql-ed3c1ad0c67870ec143d17fb ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/one_time/runner.py:249](../PYTHON/routes/one_time/runner.py#L249)
- KBotAdmin · ` ensure_ledger ` · ` sql-5799d3a44f0fa9885f7280de ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/one_time/runner.py:253](../PYTHON/routes/one_time/runner.py#L253)

## Aliasuri SQL

### ` {{alias}} `

Apariții în definiții **15** · în variante **0** · interogări **3**

- e-Factura · ` _cond_h ` · ` sql-bba5b6dfa4a799bb56f46b25 ` · ` sql.template ` · expresie Python într-un f-string · 4 apariții. [PYTHON/routes/efactura/primite_ke.py:137](../PYTHON/routes/efactura/primite_ke.py#L137)
- VERCON · ` _name_join ` · ` sql-4dc79b9831318aab830d97fb ` · ` sql.template ` · formatare Python cu .format() · 3 apariții. [PYTHON/routes/vercon/documents.py:139](../PYTHON/routes/vercon/documents.py#L139)
- VERCON · ` movement_statements ` · ` sql-e2b18c566d4bb0e8a33725e1 ` · ` sql.template ` · expresie Python într-un f-string · 8 apariții. [PYTHON/routes/vercon/report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14)

### ` {{a}} `

Apariții în definiții **22** · în variante **0** · interogări **2**

- VERCON · ` used_products ` · ` sql-f542816a607e01e4b2d05af3 ` · ` sql.template ` · formatare Python cu .format() · 11 apariții. [PYTHON/routes/vercon/nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format() · 11 apariții. [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)

### ` {{h}} `

Apariții în definiții **11** · în variante **0** · interogări **2**

- VERCON · ` used_products ` · ` sql-f542816a607e01e4b2d05af3 ` · ` sql.template ` · formatare Python cu .format() · 5 apariții. [PYTHON/routes/vercon/nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format() · 6 apariții. [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)

### ` {{head}} `

Apariții în definiții **5** · în variante **0** · interogări **1**

- VERCON · ` movement_statements ` · ` sql-e2b18c566d4bb0e8a33725e1 ` · ` sql.template ` · expresie Python într-un f-string · 5 apariții. [PYTHON/routes/vercon/report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14)

## Liste de parametri și liste IN

### ` {{marks}} `

Apariții în definiții **36** · în variante **0** · interogări **31**

- ADECHIT / Portalul părinților · ` similar_contacts ` · ` sql-130e77126f7bc46e4a912f9d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/parent_identity.py:123](../PYTHON/routes/adechit/parent_identity.py#L123)
- ADECHIT / Portalul părinților · ` similar_contacts ` · ` sql-3210f6f5bcf2c12960b9e105 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/parent_identity.py:125](../PYTHON/routes/adechit/parent_identity.py#L125)
- ADECHIT / Portalul părinților · ` similar_contacts ` · ` sql-f678ce3f5c4f50db977d1675 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/parent_identity.py:127](../PYTHON/routes/adechit/parent_identity.py#L127)
- AVACONT · ` _evidente ` · ` sql-799e2465e1066516758b4859 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py:73](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py#L73)
- AVACONT · ` alocat ` · ` sql-7fc07016599d47d7f1e5b0f7 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:147](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L147)
- AVACONT · ` alocat ` · ` sql-8f2173b20b96e228c6b258a0 ` · ` sql.template ` · expresie Python · 2 apariții. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:150](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L150)
- AVACONT · ` valori_pe_operatii ` · ` sql-3fb830ab07412f052bb08e58 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:289](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L289)
- AVACONT · ` valori_pe_operatii ` · ` sql-72a5d8c2757fcb0c5e2b713d ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:291](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L291)
- AVACONT · ` presence ` · ` sql-68db0e831f0b0c94b4daecf4 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/decont.py:48](../PYTHON/routes/avacont/introducere_date/transport_cadre/decont.py#L48)
- AVACONT · ` _check_other_subunits ` · ` sql-6588e3110c97fdbeced3f940 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py:81](../PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py#L81)
- AVACONT · ` _write ` · ` sql-7c3c4b2d61dd6d419c4ea8ea ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py:143](../PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py#L143)
- AVACONT · ` _insert ` · ` sql-f393d234916b38146bd348ed ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/tarife_import.py#L141)
- Chat K-BOT · ` Repository.messages ` · ` sql-9c23c62974999f5f83b66d42 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/chat/repository.py:102](../PYTHON/routes/chat/repository.py#L102)
- e-Factura · ` furnizor_save ` · ` sql-8d5f0ce8ad9e214debb033d7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:53](../PYTHON/routes/efactura/facturi_store.py#L53)
- FOREXE · ` _fetch_chunks ` · ` sql-86d4af20e257ead158dde7a9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:336](../PYTHON/routes/forexe/pdf.py#L336)
- FOREXE · ` _store_chunks ` · ` sql-399cb91c0ffb4cb112e234bc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:358](../PYTHON/routes/forexe/pdf.py#L358)
- FOREXE · ` _columns_present ` · ` sql-1f853badfbf014c7ef714ae0 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/print_count.py:67](../PYTHON/routes/forexe/print_count.py#L67)
- FOREXE · ` _sql_randuri ` · ` sql-320b37d7b97901c65be41ed4 ` · ` sql.template ` · expresie Python într-un f-string · 4 apariții. [PYTHON/routes/forexe/sumar_angajamente.py:63](../PYTHON/routes/forexe/sumar_angajamente.py#L63)
- KBotAdmin · ` _sizes ` · ` sql-d01b05799d798698d5bba6e8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:144](../PYTHON/routes/admin_cli/admin_cli.py#L144)
- KBotAdmin · ` _count ` · ` sql-c28de88c29fb1992f21047ca ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:176](../PYTHON/routes/admin_cli/ddf_headers.py#L176)
- KBotAdmin · ` check ` · ` sql-bf1e3b0136d9928b90503f4a ` · ` sql.template ` · expresie Python · 2 apariții. [PYTHON/routes/admin_cli/facturi_plati_cui.py:138](../PYTHON/routes/admin_cli/facturi_plati_cui.py#L138)
- KBotAdmin · ` _deletion_triggers ` · ` sql-61c747f44bae2e29c3a71785 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:244](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L244)
- VERCON · ` linked ` · ` sql-aea05ee0865c7bffbc45d64b ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_receipts.py:22](../PYTHON/routes/vercon/efactura_receipts.py#L22)
- VERCON · ` advance_allocation_versions ` · ` sql-9b3ab9adeea4fe027c31b5e9 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_receipts.py:72](../PYTHON/routes/vercon/efactura_receipts.py#L72)
- VERCON · ` _lines ` · ` sql-f00b6c2bbd24679fecb1521e ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/oi_register_repair.py:44](../PYTHON/routes/vercon/oi_register_repair.py#L44)
- VERCON · ` usage ` · ` sql-8fb2c8ab55d825acb9511a16 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_merge.py:38](../PYTHON/routes/vercon/supplier_merge.py#L38)
- VERCON · ` usage ` · ` sql-6a1c93c279cfaf2c51730279 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_merge.py:39](../PYTHON/routes/vercon/supplier_merge.py#L39)
- VERCON · ` usage ` · ` sql-349733e890e25eb1328f31d9 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_merge.py:41](../PYTHON/routes/vercon/supplier_merge.py#L41)
- VERCON · ` merge ` · ` sql-bd57e644505a5cea45113a9a ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_merge.py:115](../PYTHON/routes/vercon/supplier_merge.py#L115)
- VERCON · ` merge ` · ` sql-85a5e8de02d0df15523877ea ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_merge.py:118](../PYTHON/routes/vercon/supplier_merge.py#L118)
- VERCON · ` merge ` · ` sql-1394f77e5d03351d429b095a ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_merge.py:120](../PYTHON/routes/vercon/supplier_merge.py#L120)

### ` {{marcaje}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- AVACONT · ` post_solduri_partener ` · ` sql-df56d3322d742b569aaca4b7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/configurari/plan_cont/solduri_parteneri.py:198](../PYTHON/routes/avacont/configurari/plan_cont/solduri_parteneri.py#L198)
- FOREXE · ` upsert_angajamente ` · ` sql-b24db842b927c695307a1590 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/angajamente.py:240](../PYTHON/routes/forexe/angajamente.py#L240)
- FOREXE · ` post_grupa ` · ` sql-01573bc3375876afe5787bae ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/grupe.py:185](../PYTHON/routes/forexe/grupe.py#L185)
- FOREXE · ` post_grupa ` · ` sql-e0a090da245a6d149db6b2fc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/grupe.py:209](../PYTHON/routes/forexe/grupe.py#L209)

### ` {{locuri}} `

Apariții în definiții **3** · în variante **2** · interogări **5**

- FOREXE · ` _verifica_existenta ` · ` sql-dbf8545e961ece6f431c2c8e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ord_edit.py:1639](../PYTHON/routes/forexe/ord_edit.py#L1639)
- FOREXE · ` _sterge_absentii ` · ` sql-41ef84603bb9877a2bb3b23a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ord_edit.py:1765](../PYTHON/routes/forexe/ord_edit.py#L1765)
- FOREXE · ` leaga_automat ` · ` sql-ea0f9999fd6e6a68b218e633 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ord_receptie_plati.py:125](../PYTHON/routes/forexe/ord_receptie_plati.py#L125)
- FOREXE · ` marcheaza_reconstituirile_nesigure ` · ` sql-262e153c39de494118cd1c10 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/prelucrare_asociere.py:1241](../PYTHON/routes/forexe/prelucrare_asociere.py#L1241)
- FOREXE · ` step7_actualizeaza_rezolvat ` · ` sql-8d74cd30fa6c130ed4cc450c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/prelucrare_pasi.py:1740](../PYTHON/routes/forexe/prelucrare_pasi.py#L1740)

### ` {{placeholders}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` build_select ` · ` sql-db07a8dcd1f482be266e214e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/angajament_dump.py:175](../PYTHON/routes/forexe/angajament_dump.py#L175)

### ` {{parametri}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KbotMobil · ` citeste_metadate ` · ` sql-3d5ab85829dd68c30b5df8f9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/KbotMobil/authors.py:41](../PYTHON/KbotMobil/authors.py#L41)

### ` {{k_marks}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- FOREXE · ` _ords_with_fields_signed ` · ` sql-42efffe7ee9e59ba3dd91660 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_flux_core.py:303](../PYTHON/routes/forexe/ddf_flux_core.py#L303)
- KbotMobil · ` read_commitment_names ` · ` sql-d6ae7db7e0b058e5b6184ddc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/KbotMobil/card_details.py:27](../PYTHON/KbotMobil/card_details.py#L27)
- KbotMobil · ` read_note_authors ` · ` sql-1031341c42c4e4fce8e6bf8c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/KbotMobil/card_details.py:44](../PYTHON/KbotMobil/card_details.py#L44)

### ` {{_in_clause(len(coduri))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` post_sumar_angajamente ` · ` sql-d8a28f6b02e00cfb7f0c0948 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/sumar_angajamente.py:114](../PYTHON/routes/forexe/sumar_angajamente.py#L114)

### ` {{_marcaje(articole)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _sablon ` · ` sql-3a7f436b96de7cf052f77a80 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py:82](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L82)

### ` {{_marcaje(ids)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- AVACONT · ` _parteneri ` · ` sql-91eea43bb21750239eadb413 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py:181](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L181)
- AVACONT · ` _nume_conturi ` · ` sql-04ebdc68076eec23c8d10058 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py:189](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L189)

### ` {{_marcaje(randuri)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _operatii ` · ` sql-f28adcce7c4f073e0a044eb0 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py:172](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L172)

### ` {{_marks(ids)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` _plan ` · ` sql-b05e1f92cab4cd35909b197f ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:61](../PYTHON/routes/vercon/archive.py#L61)

### ` {{_marks(len(ids_oper))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` primite_pe_evidentieri ` · ` sql-ead6898a734d2c20413d8ce5 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:166](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L166)

### ` {{_marks(len(ids_primita))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` operatii_legate ` · ` sql-d1486f533685eb4f3ab97b45 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:115](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L115)

### ` {{_marks(len(ids))}} `

Apariții în definiții **8** · în variante **0** · interogări **8**

- AVACONT · ` _copii ` · ` sql-eb5096872c6e286b970d6809 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py:28](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L28)
- AVACONT · ` _legaturi ` · ` sql-ac7785a12c25b42466bc07e8 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py:39](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L39)
- AVACONT · ` copii_de_operat ` · ` sql-248e0502f00870c531aaf0b1 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse.py:79](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse.py#L79)
- AVACONT · ` copii_de_operat ` · ` sql-15bde9e66790ae3da775c07d ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse.py:84](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse.py#L84)
- AVACONT · ` _facturi ` · ` sql-98359542b4128b70150f9bd3 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_ajutatoare.py:87](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_ajutatoare.py#L87)
- AVACONT · ` _parti ` · ` sql-71e55642f9ff3250520f814e ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_ajutatoare.py:146](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_ajutatoare.py#L146)
- AVACONT · ` calcul_contari ` · ` sql-36106ffaa2582f92567eb422 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_calcul.py:69](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_calcul.py#L69)
- AVACONT · ` calcul_contari ` · ` sql-c3d0c99cec9e1a8b9001a65d ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_calcul.py:142](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_calcul.py#L142)

### ` {{_marks(len(ordine))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _sterge_plata_completa ` · ` sql-15d3e057a0dfc75397774da9 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py:98](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L98)

### ` {{_marks(len(parte))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` primite_cu_receptie ` · ` sql-026d3fc8062c823b0f98a203 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:217](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L217)

### ` {{_marks(len(scoase_aici))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` elimina_burse ` · ` sql-c593aca11ae4ec89448942aa ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py:168](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L168)

### ` {{_marks(len(scoase))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _scoate_din_plata ` · ` sql-298030f6b73c425ee5d8552a ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py:129](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse_elimina.py#L129)

### ` {{_marks(part)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _held ` · ` sql-25042f6f49808f348faeddd6 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:175](../PYTHON/routes/admin_cli/unitati_proiect.py#L175)

### ` {{', '.join(['%s'] * len(_ROW_KEYS))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` calculate ` · ` sql-74ed37c948e56f568cb0f833 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/burse_stat/stat.py:108](../PYTHON/routes/avacont/introducere_date/burse_stat/stat.py#L108)

### ` {{', '.join(['%s'] * len(names))}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- e-Factura · ` client_insert ` · ` sql-7ab38c4f0f3de1dbfe16a78c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:118](../PYTHON/routes/efactura/facturi_store.py#L118)
- VERCON · ` ScopedRepository.insert ` · ` sql-c12e132a334f66d7a871a0ad ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:62](../PYTHON/routes/vercon/repository.py#L62)

### ` {{','.join(['%s'] * len(batch))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` rows ` · ` sql-41d30646cd94f4b755065af2 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/report_receipt_dates.py:47](../PYTHON/routes/vercon/report_receipt_dates.py#L47)

### ` {{','.join(['%s'] * len(hashes))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- ADECHIT · ` ingest ` · ` sql-73b84a1bbc69f12f1ac2f8bd ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/extras_intake.py:249](../PYTHON/routes/adechit/extras_intake.py#L249)

### ` {{','.join(['%s'] * len(idrevs))}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` repair ` · ` sql-43b10e7022c81dfae7213843 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:484](../PYTHON/routes/admin_cli/ddf_headers.py#L484)
- KBotAdmin · ` repair ` · ` sql-d790a04c7117e55328a8a164 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:492](../PYTHON/routes/admin_cli/ddf_headers.py#L492)

### ` {{','.join(['%s'] * len(ids))}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` summary_totals ` · ` sql-cf5f8de128ce36f9bb0ad898 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_invoice_view.py:68](../PYTHON/routes/vercon/receipt_invoice_view.py#L68)
- VERCON · ` documents ` · ` sql-ce65ae293fa3497cad1521fc ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/receipt_tree.py:43](../PYTHON/routes/vercon/receipt_tree.py#L43)

### ` {{','.join(['%s'] * len(keys))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- ADECHIT · ` Repository.insert ` · ` sql-55ba3f2bf7043e8687f66ce4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/repository.py:144](../PYTHON/routes/adechit/repository.py#L144)

### ` {{','.join(['%s'] * len(owned))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` receipt_saved ` · ` sql-8021e072135b82bec202c1b8 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/invoices.py:275](../PYTHON/routes/vercon/invoices.py#L275)

### ` {{','.join(['%s'] * len(part))}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` _links ` · ` sql-efb53254df42aecd84b063b4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/clasificatii_dubluri.py:72](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L72)
- KBotAdmin · ` repair ` · ` sql-084050366a56c5e3a160a488 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/clasificatii_dubluri.py:192](../PYTHON/routes/admin_cli/clasificatii_dubluri.py#L192)

### ` {{','.join(['%s'] * len(plan['idrhs']))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` repair ` · ` sql-4f0bdb1747210e699d2512a4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/receptii_lanturi.py:369](../PYTHON/routes/admin_cli/receptii_lanturi.py#L369)

### ` {{','.join(['%s'] * len(prefixes))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` apply ` · ` sql-3d3e4188ef1ea94b4a409853 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_product_cpv.py:29](../PYTHON/routes/vercon/efactura_product_cpv.py#L29)

### ` {{','.join(['%s'] * len(sending_ids))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` linked ` · ` sql-08acdbe37dd24ff7b319611a ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_receipts.py:34](../PYTHON/routes/vercon/efactura_receipts.py#L34)

### ` {{','.join(['%s'] * len(skip))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` find ` · ` sql-dab615dce9f459496193820e ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/invoice_twins.py:39](../PYTHON/routes/vercon/invoice_twins.py#L39)

### ` {{','.join(['%s'] * len(spellings))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` _bon_number_taken ` · ` sql-2867cbcb64ec70da302a7a44 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/documents.py:296](../PYTHON/routes/vercon/documents.py#L296)

### ` {{','.join(['%s'] * len(variants))}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` annotate ` · ` sql-ce846da7bcb268ecd857028d ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_mf_edit.py:15](../PYTHON/routes/vercon/receipt_mf_edit.py#L15)
- VERCON · ` annotate ` · ` sql-fa4d8db97d612638bbe1e3c7 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_mf_edit.py:27](../PYTHON/routes/vercon/receipt_mf_edit.py#L27)

### ` {{','.join(['%s'] * len(wanted))}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- KBotAdmin · ` repair ` · ` sql-3d5ec0c1392ece6abc2ad9b0 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:449](../PYTHON/routes/admin_cli/ddf_headers.py#L449)
- KBotAdmin · ` repair ` · ` sql-37b14c56cc1f93c02a292093 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/receptii_lanturi.py:330](../PYTHON/routes/admin_cli/receptii_lanturi.py#L330)
- VERCON · ` detail ` · ` sql-9f5dd65518ce0fdc41485852 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_queue.py:180](../PYTHON/routes/vercon/efactura_queue.py#L180)

### ` {{'%s'}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- KBotAdmin · ` _existing_optional ` · ` sql-231d63785205f2c6cffd5c61 ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/vercon_oi_golire.py:129](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L129)

### ` {{", ".join(["%s"] * len(_COLOANE))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` post_sumar_versiune ` · ` sql-262b51165a8a7769ce7a7b2d ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/sumar_angajamente_versiuni.py:250](../PYTHON/routes/forexe/sumar_angajamente_versiuni.py#L250)

### ` {{", ".join(["%s"] * len(chunk))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` _receptii_pe_factura ` · ` sql-f25fb5fe723bb09b01d987d2 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite.py:203](../PYTHON/routes/efactura/primite.py#L203)

### ` {{", ".join(["%s"] * len(clean))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` _cods_existente ` · ` sql-6bbfd3e3b726a820f51357a6 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite_ke_propuneri.py:113](../PYTHON/routes/efactura/primite_ke_propuneri.py#L113)

### ` {{", ".join(["%s"] * len(codes))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` _angajamente_candidate ` · ` sql-5d2039b816c3dd8ea76671ad ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite_ke.py:296](../PYTHON/routes/efactura/primite_ke.py#L296)

### ` {{", ".join(["%s"] * len(cods))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` _etichete ` · ` sql-52d1e435d93baaf5a11fc2d8 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite_ke_propuneri.py:121](../PYTHON/routes/efactura/primite_ke_propuneri.py#L121)

### ` {{", ".join(["%s"] * len(coloane))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` post_finantare_buget_trim ` · ` sql-9e36377ec2432b8a0bef60b5 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/forexe/finantare_buget_trim.py:356](../PYTHON/routes/forexe/finantare_buget_trim.py#L356)

### ` {{", ".join(["%s"] * len(conturi_istorice))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _context ` · ` sql-66d5cb5ca0a8666f7bcdd611 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py:57](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L57)

### ` {{", ".join(["%s"] * len(cpv))}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- e-Factura · ` _explicatii_linii.read ` · ` sql-3ed484c706a26dcb5ab3104b ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/efactura/primite.py:275](../PYTHON/routes/efactura/primite.py#L275)

### ` {{", ".join(["%s"] * len(id_cai))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` _register_unit.lambda ` · ` sql-68c526bcc60ee3fd2fa2cfe2 ` · ` sql.template ` · expresie Python. [PYTHON/routes/inregistrare/provizionare.py:641](../PYTHON/routes/inregistrare/provizionare.py#L641)

### ` {{", ".join(["%s"] * len(idexf))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` _linii_db_noi ` · ` sql-4388ee7c7e4257459e820e60 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/extrase.py:653](../PYTHON/routes/forexe/extrase.py#L653)

### ` {{", ".join(["%s"] * len(ids_oper))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` salveaza_facturi_plati ` · ` sql-007eba08ccbb3ca24f51cb45 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_facturi_plati.py:49](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_facturi_plati.py#L49)

### ` {{", ".join(["%s"] * len(ids_plata))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` get_burse_operatii ` · ` sql-edd050a149b026cf46325765 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/burse/burse.py:181](../PYTHON/routes/avacont/introducere_date/burse/burse.py#L181)

### ` {{", ".join(["%s"] * len(ids))}} `

Apariții în definiții **5** · în variante **2** · interogări **7**

- AVACONT · ` conturi_nepotrivite ` · ` sql-5dcbd6551c7070f0c9e749c8 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_reguli.py:155](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_reguli.py#L155)
- AVACONT · ` _verifica_conturi ` · ` sql-18d98b917b624bac9bf05a87 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/documente.py:194](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L194)
- e-Factura · ` messages_known ` · ` sql-b3c4c5c7afa92c9d48cd2b62 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/facturi_store.py:255](../PYTHON/routes/efactura/facturi_store.py#L255)
- e-Factura · ` _legaturi ` · ` sql-c517fdd12ce2d4727906b94f ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite_ke.py:244](../PYTHON/routes/efactura/primite_ke.py#L244)
- e-Factura · ` _nir_ale ` · ` sql-f4d95fa4aaa7dde489de8051 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/efactura/primite_vercon.py:101](../PYTHON/routes/efactura/primite_vercon.py#L101)
- e-Factura · ` _duplicate ` · ` sql-93ef74a12e0f7c3aaa36251b ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite_vercon.py:144](../PYTHON/routes/efactura/primite_vercon.py#L144)
- FOREXE · ` get_note_cab ` · ` sql-2d9faf59a1e774aedcd08534 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/note_cab.py:572](../PYTHON/routes/forexe/note_cab.py#L572)

### ` {{", ".join(["%s"] * len(names))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` _data_rows ` · ` sql-b3aeb8caeb39cb79955d691f ` · ` sql.template ` · expresie Python. [PYTHON/routes/setari.py:58](../PYTHON/routes/setari.py#L58)

### ` {{", ".join(["%s"] * len(parteneri_istorici))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _context ` · ` sql-6a19c0a4cd8c526ef62495b1 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py:62](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L62)

### ` {{", ".join(["%s"] * len(pleaca))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _verifica_edusal ` · ` sql-079c3a7445caa6a05a91314b ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/stat_salvare.py:110](../PYTHON/routes/avacont/introducere_date/salarii/stat_salvare.py#L110)

### ` {{", ".join(["%s"] * len(um))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` _explicatii_linii.read ` · ` sql-ce03016c479baa89f952fbcf ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/efactura/primite.py:283](../PYTHON/routes/efactura/primite.py#L283)

### ` {{",".join(["%s"] * len(wanted))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _check_tables ` · ` sql-35bfc6b6f22bb1792f451451 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:169](../PYTHON/routes/admin_cli/angajament_stergere.py#L169)

### ` {{", ".join(["%s"] * len(vizibile))}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` _revizii_din ` · ` sql-b34c7f4cb214e8bd52eb5126 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ddf_flux.py:60](../PYTHON/routes/forexe/ddf_flux.py#L60)

### ` {{"I.IdClsf IN (" + ", ".join(["%s"] * len(ids)) + ")"}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` _read_angajamente ` · ` sql-f82ade173079a09b1a61189f ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/clasificatii_edit.py:489](../PYTHON/routes/forexe/clasificatii_edit.py#L489)

### ` {{attendance}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- ADECHIT · ` Repository.situation_data ` · ` sql-ab52c69dfbec04f44737731a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:101](../PYTHON/routes/adechit/repository.py#L101)

### ` {{listed}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` load ` · ` sql-1ad6f486984abc37a9c354b7 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/depreciation_source.py:41](../PYTHON/routes/vercon/depreciation_source.py#L41)
- VERCON · ` load ` · ` sql-07c397ca7bc03a91bd8e6521 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/depreciation_source.py:49](../PYTHON/routes/vercon/depreciation_source.py#L49)

### ` {{people}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- ADECHIT · ` Repository.situation_data ` · ` sql-c7c3e6999eed6cc2ba2a337d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:100](../PYTHON/routes/adechit/repository.py#L100)

### ` {{s2}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- FOREXE · ` _desprinde_capturi ` · ` sql-6d9f9f445839bc67bc8a450e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/rezervari_legaturi.py:204](../PYTHON/routes/forexe/rezervari_legaturi.py#L204)
- FOREXE · ` _desprinde_capturi ` · ` sql-41e1cacaffd344a5522c614a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/rezervari_legaturi.py:205](../PYTHON/routes/forexe/rezervari_legaturi.py#L205)

### ` {{sabloane_lg}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` _scrie_graf ` · ` sql-1c398c9fd73a98e281f790e9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:2283](../PYTHON/routes/forexe/ddf_edit.py#L2283)

### ` {{sabloane_rz}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` _scrie_graf ` · ` sql-f27c7919160330c5b5d7af0e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:2271](../PYTHON/routes/forexe/ddf_edit.py#L2271)

### ` {{sabloane}} `

Apariții în definiții **5** · în variante **0** · interogări **5**

- FOREXE · ` _rezolva_clasificatii ` · ` sql-9fdc51b389b2834e6c82642c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:1823](../PYTHON/routes/forexe/ddf_edit.py#L1823)
- FOREXE · ` _sterge_absentii ` · ` sql-b33a0ab80bcfd0b12fc1cd62 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:1892](../PYTHON/routes/forexe/ddf_edit.py#L1892)
- FOREXE · ` _scrie_graf ` · ` sql-4bad9cbd5d90e4b9d4043642 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:2248](../PYTHON/routes/forexe/ddf_edit.py#L2248)
- FOREXE · ` sincronizeaza_parteneri ` · ` sql-b69489bb6af12ea7f3ee3c1c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_parteneri.py:218](../PYTHON/routes/forexe/ddf_parteneri.py#L218)
- FOREXE · ` _desprinde_capturi ` · ` sql-2a02dce0bcb8c172fbc814da ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/rezervari_legaturi.py:197](../PYTHON/routes/forexe/rezervari_legaturi.py#L197)

### ` {{semne}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- AVACONT · ` clasificatii ` · ` sql-14a8386201aa1bab528c60a0 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/dispozitii/reguli.py:129](../PYTHON/routes/avacont/introducere_date/dispozitii/reguli.py#L129)
- FOREXE · ` post_operatiuni_omitere ` · ` sql-8f6527d53c8a19586761f74e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/operatiuni.py:344](../PYTHON/routes/forexe/operatiuni.py#L344)

## Clauze WHERE și filtre compuse

### ` {{where}} `

Apariții în definiții **28** · în variante **1** · interogări **29**

- ADECHIT · ` Repository.rows ` · ` sql-5660248b5d9ee06b565b497b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:80](../PYTHON/routes/adechit/repository.py#L80)
- ADECHIT · ` Repository.carried_balances ` · ` sql-aa4fd3420a6573cdd3277b1c ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/repository.py:186](../PYTHON/routes/adechit/repository.py#L186)
- AVACONT · ` operatii ` · ` sql-000b31312a8860342a3ccd10 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/modificare_date/operatii/citire.py:49](../PYTHON/routes/avacont/modificare_date/operatii/citire.py#L49)
- AVACONT · ` facturi_ale_operatiilor ` · ` sql-6b048fe62ae5d95eb4440515 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/modificare_date/operatii/citire.py:83](../PYTHON/routes/avacont/modificare_date/operatii/citire.py#L83)
- AVACONT · ` facturi_ale_operatiilor ` · ` sql-3a48d1d50f8b246172d799eb ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/modificare_date/operatii/citire.py:86](../PYTHON/routes/avacont/modificare_date/operatii/citire.py#L86)
- AVACONT · ` _operatii ` · ` sql-a0cc260cd5fcd7cc1ae4425d ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/modificare_date/operatii/stergere.py:62](../PYTHON/routes/avacont/modificare_date/operatii/stergere.py#L62)
- Chat K-BOT · ` Repository.messages ` · ` sql-7834e17566fd620ec6bed2da ` · ` sql.template ` · expresie Python. [PYTHON/routes/chat/repository.py:111](../PYTHON/routes/chat/repository.py#L111)
- e-Factura · ` angajamente ` · ` sql-0d71ca6730b99c9145797db4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite_ke.py:383](../PYTHON/routes/efactura/primite_ke.py#L383)
- e-Factura · ` lista_ddf ` · ` sql-37c848c3dcdd35dc977bbe6e ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite.py:454](../PYTHON/routes/efactura/primite.py#L454)
- KBotAdmin · ` _page ` · ` sql-e1cd52678d9901c055fe8b4d ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333)
- KBotAdmin · ` cmd_db_distinct ` · ` sql-f313168ca980b012e61fcdc0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:485](../PYTHON/routes/admin_cli/admin_dbview.py#L485)
- KBotAdmin · ` cmd_db_cell ` · ` sql-9950be9410745890c814d5c0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:532](../PYTHON/routes/admin_cli/admin_dbview.py#L532)
- KBotAdmin · ` build_plan ` · ` sql-99f89968583cb06d51ca336c ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:183](../PYTHON/routes/admin_cli/admin_demo.py#L183)
- KBotAdmin · ` cmd_accounts ` · ` sql-4d2c9c1028c4ecdda7f39bfe ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_rights.py:16](../PYTHON/routes/admin_cli/admin_rights.py#L16)
- KBotAdmin · ` _count ` · ` sql-99394527cc1668dd125a807a ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:189](../PYTHON/routes/admin_cli/angajament_stergere.py#L189)
- KBotAdmin · ` repair ` · ` sql-2e34c4ea0f1f33d90d417707 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:494](../PYTHON/routes/admin_cli/ddf_headers.py#L494)
- KBotAdmin · ` cmd_rows ` · ` sql-6b59abebaa7f5c08b1c606f0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:290](../PYTHON/routes/admin_cli/journal_page.py#L290)
- KBotAdmin · ` _count ` · ` sql-13f04f716a1a2096715d8032 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/vercon_oi_golire.py:184](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L184)
- KBotAdmin · ` _reset_counters ` · ` sql-e625403b77ae4ae68a6e0bdf ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:307](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L307)
- VERCON · ` _counter_series ` · ` sql-2dc60f9758497ad812d9a9f8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:125](../PYTHON/routes/vercon/archive.py#L125)
- VERCON · ` purge ` · ` sql-103841578050d90caff8ee89 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:197](../PYTHON/routes/vercon/archive.py#L197)
- VERCON · ` purge ` · ` sql-154a5a2f0ed11ae269e7280a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:203](../PYTHON/routes/vercon/archive.py#L203)
- VERCON · ` read ` · ` sql-2594dd2234812a514add1a71 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/cpv_catalog.py:63](../PYTHON/routes/vercon/cpv_catalog.py#L63)
- VERCON · ` read ` · ` sql-d6210d5bf490549661e48b82 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/cpv_catalog.py:65](../PYTHON/routes/vercon/cpv_catalog.py#L65)
- VERCON · ` statement ` · ` sql-09c20ea0b474337c19dc7394 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40)
- VERCON · ` register_rows ` · ` sql-91e106f6444319efce06088b ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/oi_custody.py:80](../PYTHON/routes/vercon/oi_custody.py#L80)
- VERCON · ` months ` · ` sql-cb635b0ad5ea9bee7eb52486 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_tree.py:30](../PYTHON/routes/vercon/receipt_tree.py#L30)
- VERCON · ` documents ` · ` sql-8548071fc631b83a30fd1d81 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_tree.py:55](../PYTHON/routes/vercon/receipt_tree.py#L55)
- VERCON · ` execute.scoped ` · ` sql-9cdc578127389b3064f99283 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/report_query.py:101](../PYTHON/routes/vercon/report_query.py#L101)

### ` {{wsql}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` ScopedRepository.update ` · ` sql-6917959040f7facc4bd5ff59 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:76](../PYTHON/routes/vercon/repository.py#L76)
- VERCON · ` ScopedRepository.delete ` · ` sql-1c76a3dac7b06a7476e938ec ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:84](../PYTHON/routes/vercon/repository.py#L84)

### ` {{filtru}} `

Apariții în definiții **1** · în variante **4** · interogări **5**

- FOREXE · ` _refuza_revizii_in_trimitere ` · ` sql-21e5000df5cf47ecdc626926 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ddf_edit.py:1933](../PYTHON/routes/forexe/ddf_edit.py#L1933)
- FOREXE · ` get_operatiuni_necorelate ` · ` sql-bd964f86e84a844e5a1942fa ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/operatiuni.py:291](../PYTHON/routes/forexe/operatiuni.py#L291)
- FOREXE · ` motiv_zi_goala ` · ` sql-f1c32e7eb973b71925073658 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ord_edit.py:517](../PYTHON/routes/forexe/ord_edit.py#L517)
- FOREXE · ` citeste_zile ` · ` sql-3ba9d5c415fac01a9d3c98be ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ord_edit.py:576](../PYTHON/routes/forexe/ord_edit.py#L576)
- FOREXE · ` _randuri_in_asteptare ` · ` sql-0870334f03ad547df0de7aaf ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ord_receptie_plati.py:86](../PYTHON/routes/forexe/ord_receptie_plati.py#L86)

### ` {{conditie}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- AVACONT · ` get_burse_beneficiari ` · ` sql-4660209a15ea7c18106563ff ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/burse/burse.py:244](../PYTHON/routes/avacont/introducere_date/burse/burse.py#L244)
- AVACONT · ` _sterge ` · ` sql-5bf596e63dd009ea58b1e4d1 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/documente.py:401](../PYTHON/routes/avacont/introducere_date/salarii/documente.py#L401)
- AVACONT · ` _sablon ` · ` sql-1d715c049317bf5c6eec881c ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py:78](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L78)
- AVACONT · ` _sold_partener ` · ` sql-7d80eed7812cd1afbce748d4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/modificare_date/operatii/lista.py:126](../PYTHON/routes/avacont/modificare_date/operatii/lista.py#L126)

### ` {{condition}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- Servicii comune K-BOT · ` _owned ` · ` sql-0bfad494482a1ff23076904a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:260](../PYTHON/utils/partner_accounts.py#L260)
- Servicii comune K-BOT · ` _only_implicit ` · ` sql-25ff592a714e86e8bb0f1ba8 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:272](../PYTHON/utils/partner_accounts.py#L272)
- VERCON · ` _branch ` · ` sql-d2db8e4b5a0ca92882b103a2 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/cpv_catalog.py:37](../PYTHON/routes/vercon/cpv_catalog.py#L37)

### ` {{clause}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- ADECHIT · ` association_rows ` · ` sql-562d947dab30c14fe50cad2f ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/bank_associations.py:310](../PYTHON/routes/adechit/bank_associations.py#L310)
- ADECHIT · ` Repository.situation_data ` · ` sql-2bb193e02ed1824e337ff9fc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:112](../PYTHON/routes/adechit/repository.py#L112)

### ` {{predicate}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` load ` · ` sql-07c397ca7bc03a91bd8e6521 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/depreciation_source.py:49](../PYTHON/routes/vercon/depreciation_source.py#L49)

### ` {{_loose_where(clsf)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` _loose_rows ` · ` sql-2fb60962fd5342220a7a7b53 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:227](../PYTHON/routes/admin_cli/unitati_proiect.py#L227)
- KBotAdmin · ` _move ` · ` sql-68f5e06b5db40cf7a1711ac6 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:375](../PYTHON/routes/admin_cli/unitati_proiect.py#L375)

### ` {{' AND '.join(clauses)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- ADECHIT · ` available ` · ` sql-236c7e8e835e72f498216259 ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/bank_associations.py:81](../PYTHON/routes/adechit/bank_associations.py#L81)
- VERCON · ` candidates ` · ` sql-29415ee30915c7c006a8a6ef ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/invoices.py:111](../PYTHON/routes/vercon/invoices.py#L111)

### ` {{' AND '.join(filters)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` allocations ` · ` sql-e387ac7b0c4081110d76eddb ` · ` sql.template ` · expresie Python. [PYTHON/utils/vercon_efactura.py:73](../PYTHON/utils/vercon_efactura.py#L73)

### ` {{' AND '.join(predicates)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` execute ` · ` sql-cf4547d136f13b089d22ad76 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/report_query.py:115](../PYTHON/routes/vercon/report_query.py#L115)

### ` {{' OR '.join(where)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _count ` · ` sql-c7ddad8a7ae13653abcc1438 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/ddf_headers.py:187](../PYTHON/routes/admin_cli/ddf_headers.py#L187)

### `` {{''.join(f' AND `{key}`=%s' for key in filters)}} ``

Apariții în definiții **1** · în variante **0** · interogări **1**

- ADECHIT · ` Repository.rows ` · ` sql-326c291fc83ab425be905d3d ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/repository.py:79](../PYTHON/routes/adechit/repository.py#L79)

### ` {{'AND ' + ' AND '.join(filters) + ' ' if filters else ''}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` listing ` · ` sql-270ccdda5011c917f49fa524 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/efactura_queue.py:105](../PYTHON/routes/vercon/efactura_queue.py#L105)

### ` {{'WHERE ' + ' AND '.join(filters) if filters else ''}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` allocations ` · ` sql-694e55880b77d1d94b44318b ` · ` sql.template ` · expresie condițională Python. [PYTHON/utils/vercon_efactura.py:55](../PYTHON/utils/vercon_efactura.py#L55)

### ` {{" AND " + condition if condition else ""}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _body ` · ` sql-c27eb589c9942dd693722142 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/admin_cli/journal_triggers.py:202](../PYTHON/routes/admin_cli/journal_triggers.py#L202)

### ` {{" AND ".join("%s = %%s" % _q(c) for c in pk)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` cmd_db_cell ` · ` sql-99ee3881d8ee3eed54617965 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/admin_dbview.py:522](../PYTHON/routes/admin_cli/admin_dbview.py#L522)

### ` {{" AND ".join(main_where_parts)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` get_angajamente ` · ` sql-9bb7d5edcd1e3f0f136dc809 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/angajamente.py:145](../PYTHON/routes/forexe/angajamente.py#L145)

### ` {{" AND ".join(parts)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _where ` · ` sql-79f6bb70e463a43ef0b3ca77 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/admin_dbview.py:260](../PYTHON/routes/admin_cli/admin_dbview.py#L260)

### ` {{" AND ".join(where)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- e-Factura · ` lista ` · ` sql-0c4203fa4ccb24c317b1dcb1 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite.py:163](../PYTHON/routes/efactura/primite.py#L163)
- KBotAdmin · ` cmd_audit ` · ` sql-db24b602fb42ca25fc96be3a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:898](../PYTHON/routes/admin_cli/admin_cli.py#L898)

### ` {{" AND I.CodAI = %s" if one_ai else ""}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` fill_children_sql ` · ` sql-b51445fd89986e25d3b6a6fb ` · ` sql.template ` · expresie condițională Python. [PYTHON/utils/clsf_pair.py:114](../PYTHON/utils/clsf_pair.py#L114)

### ` {{"TRIM(CNP)=%s" if by_cnp else "IDP=%s"}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` list_payments ` · ` sql-3ebb4af9d97cb273a2649c48 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/admin_cli/adechit_muta_plata.py:215](../PYTHON/routes/admin_cli/adechit_muta_plata.py#L215)

### ` {{cond[0]}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` delete.run ` · ` sql-c02d0e80ae7058facde0a400 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:223](../PYTHON/routes/admin_cli/angajament_stergere.py#L223)

### ` {{conditie_cont}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _context ` · ` sql-b0f316142e688055100230cd ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py:58](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L58)

### ` {{conditie_partener}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _context ` · ` sql-eef1c740180cf2ae41295c9d ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py:63](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L63)

### ` {{extra}} `

Apariții în definiții **5** · în variante **0** · interogări **5**

- VERCON · ` load ` · ` sql-0be609a2b422f2f831d545a5 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/depreciation_source.py:14](../PYTHON/routes/vercon/depreciation_source.py#L14)
- VERCON · ` latest ` · ` sql-a0998d9982c785c5558dd2ac ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/document_order.py:17](../PYTHON/routes/vercon/document_order.py#L17)
- VERCON · ` number_neighbours ` · ` sql-9b63599522e30e54df47b89a ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/document_order.py:45](../PYTHON/routes/vercon/document_order.py#L45)
- VERCON · ` get_document ` · ` sql-991d0e1671b82345cf266016 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/documents.py:222](../PYTHON/routes/vercon/documents.py#L222)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)

### ` {{filtru_idrh}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` capturi_receptiilor ` · ` sql-43ecca2509d6ece619afdcd6 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/ord_edit.py:862](../PYTHON/routes/forexe/ord_edit.py#L862)

### ` {{orphan_where_extra}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` get_angajamente ` · ` sql-9bb7d5edcd1e3f0f136dc809 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/angajamente.py:145](../PYTHON/routes/forexe/angajamente.py#L145)

### ` {{where_cod.format('FX_Receptii_R')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _load ` · ` sql-536fd23caaf48ec82e42e80f ` · ` sql.template ` · transformare Python. [PYTHON/routes/admin_cli/receptii_lanturi.py:104](../PYTHON/routes/admin_cli/receptii_lanturi.py#L104)

### ` {{where_cod.format('FX_Receptii_RHR')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _load ` · ` sql-b5753469efe265682550d954 ` · ` sql.template ` · transformare Python. [PYTHON/routes/admin_cli/receptii_lanturi.py:107](../PYTHON/routes/admin_cli/receptii_lanturi.py#L107)

### ` {{where_cod.format('H')}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` _load ` · ` sql-5066ff742ef00524f87474b4 ` · ` sql.template ` · transformare Python. [PYTHON/routes/admin_cli/receptii_lanturi.py:115](../PYTHON/routes/admin_cli/receptii_lanturi.py#L115)
- KBotAdmin · ` _load ` · ` sql-047e47c6e6f8f399932adc31 ` · ` sql.template ` · transformare Python. [PYTHON/routes/admin_cli/receptii_lanturi.py:120](../PYTHON/routes/admin_cli/receptii_lanturi.py#L120)

### ` {{_ANTETE_FILTRU_COD if cod is not None else ""}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` get_extrase_lista ` · ` sql-6612c5de2845f8c5c43a49ba ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/extrase_lista.py:173](../PYTHON/routes/forexe/extrase_lista.py#L173)

### ` {{_OPERATIUNI_FILTRU_COD if cod is not None else ""}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` get_extrase_lista ` · ` sql-530eb847cd2600fe7627c34f ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/extrase_lista.py:177](../PYTHON/routes/forexe/extrase_lista.py#L177)

### ` {{filtru_antet}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` _analizeaza ` · ` sql-a9a2f5b02a91a8bf06004c6f ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ddf_program.py:132](../PYTHON/routes/forexe/ddf_program.py#L132)

### ` {{filtru_c.replace("R.", "P.")}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` gaseste_receptii_nepotrivite ` · ` sql-8406668426f7537a13ac2d79 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/receptii_cumulat.py:148](../PYTHON/routes/forexe/receptii_cumulat.py#L148)

### ` {{filtru_r}} `

Apariții în definiții **0** · în variante **2** · interogări **2**

- FOREXE · ` gaseste_receptii_nepotrivite ` · ` sql-091c9caf38f80c57e140ecc2 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/receptii_cumulat.py:130](../PYTHON/routes/forexe/receptii_cumulat.py#L130)
- FOREXE · ` gaseste_legaturi_gresite ` · ` sql-875227a37081e6fd03d380b7 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/rezervari_legaturi.py:100](../PYTHON/routes/forexe/rezervari_legaturi.py#L100)

### ` {{filtru_sa}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` gaseste_legaturi_gresite ` · ` sql-bcf784dab4c959083c0f3c8f ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/rezervari_legaturi.py:105](../PYTHON/routes/forexe/rezervari_legaturi.py#L105)

### ` {{_cond_h("H4")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · nivel de modul · ` sql-e98e0e308e7d04474f62a412 ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite_ke.py:146](../PYTHON/routes/efactura/primite_ke.py#L146)

### ` {{c_ddf[0]}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` _sets ` · ` sql-cb9cb5e2b777ed89d06b1c6e ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:72](../PYTHON/routes/admin_cli/angajament_stergere.py#L72)
- KBotAdmin · ` delete ` · ` sql-7872a44ede9ac54b9788ffe3 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:214](../PYTHON/routes/admin_cli/angajament_stergere.py#L214)

### ` {{c_drop[0]}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _note_steps ` · ` sql-6c134e7830e184ab3fc5413a ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:158](../PYTHON/routes/admin_cli/angajament_stergere.py#L158)

### ` {{c_nc[0]}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _note_steps ` · ` sql-da267ebbf4531915e591ae60 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:155](../PYTHON/routes/admin_cli/angajament_stergere.py#L155)

### ` {{c_rr[0]}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _sets ` · ` sql-c429c0bfca3722b72d69adf2 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:77](../PYTHON/routes/admin_cli/angajament_stergere.py#L77)

### ` {{c[0]}} `

Apariții în definiții **7** · în variante **0** · interogări **7**

- KBotAdmin · ` _sets ` · ` sql-f6c4b357d4e085fc5f791e59 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:79](../PYTHON/routes/admin_cli/angajament_stergere.py#L79)
- KBotAdmin · ` _sets ` · ` sql-e2ce0c3171a72f466c6798cd ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:81](../PYTHON/routes/admin_cli/angajament_stergere.py#L81)
- KBotAdmin · ` _sets ` · ` sql-263fff0ecf475e759df6cbd5 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:83](../PYTHON/routes/admin_cli/angajament_stergere.py#L83)
- KBotAdmin · ` _sets ` · ` sql-82c8df533cfe2d8cd8ad7fe9 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:85](../PYTHON/routes/admin_cli/angajament_stergere.py#L85)
- KBotAdmin · ` _sets ` · ` sql-6a7bfa783de32c03309c2c2b ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:87](../PYTHON/routes/admin_cli/angajament_stergere.py#L87)
- KBotAdmin · ` _sets ` · ` sql-08f4d04f5b31343ca0e8cad8 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:89](../PYTHON/routes/admin_cli/angajament_stergere.py#L89)
- KBotAdmin · ` _sets ` · ` sql-be506b45b4cc12747c1a171b ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/angajament_stergere.py:91](../PYTHON/routes/admin_cli/angajament_stergere.py#L91)

### ` {{here[0][2]}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _cascade.walk ` · ` sql-28d2be0df19435d72fd22463 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/journal_triggers.py:183](../PYTHON/routes/admin_cli/journal_triggers.py#L183)

### ` {{bots}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` cmd_visits ` · ` sql-26c3ce3e2084e277987d335e ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:914](../PYTHON/routes/admin_cli/admin_cli.py#L914)

## Contextul de unitate, subunitate și exercițiu

### ` {{sub}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- ADECHIT · ` Repository.situation_data ` · ` sql-480f09e8de01cc0152d62c34 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:99](../PYTHON/routes/adechit/repository.py#L99)
- ADECHIT · ` Repository.situation_data ` · ` sql-c7c3e6999eed6cc2ba2a337d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:100](../PYTHON/routes/adechit/repository.py#L100)
- ADECHIT · ` Repository.situation_data ` · ` sql-ab52c69dfbec04f44737731a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:101](../PYTHON/routes/adechit/repository.py#L101)
- ADECHIT · ` Repository.situation_data ` · ` sql-2bb193e02ed1824e337ff9fc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/adechit/repository.py:112](../PYTHON/routes/adechit/repository.py#L112)

### ` {{unit}} `

Apariții în definiții **3** · în variante **0** · interogări **2**

- Servicii comune K-BOT · ` problem_sql ` · ` sql-a2d6e8e3229903782bd889e8 ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/utils/clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157)
- Servicii comune K-BOT · ` fill_sql ` · ` sql-c393a34a6ed79f101868b1ec ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:171](../PYTHON/utils/clsf_pair.py#L171)

### ` {{exercise}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` active_month ` · ` sql-b7888f4bb7af0bb41e40cc4e ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/consumption_period.py:19](../PYTHON/routes/vercon/consumption_period.py#L19)
- VERCON · ` active_month ` · ` sql-82af44f2e28807f3392dfb9f ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/consumption_period.py:25](../PYTHON/routes/vercon/consumption_period.py#L25)

### ` {{_IN_UNIT}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` id_in_unit ` · ` sql-f0f03b8594cbc411a3129a1e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:92](../PYTHON/utils/furnizori.py#L92)

### ` {{_SC}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` _plan ` · ` sql-3318b85c54b411a8e550dd8a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/archive.py:75](../PYTHON/routes/vercon/archive.py#L75)

### ` {{SC}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _list_gestiuni ` · ` sql-5cc939c915775801a371b281 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:256](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L256)

### ` {{SCOPE}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blocker ` · ` sql-0f65cf3aeeed5de521b4cdc9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/admin_cli/vercon_bc_delete.py:100](../PYTHON/routes/admin_cli/vercon_bc_delete.py#L100)

### ` {{"" if comuna else " AND IdSubunitate = %s"}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` _numar_liber ` · ` sql-1a5dd27f3c1b1abbad5210b9 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py:41](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_opuri.py#L41)

### ` {{"" if comuna else " WHERE IdSubunitate = %s"}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- AVACONT · ` numar_op_urmator ` · ` sql-3187bba4700e87d64d366ef6 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:80](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L80)
- AVACONT · ` numar_op_urmator ` · ` sql-37159d513de8b648bf64105f ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:81](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L81)

### ` {{NoteC.SQL_UNITATI_SURSEI}} `

Apariții în definiții **6** · în variante **0** · interogări **6**

- AVACONT · ` get_facturi_plati_context ` · ` sql-6b84c94d277e9810571602e2 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/facturi_plati.py:93](../PYTHON/routes/avacont/introducere_date/operatii/facturi_plati.py#L93)
- AVACONT · ` _context ` · ` sql-eef1c740180cf2ae41295c9d ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py:63](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L63)
- AVACONT · ` partener_dupa_cnp ` · ` sql-fb8772a9f23032efcff9160b ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse.py:116](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_burse.py#L116)
- AVACONT · ` get_operatii_diverse_context ` · ` sql-30849548c059a700622691cf ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/op9.py:100](../PYTHON/routes/avacont/introducere_date/operatii/op9.py#L100)
- AVACONT · ` _clasificatii ` · ` sql-5f1811f9760b68d6ad31b543 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py:91](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L91)
- AVACONT · ` forme ` · ` sql-558e50a682cf333f1dac231b ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py:231](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L231)

### ` {{units_source(cursor)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` supplier ` · ` sql-30f09e31b7f4ea27410f7249 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/bu_catalog.py:45](../PYTHON/routes/vercon/bu_catalog.py#L45)
- VERCON · ` _unit ` · ` sql-5297c540cec686866915075e ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_create.py:62](../PYTHON/routes/vercon/supplier_create.py#L62)

### ` {{' AND IdMasina=%s' if scoped is not None else ''}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` check ` · ` sql-bb4b627992f0077717017fd3 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/consumption_number.py:9](../PYTHON/routes/vercon/consumption_number.py#L9)

### ` {{oi_custody.document_where(family)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` _forget ` · ` sql-cc45e7dac50124a32af88d07 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/oi.py:234](../PYTHON/routes/vercon/oi.py#L234)

## Filtrarea unităților marcate ca proiect

### ` {{not_project("C.IdUnitate")}} `

Apariții în definiții **4** · în variante **0** · interogări **3**

- FOREXE · nivel de modul · ` sql-f4231edf700c4f8957568bee ` · ` sql.template ` · expresie Python · 2 apariții. [PYTHON/routes/forexe/clasificatii_edit.py:757](../PYTHON/routes/forexe/clasificatii_edit.py#L757)
- FOREXE · nivel de modul · ` sql-d57fe77106a265870bb0029a ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/ddf_edit.py:1179](../PYTHON/routes/forexe/ddf_edit.py#L1179)
- FOREXE · nivel de modul · ` sql-31ed1de1ebda591c8d8dfcbf ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/ddf_edit.py:1198](../PYTHON/routes/forexe/ddf_edit.py#L1198)

### ` {{not_project("Clasificatii.IdUnitate")}} `

Apariții în definiții **10** · în variante **0** · interogări **10**

- AVACONT · ` get_sabloane_operatii ` · ` sql-c9509f50f25762992246f54c ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/configurari/sablon_operatii/sablon_operatii.py:108](../PYTHON/routes/avacont/configurari/sablon_operatii/sablon_operatii.py#L108)
- AVACONT · ` get_sabloane_operatii ` · ` sql-379c958546bc0d94dc807cf3 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/configurari/sablon_operatii/sablon_operatii.py:120](../PYTHON/routes/avacont/configurari/sablon_operatii/sablon_operatii.py#L120)
- AVACONT · ` _scrie_linii ` · ` sql-25ba44a90cf478667bd07f53 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/configurari/sablon_operatii/sablon_operatii.py:338](../PYTHON/routes/avacont/configurari/sablon_operatii/sablon_operatii.py#L338)
- AVACONT · ` get_sabloane_salarii ` · ` sql-ddcf5a83c5e2dcdce0f0ad74 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/configurari/sablon_salarii/sablon_salarii.py:97](../PYTHON/routes/avacont/configurari/sablon_salarii/sablon_salarii.py#L97)
- AVACONT · ` _context ` · ` sql-7350201bce7533b0a5736166 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py:52](../PYTHON/routes/avacont/introducere_date/operatii/note_manuale.py#L52)
- AVACONT · ` _clasificatii ` · ` sql-1ea7ea815d74bd5ad2276ac1 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_ajutatoare.py:120](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_ajutatoare.py#L120)
- AVACONT · ` get_opuri_clasificatii ` · ` sql-dac84839b804580b2cf8d7cc ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/opuri.py:220](../PYTHON/routes/avacont/introducere_date/operatii/opuri.py#L220)
- FOREXE · ` get_clasificatii_nomenclator ` · ` sql-c5d46b3b0efe29d3910471e2 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/clasificatii_edit.py:728](../PYTHON/routes/forexe/clasificatii_edit.py#L728)
- FOREXE · nivel de modul · ` sql-4c6267deaf35fe90d12005b7 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/parteneri_edit.py:138](../PYTHON/routes/forexe/parteneri_edit.py#L138)
- FOREXE · nivel de modul · ` sql-05312f92f06e9cc0da3aa330 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/prelucrare_unitate.py:440](../PYTHON/routes/forexe/prelucrare_unitate.py#L440)

## Filtrarea recepțiilor șterse

### ` {{fara_receptii_sterse("H", "%s")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · nivel de modul · ` sql-116f4b36fdc39688f294b017 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/ord_edit.py:300](../PYTHON/routes/forexe/ord_edit.py#L300)

### ` {{fara_receptii_sterse("H")}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- FOREXE · nivel de modul · ` sql-92ada38cae4e736664ff8e0c ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/receptii_cumulat.py:62](../PYTHON/routes/forexe/receptii_cumulat.py#L62)
- FOREXE · ` _sql_randuri ` · ` sql-320b37d7b97901c65be41ed4 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/sumar_angajamente.py:63](../PYTHON/routes/forexe/sumar_angajamente.py#L63)
- FOREXE · nivel de modul · ` sql-ce82686f3226ca706619d405 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/sumar.py:118](../PYTHON/routes/forexe/sumar.py#L118)

### ` {{fara_receptii_sterse("lh")}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- FOREXE · nivel de modul · ` sql-8a46dbca11730309fe0cec8e ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/tree.py:53](../PYTHON/routes/forexe/tree.py#L53)
- FOREXE · nivel de modul · ` sql-228ae7185495e22d9812575f ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/tree.py:107](../PYTHON/routes/forexe/tree.py#L107)

## Coduri fiscale, conturi și furnizori

### ` {{_fiscal_sql("p.CodFiscal")}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` partners ` · ` sql-35bbcd89ca84635e6933381c ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/facturi_plati_cui.py:100](../PYTHON/routes/admin_cli/facturi_plati_cui.py#L100)
- KBotAdmin · ` check ` · ` sql-f39f33192a7ffb6095ef4b46 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/facturi_plati_cui.py:124](../PYTHON/routes/admin_cli/facturi_plati_cui.py#L124)

### ` {{associations.fiscal_sql("p.CodFiscal")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` parteneri ` · ` sql-5fda2ab3841c417ed4273eea ` · ` sql.template ` · expresie Python. [PYTHON/routes/efactura/primite_parteneri.py:24](../PYTHON/routes/efactura/primite_parteneri.py#L24)

### ` {{fiscal_sql('f.CuiNormalizat')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` allocations ` · ` sql-694e55880b77d1d94b44318b ` · ` sql.template ` · expresie Python. [PYTHON/utils/vercon_efactura.py:55](../PYTHON/utils/vercon_efactura.py#L55)

### ` {{fiscal}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` relation ` · ` sql-b37e3074ffaaae86c0a9118c ` · ` sql.template ` · expresie Python · 2 apariții. [PYTHON/utils/vercon_suppliers.py:50](../PYTHON/utils/vercon_suppliers.py#L50)

### ` {{partner_links.fiscal_sql('CodFiscal')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` propagate_to_same_cf ` · ` sql-85dfe269e26e7c2dcf402037 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:411](../PYTHON/routes/forexe/parteneri_edit.py#L411)

### ` {{partner_links.fiscal_sql('P.CodFiscal')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · nivel de modul · ` sql-9136f09dc0323b6034b52c73 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:147](../PYTHON/routes/forexe/parteneri_edit.py#L147)

### ` {{partner_links.fiscal_sql('Q.CodFiscal')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · nivel de modul · ` sql-9136f09dc0323b6034b52c73 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:147](../PYTHON/routes/forexe/parteneri_edit.py#L147)

### ` {{partner_links.fiscal_sql("CodFiscal")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` _partener_dupa_cui ` · ` sql-7c745cce8d4895f1fc2ea490 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/ord_edit.py:1051](../PYTHON/routes/forexe/ord_edit.py#L1051)

### ` {{partner_links.fiscal_sql("P.CodFiscal")}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- FOREXE · nivel de modul · ` sql-ccc7b5a999c526ccdede9155 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/angajament_dump.py:106](../PYTHON/routes/forexe/angajament_dump.py#L106)
- FOREXE · nivel de modul · ` sql-dbf6c28c97fb7fcbb2cc0cda ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/parteneri_edit.py:108](../PYTHON/routes/forexe/parteneri_edit.py#L108)
- FOREXE · nivel de modul · ` sql-ce82686f3226ca706619d405 ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/sumar.py:118](../PYTHON/routes/forexe/sumar.py#L118)

### ` {{_norm_sql(col)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _verify ` · ` sql-a52702123451ed7c2ba59488 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_demo.py:333](../PYTHON/routes/admin_cli/admin_demo.py#L333)

### ` {{acc}} `

Apariții în definiții **7** · în variante **0** · interogări **2**

- Servicii comune K-BOT · ` problem_sql ` · ` sql-a2d6e8e3229903782bd889e8 ` · ` sql.template ` · expresie Python într-un f-string · 4 apariții. [PYTHON/utils/clsf_pair.py:157](../PYTHON/utils/clsf_pair.py#L157)
- Servicii comune K-BOT · ` fill_sql ` · ` sql-c393a34a6ed79f101868b1ec ` · ` sql.template ` · expresie Python într-un f-string · 3 apariții. [PYTHON/utils/clsf_pair.py:171](../PYTHON/utils/clsf_pair.py#L171)

### ` {{default_account_sql('p', 'Banca')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` relation ` · ` sql-b37e3074ffaaae86c0a9118c ` · ` sql.template ` · expresie Python. [PYTHON/utils/vercon_suppliers.py:50](../PYTHON/utils/vercon_suppliers.py#L50)

### ` {{default_account_sql('p', 'IBAN')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` relation ` · ` sql-b37e3074ffaaae86c0a9118c ` · ` sql.template ` · expresie Python. [PYTHON/utils/vercon_suppliers.py:50](../PYTHON/utils/vercon_suppliers.py#L50)

### ` {{supplier}} `

Apariții în definiții **5** · în variante **0** · interogări **5**

- Servicii comune K-BOT · ` allocations ` · ` sql-694e55880b77d1d94b44318b ` · ` sql.template ` · expresie Python. [PYTHON/utils/vercon_efactura.py:55](../PYTHON/utils/vercon_efactura.py#L55)
- VERCON · ` receipt ` · ` sql-22aa08ab288fa58e19d38e08 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_association.py:24](../PYTHON/routes/vercon/efactura_association.py#L24)
- VERCON · ` listing ` · ` sql-88b28b21d4265b480b1c402e ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_queue.py:83](../PYTHON/routes/vercon/efactura_queue.py#L83)
- VERCON · ` find ` · ` sql-3ca45f566ba8752374bc0e36 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/invoice_twins.py:33](../PYTHON/routes/vercon/invoice_twins.py#L33)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)

### ` {{suppliers.relation()}} `

Apariții în definiții **5** · în variante **0** · interogări **5**

- VERCON · ` list_documents ` · ` sql-c4fdda51ef1cd41c8820ba39 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/documents.py:148](../PYTHON/routes/vercon/documents.py#L148)
- VERCON · ` candidates ` · ` sql-29415ee30915c7c006a8a6ef ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/invoices.py:111](../PYTHON/routes/vercon/invoices.py#L111)
- VERCON · nivel de modul · ` sql-c8c0e7578f66c9cc8d5d4deb ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_tree.py:15](../PYTHON/routes/vercon/receipt_tree.py#L15)
- VERCON · ` execute.scoped ` · ` sql-0144b2b904429721d1162cd6 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/report_query.py:95](../PYTHON/routes/vercon/report_query.py#L95)
- VERCON · ` read ` · ` sql-4064dc2d851568e1347a499b ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/stock.py:139](../PYTHON/routes/vercon/stock.py#L139)

### ` {{suppliers.relation(False)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` candidates ` · ` sql-34c476a4e0369582245b4ff5 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_merge.py:72](../PYTHON/routes/vercon/supplier_merge.py#L72)

### ` {{suppliers.relation(True)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` partners ` · ` sql-4d0caf2081077b94775f782b ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_choices.py:15](../PYTHON/routes/vercon/receipt_choices.py#L15)

### ` {{suppliers.sql('CodFiscal')}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- VERCON · ` existing ` · ` sql-9afdad7f1b4ebec797857b4e ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_create.py:43](../PYTHON/routes/vercon/supplier_create.py#L43)
- VERCON · ` _row_of ` · ` sql-097324ff51218abb75a3ef88 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_create.py:70](../PYTHON/routes/vercon/supplier_create.py#L70)
- VERCON · ` register.supplier_create ` · ` sql-904692abd938f9bc924cf909 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_create.py:152](../PYTHON/routes/vercon/supplier_create.py#L152)
- VERCON · ` merge ` · ` sql-1394f77e5d03351d429b095a ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/supplier_merge.py:120](../PYTHON/routes/vercon/supplier_merge.py#L120)

### ` {{match('C')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` default_account_sql ` · ` sql-1e86ef8cfac2cfb0821366ee ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:250](../PYTHON/utils/partner_accounts.py#L250)

### ` {{match('C2')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` default_account_sql ` · ` sql-1e86ef8cfac2cfb0821366ee ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/partner_accounts.py:250](../PYTHON/utils/partner_accounts.py#L250)

## Relații FROM, JOIN și condiții ON

### ` {{_FROM}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- VERCON · ` parties ` · ` sql-5b911e171bfce1122c707b5f ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_tree.py:21](../PYTHON/routes/vercon/receipt_tree.py#L21)
- VERCON · ` months ` · ` sql-cb635b0ad5ea9bee7eb52486 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_tree.py:30](../PYTHON/routes/vercon/receipt_tree.py#L30)
- VERCON · ` documents ` · ` sql-8548071fc631b83a30fd1d81 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/receipt_tree.py:55](../PYTHON/routes/vercon/receipt_tree.py#L55)

### ` {{receipt_tree._FROM}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` _receipts ` · ` sql-0f057f0ab378ac7ce469307d ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/document_search.py:43](../PYTHON/routes/vercon/document_search.py#L43)

### ` {{join}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _dump ` · ` sql-aa1be91a015dc1a4c04a0848 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/admin_cli/vercon_profile.py:70](../PYTHON/routes/admin_cli/vercon_profile.py#L70)

### ` {{on}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _without_twins ` · ` sql-a1f816e2b23b9bf8153db1a5 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:188](../PYTHON/routes/admin_cli/unitati_proiect.py#L188)

### ` {{_name_join('i')}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- VERCON · ` _receipts ` · ` sql-90dd2fb65db0861d5a70cd7f ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/document_search.py:44](../PYTHON/routes/vercon/document_search.py#L44)
- VERCON · ` get_document ` · ` sql-6fbe8f83e6c519c40101261d ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/documents.py:178](../PYTHON/routes/vercon/documents.py#L178)
- VERCON · ` source_lines ` · ` sql-01d4befc9e0a71f10703751e ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/storno_stock.py:10](../PYTHON/routes/vercon/storno_stock.py#L10)

### ` {{_name_join('l')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` _lines ` · ` sql-f00b6c2bbd24679fecb1521e ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/oi_register_repair.py:44](../PYTHON/routes/vercon/oi_register_repair.py#L44)

### ` {{_name_join('o')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` return_eligible ` · ` sql-7a4e50989b7c200b66dfc73a ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/documents.py:703](../PYTHON/routes/vercon/documents.py#L703)

### ` {{_name_join('s')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` get_document ` · ` sql-34e2e6104896af7b55e324c6 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/documents.py:192](../PYTHON/routes/vercon/documents.py#L192)

### ` {{_name_join('t')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` _custody ` · ` sql-be36b668b115b660ccf5ab4c ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/document_search.py:63](../PYTHON/routes/vercon/document_search.py#L63)

### ` {{_name_join('x')}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` _consumption ` · ` sql-f784ae6db984fc4f909f8fcc ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/document_search.py:54](../PYTHON/routes/vercon/document_search.py#L54)
- VERCON · ` get_document ` · ` sql-991d0e1671b82345cf266016 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/documents.py:222](../PYTHON/routes/vercon/documents.py#L222)

### ` {{account_join}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` get_document ` · ` sql-991d0e1671b82345cf266016 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/documents.py:222](../PYTHON/routes/vercon/documents.py#L222)

### ` {{docs._name_join('x')}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` orphan_storno ` · ` sql-bfd424d05d1796ad797413ac ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/migration_links.py:72](../PYTHON/routes/vercon/migration_links.py#L72)

### ` {{legatura}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KbotMobil · ` citeste_metadate ` · ` sql-3d5ab85829dd68c30b5df8f9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/KbotMobil/authors.py:41](../PYTHON/KbotMobil/authors.py#L41)

### ` {{link}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` lista ` · ` sql-0c4203fa4ccb24c317b1dcb1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/primite.py:163](../PYTHON/routes/efactura/primite.py#L163)

### ` {{source}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- KBotAdmin · ` _cascade.walk ` · ` sql-9d692175925afa78c24c8c4b ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:190](../PYTHON/routes/admin_cli/journal_triggers.py#L190)
- KBotAdmin · ` _cascade.walk ` · ` sql-69b556b4caa7aed9413b957f ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:193](../PYTHON/routes/admin_cli/journal_triggers.py#L193)
- KBotAdmin · ` _count ` · ` sql-13f04f716a1a2096715d8032 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/vercon_oi_golire.py:184](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L184)

### ` {{relation(active_only)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` find ` · ` sql-827e2d0e2ef8e855892e7c17 ` · ` sql.template ` · expresie Python. [PYTHON/utils/vercon_suppliers.py:63](../PYTHON/utils/vercon_suppliers.py#L63)

### ` {{old_join}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- VERCON · ` list_documents ` · ` sql-74b52cf86b431a1f57129405 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:50](../PYTHON/routes/vercon/oi.py#L50)

## Blocarea rândurilor și izolarea tranzacțiilor

### ` {{' FOR UPDATE' if for_update else ''}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` ScopedRepository.select ` · ` sql-c25e0c047b9a8b47fdf9d3d8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:52](../PYTHON/routes/vercon/repository.py#L52)

### ` {{' FOR UPDATE' if lock else ''}} `

Apariții în definiții **9** · în variante **0** · interogări **9**

- ADECHIT · ` Repository.receipt_config ` · ` sql-c9c070d26c14a22336e7e798 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/adechit/repository.py:170](../PYTHON/routes/adechit/repository.py#L170)
- KBotAdmin · ` _lines ` · ` sql-b43c3d484c994c04ed28a1a0 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/admin_cli/vercon_bc_delete.py:106](../PYTHON/routes/admin_cli/vercon_bc_delete.py#L106)
- KBotAdmin · ` _gestiune ` · ` sql-11bb5fa1839dd2cc1e87b6b1 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/admin_cli/vercon_mf_import.py:57](../PYTHON/routes/admin_cli/vercon_mf_import.py#L57)
- VERCON · ` receipt ` · ` sql-22aa08ab288fa58e19d38e08 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/efactura_association.py:24](../PYTHON/routes/vercon/efactura_association.py#L24)
- VERCON · ` invoice ` · ` sql-497b811b105482bf4aab0439 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/efactura_association.py:33](../PYTHON/routes/vercon/efactura_association.py#L33)
- VERCON · ` invoice ` · ` sql-4ce693d94ce20962cb9da66d ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/efactura_association.py:35](../PYTHON/routes/vercon/efactura_association.py#L35)
- VERCON · ` _pending ` · ` sql-6aaf291b4a5653e9db08fa7c ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/efactura_queue.py:138](../PYTHON/routes/vercon/efactura_queue.py#L138)
- VERCON · ` load ` · ` sql-7f96920b1fdc57b0b012d81c ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/invoices.py:30](../PYTHON/routes/vercon/invoices.py#L30)
- VERCON · ` _unit ` · ` sql-5297c540cec686866915075e ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/supplier_create.py:62](../PYTHON/routes/vercon/supplier_create.py#L62)

### ` {{' FOR UPDATE' if locked else ''}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` _one ` · ` sql-a4befbc6083694969bf5c6e0 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/partners.py:74](../PYTHON/routes/vercon/partners.py#L74)
- VERCON · ` existing ` · ` sql-9afdad7f1b4ebec797857b4e ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/supplier_create.py:43](../PYTHON/routes/vercon/supplier_create.py#L43)

### ` {{' FOR UPDATE' if p_lock else ''}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` read ` · ` sql-8a0db7405c8e7baa065486db ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/report_catalog.py:58](../PYTHON/routes/vercon/report_catalog.py#L58)

### ` {{" FOR UPDATE" if blocheaza else ""}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- AVACONT · ` _facturi ` · ` sql-98359542b4128b70150f9bd3 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_ajutatoare.py:87](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_contari_ajutatoare.py#L87)
- AVACONT · ` document ` · ` sql-cbac6183f9b1b8a059d9bffd ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:95](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L95)
- AVACONT · ` numar_op_urmator ` · ` sql-37159d513de8b648bf64105f ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py:81](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_plati.py#L81)
- AVACONT · ` antet_salvat ` · ` sql-6036cd4c157121b531eef7bf ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py:27](../PYTHON/routes/avacont/introducere_date/salarii/stat_incarcare.py#L27)

### ` {{" FOR UPDATE" if for_update else ""}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- e-Factura · ` furnizor_get ` · ` sql-e508e9629e3bf84351baa2f1 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/efactura/facturi_store.py:43](../PYTHON/routes/efactura/facturi_store.py#L43)
- e-Factura · ` factura_get ` · ` sql-924264b15bf2383b74305456 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/efactura/facturi_store.py:161](../PYTHON/routes/efactura/facturi_store.py#L161)
- e-Factura · ` read_row ` · ` sql-5cc6da5fd5d669c6be66a517 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/efactura/token_store.py:94](../PYTHON/routes/efactura/token_store.py#L94)
- Fiscolino · ` token_row ` · ` sql-9a99cb61b6b8046bc004c5e0 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/efactura/fiscolino_store.py:174](../PYTHON/routes/efactura/fiscolino_store.py#L174)

### ` {{" FOR UPDATE" if lock else ""}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- AVACONT · ` _positions ` · ` sql-2f17184281b1448b31567772 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/burse_stat/preluare.py:29](../PYTHON/routes/avacont/introducere_date/burse_stat/preluare.py#L29)
- AVACONT · ` header ` · ` sql-a19960d7f3484d72804d82e2 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/burse_stat/stat.py:51](../PYTHON/routes/avacont/introducere_date/burse_stat/stat.py#L51)

### ` {{" FOR UPDATE" if p_lock else ""}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` header ` · ` sql-4b6c48a7078ea13e24020bdc ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py:23](../PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py#L23)

### ` {{blocare}} `

Apariții în definiții **6** · în variante **0** · interogări **6**

- AVACONT · ` detalii ` · ` sql-935183ebd6e9dbb29e77ffdf ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:113](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L113)
- AVACONT · ` detalii ` · ` sql-f8eef4f8f5402008ab91f4cb ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:122](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L122)
- AVACONT · ` detalii ` · ` sql-8564df30e24345ded0f75d00 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:124](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L124)
- AVACONT · ` detalii ` · ` sql-ac2a8ada5ef914389960050d ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:126](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L126)
- AVACONT · ` detalii ` · ` sql-4208b42d9696434fdb03d181 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:129](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L129)
- AVACONT · ` detalii ` · ` sql-8df3e48aa7f59ebb1b418c66 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:146](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L146)

### ` {{'READ COMMITTED' if write else 'REPEATABLE READ'}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` register.session ` · ` sql-e79dd26ebc45fee9b7603f9b ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/inventory_routes.py:25](../PYTHON/routes/vercon/inventory_routes.py#L25)

### ` {{LOCK_WAIT_SECONDS}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` apply ` · ` sql-f1db65f57cce44dcf7498176 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:319](../PYTHON/routes/admin_cli/journal_triggers.py#L319)
- KBotAdmin · ` remove ` · ` sql-3dc0c09018329a17a1dc918c ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:354](../PYTHON/routes/admin_cli/journal_triggers.py#L354)

## Ordine, paginare și limite

### ` {{order}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- FOREXE · ` build_select ` · ` sql-db07a8dcd1f482be266e214e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/angajament_dump.py:175](../PYTHON/routes/forexe/angajament_dump.py#L175)
- KBotAdmin · ` cmd_db_distinct ` · ` sql-f313168ca980b012e61fcdc0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:485](../PYTHON/routes/admin_cli/admin_dbview.py#L485)

### ` {{_order_by(pk)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _page ` · ` sql-e1cd52678d9901c055fe8b4d ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333)

### ` {{direction}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Chat K-BOT · ` Repository.messages ` · ` sql-7834e17566fd620ec6bed2da ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/chat/repository.py:111](../PYTHON/routes/chat/repository.py#L111)

### ` {{_LIMIT}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` find ` · ` sql-ff968ad53f23d4612a82ada5 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/invoice_twins.py:41](../PYTHON/routes/vercon/invoice_twins.py#L41)

### ` {{limit}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` cmd_audit ` · ` sql-db24b602fb42ca25fc96be3a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:898](../PYTHON/routes/admin_cli/admin_cli.py#L898)
- KBotAdmin · ` cmd_rows ` · ` sql-6b59abebaa7f5c08b1c606f0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:290](../PYTHON/routes/admin_cli/journal_page.py#L290)

### ` {{limit + 1}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- KBotAdmin · ` _page ` · ` sql-e1cd52678d9901c055fe8b4d ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333)
- KBotAdmin · ` cmd_db_distinct ` · ` sql-f313168ca980b012e61fcdc0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:485](../PYTHON/routes/admin_cli/admin_dbview.py#L485)
- KBotAdmin · ` _run_on ` · ` sql-72faff4ebbd77786533117e1 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_query.py:316](../PYTHON/routes/admin_cli/admin_query.py#L316)

### ` {{ROW_LIMIT + 1}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _dump ` · ` sql-aa1be91a015dc1a4c04a0848 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/admin_cli/vercon_profile.py:70](../PYTHON/routes/admin_cli/vercon_profile.py#L70)

### ` {{args.offset}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` cmd_db_cell ` · ` sql-af629c18fe7a1265a96475ff ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:527](../PYTHON/routes/admin_cli/admin_dbview.py#L527)

### ` {{offset}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _page ` · ` sql-e1cd52678d9901c055fe8b4d ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:333](../PYTHON/routes/admin_cli/admin_dbview.py#L333)

### ` {{LIMITA_PARTENERI}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · nivel de modul · ` sql-f1f4a5b94f5c115a14c2f7f5 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/ord_edit.py:362](../PYTHON/routes/forexe/ord_edit.py#L362)

### ` {{MAX_ANGAJAMENTE}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` angajamente ` · ` sql-0d71ca6730b99c9145797db4 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/primite_ke.py:383](../PYTHON/routes/efactura/primite_ke.py#L383)

### ` {{MAX_DDF}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` lista_ddf ` · ` sql-37c848c3dcdd35dc977bbe6e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/primite.py:454](../PYTHON/routes/efactura/primite.py#L454)

### ` {{MAX_LIST}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` lista ` · ` sql-0c4203fa4ccb24c317b1dcb1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/primite.py:163](../PYTHON/routes/efactura/primite.py#L163)

### ` {{STATEMENT_SECONDS}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- KBotAdmin · ` _run_script ` · ` sql-705b403c713df505635cbd09 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_exec.py:86](../PYTHON/routes/admin_cli/admin_exec.py#L86)
- KBotAdmin · ` _run_on ` · ` sql-8d6c68289b9c36b2cbc0cf0f ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_query.py:315](../PYTHON/routes/admin_cli/admin_query.py#L315)
- KBotAdmin · ` cmd_query_check ` · ` sql-5b9b8de0c861aec5ac6251a2 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_query.py:443](../PYTHON/routes/admin_cli/admin_query.py#L443)

### ` {{VALUE_MAX}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- KBotAdmin · ` cmd_rows ` · ` sql-6b59abebaa7f5c08b1c606f0 ` · ` sql.template ` · formatare Python cu % · 2 apariții. [PYTHON/routes/admin_cli/journal_page.py:290](../PYTHON/routes/admin_cli/journal_page.py#L290)

## Atribuiri SQL și liste SET

### ` {{assignments}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- AVACONT · ` calculate ` · ` sql-10aa200f802593917f43ea6e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/burse_stat/stat.py:111](../PYTHON/routes/avacont/introducere_date/burse_stat/stat.py#L111)
- AVACONT · ` _write ` · ` sql-0b967b3de38b41234869d662 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py:141](../PYTHON/routes/avacont/introducere_date/transport_cadre/storage.py#L141)

### ` {{', '.join(assignments)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` ScopedRepository.update ` · ` sql-6917959040f7facc4bd5ff59 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:76](../PYTHON/routes/vercon/repository.py#L76)

### ` {{', '.join(name + ' = %s' for name in names)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` client_update ` · ` sql-2deb37a8b0df4366c7539c48 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:125](../PYTHON/routes/efactura/facturi_store.py#L125)

### ` {{', '.join(sets)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _move ` · ` sql-19a4c9ea83b3ebee53565eb9 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/unitati_proiect.py:365](../PYTHON/routes/admin_cli/unitati_proiect.py#L365)

### `` {{','.join(f'`{k}`=%s' for k in changes)}} ``

Apariții în definiții **1** · în variante **0** · interogări **1**

- ADECHIT · ` Repository.update ` · ` sql-2610ad8234eb5784974fc852 ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/repository.py:152](../PYTHON/routes/adechit/repository.py#L152)

### ` {{", ".join("%s = %%s" % c for c in _COLOANE_SUME)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` post_finantare_buget_trim ` · ` sql-2b28c40252d7e90d45ffc0f3 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/forexe/finantare_buget_trim.py:359](../PYTHON/routes/forexe/finantare_buget_trim.py#L359)

### ` {{", ".join(sets)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` _step1_angajament ` · ` sql-2c54c2ce0b2e2d7d13f4f42e ` · ` sql.template ` · expresie Python. [PYTHON/routes/forexe/prelucrare.py:236](../PYTHON/routes/forexe/prelucrare.py#L236)

### ` {{", REFRESH_EXPIRA_LA=UTC_TIMESTAMP()" if needs_authorization else ""}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Fiscolino · ` save_error ` · ` sql-0d2ad45b87267a66261079d7 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/efactura/fiscolino_store.py:205](../PYTHON/routes/efactura/fiscolino_store.py#L205)

### ` {{updates}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- e-Factura · ` furnizor_save ` · ` sql-8d5f0ce8ad9e214debb033d7 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:53](../PYTHON/routes/efactura/facturi_store.py#L53)

## Valori INSERT și compunerea interogărilor

### ` {{_values(db, child, "M", 1, rowkey, old, new)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _cascade.walk ` · ` sql-69b556b4caa7aed9413b957f ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:193](../PYTHON/routes/admin_cli/journal_triggers.py#L193)

### ` {{_values(db, child, "S", 1, rowkey, old, "NULL")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _cascade.walk ` · ` sql-9d692175925afa78c24c8c4b ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:190](../PYTHON/routes/admin_cli/journal_triggers.py#L190)

### ` {{_values(db, name, "A", 0, _json("NEW", t.pk), "NULL", _json("NEW", t.kept))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` desired ` · ` sql-23b639dd58a71f27376f3e7a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:246](../PYTHON/routes/admin_cli/journal_triggers.py#L246)

### ` {{_values(db, name, "M", 0, _json("NEW", t.pk), _json("OLD", t.kept), _json("NEW", t.kept))}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` desired ` · ` sql-60af455fd3637f8f1e2078ab ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:249](../PYTHON/routes/admin_cli/journal_triggers.py#L249)

### ` {{_values(db, name, "S", 0, _json("OLD", t.pk), _json("OLD", t.kept), "NULL")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` desired ` · ` sql-7aac650c41ab236e2adc15f4 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:253](../PYTHON/routes/admin_cli/journal_triggers.py#L253)

### ` {{' UNION '.join(batches)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-51f71beb807fa59d570b899c ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:235](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L235)

### ` {{' UNION ALL '.join(statements)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` catalog_period ` · ` sql-9d46480ef6f19ec9e070d341 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/report_period.py:30](../PYTHON/routes/vercon/report_period.py#L30)

### ` {{', '.join(parts)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` build_select ` · ` sql-db07a8dcd1f482be266e214e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/angajament_dump.py:175](../PYTHON/routes/forexe/angajament_dump.py#L175)

### ` {{"".join("    %s;\n" % s for s in statements)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _body ` · ` sql-c27eb589c9942dd693722142 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/journal_triggers.py:202](../PYTHON/routes/admin_cli/journal_triggers.py#L202)

### ` {{SOURCE_SELECT}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- ADECHIT · ` available ` · ` sql-236c7e8e835e72f498216259 ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/bank_associations.py:81](../PYTHON/routes/adechit/bank_associations.py#L81)
- ADECHIT · ` associate ` · ` sql-dabdf818dd2cb72b14f5a028 ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/bank_associations.py:179](../PYTHON/routes/adechit/bank_associations.py#L179)

### ` {{sql}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` ScopedRepository.select ` · ` sql-c25e0c047b9a8b47fdf9d3d8 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/vercon/repository.py:52](../PYTHON/routes/vercon/repository.py#L52)

### ` {{statement}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` execute ` · ` sql-cf4547d136f13b089d22ad76 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/report_query.py:115](../PYTHON/routes/vercon/report_query.py#L115)

### ` {{rows}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` relation ` · ` sql-1f976ebe1c0a1430cebb915e ` · ` sql.template ` · expresie Python. [PYTHON/utils/vercon_suppliers.py:53](../PYTHON/utils/vercon_suppliers.py#L53)

### ` {{body}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` desired.add ` · ` sql-f00703cee75077f1c499b6ad ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233)

### ` {{tail}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` cmd_db_cell ` · ` sql-9950be9410745890c814d5c0 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_dbview.py:532](../PYTHON/routes/admin_cli/admin_dbview.py#L532)

### ` {{old_sql}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- VERCON · ` list_documents ` · ` sql-74b52cf86b431a1f57129405 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:50](../PYTHON/routes/vercon/oi.py#L50)

## Date calendaristice și filtre pe perioadă

### ` {{data}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KbotMobil · ` citeste_metadate ` · ` sql-3d5ab85829dd68c30b5df8f9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/KbotMobil/authors.py:41](../PYTHON/KbotMobil/authors.py#L41)

### ` {{day}} `

Apariții în definiții **12** · în variante **1** · interogări **11**

- KBotAdmin · ` _load ` · ` sql-990bd55d073ffa5c3269785c ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)
- VERCON · ` load ` · ` sql-1ad6f486984abc37a9c354b7 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/depreciation_source.py:41](../PYTHON/routes/vercon/depreciation_source.py#L41)
- VERCON · ` latest ` · ` sql-a0998d9982c785c5558dd2ac ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/document_order.py:17](../PYTHON/routes/vercon/document_order.py#L17)
- VERCON · ` number_neighbours ` · ` sql-9b63599522e30e54df47b89a ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/document_order.py:45](../PYTHON/routes/vercon/document_order.py#L45)
- VERCON · ` used_products ` · ` sql-f542816a607e01e4b2d05af3 ` · ` sql.template ` · formatare Python cu .format() · 2 apariții. [PYTHON/routes/vercon/nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)
- VERCON · ` used_products ` · ` sql-0202ef95742a81c0a4160a5d ` · ` sql.template ` · formatare Python cu .format() · 2 apariții. [PYTHON/routes/vercon/nomenclator_products.py:27](../PYTHON/routes/vercon/nomenclator_products.py#L27)
- VERCON · ` _series ` · ` sql-14490509c37be2e67b5dc7d9 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/number_change.py:55](../PYTHON/routes/vercon/number_change.py#L55)
- VERCON · ` _series ` · ` sql-a891afd4e9c3cafd04990d46 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/number_change.py:62](../PYTHON/routes/vercon/number_change.py#L62)
- VERCON · ` movement_statements ` · ` sql-e2b18c566d4bb0e8a33725e1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)
- VERCON · ` custody ` · ` sql-d7c0f0ac524b94939899ed1f ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:78](../PYTHON/routes/vercon/stock_source.py#L78)

### ` {{date}} `

Apariții în definiții **0** · în variante **5** · interogări **3**

- KBotAdmin · ` _oi_checks ` · ` sql-19a19068971a45254a5d1d43 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 2 apariții. [PYTHON/routes/admin_cli/vercon_profile.py:109](../PYTHON/routes/admin_cli/vercon_profile.py#L109)
- VERCON · ` line_accounts ` · ` sql-3ae13d25400c7d8a9e2c51e2 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_accounts.py:125](../PYTHON/routes/vercon/oi_accounts.py#L125)
- VERCON · ` events ` · ` sql-9298399090d1c5d55d0fc11d ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 2 apariții. [PYTHON/routes/vercon/oi_custody.py:111](../PYTHON/routes/vercon/oi_custody.py#L111)

### ` {{spec['date']}} `

Apariții în definiții **1** · în variante **4** · interogări **3**

- VERCON · ` statement ` · ` sql-09c20ea0b474337c19dc7394 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 3 apariții. [PYTHON/routes/vercon/oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40)
- VERCON · ` list_documents ` · ` sql-74b52cf86b431a1f57129405 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:50](../PYTHON/routes/vercon/oi.py#L50)
- VERCON · ` movement_statements ` · ` sql-65229179b77922aac4571301 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/report_period.py:21](../PYTHON/routes/vercon/report_period.py#L21)

### ` {{date_limit}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` eligible_bons ` · ` sql-9a737c73a375705f14622424 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/lista.py:98](../PYTHON/routes/vercon/lista.py#L98)

### ` {{_year_in('p.DATABP', years)[0]}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-57b8ef21f15b3371951b9865 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:204](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L204)

### ` {{_year_in('p.DATABT', years)[0]}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-a73be41bc1f724d1e3900ae1 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:201](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L201)

### ` {{"AND YEAR(d.Data) = %s " if an else ""}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- AVACONT · ` get_dispozitii.lucru ` · ` sql-043781e747d5ae973bc113c1 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/avacont/introducere_date/dispozitii/routes.py:105](../PYTHON/routes/avacont/introducere_date/dispozitii/routes.py#L105)

### ` {{year_sql.replace(date, 't.' + date)}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` _register_condition ` · ` sql-b9261200986f183cd0a34294 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/vercon_oi_golire.py:141](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L141)
- KBotAdmin · ` _blockers ` · ` sql-74b4c6b4871e3c0a54307ad2 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/vercon_oi_golire.py:232](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L232)

## Câmpuri și calcule de document

### ` {{number}} `

Apariții în definiții **8** · în variante **3** · interogări **10**

- KBotAdmin · ` _oi_checks ` · ` sql-19a19068971a45254a5d1d43 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_profile.py:109](../PYTHON/routes/admin_cli/vercon_profile.py#L109)
- KBotAdmin · ` _load ` · ` sql-990bd55d073ffa5c3269785c ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)
- VERCON · ` latest ` · ` sql-a0998d9982c785c5558dd2ac ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/document_order.py:17](../PYTHON/routes/vercon/document_order.py#L17)
- VERCON · ` number_neighbours ` · ` sql-9b63599522e30e54df47b89a ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/vercon/document_order.py:45](../PYTHON/routes/vercon/document_order.py#L45)
- VERCON · ` _series ` · ` sql-14490509c37be2e67b5dc7d9 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/number_change.py:55](../PYTHON/routes/vercon/number_change.py#L55)
- VERCON · ` _series ` · ` sql-a891afd4e9c3cafd04990d46 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/number_change.py:62](../PYTHON/routes/vercon/number_change.py#L62)
- VERCON · ` line_accounts ` · ` sql-3ae13d25400c7d8a9e2c51e2 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_accounts.py:125](../PYTHON/routes/vercon/oi_accounts.py#L125)
- VERCON · ` _lines ` · ` sql-f00b6c2bbd24679fecb1521e ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/oi_register_repair.py:44](../PYTHON/routes/vercon/oi_register_repair.py#L44)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)
- VERCON · ` custody ` · ` sql-d7c0f0ac524b94939899ed1f ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:78](../PYTHON/routes/vercon/stock_source.py#L78)

### ` {{spec['num']}} `

Apariții în definiții **0** · în variante **4** · interogări **3**

- VERCON · ` statement ` · ` sql-09c20ea0b474337c19dc7394 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 2 apariții. [PYTHON/routes/vercon/oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40)
- VERCON · ` check ` · ` sql-a8ae5ba7cdfbca7084f8f81a ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_number.py:9](../PYTHON/routes/vercon/oi_number.py#L9)
- VERCON · ` list_documents ` · ` sql-74b52cf86b431a1f57129405 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi.py:50](../PYTHON/routes/vercon/oi.py#L50)

### ` {{document}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- VERCON · ` line_accounts ` · ` sql-3ae13d25400c7d8a9e2c51e2 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_accounts.py:125](../PYTHON/routes/vercon/oi_accounts.py#L125)

### ` {{kind}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- VERCON · ` load ` · ` sql-1ad6f486984abc37a9c354b7 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/depreciation_source.py:41](../PYTHON/routes/vercon/depreciation_source.py#L41)
- VERCON · ` load ` · ` sql-07c397ca7bc03a91bd8e6521 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/depreciation_source.py:49](../PYTHON/routes/vercon/depreciation_source.py#L49)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)
- VERCON · ` custody ` · ` sql-d7c0f0ac524b94939899ed1f ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:78](../PYTHON/routes/vercon/stock_source.py#L78)

### ` {{family}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- KBotAdmin · ` _load ` · ` sql-990bd55d073ffa5c3269785c ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)

### ` {{1 if family == 'br' else 0}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` _series ` · ` sql-14490509c37be2e67b5dc7d9 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/number_change.py:55](../PYTHON/routes/vercon/number_change.py#L55)

### ` {{spec['holder']}} `

Apariții în definiții **1** · în variante **2** · interogări **2**

- VERCON · ` statement ` · ` sql-297847f5e0443cb86bb31f6e ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/oi_context.py:31](../PYTHON/routes/vercon/oi_context.py#L31)
- VERCON · ` list_documents ` · ` sql-74b52cf86b431a1f57129405 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 2 apariții. [PYTHON/routes/vercon/oi.py:50](../PYTHON/routes/vercon/oi.py#L50)

### ` {{holder}} `

Apariții în definiții **1** · în variante **2** · interogări **3**

- KBotAdmin · ` _oi_checks ` · ` sql-19a19068971a45254a5d1d43 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_profile.py:109](../PYTHON/routes/admin_cli/vercon_profile.py#L109)
- VERCON · ` line_accounts ` · ` sql-3ae13d25400c7d8a9e2c51e2 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_accounts.py:125](../PYTHON/routes/vercon/oi_accounts.py#L125)
- VERCON · ` custody ` · ` sql-d7c0f0ac524b94939899ed1f ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:78](../PYTHON/routes/vercon/stock_source.py#L78)

### ` {{giver}} `

Apariții în definiții **0** · în variante **2** · interogări **1**

- VERCON · ` statement ` · ` sql-09c20ea0b474337c19dc7394 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 2 apariții. [PYTHON/routes/vercon/oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40)

### ` {{receiver}} `

Apariții în definiții **0** · în variante **2** · interogări **1**

- VERCON · ` statement ` · ` sql-09c20ea0b474337c19dc7394 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel · 2 apariții. [PYTHON/routes/vercon/oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40)

### ` {{parties}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- VERCON · ` statement ` · ` sql-09c20ea0b474337c19dc7394 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/vercon/oi_context.py:40](../PYTHON/routes/vercon/oi_context.py#L40)

### ` {{quantity}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- KBotAdmin · ` profile ` · ` sql-b12eb1f34a4191d3363f3932 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_profile.py:167](../PYTHON/routes/admin_cli/vercon_profile.py#L167)

### ` {{valoare}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` step3cd_populeaza_rezervari ` · ` sql-a49f5628ec7c84a5de3e7880 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/prelucrare_pasi.py:587](../PYTHON/routes/forexe/prelucrare_pasi.py#L587)

### ` {{delta}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` movements ` · ` sql-c80070cd6a28755ca3ec89e9 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15)

### ` {{fraction}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` register.bu_context ` · ` sql-35026451919ef058ccb3232d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/bu_routes.py:24](../PYTHON/routes/vercon/bu_routes.py#L24)

### ` {{side}} `

Apariții în definiții **3** · în variante **0** · interogări **1**

- VERCON · ` movements ` · ` sql-c80070cd6a28755ca3ec89e9 ` · ` sql.template ` · expresie Python într-un f-string · 3 apariții. [PYTHON/routes/vercon/bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15)

### ` {{sign}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)
- VERCON · ` custody ` · ` sql-d7c0f0ac524b94939899ed1f ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:78](../PYTHON/routes/vercon/stock_source.py#L78)

### ` {{_NET_BON_VALUE}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- VERCON · ` get_document ` · ` sql-2c8d6259ebd6f7947dc167a1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/lista.py:61](../PYTHON/routes/vercon/lista.py#L61)
- VERCON · ` eligible_bons ` · ` sql-9a737c73a375705f14622424 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/lista.py:98](../PYTHON/routes/vercon/lista.py#L98)
- VERCON · ` _bons_total ` · ` sql-a10a35ef1a7f41b9aa796225 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/lista.py:185](../PYTHON/routes/vercon/lista.py#L185)

### ` {{_TOTAL}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- e-Factura · ` facturi_list ` · ` sql-52bd24ce6cdb7c29e19a2392 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:145](../PYTHON/routes/efactura/facturi_store.py#L145)
- e-Factura · ` factura_get ` · ` sql-924264b15bf2383b74305456 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/efactura/facturi_store.py:161](../PYTHON/routes/efactura/facturi_store.py#L161)

### ` {{_TIPURI_REZERVARE_SQL}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` step7b_marcheaza_rezervari_tipate ` · ` sql-bdaa9bb51ce00afdfe1daf14 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/prelucrare_pasi.py:1715](../PYTHON/routes/forexe/prelucrare_pasi.py#L1715)

### ` {{', Bucati' if chunked else ''}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` _descarca ` · ` sql-ee0254fabce3bfd59aa717dc ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/pdf.py:447](../PYTHON/routes/forexe/pdf.py#L447)

### ` {{'NULL' if storno else 'i.ValoareCUTVA'}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` nir_lines ` · ` sql-305159b985c29e295c337bdd ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/efactura_association.py:97](../PYTHON/routes/vercon/efactura_association.py#L97)

### ` {{NoteC.SQL_PLATI_PE_EVIDENTA}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- AVACONT · ` detalii ` · ` sql-05812b974d536b6d7b0ccd56 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py:132](../PYTHON/routes/avacont/introducere_date/operatii/NoteC_editor.py#L132)
- AVACONT · nivel de modul · ` sql-dcf8412b3d281add65e1b19a ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/modificare_date/operatii/citire.py:18](../PYTHON/routes/avacont/modificare_date/operatii/citire.py#L18)
- AVACONT · ` operatii ` · ` sql-000b31312a8860342a3ccd10 ` · ` sql.template ` · expresie Python. [PYTHON/routes/avacont/modificare_date/operatii/citire.py:49](../PYTHON/routes/avacont/modificare_date/operatii/citire.py#L49)

### ` {{sent_line_sql('t.IdTrimitere', 'l.IdLinie')}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- Servicii comune K-BOT · ` progress ` · ` sql-1da8c704af62a6b293a64246 ` · ` sql.template ` · expresie Python. [PYTHON/utils/vercon_efactura.py:80](../PYTHON/utils/vercon_efactura.py#L80)
- Servicii comune K-BOT · ` progress_states ` · ` sql-6b6b9f9697e2b73d045a51ae ` · ` sql.template ` · expresie Python. [PYTHON/utils/vercon_efactura.py:96](../PYTHON/utils/vercon_efactura.py#L96)

### ` {{shared.sent_line_sql('%s', 'l.IdLinie')}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- VERCON · ` detail ` · ` sql-db1cbfc68a46e6a594325f9c ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_association.py:140](../PYTHON/routes/vercon/efactura_association.py#L140)
- VERCON · ` save ` · ` sql-ef5b6e7322b452b8146c582a ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/efactura_association.py:238](../PYTHON/routes/vercon/efactura_association.py#L238)

### ` {{ddf_print_sql(cursor, db_name)}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` get_ddf ` · ` sql-15ee297c6eeb9109c485de1d ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ddf.py:293](../PYTHON/routes/forexe/ddf.py#L293)

### ` {{pdf_sha}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` get_extrase_lista ` · ` sql-6612c5de2845f8c5c43a49ba ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/extrase_lista.py:173](../PYTHON/routes/forexe/extrase_lista.py#L173)

### ` {{('SELECT DISTINCT t.{k} AS id, pr.DenumireP AS name, c.Denumire AS holder, {old} AS giver FROM {tb … `

~~~text
{{('SELECT DISTINCT t.{k} AS id, pr.DenumireP AS name, c.Denumire AS holder, {old} AS giver FROM {tb} t ' + _name_join('t') +
           ' LEFT JOIN VC_Clienti c ON c.SubunitId=t.SubunitId AND c.GestiuneId=t.GestiuneId AND c.IDC=t.{h}{oj} '
           'WHERE t.SubunitId=%s AND t.GestiuneId=%s AND t.ExercitiuId=%s AND t.{k} IS NOT NULL AND t.{k}<>0 AND t.Anulat=0').format(
        k=spec['key'], h=spec['holder'], tb=spec['table'], old='co.Denumire' if old else 'NULL',
        oj=' LEFT JOIN VC_Clienti co ON co.SubunitId=t.SubunitId AND co.GestiuneId=t.GestiuneId AND co.IDC=t.IDC_OLD' if old else '')}}
~~~

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` _custody ` · ` sql-959b663fd5a1868350a6d122 ` · ` sql.template ` · transformare Python. [PYTHON/routes/vercon/document_search.py:63](../PYTHON/routes/vercon/document_search.py#L63)

## Stare, vizibilitate și validare

### ` {{_ACTIVE_BY_CF}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · nivel de modul · ` sql-9136f09dc0323b6034b52c73 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:147](../PYTHON/routes/forexe/parteneri_edit.py#L147)

### ` {{_ACTIVE_BY_ID}} `

Apariții în definiții **4** · în variante **0** · interogări **4**

- FOREXE · nivel de modul · ` sql-062cf0ef01a76b279b3d34fe ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:120](../PYTHON/routes/forexe/parteneri_edit.py#L120)
- FOREXE · nivel de modul · ` sql-4a4f50a42827dee50cc6305d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:128](../PYTHON/routes/forexe/parteneri_edit.py#L128)
- FOREXE · nivel de modul · ` sql-1864472c1d2b810569228a3c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:132](../PYTHON/routes/forexe/parteneri_edit.py#L132)
- FOREXE · nivel de modul · ` sql-9136f09dc0323b6034b52c73 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:147](../PYTHON/routes/forexe/parteneri_edit.py#L147)

### ` {{_ACTIVE}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- FOREXE · nivel de modul · ` sql-062cf0ef01a76b279b3d34fe ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:120](../PYTHON/routes/forexe/parteneri_edit.py#L120)
- FOREXE · nivel de modul · ` sql-4a4f50a42827dee50cc6305d ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:128](../PYTHON/routes/forexe/parteneri_edit.py#L128)
- FOREXE · nivel de modul · ` sql-1864472c1d2b810569228a3c ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/parteneri_edit.py:132](../PYTHON/routes/forexe/parteneri_edit.py#L132)

### ` {{_FRESH}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` find ` · ` sql-53972dc3a9c22880d973feab ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/furnizori.py:63](../PYTHON/utils/furnizori.py#L63)

### ` {{_KMATCH}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- FOREXE · nivel de modul · ` sql-f1f4a5b94f5c115a14c2f7f5 ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/forexe/ord_edit.py:362](../PYTHON/routes/forexe/ord_edit.py#L362)

### ` {{' AND COALESCE(p.Ascuns,0)=0' if active_only else ''}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` relation ` · ` sql-b37e3074ffaaae86c0a9118c ` · ` sql.template ` · expresie condițională Python. [PYTHON/utils/vercon_suppliers.py:50](../PYTHON/utils/vercon_suppliers.py#L50)

### ` {{'' if cancelled else 'AND t.ANULAT=0'}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- VERCON · ` movements ` · ` sql-c80070cd6a28755ca3ec89e9 ` · ` sql.template ` · expresie condițională Python. [PYTHON/routes/vercon/bu_mf.py:15](../PYTHON/routes/vercon/bu_mf.py#L15)

### ` {{1 if doar_omise else 0}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- FOREXE · ` get_operatiuni_necorelate ` · ` sql-c4d1558d1c67382b44d45b68 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/forexe/operatiuni.py:290](../PYTHON/routes/forexe/operatiuni.py#L290)

### ` {{hidden}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- ADECHIT · ` Repository.month_groups ` · ` sql-6f6205ea81f535f965bac3e8 ` · ` sql.template ` · expresie Python. [PYTHON/routes/adechit/repository.py:86](../PYTHON/routes/adechit/repository.py#L86)

### ` {{valid}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- VERCON · ` used_products ` · ` sql-f542816a607e01e4b2d05af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/nomenclator_products.py:17](../PYTHON/routes/vercon/nomenclator_products.py#L17)
- VERCON · ` movement_statements ` · ` sql-e2b18c566d4bb0e8a33725e1 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/vercon/report_period.py:14](../PYTHON/routes/vercon/report_period.py#L14)
- VERCON · ` warehouse ` · ` sql-fe2dc66102aec67e387b3af3 ` · ` sql.template ` · formatare Python cu .format(). [PYTHON/routes/vercon/stock_source.py:45](../PYTHON/routes/vercon/stock_source.py#L45)

### ` {{cancelled}} `

Apariții în definiții **0** · în variante **2** · interogări **2**

- KBotAdmin · ` _load ` · ` sql-990bd55d073ffa5c3269785c ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)
- KBotAdmin · ` repair ` · ` sql-1788192569ed1d9ffe076979 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:193](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L193)

### ` {{desemnat_sql}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` get_ddf ` · ` sql-15ee297c6eeb9109c485de1d ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ddf.py:293](../PYTHON/routes/forexe/ddf.py#L293)

### ` {{flag}} `

Apariții în definiții **0** · în variante **3** · interogări **3**

- KBotAdmin · ` _load ` · ` sql-990bd55d073ffa5c3269785c ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)
- KBotAdmin · ` repair ` · ` sql-1788192569ed1d9ffe076979 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:193](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L193)
- KBotAdmin · ` repair ` · ` sql-8261157d4cfbdfbdab3c3ef1 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:220](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L220)

### ` {{imported}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- KBotAdmin · ` _load ` · ` sql-990bd55d073ffa5c3269785c ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/admin_cli/vercon_storno_prices.py:63](../PYTHON/routes/admin_cli/vercon_storno_prices.py#L63)

### ` {{stare_sql}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` get_ddf ` · ` sql-15ee297c6eeb9109c485de1d ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ddf.py:293](../PYTHON/routes/forexe/ddf.py#L293)

### ` {{stare}} `

Apariții în definiții **0** · în variante **1** · interogări **1**

- FOREXE · ` _revizii_din ` · ` sql-41a5fd870bd86ccb2e221b23 ` · ` uses[].transformation.sql_variant.text ` · variantă la apel. [PYTHON/routes/forexe/ddf_director.py:134](../PYTHON/routes/forexe/ddf_director.py#L134)

### ` {{_LEVEL}} `

Apariții în definiții **3** · în variante **0** · interogări **3**

- VERCON · nivel de modul · ` sql-276f28ba57a5f59270045736 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/cpv_catalog.py:11](../PYTHON/routes/vercon/cpv_catalog.py#L11)
- VERCON · ` _branch ` · ` sql-c83243ef7c1c14a4e82f2742 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/cpv_catalog.py:27](../PYTHON/routes/vercon/cpv_catalog.py#L27)
- VERCON · ` _branch ` · ` sql-d2db8e4b5a0ca92882b103a2 ` · ` sql.template ` · expresie Python. [PYTHON/routes/vercon/cpv_catalog.py:37](../PYTHON/routes/vercon/cpv_catalog.py#L37)

### ` {{CONVERTED_TAG}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Servicii comune K-BOT · ` converted_sql ` · ` sql-cd76c4c80ef0af3e4762e9ae ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/utils/clsf_pair.py:182](../PYTHON/utils/clsf_pair.py#L182)

## Permisiuni, legături temporare și configurare SQL

### ` {{_GRANT_PROCEDURE}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` _create_account ` · ` sql-f45244eebcd2251d3b7a3a5e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:718](../PYTHON/routes/inregistrare/provizionare.py#L718)

### ` {{', '.join(rights)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` grant_sql ` · ` sql-87409aad88e41c78f3209293 ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/privilege_policy.py:144](../PYTHON/routes/admin_cli/privilege_policy.py#L144)

### ` {{grantee}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` check_references ` · ` sql-48794f4975c635834a2cba5b ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare_drepturi.py:68](../PYTHON/routes/inregistrare/provizionare_drepturi.py#L68)

### ` {{int(LINK_TTL_HOURS)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` _store_link ` · ` sql-3dea2bcd91bacadb9be67c52 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:743](../PYTHON/routes/inregistrare/provizionare.py#L743)

### ` {{section}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _operations ` · ` sql-785e2bda0165337139216bca ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/privilege_policy.py:66](../PYTHON/routes/admin_cli/privilege_policy.py#L66)

### ` {{charset}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` _create_database ` · ` sql-6531b935f1433536db5d5198 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:520](../PYTHON/routes/inregistrare/provizionare.py#L520)

### ` {{collation}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` _create_database ` · ` sql-6531b935f1433536db5d5198 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:520](../PYTHON/routes/inregistrare/provizionare.py#L520)

### ` {{email}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- Portal K-BOT · ` _create_account ` · ` sql-31c00a4b9d82c05d2aa7730e ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/inregistrare/provizionare.py:712](../PYTHON/routes/inregistrare/provizionare.py#L712)

## Jurnal și declanșatoare SQL

### ` {{_q(LEDGER)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _ledger ` · ` sql-9a8aa2a4f1dcd2af9bbbf23c ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_source.py:30](../PYTHON/routes/admin_cli/admin_source.py#L30)

### ` {{_q(ONCE_LEDGER)}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _ledger ` · ` sql-adc8dde0754c141bf152f96a ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/admin_cli.py:953](../PYTHON/routes/admin_cli/admin_cli.py#L953)

### ` {{_q(ONE_TIME_LEDGER)}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- Portal K-BOT · ` _create_database ` · ` sql-1df68fa7333973bba90cfbbb ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/inregistrare/provizionare.py:537](../PYTHON/routes/inregistrare/provizionare.py#L537)

### ` {{LEDGER}} `

Apariții în definiții **6** · în variante **0** · interogări **5**

- KBotAdmin · ` _queries_touching ` · ` sql-95e260849bdc3233df6ba3cb ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_page.py:81](../PYTHON/routes/admin_cli/journal_page.py#L81)
- KBotAdmin · ` ensure_ledger ` · ` sql-5799d3a44f0fa9885f7280de ` · ` sql.template ` · expresie Python într-un f-string · 2 apariții. [PYTHON/routes/one_time/runner.py:253](../PYTHON/routes/one_time/runner.py#L253)
- KBotAdmin · ` ledger_state ` · ` sql-29b4b4709359c6ed61779657 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/one_time/runner.py:264](../PYTHON/routes/one_time/runner.py#L264)
- KBotAdmin · ` _run_on ` · ` sql-f2fdbd6c558fe0afe2415143 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/one_time/runner.py:300](../PYTHON/routes/one_time/runner.py#L300)
- KBotAdmin · ` status ` · ` sql-a08242f238ef8dd35e96b019 ` · ` sql.template ` · expresie Python într-un f-string. [PYTHON/routes/one_time/runner.py:428](../PYTHON/routes/one_time/runner.py#L428)

### ` {{event}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` desired.add ` · ` sql-f00703cee75077f1c499b6ad ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233)

### ` {{timing}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` desired.add ` · ` sql-f00703cee75077f1c499b6ad ` · ` sql.template ` · formatare Python cu %. [PYTHON/routes/admin_cli/journal_triggers.py:233](../PYTHON/routes/admin_cli/journal_triggers.py#L233)

## Filtre pentru datele de curățat în VERCON

### ` {{gone_b}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-bb396b7d863a28200585f97b ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:215](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L215)

### ` {{gone_n}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-065039fbc63b50ecffb53891 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:218](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L218)

### ` {{keep_b}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-bb396b7d863a28200585f97b ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:215](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L215)

### ` {{keep_n}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-065039fbc63b50ecffb53891 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:218](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L218)

### ` {{pb}} `

Apariții în definiții **3** · în variante **0** · interogări **2**

- KBotAdmin · ` _blockers ` · ` sql-a7d5bb3d7fa23d856c489186 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:207](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L207)
- KBotAdmin · ` _blockers ` · ` sql-4185b9f935dc6da50c15ea20 ` · ` sql.template ` · expresie Python · 2 apariții. [PYTHON/routes/admin_cli/vercon_oi_golire.py:223](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L223)

### ` {{pn}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-adcc19b496eb63f6dae6d7ee ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:203](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L203)

### ` {{pp}} `

Apariții în definiții **2** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-4185b9f935dc6da50c15ea20 ` · ` sql.template ` · expresie Python · 2 apariții. [PYTHON/routes/admin_cli/vercon_oi_golire.py:223](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L223)

### ` {{reg_sql}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` _blockers ` · ` sql-51f71beb807fa59d570b899c ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/vercon_oi_golire.py:235](../PYTHON/routes/admin_cli/vercon_oi_golire.py#L235)

## Filtre pe copil în ADECHIT

### ` {{_kid("b")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` profile ` · ` sql-9c7e0dc99636bf6a1965106d ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/adechit_copil.py:125](../PYTHON/routes/admin_cli/adechit_copil.py#L125)

### ` {{_kid("i")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` profile ` · ` sql-db2810fe00bc9d005a343b57 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/adechit_copil.py:109](../PYTHON/routes/admin_cli/adechit_copil.py#L109)

### ` {{_kid("ps")}} `

Apariții în definiții **2** · în variante **0** · interogări **2**

- KBotAdmin · ` profile ` · ` sql-bb3eedb9f9ccca844d02deeb ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/adechit_copil.py:95](../PYTHON/routes/admin_cli/adechit_copil.py#L95)
- KBotAdmin · ` profile ` · ` sql-0b3e30dae8c15faebda06a56 ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/adechit_copil.py:103](../PYTHON/routes/admin_cli/adechit_copil.py#L103)

### ` {{_kid("r")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` profile ` · ` sql-f13b47c08b3b369305d2a50e ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/adechit_copil.py:161](../PYTHON/routes/admin_cli/adechit_copil.py#L161)

### ` {{_kid("t")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` profile ` · ` sql-d9cc3abbd38d95981dbb111c ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/adechit_copil.py:134](../PYTHON/routes/admin_cli/adechit_copil.py#L134)

### ` {{_kid("z")}} `

Apariții în definiții **1** · în variante **0** · interogări **1**

- KBotAdmin · ` profile ` · ` sql-afc8a49d3d1f82afccf2cc0b ` · ` sql.template ` · expresie Python. [PYTHON/routes/admin_cli/adechit_copil.py:117](../PYTHON/routes/admin_cli/adechit_copil.py#L117)
