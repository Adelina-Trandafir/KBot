Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms

' Controls/UI, safe: opens the ClasificatiiCombo bench (slice CC00-01) -- the control with a readout of its text, selection and event counters,
' a property grid bound to it (or to the settings of one of two classification columns), and a KBotDataView whose two combo columns use the
' same tree as their cell editor. NOT destructive, needs no live connection; the sample classifications are made up. The theme is put back on close.
Public NotInheritable Class ClasificatiiComboPlaygroundTest
    Implements IHarnessTest

    Public ReadOnly Property Name As String Implements IHarnessTest.Name
        Get
            Return "ClasificatiiCombo - proprietati si grila (playground)"
        End Get
    End Property
    Public ReadOnly Property Category As String Implements IHarnessTest.Category
        Get
            Return "Controls/UI"
        End Get
    End Property
    Public ReadOnly Property RequiresLiveConnection As Boolean Implements IHarnessTest.RequiresLiveConnection
        Get
            Return False
        End Get
    End Property
    Public ReadOnly Property IsDestructive As Boolean Implements IHarnessTest.IsDestructive
        Get
            Return False
        End Get
    End Property

    Public Function RunAsync(context As HarnessContext, ct As CancellationToken) As Task(Of HarnessTestResult) Implements IHarnessTest.RunAsync
        Dim verdict As DialogResult
        Using f As New ClasificatiiComboPlaygroundForm(AddressOf context.Log)
            verdict = f.ShowDialog()
        End Using
        Select Case verdict
            Case DialogResult.OK
                Return Task.FromResult(HarnessTestResult.Passed("ClasificatiiCombo OK"))
            Case DialogResult.Cancel
                Return Task.FromResult(HarnessTestResult.Failed("ClasificatiiCombo respins de operator"))
            Case Else
                Return Task.FromResult(HarnessTestResult.Skipped("inchis fara verdict"))
        End Select
    End Function
End Class
