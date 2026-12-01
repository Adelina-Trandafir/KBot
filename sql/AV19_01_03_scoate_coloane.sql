-- =====================================================================================
-- ONE-TIME QUERY  AV19_01_03_scoate_coloane        (slice AV19-01)
--
-- Run it AFTER the new server files are published, and only when EVERY database has run AV19_01_02 (KBotAdmin, page
-- <Interogari unice>, name `AV19_01_03_scoate_coloane`; the target is the database chosen in the tree or <TOATE
-- BAZELE>). It runs on AVACONT_SURSA first, then on the target. Until then the old columns may stay: the new server
-- does not read them. Dropping them on one database drops them on AVACONT_SURSA too, and the schema sync of a database
-- not done yet then offers to drop its columns WITHOUT this check.
--
-- BEFORE it: AV19_01_01 (structure + sync), AV19_01_02 (the accounts moved) and the publish of the server.
-- Do NOT carry this change to the units with a destructive schema sync: this query checks the data first.
--
-- WHAT IT DOES: checks that every account still written in the old columns is in Parteneri_Conturi, then drops
-- Parteneri.ContIBAN, Parteneri.Banca and Parteneri_Angajamente_Indicatori.ContBancar. Parteneri_Coduri is not touched.
--
-- WHEN IT STOPS: the error <Duplicate entry '...'> names an account that is only in an old column (written between
-- AV19_01_02 and the publish, or removed in K-BOT since). Nothing is dropped on that database. If the account must be
-- kept, run the text of AV19_01_02 by hand on that database; if it was removed on purpose, empty the old column of
-- that row; then run this query again.
--
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply them at once: a
-- trigger made before this query still names the dropped columns and every write on those tables fails until then.
-- =====================================================================================

DROP TEMPORARY TABLE IF EXISTS av19_stop;

CREATE TEMPORARY TABLE av19_stop (Motiv varchar(180) NOT NULL PRIMARY KEY) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Cont nemutat de la partener ', P.IdPartener, ': ', P.ContIBAN), 180)
  FROM Parteneri P
  CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE UPPER(REGEXP_REPLACE(COALESCE(P.ContIBAN, ''), '[[:space:]]', '')) <> ''
   AND NOT EXISTS (
         SELECT 1 FROM Parteneri_Conturi c
          WHERE c.IBAN = UPPER(REGEXP_REPLACE(P.ContIBAN, '[[:space:]]', ''))
            AND (c.IdPartener = P.IdPartener
                 OR (TRIM(COALESCE(P.Tip, '')) <> '2'
                     AND c.CodFiscal = (CASE WHEN UPPER(REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[^A-Za-z0-9]', '')) REGEXP '^RO[0-9]'
                                             THEN SUBSTRING(UPPER(REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[^A-Za-z0-9]', '')), 3)
                                             ELSE UPPER(REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[^A-Za-z0-9]', '')) END))))
 ORDER BY P.IdPartener, d.n;

INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Cont nemutat de la indicator ', I.IdLegInd, ': ', I.ContBancar), 180)
  FROM Parteneri_Angajamente_Indicatori I
  LEFT JOIN Parteneri_Conturi c ON c.IdCont = I.IdCont
 CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE UPPER(REGEXP_REPLACE(COALESCE(I.ContBancar, ''), '[[:space:]]', '')) <> ''
   AND (c.IdCont IS NULL OR c.IBAN <> UPPER(REGEXP_REPLACE(I.ContBancar, '[[:space:]]', '')))
 ORDER BY I.IdLegInd, d.n;

DROP TEMPORARY TABLE av19_stop;

ALTER TABLE Parteneri DROP COLUMN IF EXISTS ContIBAN, DROP COLUMN IF EXISTS Banca;

ALTER TABLE Parteneri_Angajamente_Indicatori DROP COLUMN IF EXISTS ContBancar;
