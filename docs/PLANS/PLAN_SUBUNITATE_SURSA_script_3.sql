-- SLICE-0133-05. Run by hand in Navicat AFTER the new server files are published.
-- In every unit database (AVACONT_SURSA included):
--   1. a unit hidden in Unitati (Ascuns = 1) gets its subunit inactive;
--   2. every foreign key that points at Unitati is moved to TZ_Subunitati.IdUnitateAccess (plain, no cascade).
-- No data is rewritten: the numbers are the same. A database where a unit has no subunit is skipped and listed.
-- AVACONT_COMUN (another table with the same name) and 100_ISJP (Vercon and Adechit only) are not touched.
-- Safe to run again. The last SELECT is the report: send it back. It must list no database as skipped and 0 keys left.

USE `AVACONT_COMUN`;

DROP TEMPORARY TABLE IF EXISTS tmp_keys;
CREATE TEMPORARY TABLE tmp_keys (
  Baza      varchar(64),
  Tabela    varchar(64),
  Cheie     varchar(64),
  Coloana   varchar(64)
) DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

INSERT INTO tmp_keys (Baza, Tabela, Cheie, Coloana)
SELECT TABLE_SCHEMA, TABLE_NAME, CONSTRAINT_NAME, COLUMN_NAME
  FROM information_schema.KEY_COLUMN_USAGE
 WHERE REFERENCED_TABLE_NAME = 'Unitati'
   AND REFERENCED_TABLE_SCHEMA = TABLE_SCHEMA
   AND TABLE_SCHEMA NOT IN ('AVACONT_COMUN', '100_ISJP');

DROP TEMPORARY TABLE IF EXISTS tmp_report;
CREATE TEMPORARY TABLE tmp_report (
  Baza     varchar(64),
  Problema varchar(100),
  Detaliu  varchar(255)
) DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

DROP PROCEDURE IF EXISTS proc_tmp_move_keys;

DELIMITER $$

CREATE PROCEDURE proc_tmp_move_keys()
BEGIN
  DECLARE v_done int DEFAULT 0;
  DECLARE v_db varchar(64);
  DECLARE v_table varchar(64);
  DECLARE v_key varchar(64);
  DECLARE v_column varchar(64);
  DECLARE v_ready int DEFAULT 0;
  DECLARE cur_db CURSOR FOR
    SELECT TABLE_SCHEMA
      FROM information_schema.COLUMNS
     WHERE TABLE_NAME = 'Unitati' AND COLUMN_NAME = 'SursaSector' AND TABLE_SCHEMA NOT IN ('AVACONT_COMUN', '100_ISJP')
     ORDER BY TABLE_SCHEMA;
  DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_done = 1;

  OPEN cur_db;
  db_loop: LOOP
    SET v_done = 0;
    FETCH cur_db INTO v_db;
    IF v_done = 1 THEN LEAVE db_loop; END IF;

    SELECT COUNT(*) INTO v_ready
      FROM information_schema.COLUMNS
     WHERE TABLE_SCHEMA = v_db AND TABLE_NAME = 'TZ_Subunitati' AND COLUMN_NAME IN ('IdUnitateAccess', 'Proiect', 'CodProgram');
    IF v_ready < 3 THEN
      INSERT INTO tmp_report VALUES (v_db, 'SARITA: lipsesc coloanele din TZ_Subunitati', 'rulati intai scripturile 1 si 2');
      ITERATE db_loop;
    END IF;

    SET @sql = CONCAT('SELECT COUNT(*) INTO @missing FROM `', v_db, '`.`Unitati` u ',
      'WHERE NOT EXISTS (SELECT 1 FROM `', v_db, '`.`TZ_Subunitati` s WHERE s.IdUnitateAccess = u.IdUnitate)');
    PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;
    IF @missing > 0 THEN
      INSERT INTO tmp_report VALUES (v_db, 'SARITA: unitati fara subunitate', CONCAT(@missing, ' (rulati scriptul 2)'));
      ITERATE db_loop;
    END IF;

    SET @sql = CONCAT('UPDATE `', v_db, '`.`TZ_Subunitati` s JOIN `', v_db, '`.`Unitati` u ON u.IdUnitate = s.IdUnitateAccess ',
      'SET s.Activ = 0 WHERE u.Ascuns = 1 AND s.Activ = 1');
    PREPARE st FROM @sql; EXECUTE st;
    IF ROW_COUNT() > 0 THEN
      INSERT INTO tmp_report VALUES (v_db, 'Subunitati puse inactive (unitate ascunsa)', ROW_COUNT());
    END IF;
    DEALLOCATE PREPARE st;

    key_loop: LOOP
      SET v_table = NULL;
      SELECT Tabela, Cheie, Coloana INTO v_table, v_key, v_column FROM tmp_keys WHERE Baza = v_db LIMIT 1;
      SET v_done = 0;
      IF v_table IS NULL THEN LEAVE key_loop; END IF;

      SET @sql = CONCAT('ALTER TABLE `', v_db, '`.`', v_table, '` DROP FOREIGN KEY `', v_key, '`');
      PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

      SET @sql = CONCAT('ALTER TABLE `', v_db, '`.`', v_table, '` ADD CONSTRAINT `', v_table, '__TZ_Subunitati` ',
        'FOREIGN KEY (`', v_column, '`) REFERENCES `', v_db, '`.`TZ_Subunitati` (`IdUnitateAccess`)');
      PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

      INSERT INTO tmp_report VALUES (v_db, 'Cheie mutata', CONCAT(v_table, '.', v_column));
      DELETE FROM tmp_keys WHERE Baza = v_db AND Tabela = v_table AND Cheie = v_key;
    END LOOP;
  END LOOP;
  CLOSE cur_db;
END$$

DELIMITER ;

CALL proc_tmp_move_keys();
DROP PROCEDURE proc_tmp_move_keys;

INSERT INTO tmp_report
SELECT 'TOATE', 'Chei ramase spre Unitati', COUNT(*)
  FROM information_schema.KEY_COLUMN_USAGE
 WHERE REFERENCED_TABLE_NAME = 'Unitati'
   AND REFERENCED_TABLE_SCHEMA = TABLE_SCHEMA
   AND TABLE_SCHEMA NOT IN ('AVACONT_COMUN', '100_ISJP');

SELECT * FROM tmp_report ORDER BY Baza, Problema, Detaliu;
