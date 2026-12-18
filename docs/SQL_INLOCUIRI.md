# Înlocuirile pentru `{{...}}` din catalogul SQL

Generat de `tools/SqlReplacements` din codul Python; nu se scrie de mână. Valorile exacte, pe fiecare interogare,
sunt în `KBotAdmin/Json/sql_inlocuiri.json` și apar în fereastra de probă din KBOTADMIN.

607 interogări au `{{...}}`: 552 completate trec verificarea MariaDB (`EXPLAIN`) pe baza locală, 5 nu trec, 50 nu se pot verifica.
947 marcatori: la 732 valoarea este calculată din cod, la 215 programul o alege la rulare și este dat un exemplu, la 0 nu s-a putut afla.

| Marcator | Ce este | Înlocuiri folosite (de câte ori) | Interogări |
|---|---|---|---:|
| `{{TABELA}}` | Numele tabelei sau al vederii pe care lucrează interogarea. | `Parteneri_Conturi` (17); `VC_Intrari` (13); `TZ_Debit` (10); ``Parteneri`` (10); … încă 54 | 192 |
| `{{LISTA_PARAMETRI}}` | Șirul de marcatori %s pentru o listă de valori (IN (...) sau VALUES (...)). | `%s` (112); `%s, %s, %s, %s, %s, %s, %s, %s, %s, %s` (2); `%s, %s, %s, %s` (1); `%s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s,...` (1); … încă 5 | 121 |
| `{{FILTRU}}` | O condiție din WHERE (sau o bucată «AND ...») pe care programul o construiește după caz. | `(nimic)` (37); `CodAngajament=%s` (6); `o.IdOper = %s` (3); `IDDF IN (%s)` (3); … încă 50 | 116 |
| `{{COMMON_DB}}` | Baza comună a serverului. | `AVACONT_COMUN` (65) | 65 |
| `{{LISTA_COLOANE}}` | O listă de coloane. Aici: coloanele partenerului, cu IBAN-ul și banca propuse. | `C.IdCont, C.IdFurnizor, C.IdOm, C.IdPartener, C...` (4); `CodAngajament, CodIndicatorAng, Descriere, CodI...` (3); `(nimic)` (3); `*` (3); … încă 21 | 42 |
| `{{COLOANA_CHEIE}}` | Coloana după care se identifică rândul. | `IDREV` (8); `IdIntrare` (6); `IDP` (4); `IDEXF` (4); … încă 11 | 40 |
| `{{FOR_UPDATE}}` | Blocarea rândurilor până la salvare. La o probă de citire rămâne goală. | `(nimic)` (30) | 30 |
| `{{COLOANA}}` | Numele unei coloane. | ``IdClsf`` (5); `IdSalarii` (4); `IdFurnizor` (3); `ClsfF` (2); … încă 14 | 29 |
| `{{BAZA}}` | Numele bazei de date aleasă la rulare. Aici: baza de referință. | ``000_DEMO`` (16); `000_DEMO` (4); ``AVACONT_SURSA`` (3); ``AVACONT_COMUN`` (3); … încă 1 | 27 |
| `{{COD_FISCAL}}` | Codul fiscal curățat (fără «RO», spații și puncte), ca să se compare corect. | `(CASE WHEN UPPER(REGEXP_REPLACE(COALESCE(n.CodP...` (5); `(CASE WHEN UPPER(REGEXP_REPLACE(COALESCE(CodFis...` (4); `(CASE WHEN UPPER(REGEXP_REPLACE(COALESCE(P.CodF...` (3); `(CASE WHEN UPPER(REGEXP_REPLACE(COALESCE(p.CodF...` (2); … încă 4 | 20 |
| `{{BAZA_JURNAL}}` | Baza în care se ține jurnalul modificărilor. | `AVACONT_JURNAL` (14) | 14 |
| `{{FARA_PROIECTE}}` | Condiția care lasă deoparte unitățile marcate ca proiect. | `NOT EXISTS (SELECT 1 FROM TZ_Subunitati PU WHER...` (10); `NOT EXISTS (SELECT 1 FROM TZ_Subunitati PU WHER...` (3) | 13 |
| `{{COLOANA_DATA}}` | Coloana cu data documentului. | `DATABP` (4); `DataBC` (3); `DATE(n.Data)` (3); `r.DataAdugare` (1); … încă 1 | 12 |
| `{{LIMITA}}` | Numărul maxim de rânduri. | `201` (3); `300` (2); `200` (2); `2000` (1); … încă 3 | 11 |
| `{{JOIN_PRODUS}}` | Legătura cu denumirea produsului. Aici: denumirea produsului. | `LEFT JOIN VC_ProduseP pp ON pp.SubunitId=i.Subu...` (3); `LEFT JOIN VC_ProduseP pp ON pp.SubunitId=x.Subu...` (3); `LEFT JOIN VC_ProduseP pp ON pp.SubunitId=s.Subu...` (1); `LEFT JOIN VC_ProduseP pp ON pp.SubunitId=o.Subu...` (1); … încă 2 | 10 |
| `{{LISTA_SET}}` | Perechile «coloană = valoare» de după SET. Aici: coloanele modificate. | ``Nume`=%s` (1); `IdElev = %s, IdDrept = %s, IdClasa = %s, IdEdit...` (1); `IdPontaj = %s, Fel = %s, Perioada = %s, Ruta = ...` (1); `Denumire = VALUES(Denumire), CodFiscal = VALUES...` (1); … încă 5 | 9 |
| `{{FURNIZORI}}` | Lista furnizorilor, câte un rând pentru fiecare cod fiscal. | `(SELECT CodFiscal,DenumirePartener,Adresa,ContI...` (7); `(SELECT CodFiscal,DenumirePartener,Adresa,ContI...` (1) | 8 |
| `{{TABELA_2}}` | Numele tabelei sau al vederii pe care lucrează interogarea. | `VC_NIR` (3); `AVACONT_COMUN.Furnizori` (2); `VC_TransferUnitati` (2); `AVACONT_COMUN.VC_SFP_OPTIUNI` (1) | 8 |
| `{{FILTRU_COPIL}}` | Filtrul pe copil din ADECHIT. | `(ps.SubunitId, ps.IDP) IN (SELECT SubunitId, ID...` (2); `(i.SubunitId, i.IDP) IN (SELECT SubunitId, IDP ...` (1); `(z.SubunitId, z.IDP) IN (SELECT SubunitId, IDP ...` (1); `(b.SubunitId, b.IDP) IN (SELECT SubunitId, IDP ...` (1); … încă 2 | 7 |
| `{{ORDINE}}` | Ordinea rândurilor. | `ASC` (1); ``IDR`` (1); `(nimic)` (1); ``IdPartener`` (1); … încă 3 | 7 |
| `{{number}}` | Coloana cu numărul documentului. | `NumarBC` (3); `NRBP` (2); `NumarLA` (1); `n.NrFact` (1) | 7 |
| `{{FILTRU_2}}` | O condiție din WHERE (sau o bucată «AND ...») pe care programul o construiește după caz. | `(nimic)` (2); `YEAR(d.DataBC) IN (%s)` (1); `YEAR(d.Data) IN (%s)` (1); `YEAR(h.DataBC) IN (%s)` (1); … încă 1 | 6 |
| `{{JOIN}}` | O legătură (JOIN) care se pune numai în unele cazuri. | `(nimic)` (3); `FROM `000_DEMO`.`Parteneri` t0 WHERE 1=1` (2); `LEFT JOIN KBOT_MOBIL_DDF_AUTORI a ON a.IDREV = ...` (1) | 6 |
| `{{NoteC.SQL_UNITATI_SURSEI}}` | Subinterogarea cu unitățile sursei de finanțare alese. | `SELECT IdUnitate FROM (SELECT IdUnitateAccess A...` (6) | 6 |
| `{{RECEPTII_ACTIVE}}` | Condiția care lasă deoparte recepțiile șterse. | `NOT EXISTS (SELECT 1 FROM FX_Receptii_R RX WHER...` (3); `NOT EXISTS (SELECT 1 FROM FX_Receptii_R RX WHER...` (2); `NOT EXISTS (SELECT 1 FROM FX_Receptii_R RX WHER...` (1) | 6 |
| `{{ALIAS}}` | Prescurtarea (aliasul) unei tabele din aceeași interogare. | `i` (4); `H4` (1) | 5 |
| `{{VALORI_JURNAL}}` | Valorile pe care declanșatorul le scrie în jurnal. Aici: cele douăsprezece valori ale unui rând de jurnal. | `'a', 'b', NOW(), '000_DEMO', 'Parteneri', 'S', ...` (5) | 5 |
| `{{BAZA_SURSA}}` | Baza din care se copiază. | ``000_DEMO`` (2); `AVACONT_SURSA` (2) | 4 |
| `{{FROM_RECEPTII}}` | Blocul FROM al arborelui de recepții. | `FROM VC_NIR n LEFT JOIN (SELECT CodFiscal,Denum...` (4) | 4 |
| `{{LINIE_TRIMISA}}` | Linia de factură trimisă la VERCON. | `NOT EXISTS (SELECT 1 FROM EF_PrimiteVerconLinii...` (2); `NOT EXISTS (SELECT 1 FROM EF_PrimiteVerconLinii...` (2) | 4 |
| `{{LISTA_VALORI}}` | Valori scrise direct în text. Aici: numerele pozițiilor cerute. | `1, 2` (2); `'Rez_Initiala', 'Rez_Definitiva', 'Rez_Influent...` (1); `'FX_Indicatori', 'FX_Extrase_H', 'FX_Plati', 'F...` (1) | 4 |
| `{{_ACTIVE_BY_ID}}` | Bucata de SQL construita de program din «_ACTIVE_BY_ID». | `(EXISTS (SELECT 1 FROM FX_DDF_REV_SA A WHERE A....` (4) | 4 |
| `{{_q(name)}}` | Numele este pus între apostroafe inverse. Aici: numele declanșatorului. | ``trg_jrn_exemplu`` (3); ``Parteneri`` (1) | 4 |
| `{{kind}}` | Felul documentului. | `handover` (2); `nir` (1); `bp` (1) | 4 |
| `{{sub}}` | O subinterogare construită de program. Aici: numărul subunității curente, scris direct în text. | `1` (4) | 4 |
| `{{ALIAS_2}}` | Prescurtarea (aliasul) unei tabele din aceeași interogare. | `n` (3) | 3 |
| `{{NoteC.SQL_PLATI_PE_EVIDENTA}}` | Numărul plăților făcute pe o evidențiere. | `((SELECT COUNT(*) FROM TZ_PlatiFacturi pfe WHER...` (3) | 3 |
| `{{STATEMENT_SECONDS}}` | Timpul maxim de rulare al unei instrucțiuni, în secunde. | `60` (2); `300` (1) | 3 |
| `{{_ACTIVE}}` | Bucata de SQL construita de program din «_ACTIVE». | `((EXISTS (SELECT 1 FROM FX_DDF_REV_SA A WHERE A...` (3) | 3 |
| `{{_LEVEL}}` | Bucata de SQL construita de program din «_LEVEL». | `CASE WHEN NULLIF(L1,'') IS NOT NULL THEN 1 WHEN...` (3) | 3 |
| `{{_NET_BON_VALUE}}` | Bucata de SQL construita de program din «_NET_BON_VALUE». | `h.ValoareBC - COALESCE((SELECT SUM(r.ValoareBC)...` (3) | 3 |
| `{{COD_FISCAL_2}}` | Codul fiscal curățat (fără «RO», spații și puncte), ca să se compare corect. | `(CASE WHEN UPPER(REGEXP_REPLACE(COALESCE(P.CodF...` (1); `(CASE WHEN UPPER(REGEXP_REPLACE(COALESCE(f.CuiN...` (1) | 2 |
| `{{LOCK_WAIT_SECONDS}}` | Cât se așteaptă o blocare, în secunde. | `15` (2) | 2 |
| `{{OFFSET}}` | Câte rânduri se sar de la început. Aici: al câtelea rând se cere. | `0` (2) | 2 |
| `{{SOURCE_SELECT}}` | Bucata de SQL construita de program din «SOURCE_SELECT». | `e.`IDFXE`,e.`IDFXH`,e.`IDOP`,e.`CodAI`,e.`DataB...` (2) | 2 |
| `{{TITULAR}}` | Coloana cu titularul (primitorul). | `IDC_BP` (2) | 2 |
| `{{_TOTAL}}` | Bucata de SQL construita de program din «_TOTAL». | `(SELECT COALESCE(SUM(l.Valoare), 0) FROM EF_Fac...` (2) | 2 |
| `{{acc}}` | Contul (MariaDB) pe care se lucrează. Aici: coloana cu numărul din Access. | `T.`IdClsf`` (2) | 2 |
| `{{sign}}` | Semnul (+1 sau -1) cu care intră cantitatea. | `1` (2) | 2 |
| `{{src}}` | Bucata de SQL construita de program din «src». Aici: tabela verificată, cu legăturile ei. | ``FX_Indicatori` T` (2) | 2 |
| `{{units_source(cursor)}}` | De unde se citesc unitățile (tabela potrivită bazei). | `(SELECT IdUnitateAccess AS IdUnitate, Denumire ...` (2) | 2 |
| `{{unit}}` | Unitatea. Aici: unitatea rândului. | `T.IdUnitate` (2) | 2 |
| `{alias}` | Câmp completat de program. Aici: numele dat de operator angajamentului. | `a.Alias` (1) | 1 |
| `{are_note_cab}` | Câmp completat de program. Aici: are note de corecție CAB. | `EXISTS (SELECT 1 FROM FX_NoteCAB_Corectii k WHE...` (1) | 1 |
| `{are_primite}` | Câmp completat de program. Aici: are facturi primite. | `(EXISTS (SELECT 1 FROM FX_DDF_Parteneri dp JOIN...` (1) | 1 |
| `{data_actualizare}` | Câmp completat de program. Aici: data ultimei actualizări. | `a.DataActualizare` (1) | 1 |
| `{filtru}` | Câmp completat de program. Aici: filtrul pe un singur angajament; gol = toate. | `(nimic)` (1) | 1 |
| `{h}` | Câmp completat de program. Aici: coloana cu primitorul (după fel). | `IDC_BP` (1) | 1 |
| `{id_tip}` | Câmp completat de program. Aici: numărul grupei angajamentului. | `a.IdTip` (1) | 1 |
| `{k}` | Câmp completat de program. Aici: cheia documentului (după fel). | `IDBP` (1) | 1 |
| `{oj}` | Câmp completat de program. Aici: legătura cu cine a predat (doar la transfer). | `(nimic)` (1) | 1 |
| `{old}` | Câmp completat de program. Aici: cine a predat (doar la transfer). | `NULL` (1) | 1 |
| `{tb}` | Câmp completat de program. Aici: tabela documentului. | `VC_OI_Predare` (1) | 1 |
| `{tip_den}` | Câmp completat de program. Aici: denumirea grupei. | `(SELECT t.Denumire FROM AVACONT_COMUN.FX_TipAng...` (1) | 1 |
| `{{"".join(" %s;\n" % s for s in statements)}}` | Bucata de SQL construita de program din «"".join(" %s;\n" % s for s in statements)». Aici: instrucțiunile declanșatorului. | `(nimic)` (1) | 1 |
| `{{", REFRESH_EXPIRA_LA=UTC_TIMESTAMP()" if need...` | Bucata de SQL construita de program din «", REFRESH_EXPIRA_LA=UTC_TIMESTAMP()" if needs_authorizat...». | `(nimic)` (1) | 1 |
| `{{' UNION '.join(batches)}}` | Bucata de SQL construita de program din «' UNION '.join(batches)». Aici: pozițiile documentelor din anii aleși. | `SELECT IDBO FROM VC_OI_Produse` (1) | 1 |
| `{{' UNION ALL '.join(statements)}}` | Bucata de SQL construita de program din «' UNION ALL '.join(statements)». Aici: câte o instrucțiune pentru fiecare fel de mișcare. | `SELECT Data AS d FROM VC_NIR WHERE SubunitId=%s` (1) | 1 |
| `{{', '.join(rights)}}` | Bucata de SQL construita de program din «', '.join(rights)». Aici: drepturile rolului. | `SELECT, INSERT, UPDATE, DELETE` (1) | 1 |
| `{{', Bucati' if chunked else ''}}` | Bucata de SQL construita de program din «', Bucati' if chunked else ''». | `(nimic)` (1) | 1 |
| `{{'NULL' if storno else 'i.ValoareCUTVA'}}` | Bucata de SQL construita de program din «'NULL' if storno else 'i.ValoareCUTVA'». | `NULL` (1) | 1 |
| `{{'READ COMMITTED' if write else 'REPEATABLE RE...` | Bucata de SQL construita de program din «'READ COMMITTED' if write else 'REPEATABLE READ'». | `READ COMMITTED` (1) | 1 |
| `{{('SELECT DISTINCT t.{k} AS id, pr.DenumireP A...` | Adaugă denumirea produsului. | `SELECT DISTINCT t.IDBP AS id, pr.DenumireP AS n...` (1) | 1 |
| `{{1 if doar_omise else 0}}` | Bucata de SQL construita de program din «1 if doar_omise else 0». | `1` (1) | 1 |
| `{{1 if family == 'br' else 0}}` | Bucata de SQL construita de program din «1 if family == 'br' else 0». | `1` (1) | 1 |
| `{{BAZA_2}}` | Numele bazei de date aleasă la rulare. | ``AVACONT_SURSA`` (1) | 1 |
| `{{COLOANA_CHEIE_2}}` | Coloana după care se identifică rândul. | `IDRZ` (1) | 1 |
| `{{CONT_PARTENER_2}}` | Contul propus al partenerului (IBAN sau bancă). | `(SELECT C.Banca FROM Parteneri_Conturi C WHERE ...` (1) | 1 |
| `{{CONT_PARTENER}}` | Contul propus al partenerului (IBAN sau bancă). | `(SELECT C.IBAN FROM Parteneri_Conturi C WHERE (...` (1) | 1 |
| `{{CONVERTED_TAG}}` | Bucata de SQL construita de program din «CONVERTED_TAG». | `0080-01` (1) | 1 |
| `{{LISTA_COLOANE_2}}` | O listă de coloane. Aici: aceleași coloane, cu datele înlocuite unde trebuie. | ``IdPartener`, `IdUnitate`, `CodPartener`, `Denu...` (1) | 1 |
| `{{VALUE_MAX}}` | Bucata de SQL construita de program din «VALUE_MAX». | `2000` (1) | 1 |
| `{{_ACTIVE_BY_CF}}` | Bucata de SQL construita de program din «_ACTIVE_BY_CF». | `(COALESCE(P.CodFiscal, '') <> '' AND ((CASE WHE...` (1) | 1 |
| `{{_FRESH}}` | Bucata de SQL construita de program din «_FRESH». | `(RaspunsAnaf IS NOT NULL AND DataSincronizare I...` (1) | 1 |
| `{{_GRANT_PROCEDURE}}` | Bucata de SQL construita de program din «_GRANT_PROCEDURE». | ``AVACONT_COMUN`.`proc_Provizionare_Grant`` (1) | 1 |
| `{{_KMATCH}}` | Bucata de SQL construita de program din «_KMATCH». | `CONCAT(COALESCE(E.platitor_cui, ''), '-', COALE...` (1) | 1 |
| `{{attendance}}` | Bucata de SQL construita de program din «attendance». Aici: prezențele acelorași copii. | `SELECT IDZ FROM AD_Prezenta WHERE SubunitId=1 A...` (1) | 1 |
| `{{body}}` | Bucata de SQL construita de program din «body». Aici: corpul declanșatorului. | `BEGIN END` (1) | 1 |
| `{{charset}}` | Bucata de SQL construita de program din «charset». Aici: setul de caractere al bazei model. | `utf8mb3` (1) | 1 |
| `{{collation}}` | Bucata de SQL construita de program din «collation». Aici: ordinea de comparare a bazei model. | `utf8mb3_general_ci` (1) | 1 |
| `{{coloana_cod_client}}` | Bucata de SQL construita de program din «coloana_cod_client». | `(nimic)` (1) | 1 |
| `{{delta}}` | Bucata de SQL construita de program din «delta». | `-1` (1) | 1 |
| `{{email}}` | Bucata de SQL construita de program din «email». Aici: contul nou. | `'operator@exemplu.ro'@'%'` (1) | 1 |
| `{{event}}` | Bucata de SQL construita de program din «event». | `INSERT` (1) | 1 |
| `{{fraction}}` | Bucata de SQL construita de program din «fraction». | `n.NumarSub` (1) | 1 |
| `{{grantee}}` | Bucata de SQL construita de program din «grantee». Aici: contul serverului. | `'kbot'@'localhost'` (1) | 1 |
| `{{int(LINK_TTL_HOURS)}}` | Bucata de SQL construita de program din «int(LINK_TTL_HOURS)». | `24` (1) | 1 |
| `{{on}}` | Bucata de SQL construita de program din «on». | `b.IdClsf=%s` (1) | 1 |
| `{{people}}` | Bucata de SQL construita de program din «people». Aici: copiii din luna și grupa alese. | `SELECT IDP FROM AD_Prezenta WHERE SubunitId=1 A...` (1) | 1 |
| `{{rows}}` | Bucata de SQL construita de program din «rows». | `SELECT (CASE WHEN UPPER(REGEXP_REPLACE(COALESCE...` (1) | 1 |
| `{{section}}` | Bucata de SQL construita de program din «section». | `KB` (1) | 1 |
| `{{side}}` | Partea contabilă (Debit sau Credit). | `SURSA` (1) | 1 |
| `{{sql}}` | Bucata de SQL construita de program din «sql». Aici: condiția cerută plus contextul gestiunii. | `SubunitId=%s AND GestiuneId=%s` (1) | 1 |
| `{{statement}}` | Bucata de SQL construita de program din «statement». Aici: interogarea raportului. | `SELECT 1 AS category, 2 AS product` (1) | 1 |
| `{{timing}}` | Bucata de SQL construita de program din «timing». | `AFTER` (1) | 1 |
