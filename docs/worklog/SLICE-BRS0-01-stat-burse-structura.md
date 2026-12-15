# SLICE-BRS0-01: monthly scholarship statement, table structure proposal

12.12.2026. Documents only.

## What changed and why

Adelina asked to implement `docs/PLANS/SLICE-SC01-13-stat-lunar-burse.md` (written by Codex) after checking it.
The check found open decisions, so no code was written. After her answers, the table structure was written down for
approval: `docs/PLANS/PLAN_BRS0_STAT_BURSE_TABELE.md`.

Checked:

- Legal rules against the consolidated methodology (HG 732/2025 with HG 738/2026, private consolidation): amounts
  450 / 300 / 300, art. 21 vacation formula, art. 15 social rules, art. 19 and art. 18 thresholds, art. 26 payment date.
- No pupil, class or enrolment table exists in the schema dumps.
- The September + October 2026 statement in `Surse/` matches the art. 21 formula with whole-lei rounding.
- Errors in the source plan: art. 20 (study abroad) is missing; 700 lei for minor mothers is not in the methodology.

Operator decisions of 12.12.2026 are in section 1 of the new plan.

## Files touched

- `docs/PLANS/PLAN_BRS0_STAT_BURSE_TABELE.md` (new)
- `docs/worklog/SLICE-BRS0-01-stat-burse-structura.md` (new)
- `docs/worklog/state/KBOT_STATUS_BRS0.md` (new)
- `docs/worklog/KBOT_STATUS.md` (one index line)

## Test results

None: no code, no SQL, nothing built.

## Left unverified or deferred

- The tables are a proposal, not approved. No SQL script.
- 700 lei (`MM`) is known only from the press, for 2025-2026.
- Rounding to whole lei per entitlement month is inferred from one file; to be confirmed.
- AV20-09 ... AV20-14 and SC01-12: Adelina states they are tested; their status rows still say «nerulat».
- Not committed (Git writes are the operator's).
