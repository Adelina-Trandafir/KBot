# SLICE-0035-03 — clicul ascunde eticheta și o ține ascunsă

Data: 16.12.2026. ÎNCHIS de operator, 16.12.2026.

## Regula (operator)
La clic pe obiectul care ar genera o etichetă: dacă nu e afișată, nu mai apare; dacă e afișată, dispare imediat.

## Cum e făcut
- `ToolTip/KBotToolTipClickBlock.vb`: un filtru de mesaje pe firul interfeței. La apăsarea oricărui buton al mouse-ului
  stinge toate etichetele (și pe cele în așteptare) și ține minte obiectul apăsat. Obiectul se eliberează când cursorul
  pleacă de pe el (judecat după poziție, nu după `MouseLeave`, ca o fereastră deschisă de clic să nu-l elibereze),
  la rotița mouse-ului și la începutul unei trageri în arbore.
- `KBotToolTip` refuză `ShowAt` / etichetele de celulă și de nod cât obiectul e blocat. `ShowAt` cu `owner = Nothing` nu e blocat.
- Controalele care își desenează singure elementele implementează `IKBotToolTipZones`: grila, arborele, graficul,
  graful, benzile, ribbonul și panoul lui temporar, bara de titlu, lista de navigare, panoul lateral, meniul popup, lista de ajutor.
  Pentru restul, obiectul este controlul întreg.

## Fișiere
`src/KBot.Controls`: `ToolTip/KBotToolTipClickBlock.vb` (nou), `ToolTip/KBotToolTip.vb`, `ToolTip/KBotToolTip.md`,
`DataView/KBotDataView.ButtonTips.vb` + `.Tooltip.vb`, `Tree/AdvancedTreeControl.ButtonTips.vb` + `.Drag.vb` + `.vb`,
`Chart/`, `Graph/`, `Lane/` (`.Painting.vb`), `Ribbon/KBotRibbon.vb` + `KBotRibbonFlyout.vb`, `CaptionBar/KBotCaptionBar.vb`,
`NavList/KBotNavList.vb`, `SidePanel/KBotSidePanel.vb`, `Popup/CustomPopup.vb` + `KBotHelpList.vb`,
`KBot.Controls.vbproj` (FileVersion 1.86.20.0). Ajutor: 0000-270.

## Verificare
`KBot.App` (cu `KBot.Controls`): build 0 avertismente, 0 erori. Teste: necerute.
