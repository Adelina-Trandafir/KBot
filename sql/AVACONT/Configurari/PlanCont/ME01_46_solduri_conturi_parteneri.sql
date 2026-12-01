-- =====================================================================================
-- Slice ME01-46 -- RUN THIS ON `AVACONT_SURSA` ONLY (KBotAdmin «Interogare pe SURSA» / Navicat, as root).
-- Then «Sincronizare schema», SAFE, on every unit database.
--
-- The opening balances have two tables (operator, 29.11.2026), in place of TZ_SoldInitial and its computed column:
--   TZ_Solduri_Conturi     the balance of an account itself: one row per (year, account). Replaces Access PlanCont.SID/SIC.
--   TZ_Solduri_Parteneri   the balance of a partner on an account: one row per (year, account, partner). Replaces Access ParteneriSI.
--
-- TZ_SoldInitial is removed from AVACONT_SURSA only (the template holds structure, so no data can be lost). The unit databases keep
-- theirs, with its rows: a SAFE sync removes nothing, and nothing reads that table any more.
--
-- Safe to run twice. utf8mb3_general_ci like every other table.
-- =====================================================================================

CREATE TABLE IF NOT EXISTS `AVACONT_SURSA`.`TZ_Solduri_Conturi` (
  `IdSold`         int(11) NOT NULL AUTO_INCREMENT,
  `An`             int(11) NOT NULL,
  `IdCont`         int(11) NOT NULL,
  `SoldDebitor`    decimal(18, 2) NOT NULL DEFAULT 0.00,
  `SoldCreditor`   decimal(18, 2) NOT NULL DEFAULT 0.00,
  `RulajDebitor`   decimal(18, 2) NOT NULL DEFAULT 0.00 COMMENT 'Cumulated turnover before the opening (Access RPD)',
  `RulajCreditor`  decimal(18, 2) NOT NULL DEFAULT 0.00 COMMENT 'Cumulated turnover before the opening (Access RPC)',
  `CreatedAt`      datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt`      datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdSold`) USING BTREE,
  UNIQUE INDEX `UK_TZ_Solduri_Conturi`(`An` ASC, `IdCont` ASC) USING BTREE,
  INDEX `IX_TZ_Solduri_Conturi_Cont`(`IdCont` ASC) USING BTREE,
  CONSTRAINT `TZ_Solduri_Conturi__Cont` FOREIGN KEY (`IdCont`) REFERENCES `TZ_PlanCont` (`IdCont`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `CK_TZ_Solduri_Conturi_Pozitiv` CHECK (`SoldDebitor` >= 0 AND `SoldCreditor` >= 0 AND `RulajDebitor` >= 0 AND `RulajCreditor` >= 0)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS `AVACONT_SURSA`.`TZ_Solduri_Parteneri` (
  `IdSold`         int(11) NOT NULL AUTO_INCREMENT,
  `An`             int(11) NOT NULL,
  `IdCont`         int(11) NOT NULL,
  `IdPartener`     int(11) NOT NULL,
  `SoldDebitor`    decimal(18, 2) NOT NULL DEFAULT 0.00,
  `SoldCreditor`   decimal(18, 2) NOT NULL DEFAULT 0.00,
  `RulajDebitor`   decimal(18, 2) NOT NULL DEFAULT 0.00 COMMENT 'Cumulated turnover before the opening (Access RPD)',
  `RulajCreditor`  decimal(18, 2) NOT NULL DEFAULT 0.00 COMMENT 'Cumulated turnover before the opening (Access RPC)',
  `CreatedAt`      datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt`      datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdSold`) USING BTREE,
  UNIQUE INDEX `UK_TZ_Solduri_Parteneri`(`An` ASC, `IdCont` ASC, `IdPartener` ASC) USING BTREE,
  INDEX `IX_TZ_Solduri_Parteneri_Cont`(`IdCont` ASC) USING BTREE,
  INDEX `IX_TZ_Solduri_Parteneri_Partener`(`IdPartener` ASC) USING BTREE,
  CONSTRAINT `TZ_Solduri_Parteneri__Cont` FOREIGN KEY (`IdCont`) REFERENCES `TZ_PlanCont` (`IdCont`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `TZ_Solduri_Parteneri__Partener` FOREIGN KEY (`IdPartener`) REFERENCES `Parteneri` (`IdPartener`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `CK_TZ_Solduri_Parteneri_Pozitiv` CHECK (`SoldDebitor` >= 0 AND `SoldCreditor` >= 0 AND `RulajDebitor` >= 0 AND `RulajCreditor` >= 0)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

DROP TABLE IF EXISTS `AVACONT_SURSA`.`TZ_SoldInitial`;

-- Checks (read only):
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_Solduri_Conturi`;
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_Solduri_Parteneri`;
