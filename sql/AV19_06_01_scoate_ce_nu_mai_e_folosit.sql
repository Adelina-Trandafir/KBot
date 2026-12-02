-- =====================================================================================
-- ONE-TIME QUERY  AV19_06_01_scoate_ce_nu_mai_e_folosit        (slice AV19-06)
--
-- NOT run by hand: KBotAdmin, page <Interogari unice>, name `AV19_06_01_scoate_ce_nu_mai_e_folosit`, <Vezi (nu executa)> and
-- then <Executa>. THE TARGET is the database chosen in the tree on the left: one database or <TOATE BAZELE>. The server
-- runs it on AVACONT_SURSA first, then on the target (table names are NOT qualified).
--
-- BEFORE it: sql/AV19_05_05_furnizori_complet.sql on EVERY database (it moves the accounts the old columns held) and the
-- publish of the AV19-05 server and client. Do NOT carry this change to the units with a destructive schema sync: this
-- query checks the data first. Dropping on one database drops on AVACONT_SURSA too, so run it on <TOATE BAZELE>.
--
-- WHAT IT DOES: checks that every account still written in the old columns is in Parteneri_Conturi (at the partner's supplier
-- or, for a partner without a supplier, at the partner itself), then drops
--   * Parteneri.ContIBAN and Parteneri.Banca,
--   * Parteneri_Angajamente_Indicatori.ContBancar,
--   * the table EF_FurnizorPartener (the accounting code of a supplier is not remembered any more, plan H9).
-- NOT dropped: Parteneri_Coduri (not read or written any more, but it holds data: it goes when the operator says so),
-- Parteneri_Angajamente.CodFiscal (stays as a column) and the two ..._FaraFurnizor tables (the links saved by AV19_05_05).
--
-- WHEN IT STOPS: the error <Duplicate entry '...'> names an account that is only in an old column. Nothing is dropped on
-- that database. Run AV19_05_05 again (it moves what is still missing) or empty the old column of that row, then run this
-- query again.
--
-- AFTER IT: on the databases that have the journal triggers, KBotAdmin <Triggere>: apply them at once, a trigger made
-- before this query still names the dropped columns and every write on those tables fails until then.
-- =====================================================================================

DROP TEMPORARY TABLE IF EXISTS av19_stop;

CREATE TEMPORARY TABLE av19_stop (Motiv varchar(180) NOT NULL PRIMARY KEY) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- Each bad row is inserted twice, so the first one raises <Duplicate entry> with its description.
INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Cont nemutat de la partener ', P.IdPartener, ': ', P.ContIBAN), 180)
  FROM Parteneri P
 CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE UPPER(REGEXP_REPLACE(COALESCE(P.ContIBAN, ''), '[[:space:]]', '')) <> ''
   AND NOT EXISTS (
         SELECT 1 FROM Parteneri_Conturi c
          WHERE c.IBAN = UPPER(REGEXP_REPLACE(P.ContIBAN, '[[:space:]]', ''))
            AND ((P.IdFurnizor IS NOT NULL AND c.IdFurnizor = P.IdFurnizor) OR c.IdPartener = P.IdPartener))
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

DROP TABLE IF EXISTS EF_FurnizorPartener;
