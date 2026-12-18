#If DEBUG Then
Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.DevHarness

Public NotInheritable Class CfpStampHarnessTest
    Implements IHarnessTest

    Public ReadOnly Property Name As String Implements IHarnessTest.Name
        Get
            Return "Ștampilă CFP — configurare Adobe și ordonanțare locală (ADB0-07)"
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

    Public Function RunAsync(p_context As HarnessContext, p_token As CancellationToken) As Task(Of HarnessTestResult) Implements IHarnessTest.RunAsync
        Try
            Using p_form As New CfpStampHarnessForm(AddressOf p_context.Log)
                Select Case p_form.ShowDialog()
                    Case DialogResult.Yes
                        Return Task.FromResult(HarnessTestResult.Passed("Aspectul CFP a fost aprobat de operator."))
                    Case DialogResult.No
                        Return Task.FromResult(HarnessTestResult.Failed("Aspectul CFP a fost respins de operator."))
                    Case Else
                        Return Task.FromResult(HarnessTestResult.Skipped("Închis fără verdict."))
                End Select
            End Using
        Catch p_error As Exception
            GlobalErrorLog.Write("CfpStampHarnessTest.RunAsync", p_error)
            Return Task.FromResult(HarnessTestResult.Errored(p_error))
        End Try
    End Function
End Class
#End If
