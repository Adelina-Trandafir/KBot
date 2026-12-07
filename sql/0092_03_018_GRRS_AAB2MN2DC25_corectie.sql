-- SLICE-0092-03: one-time data correction. Run ONLY on database 018_GRRS (KBotAdmin).
-- Angajament AAB2MN2DC25: three reservations were computed from 0 instead of the previous value,
-- and revision 31 (IDREV 339) was saved with those figures.
-- Rows are changed in place. Every UPDATE also checks the wrong value it expects to find, so a row
-- that is already right (or was changed since 07.12.2026) is left alone and a second run does nothing.
-- Expected: 1 row changed by each UPDATE.

-- History rows (previous value, increase)
UPDATE FX_Istoric SET Val_Rezervare_Ant = 75800.98, Val_Rezervare_Dif = 1201.44
 WHERE ID = 6346 AND CodAngajament = 'AAB2MN2DC25' AND CodIndicator = 'AA2'
   AND ABS(Val_Rezervare_Ant) < 0.005 AND ABS(Val_Rezervare_Dif - 77002.42) < 0.005;

UPDATE FX_Istoric SET Val_Rezervare_Ant = 369, Val_Rezervare_Dif = 548
 WHERE ID = 6353 AND CodAngajament = 'AAB2MN2DC25' AND CodIndicator = 'AA4'
   AND ABS(Val_Rezervare_Ant) < 0.005 AND ABS(Val_Rezervare_Dif - 917) < 0.005;

UPDATE FX_Istoric SET Val_Rezervare_Ant = 77002.42, Val_Rezervare_Dif = 14329.22
 WHERE ID = 6434 AND CodAngajament = 'AAB2MN2DC25' AND CodIndicator = 'AA2'
   AND ABS(Val_Rezervare_Ant) < 0.005 AND ABS(Val_Rezervare_Dif - 91331.64) < 0.005;

-- Reservations
UPDATE FX_Rezervari SET R_Anterioara = 75800.98, R_Valoare = 1201.44
 WHERE IDRZ = 888 AND IDH = 6346 AND CodAngajament = 'AAB2MN2DC25'
   AND ABS(R_Anterioara) < 0.005 AND ABS(R_Valoare - 77002.42) < 0.005;

UPDATE FX_Rezervari SET R_Anterioara = 369, R_Valoare = 548
 WHERE IDRZ = 890 AND IDH = 6353 AND CodAngajament = 'AAB2MN2DC25'
   AND ABS(R_Anterioara) < 0.005 AND ABS(R_Valoare - 917) < 0.005;

UPDATE FX_Rezervari SET R_Anterioara = 77002.42, R_Valoare = 14329.22
 WHERE IDRZ = 908 AND IDH = 6434 AND CodAngajament = 'AAB2MN2DC25'
   AND ABS(R_Anterioara) < 0.005 AND ABS(R_Valoare - 91331.64) < 0.005;

-- Revision 31 (IDREV 339), section A
UPDATE FX_DDF_REV_SA SET ValCur = 1201.44, ValTot = 77002.42
 WHERE IdSecA = 435 AND IDREV = 339 AND CodIndicator = 'AA2'
   AND ABS(ValCur - 77002.42) < 0.005 AND ABS(ValTot - 152803.40) < 0.005;

UPDATE FX_DDF_REV_SA SET ValCur = 548, ValTot = 917
 WHERE IdSecA = 434 AND IDREV = 339 AND CodIndicator = 'AA4'
   AND ABS(ValCur - 917) < 0.005 AND ABS(ValTot - 1286) < 0.005;

-- Revision 31 (IDREV 339), section B
UPDATE FX_DDF_REV_SB SET Inf1 = 1201.44, CA_Curent = 77002.42, Inf2 = 1201.44, CB_Curent = 77002.42
 WHERE IdSecB = 435 AND IDREV = 339 AND CodIndicator = 'AA2'
   AND ABS(Inf1 - 77002.42) < 0.005 AND ABS(CA_Curent - 152803.40) < 0.005;

UPDATE FX_DDF_REV_SB SET Inf1 = 548, CA_Curent = 917, Inf2 = 548, CB_Curent = 917
 WHERE IdSecB = 434 AND IDREV = 339 AND CodIndicator = 'AA4'
   AND ABS(Inf1 - 917) < 0.005 AND ABS(CA_Curent - 1286) < 0.005;

-- Check: a revision saved after 31 on this DDF would carry the wrong figures too.
-- Expected: no rows. If there are rows, do not trust their AA2 values.
SELECT R.IDREV, R.NumarRev, R.DataRev, A.CodIndicator, A.ValPrec, A.ValCur, A.ValTot
  FROM FX_DDF_REV R JOIN FX_DDF_REV_SA A ON A.IDREV = R.IDREV
 WHERE R.IDDF = 44 AND R.NumarRev > 31;
