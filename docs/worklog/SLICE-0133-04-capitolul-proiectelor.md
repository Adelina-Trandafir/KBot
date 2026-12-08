# SLICE-0133-04 -- a project subunit may have the chapter of another subunit

## What changed and why

Operator, 08.12.2026: the projects of a unit work in the chapter of the principal subunit. The rule «one chapter only
inside a parent/children family» stays for the others.

## Files touched

`PYTHON/routes/avacont/configurari/plan_cont/capitol_familie.py`, the tooltip in `SubunitateEditForm.Designer.vb`,
help `plan-conturi.md`.

## Test results

Server module imports; build 0 errors. Nothing run.

## Left unverified or deferred

`SubunitateEditForm` is not opened from anywhere in K-BOT at the moment, so the rule acts only on the server route.
