Imports KBot.Migrator

' Slices ME01-40 / ME01-41: the buttons «Tabele citite», «Detalii E-Factura» and «Randuri cu probleme», beside «Raport HTML».
Partial Public Class AvcMigratorForm

    ''' <summary>After «Citeste», while nothing runs, when the reading kept at least one table.</summary>
    Private Function TablesAvailable() As Boolean
        Return Not _busy AndAlso _context IsNot Nothing AndAlso _context.ReadLog.Tables.Count > 0
    End Function

    ''' <summary>After «Verifica», while nothing runs, when it found at least one error or warning and the units read are still the ones verified.</summary>
    Private Function RowsAvailable() As Boolean
        Return Not _busy AndAlso _context IsNot Nothing AndAlso _reportVerified AndAlso _reportFindings IsNot Nothing AndAlso
               _reportFindings.Any(Function(k_f) k_f.Severity <> FindingClass.Informativ)
    End Function

    ''' <summary>After a «Verifica» that went through the E-Factura step, while nothing runs.</summary>
    Private Function EfDetailsAvailable() As Boolean
        Return Not _busy AndAlso _context IsNot Nothing AndAlso _reportVerified AndAlso _context.EfTables.Count > 0
    End Function

    Private Sub BtnDetaliiEf_Click(sender As Object, e As EventArgs) Handles btnDetaliiEf.Click
        Try
            If Not EfDetailsAvailable() Then Return
            Using k_form As New AvcEfDetailsForm(_context.EfTables)
                k_form.ShowDialog(Me)
            End Using
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.EfDetails", "Fereastra detaliilor E-Factura nu a putut fi deschisă.", ex)
        End Try
    End Sub

    Private Sub BtnTabele_Click(sender As Object, e As EventArgs) Handles btnTabele.Click
        Try
            If Not TablesAvailable() Then Return
            Using k_form As New AvcTablesForm(_context)
                k_form.ShowDialog(Me)
            End Using
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.Tables", "Fereastra tabelelor citite nu a putut fi deschisă.", ex)
        End Try
    End Sub

    Private Sub BtnRanduri_Click(sender As Object, e As EventArgs) Handles btnRanduri.Click
        Try
            If Not RowsAvailable() Then Return
            Using k_form As New AvcRowsForm(_reportFindings, _context)
                k_form.ShowDialog(Me)
            End Using
        Catch ex As Exception
            ShowOperationError("AvcMigratorForm.Rows", "Fereastra rândurilor cu probleme nu a putut fi deschisă.", ex)
        End Try
    End Sub

End Class
