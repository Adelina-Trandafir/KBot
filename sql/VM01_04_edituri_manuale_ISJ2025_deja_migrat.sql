-- SLICE-VM01-04. Completează editurile pentru ISJ2025 deja migrat.
-- Rulează tot fișierul în baza DC destinație, într-o singură conexiune.
-- Indică IdUnitate numai dacă rezultatul cere o alegere.
SET @vm01_04_id_unitate := NULL;
SET @vm01_04_era_deschisa := @@in_transaction;
SET @vm01_04_sursegasite := 0, @vm01_04_unitate := NULL, @vm01_04_sector := NULL,
    @vm01_04_innodb := 0, @vm01_04_edituri := 0, @vm01_04_documente := 0,
    @vm01_04_start_eroare := NULL, @vm01_04_conflicte := NULL, @vm01_04_edituri_fara_partener := NULL;

SELECT COUNT(*), MIN(s.SourceId), MIN(s.SubunitId), MIN(s.GestiuneId), MIN(e.ExercitiuId)
INTO @vm01_04_sursegasite, @vm01_04_source, @vm01_04_subunit, @vm01_04_gestiune, @vm01_04_exercitiu
FROM VC_ImportSources s
JOIN VC_Imports i ON i.ImportId = s.ImportId AND i.SubunitId = s.SubunitId
JOIN VC_Gestiuni g ON g.GestiuneId = s.GestiuneId AND g.SubunitId = s.SubunitId AND g.Type = 'MATERIALE'
JOIN VC_Exercitii e ON e.SubunitId = s.SubunitId AND e.GestiuneId = s.GestiuneId AND e.An = 2025
WHERE s.SourceFile = 'tz_2025.accdb'
  AND s.SourceYear = 2025
  AND s.SourceHash = '5D5E8403882388ACF38FE502CD783B422667DAE85AA8530DFADD62ED67838929';

SELECT CASE
           WHEN @vm01_04_id_unitate IS NOT NULL THEN
               MIN(CASE WHEN u.IdUnitate = @vm01_04_id_unitate THEN u.IdUnitate END)
           WHEN COUNT(DISTINCT CASE WHEN s.SubunitId IS NOT NULL THEN u.SursaSector END) = 1 THEN
               MIN(CASE WHEN s.SubunitId IS NOT NULL THEN u.IdUnitate END)
           WHEN COUNT(DISTINCT u.SursaSector) = 1 THEN MIN(u.IdUnitate)
       END
INTO @vm01_04_unitate
FROM Unitati u
LEFT JOIN VC_Subunitati s ON s.SubunitId = @vm01_04_subunit AND TRIM(u.Detalii) = TRIM(s.Name)
WHERE COALESCE(u.Ascuns, 0) = 0;

SELECT COUNT(*) INTO @vm01_04_innodb
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE() AND ENGINE = 'InnoDB'
  AND LOWER(TABLE_NAME) IN ('parteneri', 'vc_nir', 'vc_facturi');

DROP TEMPORARY TABLE IF EXISTS tmp_vm01_04_tinta;
DROP TEMPORARY TABLE IF EXISTS tmp_vm01_04_document;
DROP TEMPORARY TABLE IF EXISTS tmp_vm01_04_editura;

CREATE TEMPORARY TABLE tmp_vm01_04_editura (
    CodFiscal VARCHAR(50) NOT NULL PRIMARY KEY,
    Denumire VARCHAR(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;
INSERT INTO tmp_vm01_04_editura (CodFiscal, Denumire) VALUES
    ('EDITURA14871983105221582084', CONVERT(X'414B4144454D4F5320415254' USING utf8mb3)),
    ('EDITURA05267908080216831317', CONVERT(X'4152414D4953205052494E542053524C' USING utf8mb3)),
    ('EDITURA13512746905000153499', CONVERT(X'415254204B4C4554542053524C' USING utf8mb3)),
    ('EDITURA17015393654349154184', CONVERT(X'43415244494E414C' USING utf8mb3)),
    ('EDITURA11794996494811866315', CONVERT(X'434156414C4C494F54492053524C' USING utf8mb3)),
    ('EDITURA16098337847313726298', CONVERT(X'434F52494E54204C4F4749535449432053524C' USING utf8mb3)),
    ('EDITURA15064185408771005397', CONVERT(X'4544495455524120414C4C2053524C' USING utf8mb3)),
    ('EDITURA12948532586660053073', CONVERT(X'4544495455524120415354524F20494D504558' USING utf8mb3)),
    ('EDITURA16260748886847692876', CONVERT(X'45444954555241204344205052455353' USING utf8mb3)),
    ('EDITURA09442193043277290243', CONVERT(X'4544495455524120434F5256494E2044455641' USING utf8mb3)),
    ('EDITURA13774588358747711407', CONVERT(X'45444954555241204449444143544943412053492050454441474F47494341' USING utf8mb3)),
    ('EDITURA15953320257631899790', CONVERT(X'454449545552412045434F4E4F4D494341204449535452494255544945' USING utf8mb3)),
    ('EDITURA03104551737599134466', CONVERT(X'4544495455524120454455434154494F4E414C2043454E544552' USING utf8mb3)),
    ('EDITURA09654598684984565714', CONVERT(X'454449545552412048554D414E4954415320454455434154494F4E414C20532E412E' USING utf8mb3)),
    ('EDITURA13251372765236025887', CONVERT(X'45444954555241204C4F474F53' USING utf8mb3)),
    ('EDITURA10475028178058609146', CONVERT(X'45444954555241204E4943554C45534355204142432053524C' USING utf8mb3)),
    ('EDITURA08388377041667004959', CONVERT(X'45444954555241205052494F52' USING utf8mb3)),
    ('EDITURA12172584169832219354', CONVERT(X'454449545552412052414944204E41545552412053524C' USING utf8mb3)),
    ('EDITURA16313457482646105579', CONVERT(X'45444954555241205349474D412053524C' USING utf8mb3)),
    ('EDITURA06197202817046079516', CONVERT(X'454449545552412054454F52412053524C' USING utf8mb3)),
    ('EDITURA17872000534439584194', CONVERT(X'4649534348455220494E5445524E4154494F4E414C' USING utf8mb3)),
    ('EDITURA07340946251901755243', CONVERT(X'47494C20494D504558' USING utf8mb3)),
    ('EDITURA02188674530482941127', CONVERT(X'47494D4E415349554D' USING utf8mb3)),
    ('EDITURA13497007491733159423', CONVERT(X'4D49535452414C20494E464F204D45444941' USING utf8mb3)),
    ('EDITURA13423049556618751581', CONVERT(X'4E4544494F4E' USING utf8mb3)),
    ('EDITURA17775353450281243178', CONVERT(X'4F53434152205052494E54' USING utf8mb3)),
    ('EDITURA03173988673865809632', CONVERT(X'5052454D53204C4942524558494D2053524C' USING utf8mb3)),
    ('EDITURA01932872989173489235', CONVERT(X'53432050452026204A4F5244414348452053524C20284341524D494E495329' USING utf8mb3)),
    ('EDITURA10162090629272526180', CONVERT(X'5349544B41' USING utf8mb3)),
    ('EDITURA15710173774936853395', CONVERT(X'554E495343414E2047524F555020454455434154494F4E414C20284558505245535320505542' USING utf8mb3));

CREATE TEMPORARY TABLE tmp_vm01_04_document (
    CheieSursa VARCHAR(100) NOT NULL PRIMARY KEY,
    CodFiscal VARCHAR(50) NOT NULL,
    DataSursa DATE NOT NULL,
    FurnizorSursa VARCHAR(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;
INSERT INTO tmp_vm01_04_document (CheieSursa, CodFiscal, DataSursa, FurnizorSursa) VALUES
    ('-870', 'EDITURA09442193043277290243', '2025-06-02', CONVERT(X'4544495455524120434F5256494E2044455641' USING utf8mb3)),
    ('-869', 'EDITURA09442193043277290243', '2025-06-02', CONVERT(X'4544495455524120434F5256494E2044455641' USING utf8mb3)),
    ('-868', 'EDITURA16098337847313726298', '2025-06-10', CONVERT(X'434F52494E54204C4F4749535449432053524C' USING utf8mb3)),
    ('-867', 'EDITURA16098337847313726298', '2025-06-10', CONVERT(X'434F52494E54204C4F4749535449432053524C' USING utf8mb3)),
    ('-866', 'EDITURA15953320257631899790', '2025-06-12', CONVERT(X'454449545552412045434F4E4F4D494341204449535452494255544945' USING utf8mb3)),
    ('-865', 'EDITURA07340946251901755243', '2025-06-12', CONVERT(X'47494C20494D504558' USING utf8mb3)),
    ('-864', 'EDITURA13512746905000153499', '2025-06-19', CONVERT(X'415254204B4C4554542053524C' USING utf8mb3)),
    ('-863', 'EDITURA12172584169832219354', '2025-06-25', CONVERT(X'454449545552412052414944204E41545552412053524C' USING utf8mb3)),
    ('-862', 'EDITURA15710173774936853395', '2025-06-27', CONVERT(X'554E495343414E2047524F555020454455434154494F4E414C20284558505245535320505542' USING utf8mb3)),
    ('-861', 'EDITURA15710173774936853395', '2025-06-27', CONVERT(X'554E495343414E2047524F555020454455434154494F4E414C20284558505245535320505542' USING utf8mb3)),
    ('-860', 'EDITURA16260748886847692876', '2025-06-27', CONVERT(X'45444954555241204344205052455353' USING utf8mb3)),
    ('-859', 'EDITURA02188674530482941127', '2025-06-27', CONVERT(X'47494D4E415349554D' USING utf8mb3)),
    ('-858', 'EDITURA08388377041667004959', '2025-06-27', CONVERT(X'45444954555241205052494F52' USING utf8mb3)),
    ('-857', 'EDITURA16313457482646105579', '2025-06-30', CONVERT(X'45444954555241205349474D412053524C' USING utf8mb3)),
    ('-856', 'EDITURA16313457482646105579', '2025-06-30', CONVERT(X'45444954555241205349474D412053524C' USING utf8mb3)),
    ('-855', 'EDITURA16313457482646105579', '2025-06-30', CONVERT(X'45444954555241205349474D412053524C' USING utf8mb3)),
    ('-854', 'EDITURA16313457482646105579', '2025-06-30', CONVERT(X'45444954555241205349474D412053524C' USING utf8mb3)),
    ('-853', 'EDITURA14871983105221582084', '2025-06-30', CONVERT(X'414B4144454D4F5320415254' USING utf8mb3)),
    ('-852', 'EDITURA14871983105221582084', '2025-06-30', CONVERT(X'414B4144454D4F5320415254' USING utf8mb3)),
    ('-851', 'EDITURA15064185408771005397', '2025-07-16', CONVERT(X'4544495455524120414C4C2053524C' USING utf8mb3)),
    ('-850', 'EDITURA15064185408771005397', '2025-07-16', CONVERT(X'4544495455524120414C4C2053524C' USING utf8mb3));

CREATE TEMPORARY TABLE tmp_vm01_04_tinta (
    IdNir INT UNSIGNED NOT NULL PRIMARY KEY,
    CheieSursa VARCHAR(100) NOT NULL,
    CodFiscal VARCHAR(50) NOT NULL,
    IdFactura INT UNSIGNED NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;

SELECT COUNT(*) INTO @vm01_04_edituri FROM tmp_vm01_04_editura;
SELECT COUNT(*) INTO @vm01_04_documente FROM tmp_vm01_04_document;

SET @vm01_04_gata := COALESCE(
    @vm01_04_era_deschisa = 0 AND @vm01_04_sursegasite = 1 AND @vm01_04_unitate IS NOT NULL
    AND @vm01_04_innodb = 3 AND @vm01_04_edituri = 30 AND @vm01_04_documente = 21, 0
);

-- O conexiune cu o tranzacție preexistentă rămâne în controlul operatorului.
EXECUTE IMMEDIATE IF(@vm01_04_gata = 1, 'START TRANSACTION', 'DO 0');
GET DIAGNOSTICS @vm01_04_start_eroare = NUMBER;
SET @vm01_04_pornita := @vm01_04_gata = 1 AND COALESCE(@vm01_04_start_eroare, 1) = 0;

SELECT SursaSector INTO @vm01_04_sector
FROM Unitati WHERE @vm01_04_pornita = 1 AND IdUnitate = @vm01_04_unitate AND COALESCE(Ascuns, 0) = 0
FOR UPDATE;
SET @vm01_04_gata := @vm01_04_pornita AND @vm01_04_sector IS NOT NULL;

SELECT COALESCE(MAX(CASE WHEN TRIM(p.CodPartener) REGEXP '^[0-9]{1,10}$'
                        THEN CAST(TRIM(p.CodPartener) AS UNSIGNED) END), 0)
INTO @vm01_04_last_code
FROM Parteneri p JOIN Unitati u ON u.IdUnitate = p.IdUnitate
WHERE u.SursaSector = @vm01_04_sector;

INSERT INTO Parteneri (IdUnitate, CodPartener, DenumirePartener, CodFiscal, Tip, Ascuns, Provenienta)
SELECT @vm01_04_unitate, LPAD(q.Numar, GREATEST(3, CHAR_LENGTH(q.Numar)), '0'),
       q.Denumire, q.CodFiscal, '1', 0, 'MIGRARE_VERCON'
FROM (
    SELECT e.CodFiscal, e.Denumire,
           CAST(CAST(@vm01_04_last_code + ROW_NUMBER() OVER (ORDER BY e.Denumire, e.CodFiscal) AS UNSIGNED) AS CHAR) AS Numar
    FROM tmp_vm01_04_editura e
    WHERE @vm01_04_gata = 1
      AND NOT EXISTS (SELECT 1 FROM Parteneri p WHERE p.CodFiscal = e.CodFiscal)
) q;
GET DIAGNOSTICS @vm01_04_err = NUMBER, @vm01_04_adaugate = ROW_COUNT;
SET @vm01_04_gata := @vm01_04_gata AND COALESCE(@vm01_04_err, 1) = 0;

SELECT COUNT(*) INTO @vm01_04_edituri_fara_partener
FROM tmp_vm01_04_editura e
WHERE NOT EXISTS (
    SELECT 1 FROM Parteneri p
    WHERE p.CodFiscal = e.CodFiscal AND COALESCE(p.Ascuns, 0) = 0 AND TRIM(p.Tip) = '1'
);
SET @vm01_04_gata := @vm01_04_gata AND @vm01_04_edituri_fara_partener = 0;

-- Asociază doar NIR-urile de proveniență exactă. O factură deja legată
-- la alt partener sau partajată oprește asocierea acelui NIR.
INSERT INTO tmp_vm01_04_tinta (IdNir, CheieSursa, CodFiscal, IdFactura)
SELECT n.IdIntrare, d.CheieSursa, d.CodFiscal, f.ID
FROM tmp_vm01_04_document d
JOIN VC_IdMap m ON m.SourceId = @vm01_04_source AND m.TableName = 'NIR' AND m.Kind = 'ROW' AND m.SourceKey = d.CheieSursa
JOIN VC_NIR n ON n.IdIntrare = m.TargetId AND n.SubunitId = @vm01_04_subunit
             AND n.GestiuneId = @vm01_04_gestiune AND n.ExercitiuId = @vm01_04_exercitiu
LEFT JOIN VC_NIR_FACTURI r ON r.NIR_ID = n.IdIntrare AND r.SUBUNIT_ID = n.SubunitId
                          AND r.GESTIUNE_ID = n.GestiuneId AND r.EXERCITIU_ID = n.ExercitiuId
LEFT JOIN VC_FACTURI f ON f.ID = r.FACTURA_ID
WHERE @vm01_04_gata = 1 AND n.Anulat = 0 AND COALESCE(n.Storno, 0) = 0 AND n.TipDoc = 'NIR'
  AND DATE(n.Data) = d.DataSursa
  AND (n.CodPartener = d.CodFiscal OR
       (COALESCE(TRIM(n.CodPartener), '') = '' AND COALESCE(TRIM(n.FurnizorV), '') = TRIM(d.FurnizorSursa)))
  AND (r.ID IS NULL OR f.CodPartener = d.CodFiscal OR
       (COALESCE(TRIM(f.CodPartener), '') = '' AND f.MIGRATA = 1 AND f.LOCALA = 0
        AND f.REUNITA_IN IS NULL AND f.STARE = 'MIGRATA'
        AND r.SOURCE_ID = @vm01_04_source AND r.SOURCE_KEY = d.CheieSursa
        AND NOT EXISTS (SELECT 1 FROM VC_NIR_FACTURI alt WHERE alt.FACTURA_ID = f.ID AND alt.ID <> r.ID)));
GET DIAGNOSTICS @vm01_04_err = NUMBER;
SET @vm01_04_gata := @vm01_04_gata AND COALESCE(@vm01_04_err, 1) = 0;

UPDATE VC_NIR n
JOIN tmp_vm01_04_tinta t ON t.IdNir = n.IdIntrare
JOIN tmp_vm01_04_document d ON d.CheieSursa = t.CheieSursa
SET n.CodPartener = t.CodFiscal, n.Version = n.Version + 1
WHERE @vm01_04_gata = 1 AND n.SubunitId = @vm01_04_subunit AND n.GestiuneId = @vm01_04_gestiune AND n.ExercitiuId = @vm01_04_exercitiu
  AND n.Anulat = 0 AND COALESCE(n.Storno, 0) = 0 AND n.TipDoc = 'NIR'
  AND DATE(n.Data) = d.DataSursa
  AND COALESCE(TRIM(n.FurnizorV), '') = TRIM(d.FurnizorSursa)
  AND COALESCE(TRIM(n.CodPartener), '') = '';
GET DIAGNOSTICS @vm01_04_err = NUMBER, @vm01_04_niruri = ROW_COUNT;
SET @vm01_04_gata := @vm01_04_gata AND COALESCE(@vm01_04_err, 1) = 0;

UPDATE VC_FACTURI f
JOIN tmp_vm01_04_tinta t ON t.IdFactura = f.ID
JOIN VC_NIR n ON n.IdIntrare = t.IdNir AND n.CodPartener = t.CodFiscal
JOIN VC_NIR_FACTURI r ON r.FACTURA_ID = f.ID AND r.NIR_ID = n.IdIntrare
                     AND r.SUBUNIT_ID = n.SubunitId AND r.GESTIUNE_ID = n.GestiuneId
                     AND r.EXERCITIU_ID = n.ExercitiuId
LEFT JOIN VC_NIR_FACTURI alt ON alt.FACTURA_ID = f.ID AND alt.ID <> r.ID
SET f.CodPartener = t.CodFiscal, f.VERSION = f.VERSION + 1
WHERE @vm01_04_gata = 1 AND COALESCE(TRIM(f.CodPartener), '') = '' AND f.MIGRATA = 1 AND f.LOCALA = 0
  AND f.REUNITA_IN IS NULL AND f.STARE = 'MIGRATA' AND alt.ID IS NULL
  AND r.SOURCE_ID = @vm01_04_source AND r.SOURCE_KEY = t.CheieSursa;
GET DIAGNOSTICS @vm01_04_err = NUMBER, @vm01_04_facturi = ROW_COUNT;
SET @vm01_04_gata := @vm01_04_gata AND COALESCE(@vm01_04_err, 1) = 0;

SELECT COUNT(*) INTO @vm01_04_conflicte
FROM tmp_vm01_04_tinta t
LEFT JOIN VC_NIR n ON n.IdIntrare = t.IdNir
LEFT JOIN VC_NIR_FACTURI r ON r.NIR_ID = n.IdIntrare AND r.SUBUNIT_ID = n.SubunitId
                         AND r.GESTIUNE_ID = n.GestiuneId AND r.EXERCITIU_ID = n.ExercitiuId
LEFT JOIN VC_FACTURI f ON f.ID = r.FACTURA_ID
WHERE NOT (n.CodPartener <=> t.CodFiscal)
   OR NOT (r.FACTURA_ID <=> t.IdFactura)
   OR (t.IdFactura IS NOT NULL AND NOT (f.CodPartener <=> t.CodFiscal));

SET @vm01_04_salveaza := COALESCE(@vm01_04_gata AND @vm01_04_conflicte = 0, 0);
SET @vm01_04_final := CASE
    WHEN @vm01_04_salveaza = 1 THEN 'COMMIT'
    WHEN @vm01_04_pornita = 1 THEN 'ROLLBACK'
    ELSE 'DO 0'
END;
EXECUTE IMMEDIATE @vm01_04_final;
GET DIAGNOSTICS @vm01_04_final_eroare = NUMBER;
SET @vm01_04_salveaza := @vm01_04_salveaza AND COALESCE(@vm01_04_final_eroare, 1) = 0;

SELECT CASE
           WHEN @vm01_04_era_deschisa = 1 THEN 'OPRIT. Foloseste o conexiune fara tranzactie deschisa.'
           WHEN @vm01_04_sursegasite <> 1 THEN 'OPRIT. Importul ISJ2025 nu are o amprenta unica in baza selectata.'
           WHEN @vm01_04_unitate IS NULL THEN 'OPRIT. Completeaza @vm01_04_id_unitate cu unitatea din lista.'
           WHEN @vm01_04_innodb <> 3 THEN 'OPRIT. Tabelele Parteneri, VC_NIR si VC_FACTURI trebuie sa fie InnoDB.'
           WHEN @vm01_04_edituri_fara_partener > 0 AND @vm01_04_pornita = 1 THEN
               'ANULAT. Exista edituri fara partener vizibil dupa inserare.'
           WHEN @vm01_04_salveaza = 1 THEN 'OK. Modificarile au fost salvate.'
           ELSE 'ANULAT. Verifica erorile raportate de client.'
       END AS Rezultat,
       DATABASE() AS Baza, @vm01_04_source AS SourceId, @vm01_04_unitate AS IdUnitate,
       @vm01_04_edituri AS EdituriDinSursa, IF(@vm01_04_salveaza = 1, @vm01_04_adaugate, 0) AS EdituriAdaugate,
       @vm01_04_documente AS NIRDinSursa, IF(@vm01_04_salveaza = 1, @vm01_04_niruri, 0) AS NIRLegateAcum,
       IF(@vm01_04_salveaza = 1, @vm01_04_facturi, 0) AS FacturiLegateAcum,
       (SELECT COUNT(*) FROM tmp_vm01_04_tinta) AS NIRCuTintaCompatibila;

SELECT IdUnitate, SursaSector, Detalii
FROM Unitati
WHERE @vm01_04_sursegasite = 1 AND @vm01_04_unitate IS NULL AND COALESCE(Ascuns, 0) = 0
ORDER BY SursaSector, Detalii;

SELECT d.CheieSursa AS NIRVeche, d.DataSursa AS DataNIR, e.Denumire AS Editura
FROM tmp_vm01_04_document d JOIN tmp_vm01_04_editura e ON e.CodFiscal = d.CodFiscal
LEFT JOIN tmp_vm01_04_tinta t ON t.CheieSursa = d.CheieSursa
WHERE @vm01_04_salveaza = 1 AND t.IdNir IS NULL
ORDER BY d.DataSursa, e.Denumire;

DROP TEMPORARY TABLE IF EXISTS tmp_vm01_04_tinta, tmp_vm01_04_document, tmp_vm01_04_editura;
