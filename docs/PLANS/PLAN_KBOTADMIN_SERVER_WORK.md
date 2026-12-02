# PLAN - KBotAdmin: the window is disabled while the server works (SLICE-ME01-47)

Operator request (02.12.2026): while KBotAdmin talks to the server, the program must not take clicks. The part
that talks to the server raises `StartWorking` / `StopWorking` / `ErrorWorking`; the elements listen: disabled on
start, enabled on stop, and on error enabled again after the error is in the log. Decided: disable, no overlay.
At first everything is disabled; which elements stay usable is decided later.

## Design

- The UI thread is NOT blocked (a blocked thread stops repainting, the busy bar and the streamed lines).
- `KBotAdmin/Server/ServerWork.vb`: one counter for all server work (Interlocked), three shared events.
  `Begin()` (0 -> 1 raises `StartWorking`), `Done(k_error)` (1 -> 0 raises `StopWorking`, or
  `ErrorWorking(k_error)` when the work failed). Called in `Finally`, so the catch has already written
  `GlobalErrorLog` when `ErrorWorking` goes out. Nested or overlapping work: only the last `Done` re-enables.
- Raised by every door to the server:
  - `AdminClient`: `ConnectAsync`, `CallRawAsync`, `CallAsync`, `CallStreamAsync`, `StreamLinesAsync`,
    `StreamAsync`, `UploadBytesAsync`, `DeleteRemoteAsync`.
  - `PushService.Scan`, `DeploymentPublisher.Execute` (covers Publish / ListDebug / ForgetMissing / DeleteMissing).
  - `LoginApi.SendAsync` (HTTP).
- Events can be raised on a worker thread (PushService, DeploymentPublisher run inside `Task.Run`).
- Listener, first version: `MainForm` disables the ribbon and the trees + pages area (`ribbon`, `tlyMain`). The
  caption bar (minimize / tray) and the status bar (busy bar, status text) stay usable. Disabling the containers
  keeps each child's own `Enabled`, so nothing a page disabled is switched on by mistake. The focused control gets
  the focus back. On the UI thread the state is applied at once; from a worker thread it is posted, and the
  handler always applies the CURRENT state (`ServerWork.IsWorking`), so the order of posted events cannot leave
  the window wrong.

## Later (not in this sub-slice)

- Exceptions: elements that stay usable (first candidate: the sync log box, so it can be scrolled during a long run).
  An exception inside a disabled container cannot be enabled; it needs disabling one level lower on that page.
- The ribbon does not paint itself grey when disabled (it only ignores clicks); greying it is a KBot.Controls change.
