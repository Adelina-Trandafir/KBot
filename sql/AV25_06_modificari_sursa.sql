-- Slice AV25-06: ONE script of structure changes for SURSA (admin app: «Interogare pe SURSA» > «Vezi» > «Ruleaza pe SURSA»),
-- then «Sincronizeaza unitatile». STRUCTURE ONLY (no data statements), so the sync can carry it. No «USE».
-- Safe to run twice (ADD COLUMN IF NOT EXISTS / DROP COLUMN IF EXISTS). Needs ORG0_02 and AV25_01 first (the ORG_* tables).
--
-- Order of the whole change: run this script, then publish the new server files (clasificatii_edit.py, clasificatii_preia_finantare.py,
-- finantare_buget_trim.py, routes/forexe/__init__.py; finantare_buget.py is gone). Until the publish only the OLD XML download of
-- finantare.org stops working (its columns are dropped below); nothing else.

-- 1. Where the values of a budget / rectification row come from.
--    1 = introdus manual (every row that exists today), 2 = preluat din finantare.org («Preia»),
--    3 = preluat din finantare.org si modificat manual (the server sets it when the quarters of a row that was 2 change).
ALTER TABLE `Clasificatii_Buget`
  ADD COLUMN IF NOT EXISTS `SursaValori` TINYINT(1) NOT NULL DEFAULT 1
  COMMENT '1 = introdus manual, 2 = preluat din finantare.org, 3 = preluat si modificat manual';

ALTER TABLE `Clasificatii_Rectificari`
  ADD COLUMN IF NOT EXISTS `SursaValori` TINYINT(1) NOT NULL DEFAULT 1
  COMMENT '1 = introdus manual, 2 = preluat din finantare.org, 3 = preluat si modificat manual';

-- 2. The columns of the old XML history of finantare.org: nothing writes or reads them any more
--    (the history holds the quarters Trim1..Trim4 of the Excel files).
ALTER TABLE `ORG_BugetCheltuiala`
  DROP COLUMN IF EXISTS `CodProgBug`,
  DROP COLUMN IF EXISTS `Sect`,
  DROP COLUMN IF EXISTS `CbAn0`,
  DROP COLUMN IF EXISTS `CbAn1`,
  DROP COLUMN IF EXISTS `CbAn2`,
  DROP COLUMN IF EXISTS `CbAn3`,
  DROP COLUMN IF EXISTS `CbAnUlt`,
  DROP COLUMN IF EXISTS `CaAn0`,
  DROP COLUMN IF EXISTS `LimitaCaAn0`;

ALTER TABLE `ORG_BugetVenit`
  DROP COLUMN IF EXISTS `CodProgBug`,
  DROP COLUMN IF EXISTS `Sect`,
  DROP COLUMN IF EXISTS `CbAn0`,
  DROP COLUMN IF EXISTS `CbAn1`,
  DROP COLUMN IF EXISTS `CbAn2`,
  DROP COLUMN IF EXISTS `CbAn3`,
  DROP COLUMN IF EXISTS `CbAnUlt`,
  DROP COLUMN IF EXISTS `CaAn0`,
  DROP COLUMN IF EXISTS `LimitaCaAn0`;
