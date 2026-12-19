-- Slice PDF01-03: who signs for a compartment, and which signature graphic the window «Editare vizuala a semnaturii CFPP» opens.
--
-- Run on SURSA (admin app: «Interogare pe SURSA» > «Vezi» > «Ruleaza pe SURSA»), then «Sincronizeaza unitatile».
-- STRUCTURE ONLY (no data statements), so the sync can carry it to the units and mark it. No «USE»: the text runs on the
-- database the tool points it at. Safe to run twice: IF NOT EXISTS.
--
-- Needs sql/0124_ddf_desemnat_comp_rol.sql (the table FX_DDF_COMP_ROL) on the same database.
--
--   * Titular      the person who signs (the name that goes on the graphic, variant 1); empty = not set.
--   * Varianta     1 = whole graphic, 2 = graphic + the Adobe signature area; NULL = not set.
--   * NumarSigiliu the seal number (part of the Adobe profile name and of the graphic); empty = not set.
-- Filled from «Setari» > «Semnare DDF»; the layout itself is saved on the operator's PC, one file per unit / role / holder / variant.
--
-- Collation as the rest of the database: utf8mb3 / utf8mb3_general_ci.

ALTER TABLE `FX_DDF_COMP_ROL`
  ADD COLUMN IF NOT EXISTS `Titular` VARCHAR(255) NULL DEFAULT NULL
  COMMENT 'Slice PDF01-03: titularul care semneaza',
  ADD COLUMN IF NOT EXISTS `Varianta` TINYINT UNSIGNED NULL DEFAULT NULL
  COMMENT 'Slice PDF01-03: 1 = grafica integrala, 2 = grafica si semnatura Adobe',
  ADD COLUMN IF NOT EXISTS `NumarSigiliu` VARCHAR(32) NULL DEFAULT NULL
  COMMENT 'Slice PDF01-03: numarul sigiliului';
