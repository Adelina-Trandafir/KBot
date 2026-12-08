-- Slice AV24-01: a unit can be marked as a PROJECT (Unitati.Proiect).
--
-- Run on SURSA (admin app: «Interogare pe SURSA» > «Vezi» > «Ruleaza pe SURSA»), then «Sincronizeaza unitatile».
-- BEFORE the new server files are published: the routes of this slice read the column.
-- STRUCTURE ONLY (no data statements). No «USE»: the text runs on the database the tool points it at. Safe to run twice.
--
-- 1 = the unit is a project: its classifications are no longer offered, shown or matched anywhere in K-BOT.
-- The tick is set in KBotAdmin, page «Unități proiect».

ALTER TABLE `Unitati`
  ADD COLUMN IF NOT EXISTS `Proiect` TINYINT(1) NOT NULL DEFAULT 0 COMMENT 'AV24: 1 = project unit, its classifications are not used' AFTER `Ascuns`;
