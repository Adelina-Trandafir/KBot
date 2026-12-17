"""The Romanian sentences shown to the operator next to each {{...}} (they are read on screen, so they carry diacritics)."""

# by the common label (slice SQ01-09)
LABELS = {
    'FILTRU': 'O condiție din WHERE (sau o bucată «AND ...») pe care programul o construiește după caz.',
    'LISTA_PARAMETRI': 'Șirul de marcatori %s pentru o listă de valori (IN (...) sau VALUES (...)).',
    'TABELA': 'Numele tabelei sau al vederii pe care lucrează interogarea.',
    'LISTA_COLOANE': 'O listă de coloane.',
    'COD_FISCAL': 'Codul fiscal curățat (fără «RO», spații și puncte), ca să se compare corect.',
    'COLOANA_CHEIE': 'Coloana după care se identifică rândul.',
    'COLOANA': 'Numele unei coloane.',
    'FOR_UPDATE': 'Blocarea rândurilor până la salvare. La o probă de citire rămâne goală.',
    'LISTA_SET': 'Perechile «coloană = valoare» de după SET.',
    'LIMITA': 'Numărul maxim de rânduri.',
    'BAZA': 'Numele bazei de date aleasă la rulare.',
    'JOIN_PRODUS': 'Legătura cu denumirea produsului.',
    'ORDINE': 'Ordinea rândurilor.',
    'FILTRU_COPIL': 'Filtrul pe copil din ADECHIT.',
    'JOIN': 'O legătură (JOIN) care se pune numai în unele cazuri.',
    'VALORI_JURNAL': 'Valorile pe care declanșatorul le scrie în jurnal.',
    'ALIAS': 'Prescurtarea (aliasul) unei tabele din aceeași interogare.',
    'FURNIZORI': 'Lista furnizorilor, câte un rând pentru fiecare cod fiscal.',
    'RECEPTII_ACTIVE': 'Condiția care lasă deoparte recepțiile șterse.',
    'LISTA_VALORI': 'Valori scrise direct în text.',
    'COLOANA_DATA': 'Coloana cu data documentului.',
    'FARA_PROIECTE': 'Condiția care lasă deoparte unitățile marcate ca proiect.',
    'OFFSET': 'Câte rânduri se sar de la început.',
    'BAZA_SURSA': 'Baza din care se copiază.',
    'BAZA_JURNAL': 'Baza în care se ține jurnalul modificărilor.',
    'LINIE_TRIMISA': 'Linia de factură trimisă la VERCON.',
    'CONT_PARTENER': 'Contul propus al partenerului (IBAN sau bancă).',
    'FROM_RECEPTII': 'Blocul FROM al arborelui de recepții.',
    'TITULAR': 'Coloana cu titularul (primitorul).',
}

# expressions that kept their own name
NAMES = {
    'COMMON_DB': 'Baza comună a serverului.',
    'number': 'Coloana cu numărul documentului.',
    'acc': 'Contul (MariaDB) pe care se lucrează.',
    'NoteC.SQL_UNITATI_SURSEI': 'Subinterogarea cu unitățile sursei de finanțare alese.',
    'NoteC.SQL_PLATI_PE_EVIDENTA': 'Numărul plăților făcute pe o evidențiere.',
    'kind': 'Felul documentului.',
    'sub': 'O subinterogare construită de program.',
    'side': 'Partea contabilă (Debit sau Credit).',
    'unit': 'Unitatea.',
    'STATEMENT_SECONDS': 'Timpul maxim de rulare al unei instrucțiuni, în secunde.',
    'LOCK_WAIT_SECONDS': 'Cât se așteaptă o blocare, în secunde.',
    'sign': 'Semnul (+1 sau -1) cu care intră cantitatea.',
}

# by the helper function called
FUNCTIONS = {
    'not_project': 'Lasă deoparte unitățile marcate ca proiect.',
    'fara_receptii_sterse': 'Lasă deoparte recepțiile șterse.',
    'relation': 'Lista furnizorilor, câte un rând pentru fiecare cod fiscal.',
    'fiscal_sql': 'Codul fiscal curățat, pentru comparare.',
    'sql': 'Codul fiscal curățat, pentru comparare.',
    'default_account_sql': 'Contul propus al partenerului.',
    '_name_join': 'Adaugă denumirea produsului.',
    '_kid': 'Filtrul pe copil din ADECHIT.',
    'sent_line_sql': 'Linia trimisă la VERCON.',
    '_values': 'Valorile scrise în jurnal.',
    '_order_by': 'Ordinea după cheia tabelei.',
    '_q': 'Numele este pus între apostroafe inverse.',
    'units_source': 'De unde se citesc unitățile (tabela potrivită bazei).',
    'receipt_supplier_sql': 'Furnizorul recepției.',
}
