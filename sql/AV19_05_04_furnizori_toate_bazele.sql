-- =====================================================================================
-- ONE-TIME QUERY  AV19_05_04_furnizori_toate_bazele        (slice AV19-05)
--
-- NOT run by hand: KBotAdmin, page <Interogari unice>, name `AV19_05_04_furnizori_toate_bazele`, <Vezi (nu executa)> and
-- then <Executa>. THE TARGET is the database chosen in the tree on the left: one database or <TOATE BAZELE>. The server
-- runs it on AVACONT_SURSA first, then on the target, each in its own database (table names are NOT qualified).
-- On AVACONT_SURSA it does nothing (a template has no suppliers of its own).
--
-- WHY. It does for a database already migrated, in one query, what the «Pregatire furnizori» step of AVC.Migrator does for
-- one database at a time: it gives every supplier partner its supplier (AVACONT_COMUN.Furnizori), so nothing has to be
-- done by hand on each database. It does NOT ask ANAF and does NOT read Access.
--
-- ORDER, on the same database: sql/AV19_04_01_conturi_furnizor.sql, THIS ONE, sql/AV19_05_01_legaturi_furnizor.sql,
-- sql/AV19_05_03_mutare_conturi_vechi.sql (AV19_05_02 on AVACONT_SURSA, once, any time before the publish).
--
-- WHAT IT DOES, on each database:
--   * takes the partners of Tip 1 without a supplier whose fiscal code passes the check (Access VER_CF, as AvcTaxCode does:
--     «RO» and spaces dropped, 2 to 10 digits, the control digit of the 10-digit form right) and is not the unit's own code
--     (AVACONT_COMUN.Unitati_Date.CodFiscal, else Unitati.CF); Tip 2, Tip 3, Tip 0 and CNPs are never touched;
--   * writes in Furnizori the codes it does not have yet, with the NAME AND ADDRESS OF THE PARTNER (the partner with the
--     smallest IdPartener when several have the code); DataSincronizare and RaspunsAnaf stay empty: the supplier is
--     «nesincronizat» until «Sincronizeaza ANAF» (the quick choice «TOTI partenerii NESINCRONIZATI») reads it from ANAF;
--   * sets Parteneri.IdFurnizor on every such partner;
--   * moves the accounts a partner owns to its supplier: an IBAN the supplier already has stays once and the indicators of
--     the double row move to the one that stays; the supplier keeps at most one «implicit» account.
-- A partner with an empty name is left without a supplier (nothing is invented).
--
-- SAFE TO RUN AGAIN: only partners without a supplier are taken; Furnizori rows are inserted only when missing.
-- Nothing is deleted except the double account rows described above.
-- =====================================================================================

DROP TEMPORARY TABLE IF EXISTS av19_cf;

CREATE TEMPORARY TABLE av19_cf (
  IdPartener int NOT NULL PRIMARY KEY,
  Cf varchar(20) NOT NULL,
  Cf10 char(10) NOT NULL,
  Denumire varchar(255) NOT NULL,
  Adresa varchar(255) NULL,
  Ctl int NOT NULL DEFAULT 0,
  Bun tinyint NOT NULL DEFAULT 0,
  KEY IX_av19_cf (Cf)
) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- The candidates: Tip 1, no supplier yet, a code of 2 to 10 digits after «RO» and the spaces are dropped, a name.
INSERT INTO av19_cf (IdPartener, Cf, Cf10, Denumire, Adresa)
SELECT x.IdPartener, TRIM(LEADING '0' FROM x.Cifre), LPAD(x.Cifre, 10, '0'), x.Denumire, x.Adresa
  FROM (SELECT P.IdPartener,
               REPLACE(REGEXP_REPLACE(UPPER(COALESCE(P.CodFiscal, '')), '[[:space:]]', ''), 'RO', '') AS Cifre,
               LEFT(TRIM(COALESCE(P.DenumirePartener, '')), 255) AS Denumire,
               NULLIF(LEFT(TRIM(COALESCE(P.Adresa, '')), 255), '') AS Adresa
          FROM Parteneri P
         WHERE DATABASE() <> 'AVACONT_SURSA'
           AND TRIM(COALESCE(P.Tip, '')) = '1'
           AND P.IdFurnizor IS NULL) x
 WHERE x.Cifre REGEXP '^[0-9]{2,10}$'
   AND TRIM(LEADING '0' FROM x.Cifre) REGEXP '^[0-9]{2,}$'
   AND x.Denumire <> '';

-- The control digit: the first 9 digits times 7, 5, 3, 2, 1, 7, 5, 3, 2, summed, times 10, modulo 11 (10 becomes 0).
UPDATE av19_cf
   SET Ctl = ((SUBSTRING(Cf10, 1, 1) * 7 + SUBSTRING(Cf10, 2, 1) * 5 + SUBSTRING(Cf10, 3, 1) * 3
             + SUBSTRING(Cf10, 4, 1) * 2 + SUBSTRING(Cf10, 5, 1) * 1 + SUBSTRING(Cf10, 6, 1) * 7
             + SUBSTRING(Cf10, 7, 1) * 5 + SUBSTRING(Cf10, 8, 1) * 3 + SUBSTRING(Cf10, 9, 1) * 2) * 10) MOD 11;

UPDATE av19_cf SET Bun = IF(IF(Ctl = 10, 0, Ctl) = SUBSTRING(Cf10, 10, 1), 1, 0);

DELETE FROM av19_cf WHERE Bun = 0;

-- The unit's own code is not a supplier.
DELETE t FROM av19_cf t
  JOIN (SELECT TRIM(LEADING '0' FROM REGEXP_REPLACE(REPLACE(UPPER(COALESCE(NULLIF(TRIM(d.CodFiscal), ''), u.CF, '')), 'RO', ''), '[^0-9]', '')) AS Cf
          FROM AVACONT_COMUN.Unitati u
          LEFT JOIN AVACONT_COMUN.Unitati_Date d ON d.DC = u.DC
         WHERE u.DC = DATABASE()) o ON o.Cf = t.Cf;

-- A temporary table cannot be read twice in one query: the first partner of each code goes in a second one.
DROP TEMPORARY TABLE IF EXISTS av19_prim;

CREATE TEMPORARY TABLE av19_prim (Cf varchar(20) NOT NULL PRIMARY KEY, IdPartener int NOT NULL) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

INSERT INTO av19_prim (Cf, IdPartener) SELECT Cf, MIN(IdPartener) FROM av19_cf GROUP BY Cf;

-- The suppliers that are missing; the name is the one of the partner with the smallest IdPartener.
INSERT INTO AVACONT_COMUN.Furnizori (CodFiscal, Denumire, Adresa)
SELECT t.Cf, t.Denumire, t.Adresa
  FROM av19_cf t
  JOIN av19_prim m ON m.IdPartener = t.IdPartener
 WHERE NOT EXISTS (SELECT 1 FROM AVACONT_COMUN.Furnizori F WHERE F.CodFiscal = t.Cf);

UPDATE Parteneri P
  JOIN av19_cf t ON t.IdPartener = P.IdPartener
  JOIN AVACONT_COMUN.Furnizori F ON F.CodFiscal = t.Cf
   SET P.IdFurnizor = F.IdFurnizor
 WHERE P.IdFurnizor IS NULL;

DROP TEMPORARY TABLE av19_prim;

DROP TEMPORARY TABLE av19_cf;

-- The accounts of a partner that has a supplier go to the supplier. First the ones the supplier does not have (one per IBAN);
-- a moved account gives up «implicit» when the supplier already has one.
UPDATE Parteneri_Conturi c
  JOIN (SELECT MIN(c2.IdCont) AS IdCont
          FROM Parteneri_Conturi c2
          JOIN Parteneri p2 ON p2.IdPartener = c2.IdPartener
         WHERE p2.IdFurnizor IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM Parteneri_Conturi k WHERE k.IdFurnizor = p2.IdFurnizor AND k.IBAN = c2.IBAN)
         GROUP BY p2.IdFurnizor, c2.IBAN) m ON m.IdCont = c.IdCont
  JOIN Parteneri p ON p.IdPartener = c.IdPartener
  LEFT JOIN (SELECT DISTINCT IdFurnizor FROM Parteneri_Conturi WHERE IdFurnizor IS NOT NULL AND Implicit = 1) d
         ON d.IdFurnizor = p.IdFurnizor
   SET c.Implicit = IF(d.IdFurnizor IS NULL, c.Implicit, 0), c.IdFurnizor = p.IdFurnizor, c.IdPartener = NULL;

-- Then the doubles: the indicators go to the row that stays, the double row is deleted.
UPDATE Parteneri_Angajamente_Indicatori I
  JOIN Parteneri_Conturi c ON c.IdCont = I.IdCont
  JOIN Parteneri p ON p.IdPartener = c.IdPartener
  JOIN Parteneri_Conturi k ON k.IdFurnizor = p.IdFurnizor AND k.IBAN = c.IBAN
   SET I.IdCont = k.IdCont
 WHERE p.IdFurnizor IS NOT NULL;

DELETE c FROM Parteneri_Conturi c
  JOIN Parteneri p ON p.IdPartener = c.IdPartener
  JOIN Parteneri_Conturi k ON k.IdFurnizor = p.IdFurnizor AND k.IBAN = c.IBAN
 WHERE p.IdFurnizor IS NOT NULL;

-- At most one «implicit» account per supplier (the smallest IdCont keeps it), and a supplier with exactly one account gets it.
UPDATE Parteneri_Conturi c
  JOIN (SELECT IdFurnizor, MIN(IdCont) AS Pastrat FROM Parteneri_Conturi
         WHERE IdFurnizor IS NOT NULL AND Implicit = 1 GROUP BY IdFurnizor HAVING COUNT(*) > 1) x ON x.IdFurnizor = c.IdFurnizor
   SET c.Implicit = 0
 WHERE c.Implicit = 1 AND c.IdCont <> x.Pastrat;

UPDATE Parteneri_Conturi c
  JOIN (SELECT MIN(IdCont) AS IdCont FROM Parteneri_Conturi
         WHERE IdFurnizor IS NOT NULL GROUP BY IdFurnizor HAVING COUNT(*) = 1 AND MAX(Implicit) = 0) u ON u.IdCont = c.IdCont
   SET c.Implicit = 1;
