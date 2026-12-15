-- =====================================================================================
-- BRS0_editie_noua_model        (slice BRS0-03)
--
-- A MODEL, not to be run as it is. When a new act changes a scholarship value: copy this file, fill the four lines marked
-- «DE COMPLETAT», write the changed values, and run it on AVACONT_COMUN ONLY. Only the operator publishes an edition: it
-- applies to every unit at once.
--
--   * a NEW act: the previous edition is closed the day before @dela;
--   * a CORRECTION of an edition: give @dela the same day as the corrected edition and leave the «close» statement out.
-- =====================================================================================

START TRANSACTION;

SET @anterioara := 1;                                 -- DE COMPLETAT: IdEditie in force now (or the one corrected)
SET @dela := '2027-09-01';                            -- DE COMPLETAT: applied to rights from this day (first of a month)
SET @data_act := '2027-08-15';                        -- DE COMPLETAT: when the act was published
SET @descriere := 'HG .../2027: ...';                 -- DE COMPLETAT

INSERT INTO AVACONT_COMUN.BURSE_EDITII (IdEditieAnterioara, DeLa, DataAct, VersiuneMetoda, Descriere)
VALUES (@anterioara, @dela, @data_act, 1, @descriere);

SET @noua := LAST_INSERT_ID();

-- every value of the previous edition, with its own legal ground
INSERT INTO AVACONT_COMUN.BURSE_VALORI (IdEditie, Cod, Valoare, Unitate, Act, Articol, Sursa)
SELECT @noua, Cod, Valoare, Unitate, Act, Articol, Sursa FROM AVACONT_COMUN.BURSE_VALORI WHERE IdEditie = @anterioara;

-- one statement per changed value, for example:
-- UPDATE AVACONT_COMUN.BURSE_VALORI SET Valoare = 500, Act = 'HG .../2027', Articol = 'art. ...', Sursa = 'https://...'
--  WHERE IdEditie = @noua AND Cod = 'CUANTUM_ME';

-- close the previous edition (leave out for a correction)
UPDATE AVACONT_COMUN.BURSE_EDITII SET PanaLa = DATE_SUB(@dela, INTERVAL 1 DAY) WHERE IdEditie = @anterioara AND DeLa < @dela;

COMMIT;
