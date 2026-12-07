-- Slice ORG0-01: the Finantare.Org account of a unit (e-mail + password the robot logs in with).
--
-- Run on SURSA (admin app: «Interogare pe SURSA» > «Vezi» > «Ruleaza pe SURSA»), then «Sincronizeaza unitatile».
-- STRUCTURE ONLY (no data statements), so the sync can carry it to the units. No «USE»: the text runs on the
-- database the tool points it at. Safe to run twice: IF NOT EXISTS.
--
-- ONE row per unit database: IdCont is always 1 (the CHECK says so), so the window «Setari > Finantare.Org» saves
-- IN PLACE (INSERT ... ON DUPLICATE KEY UPDATE), never by delete and recreate.
-- ParolaCriptata is a Fernet token (ASCII, routes/efactura/cripto.py, key EF_TOKEN_KEY): the clear password is never stored,
-- never returned by the plain GET and never logged.
--
-- Collation as the rest of the database: utf8mb3 / utf8mb3_general_ci. CreatedAt/UpdatedAt as every new table.

CREATE TABLE IF NOT EXISTS `ORG_FinantareCont` (
  `IdCont`         TINYINT       NOT NULL DEFAULT 1 COMMENT 'Mereu 1: un singur cont pe baza de date',
  `Email`          VARCHAR(255)  NOT NULL COMMENT 'E-mailul de logare pe finantare.org',
  `ParolaCriptata` VARCHAR(1000) NOT NULL COMMENT 'Parola, ca token Fernet (EF_TOKEN_KEY); niciodata in clar',
  `CreatedAt`      DATETIME      NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt`      DATETIME      NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdCont`),
  CONSTRAINT `CK_ORG_FinantareCont_Unic` CHECK (`IdCont` = 1)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;
