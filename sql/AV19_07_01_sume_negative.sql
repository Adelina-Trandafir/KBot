-- =====================================================================================
-- ONE-TIME QUERY  AV19_07_01_sume_negative        (slice AV19-07)
--
-- NOT run by hand: KBotAdmin, page <Interogari unice>, name `AV19_07_01_sume_negative`, <Vezi (nu executa)> and then
-- <Executa>. THE TARGET is the database chosen in the tree on the left: one database or <TOATE BAZELE>. The server runs it
-- on AVACONT_SURSA first, then on the target (table names are NOT qualified).
--
-- WHAT IT DOES: the opening balances and the turnovers of the accounts and of the partners may be negative (plan H15, H21):
-- the two checks that refused it are dropped. Nothing else is changed. Run it together with the publish of the server
-- (routes/avacont/configurari/plan_cont/solduri.py) and of the client that accepts the minus sign.
-- SAFE TO RUN AGAIN.
-- =====================================================================================

ALTER TABLE TZ_Solduri_Conturi DROP CONSTRAINT IF EXISTS `CK_TZ_Solduri_Conturi_Pozitiv`;

ALTER TABLE TZ_Solduri_Parteneri DROP CONSTRAINT IF EXISTS `CK_TZ_Solduri_Parteneri_Pozitiv`;
