# KBotGraphicEditor

Slice ADB0-08. Status: not recorded.

## Model and rendering

- `KBotGraphicLayout` owns a rectangular page, a triangle and text elements. Geometry is in drawing points. The origin is at the top-left, and Y increases down. Text uses an alignment anchor at its baseline. The optional `TargetAspectRatio` sets the output page height from the full preview width. `VerticalScale` maps the existing drawing coordinates to that page and is applied by the editor and export, including inverse mapping for mouse selection and dragging.
- `HasCompanionArea` reserves an equal-width area to the right in the preview. `CompanionPreviewText` supplies read-only sample text for that area. Elements stay within the editable canvas on the left. The host exports only `CanvasWidth` by `OutputHeight` when it is responsible for the graphic alone.
- `KBotGraphicTriangle` exposes X, Y, Width, Height, StrokeWidth and InkColor. `KBotGraphicText` exposes X, Y, FontName, FontSize, Bold, Italic, Underline, Alignment and InkColor. Its `Text` is set by the host.
- `CreatePath` builds the vector contour once per operation, using the installed font's actual glyph geometry. Drawing, hit testing and PDF export consume the same path. Missing fonts return an ordinary message.
- The model serializes geometry and style descriptors, with colors as ARGB integers. Text itself is provided by the host.

## Control API

- `SetLayout` displays the model and fits the page. Its overload can retain the current zoom and pan when replacing a model, for example when restoring an edit.
- `SelectedElement` and `SelectElement` support an external element list or property sheet.
- `SelectionChanged` reports a click selection. `PositionChanged` reports live position edits made by dragging or using the arrows. `ElementResized` reports keyboard size changes. `RefreshDrawing` reflects edits to model properties, including those made by `PropertyGrid`.
- `EditCompleted` reports each keyboard edit and the end of a mouse drag (including loss of mouse capture) so the host can record the change once. A drag of the background and zoom changes do not raise this event.
- `FitToView`, `ZoomPercent`, `SetZoomPercent`, `ZoomChanged` expose the viewport to the host. Zoom is relative to physical point size at the current DPI.
- The wheel zooms around the pointer. The left mouse button selects and moves an element, and dragging the background pans the page. Middle-button drag pans regardless of selection.
- With the editor focused and an element selected, arrows move by 0.5 drawing points, Ctrl + arrows move by 0.1, Shift + arrows resize by 0.5, and Ctrl + Shift + arrows resize by 0.1. For a triangle, horizontal arrows change width and vertical arrows change height (right/down increase). For text, Shift + right/up increases font size and Shift + left/down decreases it, keeping the anchor and text proportions.
- The paper remains white and the page bounds are clipped during painting. The themed editing background and selection color are separate from the artwork. Editing uses the same canonical coordinates at every zoom; PDF export never consumes viewport coordinates.

The host owns storage and PDF export. The CFP host uses `CfpStampLayoutStore` and `CfpStampPdf`.
