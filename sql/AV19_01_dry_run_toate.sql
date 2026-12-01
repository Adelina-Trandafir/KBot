-- =====================================================================================
-- AV19-01: DRY RUN of the account move on EVERY database. Run by hand in Navicat, the whole file, top to bottom.
--
-- IT CHANGES NOTHING: it only reads the databases. It writes into two temporary tables of this session (removed at the
-- end), which is why a database is chosen below. It needs neither the new table nor the schema sync, so it can run now.
--
-- RESULT 1, one line per database:
--   rezultat             <trece> = nothing in its data would stop AV19_01_02; otherwise the reason;
--   structura_noua       whether Parteneri_Conturi and IdCont are already there (the move needs them: after the sync
--                        every line must show <da>);
--   parteneri_cu_cont / indicatori_cu_cont   what the old columns hold;
--   conturi_de_mutat     the accounts the move would write;
--   conturi_fara_implicit  accounts of owners with several accounts (the operator chooses on documents);
--   randuri_care_opresc  how many rows would stop the move.
-- RESULT 2: those rows, by name. Empty = no database would stop on its data.
--
-- NOT CHECKED here: the schema sync itself and the publish of the server. The real statements were tried on 000_DEMO with
-- AV19_01_test_000_DEMO.sql; here only their stop conditions are repeated, on the data of each database.
-- =====================================================================================

USE `000_DEMO`;

SET SESSION group_concat_max_len = 16000000;

DROP TEMPORARY TABLE IF EXISTS av19_dry_baze;

CREATE TEMPORARY TABLE av19_dry_baze (
  Baza varchar(64) NOT NULL PRIMARY KEY,
  ArePartener tinyint NOT NULL,
  AreCoduri tinyint NOT NULL,
  AreStructura tinyint NOT NULL,
  CodUnitate varchar(255) NOT NULL
) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- The databases KBotAdmin runs on (three digits at the start), and the template.
INSERT INTO av19_dry_baze (Baza, ArePartener, AreCoduri, AreStructura, CodUnitate)
SELECT s.SCHEMA_NAME,
       (SELECT COUNT(*) FROM information_schema.COLUMNS c
         WHERE c.TABLE_SCHEMA = s.SCHEMA_NAME AND (c.TABLE_NAME = 'Parteneri' AND c.COLUMN_NAME IN ('IdPartener', 'CodFiscal', 'Tip', 'ContIBAN', 'Banca'))) = 5,
       (SELECT COUNT(*) FROM information_schema.COLUMNS c
         WHERE c.TABLE_SCHEMA = s.SCHEMA_NAME AND ((c.TABLE_NAME = 'Parteneri_Angajamente' AND c.COLUMN_NAME IN ('IdLegAng', 'CodFiscal', 'CodAng'))
              OR (c.TABLE_NAME = 'Parteneri_Angajamente_Indicatori' AND c.COLUMN_NAME IN ('IdLegAng', 'CodInd', 'ContBancar')))) = 6,
       (SELECT COUNT(*) FROM information_schema.COLUMNS c
         WHERE c.TABLE_SCHEMA = s.SCHEMA_NAME AND ((c.TABLE_NAME = 'Parteneri_Conturi' AND c.COLUMN_NAME = 'IdCont')
              OR (c.TABLE_NAME = 'Parteneri_Angajamente_Indicatori' AND c.COLUMN_NAME = 'IdCont'))) = 2,
       COALESCE((SELECT UPPER(REGEXP_REPLACE(COALESCE(NULLIF(TRIM(d.CodFiscal), ''), u.CF, ''), '[^A-Za-z0-9]', ''))
                   FROM AVACONT_COMUN.Unitati u LEFT JOIN AVACONT_COMUN.Unitati_Date d ON d.DC = u.DC
                  WHERE u.DC = s.SCHEMA_NAME LIMIT 1), '')
  FROM information_schema.SCHEMATA s
 WHERE s.SCHEMA_NAME REGEXP '^[0-9]{3}' OR s.SCHEMA_NAME = 'AVACONT_SURSA';

UPDATE av19_dry_baze SET CodUnitate = SUBSTRING(CodUnitate, 3) WHERE CodUnitate REGEXP '^RO[0-9]';

DROP TEMPORARY TABLE IF EXISTS av19_dry;

CREATE TEMPORARY TABLE av19_dry (
  Baza varchar(64) NOT NULL,
  Sursa varchar(20) NOT NULL,
  IdRand int NOT NULL,
  Nume varchar(600) NULL,
  CfTitular varchar(255) NULL,
  IdPartener int NULL,
  Iban varchar(255) NOT NULL,
  Motiv varchar(120) NULL,
  KEY (Baza)
) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- ---------------------------------------------------------------------------- the accounts of the partners
SET @av19_partener := 'SELECT ''{db}'', ''partener'', s.IdPartener, s.nume,
       IF(s.tip = ''2'' OR s.cf = '''' OR s.cf = ''{unit}'', NULL, s.cf),
       IF(s.tip = ''2'' OR s.cf = '''' OR s.cf = ''{unit}'', s.IdPartener, NULL),
       s.iban
  FROM (SELECT n.IdPartener, n.nume, n.tip, n.iban,
               IF(n.c REGEXP ''^RO[0-9]'', SUBSTRING(n.c, 3), n.c) AS cf
          FROM (SELECT P.IdPartener, CONVERT(P.DenumirePartener USING utf8mb4) AS nume, TRIM(COALESCE(P.Tip, '''')) AS tip,
                       UPPER(REGEXP_REPLACE(COALESCE(P.CodFiscal, ''''), ''[^A-Za-z0-9]'', '''')) AS c,
                       UPPER(REGEXP_REPLACE(COALESCE(P.ContIBAN, ''''), ''[[:space:]]'', '''')) AS iban
                  FROM `{db}`.Parteneri P) n
         WHERE n.iban <> '''') s';

SET @av19_sql := (
  SELECT GROUP_CONCAT(REPLACE(REPLACE(@av19_partener, '{db}', b.Baza), '{unit}', b.CodUnitate)
                      ORDER BY b.Baza SEPARATOR ' UNION ALL ')
    FROM av19_dry_baze b
   WHERE b.ArePartener = 1);

SET @av19_sql := CONCAT('INSERT INTO av19_dry (Baza, Sursa, IdRand, Nume, CfTitular, IdPartener, Iban) ',
                        COALESCE(@av19_sql, 'SELECT '''', '''', 0, '''', NULL, NULL, '''' FROM DUAL WHERE 1 = 0'));

PREPARE av19_stmt FROM @av19_sql;
EXECUTE av19_stmt;
DEALLOCATE PREPARE av19_stmt;

-- ---------------------------------------------------------------------------- the accounts of the indicators
SET @av19_indicator := 'SELECT ''{db}'', ''indicator'', I.IdLegInd, CONVERT(CONCAT_WS('' / '', L.CodAng, I.CodInd) USING utf8mb4),
       CONVERT(L.CodFiscal USING utf8mb4), NULL, UPPER(REGEXP_REPLACE(COALESCE(I.ContBancar, ''''), ''[[:space:]]'', ''''))
  FROM `{db}`.Parteneri_Angajamente_Indicatori I
  JOIN `{db}`.Parteneri_Angajamente L ON L.IdLegAng = I.IdLegAng
 WHERE UPPER(REGEXP_REPLACE(COALESCE(I.ContBancar, ''''), ''[[:space:]]'', '''')) <> ''''';

SET @av19_sql := (
  SELECT GROUP_CONCAT(REPLACE(REPLACE(@av19_indicator, '{db}', b.Baza), '{unit}', b.CodUnitate)
                      ORDER BY b.Baza SEPARATOR ' UNION ALL ')
    FROM av19_dry_baze b
   WHERE b.AreCoduri = 1);

SET @av19_sql := CONCAT('INSERT INTO av19_dry (Baza, Sursa, IdRand, Nume, CfTitular, IdPartener, Iban) ',
                        COALESCE(@av19_sql, 'SELECT '''', '''', 0, '''', NULL, NULL, '''' FROM DUAL WHERE 1 = 0'));

PREPARE av19_stmt FROM @av19_sql;
EXECUTE av19_stmt;
DEALLOCATE PREPARE av19_stmt;

-- ---------------------------------------------------------------------------- what would stop the move
UPDATE av19_dry SET Motiv = 'IBAN nevalid' WHERE Iban NOT REGEXP '^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$';

UPDATE av19_dry d JOIN av19_dry_baze b ON b.Baza = d.Baza
   SET d.Motiv = CONCAT_WS(' + ', d.Motiv, 'cont pe codul unitatii (sau legatura fara cod)')
 WHERE d.Sursa = 'indicator' AND (COALESCE(d.CfTitular, '') = '' OR d.CfTitular = b.CodUnitate);

-- ---------------------------------------------------------------------------- Result 1: one line per database
SELECT b.Baza AS baza,
       CASE WHEN b.ArePartener = 0 THEN 'SE OPRESTE: lipsesc coloanele vechi din Parteneri'
            WHEN COALESCE(r.opresc, 0) > 0 THEN 'SE OPRESTE: vezi rezultatul 2'
            WHEN b.AreCoduri = 0 THEN 'de verificat: lipsesc tabelele de coduri de angajament'
            ELSE 'trece' END AS rezultat,
       IF(b.AreStructura = 1, 'da', 'inca nu') AS structura_noua,
       b.CodUnitate AS cod_unitate,
       COALESCE(r.parteneri, 0) AS parteneri_cu_cont,
       COALESCE(r.indicatori, 0) AS indicatori_cu_cont,
       COALESCE(k.conturi, 0) AS conturi_de_mutat,
       COALESCE(k.fara_implicit, 0) AS conturi_fara_implicit,
       COALESCE(r.opresc, 0) AS randuri_care_opresc
  FROM av19_dry_baze b
  LEFT JOIN (SELECT Baza, SUM(Sursa = 'partener') AS parteneri, SUM(Sursa = 'indicator') AS indicatori,
                    SUM(Motiv IS NOT NULL) AS opresc
               FROM av19_dry GROUP BY Baza) r ON r.Baza = b.Baza
  LEFT JOIN (SELECT o.Baza, SUM(o.n) AS conturi, SUM(IF(o.n > 1, o.n, 0)) AS fara_implicit
               FROM (SELECT Baza, CfTitular, IdPartener, COUNT(DISTINCT Iban) AS n
                       FROM av19_dry GROUP BY Baza, CfTitular, IdPartener) o
              GROUP BY o.Baza) k ON k.Baza = b.Baza
 ORDER BY (b.ArePartener = 1 AND b.AreCoduri = 1 AND COALESCE(r.opresc, 0) = 0), b.Baza;

-- ---------------------------------------------------------------------------- Result 2: the rows that would stop it
SELECT Baza AS baza, Motiv AS motiv, Sursa AS unde, IdRand AS id, Nume AS nume, CfTitular AS cod_fiscal, Iban AS cont
  FROM av19_dry
 WHERE Motiv IS NOT NULL
 ORDER BY Baza, Sursa, IdRand;

DROP TEMPORARY TABLE av19_dry;

DROP TEMPORARY TABLE av19_dry_baze;
