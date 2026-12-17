# Propunere de etichete după ce produce expresia

SLICE-SQ01-09 · propunerea aprobată; etichetele sunt în catalog din 17.12.2026 (ce s-a redenumit în Python: vezi worklog-ul). Cifrele de mai jos sunt cele de dinainte de schimbare.

Acoperă expresiile Python din șabloanele catalogului (`sql.parts`). Marcatorii `{{TABLE:Nume}}` din rapoartele VERCON rămân cum sunt și nu intră în cifre.

**Acum: 372 expresii diferite, 1047 apariții. După: 85 nume** (29 etichete comune care înlocuiesc 316 expresii, plus 56 care rămân singure).

- **Grupa A:** același cod sau același rezultat, se schimbă doar numele variabilei sau argumentul.
- **Grupa B:** același rol în SQL, conținutul diferă de la un apel la altul.
- Când o interogare are aceeași etichetă peste expresii diferite (19 interogări), a doua devine `_2`, a treia `_3`.

| Etichetă | Grupa | Expresii înlocuite | Apariții |
|---|---|---:|---:|
| `{{FILTRU}}` | B | 67 | 124 |
| `{{LISTA_PARAMETRI}}` | A | 59 | 128 |
| `{{TABELA}}` | B | 39 | 205 |
| `{{LISTA_COLOANE}}` | B | 27 | 43 |
| `{{COD_FISCAL}}` | A | 12 | 23 |
| `{{COLOANA_CHEIE}}` | B | 11 | 52 |
| `{{COLOANA}}` | B | 10 | 40 |
| `{{FOR_UPDATE}}` | A | 9 | 30 |
| `{{LISTA_SET}}` | B | 8 | 9 |
| `{{LIMITA}}` | A | 8 | 11 |
| `{{BAZA}}` | B | 8 | 29 |
| `{{JOIN_PRODUS}}` | A | 7 | 10 |
| `{{ORDINE}}` | B | 6 | 7 |
| `{{FILTRU_COPIL}}` | A | 6 | 7 |
| `{{JOIN}}` | B | 5 | 6 |
| `{{VALORI_JURNAL}}` | A | 5 | 5 |
| `{{ALIAS}}` | B | 4 | 53 |
| `{{FURNIZORI}}` | A | 4 | 8 |
| `{{RECEPTII_ACTIVE}}` | A | 3 | 6 |
| `{{LISTA_VALORI}}` | B | 3 | 4 |
| `{{COLOANA_DATA}}` | B | 3 | 14 |
| `{{FARA_PROIECTE}}` | A | 2 | 14 |
| `{{OFFSET}}` | A | 2 | 2 |
| `{{BAZA_SURSA}}` | A | 2 | 4 |
| `{{BAZA_JURNAL}}` | A | 2 | 14 |
| `{{LINIE_TRIMISA}}` | A | 2 | 4 |
| `{{CONT_PARTENER}}` | A | 2 | 2 |
| `{{FROM_RECEPTII}}` | A | 2 | 4 |
| `{{TITULAR}}` | B | 2 | 2 |

## Grupa A

### `{{LISTA_PARAMETRI}}` — un șir de `%s` (pentru `IN (...)` sau `VALUES (...)`)

59 expresii · 128 apariții

`marks` (36) · `_marks(len(ids))` (8) · `", ".join(["%s"] * len(ids))` (5) · `sabloane` (5) · `marcaje` (4) · `','.join(['%s'] * len(wanted))` (3) · `k_marks` (3) · `locuri` (3) · `_marcaje(ids)` (2) · `', '.join(['%s'] * len(names))` (2) · `','.join(['%s'] * len(idrevs))` (2) · `','.join(['%s'] * len(ids))` (2) · `','.join(['%s'] * len(part))` (2) · `','.join(['%s'] * len(variants))` (2) · `'%s'` (2) · `", ".join(["%s"] * len(cpv))` (2) · `s2` (2) · `semne` (2) · `_in_clause(len(coduri))` (1) · `_marcaje(articole)` (1) · `_marcaje(randuri)` (1) · `_marks(ids)` (1) · `_marks(len(ids_oper))` (1) · `_marks(len(ids_primita))` (1) · `_marks(len(ordine))` (1) · `_marks(len(parte))` (1) · `_marks(len(scoase_aici))` (1) · `_marks(len(scoase))` (1) · `_marks(part)` (1) · `', '.join(['%s'] * len(_ROW_KEYS))` (1) · `','.join(['%s'] * len(batch))` (1) · `','.join(['%s'] * len(hashes))` (1) · `','.join(['%s'] * len(keys))` (1) · `','.join(['%s'] * len(owned))` (1) · `','.join(['%s'] * len(plan['idrhs']))` (1) · `','.join(['%s'] * len(prefixes))` (1) · `','.join(['%s'] * len(sending_ids))` (1) · `','.join(['%s'] * len(skip))` (1) · `','.join(['%s'] * len(spellings))` (1) · `", ".join(["%s"] * len(_COLOANE))` (1) · `", ".join(["%s"] * len(chunk))` (1) · `", ".join(["%s"] * len(clean))` (1) · `", ".join(["%s"] * len(codes))` (1) · `", ".join(["%s"] * len(cods))` (1) · `", ".join(["%s"] * len(coloane))` (1) · `", ".join(["%s"] * len(conturi_istorice))` (1) · `", ".join(["%s"] * len(id_cai))` (1) · `", ".join(["%s"] * len(idexf))` (1) · `", ".join(["%s"] * len(ids_oper))` (1) · `", ".join(["%s"] * len(ids_plata))` (1) · `", ".join(["%s"] * len(names))` (1) · `", ".join(["%s"] * len(parteneri_istorici))` (1) · `", ".join(["%s"] * len(pleaca))` (1) · `", ".join(["%s"] * len(um))` (1) · `",".join(["%s"] * len(wanted))` (1) · `parametri` (1) · `placeholders` (1) · `sabloane_lg` (1) · `sabloane_rz` (1)

### `{{COD_FISCAL}}` — codul fiscal normalizat al unei coloane

12 expresii · 23 apariții

`supplier` (5) · `suppliers.sql('CodFiscal')` (4) · `partner_links.fiscal_sql("P.CodFiscal")` (3) · `_fiscal_sql("p.CodFiscal")` (2) · `fiscal` (2) · `_norm_sql(col)` (1) · `associations.fiscal_sql("p.CodFiscal")` (1) · `fiscal_sql('f.CuiNormalizat')` (1) · `partner_links.fiscal_sql('CodFiscal')` (1) · `partner_links.fiscal_sql('P.CodFiscal')` (1) · `partner_links.fiscal_sql('Q.CodFiscal')` (1) · `partner_links.fiscal_sql("CodFiscal")` (1)

### `{{FOR_UPDATE}}` — blocarea rândurilor, când e cerută

9 expresii · 30 apariții

`' FOR UPDATE' if lock else ''` (9) · `blocare` (6) · `" FOR UPDATE" if blocheaza else ""` (4) · `" FOR UPDATE" if for_update else ""` (4) · `' FOR UPDATE' if locked else ''` (2) · `" FOR UPDATE" if lock else ""` (2) · `' FOR UPDATE' if for_update else ''` (1) · `' FOR UPDATE' if p_lock else ''` (1) · `" FOR UPDATE" if p_lock else ""` (1)

### `{{LIMITA}}` — numărul din `LIMIT`

8 expresii · 11 apariții

`limit + 1` (3) · `limit` (2) · `_LIMIT` (1) · `LIMITA_PARTENERI` (1) · `MAX_ANGAJAMENTE` (1) · `MAX_DDF` (1) · `MAX_LIST` (1) · `ROW_LIMIT + 1` (1)

### `{{JOIN_PRODUS}}` — legătura cu produsul

7 expresii · 10 apariții

`_name_join('i')` (3) · `_name_join('x')` (2) · `_name_join('l')` (1) · `_name_join('o')` (1) · `_name_join('s')` (1) · `_name_join('t')` (1) · `docs._name_join('x')` (1)

### `{{FILTRU_COPIL}}` — filtrul pe copil din ADECHIT

6 expresii · 7 apariții

`_kid("ps")` (2) · `_kid("b")` (1) · `_kid("i")` (1) · `_kid("r")` (1) · `_kid("t")` (1) · `_kid("z")` (1)

### `{{VALORI_JURNAL}}` — valorile scrise de declanșator în jurnal

5 expresii · 5 apariții

`_values(db, child, "M", 1, rowkey, old, new)` (1) · `_values(db, child, "S", 1, rowkey, old, "NULL")` (1) · `_values(db, name, "A", 0, _json("NEW", t.pk), "NULL", _json("NEW", ...` (1) · `_values(db, name, "M", 0, _json("NEW", t.pk), _json("OLD", t.kept),...` (1) · `_values(db, name, "S", 0, _json("OLD", t.pk), _json("OLD", t.kept),...` (1)

### `{{FURNIZORI}}` — relația furnizorilor (un rând pe cod fiscal)

4 expresii · 8 apariții

`suppliers.relation()` (5) · `relation(active_only)` (1) · `suppliers.relation(False)` (1) · `suppliers.relation(True)` (1)

### `{{RECEPTII_ACTIVE}}` — exclude recepțiile șterse

3 expresii · 6 apariții

`fara_receptii_sterse("H")` (3) · `fara_receptii_sterse("lh")` (2) · `fara_receptii_sterse("H", "%s")` (1)

### `{{FARA_PROIECTE}}` — exclude unitățile marcate ca proiect

2 expresii · 14 apariții

`not_project("Clasificatii.IdUnitate")` (10) · `not_project("C.IdUnitate")` (4)

### `{{OFFSET}}` — numărul din `OFFSET`

2 expresii · 2 apariții

`args.offset` (1) · `offset` (1)

### `{{BAZA_SURSA}}` — baza din care se copiază

2 expresii · 4 apariții

`_q(src)` (2) · `SOURCE_DB` (2)

### `{{BAZA_JURNAL}}` — schema de jurnal

2 expresii · 14 apariții

`JOURNAL_DB` (7) · `jt.JOURNAL_DB` (7)

### `{{LINIE_TRIMISA}}` — linia de factură trimisă la VERCON

2 expresii · 4 apariții

`sent_line_sql('t.IdTrimitere', 'l.IdLinie')` (2) · `shared.sent_line_sql('%s', 'l.IdLinie')` (2)

### `{{CONT_PARTENER}}` — contul propus al partenerului (IBAN sau bancă)

2 expresii · 2 apariții

`default_account_sql('p', 'Banca')` (1) · `default_account_sql('p', 'IBAN')` (1)

### `{{FROM_RECEPTII}}` — blocul `FROM` al arborelui de recepții

2 expresii · 4 apariții

`_FROM` (3) · `receipt_tree._FROM` (1)

## Grupa B

### `{{FILTRU}}` — o condiție din `WHERE` (sau bucata `AND ...`)

67 expresii · 124 apariții

`where` (28) · `c[0]` (7) · `conditie` (4) · `extra` (4) · `condition` (3) · `pb` (3) · `valid` (3) · `_loose_where(clsf)` (2) · `' AND '.join(clauses)` (2) · `" AND ".join(where)` (2) · `"" if comuna else " WHERE IdSubunitate = %s"` (2) · `c_ddf[0]` (2) · `clause` (2) · `exercise` (2) · `ord_fields_signed_sql("o")` (2) · `pp` (2) · `where_cod.format('H')` (2) · `wsql` (2) · `year_sql.replace(date, 't.' + date)` (2) · `_cond_h("H4")` (1) · `_IN_UNIT` (1) · `_SC` (1) · `_year_in('p.DATABP', years)[0]` (1) · `_year_in('p.DATABT', years)[0]` (1) · `' AND '.join(filters)` (1) · `' AND '.join(predicates)` (1) · `' AND COALESCE(p.Ascuns,0)=0' if active_only else ''` (1) · `' AND IdMasina=%s' if scoped is not None else ''` (1) · `' OR '.join(where)` (1) · `'' if cancelled else 'AND t.ANULAT=0'` (1) · `''.join(f' AND '{key}'=%s' for key in filters)` (1) · `'AND ' + ' AND '.join(filters) + ' ' if filters else ''` (1) · `'WHERE ' + ' AND '.join(filters) if filters else ''` (1) · `" AND " + condition if condition else ""` (1) · `" AND ".join("%s = %%s" % _q(c) for c in pk)` (1) · `" AND ".join(main_where_parts)` (1) · `" AND I.CodAI = %s" if one_ai else ""` (1) · `"" if comuna else " AND IdSubunitate = %s"` (1) · `"AND YEAR(d.Data) = %s " if an else ""` (1) · `"TRIM(CNP)=%s" if by_cnp else "IDP=%s"` (1) · `bots` (1) · `c_drop[0]` (1) · `c_nc[0]` (1) · `c_rr[0]` (1) · `cond[0]` (1) · `conditie_cont` (1) · `conditie_partener` (1) · `date_limit` (1) · `filtru` (1) · `filtru_idrh` (1) · `gone_b` (1) · `gone_n` (1) · `here[0][2]` (1) · `hidden` (1) · `keep_b` (1) · `keep_n` (1) · `match('C')` (1) · `match('C2')` (1) · `oi_custody.document_where(family)` (1) · `orphan_where_extra` (1) · `pn` (1) · `predicate` (1) · `reg_sql` (1) · `SC` (1) · `SCOPE` (1) · `where_cod.format('FX_Receptii_R')` (1) · `where_cod.format('FX_Receptii_RHR')` (1)

### `{{TABELA}}` — numele unei tabele sau al unei vederi

39 expresii · 205 apariții

`table` (49) · `TABLE` (33) · `_q(table)` (19) · `tabela` (14) · `tabel` (12) · `bu_links.TABLE` (7) · `LEDGER` (6) · `_TARGET` (5) · `bu_links.LINES` (4) · `full` (4) · `spec['tabela']` (4) · `_q(t["table"])` (3) · `BANC_TABLE` (3) · `CHUNK_TABLE` (3) · `header` (3) · `lines` (3) · `target` (3) · `_q(db, 'Clasificatii')` (2) · `_q(ONE_TIME_LEDGER)` (2) · `FURNIZOR_TABLE` (2) · `furnizori.TABLE` (2) · `sfp.OPTION_TABLE` (2) · `SIGN_TABLE` (2) · `spec['parinte']` (2) · `spec['table']` (2) · `_q(db, 'FX_Indicatori')` (1) · `_q(LEDGER)` (1) · `_q(None, table)` (1) · `_q(ONCE_LEDGER)` (1) · `_q(t["n"])` (1) · `_q(view)` (1) · `_quote(table)` (1) · `meal[0]` (1) · `NODE_TABLE` (1) · `OPTION_TABLE` (1) · `p_table` (1) · `persoane.TABLE` (1) · `sfp.NODE_TABLE` (1) · `source` (1)

### `{{LISTA_COLOANE}}` — o listă de coloane

27 expresii · 43 apariții

`_COLUMNS` (7) · `','.join(accounts.default_account_sql('P', _ACCOUNT[c]) + ' AS ' + ...` (4) · `", ".join(_COLOANE)` (3) · `select` (3) · `_FACTURA_SELECT` (2) · `", ".join(CLIENT_COLUMNS)` (2) · `", ".join(COLUMNS)` (2) · `_select_list(columns)` (1) · `', '.join(_ROW_KEYS)` (1) · `', '.join(''%s'' % c for c in names)` (1) · `', '.join(COLUMNS)` (1) · `', '.join(names)` (1) · `', '.join(parts)` (1) · `','.join(f''{k}'' for k in keys)` (1) · `" AND ".join(parts)` (1) · `", ".join(_q(c["name"]) for c in cols)` (1) · `", ".join(coloane)` (1) · `", ".join(exprs)` (1) · `", ".join(FURNIZOR_COLUMNS)` (1) · `", ".join(LINIE_COLUMNS)` (1) · `",".join(_q(c) for c in pick)` (1) · `campuri_autor` (1) · `coloana` (1) · `cols` (1) · `columns` (1) · `extra` (1) · `names` (1)

### `{{COLOANA_CHEIE}}` — coloana de identificare

11 expresii · 52 apariții

`key` (26) · `cheie` (6) · `spec['cheie']` (6) · `pk` (4) · `key_col` (3) · `cheie_col` (2) · `id_col` (1) · `key_column` (1) · `SCHEMA[table]["key"]` (1) · `spec['key']` (1) · `t.key` (1)

### `{{COLOANA}}` — numele unei coloane

10 expresii · 40 apariții

`_q(col)` (10) · `coloana` (10) · `column` (8) · `COLUMN` (3) · `_coloana(fel)` (2) · `p_columns[0]` (2) · `q` (2) · `_q(columns[0])` (1) · `_quote(column)` (1) · `k_column` (1)

### `{{LISTA_SET}}` — perechile `coloană = valoare` de după `SET`

8 expresii · 9 apariții

`assignments` (2) · `', '.join(assignments)` (1) · `', '.join(name + ' = %s' for name in names)` (1) · `', '.join(sets)` (1) · `','.join(f''{k}'=%s' for k in changes)` (1) · `", ".join("%s = %%s" % c for c in _COLOANE_SUME)` (1) · `", ".join(sets)` (1) · `updates` (1)

### `{{BAZA}}` — numele bazei de date ales la rulare

8 expresii · 29 apariții

`_q(db)` (12) · `_q(TARGET_DB)` (4) · `_q(dc)` (3) · `_q(TEMPLATE_DB)` (3) · `db` (3) · `_q(schema)` (2) · `dc` (1) · `schema` (1)

### `{{ORDINE}}` — sortarea (`ORDER BY` sau sensul ei)

6 expresii · 7 apariții

`order` (2) · `_order_by(pk)` (1) · `", ".join(_q(c) for c in pk)` (1) · `", ".join(f"'{c}'" for c in entry["pk"])` (1) · `direction` (1) · `tail` (1)

### `{{JOIN}}` — o legătură `JOIN` opțională

5 expresii · 6 apariții

`source` (2) · `account_join` (1) · `join` (1) · `legatura` (1) · `link` (1)

### `{{ALIAS}}` — aliasul unei tabele

4 expresii · 53 apariții

`a` (22) · `alias` (15) · `h` (11) · `head` (5)

### `{{LISTA_VALORI}}` — valori scrise direct în text (nu prin `%s`)

3 expresii · 4 apariții

`listed` (2) · `_TIPURI_REZERVARE_SQL` (1) · `names` (1)

### `{{COLOANA_DATA}}` — coloana de dată a documentului

3 expresii · 14 apariții

`day` (12) · `data` (1) · `spec['date']` (1)

### `{{TITULAR}}` — coloana cu titularul

2 expresii · 2 apariții

`holder` (1) · `spec['holder']` (1)

## Rămân cu numele actual

Fiecare produce ceva ce nu mai produce alta.

`COMMON_DB` (80) · `number` (8) · `acc` (7) · `NoteC.SQL_UNITATI_SURSEI` (6) · `_ACTIVE_BY_ID` (4) · `_q(name)` (4) · `kind` (4) · `sub` (4) · `_ACTIVE` (3) · `_LEVEL` (3) · `_NET_BON_VALUE` (3) · `NoteC.SQL_PLATI_PE_EVIDENTA` (3) · `side` (3) · `STATEMENT_SECONDS` (3) · `unit` (3) · `_KMATCH` (2) · `_TOTAL` (2) · `LOCK_WAIT_SECONDS` (2) · `sign` (2) · `SOURCE_SELECT` (2) · `src` (2) · `units_source(cursor)` (2) · `VALUE_MAX` (2) · `_ACTIVE_BY_CF` (1) · `_FRESH` (1) · `_GRANT_PROCEDURE` (1) · `' UNION '.join(batches)` (1) · `' UNION ALL '.join(statements)` (1) · `', '.join(rights)` (1) · `', Bucati' if chunked else ''` (1) · `'NULL' if storno else 'i.ValoareCUTVA'` (1) · `'READ COMMITTED' if write else 'REPEATABLE READ'` (1) · `", REFRESH_EXPIRA_LA=UTC_TIMESTAMP()" if needs_authorization else ""` (1) · `"".join(" %s;\n" % s for s in statements)` (1) · `('SELECT DISTINCT t.{k} AS id, pr.DenumireP AS name, c.Denumire AS ...` (1) · `1 if doar_omise else 0` (1) · `1 if family == 'br' else 0` (1) · `attendance` (1) · `body` (1) · `charset` (1) · `collation` (1) · `coloana_cod_client` (1) · `CONVERTED_TAG` (1) · `delta` (1) · `email` (1) · `event` (1) · `fraction` (1) · `grantee` (1) · `int(LINK_TTL_HOURS)` (1) · `on` (1) · `people` (1) · `rows` (1) · `section` (1) · `sql` (1) · `statement` (1) · `timing` (1)

## Observații din cod

- `people` și `attendance` din `routes/adechit/repository.py` arată ca liste, dar sunt subinterogări.
- `listed` din `routes/vercon/depreciation_source.py` scrie numerele direct în text, nu prin `%s`.
- `extra`, `source` și `names` produc lucruri diferite în fișiere diferite și sunt repartizate pe fișier.
- Același cod de normalizare a codului fiscal există de două ori (`utils/partner_accounts.py` și `routes/admin_cli/facturi_plati_cui.py`), iar șirul de `%s` e rescris în mai multe fișiere. Unificarea lor în Python este o lucrare separată de etichete.
