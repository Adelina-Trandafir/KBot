# KBotGraphicEditor

Slice ADB0-08. Status: not recorded.

## Model and rendering

- `KBotGraphicLayout` owns a rectangular page, a triangle and text elements. Geometry is in drawing points. The origin is at the top-left, and Y increases down. Text uses an alignment anchor at its baseline. The optional `TargetAspectRatio` sets the output page height from the full preview width. `VerticalScale` maps the existing drawing coordinates to that page and is applied by the editor and export, including inverse mapping for mouse selection and dragging.
- `HasCompanionArea` reserves an equal-width area to the right in the preview. `CompanionPreviewText` supplies read-only sample text for that area. Elements stay within the editable canvas on the left. The host exports only `CanvasWidth` by `OutputHeight` when it is responsible for the graphic alone.
- `KBotGraphicTriangle` exposes X, Y, Width, Height, StrokeWidth and InkColor. `KBotGraphicText` exposes X, Y, FontName, FontSize, Bold, Italic, Underline, Alignment and InkColor. Its `Text` is set by the host. Each element also has its own `RotationDegrees`; positive angles are clockwise around that element's bounds center, as measured on the output page.
- `KBotGraphicStrokedElement` provides vector stroke width for triangles, circles (with independently adjustable width and height) and lines (with length). `AdditionalElements` is an ordered, typed collection of text, triangle, circle and line objects included in rendering and serialization alongside the original triangle and text list.
- A text element's editable `Text` property stores `CustomText`. Each text, including an additional element, has its own `AutomaticField` (unit name, signer name or seal number) and automatic mode. The host resolves the selected field through `SetAutomaticText`. Switching back to manual mode restores the stored manual content. The field, mode and custom text are serialized with the layout.
- `KBotGraphicTextDescriptionProvider` exposes `Text` as editable in manual mode and `AutomaticField` as editable in automatic mode, refreshing the property sheet when the mode changes.
- `CreatePath` builds the unrotated vector contour once per operation, using the installed font's actual glyph geometry. `KBotGraphicLayout.CreateElementPath` applies the element's rotation, accounting for the page's vertical scale. Drawing, hit testing and PDF export consume that same rotated path. Missing fonts return an ordinary message.
- The model serializes geometry and style descriptors, with colors as ARGB integers. Text itself is provided by the host.

## Control API

- `SetLayout` displays the model and fits the page. Its overload can retain the current zoom and pan when replacing a model, for example when restoring an edit.
- `SelectedElement` and `SelectElement` support an external element list or property sheet.
- `SelectedElements` and `SelectElements` expose the ordered multi-selection. Ctrl + click toggles membership; the last selected element is the reference and has a solid outline. Clicking or right-clicking a member preserves the selection. Clicking outside it replaces the selection, and clicking the background clears it. Dragging or pressing movement arrows moves all selected elements together.
- `ApplySelectionOperation` centers, aligns, or matches the width/height of the other selected elements to the reference, using the rotated drawing bounds with stroke padding. Text and oblique boxes resize proportionally; an axis-aligned box changes the requested dimension. A line perpendicular to the requested axis changes stroke thickness. Dimensions that cannot be matched within 0.01 drawing points cause all changes in the operation to be restored. Successful commands raise `EditCompleted` once.
- `SelectionChanged` reports a click selection. `PositionChanged` reports live position edits made by dragging or using the arrows. `ElementResized` reports keyboard size changes, and `ElementRotated` reports mouse rotation changes. `RefreshDrawing` reflects edits to model properties, including those made by `PropertyGrid`.
- `EditCompleted` reports each keyboard edit and the end of a position or rotation drag (including loss of mouse capture) so the host can record the change once. A drag of the background and zoom changes do not raise this event.
- `FitToView`, `ZoomPercent`, `SetZoomPercent`, `ZoomChanged` expose the viewport to the host. Zoom is relative to physical point size at the current DPI.
- The wheel zooms around the pointer. The left mouse button selects and moves an element, and dragging the background pans the page. Middle-button drag pans regardless of selection.
- The selected element has an oriented selection rectangle and a circular rotation handle of constant screen size. Dragging the handle rotates around the element's output-space pivot, in increments of 0.1 degrees, with live updates to the property sheet.
- Four square handles resize the selected element (two endpoint handles for a line). The opposite corner stays fixed, including for rotated elements; text keeps its proportions by adjusting the font size. The complete resize gesture is one `EditCompleted` event.
- Rotation and individual resize handles and keyboard shortcuts are available with one selected element. The host can preserve a group through undo/redo by resolving the selected element keys in the restored model.
- With the editor focused and an element selected, arrows move by 0.5 drawing points, Ctrl + arrows move by 0.1, Shift + arrows resize by 0.5, and Ctrl + Shift + arrows resize by 0.1. For a triangle, horizontal arrows change width and vertical arrows change height (right/down increase). For text, Shift + right/up increases font size and Shift + left/down decreases it, keeping the anchor and text proportions.
- Alt + arrows rotate by 1 degree and Alt + Shift + arrows by 0.1 degree. Left/up decrease the angle and right/down increase it. Line length and box dimensions use the same keyboard resizing commands.
- `ContextRequested` reports a right click anywhere in the editor, the selected visible element (if any), and the screen/drawing coordinates. The empty surface, including outside the page, requests the background context menu. `IsDeleted` hides a predefined element from the drawing and export while retaining its serializable state for undo and layout compatibility.
- The paper remains white and the page bounds are clipped during painting. The themed editing background and selection color are separate from the artwork. Editing uses the same canonical coordinates at every zoom; PDF export never consumes viewport coordinates.

The host owns storage and PDF export. The CFP host uses `CfpStampLayoutStore` and `CfpStampPdf`.
