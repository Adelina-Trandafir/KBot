"""Values the program decides only while it runs (a chosen base, table, column, a condition put together from pieces).
Each was written from the code at that place; the generator shows them as «exemplu» and checks the filled query on the local base.

Key: (end of the file path, expression exactly as in the catalog). Value: (text put in the query, Romanian note read by the operator).
"""

_Q = '`%s`'
DB = (_Q % '000_DEMO', 'baza aleasă la rulare')
JOURNAL_ROW = ("'{}'", 'bucată de JSON cu valorile rândului, construită de declanșator')

_ROW = "'a', 'b', NOW(), '000_DEMO', 'Parteneri', 'S', 1, '{}', '{}', NULL, USER(), CONNECTION_ID()"
_VALUES = (_ROW, 'cele douăsprezece valori ale unui rând de jurnal')

SITES = {
    ('admin_cli/angajament_stergere.py', 90, 'c[0]'): ('IDORDP IN (%s)', 'ordonanțările angajamentului'),
    ('admin_cli/angajament_stergere.py', 92, 'c[0]'): ('IDREV IN (%s)', 'reviziile angajamentului'),
    ('admin_cli/vercon_oi_golire.py', 185, 'where'): ('1=1', 'condiția pasului de golire'),
    ('admin_cli/vercon_oi_golire.py', 233, "year_sql.replace(date, 't.' + date)"): ('(YEAR(t.DATABP) IN (%s))', 'condiția pe anii aleși'),
    ('utils/partner_accounts.py', 272, 'where'): ('IdPartener = %s', 'conturile proprietarului'),
}

EXAMPLES = {
    ('adechit/repository.py', "''.join(f' AND `{key}`=%s' for key in filters)"): ('', 'câte o condiție « AND `coloană`=%s » pentru fiecare filtru cerut'),
    ('adechit/repository.py', 'where'): (' WHERE `SubunitId`=%s', 'filtrul pe subunitate, plus filtrele cerute'),
    ('adechit/repository.py', 'sub'): ('1', 'numărul subunității curente, scris direct în text'),
    ('adechit/repository.py', 'people'): ('SELECT IDP FROM AD_Prezenta WHERE SubunitId=1 AND IDL=%s AND IDG=%s', 'copiii din luna și grupa alese'),
    ('adechit/repository.py', 'attendance'): ('SELECT IDZ FROM AD_Prezenta WHERE SubunitId=1 AND IDP IN (SELECT IDP FROM AD_Prezenta WHERE SubunitId=1 AND IDL=%s AND IDG=%s)',
                                             'prezențele acelorași copii'),
    ('adechit/repository.py', 'clause'): ('IDP IN (SELECT IDP FROM AD_Prezenta WHERE SubunitId=1 AND IDL=%s AND IDG=%s)', 'condiția tabelei (plătitori: copiii lunii)'),
    ('adechit/repository.py', 'key'): ('IDP', 'cheia tabelei (din descrierea ei)'),
    ('adechit/repository.py', 'table'): ('Platitori', 'tabela ADECHIT cerută (fără prefixul AD_)'),
    ('adechit/repository.py', 'SCHEMA[table]["key"]'): ('IDP', 'cheia tabelei alese'),
    ('adechit/repository.py', "','.join(f'`{k}`=%s' for k in changes)"): ('`Nume`=%s', 'coloanele modificate'),
    ('forexe/angajament_dump.py', "', '.join(parts)"): ('`IDR`, `CodAngajament`', 'coloanele tabelei exportate'),
    ('forexe/angajament_dump.py', 'table'): ('FX_Receptii', 'tabela exportată'),
    ('forexe/angajament_dump.py', 'key_column'): ('CodAngajament', 'coloana după care se exportă'),
    ('forexe/angajament_dump.py', 'order'): ('', 'ordonarea după cheia primară'),
    ('forexe/prelucrare.py', '", ".join(assignments)'): ('Descriere = %s', 'doar coloanele care au ceva de scris'),
    ('admin_cli/angajament_stergere.py', '_q(table)'): (_Q % 'FX_Angajamente', 'tabela numărată sau golită'),
    ('admin_cli/angajament_stergere.py', 'where'): ('CodAngajament=%s', 'condiția tabelei respective'),
    ('admin_cli/ddf_headers.py', 'table'): ('FX_DDF_REV', 'tabela care ține antetul'),
    ('admin_cli/ddf_headers.py', "' OR '.join(clauses)"): ('IDDF=%s', 'legăturile după care se caută'),
    ('admin_cli/journal_triggers.py', '"".join(" %s;\\n" % s for s in statements)'): ('', 'instrucțiunile declanșatorului'),
    ('admin_cli/vercon_oi_golire.py', 'source'): ('VC_OI_Produse', 'tabela pasului de golire'),
    ('admin_cli/vercon_oi_golire.py', "' UNION '.join(batches)"): ('SELECT IDBO FROM VC_OI_Produse', 'pozițiile documentelor din anii aleși'),
    ('vercon/repository.py', 'table'): ('VC_Intrari', 'tabela cerută'),
    ('vercon/depreciation_source.py', 'listed'): ('1, 2', 'numerele pozițiilor cerute'),
    ('vercon/depreciation_source.py', 'kind'): ('handover', 'felul mișcării'),
    ('vercon/report_query.py', "' AND '.join(predicates)"): ('category IS NULL', 'selecția făcută în raport'),

    # «{name}» fields
    ('forexe/receptii_cumulat.py', '{filtru}'): ('', 'filtrul pe un singur angajament; gol = toate'),
    ('forexe/tree.py', '{are_note_cab}'): ('@_ARE_NOTE_CAB', 'are note de corecție CAB'),
    ('forexe/tree.py', '{are_primite}'): ('@_ARE_PRIMITE', 'are facturi primite'),
    ('forexe/tree.py', '{data_actualizare}'): ('@_DATA_ACTUALIZARE', 'data ultimei actualizări'),
    ('forexe/tree.py', '{alias}'): ('@_ALIAS', 'numele dat de operator angajamentului'),
    ('forexe/tree.py', '{id_tip}'): ('@_ID_TIP', 'numărul grupei angajamentului'),
    ('forexe/tree.py', '{tip_den}'): ('@_TIP_DEN', 'denumirea grupei'),
    ('vercon/document_search.py', '{k}'): ('IDBP', 'cheia documentului (după fel)'),
    ('vercon/document_search.py', '{tb}'): ('VC_OI_Predare', 'tabela documentului'),
    ('vercon/document_search.py', '{h}'): ('IDC_BP', 'coloana cu primitorul (după fel)'),
    ('vercon/document_search.py', '{old}'): ('NULL', 'cine a predat (doar la transfer)'),
    ('vercon/document_search.py', '{oj}'): ('', 'legătura cu cine a predat (doar la transfer)'),

    ('admin_cli/admin_cli.py', '_q(db)'): DB,
    ('admin_cli/admin_cli.py', '_q(t["n"])'): (_Q % 'Parteneri', 'fiecare tabelă a bazei, pe rând'),
    ('admin_cli/admin_cli.py', '_q(name)'): (_Q % 'Parteneri', 'fiecare tabelă aleasă, pe rând'),
    ('admin_cli/admin_cli.py', 'limit'): ('200', 'numărul de rânduri cerut (cel mult 5000)'),
    ('admin_cli/admin_dbview.py', '", ".join(_q(c) for c in pk)'): ('`IdPartener`', 'coloanele cheii primare a tabelei alese'),
    ('admin_cli/admin_dbview.py', '_select_list(columns)'): ('*', 'toate coloanele tabelei alese, fiecare pregătită de afișare'),
    ('admin_cli/admin_dbview.py', '_q(db)'): DB,
    ('admin_cli/admin_dbview.py', '_q(table)'): (_Q % 'Parteneri', 'tabela aleasă în pagină'),
    ('admin_cli/admin_dbview.py', 'where'): ('', 'condiția din filtrele puse în pagină; fără filtre e goală'),
    ('admin_cli/admin_dbview.py', '_order_by(pk)'): (' ORDER BY `IdPartener`', 'ordonare după cheia primară; goală dacă tabela nu are'),
    ('admin_cli/admin_dbview.py', 'limit + 1'): ('201', 'pagina plus un rând, ca să se știe dacă mai sunt'),
    ('admin_cli/admin_dbview.py', 'q'): ('`DenumirePartener`', 'coloana ale cărei valori se cer'),
    ('admin_cli/admin_dbview.py', 'order'): ('`DenumirePartener`', 'ordinea valorilor'),
    ('admin_cli/admin_dbview.py', '" AND ".join("%s = %%s" % _q(c) for c in pk)'): ('`IdPartener` = %s', 'condiția pe cheia primară a rândului'),
    ('admin_cli/admin_dbview.py', 'args.offset'): ('0', 'al câtelea rând se cere'),
    ('admin_cli/admin_dbview.py', 'select'): ('LEFT(`DenumirePartener`, 100000), CHAR_LENGTH(`DenumirePartener`)', 'valoarea unei celule și lungimea ei'),
    ('admin_cli/admin_demo.py', '_q(table)'): (_Q % 'Parteneri', 'tabela numărată'),
    ('admin_cli/journal_triggers.py', '_q(table)'): (_Q % 'Parteneri', 'tabela pe care se pune declanșatorul'),
    ('forexe/angajamente.py', '" AND ".join(main_where_parts)'): ('COALESCE(FI.IdUnitate, 0) = %s', 'condițiile alese: unitate, an, angajament'),
    ('admin_cli/admin_demo.py', 'target'): ('`000_DEMO`.`Parteneri`', 'tabela rescrisă în baza demo'),
    ('admin_cli/admin_demo.py', 'where'): ('`CodFiscal` IS NOT NULL', 'rândurile care au ce fi înlocuit'),
    ('admin_cli/admin_demo.py', '_q(src)'): (_Q % '000_DEMO', 'baza din care se copiază'),
    ('admin_cli/admin_demo.py', '_q(t["table"])'): (_Q % 'Parteneri', 'fiecare tabelă de copiat, pe rând'),
    ('admin_cli/admin_demo.py', '", ".join(_q(c["name"]) for c in columns)'): ('`IdPartener`, `IdUnitate`, `CodPartener`, `DenumirePartener`', 'coloanele tabelei copiate'),
    ('admin_cli/admin_demo.py', '", ".join(exprs)'): ('`IdPartener`, `IdUnitate`, `CodPartener`, `DenumirePartener`', 'aceleași coloane, cu datele înlocuite unde trebuie'),
    ('admin_cli/admin_demo.py', '_q(column)'): ('`CodFiscal`', 'coloana verificată după copiere'),
    ('admin_cli/admin_demo.py', '_norm_sql(column)'): ("REGEXP_REPLACE(UPPER(TRIM(`CodFiscal`)),'^RO','')", 'codul fiscal fără «RO»'),
    ('admin_cli/admin_query.py', 'limit + 1'): ('201', 'pagina plus un rând'),
    ('admin_cli/angajament_stergere.py', 'c_ddf[0]'): ('IDDF IN (%s)', 'documentele de fundamentare ale angajamentului'),
    ('admin_cli/angajament_stergere.py', 'c_rr[0]'): ('IDRR IN (%s)', 'recepțiile angajamentului'),
    ('admin_cli/angajament_stergere.py', 'c[0]'): ('CodAngajament=%s', 'oricare dintre legăturile angajamentului'),
    ('admin_cli/angajament_stergere.py', '",".join(_q(c) for c in pick)'): ('`Alias`,`Descriere`,`Stare`', 'coloanele care există din cele trei'),
    ('admin_cli/angajament_stergere.py', 'c_nc[0]'): ('IDNC IN (%s)', 'notele de corecție găsite'),
    ('admin_cli/angajament_stergere.py', 'c_drop[0]'): ('IDNC IN (%s)', 'notele care se șterg'),
    ('admin_cli/angajament_stergere.py', 'cond[0]'): ('IDDF IN (%s)', 'condiția tabelei din care se șterge'),
    ('admin_cli/avacont_wipe.py', '_q(table)'): (_Q % 'TZ_Oper', 'fiecare tabelă de golit'),
    ('admin_cli/clasificatii_dubluri.py', '_q(column)'): ('`IdClsf`', 'coloana care leagă de clasificație'),
    ('admin_cli/clasificatii_dubluri.py', 'full'): ('`000_DEMO`.`FX_Indicatori`', 'tabela care leagă de clasificație'),
    ('admin_cli/clasificatii_dubluri.py', '_q(schema)'): DB,
    ('admin_cli/clasificatii_dubluri.py', '_q(table)'): (_Q % 'FX_Indicatori', 'tabela care leagă de clasificație'),
    ('admin_cli/journal_page.py', 'limit'): ('200', 'numărul de rânduri cerut'),
    ('admin_cli/journal_triggers.py', 'here[0][2]'): ('1=1', 'legătura cu rândul șters (din OLD)'),
    ('admin_cli/journal_triggers.py', 'source'): ('FROM `000_DEMO`.`Parteneri` t0 WHERE 1=1', 'rândurile copil atinse de ștergerea în cascadă'),
    ('admin_cli/journal_triggers.py', '_q(name)'): ('`trg_jrn_exemplu`', 'numele declanșatorului'),
    ('admin_cli/journal_triggers.py', 'body'): ('BEGIN END', 'corpul declanșatorului'),
    ('admin_cli/privilege_policy.py', "', '.join(rights)"): ('SELECT, INSERT, UPDATE, DELETE', 'drepturile rolului'),
    ('admin_cli/privilege_policy.py', '_q(db)'): DB,
    ('admin_cli/privilege_policy.py', '_q(table)'): (_Q % 'Parteneri', 'tabela pe care se dă dreptul'),
    ('admin_cli/unitati_proiect.py', '_q(column)'): ('`IdClsf`', 'coloana care leagă de clasificație'),
    ('admin_cli/unitati_proiect.py', 'full'): ('`000_DEMO`.`FX_Indicatori`', 'tabela care leagă de clasificație'),
    ('admin_cli/unitati_proiect.py', '_q(table)'): (_Q % 'FX_Indicatori', 'tabela cu rânduri nelegate'),
    ('admin_cli/unitati_proiect.py', '_loose_where(clsf)'): ('`IdClsf` IN (SELECT IDClsf FROM Clasificatii WHERE IdUnitate=%s)', 'rândurile legate de clasificații ale unității-proiect'),
    ('admin_cli/unitati_proiect.py', "', '.join(assignments)"): ('`IdClsf`=%s', 'coloanele mutate pe clasificația de bază'),
    ('admin_cli/vercon_bc_delete.py', 'column'): ('IdBonConsum', 'coloana care leagă de bonul de consum'),
    ('admin_cli/vercon_oi_golire.py', "year_sql.replace(date, 't.' + date)"): ('(YEAR(t.DataBC) IN (%s))', 'condiția pe anii aleși'),
    ('admin_cli/vercon_oi_golire.py', "_year_in('p.DATABT', years)[0]"): ('YEAR(p.DATABT) IN (%s)', 'anii aleși, pe data bonului de transfer'),
    ('admin_cli/vercon_oi_golire.py', "_year_in('p.DATABP', years)[0]"): ('YEAR(p.DATABP) IN (%s)', 'anii aleși, pe data bonului de predare'),
    ('admin_cli/vercon_oi_golire.py', 'pn'): ('YEAR(n.Data) IN (%s)', 'anii aleși, pe data NIR'),
    ('admin_cli/vercon_oi_golire.py', 'pb'): ('YEAR(h.DataBC) IN (%s)', 'anii aleși, pe data bonului de consum'),
    ('admin_cli/vercon_oi_golire.py', 'pp'): ('YEAR(p.DATABP) IN (%s)', 'anii aleși, pe data bonului de predare'),
    ('admin_cli/vercon_oi_golire.py', 'keep_b'): ('NOT (YEAR(k.DataBC) IN (%s))', 'bonurile din anii care rămân'),
    ('admin_cli/vercon_oi_golire.py', 'gone_b'): ('YEAR(d.DataBC) IN (%s)', 'bonurile din anii care se golesc'),
    ('admin_cli/vercon_oi_golire.py', 'keep_n'): ('NOT (YEAR(k.Data) IN (%s))', 'NIR-urile din anii care rămân'),
    ('admin_cli/vercon_oi_golire.py', 'gone_n'): ('YEAR(d.Data) IN (%s)', 'NIR-urile din anii care se golesc'),
    ('admin_cli/vercon_oi_golire.py', 'reg_sql'): ('o.IDBO IN (SELECT IDBO FROM VC_OI_Produse)', 'condiția «poziția ține de un document din anii aleși»'),
    ('admin_cli/vercon_oi_golire.py', 'where'): ('1=1', 'regula seriei de numere care se reia de la zero'),
    ('admin_cli/vercon_profile.py', 'select'): ('', 'coloane în plus pentru unele tabele'),
    ('admin_cli/vercon_profile.py', '_q(table)'): (_Q % 'VC_Intrari', 'tabela mișcărilor produsului'),
    ('admin_cli/vercon_profile.py', 'join'): ('', 'legătură în plus pentru unele tabele'),
    ('admin_cli/vercon_profile.py', '_q(columns[0])'): ('`ID`', 'prima coloană a tabelei, pentru ordonare'),
    ('admin_cli/vercon_wipe.py', '_q(table)'): (_Q % 'VC_NIR', 'fiecare tabelă de golit'),

    ('plan_cont/conturi.py', 'table'): ('DefaClsfF', 'nomenclatorul verificat'),
    ('plan_cont/conturi.py', 'column'): ('ClsfF', 'coloana din nomenclator'),
    ('operatii/note_manuale.py', 'account_filter'): ('', 'în plus, conturile deja folosite de operație (când se modifică una)'),
    ('operatii/note_manuale.py', 'partner_filter'): ('', 'în plus, partenerii deja folosiți de operație (când se modifică una)'),
    ('operatii/NoteC_scriere.py', 'table'): ('TZ_Debit', 'TZ_Debit sau TZ_Credit, pe rând'),
    ('salarii/documente.py', 'column'): ('IdSalarii', 'IdSalarii sau IdSalariiLinie, după felul documentului'),
    ('salarii/documente.py', '_coloana(fel)'): ('IdSalarii', 'IdSalarii sau IdSalariiLinie, după felul documentului'),
    ('salarii/stat_incarcare.py', 'column'): ('IdSalarii', 'IdSalarii sau IdSalariiLinie, pe rând'),
    ('forexe/angajament_dump.py', '", ".join(f"`{c}`" for c in entry["pk"])'): ('`IDR`', 'cheia primară a tabelei exportate'),
    ('forexe/finantare_buget_trim.py', 'table'): ('ORG_BugetCheltuiala', 'ORG_BugetVenit sau ORG_BugetCheltuiala'),
    ('forexe/finantare_buget_trim.py', 'column'): ('IdClsf', 'coloana de clasificație a tabelei alese'),
    ('forexe/finantare_buget_trim.py', '", ".join(columns)'): ('IdOrgBuget, IdClsf, Trim1, Trim2, Trim3, Trim4', 'coloanele liniei de buget'),
    ('inregistrare/provizionare_drepturi.py', 'schema'): ('AVACONT_COMUN', 'baza de referință'),
    ('inregistrare/provizionare_drepturi.py', 'table'): ('Unitati', 'tabela de referință'),
    ('inregistrare/provizionare_drepturi.py', 'grantee'): ("'kbot'@'localhost'", 'contul serverului'),
    ('inregistrare/provizionare.py', '_q(dc)'): ('`000_DEMO`', 'baza nouă a unității (aici: baza de probă)'),
    ('inregistrare/provizionare.py', 'dc'): ('000_DEMO', 'baza nouă a unității (aici: baza de probă)'),
    ('inregistrare/provizionare.py', 'charset'): ('utf8mb3', 'setul de caractere al bazei model'),
    ('inregistrare/provizionare.py', 'collation'): ('utf8mb3_general_ci', 'ordinea de comparare a bazei model'),
    ('inregistrare/provizionare.py', '_q(table)'): (_Q % 'Parteneri', 'fiecare tabelă a bazei model'),
    ('inregistrare/provizionare.py', '_q(view)'): (_Q % 'VW_EXEMPLU', 'fiecare vedere a bazei model'),
    ('inregistrare/provizionare.py', 'email'): ("'operator@exemplu.ro'@'%'", 'contul nou'),
    ('one_time/runner.py', 'db'): ('000_DEMO', 'baza pe care rulează'),
    ('vercon/archive.py', "spec['table']"): ('VC_Intrari', 'tabela documentului, după felul lui'),
    ('vercon/archive.py', "spec['key']"): ('IdIntrare', 'cheia documentului, după felul lui'),
    ('vercon/archive.py', 'table'): ('VC_Intrari', 'fiecare tabelă a documentului, pe rând'),
    ('vercon/archive.py', 'where'): ('SubunitId=%s AND GestiuneId=%s AND IdIntrare=%s', 'condiția tabelei respective'),
    ('vercon/bu_links.py', 'key'): ('DEST_NIR', 'coloana care leagă de documentul de destinație'),
    ('vercon/report_period.py', "' UNION ALL '.join(statements)"): ('SELECT Data AS d FROM VC_NIR WHERE SubunitId=%s', 'câte o instrucțiune pentru fiecare fel de mișcare'),
    ('vercon/report_query.py', 'table'): ('VC_NIR', 'tabela cerută de raport'),
    ('vercon/report_query.py', 'statement'): ('SELECT 1 AS category, 2 AS product', 'interogarea raportului'),
    ('vercon/repository.py', 'cols'): ('*', 'coloanele cerute'),
    ('vercon/repository.py', 'sql'): ('SubunitId=%s AND GestiuneId=%s', 'condiția cerută plus contextul gestiunii'),
    ('vercon/repository.py', "', '.join('`%s`' % c for c in names)"): ('`SubunitId`, `GestiuneId`, `IdIntrare`', 'coloanele rândului inserat'),
    ('vercon/repository.py', "', '.join(assignments)"): ('`Anulat`=%s', 'coloanele modificate'),
    ('vercon/repository.py', 'wsql'): ('SubunitId=%s AND GestiuneId=%s', 'condiția cerută plus contextul gestiunii'),
    ('vercon/storno_stock.py', "_name_join('i')"): ('LEFT JOIN VC_ProduseP pp ON pp.SubunitId=i.SubunitId AND pp.GestiuneId=i.GestiuneId AND pp.IdProdus=i.IdProdus '
                                                    'LEFT JOIN VC_Produse pr ON pr.SubunitId=pp.SubunitId AND pr.GestiuneId=pp.GestiuneId AND pr.ID=pp.ID', 'denumirea produsului'),
    ('vercon/supplier_create.py', "','.join(accounts.default_account_sql('P', _ACCOUNT[c]) + ' AS ' + c if c in _ACCOUNT else c for c in _COLUMNS)"): (
        '*', 'coloanele partenerului, cu IBAN-ul și banca propuse'),
    ('utils/clsf_pair.py', 't.key'): ('CodAI', 'cheia tabelei verificate'),
    ('utils/clsf_pair.py', 'unit'): ('T.IdUnitate', 'unitatea rândului'),
    ('utils/clsf_pair.py', 'src'): ('`FX_Indicatori` T', 'tabela verificată, cu legăturile ei'),
    ('utils/clsf_pair.py', "_q(db, 'Clasificatii')"): ('`Clasificatii`', 'nomenclatorul de clasificații'),
    ('utils/clsf_pair.py', 'acc'): ('T.`IdClsf`', 'coloana cu numărul din Access'),
    ('utils/dependente.py', '_quote(table)'): (_Q % 'FX_Indicatori', 'fiecare tabelă care depinde de rând'),
    ('utils/dependente.py', '_quote(column)'): ('`IdClsf`', 'coloana care leagă'),
    ('utils/partner_accounts.py', "match('C')"): ('C.IdPartener = %s', 'conturile proprietarului (partener, furnizor sau persoană)'),
    ('utils/partner_accounts.py', "match('C2')"): ('C2.IdPartener = %s', 'aceeași condiție, pentru numărare'),
    ('utils/partner_accounts.py', 'where'): ('C.IdPartener = %s', 'conturile proprietarului (partener, furnizor sau persoană)'),
}


for _text in ('_values(db, child, "S", 1, rowkey, old, "NULL")', '_values(db, child, "M", 1, rowkey, old, new)'):
    EXAMPLES[('admin_cli/journal_triggers.py', _text)] = _VALUES


def example(path, line, expression):
    flat = ' '.join(expression.split())
    for (end, at, text), value in SITES.items():
        if at == line and text == flat and path.endswith(end):
            return value
    if path.endswith('admin_cli/journal_triggers.py') and flat.startswith('_values(db, name'):
        return _VALUES
    for (end, text), value in EXAMPLES.items():
        if path.endswith(end) and text == flat:
            return value
    return None
