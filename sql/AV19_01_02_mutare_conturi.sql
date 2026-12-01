-- =====================================================================================
-- ONE-TIME QUERY  AV19_01_02_mutare_conturi        (slice AV19-01)
--
-- NOT run by hand: KBotAdmin, page <Interogari unice>, name `AV19_01_02_mutare_conturi`, <Vezi (nu executa)> and
-- then <Executa>. THE TARGET is the database chosen in the tree on the left: one database (for example 000_DEMO) or
-- <TOATE BAZELE>. The server always runs it on AVACONT_SURSA first, then on the target, each in its own database
-- (table names are NOT qualified). A database that already ran it is skipped, so the other databases get the SAME
-- file under the SAME name later.
--
-- It changes nothing in the old columns: it only adds accounts and sets the account key on the indicators.
--
-- BEFORE it: sql/AV19_01_01_sursa.sql on AVACONT_SURSA and the schema sync of the target (page <Sincronizare>, with
-- the same database chosen; <Du in unitati> of <Interogare pe SURSA> goes to EVERY database).
--
-- WHAT IT DOES, on each database:
--   * every Parteneri.ContIBAN becomes an account (Parteneri_Conturi) of its owner: the partner's normalized
--     CodFiscal, or the partner row itself when the partner is internal (Tip 2, or the unit's own code) or has no code;
--     the same IBAN at the same owner is written once;
--   * every Parteneri_Angajamente_Indicatori.ContBancar is looked up at the owner (the link's CodFiscal) by the exact
--     IBAN, added when missing, and the indicator receives its IdCont;
--   * a missing bank name comes from characters 5-8 of the IBAN (AVACONT_COMUN.BIC);
--   * an owner with exactly one account gets it as <implicit>; with several, none is chosen.
-- The old columns are NOT changed here (sql/AV19_01_03_scoate_coloane.sql removes them).
--
-- WHEN IT STOPS. A value that is not an IBAN, or an indicator account of a link kept under the unit's own code, stops
-- the database with the error <Duplicate entry '...'>: the text between the quotes NAMES the row. Nothing is written
-- on that database; it stays unmarked. Correct the value and run again.
--
-- SAFE TO RUN AGAIN: accounts are inserted only when missing, an indicator that has an account keeps it.
-- =====================================================================================

SET @av19_unit := (SELECT UPPER(REGEXP_REPLACE(COALESCE(NULLIF(TRIM(d.CodFiscal), ''), u.CF, ''), '[^A-Za-z0-9]', ''))
                     FROM AVACONT_COMUN.Unitati u LEFT JOIN AVACONT_COMUN.Unitati_Date d ON d.DC = u.DC
                    WHERE u.DC = DATABASE() LIMIT 1);

SET @av19_unit := COALESCE(IF(@av19_unit REGEXP '^RO[0-9]', SUBSTRING(@av19_unit, 3), @av19_unit), '');

DROP TEMPORARY TABLE IF EXISTS av19_conturi;

CREATE TEMPORARY TABLE av19_conturi (
  Nr int NOT NULL AUTO_INCREMENT PRIMARY KEY,
  Sursa varchar(20) NOT NULL,
  IdRand int NOT NULL,
  CfTitular varchar(255) NULL,
  IdPartener int NULL,
  Iban varchar(255) NOT NULL,
  Banca varchar(255) NULL
) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

INSERT INTO av19_conturi (Sursa, IdRand, CfTitular, IdPartener, Iban, Banca)
SELECT 'partener', s.IdPartener,
       IF(s.tip = '2' OR s.cf = '' OR s.cf = @av19_unit, NULL, s.cf),
       IF(s.tip = '2' OR s.cf = '' OR s.cf = @av19_unit, s.IdPartener, NULL),
       s.iban, s.banca
  FROM (SELECT n.IdPartener, n.tip, n.iban, n.banca,
               IF(n.c REGEXP '^RO[0-9]', SUBSTRING(n.c, 3), n.c) AS cf
          FROM (SELECT P.IdPartener, TRIM(COALESCE(P.Tip, '')) AS tip,
                       UPPER(REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[^A-Za-z0-9]', '')) AS c,
                       UPPER(REGEXP_REPLACE(COALESCE(P.ContIBAN, ''), '[[:space:]]', '')) AS iban,
                       NULLIF(TRIM(P.Banca), '') AS banca
                  FROM Parteneri P) n
         WHERE n.iban <> '') s;

INSERT INTO av19_conturi (Sursa, IdRand, CfTitular, IdPartener, Iban, Banca)
SELECT 'indicator', I.IdLegInd, L.CodFiscal, NULL, UPPER(REGEXP_REPLACE(I.ContBancar, '[[:space:]]', '')), NULL
  FROM Parteneri_Angajamente_Indicatori I
  JOIN Parteneri_Angajamente L ON L.IdLegAng = I.IdLegAng
 WHERE UPPER(REGEXP_REPLACE(COALESCE(I.ContBancar, ''), '[[:space:]]', '')) <> '';

DROP TEMPORARY TABLE IF EXISTS av19_stop;

CREATE TEMPORARY TABLE av19_stop (Motiv varchar(180) NOT NULL PRIMARY KEY) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- Each bad row is inserted twice, so the first one raises <Duplicate entry> with its description.
INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('IBAN nevalid la ', a.Sursa, ' ', a.IdRand, ': ', a.Iban), 180)
  FROM av19_conturi a CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE a.Iban NOT REGEXP '^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$'
 ORDER BY a.Nr, d.n;

INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Cont pe codul unitatii la indicator ', a.IdRand, ': ', a.Iban), 180)
  FROM av19_conturi a CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE a.Sursa = 'indicator' AND (COALESCE(a.CfTitular, '') = '' OR a.CfTitular = @av19_unit)
 ORDER BY a.Nr, d.n;

INSERT INTO Parteneri_Conturi (CodFiscal, IdPartener, IBAN, Banca, Implicit)
SELECT a.CfTitular, NULL, a.Iban, MIN(a.Banca), 0
  FROM av19_conturi a
 WHERE a.CfTitular IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM Parteneri_Conturi c WHERE c.CodFiscal = a.CfTitular AND c.IBAN = a.Iban)
 GROUP BY a.CfTitular, a.Iban;

INSERT INTO Parteneri_Conturi (CodFiscal, IdPartener, IBAN, Banca, Implicit)
SELECT NULL, a.IdPartener, a.Iban, MIN(a.Banca), 0
  FROM av19_conturi a
 WHERE a.IdPartener IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM Parteneri_Conturi c WHERE c.IdPartener = a.IdPartener AND c.IBAN = a.Iban)
 GROUP BY a.IdPartener, a.Iban;

UPDATE Parteneri_Conturi c
  JOIN AVACONT_COMUN.BIC b ON b.Cod = SUBSTRING(c.IBAN, 5, 4)
   SET c.Banca = b.Banca
 WHERE c.Banca IS NULL OR c.Banca = '';

UPDATE Parteneri_Angajamente_Indicatori I
  JOIN Parteneri_Angajamente L ON L.IdLegAng = I.IdLegAng
  JOIN Parteneri_Conturi c ON c.CodFiscal = L.CodFiscal
                          AND c.IBAN = UPPER(REGEXP_REPLACE(I.ContBancar, '[[:space:]]', ''))
   SET I.IdCont = c.IdCont
 WHERE I.IdCont IS NULL;

UPDATE Parteneri_Conturi c
  JOIN (SELECT MIN(IdCont) AS IdCont FROM Parteneri_Conturi
         GROUP BY CodFiscal, IdPartener HAVING COUNT(*) = 1 AND MAX(Implicit) = 0) u ON u.IdCont = c.IdCont
   SET c.Implicit = 1;

-- Check before the end: everything the old columns hold is in the new table.
INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Cont nemutat de la ', a.Sursa, ' ', a.IdRand, ': ', a.Iban), 180)
  FROM av19_conturi a
  LEFT JOIN Parteneri_Conturi c ON c.IBAN = a.Iban AND (c.CodFiscal = a.CfTitular OR c.IdPartener = a.IdPartener)
 CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE c.IdCont IS NULL
 ORDER BY a.Nr, d.n;

INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Indicator fara legatura la contul lui: ', I.IdLegInd, ' ', I.ContBancar), 180)
  FROM Parteneri_Angajamente_Indicatori I
  LEFT JOIN Parteneri_Conturi c ON c.IdCont = I.IdCont
 CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE UPPER(REGEXP_REPLACE(COALESCE(I.ContBancar, ''), '[[:space:]]', '')) <> ''
   AND (c.IdCont IS NULL OR c.IBAN <> UPPER(REGEXP_REPLACE(I.ContBancar, '[[:space:]]', '')))
 ORDER BY I.IdLegInd, d.n;

DROP TEMPORARY TABLE av19_stop;

DROP TEMPORARY TABLE av19_conturi;

-- The counts, before and after, are in sql/AV19_01_verificari.sql (a one-time query shows only the affected rows).
