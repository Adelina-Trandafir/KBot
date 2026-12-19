Option Strict On
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' A container that paints something other than its flat <c>BackColor</c> behind a child (a lit row, a gradient). A control with
''' rounded corners paints the colour BEHIND it in the corners outside its arc (<see cref="ThemeShapes.BackdropColor"/>); without
''' this the corners would show the container's flat colour on top of the lit row. Implemented by <c>CustomPopup</c>.
''' </summary>
Public Interface IBackdropProvider

    ''' <summary>The opaque colour that shows behind <paramref name="k_child"/> right now.</summary>
    Function BackdropColorFor(k_child As Control) As Color

End Interface
