"""SLICE-ME23-18: which catalog queries have their result read BY POSITION (KBOTADMIN does not let them be edited).

Run from the repository root:  PYTHON\\.venv\\Scripts\\python.exe tools\\SqlLocked\\generate.py
Reads PYTHON/ and the SQL catalog, writes KBotAdmin/Json/sql_blocate.json. Static reading only, nothing is imported.

A query goes on the list when it returns rows and, at one of the places that run it, the columns are taken by number, unpacked
into variables, or the row is handed on to code where this cannot be followed. It stays off the list when the cursor is
dictionary=True, when the row is read by name, or when only its presence is tested. When in doubt it is on the list.
"""
import ast
import json
import pathlib

ROOT = pathlib.Path(__file__).resolve().parents[2]
CATALOG = ROOT / "PYTHON" / "catalogs" / "SLICE-SQ01-02-catalog-sql-aplicatii.json"
OUTPUT = ROOT / "KBotAdmin" / "Json" / "sql_blocate.json"

FETCH = ("fetchone", "fetchall", "fetchmany")
RUN = ("execute", "executemany")
# Text that only narrows or orders a query: a fragment of this shape has no column list to break.
CLAUSES = ("WHERE", "AND", "OR", "ORDER", "GROUP", "LIMIT", "JOIN", "LEFT", "INNER", "FOR", "ON", "HAVING", "=", "<", ">", "NOT", "IN", "UNION ALL")

SAFE, POSITION, UNKNOWN = "safe", "position", "unknown"


class Module:
    def __init__(self, path):
        self.text = path.read_text(encoding="utf-8-sig")
        self.tree = ast.parse(self.text)
        self.lines = self.text.split("\n")
        self.parent = {}
        for node in ast.walk(self.tree):
            for child in ast.iter_child_nodes(node):
                self.parent[child] = node
        self.functions = [n for n in ast.walk(self.tree) if isinstance(n, (ast.FunctionDef, ast.AsyncFunctionDef))]
        self.calls = {(n.lineno, n.col_offset): n for n in ast.walk(self.tree) if isinstance(n, ast.Call)}

    def enclosing(self, node):
        while node in self.parent:
            node = self.parent[node]
            if isinstance(node, (ast.FunctionDef, ast.AsyncFunctionDef)):
                return node
        return self.tree

    def call_at(self, line, column):
        """The call that starts at the catalog coordinates (column counts characters, from 1)."""
        offset = len(self.lines[line - 1][:column - 1].encode("utf-8"))
        return self.calls.get((line, offset))


MODULES = {}


def module(path):
    if path not in MODULES:
        MODULES[path] = Module(ROOT / path)
    return MODULES[path]


def dotted(node):
    return ast.unparse(node)


def made_here(scope, name):
    """'dict', 'plain' or None: what `name` was given when it was created inside `scope`."""
    kinds = set()
    for node in ast.walk(scope):
        pairs = []
        if isinstance(node, ast.Assign):
            pairs = [(t, node.value) for t in node.targets]
        elif isinstance(node, ast.withitem) and node.optional_vars is not None:
            pairs = [(node.optional_vars, node.context_expr)]
        for target, value in pairs:
            if dotted(target) != name:
                continue
            calls = [c for c in ast.walk(value) if isinstance(c, ast.Call) and isinstance(c.func, ast.Attribute)
                     and c.func.attr == "cursor"]
            if not calls:
                continue
            # «connection.cursor() if sqlite else connection.cursor(dictionary=True)»: the server uses the second.
            by_name = any(k.arg == "dictionary" and getattr(k.value, "value", None) is True for c in calls for k in c.keywords)
            kinds.add("dict" if by_name else "plain")
    if not kinds:
        return None
    return "dict" if kinds == {"dict"} else "plain"


def merge(kinds):
    if "plain" in kinds:
        return "plain"
    return "dict" if kinds and all(k == "dict" for k in kinds) else None


CALLS = {}


def calls_of(name):
    if not CALLS:
        for mod in list(MODULES.values()):
            for node in ast.walk(mod.tree):
                if isinstance(node, ast.Call):
                    called = node.func.attr if isinstance(node.func, ast.Attribute) else getattr(node.func, "id", None)
                    if called:
                        CALLS.setdefault(called, []).append((mod, node))
    return CALLS.get(name, [])


KINDS = {}


def cursor_kind(mod, scope, name, depth=0):
    """The kind of a cursor, following it to where it was created: here, in the class, or in the callers."""
    key = (scope, name)
    if key not in KINDS:
        KINDS[key] = None       # while it is being worked out (functions that call each other)
        KINDS[key] = find_kind(mod, scope, name, depth)
    return KINDS[key]


def find_kind(mod, scope, name, depth):
    kind = made_here(scope, name)
    if kind:
        return kind
    if name.startswith("self."):
        return made_here(mod.tree, name)
    if not isinstance(scope, (ast.FunctionDef, ast.AsyncFunctionDef)):
        return None
    params = [a.arg for a in scope.args.posonlyargs + scope.args.args]
    keywords = params + [a.arg for a in scope.args.kwonlyargs]
    if name not in keywords:
        # a cursor of an enclosing function
        outer = mod.enclosing(scope)
        return cursor_kind(mod, outer, name, depth) if outer is not mod.tree else made_here(mod.tree, name)
    if depth > 6:
        return None
    method = bool(params) and params[0] == "self"
    kinds = []
    for owner, call in calls_of(scope.name):
        value = next((k.value for k in call.keywords if k.arg == name), None)
        if value is None and name in params:
            at = params.index(name) - (1 if method else 0)
            value = call.args[at] if 0 <= at < len(call.args) else None
        if value is None:
            continue
        kinds.append(cursor_kind(owner, owner.enclosing(call), dotted(value), depth + 1))
    known = [k for k in kinds if k]
    return merge(known) if known else None


class Reads:
    """What one function does with a value that came out of the database."""

    def __init__(self, mod, scope):
        self.mod, self.scope = mod, scope
        self.found = set()          # "name", "index", "unpack", "escape"
        self.seen = set()

    def value(self, node, is_list):
        """node evaluates to one row (is_list False) or to a list of rows."""
        parent = self.mod.parent.get(node)
        if parent is None:
            return
        if isinstance(parent, ast.Subscript) and parent.value is node:
            index = parent.slice
            if is_list:
                self.value(parent, not (isinstance(index, ast.Constant) and type(index.value) is int))
            elif isinstance(index, ast.Constant) and isinstance(index.value, str):
                self.found.add("name")
            else:
                self.found.add("index")
        elif isinstance(parent, ast.Attribute) and parent.value is node:
            if not is_list and parent.attr in ("get", "keys", "items", "values"):
                self.found.add("name" if parent.attr != "values" else "index")
        elif isinstance(parent, (ast.Assign, ast.AnnAssign, ast.NamedExpr)) and parent.value is node:
            targets = parent.targets if isinstance(parent, ast.Assign) else [parent.target]
            for target in targets:
                self.target(target, is_list, parent)
        elif isinstance(parent, (ast.For, ast.AsyncFor, ast.comprehension)) and parent.iter is node:
            if is_list:
                self.target(parent.target, False, parent)
            else:
                self.found.add("unpack")
        elif isinstance(parent, (ast.If, ast.While, ast.IfExp, ast.Assert)) and parent.test is node:
            return
        elif isinstance(parent, ast.UnaryOp) and isinstance(parent.op, ast.Not):
            return
        elif isinstance(parent, ast.Compare) and all(isinstance(o, (ast.Is, ast.IsNot)) for o in parent.ops):
            return
        elif isinstance(parent, (ast.BoolOp, ast.IfExp)):
            self.value(parent, is_list)
        elif isinstance(parent, ast.Call) and isinstance(parent.func, ast.Name) and parent.func.id in ("len", "bool"):
            return
        elif isinstance(parent, ast.Call) and isinstance(parent.func, ast.Name) and parent.func.id == "dict" and not is_list:
            self.found.add("name")
        elif isinstance(parent, ast.Call) and isinstance(parent.func, ast.Name) and parent.func.id in ("list", "sorted"):
            self.value(parent, is_list)
        elif isinstance(parent, ast.Dict) and None in parent.keys and node in parent.values and not is_list:
            self.found.add("name")      # {**row}
        elif isinstance(parent, ast.Expr):
            return
        else:
            self.found.add("escape")

    def target(self, target, is_list, statement):
        if isinstance(target, (ast.Tuple, ast.List)):
            self.found.add("unpack")
            return
        if not isinstance(target, ast.Name):
            self.found.add("escape")
            return
        key = (target.id, is_list)
        if key in self.seen:
            return
        self.seen.add(key)
        inside = set(ast.walk(statement)) if isinstance(statement, ast.comprehension) else None
        area = self.mod.parent.get(statement) if isinstance(statement, ast.comprehension) else self.scope
        for node in ast.walk(area):
            if isinstance(node, ast.Name) and node.id == target.id and isinstance(node.ctx, ast.Load) \
                    and node.lineno >= statement.lineno if hasattr(statement, "lineno") else \
                    isinstance(node, ast.Name) and node.id == target.id and isinstance(node.ctx, ast.Load):
                if inside is None or node not in inside:
                    self.value(node, is_list)

    def verdict(self):
        if "index" in self.found or "unpack" in self.found:
            return POSITION
        if "name" in self.found or "escape" not in self.found:
            return SAFE
        return UNKNOWN


def after_execute(mod, scope, call, name):
    """What is done with the rows of one cursor.execute(...)."""
    later = [n.lineno for n in ast.walk(scope) if isinstance(n, ast.Call) and isinstance(n.func, ast.Attribute)
             and n.func.attr in RUN and dotted(n.func.value) == name and n.lineno > call.lineno]
    end = min(later, default=10 ** 9)
    # Inside a loop the next statement in the text is not the only place the rows are read: the same window is enough.
    reads = Reads(mod, scope)
    for node in ast.walk(scope):
        if not (hasattr(node, "lineno") and call.lineno <= node.lineno < end):
            continue
        if isinstance(node, ast.Call) and isinstance(node.func, ast.Attribute) and node.func.attr in FETCH \
                and dotted(node.func.value) == name:
            reads.value(node, node.func.attr != "fetchone")
        elif isinstance(node, (ast.For, ast.comprehension)) and dotted(node.iter) == name:
            reads.value(node.iter, True)
        elif isinstance(node, ast.Return) and node.value is not None and dotted(node.value) == name:
            reads.found.add("escape")
    return reads.verdict()


HELPERS = {}


def helpers(mod, name, is_attribute):
    key = (mod, name, is_attribute)
    if key not in HELPERS:
        HELPERS[key] = find_helpers(mod, name, is_attribute)
    return HELPERS[key]


def find_helpers(mod, name, is_attribute):
    """The functions a call by this name may reach: of this file, imported into it, or (a method) of any file."""
    here = [(mod, f) for f in mod.functions if f.name == name]
    if here:
        return here
    out = []
    for node in ast.walk(mod.tree):
        if not isinstance(node, ast.ImportFrom) or not any((a.asname or a.name) == name for a in node.names):
            continue
        original = next(a.name for a in node.names if (a.asname or a.name) == name)
        for path, other in list(MODULES.items()):
            if node.module and path[:-3].replace("/", ".").endswith(node.module):
                out += [(other, f) for f in other.functions if f.name == original]
    if out or not is_attribute:
        return out
    return [(other, f) for other in list(MODULES.values()) for f in other.functions
            if f.name == name and f.args.args and f.args.args[0].arg == "self"]


def helper_verdict(mod, scope, call, depth=0):
    """A call that runs the SQL through a function of its own."""
    attribute = isinstance(call.func, ast.Attribute)
    name = call.func.attr if attribute else getattr(call.func, "id", "")
    found = helpers(mod, name, attribute)
    if not found or depth > 3 or len(found) > 12:
        return UNKNOWN
    results = []
    for owner, function in found:
        inner, returns_rows = [], False
        runs = [n for n in ast.walk(function) if isinstance(n, ast.Call) and isinstance(n.func, ast.Attribute)
                and n.func.attr in RUN and dotted(n.func.value) != "self"]
        for node in runs:
            cursor = dotted(node.func.value)
            if cursor_kind(owner, function, cursor) == "dict":
                inner.append(SAFE)
                continue
            fetches = [n for n in ast.walk(function) if isinstance(n, ast.Call) and isinstance(n.func, ast.Attribute)
                       and n.func.attr in FETCH and dotted(n.func.value) == cursor]
            if any(isinstance(owner.parent.get(f), ast.Return) for f in fetches) or isinstance(owner.parent.get(node), ast.Return):
                returns_rows = True
            else:
                inner.append(after_execute(owner, function, node, cursor))
        if not runs:
            # It only passes the SQL on: follow the calls that get one of its own arguments.
            own = {a.arg for a in function.args.args if a.arg != "self"}
            def carries_sql(a):
                return isinstance(a, (ast.JoinedStr, ast.BinOp)) or (isinstance(a, ast.Constant) and isinstance(a.value, str)) \
                    or (isinstance(a, ast.Name) and a.id in own)

            onward = [n for n in ast.walk(function) if isinstance(n, ast.Call) and n is not call
                      and any(carries_sql(a) for a in n.args)
                      and (getattr(n.func, "id", None) or getattr(n.func, "attr", None)) not in FETCH + ("get", "join", "append", "format", "replace", "len", "str", "int")
                      and helpers(owner, getattr(n.func, "id", None) or n.func.attr, isinstance(n.func, ast.Attribute))]
            inner += [helper_verdict(owner, function, n, depth + 1) for n in onward]
        if returns_rows:
            reads = Reads(mod, scope)
            many = any(isinstance(n, ast.Attribute) and n.attr in ("fetchall", "fetchmany") for n in ast.walk(function))
            reads.value(call, many)
            inner.append(reads.verdict())
        results.append(worst(inner) if inner else UNKNOWN)
    return worst(results)


def worst(verdicts):
    for verdict in (POSITION, UNKNOWN):
        if verdict in verdicts:
            return verdict
    return SAFE


def use_verdict(use):
    location = use.get("location")
    if not location:
        return UNKNOWN
    mod = module(location["path"])
    call = mod.call_at(location["start_line"], location["start_column"])
    if call is None:
        return UNKNOWN
    scope = mod.enclosing(call)
    if isinstance(call.func, ast.Attribute) and call.func.attr in RUN:
        cursor = dotted(call.func.value)
        if cursor_kind(mod, scope, cursor) == "dict":
            return SAFE
        return after_execute(mod, scope, call, cursor)
    return helper_verdict(mod, scope, call)


def plain_cursors(path):
    """True when the file still has something that reads a row by number."""
    mod = module(path)
    for node in ast.walk(mod.tree):
        if isinstance(node, ast.Call) and isinstance(node.func, ast.Attribute) and node.func.attr == "cursor" \
                and not any(k.arg == "dictionary" and getattr(k.value, "value", None) is True for k in node.keywords):
            return True
    return False


def reads_rows(entry):
    if entry.get("operation") in ("SELECT", "WITH", "SHOW"):
        return True
    return entry.get("kind") == "procedure"


def narrows_only(entry):
    sql = entry["sql"].get("text") or entry["sql"].get("template") or ""
    start = sql.lstrip(" (\r\n\t").upper()
    return not start or any(start.startswith(word) for word in CLAUSES)


def main():
    catalog = json.loads(CATALOG.read_bytes().decode("utf-8-sig"))
    for item in catalog["files"]:
        if item["path"].endswith(".py") and (ROOT / item["path"]).is_file():
            module(item["path"])
    locked = {}
    for entry in catalog["queries"]:
        if not reads_rows(entry):
            continue
        uses = [u for u in entry.get("uses") or [] if (u.get("location") or {}).get("path", "").endswith(".py")]
        if uses:
            verdict = worst([use_verdict(u) for u in uses])
        else:
            path = entry["source"]["path"]
            verdict = UNKNOWN if path.endswith(".py") and plain_cursors(path) else SAFE
        if verdict != SAFE:
            locked[entry["id"]] = "position" if verdict == POSITION else "unclear"
    # A part of a query that carries columns, in a file whose queries are read by position.
    files = {e["source"]["path"] for e in catalog["queries"] if e["id"] in locked}
    for entry in catalog["queries"]:
        if entry.get("kind") == "fragment" and entry["source"]["path"] in files and not narrows_only(entry):
            locked[entry["id"]] = "part"
    body = {"format": "kbot.application-sql-locked", "version": 1, "entries": dict(sorted(locked.items()))}
    OUTPUT.write_bytes((json.dumps(body, indent=1) + "\n").encode("utf-8"))
    by_reason, by_file = {}, {}
    for entry in catalog["queries"]:
        if entry["id"] in locked:
            by_reason[locked[entry["id"]]] = by_reason.get(locked[entry["id"]], 0) + 1
            by_file[entry["source"]["path"]] = by_file.get(entry["source"]["path"], 0) + 1
    print("blocate:", len(locked), by_reason, "in", len(by_file), "fisiere")
    for path, count in sorted(by_file.items(), key=lambda p: -p[1]):
        print(f"  {count:4} {path}")


if __name__ == "__main__":
    main()
