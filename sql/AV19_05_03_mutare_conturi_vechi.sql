-- =====================================================================================
-- ONE-TIME QUERY  AV19_05_03_mutare_conturi_vechi        (slice AV19-05)
--
-- NOT run by hand: KBotAdmin, page <Interogari unice>, name `AV19_05_03_mutare_conturi_vechi`, <Vezi (nu executa)> and
-- then <Executa>. THE TARGET is the database chosen in the tree on the left: one database or <TOATE BAZELE>. The server
-- runs it on AVACONT_SURSA first, then on the target, each in its own database (table names are NOT qualified).
-- It replaces sql/AV19_01_02_mutare_conturi.sql (not run any more).
--
-- BEFORE it: sql/AV19_04_01_conturi_furnizor.sql and sql/AV19_05_01_legaturi_furnizor.sql on the same database. Run it
-- right before the publish of the AV19-05 server: what the operators type in the old columns after it is not moved.
--
-- WHAT IT DOES, on each database, without changing the old columns:
--   * every Parteneri.ContIBAN becomes an account (Parteneri_Conturi) of the supplier of the partner (Parteneri.IdFurnizor),
--     or of the partner row itself when it has no supplier; the same IBAN at the same owner is written once;
--   * every Parteneri_Angajamente_Indicatori.ContBancar is looked up at the supplier of its link by the exact IBAN, added
--     when missing, and the indicator receives its IdCont;
--   * a missing bank name comes from characters 5-8 of the IBAN (AVACONT_COMUN.BIC);
--   * an owner with exactly one account gets it as <implicit>; with several, none is chosen.
-- sql/AV19_06_*.sql removes the old columns later.
--
-- WHEN IT STOPS: a value that is not an IBAN stops the database with the error <Duplicate entry '...'>: the text between
-- the quotes NAMES the row. Nothing is written on that database. Correct the value and run again.
-- SAFE TO RUN AGAIN: accounts are inserted only when missing, an indicator that has an account keeps it.
-- =====================================================================================

DROP TEMPORARY TABLE IF EXISTS av19_conturi;

CREATE TEMPORARY TABLE av19_conturi (
  Nr int NOT NULL AUTO_INCREMENT PRIMARY KEY,
  Sursa varchar(20) NOT NULL,
  IdRand int NOT NULL,
  IdFurnizor int NULL,
  IdPartener int NULL,
  Iban varchar(255) NOT NULL,
  Banca varchar(255) NULL
) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

INSERT INTO av19_conturi (Sursa, IdRand, IdFurnizor, IdPartener, Iban, Banca)
SELECT 'partener', P.IdPartener, P.IdFurnizor, IF(P.IdFurnizor IS NULL, P.IdPartener, NULL),
       UPPER(REGEXP_REPLACE(P.ContIBAN, '[[:space:]]', '')), NULLIF(TRIM(P.Banca), '')
  FROM Parteneri P
 WHERE UPPER(REGEXP_REPLACE(COALESCE(P.ContIBAN, ''), '[[:space:]]', '')) <> '';

INSERT INTO av19_conturi (Sursa, IdRand, IdFurnizor, IdPartener, Iban, Banca)
SELECT 'indicator', I.IdLegInd, L.IdFurnizor, NULL, UPPER(REGEXP_REPLACE(I.ContBancar, '[[:space:]]', '')), NULL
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

INSERT INTO Parteneri_Conturi (IdFurnizor, IdPartener, IBAN, Banca, Implicit)
SELECT a.IdFurnizor, NULL, a.Iban, MIN(a.Banca), 0
  FROM av19_conturi a
 WHERE a.IdFurnizor IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM Parteneri_Conturi c WHERE c.IdFurnizor = a.IdFurnizor AND c.IBAN = a.Iban)
 GROUP BY a.IdFurnizor, a.Iban;

INSERT INTO Parteneri_Conturi (IdFurnizor, IdPartener, IBAN, Banca, Implicit)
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
  JOIN Parteneri_Conturi c ON c.IdFurnizor = L.IdFurnizor
                          AND c.IBAN = UPPER(REGEXP_REPLACE(I.ContBancar, '[[:space:]]', ''))
   SET I.IdCont = c.IdCont
 WHERE I.IdCont IS NULL;

UPDATE Parteneri_Conturi c
  JOIN (SELECT MIN(IdCont) AS IdCont FROM Parteneri_Conturi
         GROUP BY IdFurnizor, IdPartener HAVING COUNT(*) = 1 AND MAX(Implicit) = 0) u ON u.IdCont = c.IdCont
   SET c.Implicit = 1;

-- Check before the end: everything the old columns hold is in the new table.
INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Cont nemutat de la ', a.Sursa, ' ', a.IdRand, ': ', a.Iban), 180)
  FROM av19_conturi a
  LEFT JOIN Parteneri_Conturi c ON c.IBAN = a.Iban AND (c.IdFurnizor = a.IdFurnizor OR c.IdPartener = a.IdPartener)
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
