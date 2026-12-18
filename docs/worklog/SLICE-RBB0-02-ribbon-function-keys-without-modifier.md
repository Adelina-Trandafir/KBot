# SLICE-RBB0-02 - ribbon shortcuts: a function key needs no Ctrl / Alt / Shift

Date: 18.12.2026. Family **RBB** (custom ribbon).

## What changed and why

`KBotRibbon.HandleShortcut` refused every key without a modifier (a plain letter is typing). A function key is not text, so
F1..F24 now pass on their own (`IsFunctionKey` in `KBotRibbon.Shortcuts.vb`); every other key still needs a modifier.
`KBotRibbonButton.ShortcutKeys` description updated. First user: KBotAdmin, «Rulează» = F5 (SLICE-ME23-23).

Build KBotAdmin (pulls KBot.Controls): 0 errors. Not seen on screen.
