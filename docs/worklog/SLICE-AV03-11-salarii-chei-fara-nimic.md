# SLICE-AV03-11 - cheile salariilor redenumite; «fara partener» = NULL

Data: 28.11.2026. Felia: `/slice AVAn-mm` de la operator -> AV03-11 (urmatorul numar liber al familiei de salarii;
AV03-03..09 sunt rezervate in plan), ca la AV03-01.

## Hotararile operatorului
- Nicaieri valoarea `NIMIC`: ce nu exista ramane NULL (sabloanele de salarii si de operatii).
- `TZ_SablonSalarii`: `IdArticol` -> `IDS`. FARA `IdClsf` (cerere retrasa: formele de invatamant; clasificatia se
  stabileste pe stat).
- `TZ_SablonSalariiLinie`: `IdLinie` -> `IDL`, `IdArticol` -> `IDS`, `IdParinte` -> `IDLVA` (doar la PC: linia VA
  platita); `Tip` in nicio cheie; numerele Access servesc doar la migrare, deci fara cheie unica pe ele.
- `PartDebitMod` / `PartCreditMod` dispar la salarii (partener fix sau niciunul; «XXX» exista doar la operatii diverse).
- `TZ_Salarii_Stat`: `IdArticol` -> `IDS`.
- `TZ_Salarii_Stat_Linii`: fara `IdArticol`; `IdLinie` -> `IDL`; `Fel` in nicio cheie; `IdSalariiLinieVA` -> `IDLVA`,
  cheie pe o singura coloana spre linia VA din stat, unica (un VA are cel mult un PC).
- `TZ_SalariiEdusalLegatura.IdLinie` -> `IDL`.

## Ce s-a schimbat
- NOU `sql/AVACONT/IntroducereDate/Salarii/AV03_11_salarii_chei.sql`: interogare unica (AVACONT_SURSA, apoi fiecare baza
  de unitate), redenumiri pe loc (datele raman), se poate repeta. O baza cu «XXX» intr-un sablon de salarii este refuzata
  la pasul `CK_AV03_11_FaraXXX`. `AV03_02_salarii.sql`: nota ca nu se mai ruleaza dupa AV03-11.
- Server: `sablon_salarii.py` (campuri `ids`, `idl`, `idlva`, `refva`; fara moduri de partener; partener 0 = refuzat),
  `sablon_operatii.py` (mod `null` / `OPERATIE` / `FIX`).
- K-BOT: `SablonSalariiInfo`, `ApiClient.SablonSalarii`, `SablonSalariiView` (+ `.Partners`, `.Lists`): lista de parteneri
  nu mai are «XXX»; `SablonOperatiiInfo` (constanta `Nimic` stearsa), `ApiClient.SablonOperatii`, `SablonOperatiiView`.
- AVC.Migrator: coloanele noi la sabloane si state; «XXX» intr-un sablon de salarii opreste migrarea; doua linii PC care
  platesc acelasi VA in acelasi stat opresc migrarea; baza fara forma noua este refuzata la «Verifica» cu numele
  scriptului. `AvcSql.IsNullableColumn`, `AvcSchemaKeys.SalaryScript`.
- Verificari pe care baza nu le mai face (linia de sablon a articolului din randul ANG, acelasi fel, VA sub acelasi ANG):
  migratorul le face deja; serverul statului (AV03-03) trebuie sa le faca.
- Ajutor: 0000-194.

## 29.11.2026 - fara reguli pe luna si zecimale; urmarea rularii
- Operatorul: se folosesc si luni fictive. `AVC.Migrator` nu mai refuza luna in afara 1..12 (ramane cerinta ca textul
  Access sa fie «numar/an», fiindca tinta tine doua numere). NOU `AV03_11c_fara_reguli_luna_zecimale.sql` (sterge
  `CK_TZ_Salarii_Luna` si `CK_TZ_Salarii_Zecimale`), nerulat. Build migrator 0/0.
- `AV03_11_salarii_chei` a rulat pe toate bazele (27/27 in istoric), dupa o sincronizare oprita la primul index (scrisa
  din «Interogare pe SURSA»: stersese doar legaturi si indecsi). Dumpul `000_DEMO` din 29.11, 12:05: coloanele,
  indecsii si legaturile din zona salariilor sunt identice cu `AVACONT_SURSA`; tabelele sunt goale.
- Regulile `CHECK` lipsesc din unitati (sincronizarea nu le duce); operatorul: nu sunt necesare acum.

## Verificare
- `dotnet build` `AVC.Migrator`: 0 erori, 0 avertismente. `KBot.App` (iesire in alt folder, aplicatia fiind pornita):
  0 erori, 0 avertismente.
- Cele doua fisiere Python: doar verificare de sintaxa.
- Scriptul SQL, serverul, ferestrele si migratorul NU au fost rulate.

## Neverificat / deschis
- Scriptul, serverul si programul trebuie puse impreuna (cele vechi nu merg pe forma noua si invers).
- `IDLVA` din SABLON nu are cheie unica (hotararea de unicitate a fost data pentru stat). Doua PC pe acelasi VA in
  sablon ar fi refuzate abia la salvarea unui stat.
- `UK_TZ_Salarii_Stat_Articol` si `UK_TZ_Salarii_Stat_Linii_Sablon` (un articol o data pe stat, o linie de sablon o data
  pe rand ANG) sunt inca in baza, desi pe 26.11.2026 operatorul a cerut ca schema sa primeasca repetarile; neatinse.
- Nimic salvat in git.
