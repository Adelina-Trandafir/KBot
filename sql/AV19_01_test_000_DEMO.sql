-- =====================================================================================
-- AV19-01: TRIAL of the account move on 000_DEMO, run by hand in Navicat (the whole file, top to bottom).
-- It does NOT replace AV19_01_02_mutare_conturi.sql, which stays as it is for all the databases.
--
--   Part 1  the new table and column on 000_DEMO (these STAY; they change nothing for the server running now);
--   Part 2  the values that are not IBANs (the move stops on them);
--   Part 3  the statements of AV19_01_02, unchanged, inside a transaction;
--   Part 4  what they did;
--   Part 5  ROLLBACK: every row written by part 3 is undone.
--
-- IF A STATEMENT FAILS, the transaction stays open: run   ROLLBACK;   before anything else.
-- The error <Duplicate entry '...'> is the move stopping on purpose: the text between the quotes names the row.
-- =====================================================================================

USE `000_DEMO`;

-- ---------------------------------------------------------------------------- Part 1: structure (stays)
CREATE TABLE IF NOT EXISTS `000_DEMO`.`Parteneri_Conturi` (
  `IdCont` int(11) NOT NULL AUTO_INCREMENT,
  `CodFiscal` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'AV19-01: owner = normalized CUI / CNP; NULL when the owner is one partner row',
  `IdPartener` int(11) NULL DEFAULT NULL COMMENT 'AV19-01: owner = this partner row; NULL when the owner is a fiscal code',
  `IBAN` varchar(34) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'AV19-01: upper case, no spaces',
  `Banca` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `Implicit` tinyint(1) NOT NULL DEFAULT 0 COMMENT 'AV19-01: the account proposed where one account is asked for',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdCont`) USING BTREE,
  UNIQUE INDEX `UQ_Parteneri_Conturi_CodFiscal_IBAN`(`CodFiscal` ASC, `IBAN` ASC) USING BTREE,
  UNIQUE INDEX `UQ_Parteneri_Conturi_IdPartener_IBAN`(`IdPartener` ASC, `IBAN` ASC) USING BTREE,
  INDEX `IX_Parteneri_Conturi_IBAN`(`IBAN` ASC) USING BTREE,
  CONSTRAINT `Parteneri_Conturi_ibfk_1` FOREIGN KEY (`IdPartener`) REFERENCES `000_DEMO`.`Parteneri` (`IdPartener`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

ALTER TABLE `000_DEMO`.`Parteneri_Angajamente_Indicatori`
  ADD COLUMN IF NOT EXISTS `IdCont` int(11) NULL DEFAULT NULL COMMENT 'AV19-01: Parteneri_Conturi.IdCont, NULL = no account' AFTER `CodInd`,
  ADD INDEX IF NOT EXISTS `IX_Parteneri_Angajamente_Indicatori_IdCont`(`IdCont` ASC) USING BTREE;

-- An account that an indicator uses cannot be deleted (RESTRICT).
ALTER TABLE `000_DEMO`.`Parteneri_Angajamente_Indicatori`
  ADD CONSTRAINT `Parteneri_Angajamente_Indicatori_ibfk_2` FOREIGN KEY IF NOT EXISTS (`IdCont`)
  REFERENCES `000_DEMO`.`Parteneri_Conturi` (`IdCont`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- ---------------------------------------------------------------------------- Part 2: values that are not IBANs
SELECT 'partener' AS sursa, IdPartener AS id, DenumirePartener AS nume, ContIBAN AS cont_nevalid
  FROM Parteneri
 WHERE UPPER(REGEXP_REPLACE(COALESCE(ContIBAN, ''), '[[:space:]]', '')) <> ''
   AND UPPER(REGEXP_REPLACE(COALESCE(ContIBAN, ''), '[[:space:]]', '')) NOT REGEXP '^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$'
UNION ALL
SELECT 'indicator', I.IdLegInd, L.CodFiscal, I.ContBancar
  FROM Parteneri_Angajamente_Indicatori I JOIN Parteneri_Angajamente L ON L.IdLegAng = I.IdLegAng
 WHERE UPPER(REGEXP_REPLACE(COALESCE(I.ContBancar, ''), '[[:space:]]', '')) <> ''
   AND UPPER(REGEXP_REPLACE(COALESCE(I.ContBancar, ''), '[[:space:]]', '')) NOT REGEXP '^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$';

-- ---------------------------------------------------------------------------- Part 3: the move
START TRANSACTION;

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

-- ---------------------------------------------------------------------------- Part 4: what it did
-- 4a. The counts.
SELECT 'parteneri cu cont in coloana veche' AS ce, COUNT(*) AS cate FROM Parteneri WHERE UPPER(REGEXP_REPLACE(COALESCE(ContIBAN, ''), '[[:space:]]', '')) <> ''
UNION ALL
SELECT 'indicatori cu cont in coloana veche', COUNT(*) FROM Parteneri_Angajamente_Indicatori WHERE UPPER(REGEXP_REPLACE(COALESCE(ContBancar, ''), '[[:space:]]', '')) <> ''
UNION ALL
SELECT 'conturi in tabelul nou', COUNT(*) FROM Parteneri_Conturi
UNION ALL
SELECT 'din care pe cod fiscal', COUNT(*) FROM Parteneri_Conturi WHERE CodFiscal IS NOT NULL
UNION ALL
SELECT 'din care pe un partener (intern sau fara cod)', COUNT(*) FROM Parteneri_Conturi WHERE IdPartener IS NOT NULL
UNION ALL
SELECT 'din care implicite', COUNT(*) FROM Parteneri_Conturi WHERE Implicit <> 0
UNION ALL
SELECT 'indicatori legati de un cont', COUNT(*) FROM Parteneri_Angajamente_Indicatori WHERE IdCont IS NOT NULL;

-- 4b. Every account, with the partners that see it.
SELECT c.CodFiscal AS titular_cod_fiscal, c.IdPartener AS titular_partener,
       (SELECT GROUP_CONCAT(DISTINCT P.DenumirePartener SEPARATOR ' / ') FROM Parteneri P
         WHERE P.IdPartener = c.IdPartener
            OR (TRIM(COALESCE(P.Tip, '')) <> '2' AND c.CodFiscal = (CASE WHEN UPPER(REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[^A-Za-z0-9]', '')) REGEXP '^RO[0-9]' THEN SUBSTRING(UPPER(REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[^A-Za-z0-9]', '')), 3) ELSE UPPER(REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[^A-Za-z0-9]', '')) END))) AS parteneri,
       c.IBAN, c.Banca, c.Implicit
  FROM Parteneri_Conturi c
 ORDER BY parteneri, c.IBAN;

-- 4c. The owners with several accounts and none <implicit> (the operator chooses on documents).
SELECT CodFiscal AS titular_cod_fiscal, IdPartener AS titular_partener, COUNT(*) AS conturi,
       GROUP_CONCAT(IBAN ORDER BY IBAN SEPARATOR ', ') AS lista
  FROM Parteneri_Conturi
 GROUP BY CodFiscal, IdPartener
HAVING COUNT(*) > 1 AND MAX(Implicit) = 0;

-- 4d. The indicators: the old text and the account they are now linked to.
SELECT L.CodFiscal, L.CodAng, I.CodInd, I.ContBancar AS cont_vechi, c.IBAN AS cont_legat
  FROM Parteneri_Angajamente_Indicatori I
  JOIN Parteneri_Angajamente L ON L.IdLegAng = I.IdLegAng
  LEFT JOIN Parteneri_Conturi c ON c.IdCont = I.IdCont
 WHERE UPPER(REGEXP_REPLACE(COALESCE(I.ContBancar, ''), '[[:space:]]', '')) <> ''
 ORDER BY L.CodFiscal, L.CodAng, I.CodInd;

-- ---------------------------------------------------------------------------- Part 5: undo the move
ROLLBACK;

-- 0 when the move was never saved on this database.
SELECT COUNT(*) AS conturi_ramase_dupa_rollback FROM Parteneri_Conturi;

-- ---------------------------------------------------------------------------- Optional: take part 1 back too.
-- Run these three lines by hand only if the change is given up (not needed before the run on all the databases).
-- ALTER TABLE `000_DEMO`.`Parteneri_Angajamente_Indicatori` DROP FOREIGN KEY `Parteneri_Angajamente_Indicatori_ibfk_2`;
-- ALTER TABLE `000_DEMO`.`Parteneri_Angajamente_Indicatori` DROP INDEX `IX_Parteneri_Angajamente_Indicatori_IdCont`, DROP COLUMN `IdCont`;
-- DROP TABLE `000_DEMO`.`Parteneri_Conturi`;
