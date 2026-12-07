-- DO NOT RUN AGAIN after the renames AV01-21 (templates) and AV03-13 (payroll): the tables are now Sablon_* and Salarii*,
-- and this script still names the old TZ_ tables.

-- AV03-11: the rules «month 1..12» and «decimals 0 or 2» are removed from TZ_Salarii (operator, 29.11.2026: fictitious months are
-- used too; neither rule is wanted). NOT RUN.
--
-- RUN AS a one-time query (KBotAdmin > «Interogari unice», name AV03_11c_fara_reguli_luna_zecimale), with «TOATE BAZELE» chosen in
-- the tree on the left (it runs on AVACONT_SURSA too). On a database without those rules nothing but the comments changes. Running
-- it a second time does no harm.

ALTER TABLE `TZ_Salarii`
  DROP CONSTRAINT IF EXISTS `CK_TZ_Salarii_Luna`,
  DROP CONSTRAINT IF EXISTS `CK_TZ_Salarii_Zecimale`;

ALTER TABLE `TZ_Salarii`
  MODIFY `Luna` tinyint(4) NOT NULL COMMENT 'Month of the pay roll, as in Access LunaAn (the part before /); fictitious months are used too',
  MODIFY `Zecimale` tinyint(4) NOT NULL COMMENT 'Decimals of the amounts of THIS pay roll, chosen when it is made (Access SalariiH.Zec2)';
