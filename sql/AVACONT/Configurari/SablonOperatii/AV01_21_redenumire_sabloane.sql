-- =====================================================================================
-- ONE-TIME QUERY  AV01_21_redenumire_sabloane        (slice AV01-21)
--
-- Run it with KBotAdmin: first page <Interogare pe SURSA>, then page <Interogari unice>, TARGET <TOATE BAZELE> (AVACONT_SURSA
-- shows as already run). NOT through a schema sync: the sync would make empty new tables and propose to DROP the old ones
-- WITH THEIR ROWS.
--
-- WHAT IT DOES, on each database: renames the four template tables, so that KBotAdmin shows them as their own group.
--       TZ_SablonOperatii       ->  Sablon_Operatii
--       TZ_SablonOperatiiLinie  ->  Sablon_OperatiiLinie
--       TZ_SablonSalarii        ->  Sablon_Salarii
--       TZ_SablonSalariiLinie   ->  Sablon_SalariiLinie
--   The rows, the indexes and the foreign keys (also the ones of TZ_Oper) stay with their table. The NAMES of the indexes and
--   of the foreign keys keep the old text: only the tables are renamed.
--
-- PUBLISH TOGETHER with the server files of the slice.
-- SAFE TO RUN AGAIN: a table already renamed is skipped (IF EXISTS). If BOTH the old and the new name exist on a database,
-- the statement fails there and nothing is overwritten.
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply them again.
-- =====================================================================================

RENAME TABLE IF EXISTS
  TZ_SablonOperatii      TO Sablon_Operatii,
  TZ_SablonOperatiiLinie TO Sablon_OperatiiLinie,
  TZ_SablonSalarii       TO Sablon_Salarii,
  TZ_SablonSalariiLinie  TO Sablon_SalariiLinie;
