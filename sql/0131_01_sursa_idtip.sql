-- Slice 0131-01: the type of an angajament, FX_Angajamente.IdTip.
--
-- Run on SURSA (admin app: «Interogare pe SURSA» > «Vezi» > «Ruleaza pe SURSA»), then «Sincronizeaza unitatile».
-- AFTER sql/0131_01_comun_tip_angajament.sql. STRUCTURE ONLY (no data statements), so the sync can carry it to the
-- units and mark it. No «USE»: the text runs on the database the tool points it at. Safe to run twice: IF NOT EXISTS.
--
-- NULL (the default) = an ordinary angajament, per supplier. The old column FX_Angajamente.Salarii stays, unused.

ALTER TABLE `FX_Angajamente`
  ADD COLUMN IF NOT EXISTS `IdTip` INT(11) NULL DEFAULT NULL COMMENT 'Slice 0131: AVACONT_COMUN.FX_TipAngajament; NULL = per furnizor',
  ADD KEY IF NOT EXISTS `ix_FX_Angajamente_IdTip` (`IdTip`),
  ADD CONSTRAINT `FX_Angajamente__TipAngajament` FOREIGN KEY IF NOT EXISTS (`IdTip`)
      REFERENCES `AVACONT_COMUN`.`FX_TipAngajament` (`IdTip`);
