Imports System.Threading.Tasks
Imports KBot.Common

' Slice ME01-61: the button «Legături e-factură» opens the window where the operator picks, for every evidence operation that Access links to several received
' e-invoices, the invoice that stays linked. It works on what «Citește» already read; the choices are written in EF_PrimiteOperatiiExcluse of the target.
Partial Public Class AvcMigratorForm

    Private Async Sub BtnLegaturiEf_Click(sender As Object, e As EventArgs) Handles btnLegaturiEf.Click
        Try
            Await OpenEfLinksAsync()
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.EfLinksClick", "Fereastra «Legături e-factură» nu a putut fi deschisă.", ex)
        End Try
    End Sub

    Private Async Function OpenEfLinksAsync() As Task
        If _busy Then Return
        If _context Is Nothing Then
            KBotMessage.Show("Apăsați întâi «Citește unitățile bifate».", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim k_step = _steps.OfType(Of AvcEFacturaStep)().FirstOrDefault()
        If k_step Is Nothing Then Throw New InvalidOperationException("Pasul «E-Factura» lipsește din catalog.")
        Dim k_situations As List(Of AvcEfSituation) = Nothing
        Try
            SetBusy(True)
            FillContextFromServer()
            Dim k_contextNow = _context
            Dim k_excluded As Dictionary(Of String, String)
            Using k_cn = k_contextNow.Server.Open(k_contextNow.TargetDatabase)
                If Not AvcEfLinkChoices.TableExists(k_cn) Then
                    KBotMessage.Show($"Tabelul «{AvcEfLinkChoices.TableName}» nu există în baza «{k_contextNow.TargetDatabase}»." & Environment.NewLine &
                                     "Rulați scriptul sql/ME01_61_ef_legaturi_excluse.sql pe server, apoi deschideți din nou fereastra.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                k_excluded = AvcEfLinkChoices.ReadExcluded(k_cn)
            End Using
            Say("Legături e-factură: caut operațiile legate de mai multe facturi...")
            k_situations = Await Task.Run(Function() k_step.ChoiceSituations(k_contextNow, k_excluded.Keys))
        Finally
            SetBusy(False)
        End Try

        If k_situations.Count = 0 Then
            KBotMessage.Show("Nicio operație de evidențiere din unitățile bifate nu este legată în Access de mai multe e-facturi.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim k_target = _context
        Using k_form As New AvcEfLinksForm(k_situations,
            Function(k_toSave As IEnumerable(Of AvcEfSituation))
                Using k_cn = k_target.Server.Open(k_target.TargetDatabase)
                    Return AvcEfLinkChoices.Save(k_cn, k_toSave)
                End Using
            End Function)
            k_form.ShowDialog(Me)
        End Using
        ' the links the migration brings changed: an earlier verification no longer applies
        _report = Nothing
        RefreshMigrateButton()
    End Function

End Class
