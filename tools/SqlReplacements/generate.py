"""What stands behind every {{...}} of the SQL catalog (SLICE-ME23-16).

For each dynamic part of each template it works out, FROM THE PYTHON CODE, the text the program puts there:
  * expressions made of constants and helper calls are simply evaluated in their module;
  * local variables are followed to their assignments, loops and the call sites that pass them;
and then every filled query is checked on a LOCAL MariaDB with EXPLAIN (nothing runs). Writes
KBotAdmin/Json/sql_inlocuiri.json (read by the trial window) and docs/SQL_INLOCUIRI.md (the full list).

Run inside the local Linux (never against the real server):  run.sh
"""
import ast
import collections
import importlib
import itertools
import json
import logging
import pathlib
import re
import sys
import warnings

warnings.filterwarnings('ignore')
logging.disable(logging.CRITICAL)

REPO = pathlib.Path(sys.argv[1])
PYTHON = pathlib.Path(sys.argv[2])                      # the copy the modules are imported from (has the local config.py)
sys.path.insert(0, str(PYTHON))
sys.argv = [sys.argv[0]]                                # some modules read the command line when imported

import mysql.connector                                   # noqa: E402
from explain import (FUNCTIONS, LABELS, NAMES)           # noqa: E402
from examples import example                          # noqa: E402

CAT = json.loads((REPO / 'PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json').read_text(encoding='utf-8'))
MAX_OPTIONS = 24
FIELD = re.compile(r'(?<!\{)\{([A-Za-z_]\w*)\}(?!\})')
BASES = ('000_DEMO', 'AVACONT_COMUN', 'AVACONT_SURSA', 'AVACONT_JURNAL')

connection = mysql.connector.connect(host='127.0.0.1', user='kbot_local', password=open('/root/kbot/dbpass').read().strip(),
                                     database='000_DEMO', charset='utf8mb4', autocommit=True)
CURSOR = connection.cursor(dictionary=True, buffered=True)


class ReadOnlyCursor:
    """What the SQL builders of the application get when they ask the base something: reading, nothing else."""

    def __init__(self, real):
        self.real = real

    def execute(self, sql, params=None):
        if not re.match(r'(?is)^\s*(SELECT|SHOW)\b', sql) or re.search(r'(?i)FOR\s+UPDATE', sql):
            raise RuntimeError('only reading is allowed here')
        return self.real.execute(sql, params)

    def __getattr__(self, name):
        return getattr(self.real, name)


CURSOR_NAMES = dict.fromkeys(('cursor', 'cur', 'p_cursor'), ReadOnlyCursor(CURSOR))

# only functions that build text or plain values are ever run while working out an expression
CALLABLE = set('''sorted list tuple set dict len str int range enumerate zip sum max min reversed any all isinstance repr
    join format replace strip rstrip lstrip upper lower keys values items get split rsplit startswith endswith capitalize
    casefold encode decode
    sql_marks lock_sql not_project fara_receptii_sterse relation fiscal_sql sql default_account_sql _name_join _kid _values
    _json _order_by _select_list _select_expr units_source sent_line_sql receipt_supplier_sql document_where
    ord_fields_signed_sql _loose_where _cond_h _year_in _coloana _where _q _quote quote _col match code fiscal_code'''.split())


class Unknown(Exception):
    pass


# ------------------------------------------------------------------ the modules
class Module:
    def __init__(self, path):
        self.path = path
        rel = path[len('PYTHON/'):]
        self.source = (PYTHON / rel).read_bytes().decode('utf-8-sig')
        self.tree = ast.parse(self.source)
        name = rel[:-3].replace('/', '.')
        if name.endswith('.__init__'):
            name = name[:-9]
        try:
            if name == 'KbotMobil.authors':
                importlib.import_module('KbotMobil.documents')
            # a __main__ module runs the program when imported
            self.space = {} if name.endswith('__main__') else vars(importlib.import_module(name))
        except Exception:
            self.space = {}
        self.functions = []
        for node in ast.walk(self.tree):
            if isinstance(node, (ast.FunctionDef, ast.AsyncFunctionDef)):
                self.functions.append(node)

    def chain(self, line):
        """The functions around a line, innermost first."""
        inside = [f for f in self.functions if f.lineno <= line <= f.end_lineno]
        return sorted(inside, key=lambda f: f.end_lineno - f.lineno)


MODULES = {}


def module(path):
    if path not in MODULES:
        MODULES[path] = Module(path)
    return MODULES[path]


# every call of a function anywhere in the application, by its bare name (to find what parameters receive)
CALLS = collections.defaultdict(list)
for entry in CAT['files']:
    if entry['path'].endswith('.py'):
        mod = module(entry['path'])
        for node in ast.walk(mod.tree):
            if isinstance(node, ast.Call):
                called = node.func.attr if isinstance(node.func, ast.Attribute) else getattr(node.func, 'id', None)
                if called:
                    CALLS[called].append((mod, node))


def calls_this(caller, call, mod, owner):
    """A call by the same bare name is this function only if it is in its module, or the module was imported from there,
    or it is a method called inside the same package (repo.select(...))."""
    if caller.path == mod.path:
        return True
    stem = mod.path[:-3].rsplit('/', 1)[-1]
    params = owner.args.posonlyargs + owner.args.args
    if params and params[0].arg in ('self', 'cls'):
        return caller.path.rsplit('/', 1)[0] == mod.path.rsplit('/', 1)[0]
    if isinstance(call.func, ast.Attribute):
        return getattr(call.func.value, 'id', None) == stem
    return any(isinstance(n, ast.ImportFrom) and (n.module or '').rsplit('.', 1)[-1] == stem
               and any(a.name == owner.name for a in n.names) for n in ast.walk(caller.tree))


def free_names(node):
    bound = set()
    for sub in ast.walk(node):
        if isinstance(sub, ast.comprehension):
            bound.update(n.id for n in ast.walk(sub.target) if isinstance(n, ast.Name))
        if isinstance(sub, ast.Lambda):
            bound.update(a.arg for a in sub.args.args)
    return [n.id for n in ast.walk(node) if isinstance(n, ast.Name) and isinstance(n.ctx, ast.Load) and n.id not in bound]


def local_names(chain):
    out = set()
    for fn in chain:
        args = fn.args
        out.update(a.arg for a in args.posonlyargs + args.args + args.kwonlyargs)
        out.update(n.id for n in ast.walk(fn) if isinstance(n, ast.Name) and isinstance(n.ctx, ast.Store))
    return out


def run(node, space):
    for sub in ast.walk(node):
        if isinstance(sub, ast.Call) and getattr(sub.func, 'id', getattr(sub.func, 'attr', None)) not in CALLABLE:
            raise Unknown()
    scope = dict(space)
    for key, value in CURSOR_NAMES.items():
        scope.setdefault(key, value)
    return eval(compile(ast.fix_missing_locations(ast.Expression(body=node)), '<catalog>', 'eval'), scope)


def add(options, value, when):
    if len(options) < MAX_OPTIONS and not any(v == value for v, _ in options):
        options.append((value, when))


def show(node, size=60):
    text = ' '.join(ast.unparse(node).split())
    return text if len(text) <= size else text[:size - 3] + '...'


# ------------------------------------------------------------------ what an expression can be
def options(node, mod, chain, depth=0, seen=()):
    """[(value, when)] the expression can take in the program; raises Unknown when it cannot be told."""
    if depth > 7:
        raise Unknown()
    if isinstance(node, ast.Constant):
        return [(node.value, '')]
    func = node.func if isinstance(node, ast.Call) else None
    called = getattr(func, 'id', getattr(func, 'attr', None))
    if called == 'sql_marks':
        return [('%s', 'un marcator pentru fiecare valoare; adaugati «, %s» pentru mai multe')]
    if called == 'lock_sql':
        return [('', 'la proba: fara blocare'), (' FOR UPDATE', 'cand programul blocheaza randurile')]
    if isinstance(node, ast.IfExp):
        out = []
        for branch, when in ((node.body, 'daca ' + show(node.test, 40)), (node.orelse, 'altfel')):
            for value, extra in options(branch, mod, chain, depth + 1, seen):
                add(out, value, (when + '; ' + extra).strip('; '))
        return out

    locals_here = local_names(chain)
    names = [n for n in dict.fromkeys(free_names(node)) if n in locals_here and n not in CURSOR_NAMES]
    if not names:
        try:
            return [(run(node, mod.space), '')]
        except Exception:
            pass
    if isinstance(node, ast.Name):
        return name_options(node.id, mod, chain, depth, seen)

    bound = []
    for name in names:
        values = name_options(name, mod, chain, depth, seen)
        bound.append([(name, v, w) for v, w in values[:8]])
    out = []
    for combo in itertools.islice(itertools.product(*bound), 24):
        space = dict(mod.space)
        space.update({name: value for name, value, _ in combo})
        try:
            add(out, run(node, space), '; '.join(dict.fromkeys(w for _, _, w in combo if w)))
        except Exception:
            pass
    if not out:
        raise Unknown()
    return out


def element(value, index):
    if index is None:
        return value
    return value[index]


def target_index(target, name):
    """None = the target IS the name; i = the name is element i of a tuple target; raises Unknown otherwise."""
    if isinstance(target, ast.Name):
        return None if target.id == name else False
    if isinstance(target, (ast.Tuple, ast.List)):
        for index, item in enumerate(target.elts):
            if isinstance(item, ast.Name) and item.id == name:
                return index
    return False


MEMO = {}


def name_options(name, mod, chain, depth, seen):
    """Remembered: the same variable is asked for again and again. A failure found deep down is retried from higher up."""
    memo = (mod.path, chain[0].lineno if chain else 0, name)
    if memo in MEMO:
        found = MEMO[memo]
        if found is None:
            raise Unknown()
        return found
    try:
        MEMO[memo] = found = find_name(name, mod, chain, depth, seen)
    except Unknown:
        if depth <= 1:
            MEMO[memo] = None
        raise
    return found


def find_name(name, mod, chain, depth, seen):
    key = (mod.path, chain[0].lineno if chain else 0, name)
    if key in seen or depth > 5:
        raise Unknown()
    seen = seen + (key,)
    owner = next((f for f in chain if name in local_names([f])), None)
    if owner is None:
        if name in mod.space:
            return [(mod.space[name], '')]
        raise Unknown()
    inner = [f for f in chain if f.lineno >= owner.lineno]
    scope = chain[chain.index(owner):] if owner in chain else inner
    out, appended = [], []

    for node in ast.walk(owner):
        if isinstance(node, ast.Assign):
            for target in node.targets:
                index = target_index(target, name)
                if index is False:
                    continue
                value = node.value
                try:
                    if index is not None and isinstance(value, (ast.Tuple, ast.List)):
                        for v, w in options(value.elts[index], mod, scope, depth + 1, seen):
                            add(out, v, w)
                    else:
                        for v, w in options(value, mod, scope, depth + 1, seen):
                            add(out, element(v, index), w)
                except Exception:
                    # spec['key'] / TABLE_OF[kind]: every entry of the dictionary is possible
                    if isinstance(value, ast.Subscript):
                        try:
                            base = options(value.value, mod, scope, depth + 1, seen)[0][0]
                            for k, v in list(base.items())[:MAX_OPTIONS]:
                                add(out, element(v, index), 'pentru %s' % k)
                        except Exception:
                            pass
        elif isinstance(node, (ast.For, ast.comprehension)):
            target = node.target
            index = target_index(target, name)
            if index is False:
                continue
            try:
                items = options(node.iter, mod, scope, depth + 1, seen)[0][0]
                for item in list(items)[:MAX_OPTIONS]:
                    label = item[0] if isinstance(item, (tuple, list)) and item else item
                    add(out, element(item, index), 'pentru %s' % label)
            except Exception:
                pass
        elif isinstance(node, ast.Call) and isinstance(node.func, ast.Attribute) and node.func.attr in ('append', 'extend') \
                and getattr(node.func.value, 'id', None) == name:
            appended.append(show(node.args[0], 50) if node.args else '')

    args = owner.args
    params = [a.arg for a in args.posonlyargs + args.args]
    if name in params or name in [a.arg for a in args.kwonlyargs]:
        position = params.index(name) if name in params else None
        if position is not None and params and params[0] in ('self', 'cls'):
            position -= 1
        for caller, call in CALLS.get(owner.name, []):
            if not calls_this(caller, call, mod, owner):
                continue
            given = next((k.value for k in call.keywords if k.arg == name), None)
            if given is None and position is not None and 0 <= position < len(call.args):
                given = call.args[position]
            if given is None or isinstance(given, ast.Starred):
                continue
            try:
                for v, w in options(given, caller, caller.chain(call.lineno), depth + 1, seen):
                    add(out, v, w or 'cerut de %s' % (caller.chain(call.lineno)[0].name if caller.chain(call.lineno) else caller.path))
            except Exception:
                pass
        defaults = dict(zip(reversed(params), reversed(args.defaults)))
        defaults.update({a.arg: d for a, d in zip(args.kwonlyargs, args.kw_defaults) if d is not None})
        if name in defaults:
            try:
                for v, w in options(defaults[name], mod, scope, depth + 1, seen):
                    add(out, v, w or 'valoarea implicita')
            except Exception:
                pass

    if appended and out:
        out = [(v, (w + '; ' if w else '') + 'programul mai poate adauga: ' + ', '.join(appended[:3])) for v, w in out]
    if not out:
        raise Unknown()
    return out


# ------------------------------------------------------------------ one catalog part
def as_text(part, value):
    if not isinstance(value, (str, int, float)):
        raise Unknown()
    if part['kind'] == 'percent_format':
        return part.get('format', '%s') % value
    if not isinstance(value, (str, int, float)):
        raise Unknown()
    return format(value, part['format_spec']) if part.get('format_spec') else str(value)


def marker(part):
    return '{{%s}}' % (part.get('placeholder') or part['expression'])


def expression_node(part):
    text = part['expression'].strip()
    try:
        return ast.parse(text, mode='eval').body
    except SyntaxError:
        return ast.parse('(' + text + ')', mode='eval').body


def meaning(part):
    """The Romanian sentence that says what the marker is."""
    label = (part.get('placeholder') or '').split('_2')[0].split('_3')[0]
    expression = ' '.join(part['expression'].split())
    pieces = []
    if label in LABELS:
        pieces.append(LABELS[label])
    elif expression in NAMES:
        pieces.append(NAMES[expression])
    for name, sentence in ([] if pieces else FUNCTIONS.items()):
        if re.search(r'(?<![\w])%s\(' % re.escape(name), expression):
            pieces.append(sentence)
            break
    if not pieces:
        pieces.append('Bucata de SQL construita de program din «%s».' % (expression if len(expression) < 60 else expression[:57] + '...'))
    return ' '.join(pieces)


# ------------------------------------------------------------------ check a filled statement on the local base
def placeholders_to_null(sql):
    sql = re.sub(r'(?i)\b(LIMIT|OFFSET)\s+(%s|%\(\w+\)s)', r'\1 10', sql)
    sql = re.sub(r'(?i)(LIMIT\s+10\s*,\s*)(%s|%\(\w+\)s)', r'\g<1>10', sql)
    sql = re.sub(r'%\(\w+\)s|%s', 'NULL', sql)
    return sql.replace('%%', '%')


def check(sql):
    """True / the MariaDB complaint / None when the statement cannot be checked."""
    statement = sql.strip().rstrip(';')
    if not re.match(r'(?is)^\(?\s*(SELECT|INSERT|UPDATE|DELETE|REPLACE|WITH)\b', statement):
        return None
    problem = None
    for base in BASES:
        try:
            CURSOR.execute('USE `%s`' % base)
            CURSOR.execute('EXPLAIN ' + placeholders_to_null(statement))
            CURSOR.fetchall()
            return True
        except mysql.connector.Error as err:
            problem = problem or str(err)
    return problem


def mark_choices(row):
    """A list of %s may need more than one marker (an INSERT with several columns): try the lengths one by one."""
    if not any(v == '%s' for v, _ in row['options']):
        return [v for v, _ in row['options'][:6]]
    return [', '.join(['%s'] * n) for n in (1, 2, 3, 4, 5, 6, 7, 8, 10, 12)]


def column_marks(before):
    """As many %s as the columns of «(a, b, c) VALUES (» that stands before, or None."""
    listed = re.search(r'\(([^()]*)\)\s*VALUES\s*\(\s*$', before, re.I)
    return ', '.join(['%s'] * len(listed.group(1).split(','))) if listed and '{{' not in listed.group(1) else None


def literal(text, chosen):
    return FIELD.sub(lambda m: chosen.get('{%s}' % m.group(1), m.group(0)), text)


def fill(parts, chosen):
    return ''.join(literal(p['text'], chosen) if p['kind'] == 'literal' else chosen[marker(p)] for p in parts)


def refit(parts, chosen):
    """«(a, {{cols}}) VALUES (%s, {{marks}})»: as many marks as the columns really are once the pieces are filled in."""
    done = ''
    for part in parts:
        piece = literal(part['text'], chosen) if part['kind'] == 'literal' else chosen[marker(part)]
        if part['kind'] != 'literal' and re.fullmatch(r'%s(, %s)*', piece):
            listed = re.search(r'\(([^()]*)\)\s*VALUES\s*\(((?:\s*%s\s*,)*)\s*$', done, re.I)
            if listed:
                count = len(listed.group(1).split(',')) - listed.group(2).count('%s')
                if count > 0:
                    chosen[marker(part)] = piece = ', '.join(['%s'] * count)
        done += piece


def main():
    entries, totals = {}, collections.Counter()
    overview = collections.defaultdict(lambda: {'meaning': '', 'values': collections.Counter(), 'queries': 0})
    for number, query in enumerate(CAT['queries']):
        if number % 200 == 0:
            print('..', number, flush=True)
        parts = query['sql'].get('parts') or []
        dynamic = [p for p in parts if p['kind'] != 'literal']
        if not dynamic:
            continue
        mod = module(query['source']['path']) if query['source']['path'].endswith('.py') else None
        rows, before = {}, ''
        for part in parts:
            if part['kind'] == 'literal':
                # «{name}» fields the program fills later are markers too (the trial window asks for them)
                for field in FIELD.findall(part['text']):
                    name = '{%s}' % field
                    given = example(query['source']['path'], query['source']['start_line'], name)
                    if name not in rows and given:
                        value = given[0]
                        if value.startswith('@'):
                            value = str(mod.space.get(value[1:], ''))
                        rows[name] = {'marker': name, 'expression': name, 'meaning': 'Câmp completat de program. Aici: %s.' % given[1],
                                      'options': [(value, 'exemplu: ' + given[1])], 'source': 'exemplu', 'before': before}
                before += part['text']
                continue
            name = marker(part)
            if name not in rows:
                found = []
                try:
                    chain = mod.chain(query['source']['start_line'])
                    for value, when in options(expression_node(part), mod, chain):
                        try:
                            add(found, as_text(part, value), when)
                        except Exception:
                            pass
                except Exception:
                    found = []
                source = 'cod' if found else ''
                given = example(query['source']['path'], query['source']['start_line'], part['expression'])
                if given:
                    if not any(v == given[0] for v, _ in found):
                        source = 'exemplu'
                        found = [(given[0], 'exemplu: ' + given[1])] + found[:8]
                    else:
                        found = [o for o in found if o[0] == given[0]] + [o for o in found if o[0] != given[0]]
                sentence = meaning(part) + (' Aici: ' + given[1] + '.' if given else '')
                rows[name] = {'marker': name, 'expression': part['expression'], 'meaning': sentence, 'options': found,
                              'source': source, 'before': before}
        # choose: the empty text when the program may leave the piece out, else the first; then try others until MariaDB accepts
        chosen = {}
        for name, row in rows.items():
            values = [v for v, _ in row['options']]
            if values:
                chosen[name] = values[0] if row['source'] == 'exemplu' else ('' if '' in values else values[0])
                if chosen[name] == '%s':
                    chosen[name] = column_marks(row['before']) or '%s'
                row['known'] = True
            else:
                tail = row['before'].rstrip().upper()
                chosen[name] = '1=1' if tail.endswith(('WHERE', 'AND', 'OR', 'ON')) else ('10' if tail.endswith('LIMIT') else '')
                row['known'] = False
        refit(parts, chosen)
        verdict = check(fill(parts, chosen)) if query['sql'].get('template') else None
        if verdict not in (True, None):
            pools = [[(n, v) for v in mark_choices(row)] or [(n, chosen[n])] for n, row in rows.items()]
            for combo in itertools.islice(itertools.product(*pools), 80):
                attempt = dict(combo)
                if check(fill(parts, attempt)) is True:
                    chosen, verdict = attempt, True
                    break
        totals['checked_ok' if verdict is True else 'not_checkable' if verdict is None else 'failed'] += 1
        for name, row in rows.items():
            totals['markers'] += 1
            totals['markers_' + (row['source'] or 'necunoscut')] += 1
            seen = overview[name]
            seen['meaning'], seen['queries'] = row['meaning'], seen['queries'] + 1
            seen['values'][chosen[name]] += 1
        entries[query['id']] = {
            'file': query['source']['path'], 'line': query['source']['start_line'],
            'verified': verdict is True,
            'problem': None if verdict in (True, None) else verdict[:300],
            'markers': [{'marker': r['marker'], 'expression': r['expression'], 'meaning': r['meaning'], 'known': r['known'], 'source': r['source'],
                         'value': chosen[n], 'options': [{'value': v, 'when': w} for v, w in r['options']]}
                        for n, r in rows.items()]}

    out = {'format': 'kbot.sql-replacements', 'version': 1, 'entries': entries}
    (REPO / 'KBotAdmin/Json/sql_inlocuiri.json').write_text(json.dumps(out, ensure_ascii=False, indent=1) + '\n', encoding='utf-8')
    write_overview(overview, entries, totals)
    print(dict(totals), 'entries', len(entries))


def cell(text, size=90):
    text = ' '.join(text.split()).replace('|', '\\|')
    return text if len(text) <= size else text[:size - 3] + '...'


def write_overview(overview, entries, totals):
    lines = ['# Înlocuirile pentru `{{...}}` din catalogul SQL', '',
             'Generat de `tools/SqlReplacements` din codul Python; nu se scrie de mână. Valorile exacte, pe fiecare interogare,',
             'sunt în `KBotAdmin/Json/sql_inlocuiri.json` și apar în fereastra de probă din KBOTADMIN.', '',
             '%d interogări au `{{...}}`: %d completate trec verificarea MariaDB (`EXPLAIN`) pe baza locală, %d nu trec, %d nu se pot verifica.'
             % (len(entries), totals['checked_ok'], totals['failed'], totals['not_checkable']),
             '%d marcatori: la %d valoarea este calculată din cod, la %d programul o alege la rulare și este dat un exemplu, la %d nu s-a putut afla.'
             % (totals['markers'], totals['markers_cod'], totals['markers_exemplu'], totals['markers_necunoscut']),
             '', '| Marcator | Ce este | Înlocuiri folosite (de câte ori) | Interogări |', '|---|---|---|---:|']
    for name in sorted(overview, key=lambda n: (-overview[n]['queries'], n)):
        row = overview[name]
        values = '; '.join('`%s` (%d)' % (cell(v, 50) if v else '(nimic)', n) for v, n in row['values'].most_common(4))
        if len(row['values']) > 4:
            values += '; … încă %d' % (len(row['values']) - 4)
        lines.append('| `%s` | %s | %s | %d |' % (cell(name, 50), cell(row['meaning'], 160), values, row['queries']))
    (REPO / 'docs/SQL_INLOCUIRI.md').write_text('\n'.join(lines) + '\n', encoding='utf-8')


main()
