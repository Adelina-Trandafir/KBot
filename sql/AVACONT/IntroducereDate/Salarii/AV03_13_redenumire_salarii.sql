-- =====================================================================================
-- ONE-TIME QUERY  AV03_13_redenumire_salarii        (slice AV03-13)
--
-- Run it with KBotAdmin: first page <Interogare pe SURSA>, then page <Interogari unice>, TARGET <TOATE BAZELE> (AVACONT_SURSA
-- shows as already run). NOT through a schema sync: the sync would make empty new tables and propose to DROP the old ones
-- WITH THEIR ROWS.
--
-- WHAT IT DOES, on each database: renames the five payroll tables, so that KBotAdmin shows them as their own group.
--       TZ_Salarii                ->  Salarii
--       TZ_Salarii_Stat           ->  Salarii_Stat
--       TZ_Salarii_Stat_Linii     ->  Salarii_Stat_Linii
--       TZ_SalariiEdusal          ->  Salarii_Edusal
--       TZ_SalariiEdusalLegatura  ->  Salarii_EdusalLegatura
--   The rows, the indexes, the CHECK rules and the foreign keys (also the ones of TZ_Documente and TZ_Oper) stay with their
--   table. The NAMES of the indexes and of the foreign keys keep the old text: only the tables are renamed.
--   Nothing in AVACONT_COMUN is renamed.
--
-- PUBLISH TOGETHER with the server files of the slice.
-- SAFE TO RUN AGAIN: a table already renamed is skipped (IF EXISTS). If BOTH the old and the new name exist on a database,
-- the statement fails there and nothing is overwritten.
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply them again.
-- =====================================================================================

RENAME TABLE IF EXISTS
  TZ_Salarii               TO Salarii,
  TZ_Salarii_Stat          TO Salarii_Stat,
  TZ_Salarii_Stat_Linii    TO Salarii_Stat_Linii,
  TZ_SalariiEdusal         TO Salarii_Edusal,
  TZ_SalariiEdusalLegatura TO Salarii_EdusalLegatura;
