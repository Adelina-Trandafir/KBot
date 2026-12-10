-- Slice AV25-01: the quarters of the budget versions of finantare.org (Excel files), kept in the SAME tables as the versions
-- of slice ORG0-02 (ORG_Buget, ORG_BugetCheltuiala, ORG_BugetVenit): only columns are added, no new table.
--
-- Run on SURSA (admin app: «Interogare pe SURSA» > «Vezi» > «Ruleaza pe SURSA»), then «Sincronizeaza unitatile».
-- STRUCTURE ONLY (no data statements), so the sync can carry it to the units. No «USE»: the text runs on the
-- database the tool points it at. Safe to run twice: ADD COLUMN IF NOT EXISTS. Needs ORG0_02 first.
--
-- ORG_Buget (one row per version):
--   DataVersiune = the date of the version as a real date (the site's text stays in DataText). NULL = the quarters of this version
--                  were not saved yet (a version saved from the XML only): the button «Finantare.Org» of Clasificatii fills them in place.
--   Motiv        = the «Motiv» column of the site = the document number of a rectification («HCL nr.208/29.06.2026»),
--                  the one that goes into Clasificatii_Rectificari.Document.
--   Tip          = «Initial» or «Rectificare».
-- ORG_BugetCheltuiala / ORG_BugetVenit (one row per line):
--   Trim1..Trim4 = the budget AFTER the version, quarter by quarter («Download Excel»).
-- What a rectification CHANGED is not saved: it is the difference between the quarters of two versions, worked out when needed.
-- An amount the file does not give stays NULL (it did not say 0).

ALTER TABLE `ORG_Buget`
  ADD COLUMN IF NOT EXISTS `DataVersiune` DATE        NULL                  COMMENT 'Data versiunii; NULL = trimestrele nu sunt salvate inca',
  ADD COLUMN IF NOT EXISTS `Motiv`        VARCHAR(255) NOT NULL DEFAULT ''  COMMENT 'Coloana Motiv de pe site: numarul documentului rectificarii',
  ADD COLUMN IF NOT EXISTS `Tip`          VARCHAR(30)  NOT NULL DEFAULT ''  COMMENT 'Initial sau Rectificare';

ALTER TABLE `ORG_BugetCheltuiala`
  ADD COLUMN IF NOT EXISTS `Trim1` DECIMAL(18,2) NULL,
  ADD COLUMN IF NOT EXISTS `Trim2` DECIMAL(18,2) NULL,
  ADD COLUMN IF NOT EXISTS `Trim3` DECIMAL(18,2) NULL,
  ADD COLUMN IF NOT EXISTS `Trim4` DECIMAL(18,2) NULL;

ALTER TABLE `ORG_BugetVenit`
  ADD COLUMN IF NOT EXISTS `Trim1` DECIMAL(18,2) NULL,
  ADD COLUMN IF NOT EXISTS `Trim2` DECIMAL(18,2) NULL,
  ADD COLUMN IF NOT EXISTS `Trim3` DECIMAL(18,2) NULL,
  ADD COLUMN IF NOT EXISTS `Trim4` DECIMAL(18,2) NULL;
