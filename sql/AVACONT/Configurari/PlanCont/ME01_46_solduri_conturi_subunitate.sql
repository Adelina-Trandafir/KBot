-- =====================================================================================
-- Slice ME01-46 -- RUN THIS ON `AVACONT_SURSA` ONLY (KBotAdmin «Interogare pe SURSA» / Navicat, as root).
-- Then «Sincronizare schema», SAFE, on every unit database.
--
-- The opening balance of an account is kept PER SUBUNIT (operator, 02.12.2026): TZ_Solduri_Conturi gets IdSubunitate and the key becomes
-- (year, subunit, account). Reason: two units of one school on the same sector+source (LOCAL and POCU, both 02A) share ONE row of TZ_PlanCont
-- per symbol (SimbolCont is unique), but each has its own balance on it in Access.
--
-- Run AFTER ME01_46_solduri_conturi_parteneri.sql. The table is empty in AVACONT_SURSA (it holds structure only), so a NOT NULL column is fine here.
-- In a unit database that already holds balance rows (migrated before this change) the rows must be wiped and migrated again
-- (the migration starts from empty TZ_ tables); do not sync a unit database that still has them.
--
-- Safe to run twice. utf8mb3_general_ci like every other table.
-- =====================================================================================

ALTER TABLE `AVACONT_SURSA`.`TZ_Solduri_Conturi`
  ADD COLUMN IF NOT EXISTS `IdSubunitate` int(11) NOT NULL COMMENT 'TZ_Subunitati: the subunit this balance belongs to' AFTER `An`,
  DROP INDEX IF EXISTS `UK_TZ_Solduri_Conturi`,
  ADD UNIQUE INDEX `UK_TZ_Solduri_Conturi`(`An` ASC, `IdSubunitate` ASC, `IdCont` ASC) USING BTREE,
  ADD INDEX IF NOT EXISTS `IX_TZ_Solduri_Conturi_Subunitate`(`IdSubunitate` ASC) USING BTREE,
  ADD CONSTRAINT `TZ_Solduri_Conturi__Subunitate` FOREIGN KEY IF NOT EXISTS (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`) ON DELETE RESTRICT ON UPDATE RESTRICT;

-- Check (read only):
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_Solduri_Conturi`;
