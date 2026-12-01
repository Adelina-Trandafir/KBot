# KBOT STATUS - JRN0 / JRN1 (jurnal de operatii si recuperare)

Plan: [PLAN_JRN0_JURNAL_OPERATII](../../PLANS/PLAN_JRN0_JURNAL_OPERATII.md).

| Subfelie | Ce | Stare |
|---|---|---|
| JRN0-01 | [Planul](../SLICE-JRN0-01-jurnal-operatii.md): jurnalul randurilor (triggere generate + verificare automata), jurnalul operatiilor, legarea verificarii de sincronizare / provizionare / copii, recuperare si curatare din KBotAdmin | Plan scris 29.11.2026 |
| JRN1-01 | [Etapa 1](../SLICE-JRN1-01-triggere-jurnal-randuri.md): `AVACONT_JURNAL` + `JRN_Rows` + `JRN_Triggers`, generatorul si verificarea triggerelor, comenzile din KBotAdmin > Comenzi | GATA pe cod 29.11.2026; instalat pe `000_DEMO` si probat de operator cu SQL de mana (adaugare / modificare / stergere / cascada / fara fisiere: corecte); ramas: dubluri in cascada, operatiile din aplicatie, timpul la FOREXE |
| JRN1-02 | [Etapa 2](../SLICE-JRN1-02-jurnal-operatii.md): `JRN_Operations`, hook-urile Flask, marcarea conexiunilor, comenzile KBotAdmin care scriu | GATA pe cod 29.11.2026 (`py_compile` curat); SQL nerulat, server nepublicat |

## Open threads

- Etapa 0 (jurnalul binar): FACUTA de operator 30.11.2026, verificata (`log_bin` ON, `binlog_format` ROW, `expire_logs_days` 30, `log_bin_trust_function_creators` ON; fisier `/etc/mysql/mariadb.conf.d/99-kbot-binlog.cnf`, MariaDB 10.11.14).
- Pana la etapa 3: dupa o sincronizare de schema pe o baza cu jurnal, «Jurnal - triggere (aplica)» de mana.
- Etapele 3 (legarea verificarii + migratoare), 4 (recuperare), 5 (curatare): fara numar de subfelie.
