-- SLICE-ME07-01: the history of the trigger schema, for KBotAdmin's page «Triggere».
-- Run ONCE, as root, on the K-BOT server, AFTER sql/JRN1_01_jurnal_randuri.sql. Repeatable. Writes no data.
-- AVACONT already has SELECT / INSERT / UPDATE / DELETE on AVACONT_JURNAL (JRN1_01).

-- One row per state of the trigger schema of AVACONT_SURSA (the template every unit is synced to). The page records a new
-- revision the first time it sees the generated triggers change, with the slices that brought the change.
CREATE TABLE IF NOT EXISTS `AVACONT_JURNAL`.`JRN_TriggerRevisions` (
  `IdRevision`       int(11)     NOT NULL AUTO_INCREMENT,
  `GeneratorVersion` varchar(10) NOT NULL COMMENT 'journal_triggers.GENERATOR_VERSION when the revision was seen',
  `Slices`           text        DEFAULT NULL COMMENT 'comma separated: the generator slice and / or the SURSA queries that touched the tables',
  `TablesChanged`    text        DEFAULT NULL COMMENT 'comma separated: the tables whose triggers were added, changed or removed',
  `Added`            int(11)     NOT NULL DEFAULT 0,
  `Changed`          int(11)     NOT NULL DEFAULT 0,
  `Removed`          int(11)     NOT NULL DEFAULT 0,
  `Items`            longtext    NOT NULL COMMENT 'JSON {trigger: [table, signature, [tables read]]}, the whole schema of this revision',
  `Signature`        char(64)    NOT NULL COMMENT 'sha256 of Items',
  `CreatedAt`        datetime DEFAULT current_timestamp(),
  `UpdatedAt`        datetime DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdRevision`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;

-- The revision each database was brought to by the last «Aplica» without errors on it. The live state of the triggers is always
-- recomputed by the page; this row only says up to which revision a database was carried.
CREATE TABLE IF NOT EXISTS `AVACONT_JURNAL`.`JRN_TriggerDbs` (
  `DbName`      varchar(64) NOT NULL,
  `IdRevision`  int(11)     NOT NULL,
  `AppliedAt`   datetime    NOT NULL COMMENT 'UTC',
  `CreatedAt`   datetime DEFAULT current_timestamp(),
  `UpdatedAt`   datetime DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`DbName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;
