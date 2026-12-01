-- SLICE-JRN1-01: the journal database and the row journal (plan: docs/PLANS/PLAN_JRN0_JURNAL_OPERATII.md, stage 1).
-- Run ONCE, as root, on the K-BOT server. Repeatable: every statement is IF NOT EXISTS or a GRANT.
-- Writes no data. The triggers themselves are installed from KBotAdmin, page «Comenzi», «Jurnal - triggere (aplica)».

CREATE DATABASE IF NOT EXISTS `AVACONT_JURNAL` CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- One row per row changed in a unit database or in AVACONT_COMUN, written by the trg_jrn_* triggers.
CREATE TABLE IF NOT EXISTS `AVACONT_JURNAL`.`JRN_Rows` (
  `IdRow`        bigint(20) unsigned NOT NULL AUTO_INCREMENT,
  `OpKey`        char(32)     DEFAULT NULL COMMENT 'JRN_Operations.OpKey of the request that wrote the row; NULL = written outside the API',
  `UserName`     varchar(255) DEFAULT NULL COMMENT 'the K-BOT / portal user of that request',
  `ChangedAt`    datetime(3)  NOT NULL COMMENT 'UTC',
  `DbName`       varchar(64)  NOT NULL,
  `TableName`    varchar(64)  NOT NULL,
  `Action`       char(1)      NOT NULL COMMENT 'A = added, M = modified, S = deleted',
  `FromCascade`  tinyint(1)   NOT NULL DEFAULT 0 COMMENT '1 = changed by a foreign key (ON DELETE CASCADE / SET NULL) of the row deleted just before it',
  `RowKey`       varchar(500) DEFAULT NULL COMMENT 'JSON of the primary key',
  `OldValues`    longtext     DEFAULT NULL COMMENT 'JSON of the whole row before (no file or secret columns)',
  `NewValues`    longtext     DEFAULT NULL COMMENT 'JSON of the whole row after (no file or secret columns)',
  `DbAccount`    varchar(160) DEFAULT NULL COMMENT 'USER() of the connection',
  `ConnectionId` bigint(20) unsigned DEFAULT NULL,
  `CreatedAt`    datetime DEFAULT current_timestamp(),
  `UpdatedAt`    datetime DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdRow`),
  KEY `ix_JRN_Rows_row` (`DbName`, `TableName`, `RowKey`),
  KEY `ix_JRN_Rows_op` (`OpKey`),
  KEY `ix_JRN_Rows_at` (`ChangedAt`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;

-- What KBotAdmin installed: the verification compares it with the structure of today and with information_schema.TRIGGERS.
CREATE TABLE IF NOT EXISTS `AVACONT_JURNAL`.`JRN_Triggers` (
  `DbName`       varchar(64)  NOT NULL,
  `TriggerName`  varchar(64)  NOT NULL,
  `TableName`    varchar(64)  NOT NULL,
  `Signature`    char(64)     NOT NULL COMMENT 'sha256 of the generated trigger (generator version, database, table, event, body)',
  `BodyHash`     char(64)     NOT NULL COMMENT 'sha256 of ACTION_STATEMENT as the server returned it right after the install',
  `TablesRead`   text         DEFAULT NULL COMMENT 'the tables the trigger reads, comma separated: its own and the cascade children',
  `InstalledAt`  datetime     NOT NULL,
  `CreatedAt`    datetime DEFAULT current_timestamp(),
  `UpdatedAt`    datetime DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`DbName`, `TriggerName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;

-- The service account writes the journal (the triggers run with its rights: it is their DEFINER)
-- and may create triggers on AVACONT_COMUN (sql/0076_avacont_drepturi.sql gives TRIGGER on the unit databases only).
GRANT SELECT, INSERT, UPDATE, DELETE ON `AVACONT\_JURNAL`.* TO 'AVACONT'@'%';
GRANT TRIGGER ON `AVACONT\_COMUN`.* TO 'AVACONT'@'%';

SHOW GRANTS FOR 'AVACONT'@'%';
