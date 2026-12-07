-- =====================================================================================
-- Slice 0097-14 -- «Sumar Angajamente»: the HISTORY of the list of active angajamente as FOREXE reports it.
--
-- WHY (operator, 04.12.2026). The list is not a throw-away screen: it is a record. Every connection to FOREXE
-- downloads «Afisare informatii complete angajamente active» (Excel); K-BOT compares it with the LAST stored
-- version and
--   * nothing changed  -> NO new version; only FX_SumarAng_Versiuni.UltimaVerificare of the last one moves;
--   * something changed (a line added, a line gone, any stored figure or text of a line different)
--                      -> a NEW version: the next NrVersiune, with ALL its lines.
-- The window shows the versions in a tree on the left; a click shows the lines of that version.
--
--   FX_SumarAng_Versiuni  one row per version (NrVersiune 1, 2, 3 ... without gaps, per unit database).
--   FX_SumarAng_Linii     the lines of a version: one per (angajament, indicator) as the Excel carries them.
--
-- NrVersiune is a counter of CHANGES, not of checks. Amprenta = SHA-256 of the canonical content of the version
-- (lines sorted by angajament + indicator, money to the cent), written by routes/forexe/sumar_angajamente_versiuni.py;
-- two versions with the same Amprenta never follow each other. Adaugate / Scoase / Modificate = what this version
-- changed against the previous one (for the tooltip of the node); the first version counts every line as added.
--
-- No FK on CodAngajament: a line can name an angajament K-BOT does not have yet (the window says so). The only ID
-- column, IdVersiune, has a real FK (plain RESTRICT).
--
-- Written by: POST /api/forexe/sumar-angajamente/versiuni. Read by: the two GETs of the same file.
--
-- APPLY ON EVERY UNIT DATABASE (000_DEMO first) and on AVACONT_SURSA, the template for new units, BEFORE
-- sumar_angajamente_versiuni.py reaches the VPS. Safe to run twice (IF NOT EXISTS). Until it is applied the routes
-- answer with the name of this file and store nothing; nothing else changes.
-- =====================================================================================

CREATE TABLE IF NOT EXISTS `FX_SumarAng_Versiuni` (
  `IdVersiune`       int(11)      NOT NULL AUTO_INCREMENT,
  `NrVersiune`       int(11)      NOT NULL,
  -- When the change was detected (the moment this version was stored).
  `DataVersiune`     datetime     NOT NULL DEFAULT current_timestamp(),
  -- The last check that found the list exactly as this version says (equal to DataVersiune until a later check).
  `UltimaVerificare` datetime     NOT NULL DEFAULT current_timestamp(),
  `NrLinii`          int(11)      NOT NULL DEFAULT 0,
  `Adaugate`         int(11)      NOT NULL DEFAULT 0,
  `Scoase`           int(11)      NOT NULL DEFAULT 0,
  `Modificate`       int(11)      NOT NULL DEFAULT 0,
  `Amprenta`         char(64)     NOT NULL,
  `UN`               varchar(128) NULL DEFAULT NULL,
  `CreatedAt`        datetime     NULL DEFAULT current_timestamp(),
  `UpdatedAt`        datetime     NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdVersiune`) USING BTREE,
  UNIQUE INDEX `UQ_FX_SumarAng_Versiuni_Nr` (`NrVersiune` ASC) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS `FX_SumarAng_Linii` (
  `IdLinie`            int(11)       NOT NULL AUTO_INCREMENT,
  `IdVersiune`         int(11)       NOT NULL,
  `CodAngajament`      varchar(255)  NOT NULL,
  -- «Indicator angajament» of FOREXE (AAB, AA2, ...): the key of the line next to the code.
  `CodIndicatorAng`    varchar(50)   NOT NULL,
  `Descriere`          varchar(500)  NOT NULL DEFAULT '',
  -- «Cod indicator» (twelve digits).
  `CodIndicator`       varchar(50)   NOT NULL DEFAULT '',
  `DenumireIndicator`  varchar(500)  NOT NULL DEFAULT '',
  `CodProgram`         varchar(50)   NOT NULL DEFAULT '',
  `CodSector`          varchar(50)   NOT NULL DEFAULT '',
  `CodSursa`           varchar(50)   NOT NULL DEFAULT '',
  -- The two dates exactly as the Excel carries them (text).
  `DataCreare`         varchar(50)   NOT NULL DEFAULT '',
  `DataDerulare`       varchar(50)   NOT NULL DEFAULT '',
  `Stare`              varchar(100)  NOT NULL DEFAULT '',
  `CreditBugetar`      decimal(18,2) NOT NULL DEFAULT 0,
  `RezervariDefinitive` decimal(18,2) NOT NULL DEFAULT 0,
  `Receptii`           decimal(18,2) NOT NULL DEFAULT 0,
  `Plati`              decimal(18,2) NOT NULL DEFAULT 0,
  `CreatedAt`          datetime      NULL DEFAULT current_timestamp(),
  `UpdatedAt`          datetime      NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdLinie`) USING BTREE,
  UNIQUE INDEX `UQ_FX_SumarAng_Linii_Versiune_Cheie` (`IdVersiune` ASC, `CodAngajament` ASC, `CodIndicatorAng` ASC) USING BTREE,
  CONSTRAINT `FK_FX_SumarAng_Linii_Versiune` FOREIGN KEY (`IdVersiune`) REFERENCES `FX_SumarAng_Versiuni` (`IdVersiune`)
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;
