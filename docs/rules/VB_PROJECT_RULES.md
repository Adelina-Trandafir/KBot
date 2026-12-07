# VB project rules

Moved out of `CLAUDE.md`.

## Partial files are plain code (operator, 08.11.2026)

Every `Class.Part.vb` partial of a View/Form/UserControl (anything except `.Designer.vb`) gets its own
`<Compile Update="...">` entry in the project's `.vbproj` with `<SubType>Code</SubType>` (+
`<DependentUpon>Class.vb</DependentUpon>` so it nests under the class). Without it Visual Studio opens the
designer on a double-click and creates a stray `Class.Part.resx`; two `.resx` for one class break the build
with MSB3577 (`...Class.resources` resolved twice). Seen on `FacturiCumparareView.Contare.vb`.
If MSB3577 shows up anyway: delete the `Class.Part.resx` next to `Class.resx`.
