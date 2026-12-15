-- =====================================================================================
-- BRS0_01_00_valori_comun        (slice BRS0-03)
--
-- RUN FIRST, on AVACONT_COMUN ONLY (not on the units, not through <Interogari pe SURSA>): the unit script
-- BRS0_01_01_stat_burse makes a foreign key to AVACONT_COMUN.BURSE_EDITII.
--
-- PLAN: docs/PLANS/SLICE-SC01-13-stat-lunar-burse.md, section 5.1.
--
-- WHAT IT DOES:
--   * makes the national register of the scholarship values with history: one row per edition (BURSE_EDITII) and the
--     values of each edition with their legal ground (BURSE_VALORI);
--   * writes the FIRST edition, applied from 01.09.2026;
--   * at the end lists every value of that edition that is DIFFERENT from the one written here (an empty list = all good).
-- A new act = a new edition: see BRS0_editie_noua_model.sql. Old editions are never changed, except their «PanaLa».
--
-- AFTER IT: the service account needs SELECT on AVACONT_COMUN.BURSE_EDITII and AVACONT_COMUN.BURSE_VALORI.
-- SAFE TO RUN AGAIN: nothing existing is overwritten.
-- =====================================================================================

CREATE TABLE IF NOT EXISTS AVACONT_COMUN.BURSE_EDITII (
  `IdEditie` int(11) NOT NULL AUTO_INCREMENT,
  `IdEditieAnterioara` int(11) NULL DEFAULT NULL COMMENT 'The edition this one follows or corrects',
  `DeLa` date NOT NULL COMMENT 'Applied to rights from this day',
  `PanaLa` date NULL DEFAULT NULL COMMENT 'Last day applied; NULL = still in force',
  `DataAct` date NULL DEFAULT NULL COMMENT 'When the act was published',
  `VersiuneMetoda` smallint(6) NOT NULL COMMENT 'Which formulas of K-BOT use these values',
  `Descriere` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdEditie`) USING BTREE,
  INDEX `IX_BURSE_EDITII_Anterioara`(`IdEditieAnterioara` ASC) USING BTREE,
  CONSTRAINT `BURSE_EDITII__Anterioara` FOREIGN KEY (`IdEditieAnterioara`) REFERENCES AVACONT_COMUN.BURSE_EDITII (`IdEditie`)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS AVACONT_COMUN.BURSE_VALORI (
  `IdValoare` int(11) NOT NULL AUTO_INCREMENT,
  `IdEditie` int(11) NOT NULL,
  `Cod` varchar(40) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `Valoare` decimal(18, 2) NOT NULL,
  `Unitate` varchar(20) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `Act` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `Articol` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `Sursa` varchar(500) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdValoare`) USING BTREE,
  UNIQUE INDEX `UK_BURSE_VALORI`(`IdEditie` ASC, `Cod` ASC) USING BTREE,
  CONSTRAINT `BURSE_VALORI__Editie` FOREIGN KEY (`IdEditie`) REFERENCES AVACONT_COMUN.BURSE_EDITII (`IdEditie`)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- ── the first edition ──────────────────────────────────────────────────────────────────

INSERT INTO AVACONT_COMUN.BURSE_EDITII (DeLa, DataAct, VersiuneMetoda, Descriere)
SELECT '2026-09-01', '2026-09-18', 1, 'Anul școlar 2026-2027: HG 732/2025 cu HG 738/2026 și Legea 198/2023'
  FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM AVACONT_COMUN.BURSE_EDITII WHERE DeLa = '2026-09-01' AND IdEditieAnterioara IS NULL);

DROP TEMPORARY TABLE IF EXISTS brs0_valori;

CREATE TEMPORARY TABLE brs0_valori (
  Cod varchar(40) NOT NULL PRIMARY KEY,
  Valoare decimal(18, 2) NOT NULL,
  Unitate varchar(20) NOT NULL,
  Act varchar(255) NOT NULL,
  Articol varchar(100) NOT NULL,
  Sursa varchar(500) NOT NULL
) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

SET @hg738 := 'https://scoalaiorgabm.ro/wp-content/uploads/2026/09/HG-738_18.09.2026.pdf';
SET @lege := 'https://legislatie.juridice.ro/act/87ee493f0581';
SET @met := 'https://www.cnpetrurares.ro/wp-content/uploads/2026/09/Legislatie-actualizata-burse_2026.pdf';

INSERT INTO brs0_valori (Cod, Valoare, Unitate, Act, Articol, Sursa) VALUES
  ('CUANTUM_ME', 450, 'lei', 'HG 732/2025, modificat prin HG 738/2026', 'art. 6 alin. (1) lit. a)', @hg738),
  ('CUANTUM_SO', 300, 'lei', 'HG 732/2025, modificat prin HG 738/2026', 'art. 6 alin. (1) lit. b)', @hg738),
  ('CUANTUM_TE', 300, 'lei', 'HG 732/2025, modificat prin HG 738/2026', 'art. 6 alin. (1) lit. c)', @hg738),
  ('CUANTUM_MM', 700, 'lei', 'Legea 198/2023', 'art. 108^1 alin. (14)', @lege),
  ('PRAG_ABSENTE_ME', 10, 'absențe', 'HG 732/2025', 'art. 19 alin. (6)', @met),
  ('PRAG_ABSENTE_SO', 10, 'absențe', 'HG 732/2025', 'art. 19 alin. (6)', @met),
  ('PRAG_ABSENTE_TE', 10, 'absențe', 'HG 732/2025', 'art. 19 alin. (6)', @met),
  ('PRAG_ABSENTE_MM', 60, 'absențe', 'HG 732/2025', 'art. 18 alin. (6)', @met),
  ('TERMEN_MOTIVARE_ZILE', 7, 'zile', 'HG 732/2025', 'art. 19 alin. (6)', @met),
  ('VARA_DISCIPLINE', 1, 'discipline', 'HG 732/2025', 'art. 15 alin. (2) lit. b)', @met),
  ('VARA_ABSENTE_AN', 20, 'absențe', 'HG 732/2025', 'art. 15 alin. (2) lit. b)', @met),
  ('ZI_PLATA', 20, 'ziua', 'HG 732/2025', 'art. 26 alin. (7)', @met),
  ('PLATA_SEPT_OCT_LUNA', 11, 'luna', 'HG 732/2025', 'art. 26 alin. (4)', @met),
  ('MERIT_PROCENT', 15, '%', 'HG 732/2025', 'art. 8 alin. (1)', @met),
  ('MERIT_MEDIE_MINIMA', 9.00, 'media', 'HG 732/2025', 'art. 8 alin. (1)', @met),
  ('SOCIAL_VENIT_PROCENT', 50, '%', 'HG 732/2025', 'art. 13 alin. (1) lit. a)', @met),
  ('SOCIAL_VENIT_LUNI', 12, 'luni', 'HG 732/2025', 'art. 13 alin. (1) lit. a)', @met),
  ('SOCIAL_CERERE_ZILE', 25, 'zile', 'HG 732/2025', 'art. 13 alin. (2)', @met);

SET @editie := (SELECT IdEditie FROM AVACONT_COMUN.BURSE_EDITII WHERE DeLa = '2026-09-01' AND IdEditieAnterioara IS NULL ORDER BY IdEditie LIMIT 1);

INSERT IGNORE INTO AVACONT_COMUN.BURSE_VALORI (IdEditie, Cod, Valoare, Unitate, Act, Articol, Sursa)
SELECT @editie, Cod, Valoare, Unitate, Act, Articol, Sursa FROM brs0_valori;

-- differences between what is in the register and what this file holds (an empty result = none)
SELECT v.Cod, v.Valoare AS InRegistru, t.Valoare AS InScript
  FROM AVACONT_COMUN.BURSE_VALORI v
  JOIN brs0_valori t ON t.Cod = v.Cod
 WHERE v.IdEditie = @editie AND v.Valoare <> t.Valoare;

DROP TEMPORARY TABLE brs0_valori;
