Imports System.Drawing

''' <summary>A hue that stands for a kind of thing in a list: it means the same in every theme, so it is not a palette slot.</summary>
Public Enum CategoryHue
    Brown
    Green
    Orange
    DarkPurple
    Black
    DarkBlue
    Blue
    LightBlue
    PaleBlue
End Enum

''' <summary>
''' The colour of a <see cref="CategoryHue"/> as a foreground (text, icon) on the background of a scheme (slice AV02-08).
''' Every hue has a value for the light schemes and a brighter one for the dark ones; on a dark background «black» is the
''' near-white of the text, or it would not be seen.
''' </summary>
Public NotInheritable Class CategoryColors

    Private Sub New()
    End Sub

    ''' <summary>The foreground colour of the hue on the background of <paramref name="k_scheme"/>.</summary>
    Public Shared Function Fore(k_hue As CategoryHue, k_scheme As ThemeScheme) As Color
        ArgumentNullException.ThrowIfNull(k_scheme)
        Dim k_dark As Boolean = k_scheme.IsDark
        Select Case k_hue
            Case CategoryHue.Brown : Return If(k_dark, Color.FromArgb(205, 150, 108), Color.FromArgb(139, 69, 19))
            Case CategoryHue.Green : Return If(k_dark, Color.FromArgb(92, 204, 119), Color.FromArgb(24, 134, 55))
            Case CategoryHue.Orange : Return If(k_dark, Color.FromArgb(255, 164, 72), Color.FromArgb(224, 108, 0))
            Case CategoryHue.DarkPurple : Return If(k_dark, Color.FromArgb(184, 146, 224), Color.FromArgb(82, 34, 122))
            Case CategoryHue.Black : Return If(k_dark, Color.FromArgb(232, 232, 232), Color.Black)
            Case CategoryHue.DarkBlue : Return If(k_dark, Color.FromArgb(96, 128, 222), Color.FromArgb(10, 35, 110))
            Case CategoryHue.Blue : Return If(k_dark, Color.FromArgb(78, 152, 244), Color.FromArgb(22, 86, 196))
            Case CategoryHue.LightBlue : Return If(k_dark, Color.FromArgb(112, 190, 248), Color.FromArgb(42, 134, 220))
            Case CategoryHue.PaleBlue : Return If(k_dark, Color.FromArgb(176, 226, 255), Color.FromArgb(86, 184, 236))
            Case Else
                Throw New ArgumentOutOfRangeException(NameOf(k_hue), k_hue, "Unknown category hue.")
        End Select
    End Function

End Class
