Option Strict On
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls

' Slice AV03-04: the buttons of the page in the ribbon of the main window (as the other pages of «Operatii contabile»). AV03-06: «Stat nou»,
' «Modifica denumire» and «Sterge stat» are this page's own.
Partial Public Class SalariiPage

    Public Event RibbonStateChanged As EventHandler Implements ISablonRibbonPage.RibbonStateChanged

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this page takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    ' Slice RBB0-01. While operations are on screen «Adaugare» is «Adauga document» («Stat nou» keeps its own button) and «Modificare» is
    ' «Modifica operatie»; otherwise they are «Stat nou» and «Modifica denumire». «Salveaza» and «Renunta» are the pay roll's.
    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        Select Case e.Action
            Case KBotRibbonAction.Add
                If InOperations Then
                    e.Show(Not _busy AndAlso ActiveData() IsNot Nothing, "Adaugă document", "Înregistrează într-un document nou rândurile bifate.")
                Else
                    e.Show(_bound AndAlso Not _busy, "Stat nou", "Începe un stat de salarii pe o formă, lună și an.")
                End If
            Case KBotRibbonAction.Modify
                If Not InOperations Then
                    e.Show(_stat IsNot Nothing AndAlso _stat.Antet.IdStat.HasValue AndAlso Not (_busy OrElse _salvareIncerta),
                           "Modifică denumire", "Schimbă luna, anul și explicația statului deschis.")
                ElseIf ChosenDocument(_opKind) IsNot Nothing Then
                    e.Show(Not _busy AndAlso ChosenOperation() IsNot Nothing, "Modifică operație", "Deschide operația aleasă în editorul de note.")
                End If
            Case KBotRibbonAction.Save, KBotRibbonAction.Discard
                If Not InOperations Then
                    OperatiiRibbon.Answer(e,
                                          _stat IsNot Nothing AndAlso Not (_busy OrElse _salvareIncerta),
                                          _stat IsNot Nothing AndAlso Not _busy)
                End If
        End Select
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Add(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.AddClicked
        Try
            If InOperations Then
                AddDocumentFromRibbon()
            Else
                NewFromRibbon()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.Actions_Add", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Modify(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.ModifyClicked
        Try
            If InOperations Then
                EditOperationFromRibbon()
            Else
                RenameFromRibbon()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.Actions_Modify", ex)
        End Try
    End Sub

    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        SaveFromRibbon()
    End Sub

    Private Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.DiscardClicked
        Try
            FlushTyped()
            DiscardStat()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.Actions_Discard", ex)
        End Try
    End Sub

    Public Function RibbonState(k_key As String) As ViewButtonState Implements IOperatiiRibbonPage.RibbonState
        Select Case k_key
            Case OperatiiRibbon.KeyNewStat
                If Not InOperations Then Return ViewButtonState.Hidden   ' it is «Adaugare» then
                Return Usable(_bound AndAlso Not _busy)
            Case OperatiiRibbon.KeyDeleteOperation
                If ChosenDocument(_opKind) Is Nothing Then Return ViewButtonState.Hidden
                Return Usable(Not _busy AndAlso ChosenOperation() IsNot Nothing)
            Case OperatiiRibbon.KeyDeleteDocument
                If ChosenDocument(_opKind) Is Nothing Then Return ViewButtonState.Hidden
                Return Usable(Not _busy)
            Case OperatiiRibbon.KeyDeleteStat
                If InOperations Then Return ViewButtonState.Hidden
                Return Usable(_stat IsNot Nothing AndAlso _stat.Antet.IdStat.HasValue AndAlso Not (_busy OrElse _salvareIncerta))
            Case Else
                Return OperatiiRibbon.StateOf(k_key)
        End Select
    End Function

    Private Shared Function Usable(k_can As Boolean) As ViewButtonState
        Return If(k_can, ViewButtonState.Enabled, ViewButtonState.Dimmed)
    End Function

    ' UI boundary (ribbon click, passed by the window): log and swallow.
    Public Sub RunRibbon(k_key As String) Implements IOperatiiRibbonPage.RunRibbon
        Try
            If RibbonState(k_key) <> ViewButtonState.Enabled Then Return
            Select Case k_key
                Case OperatiiRibbon.KeyNewStat
                    NewFromRibbon()
                Case OperatiiRibbon.KeyDeleteStat
                    DeleteFromRibbon()
                Case OperatiiRibbon.KeyDeleteOperation
                    DeleteOperationFromRibbon()
                Case OperatiiRibbon.KeyDeleteDocument
                    DeleteDocumentFromRibbon()
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.RunRibbon", ex)
        End Try
    End Sub

    ' An amount still in its box is taken (and calculated) now.
    Public Sub FlushTyped() Implements ISablonRibbonPage.FlushTyped
        Try
            If _stat Is Nothing OrElse _busy Then Return   ' locked: nothing can be half typed
            gridAng.CommitPendingEdit()
            gridLinii.CommitPendingEdit()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.FlushTyped", ex)
            Throw
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub SaveFromRibbon()
        Try
            FlushTyped()
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.SaveFromRibbon", ex)
        End Try
    End Sub

End Class
