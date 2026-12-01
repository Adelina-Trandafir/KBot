-- SLICE-JRN1-02: the operation journal (plan: docs/PLANS/PLAN_JRN0_JURNAL_OPERATII.md, stage 2).
-- Run ONCE, as root, on the K-BOT server, AFTER sql/JRN1_01_jurnal_randuri.sql. Repeatable. Writes no data.

-- One row per request that writes (POST / PUT / PATCH / DELETE) and per KBotAdmin command that writes:
-- inserted when it starts, completed when it ends. A row without EndedAt = an operation that never finished.
-- JRN_Rows.OpKey points here. Kept without a time limit.
CREATE TABLE IF NOT EXISTS `AVACONT_JURNAL`.`JRN_Operations` (
  `IdOperation`  bigint(20) unsigned NOT NULL AUTO_INCREMENT,
  `OpKey`        char(32)     NOT NULL,
  `StartedAt`    datetime(3)  NOT NULL COMMENT 'UTC',
  `EndedAt`      datetime(3)  DEFAULT NULL COMMENT 'UTC; NULL = it did not finish',
  `DurationMs`   int(11)      DEFAULT NULL,
  `UserName`     varchar(255) DEFAULT NULL,
  `DbName`       varchar(64)  DEFAULT NULL,
  `MachineName`  varchar(128) DEFAULT NULL,
  `Ip`           varchar(45)  DEFAULT NULL,
  `AppName`      varchar(32)  DEFAULT NULL COMMENT 'KBOT, EFACTURA, VERCON, AVACONT, ADECHIT, PORTAL, KBOTADMIN, ...',
  `Method`       varchar(10)  DEFAULT NULL COMMENT 'HTTP method; CLI for KBotAdmin',
  `Route`        varchar(255) DEFAULT NULL COMMENT 'the Flask rule, or the KBotAdmin verb / command',
  `Path`         varchar(500) DEFAULT NULL,
  `RequestBody`  longtext     DEFAULT NULL COMMENT 'what was sent, without secrets and files, cut at 256 KB',
  `StatusCode`   int(11)      DEFAULT NULL COMMENT 'HTTP status; for KBotAdmin the exit code (0 = done)',
  `ErrorText`    text         DEFAULT NULL,
  `RequestId`    varchar(64)  DEFAULT NULL COMMENT 'X-Request-Id of the page, when it sends one',
  `CreatedAt`    datetime DEFAULT current_timestamp(),
  `UpdatedAt`    datetime DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdOperation`),
  UNIQUE KEY `ux_JRN_Operations_op` (`OpKey`),
  KEY `ix_JRN_Operations_db` (`DbName`, `StartedAt`),
  KEY `ix_JRN_Operations_user` (`UserName`, `StartedAt`),
  KEY `ix_JRN_Operations_at` (`StartedAt`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;
