#If DEBUG Then
Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.DevHarness

' Slice CAB0-05, Adobe/PDF: opens the CAB correction note bench (CabNoteHarnessForm). NOT destructive: only 000_DEMO,
' only signed documents are sent and only to the bench table (KBOT_BANC_PDF); the real note is never written.
Public NotInheritable Class CabNoteHarnessTest
    Implements IHarnessTest

    Public ReadOnly Property Name As String Implements IHarnessTest.Name
        Get
            Return "Nota corecție CAB — semnare, formular pregătit, XML (tabela de probă)"
        End Get
    End Property
    Public ReadOnly Property Category As String Implements IHarnessTest.Category
        Get
            Return "Adobe/PDF"
        End Get
    End Property
    Public ReadOnly Property RequiresLiveConnection As Boolean Implements IHarnessTest.RequiresLiveConnection
        Get
            ' The bench logs in by itself.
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
            Using f As New CabNoteHarnessForm(context.GetService(Of IApiClient)(),
                                              context.GetService(Of SessionContext)(),
                                              context.GetService(Of Func(Of LoginForm))(),
                                              AddressOf context.Log)
                k_verdict = f.ShowDialog()
            End Using
            Select Case k_verdict
                Case DialogResult.Yes
                    Return Task.FromResult(HarnessTestResult.Passed("nota se semnează și a doua oară"))
                Case DialogResult.No
                    Return Task.FromResult(HarnessTestResult.Failed("respins de operator"))
                Case Else
                    Return Task.FromResult(HarnessTestResult.Skipped("închis fără verdict"))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteHarnessTest.RunAsync", ex)
            Return Task.FromResult(HarnessTestResult.Errored(ex))
        End Try
    End Function
End Class
#End If
