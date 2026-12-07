# No shadowing — the `k_` prefix (CRITICAL)

Moved out of `CLAUDE.md`. Operator, 03.10.2026.

VB is case-insensitive, so a parameter or local that differs from a property, method, field, type or
keyword only by case SILENTLY replaces it (`FolderSau(folder)` read `Folder` as the parameter → `Nothing` →
`Path.Combine(Nothing, …)`; same family as `HeaderText = headerText`).

**Every NEW parameter, local, loop variable and lambda parameter whose name is at risk gets a `k_` prefix**:
`k_folder`, `k_file`, `k_path`, `k_name`, `k_text`, `k_value`, `k_type`, `k_count`, `k_item`, `k_index`,
`k_key`, `k_data`, `k_result`, …

"At risk" = the name, ignoring case, equals a VB keyword / VB runtime function (`Date`, `Format`, `Len`,
`Mid`, `Error`, …), a member of the same class or its bases, or a type/namespace in scope. When unsure,
prefix. Never rely on case to tell two names apart.

Fields keep `_name`; this is for params/locals. Old code is renamed only when touched (no sweep). Use
`Me.` / `ClassName.` for the member whenever a same-named local could exist.
