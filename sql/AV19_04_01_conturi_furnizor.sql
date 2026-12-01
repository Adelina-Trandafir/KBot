-- =====================================================================================
-- ONE-TIME QUERY  AV19_04_01_conturi_furnizor        (slice AV19-04)
--
-- NOT run by hand: KBotAdmin, page <Interogari unice>, name `AV19_04_01_conturi_furnizor`, <Vezi (nu executa)> and
-- then <Executa>. THE TARGET is the database chosen in the tree on the left: one database (for example 000_DEMO) or
-- <TOATE BAZELE>. The server runs it on AVACONT_SURSA first, then on the target, each in its own database (table names
-- are NOT qualified). A database that already ran it is skipped.
--
-- BEFORE it: sql/AV19_02_01_comun.sql (the table AVACONT_COMUN.Furnizori), and on the target the column
-- Parteneri.IdFurnizor (sql/AV19_02_02_sursa.sql and the schema sync).
-- It replaces the structure of sql/AV19_01_01_sursa.sql. AV19_01_02 and AV19_01_03 are not run any more.
--
-- WHAT IT DOES, on each database: the owner of an account (Parteneri_Conturi) is no longer a fiscal code but a
-- supplier (IdFurnizor), or one partner row (IdPartener) for the codes without a supplier. The column CodFiscal goes.
-- On a database without the table, or without Parteneri_Angajamente_Indicatori.IdCont, they are made first.
--
-- WHEN IT STOPS: the error <Duplicate entry '...'> names an account whose owner is a fiscal code. Nothing is dropped on
-- that database. Delete those rows (or tell what must happen to them), then run it again.
--
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply them at once.
-- The server published now does not use the table.
-- =====================================================================================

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
