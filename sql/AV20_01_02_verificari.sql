-- AV20-01: READ ONLY checks, by hand (HeidiSQL), with a unit database selected, AFTER sql/AV20_01_01_persoane.sql.
-- Nothing is written.

-- What the run made.
SELECT (SELECT COUNT(*) FROM Persoane) AS persoane,
       (SELECT COUNT(*) FROM Parteneri WHERE IdOm IS NOT NULL) AS parteneri_legati,
       (SELECT COUNT(*) FROM Parteneri_Conturi WHERE IdOm IS NOT NULL) AS conturi_pe_persoana,
       (SELECT COUNT(*) FROM Parteneri_Conturi WHERE IdOm IS NOT NULL AND Implicit <> 0) AS implicite_pe_persoana;

-- P9: the partners that look like persons and have no person: Tip 3 (a scholarship beneficiary), or a code of 13 digits.
-- A 13-digit code left here is not a valid CNP, or every partner of that CNP has an empty name.
SELECT P.IdPartener, P.IdUnitate, P.CodPartener, P.DenumirePartener, P.CodFiscal, P.Tip
  FROM Parteneri P
 WHERE P.IdOm IS NULL
   AND (TRIM(COALESCE(P.Tip, '')) = '3'
        OR REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[[:space:]]', '') REGEXP '^[0-9]{13}$')
 ORDER BY P.IdUnitate, P.CodPartener;

-- The persons several partner codes point at (the doubles brought from Access), with the names of the codes.
SELECT O.IdOm, O.CNP, O.Nume, COUNT(*) AS coduri,
       GROUP_CONCAT(CONCAT(P.CodPartener, ' «', COALESCE(P.DenumirePartener, ''), '» Tip ', COALESCE(P.Tip, ''))
                    ORDER BY P.IdPartener SEPARATOR '; ') AS parteneri
  FROM Persoane O
  JOIN Parteneri P ON P.IdOm = O.IdOm
 GROUP BY O.IdOm, O.CNP, O.Nume
HAVING COUNT(*) > 1
 ORDER BY O.Nume;

-- The persons with several accounts and no «implicit» one (the operator chooses).
SELECT O.IdOm, O.CNP, O.Nume, COUNT(*) AS conturi
  FROM Parteneri_Conturi c
  JOIN Persoane O ON O.IdOm = c.IdOm
 GROUP BY O.IdOm, O.CNP, O.Nume
HAVING COUNT(*) > 1 AND MAX(c.Implicit) = 0;
