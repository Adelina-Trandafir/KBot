# Controls: Designer serialization, DPI, autoscale

Moved out of `CLAUDE.md`.

## Designer serialization

Colors/fonts/images need `ShouldSerialize*`/`Reset*`. Convention: `Color.Empty` / `Nothing` = "from theme";
explicit value wins. Same for inherited BackColor/ForeColor/Font — override ShouldSerialize/Reset from your
own "operator pinned it" flag and assign via MyBase. Shadows props need Browsable(False) +
DesignerSerializationVisibility.Hidden. Font/Size cannot use DefaultValue — need the pair. Freshly dropped
control must produce **zero** property lines (verify with TypeDescriptor.GetProperties).

## DPI

Operator-set pixel metrics are LOGICAL (96 dpi). Public property stays logical; scale at runtime with
`DeviceDpi / 96` only. Two shapes: (1) nobody writes back → `_xLogic`/`_x` pair, recompute on DPI change;
(2) layout writes device pixels → store logical, scale at use (`…Px` accessors). One source only. Skip under
`KBotDesignTime.IsDesignTime`.

## Autoscale

Every form/UserControl is `AutoScaleMode.Dpi` with `AutoScaleDimensions = (designDpi, designDpi)`
(96/120/144 -- the screen it was saved on; VS rewrites both with the coordinates). Never `Font` (0066-02:
integer font metrics, non-uniform, differs per DPI). Designer values live in that dpi; a control that keeps
them logical converts once with the container's stamp (`KBotTableLayoutPanel.DesignDpi`). Text size and
Fixed100/Manual are one uniform zoom over the platform (`AppScaling.ZoomFor` -> `Control.Scale` + fonts).
