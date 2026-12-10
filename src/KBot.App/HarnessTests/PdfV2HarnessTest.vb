#If DEBUG Then
Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.DevHarness

' Adobe/PDF, not destructive (slice PDFV-01): opens the PDFV2 bench -- the copy of the ActiveX viewer with the event-driven
' Save As trap, loading the PDF the operator picks. The signed copy goes to TempPdf, never the original; nothing reaches the
' server; everything the control sees and does is written to Logs\pdfv2.log.
Public NotInheritable Class PdfV2HarnessTest
    Implements IHarnessTest

    Public ReadOnly Property Name As String Implements IHarnessTest.Name
        Get
            Return "PDFV2 — capcană pe evenimente, fără timer de sondare"
        End Get
    End Property
    Public ReadOnly Property Category As String Implements IHarnessTest.Category
        Get
            Return "Adobe/PDF"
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

    Public Function RunAsync(context As HarnessContext, ct As CancellationToken) _
        As Task(Of HarnessTestResult) Implements IHarnessTest.RunAsync
        Try
            Dim k_verdict As DialogResult
            Using k_form As New PdfV2HarnessForm()
                k_verdict = k_form.ShowDialog()
            End Using
            Select Case k_verdict
                Case DialogResult.Yes
                    Return Task.FromResult(HarnessTestResult.Passed("PDFV2: capcana pe evenimente a mers"))
                Case DialogResult.No
                    Return Task.FromResult(HarnessTestResult.Failed("PDFV2 respins de operator (vezi Logs\pdfv2.log)"))
                Case Else
                    Return Task.FromResult(HarnessTestResult.Skipped("închis fără verdict"))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2HarnessTest.RunAsync", ex)
            Return Task.FromResult(HarnessTestResult.Errored(ex))
        End Try
    End Function
End Class
#End If
