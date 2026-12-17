"""Small pieces of SQL text that many modules build the same way.

Only TEXT is produced here; the values always travel as bound parameters.
"""


def sql_marks(k_count):
    """«%s, %s, ...» with `k_count` markers, for an IN (...) or a VALUES (...) list.

    The caller decides what an empty list means: with 0 this returns an empty string.
    """
    return ", ".join(["%s"] * k_count)


def lock_sql(k_lock):
    """The row lock at the end of a SELECT when the caller asks for it, an empty string otherwise."""
    return " FOR UPDATE" if k_lock else ""
