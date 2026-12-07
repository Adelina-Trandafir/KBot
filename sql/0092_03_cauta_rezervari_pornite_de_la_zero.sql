-- SLICE-0092-03: read only. Reservations that start from 0 although the same indicator already
-- had a reservation with a value (the fault fixed in prelucrare_pasi.py). Run on a unit database.
SELECT z.CodAngajament, z.CodIndicator, z.DataRezervare, z.IDRZ, z.IDH, z.R_Valoare AS marire_scrisa,
       z.R_Definitiva, p.R_Definitiva AS anterioara_corecta,
       ROUND(z.R_Definitiva - p.R_Definitiva, 2) AS marire_corecta, z.IDREV
  FROM FX_Rezervari z
  JOIN FX_Rezervari p ON p.IDRZ = (
         SELECT q.IDRZ FROM FX_Rezervari q
          WHERE q.CodAI = z.CodAI AND q.IDH IS NOT NULL
            AND (q.DataRezervare < z.DataRezervare
                 OR (q.DataRezervare = z.DataRezervare AND q.IDH < z.IDH))
          ORDER BY q.DataRezervare DESC, q.IDH DESC LIMIT 1)
 WHERE z.EInitiala = 0 AND z.IDH IS NOT NULL
   AND ABS(COALESCE(z.R_Anterioara, 0)) < 0.005
   AND ABS(COALESCE(p.R_Definitiva, 0)) > 0.005
 ORDER BY z.CodAngajament, z.CodIndicator, z.DataRezervare, z.IDH;
