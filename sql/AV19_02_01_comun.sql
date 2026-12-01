-- =====================================================================================
-- AV19-02, file 1 of 2: the table of suppliers, common to all the units.
-- Plan: docs/PLANS/PLAN_FURNIZORI.md.
--
-- Run it BY HAND as root (Navicat), on AVACONT_COMUN, BEFORE AV19_02_02_sursa.sql. Safe to run twice.
-- Nothing is dropped and no data is touched. The server running now does not use the table.
--
-- Furnizori: one row per supplier (a fiscal code confirmed by ANAF), once for all the institutions.
--   CodFiscal          as ANAF returns it: digits only, no leading RO and no leading zeros. UNIQUE, so that two users
--                      saving the same supplier at once get one row.
--   DataSincronizare   when the data were read from ANAF.
--   RaspunsAnaf        what ANAF answered about this code (its entry of «found», JSON, as received), saved together with
--                      DataSincronizare. NULL until a synchronisation brings it. While it is younger than one month the
--                      data are read from here instead of asking ANAF again.
--
-- The GRANT lets the provisioning account build the foreign key Parteneri -> Furnizori on a new unit database
-- (without it, creating a new unit is refused).
-- =====================================================================================

CREATE TABLE IF NOT EXISTS `AVACONT_COMUN`.`Furnizori` (
  `IdFurnizor` int(11) NOT NULL AUTO_INCREMENT,
  `CodFiscal` varchar(20) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'AV19-02: as ANAF returns it, digits only',
  `Denumire` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `Adresa` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `DataSincronizare` datetime NULL DEFAULT NULL COMMENT 'AV19-02: last ANAF synchronisation, NULL = never',
  `RaspunsAnaf` mediumtext CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'AV19-02: the ANAF answer for this code, JSON' CHECK (`RaspunsAnaf` IS NULL OR JSON_VALID(`RaspunsAnaf`)),
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdFurnizor`) USING BTREE,
  UNIQUE INDEX `UQ_Furnizori_CodFiscal`(`CodFiscal` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- For a table made by an earlier version of this file (nothing happens when the column is already there).
ALTER TABLE `AVACONT_COMUN`.`Furnizori`
  ADD COLUMN IF NOT EXISTS `RaspunsAnaf` mediumtext CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'AV19-02: the ANAF answer for this code, JSON' CHECK (`RaspunsAnaf` IS NULL OR JSON_VALID(`RaspunsAnaf`)) AFTER `DataSincronizare`;

GRANT SELECT, REFERENCES ON `AVACONT_COMUN`.`Furnizori` TO 'kbot_provizionare'@'localhost';

-- Check: the columns, and the new right.
SHOW CREATE TABLE `AVACONT_COMUN`.`Furnizori`;
SHOW GRANTS FOR 'kbot_provizionare'@'localhost';

-- To take it back (only while no unit database points at it yet, that is before AV19_02_02 or after its undo):
-- REVOKE SELECT, REFERENCES ON `AVACONT_COMUN`.`Furnizori` FROM 'kbot_provizionare'@'localhost';
-- DROP TABLE `AVACONT_COMUN`.`Furnizori`;
