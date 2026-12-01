-- =====================================================================================
-- ONE-TIME QUERY  AV19_05_05_furnizori_complet        (slice AV19-05)
--
-- THE ONLY QUERY to run to move a database to the supplier model. NOT run by hand: KBotAdmin, page <Interogari unice>,
-- name `AV19_05_05_furnizori_complet`, <Vezi (nu executa)> and then <Executa>. THE TARGET is the database chosen in the
-- tree on the left: one database or <TOATE BAZELE>. The server runs it on AVACONT_SURSA first, then on the target (table
-- names are NOT qualified). Needs AVACONT_COMUN.Furnizori (AV19_02_01).
--
-- It is, in this order, the parts below (each also exists as its own file, kept as the explanation of that part):
--   0. AV19_02_02_sursa                    the column Parteneri.IdFurnizor, on a database that does not have it yet
--   1. AV19_04_01_conturi_furnizor         the accounts belong to a supplier (or to one partner row)
--   2. AV19_05_02_beneficiari              the table Parteneri_Beneficiari (made here on every database; no schema sync needed)
--   3. AV19_05_04_furnizori_toate_bazele   suppliers for the partners with a valid fiscal code, accounts moved to them
--   4. AV19_05_01_legaturi_furnizor        the angajament links belong to a supplier; a link whose fiscal code is not a
--                                          supplier (a CNP, ...) is SAVED in Parteneri_Angajamente_FaraFurnizor (and its
--                                          indicators in ..._Indicatori_FaraFurnizor) and then removed from the links
--   5. AV19_05_03_mutare_conturi_vechi     the old ContIBAN / ContBancar become accounts
-- SAFE TO RUN AGAIN, and on a database that already ran some of the parts. When it stops (error <Duplicate entry '...'>,
-- the text between the quotes names the row) the parts before it stay done: correct that row and run it again.
-- It does not ask ANAF: the new suppliers carry the partner's name until a <Sincronizeaza ANAF> reads them (not needed for
-- the system to work; the suppliers are common to all the databases).
-- AFTER IT: on the databases that have the journal triggers, KBotAdmin <Triggere> (for part 1).
-- =====================================================================================

-- ==== PART 0. AV19_02_02_sursa (the column Parteneri.IdFurnizor) ====

ALTER TABLE `Parteneri`
  ADD COLUMN IF NOT EXISTS `IdFurnizor` int(11) NULL DEFAULT NULL COMMENT 'AV19-02: AVACONT_COMUN.Furnizori.IdFurnizor, NULL = no supplier',
  ADD INDEX IF NOT EXISTS `IX_Parteneri_IdFurnizor`(`IdFurnizor` ASC) USING BTREE;

ALTER TABLE `Parteneri`
  ADD CONSTRAINT `Parteneri__Furnizori` FOREIGN KEY IF NOT EXISTS (`IdFurnizor`)
  REFERENCES `AVACONT_COMUN`.`Furnizori` (`IdFurnizor`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- ==== PART 1. AV19_04_01_conturi_furnizor ====

CREATE TABLE IF NOT EXISTS Parteneri_Conturi (
  `IdCont` int(11) NOT NULL AUTO_INCREMENT,
  `IdFurnizor` int(11) NULL DEFAULT NULL COMMENT 'AV19-04: owner = AVACONT_COMUN.Furnizori, NULL when the owner is one partner row',
  `IdPartener` int(11) NULL DEFAULT NULL COMMENT 'AV19-01: owner = this partner row (a code without a supplier)',
  `IBAN` varchar(34) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'AV19-01: upper case, no spaces',
  `Banca` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `Implicit` tinyint(1) NOT NULL DEFAULT 0 COMMENT 'AV19-01: the account proposed where one account is asked for',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdCont`) USING BTREE,
  UNIQUE INDEX `UQ_Parteneri_Conturi_IdPartener_IBAN`(`IdPartener` ASC, `IBAN` ASC) USING BTREE,
  INDEX `IX_Parteneri_Conturi_IBAN`(`IBAN` ASC) USING BTREE,
  CONSTRAINT `Parteneri_Conturi_ibfk_1` FOREIGN KEY (`IdPartener`) REFERENCES `Parteneri` (`IdPartener`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

ALTER TABLE Parteneri_Angajamente_Indicatori
  ADD COLUMN IF NOT EXISTS `IdCont` int(11) NULL DEFAULT NULL COMMENT 'AV19-01: Parteneri_Conturi.IdCont, NULL = no account' AFTER `CodInd`,
  ADD INDEX IF NOT EXISTS `IX_Parteneri_Angajamente_Indicatori_IdCont`(`IdCont` ASC) USING BTREE;

ALTER TABLE Parteneri_Angajamente_Indicatori
  ADD CONSTRAINT `Parteneri_Angajamente_Indicatori_ibfk_2` FOREIGN KEY IF NOT EXISTS (`IdCont`)
  REFERENCES `Parteneri_Conturi` (`IdCont`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- So that the check below can be written the same for a database that never had the column.
ALTER TABLE Parteneri_Conturi
  ADD COLUMN IF NOT EXISTS `CodFiscal` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL;

DROP TEMPORARY TABLE IF EXISTS av19_stop;

CREATE TEMPORARY TABLE av19_stop (Motiv varchar(180) NOT NULL PRIMARY KEY) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- Each bad row is inserted twice, so the first one raises <Duplicate entry> with its description.
INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Cont cu titular cod fiscal: IdCont ', c.IdCont, ', ', c.CodFiscal, ', ', c.IBAN), 180)
  FROM Parteneri_Conturi c
 CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE c.CodFiscal IS NOT NULL
 ORDER BY c.IdCont, d.n;

DROP TEMPORARY TABLE av19_stop;

ALTER TABLE Parteneri_Conturi
  DROP INDEX IF EXISTS `UQ_Parteneri_Conturi_CodFiscal_IBAN`,
  DROP COLUMN IF EXISTS `CodFiscal`;

ALTER TABLE Parteneri_Conturi
  ADD COLUMN IF NOT EXISTS `IdFurnizor` int(11) NULL DEFAULT NULL COMMENT 'AV19-04: owner = AVACONT_COMUN.Furnizori, NULL when the owner is one partner row' AFTER `IdCont`,
  ADD UNIQUE INDEX IF NOT EXISTS `UQ_Parteneri_Conturi_IdFurnizor_IBAN`(`IdFurnizor` ASC, `IBAN` ASC) USING BTREE;

-- A supplier that has accounts in a unit cannot be deleted (RESTRICT).
ALTER TABLE Parteneri_Conturi
  ADD CONSTRAINT `Parteneri_Conturi__Furnizori` FOREIGN KEY IF NOT EXISTS (`IdFurnizor`)
  REFERENCES `AVACONT_COMUN`.`Furnizori` (`IdFurnizor`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- ==== PART 2. AV19_05_02_beneficiari (unqualified, on every database) ====

CREATE TABLE IF NOT EXISTS `Parteneri_Beneficiari` (
  `IdLegBen` int(11) NOT NULL AUTO_INCREMENT,
  `IdFurnizorEmitent` int(11) NOT NULL COMMENT 'AV19-05: AVACONT_COMUN.Furnizori, issues the invoices',
  `IdFurnizorBeneficiar` int(11) NOT NULL COMMENT 'AV19-05: AVACONT_COMUN.Furnizori, receives the payment',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdLegBen`) USING BTREE,
  UNIQUE INDEX `UQ_Parteneri_Beneficiari_Pereche`(`IdFurnizorEmitent` ASC, `IdFurnizorBeneficiar` ASC) USING BTREE,
  INDEX `IX_Parteneri_Beneficiari_Beneficiar`(`IdFurnizorBeneficiar` ASC) USING BTREE,
  CONSTRAINT `Parteneri_Beneficiari__Emitent` FOREIGN KEY (`IdFurnizorEmitent`) REFERENCES `AVACONT_COMUN`.`Furnizori` (`IdFurnizor`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `Parteneri_Beneficiari__Beneficiar` FOREIGN KEY (`IdFurnizorBeneficiar`) REFERENCES `AVACONT_COMUN`.`Furnizori` (`IdFurnizor`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- ==== PART 3. AV19_05_04_furnizori_toate_bazele ====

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

-- ==== PART 4. AV19_05_01_legaturi_furnizor (+ the links with no supplier are saved, then removed) ====

ALTER TABLE Parteneri_Angajamente
  ADD COLUMN IF NOT EXISTS `IdFurnizor` int(11) NULL DEFAULT NULL COMMENT 'AV19-05: AVACONT_COMUN.Furnizori, the supplier the link belongs to' AFTER `IdLegAng`;

UPDATE Parteneri_Angajamente L
  JOIN AVACONT_COMUN.Furnizori F
    ON L.CodFiscal REGEXP '^[0-9]+$' AND F.CodFiscal = TRIM(LEADING '0' FROM L.CodFiscal)
   SET L.IdFurnizor = F.IdFurnizor
 WHERE L.IdFurnizor IS NULL;

-- A link whose fiscal code is not a supplier (a CNP, a code that is not a firm's, a firm this unit has no partner for) cannot
-- belong to a supplier: the model has no such link. Before it is removed it is SAVED, with its indicators, in the two tables
-- below (nothing is lost; the reason is the fiscal code written in the row). A database that has no such link writes nothing.
CREATE TABLE IF NOT EXISTS Parteneri_Angajamente_FaraFurnizor (
  `IdLegAng` int(11) NOT NULL,
  `CodFiscal` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `CodAng` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `DataAdugare` datetime NULL DEFAULT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdLegAng`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS Parteneri_Angajamente_Indicatori_FaraFurnizor (
  `IdLegInd` int(11) NOT NULL,
  `IdLegAng` int(11) NOT NULL,
  `CodAI` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `CodInd` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `ContBancar` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdLegInd`) USING BTREE,
  INDEX `IX_PAIFF_IdLegAng`(`IdLegAng` ASC) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

INSERT INTO Parteneri_Angajamente_FaraFurnizor (IdLegAng, CodFiscal, CodAng, DataAdugare)
SELECT L.IdLegAng, L.CodFiscal, L.CodAng, L.DataAdugare
  FROM Parteneri_Angajamente L
 WHERE L.IdFurnizor IS NULL
   AND NOT EXISTS (SELECT 1 FROM Parteneri_Angajamente_FaraFurnizor s WHERE s.IdLegAng = L.IdLegAng);

INSERT INTO Parteneri_Angajamente_Indicatori_FaraFurnizor (IdLegInd, IdLegAng, CodAI, CodInd, ContBancar)
SELECT I.IdLegInd, I.IdLegAng, I.CodAI, I.CodInd, I.ContBancar
  FROM Parteneri_Angajamente_Indicatori I
  JOIN Parteneri_Angajamente L ON L.IdLegAng = I.IdLegAng
 WHERE L.IdFurnizor IS NULL
   AND NOT EXISTS (SELECT 1 FROM Parteneri_Angajamente_Indicatori_FaraFurnizor s WHERE s.IdLegInd = I.IdLegInd);

DELETE I FROM Parteneri_Angajamente_Indicatori I
  JOIN Parteneri_Angajamente L ON L.IdLegAng = I.IdLegAng
 WHERE L.IdFurnizor IS NULL;

DELETE FROM Parteneri_Angajamente WHERE IdFurnizor IS NULL;

DROP TEMPORARY TABLE IF EXISTS av19_stop;

CREATE TEMPORARY TABLE av19_stop (Motiv varchar(180) NOT NULL PRIMARY KEY) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- Each bad row is inserted twice, so the first one raises <Duplicate entry> with its description.
INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Legatura fara furnizor: IdLegAng ', L.IdLegAng, ', cod fiscal ', L.CodFiscal, ', angajament ', L.CodAng), 180)
  FROM Parteneri_Angajamente L
 CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE L.IdFurnizor IS NULL
 ORDER BY L.IdLegAng, d.n;

INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Aceeasi legatura de doua ori: furnizor ', x.IdFurnizor, ', angajament ', x.CodAng), 180)
  FROM (SELECT IdFurnizor, CodAng FROM Parteneri_Angajamente GROUP BY IdFurnizor, CodAng HAVING COUNT(*) > 1) x
 CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 ORDER BY x.IdFurnizor, x.CodAng, d.n;

DROP TEMPORARY TABLE av19_stop;

ALTER TABLE Parteneri_Angajamente
  MODIFY COLUMN `IdFurnizor` int(11) NOT NULL COMMENT 'AV19-05: AVACONT_COMUN.Furnizori, the supplier the link belongs to',
  DROP INDEX IF EXISTS `UQ_Parteneri_Angajamente_CodFiscal_CodAng`,
  ADD UNIQUE INDEX IF NOT EXISTS `UQ_Parteneri_Angajamente_IdFurnizor_CodAng`(`IdFurnizor` ASC, `CodAng` ASC) USING BTREE,
  ADD INDEX IF NOT EXISTS `IX_Parteneri_Angajamente_CodFiscal`(`CodFiscal` ASC) USING BTREE;

-- A supplier that has links in a unit cannot be deleted (RESTRICT).
ALTER TABLE Parteneri_Angajamente
  ADD CONSTRAINT `Parteneri_Angajamente__Furnizori` FOREIGN KEY IF NOT EXISTS (`IdFurnizor`)
  REFERENCES `AVACONT_COMUN`.`Furnizori` (`IdFurnizor`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- ==== PART 5. AV19_05_03_mutare_conturi_vechi ====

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
