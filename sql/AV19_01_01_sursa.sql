-- AV19-01: the bank accounts of the partners (Parteneri_Conturi) and the link of an indicator to one of them.
-- Plan: docs/PLANS/PLAN_PARTENERI_CONTURI.md.
-- STRUCTURE ONLY, ONLY on AVACONT_SURSA (KBotAdmin, <Interogare pe SURSA>), then the schema sync of the structure to the
-- unit databases. Safe to run twice (IF NOT EXISTS). Nothing is dropped here and no data is touched.
--
-- ORDER OF THE WHOLE CHANGE:
--   1. this file on AVACONT_SURSA, then the schema sync (no destructive changes);
--   2. sql/AV19_01_02_mutare_conturi.sql as a one-time query on all databases;
--   3. publish the new server files;
--   4. sql/AV19_01_03_scoate_coloane.sql as a one-time query on all databases, right after the publish.
--
-- Parteneri_Conturi: one row per account of an owner. The owner is EXACTLY ONE of:
--   CodFiscal   the normalized CUI / CNP (letters and digits, upper case, no leading RO), shared by all the units;
--   IdPartener  one partner row, for the internal partners (Tip 2 or the unit's own code) and those without a code.
-- The server keeps that rule (a CHECK on a column with a cascading foreign key is not used here).

CREATE TABLE IF NOT EXISTS `AVACONT_SURSA`.`Parteneri_Conturi` (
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
  CONSTRAINT `Parteneri_Conturi_ibfk_1` FOREIGN KEY (`IdPartener`) REFERENCES `AVACONT_SURSA`.`Parteneri` (`IdPartener`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

ALTER TABLE `AVACONT_SURSA`.`Parteneri_Angajamente_Indicatori`
  ADD COLUMN IF NOT EXISTS `IdCont` int(11) NULL DEFAULT NULL COMMENT 'AV19-01: Parteneri_Conturi.IdCont, NULL = no account' AFTER `CodInd`,
  ADD INDEX IF NOT EXISTS `IX_Parteneri_Angajamente_Indicatori_IdCont`(`IdCont` ASC) USING BTREE;

-- An account that an indicator uses cannot be deleted (RESTRICT).
ALTER TABLE `AVACONT_SURSA`.`Parteneri_Angajamente_Indicatori`
  ADD CONSTRAINT `Parteneri_Angajamente_Indicatori_ibfk_2` FOREIGN KEY IF NOT EXISTS (`IdCont`)
  REFERENCES `AVACONT_SURSA`.`Parteneri_Conturi` (`IdCont`) ON DELETE RESTRICT ON UPDATE CASCADE;
