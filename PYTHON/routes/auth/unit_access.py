# routes/auth/unit_access.py
"""
Slice 0097-20 -- the unit a request names in the `X-Unit` header.

A K-BOT operation started on unit A (the FOREXE robot's queue) keeps writing into unit A even if the
operator's token moved to unit B meanwhile. The client puts the unit of the operation in `X-Unit`; the
guard (routes/auth/guard.py) asks THIS module whether the user has that unit and, if so, works the
request on a COPY of the session carrying that unit (db_name + ctx: DbName, NumeUnitate, CF, Role).

The answer for a (token, unit) pair is kept for the life of the session (operator, 18.12.2026): a
revoked or expired token is rejected before this module is reached, so the entries it leaves behind are
never read again and expire on their own (TTL).
"""
import logging

from routes.auth.session_store import STORE
from utils.database import get_kbot_comun_connection
from utils.dbname import validate_db_name

logger = logging.getLogger(__name__)

UNIT_HEADER = "X-Unit"

# One statement = one named constant, %s only, every column named (PYTHON/CLAUDE.md "Writing a query").
_UNIT_ACCESS_SQL = (
    "SELECT UU.DC AS DC, UU.Rol AS Rol, U.NumeUnitate AS NumeUnitate, U.CF AS CF "
    "FROM Unitati_Utilizatori AS UU "
    "INNER JOIN Unitati AS U ON U.DC = UU.DC "
    "WHERE UU.UN = %s AND UU.DC = %s"
)

_NOTE_PREFIX = "unit:"
_NOTE_TTL_SECONDS = 24 * 3600   # longer than any idle window (30 min): in effect, the session


def context_for_unit(username, unit, token):
    """
    The SessionContext payload of `unit` for `username`, or None when the user has no access to it.

    Raises ValueError for a unit name of the wrong shape (treated as "no access" by the caller) and
    mysql.connector.Error when AVACONT_COMUN cannot be read (the caller answers 503, never lets it through).
    """
    unit = validate_db_name(unit)
    note = _NOTE_PREFIX + unit.upper()
    cached = STORE.get_note(token, note)
    if cached is not None:
        return cached

    conn = None
    try:
        conn = get_kbot_comun_connection()
        cursor = conn.cursor(dictionary=True)
        cursor.execute(_UNIT_ACCESS_SQL, (username, unit))
        row = cursor.fetchone()
    finally:
        if conn is not None and conn.is_connected():
            conn.close()

    if row is None:
        return None   # a refusal is never cached: nothing to invalidate when access is granted later

    context = {
        "DbName": row["DC"],
        "NumeUnitate": row["NumeUnitate"],
        "CF": row["CF"],
        "Role": row["Rol"],
    }
    STORE.put_note(token, note, context, _NOTE_TTL_SECONDS)
    return context
