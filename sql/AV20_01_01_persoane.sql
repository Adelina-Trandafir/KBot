-- =====================================================================================
-- ONE-TIME QUERY  AV20_01_01_persoane        (slice AV20-01)
--
-- NOT run by hand: KBotAdmin, page <Interogari unice>, name `AV20_01_01_persoane`, <Vezi (nu executa)> and then
-- <Executa>. THE TARGET is the database chosen in the tree on the left: one database or <TOATE BAZELE>. The server runs it
-- on AVACONT_SURSA first, then on the target, each in its own database (table names are NOT qualified). On AVACONT_SURSA
-- it only makes the structure (a template has no partners of its own).
--
-- PLAN: docs/PLANS/PLAN_AV_BURSE.md, §5.3 (P1-P10, Adelina, 01-02.12.2026).
--
-- BEFORE it, on the same database: the AV19 structure (Parteneri.IdFurnizor, Parteneri_Conturi with IdFurnizor:
-- sql/AV19_05_05_furnizori_complet.sql). The server of slice AV20-01 needs THIS structure: run it before publishing it.
--
-- WHAT IT DOES, on each database:
--   * makes the table Persoane: one natural person per CNP (IdOm = its key, the CNP is unique), name, address;
--   * makes the columns Parteneri.IdOm and Parteneri_Conturi.IdOm (an account may now belong to a person);
--   * takes EVERY partner, of any Tip, whose CodFiscal is a valid CNP (spaces dropped; 13 digits, the first not 0; month
--     up to 12, day up to 31, county up to 52 or 80 / 81; the control digit: the first 12 digits times 2,7,9,1,4,6,3,5,8,2,7,9,
--     summed, modulo 11, 10 becomes 1) -- the rule of vercnp as ported in routes/adechit/domain.py, plus the first digit;
--   * writes in Persoane the CNPs it does not have yet, with the NAME AND ADDRESS OF THE PARTNER (the partner with the smallest
--     IdPartener among the ones with a name); a CNP whose partners all have an empty name gets no person (nothing is invented);
--   * sets Parteneri.IdOm on every partner of that CNP: the doubles brought from Access (the same CNP on several codes) all
--     point at the same person;
--   * moves the accounts a partner row owns to its person: an IBAN the person already has stays once and the indicators of
--     the double row move to the one that stays; the person keeps at most one «implicit» account.
-- Tip stays as it is: IdOm says the partner is a person, Tip says what kind of partner the code is.
-- A partner without a valid CNP keeps IdOm empty (sql/AV20_01_02_verificari.sql lists the ones that look like persons).
--
-- SAFE TO RUN AGAIN: only partners without a person are taken; Persoane rows are inserted only when missing.
-- Nothing is deleted except the double account rows described above.
--
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply them at once
-- (the new table Persoane and the new columns).
-- =====================================================================================

CREATE TABLE IF NOT EXISTS Persoane (
  `IdOm` int(11) NOT NULL AUTO_INCREMENT,
  `CNP` char(13) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'AV20-01: 13 digits, no spaces, valid (vercnp)',
  `Nume` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `Adresa` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdOm`) USING BTREE,
  UNIQUE INDEX `UQ_Persoane_CNP`(`CNP` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

ALTER TABLE Parteneri
  ADD COLUMN IF NOT EXISTS `IdOm` int(11) NULL DEFAULT NULL COMMENT 'AV20-01: Persoane.IdOm, NULL = not a person with a valid CNP',
  ADD INDEX IF NOT EXISTS `IX_Parteneri_IdOm`(`IdOm` ASC) USING BTREE;

-- A person that partners point at cannot be deleted (RESTRICT).
ALTER TABLE Parteneri
  ADD CONSTRAINT `Parteneri__Persoane` FOREIGN KEY IF NOT EXISTS (`IdOm`)
  REFERENCES `Persoane` (`IdOm`) ON DELETE RESTRICT ON UPDATE CASCADE;

ALTER TABLE Parteneri_Conturi
  ADD COLUMN IF NOT EXISTS `IdOm` int(11) NULL DEFAULT NULL COMMENT 'AV20-01: owner = Persoane (a natural person), NULL otherwise',
  ADD UNIQUE INDEX IF NOT EXISTS `UQ_Parteneri_Conturi_IdOm_IBAN`(`IdOm` ASC, `IBAN` ASC) USING BTREE;

ALTER TABLE Parteneri_Conturi
  ADD CONSTRAINT `Parteneri_Conturi__Persoane` FOREIGN KEY IF NOT EXISTS (`IdOm`)
  REFERENCES `Persoane` (`IdOm`) ON DELETE RESTRICT ON UPDATE CASCADE;

DROP TEMPORARY TABLE IF EXISTS av20_cnp;

CREATE TEMPORARY TABLE av20_cnp (
  IdPartener int NOT NULL PRIMARY KEY,
  Cnp char(13) NOT NULL,
  Nume varchar(255) NOT NULL,
  Adresa varchar(255) NULL,
  KEY IX_av20_cnp (Cnp)
) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- The candidates: any Tip, no person yet, 13 digits (the first not 0) once the spaces are dropped.
INSERT INTO av20_cnp (IdPartener, Cnp, Nume, Adresa)
SELECT x.IdPartener, x.Cnp, x.Nume, x.Adresa
  FROM (SELECT P.IdPartener,
               REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[[:space:]]', '') AS Cnp,
               LEFT(TRIM(COALESCE(P.DenumirePartener, '')), 255) AS Nume,
               NULLIF(LEFT(TRIM(COALESCE(P.Adresa, '')), 255), '') AS Adresa
          FROM Parteneri P
         WHERE DATABASE() <> 'AVACONT_SURSA'
           AND P.IdOm IS NULL) x
 WHERE x.Cnp REGEXP '^[1-9][0-9]{12}$';

-- vercnp: month, day, county, then the control digit.
DELETE FROM av20_cnp
 WHERE CAST(SUBSTRING(Cnp, 4, 2) AS UNSIGNED) > 12
    OR CAST(SUBSTRING(Cnp, 6, 2) AS UNSIGNED) > 31
    OR (CAST(SUBSTRING(Cnp, 8, 2) AS UNSIGNED) > 52 AND SUBSTRING(Cnp, 8, 2) NOT IN ('80', '81'))
    OR IF(MOD(SUBSTRING(Cnp, 1, 1) * 2 + SUBSTRING(Cnp, 2, 1) * 7 + SUBSTRING(Cnp, 3, 1) * 9 + SUBSTRING(Cnp, 4, 1) * 1
            + SUBSTRING(Cnp, 5, 1) * 4 + SUBSTRING(Cnp, 6, 1) * 6 + SUBSTRING(Cnp, 7, 1) * 3 + SUBSTRING(Cnp, 8, 1) * 5
            + SUBSTRING(Cnp, 9, 1) * 8 + SUBSTRING(Cnp, 10, 1) * 2 + SUBSTRING(Cnp, 11, 1) * 7 + SUBSTRING(Cnp, 12, 1) * 9, 11) = 10,
          1,
          MOD(SUBSTRING(Cnp, 1, 1) * 2 + SUBSTRING(Cnp, 2, 1) * 7 + SUBSTRING(Cnp, 3, 1) * 9 + SUBSTRING(Cnp, 4, 1) * 1
            + SUBSTRING(Cnp, 5, 1) * 4 + SUBSTRING(Cnp, 6, 1) * 6 + SUBSTRING(Cnp, 7, 1) * 3 + SUBSTRING(Cnp, 8, 1) * 5
            + SUBSTRING(Cnp, 9, 1) * 8 + SUBSTRING(Cnp, 10, 1) * 2 + SUBSTRING(Cnp, 11, 1) * 7 + SUBSTRING(Cnp, 12, 1) * 9, 11))
       <> CAST(SUBSTRING(Cnp, 13, 1) AS UNSIGNED);

-- A temporary table cannot be read twice in one query: the first named partner of each CNP goes in a second one.
DROP TEMPORARY TABLE IF EXISTS av20_prim;

CREATE TEMPORARY TABLE av20_prim (Cnp char(13) NOT NULL PRIMARY KEY, IdPartener int NOT NULL) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

INSERT INTO av20_prim (Cnp, IdPartener) SELECT Cnp, MIN(IdPartener) FROM av20_cnp WHERE Nume <> '' GROUP BY Cnp;

-- The persons that are missing; the name is the one of the named partner with the smallest IdPartener.
INSERT INTO Persoane (CNP, Nume, Adresa)
SELECT t.Cnp, t.Nume, t.Adresa
  FROM av20_cnp t
  JOIN av20_prim m ON m.IdPartener = t.IdPartener
 WHERE NOT EXISTS (SELECT 1 FROM Persoane O WHERE O.CNP = t.Cnp);

-- Every partner of the CNP, the nameless ones too, points at the person.
UPDATE Parteneri P
  JOIN av20_cnp t ON t.IdPartener = P.IdPartener
  JOIN Persoane O ON O.CNP = t.Cnp
   SET P.IdOm = O.IdOm
 WHERE P.IdOm IS NULL;

DROP TEMPORARY TABLE av20_prim;

DROP TEMPORARY TABLE av20_cnp;

-- The accounts of a partner that has a person go to the person. First the ones the person does not have (one per IBAN);
-- a moved account gives up «implicit» when the person already has one.
UPDATE Parteneri_Conturi c
  JOIN (SELECT MIN(c2.IdCont) AS IdCont
          FROM Parteneri_Conturi c2
          JOIN Parteneri p2 ON p2.IdPartener = c2.IdPartener
         WHERE p2.IdOm IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM Parteneri_Conturi k WHERE k.IdOm = p2.IdOm AND k.IBAN = c2.IBAN)
         GROUP BY p2.IdOm, c2.IBAN) m ON m.IdCont = c.IdCont
  JOIN Parteneri p ON p.IdPartener = c.IdPartener
  LEFT JOIN (SELECT DISTINCT IdOm FROM Parteneri_Conturi WHERE IdOm IS NOT NULL AND Implicit = 1) d
         ON d.IdOm = p.IdOm
   SET c.Implicit = IF(d.IdOm IS NULL, c.Implicit, 0), c.IdOm = p.IdOm, c.IdPartener = NULL;

-- Then the doubles: the indicators go to the row that stays, the double row is deleted.
UPDATE Parteneri_Angajamente_Indicatori I
  JOIN Parteneri_Conturi c ON c.IdCont = I.IdCont
  JOIN Parteneri p ON p.IdPartener = c.IdPartener
  JOIN Parteneri_Conturi k ON k.IdOm = p.IdOm AND k.IBAN = c.IBAN
   SET I.IdCont = k.IdCont
 WHERE p.IdOm IS NOT NULL;

DELETE c FROM Parteneri_Conturi c
  JOIN Parteneri p ON p.IdPartener = c.IdPartener
  JOIN Parteneri_Conturi k ON k.IdOm = p.IdOm AND k.IBAN = c.IBAN
 WHERE p.IdOm IS NOT NULL;

-- At most one «implicit» account per person (the smallest IdCont keeps it), and a person with exactly one account gets it.
UPDATE Parteneri_Conturi c
  JOIN (SELECT IdOm, MIN(IdCont) AS Pastrat FROM Parteneri_Conturi
         WHERE IdOm IS NOT NULL AND Implicit = 1 GROUP BY IdOm HAVING COUNT(*) > 1) x ON x.IdOm = c.IdOm
   SET c.Implicit = 0
 WHERE c.Implicit = 1 AND c.IdCont <> x.Pastrat;

UPDATE Parteneri_Conturi c
  JOIN (SELECT MIN(IdCont) AS IdCont FROM Parteneri_Conturi
         WHERE IdOm IS NOT NULL GROUP BY IdOm HAVING COUNT(*) = 1 AND MAX(Implicit) = 0) u ON u.IdCont = c.IdCont
   SET c.Implicit = 1;
