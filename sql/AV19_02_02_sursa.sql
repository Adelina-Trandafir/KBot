-- AV19-02, file 2 of 2: the supplier of an accounting code (Parteneri.IdFurnizor -> AVACONT_COMUN.Furnizori).
-- Plan: docs/PLANS/PLAN_FURNIZORI.md.
-- STRUCTURE ONLY, ONLY on AVACONT_SURSA (KBotAdmin, <Interogare pe SURSA>), AFTER AV19_02_01_comun.sql, then the schema
-- sync of the structure to the unit databases (no destructive changes). Safe to run twice (IF NOT EXISTS).
--
-- NULL = the code has no supplier (internal partner, scholarship beneficiary, person, not found at ANAF).
-- A supplier that a unit points at cannot be deleted (RESTRICT). The server running now does not read the column.

ALTER TABLE `AVACONT_SURSA`.`Parteneri`
  ADD COLUMN IF NOT EXISTS `IdFurnizor` int(11) NULL DEFAULT NULL COMMENT 'AV19-02: AVACONT_COMUN.Furnizori.IdFurnizor, NULL = no supplier',
  ADD INDEX IF NOT EXISTS `IX_Parteneri_IdFurnizor`(`IdFurnizor` ASC) USING BTREE;

ALTER TABLE `AVACONT_SURSA`.`Parteneri`
  ADD CONSTRAINT `Parteneri__Furnizori` FOREIGN KEY IF NOT EXISTS (`IdFurnizor`)
  REFERENCES `AVACONT_COMUN`.`Furnizori` (`IdFurnizor`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- To take it back on one database (same three changes with that database's name):
-- ALTER TABLE `AVACONT_SURSA`.`Parteneri` DROP FOREIGN KEY `Parteneri__Furnizori`;
-- ALTER TABLE `AVACONT_SURSA`.`Parteneri` DROP INDEX `IX_Parteneri_IdFurnizor`, DROP COLUMN `IdFurnizor`;
