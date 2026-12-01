-- =====================================================================================
-- Slice ME08-01 -- RUN THIS ON `AVACONT_SURSA` ONLY (Navicat / mysql, as root).
--
-- TZ_PlanCont.ClsfF holds the classification of the account: a code of AVACONT_COMUN.DefaClsfF
-- (functional, expenses) OR of AVACONT_COMUN.DefaClsfV (revenue), as the Access plan keeps it
-- (e.g. 461010102E331400). A foreign key points at one table only, so it is dropped; the code is
-- checked by the server (routes/avacont/configurari/plan_cont/conturi.py) and by AVC.Migrator.
-- The column and its index IX_TZ_PlanCont_ClsfF stay.
--
-- Safe to run twice (IF EXISTS).
-- =====================================================================================

ALTER TABLE `AVACONT_SURSA`.`TZ_PlanCont` DROP FOREIGN KEY IF EXISTS `TZ_PlanCont__DefaClsfF`;

-- Check (read only): TZ_PlanCont__DefaClsfF must be gone.
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_PlanCont`;
-- Then: AvacontPush, tab «Sincronizare schema», on every unit database, WITH the destructive operations allowed
-- (dropping a foreign key counts as destructive; without that nothing at all is executed).
