# PLAN: one calculator for every DPI measure (slice 0066-04, closed)

Goal: a window saved on a 150% screen looks the same at 100% and 125%, and no control can be right
while its neighbour is wrong.

Design that was kept:

- `KBot.Theming/DpiScaler.vb` -- the only place that reads the scale, turns logical px into screen px
  and back, rounds, and reads the designer's dpi. A control with its own measures keeps one.
- `KBot.Theming/FieldMetrics.vb` -- the only size rule of the input fields.
- A `Dock = Top` / `Bottom` table grows to hold its fixed rows.

Not done, only if asked: going through the remaining custom controls one by one.

Result and how to check it: `docs/worklog/SLICE-0066-04-raport-dpi-harness.md`.
