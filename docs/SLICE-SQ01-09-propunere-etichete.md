# Etichetele marcatorilor SQL

SLICE-SQ01-09 · stare finală (17-18.12.2026). Etichetele sunt în catalogul SQL (`sql.parts[].placeholder`); ce pune programul în locul fiecăreia
vezi în [SQL_INLOCUIRI.md](SQL_INLOCUIRI.md). Marcatorii `{{TABLE:Nume}}` din rapoartele VERCON rămân cum sunt.

O etichetă comună înlocuiește mai multe expresii Python care produc același lucru (29 de etichete în loc de 316 expresii; 56 de expresii rămân
cu numele lor). Când o interogare are aceeași etichetă peste expresii diferite, a doua devine `_2`, a treia `_3`.

- **Grupa A:** același cod sau același rezultat; contează doar numele variabilei sau argumentul.
- **Grupa B:** același rol în SQL, conținutul diferă de la un apel la altul.

| Etichetă | Grupa | Ce este |
|---|---|---|
| `{{LISTA_PARAMETRI}}` | A | un șir de `%s` (pentru `IN (...)` sau `VALUES (...)`) |
| `{{COD_FISCAL}}` | A | codul fiscal normalizat al unei coloane |
| `{{FOR_UPDATE}}` | A | blocarea rândurilor, când e cerută |
| `{{LIMITA}}` | A | numărul din `LIMIT` |
| `{{OFFSET}}` | A | numărul din `OFFSET` |
| `{{JOIN_PRODUS}}` | A | legătura cu produsul |
| `{{FILTRU_COPIL}}` | A | filtrul pe copil din ADECHIT |
| `{{VALORI_JURNAL}}` | A | valorile scrise de declanșator în jurnal |
| `{{FURNIZORI}}` | A | relația furnizorilor (un rând pe cod fiscal) |
| `{{RECEPTII_ACTIVE}}` | A | exclude recepțiile șterse |
| `{{FARA_PROIECTE}}` | A | exclude unitățile marcate ca proiect |
| `{{BAZA_SURSA}}` | A | baza din care se copiază |
| `{{BAZA_JURNAL}}` | A | schema de jurnal |
| `{{LINIE_TRIMISA}}` | A | linia de factură trimisă la VERCON |
| `{{CONT_PARTENER}}` | A | contul propus al partenerului (IBAN sau bancă) |
| `{{FROM_RECEPTII}}` | A | blocul `FROM` al arborelui de recepții |
| `{{FILTRU}}` | B | o condiție din `WHERE` (sau bucata `AND ...`) |
| `{{TABELA}}` | B | numele unei tabele sau al unei vederi |
| `{{LISTA_COLOANE}}` | B | o listă de coloane |
| `{{COLOANA_CHEIE}}` | B | coloana de identificare |
| `{{COLOANA}}` | B | numele unei coloane |
| `{{COLOANA_DATA}}` | B | coloana de dată a documentului |
| `{{LISTA_SET}}` | B | perechile `coloană = valoare` de după `SET` |
| `{{LISTA_VALORI}}` | B | valori scrise direct în text (nu prin `%s`) |
| `{{BAZA}}` | B | numele bazei de date ales la rulare |
| `{{ORDINE}}` | B | sortarea (`ORDER BY` sau sensul ei) |
| `{{JOIN}}` | B | o legătură `JOIN` opțională |
| `{{ALIAS}}` | B | aliasul unei tabele |
| `{{TITULAR}}` | B | coloana cu titularul |

Rămân cu numele actual expresiile care produc ceva ce nu mai produce alta (de ex. `COMMON_DB`, `_ACTIVE`, `_LEVEL`, `_NET_BON_VALUE`,
`NoteC.SQL_UNITATI_SURSEI`).

## De știut

- `people` și `attendance` din `routes/adechit/repository.py` arată ca liste, dar sunt subinterogări.
- `listed` din `routes/vercon/depreciation_source.py` scrie numerele direct în text, nu prin `%s`.
- `extra`, `source` și `names` produc lucruri diferite în fișiere diferite; etichetele lor se dau pe fișier.
