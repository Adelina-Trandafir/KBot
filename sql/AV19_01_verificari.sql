-- AV19-01: READ ONLY checks, by hand (HeidiSQL), with a unit database selected. Nothing is written.

-- BEFORE AV19_01_02: how many accounts the old columns hold.
SELECT (SELECT COUNT(*) FROM Parteneri WHERE TRIM(COALESCE(ContIBAN, '')) <> '') AS parteneri_cu_cont,
       (SELECT COUNT(*) FROM Parteneri_Angajamente_Indicatori WHERE TRIM(COALESCE(ContBancar, '')) <> '') AS indicatori_cu_cont;

-- BEFORE AV19_01_02: the values that are not IBANs (the one-time query stops on them).
SELECT 'partener' AS sursa, IdPartener AS id, DenumirePartener AS nume, ContIBAN AS cont
  FROM Parteneri
 WHERE UPPER(REGEXP_REPLACE(COALESCE(ContIBAN, ''), '[[:space:]]', '')) <> ''
   AND UPPER(REGEXP_REPLACE(ContIBAN, '[[:space:]]', '')) NOT REGEXP '^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$'
UNION ALL
SELECT 'indicator', I.IdLegInd, L.CodFiscal, I.ContBancar
  FROM Parteneri_Angajamente_Indicatori I JOIN Parteneri_Angajamente L ON L.IdLegAng = I.IdLegAng
 WHERE UPPER(REGEXP_REPLACE(COALESCE(I.ContBancar, ''), '[[:space:]]', '')) <> ''
   AND UPPER(REGEXP_REPLACE(I.ContBancar, '[[:space:]]', '')) NOT REGEXP '^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$';

-- AFTER AV19_01_02: what the new table holds.
SELECT COUNT(*) AS conturi,
       SUM(CodFiscal IS NOT NULL) AS pe_cod_fiscal,
       SUM(IdPartener IS NOT NULL) AS pe_partener,
       SUM(Implicit <> 0) AS implicite,
       (SELECT COUNT(*) FROM Parteneri_Angajamente_Indicatori WHERE IdCont IS NOT NULL) AS indicatori_legati
  FROM Parteneri_Conturi;

-- AFTER AV19_01_02: the owners with several accounts and no <implicit> one (the operator chooses).
SELECT COALESCE(CodFiscal, CONCAT('partener ', IdPartener)) AS titular, COUNT(*) AS conturi
  FROM Parteneri_Conturi
 GROUP BY CodFiscal, IdPartener
HAVING COUNT(*) > 1 AND MAX(Implicit) = 0;
