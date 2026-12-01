-- ME01-44: the four columns of Access PlatiFacturi that did not reach TZ_PlatiFacturi: OP, IDOP, ValoareOP, CodP.
-- Run by the operator on AVACONT_SURSA only, then schema sync to every unit database (same procedure as AV02_02). NOT RUN anywhere yet.
-- Safe to run again (IF NOT EXISTS). Needs AV02_02_plati_op_setari.sql.
-- Every column is NULL-able with no default: an empty cell of Access stays empty, a row made in K-BOT leaves them NULL.

ALTER TABLE `TZ_PlatiFacturi`
  ADD COLUMN IF NOT EXISTS `NrOP`       int(11) NULL DEFAULT NULL COMMENT 'Access PlatiFacturi.OP: the number of the order as saved with the allocation' AFTER `IdOP`,
  ADD COLUMN IF NOT EXISTS `IdOPAccess` int(11) NULL DEFAULT NULL COMMENT 'Access PlatiFacturi.IDOP, as it is (not a reliable link: the order of the allocation is IdOP)' AFTER `NrOP`,
  ADD COLUMN IF NOT EXISTS `ValoareOP`  decimal(18, 2) NULL DEFAULT NULL COMMENT 'Access PlatiFacturi.ValoareOP' AFTER `ValoarePlata`,
  ADD COLUMN IF NOT EXISTS `IdPartener` int(11) NULL DEFAULT NULL COMMENT 'Parteneri.IdPartener (Access PlatiFacturi.CodP)' AFTER `IdPrimita`,
  ADD INDEX IF NOT EXISTS `IX_TZ_PlatiFacturi_Partener`(`IdPartener` ASC) USING BTREE;

ALTER TABLE `TZ_PlatiFacturi`
  ADD CONSTRAINT `TZ_PlatiFacturi__Partener` FOREIGN KEY IF NOT EXISTS (`IdPartener`) REFERENCES `Parteneri` (`IdPartener`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- Check: SHOW CREATE TABLE `TZ_PlatiFacturi`;
-- Then: AvacontPush, tab «Sincronizare schema», SAFE, on every unit database (000_DEMO ...).
