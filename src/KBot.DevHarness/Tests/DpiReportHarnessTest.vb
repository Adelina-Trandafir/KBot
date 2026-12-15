Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms

' Controls/UI, safe: opens the DPI report window (slice 0066-04). The operator presses the run
' button; a probe window replaying the header band of the budget orders window and a matrix of text
' box / combo / date box / button opens three times (restamped as saved at 96, 120 and 144 dpi),
' measures itself on the screen it is on and appends the numbers to Logs\dpi_report.txt. The file
' is never deleted by itself; the window has a delete button. Not destructive, no live connection.
Public NotInheritable Class DpiReportHarnessTest
    Implements IHarnessTest

    Public ReadOnly Property Name As String Implements IHarnessTest.Name
        Get
            Return "Raport DPI — casete, combo, date, tabele, containere (0066-04)"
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
        Using f As New DpiReportForm(AddressOf context.Log)
            f.ShowDialog()
        End Using
        Return Task.FromResult(HarnessTestResult.Skipped("raportul se citește din Logs\dpi_report.txt"))
    End Function
End Class
