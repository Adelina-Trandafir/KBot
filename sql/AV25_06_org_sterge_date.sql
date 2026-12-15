-- Slice AV25-06 (DATA, one time): empties the history of the budget versions of finantare.org in a database, so the button
-- «Finantare.Org» of Clasificatii brings every version again (initial = whole budget, rectification = influences).
--
-- NOT structure: it carries data, so the sync does NOT carry it. In the admin app choose the target «TOATE BAZELE» and run it there
-- (a database that does not have the ORG_* tables answers with an error for that base only).
-- Run it AFTER AV25_06_modificari_sursa.sql and AFTER the new server files are published.
--
-- Deleted: every row of ORG_BugetCheltuiala, ORG_BugetVenit and ORG_Buget (lines first: plain RESTRICT foreign keys).
-- NOT touched: ORG_FinantareCont (the e-mail and the password of the finantare.org account), Clasificatii, Clasificatii_Buget,
-- Clasificatii_Rectificari (what was taken with «Preia» stays).

DELETE FROM `ORG_BugetCheltuiala`;
DELETE FROM `ORG_BugetVenit`;
DELETE FROM `ORG_Buget`;
