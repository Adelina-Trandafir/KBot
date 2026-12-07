-- Slice 0131-01: the list of the types of an angajament.
--
-- Run ONCE on AVACONT_COMUN (not on SURSA, not on the units). Run it FIRST: the foreign key of
-- sql/0131_01_sursa_idtip.sql points here. Safe to run twice.
--
-- An angajament with no type (FX_Angajamente.IdTip NULL) is an ordinary one, per supplier: it has no row here.
-- The ids are fixed: K-BOT will treat each type in its own way, by id. «Denumire» is what the operator reads.
--
-- Collation as the rest of the database: utf8mb3 / utf8mb3_general_ci.

CREATE TABLE IF NOT EXISTS `AVACONT_COMUN`.`FX_TipAngajament` (
  `IdTip`     INT(11)      NOT NULL,
  `Denumire`  VARCHAR(50)  NOT NULL,
  `CreatedAt` DATETIME     NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` DATETIME     NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdTip`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;

INSERT IGNORE INTO `AVACONT_COMUN`.`FX_TipAngajament` (`IdTip`, `Denumire`) VALUES
  (1, 'Salarii'),
  (2, 'Burse'),
  (3, 'Alocații CES'),
  (4, 'Transport elevi'),
  (5, 'Transport cadre');
