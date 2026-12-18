"""SLICE-AD23-08: the rows the balance formula (calculations.calculate, untouched) needs, read with a handful of statements
instead of every table of the subunit.

A child's balance depends only on that child's own rows (attendance, payments, refunds, and the receipts and other documents of
those payments) and on the small group / month / educator tables, which are read whole. Same rows, same order as repo.data().

    balance_data(repo, [child_row], child_row['IDG'])   one child (the rows of its group are read, the formula gets only the child)
    balance_data(repo, group_children, group_id)         one group
    balance_data(repo, all_children)                     every group: the five tables the formula uses, whole
"""
from .domain import SCHEMA

_SQL_GRUPE = 'SELECT * FROM AD_Grupe WHERE SubunitId=%s ORDER BY IDG'
_SQL_LUNAD = 'SELECT * FROM AD_LunaD WHERE SubunitId=%s ORDER BY IDL'
_SQL_EDUCATORI = 'SELECT * FROM AD_Grupe_Educator WHERE SubunitId=%s ORDER BY IDGE'
_SQL_PREZENTA = ('SELECT * FROM AD_Prezenta WHERE SubunitId=%s AND IDP IN '
                 '(SELECT IDP FROM AD_Platitori WHERE SubunitId=%s AND IDG=%s) ORDER BY IDZ')
_SQL_PLATI = ('SELECT * FROM AD_Plati WHERE SubunitId=%s AND (IDP IN (SELECT IDP FROM AD_Platitori WHERE SubunitId=%s AND IDG=%s) '
              'OR IDZ IN (SELECT IDZ FROM AD_Prezenta WHERE SubunitId=%s AND IDP IN '
              '(SELECT IDP FROM AD_Platitori WHERE SubunitId=%s AND IDG=%s))) ORDER BY IDPL')
_SQL_RETUR = ('SELECT * FROM AD_Retur WHERE SubunitId=%s AND (IDP IN (SELECT IDP FROM AD_Platitori WHERE SubunitId=%s AND IDG=%s) '
              'OR IDZ IN (SELECT IDZ FROM AD_Prezenta WHERE SubunitId=%s AND IDP IN '
              '(SELECT IDP FROM AD_Platitori WHERE SubunitId=%s AND IDG=%s))) ORDER BY IDR')
_SQL_CHITANTE = ('SELECT * FROM AD_Chitante WHERE SubunitId=%s AND IDPL IN (SELECT IDPL FROM AD_Plati WHERE SubunitId=%s AND '
                 '(IDP IN (SELECT IDP FROM AD_Platitori WHERE SubunitId=%s AND IDG=%s) '
                 'OR IDZ IN (SELECT IDZ FROM AD_Prezenta WHERE SubunitId=%s AND IDP IN '
                 '(SELECT IDP FROM AD_Platitori WHERE SubunitId=%s AND IDG=%s)))) ORDER BY IDC')
_SQL_ALTEDOC = ('SELECT * FROM AD_AlteDoc WHERE SubunitId=%s AND IDPL IN (SELECT IDPL FROM AD_Plati WHERE SubunitId=%s AND '
                '(IDP IN (SELECT IDP FROM AD_Platitori WHERE SubunitId=%s AND IDG=%s) '
                'OR IDZ IN (SELECT IDZ FROM AD_Prezenta WHERE SubunitId=%s AND IDP IN '
                '(SELECT IDP FROM AD_Platitori WHERE SubunitId=%s AND IDG=%s)))) ORDER BY IDA')


# the same five tables, the whole subunit (children of several groups)
_SQL_PREZENTA_ALL = 'SELECT * FROM AD_Prezenta WHERE SubunitId=%s ORDER BY IDZ'
_SQL_PLATI_ALL = 'SELECT * FROM AD_Plati WHERE SubunitId=%s ORDER BY IDPL'
_SQL_RETUR_ALL = 'SELECT * FROM AD_Retur WHERE SubunitId=%s ORDER BY IDR'
_SQL_CHITANTE_ALL = 'SELECT * FROM AD_Chitante WHERE SubunitId=%s ORDER BY IDC'
_SQL_ALTEDOC_ALL = 'SELECT * FROM AD_AlteDoc WHERE SubunitId=%s ORDER BY IDA'


def balance_data(repo, pending_rows, group_id=None):
    sub = repo.scope()
    data = {table: [] for table in SCHEMA}
    data['Grupe'] = repo.query(_SQL_GRUPE, (sub,))
    data['LunaD'] = repo.query(_SQL_LUNAD, (sub,))
    data['Grupe_Educator'] = repo.query(_SQL_EDUCATORI, (sub,))
    data['Platitori'] = pending_rows
    if group_id is None:
        data['Prezenta'] = repo.query(_SQL_PREZENTA_ALL, (sub,))
        data['Plati'] = repo.query(_SQL_PLATI_ALL, (sub,))
        data['Retur'] = repo.query(_SQL_RETUR_ALL, (sub,))
        data['Chitante'] = repo.query(_SQL_CHITANTE_ALL, (sub,))
        data['AlteDoc'] = repo.query(_SQL_ALTEDOC_ALL, (sub,))
    else:
        group = (sub, group_id)
        payments_of = (sub, *group, sub, *group)   # the children of the group by IDP, or the attendance of those children by IDZ
        data['Prezenta'] = repo.query(_SQL_PREZENTA, (sub, *group))
        data['Plati'] = repo.query(_SQL_PLATI, payments_of)
        data['Retur'] = repo.query(_SQL_RETUR, payments_of)
        data['Chitante'] = repo.query(_SQL_CHITANTE, (sub, *payments_of))
        data['AlteDoc'] = repo.query(_SQL_ALTEDOC, (sub, *payments_of))
    selected = {row['IDP'] for row in pending_rows}
    data['CarriedBalances'] = [row for row in repo.carried_balances() if row['IDP'] in selected]
    return data
