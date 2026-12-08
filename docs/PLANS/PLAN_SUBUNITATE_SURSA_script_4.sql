-- SLICE-0133-05. THE LAST STEP, run by hand in Navicat: it DROPS the table Unitati of every unit database.
-- Run it only after: the new server files are published, script 3 reported 0 keys left, and K-BOT was used on a few units.
-- Take a backup first: this cannot be undone.
-- AVACONT_COMUN.Unitati (the list of databases, another table) and 100_ISJP are not touched.
-- A database that still has a foreign key on Unitati, or a unit without a subunit, is skipped and listed.

USE `AVACONT_COMUN`;

DROP TEMPORARY TABLE IF EXISTS tmp_report;
CREATE TEMPORARY TABLE tmp_report (
  Baza     varchar(64),
  Rezultat varchar(100)
) DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

DROP PROCEDURE IF EXISTS proc_tmp_drop_units;

DELIMITER $$

CREATE PROCEDURE proc_tmp_drop_units()
BEGIN
  DECLARE v_done int DEFAULT 0;
  DECLARE v_db varchar(64);
  DECLARE v_keys int DEFAULT 0;
  DECLARE cur CURSOR FOR
    SELECT TABLE_SCHEMA
      FROM information_schema.COLUMNS
     WHERE TABLE_NAME = 'Unitati' AND COLUMN_NAME = 'SursaSector' AND TABLE_SCHEMA NOT IN ('AVACONT_COMUN', '100_ISJP')
     ORDER BY TABLE_SCHEMA;
  DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_done = 1;

  OPEN cur;
  db_loop: LOOP
    SET v_done = 0;
    FETCH cur INTO v_db;
    IF v_done = 1 THEN LEAVE db_loop; END IF;

    SELECT COUNT(*) INTO v_keys
      FROM information_schema.KEY_COLUMN_USAGE
     WHERE TABLE_SCHEMA = v_db AND REFERENCED_TABLE_SCHEMA = v_db AND REFERENCED_TABLE_NAME = 'Unitati';
    IF v_keys > 0 THEN
      INSERT INTO tmp_report VALUES (v_db, 'SARITA: mai are chei spre Unitati (rulati scriptul 3)');
      ITERATE db_loop;
    END IF;

    SET @sql = CONCAT('SELECT COUNT(*) INTO @missing FROM `', v_db, '`.`Unitati` u ',
      'WHERE NOT EXISTS (SELECT 1 FROM `', v_db, '`.`TZ_Subunitati` s WHERE s.IdUnitateAccess = u.IdUnitate)');
    PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;
    IF @missing > 0 THEN
      INSERT INTO tmp_report VALUES (v_db, 'SARITA: unitati fara subunitate');
      ITERATE db_loop;
    END IF;

    SET @sql = CONCAT('DROP TABLE `', v_db, '`.`Unitati`');
    PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;
    INSERT INTO tmp_report VALUES (v_db, 'Unitati stearsa');
  END LOOP;
  CLOSE cur;
END$$

DELIMITER ;

CALL proc_tmp_drop_units();
DROP PROCEDURE proc_tmp_drop_units;

SELECT * FROM tmp_report ORDER BY Rezultat, Baza;
