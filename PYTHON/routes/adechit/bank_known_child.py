"""SLICE-AD23-03: the child already known for the payer of one bank receipt (manual association window).

Same rule as the automatic preview (`bank_preview.preview`): the receipt's fiscal code AND account must match
exactly one ACTIVE payer of one child, counted across ALL subunits of the unit (a parent account shared by two
children or two schools never picks one silently), and that child must be in the subunit being worked.
Read only; the answer is a suggestion the window may take, the operator still saves.
"""
from flask import request

from .domain import require
from .bank_preview import fiscal, account


def known_child(repo, extract_id):
    sources = repo.query('SELECT e.platitor_cui, e.platitor_iban FROM FX_Extrase e WHERE e.IDFXE=%s', (extract_id,))
    require(len(sources) == 1, 'NOT_FOUND', 'Extrasul nu mai există.', 404)
    key = (fiscal(sources[0]['platitor_cui']), account(sources[0]['platitor_iban']))
    if not all(key):
        return {'child': None}
    matches = set()
    for row in repo.query('SELECT p.IDP,p.SubunitId,p.CUI,p.Cont FROM AD_Platitori_sub p '
                          'JOIN AD_Platitori c ON c.IDP=p.IDP AND c.SubunitId=p.SubunitId '
                          'JOIN AD_Subunits s ON s.SubunitId=p.SubunitId '
                          'WHERE p.Activ<>0 AND s.Active<>0 AND COALESCE(c.Plecat,0)=0'):
        if (fiscal(row['CUI']), account(row['Cont'])) == key:
            matches.add((row['SubunitId'], row['IDP']))
    if len(matches) != 1:
        return {'child': None}
    subunit, child_id = next(iter(matches))
    if subunit != repo.scope():
        return {'child': None}
    child = repo.get('Platitori', child_id)
    return {'child': {'IDP': child['IDP'], 'IDG': child['IDG'], 'Nume': child['Nume']}}


def register(bp, guard):
    @bp.get('/api/adechit/bank-extracts/known-child')
    @guard('read')
    def bank_known_child(repo):
        extract_id = request.args.get('extract_id', '')
        require(extract_id.isdigit(), 'FILTER', 'Alegeți extrasul.', 400)
        return known_child(repo, int(extract_id))
