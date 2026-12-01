Option Strict On
Imports System.Windows.Forms
Imports KBot.Common

' Slice AV03-04: the buttons of the page in the ribbon of the main window (as the other pages of «Operatii contabile»). AV03-06: «Stat nou»,
' «Modifica denumire» and «Sterge stat» are this page's own.
Partial Public Class SalariiPage

    Public Event RibbonStateChanged As EventHandler Implements ISablonRibbonPage.RibbonStateChanged

    Public Function RibbonState(k_key As String) As ViewButtonState Implements ISablonRibbonPage.RibbonState
        Select Case k_key
            Case OperatiiRibbon.KeyNewStat
                Return Usable(_bound AndAlso Not _busy)
            Case OperatiiRibbon.KeyAddDocument
                If Not InOperations Then Return ViewButtonState.Hidden
                Return Usable(Not _busy AndAlso ActiveData() IsNot Nothing)
            Case OperatiiRibbon.KeyEditOperation, OperatiiRibbon.KeyDeleteOperation
                If ChosenDocument(_opKind) Is Nothing Then Return ViewButtonState.Hidden
                Return Usable(Not _busy AndAlso ChosenOperation() IsNot Nothing)
            Case OperatiiRibbon.KeyDeleteDocument
                If ChosenDocument(_opKind) Is Nothing Then Return ViewButtonState.Hidden
                Return Usable(Not _busy)
            Case OperatiiRibbon.KeyRenameStat, OperatiiRibbon.KeyDeleteStat
                If InOperations Then Return ViewButtonState.Hidden
                Return Usable(_stat IsNot Nothing AndAlso _stat.Antet.IdStat.HasValue AndAlso Not (_busy OrElse _salvareIncerta))
            Case Else
                If InOperations Then Return ViewButtonState.Hidden
                Return OperatiiRibbon.StateOf(k_key,
                                              _stat IsNot Nothing AndAlso Not (_busy OrElse _salvareIncerta),
                                              _stat IsNot Nothing AndAlso Not _busy)
        End Select
    End Function

    Private Shared Function Usable(k_can As Boolean) As ViewButtonState
        Return If(k_can, ViewButtonState.Enabled, ViewButtonState.Dimmed)
    End Function

    ' UI boundary (ribbon click, passed by the window): log and swallow.
    Public Sub RunRibbon(k_key As String) Implements ISablonRibbonPage.RunRibbon
        Try
            If RibbonState(k_key) <> ViewButtonState.Enabled Then Return
            Select Case k_key
                Case OperatiiRibbon.KeySave
                    SaveFromRibbon()
                Case OperatiiRibbon.KeyDiscard
                    FlushTyped()
                    DiscardStat()
                Case OperatiiRibbon.KeyNewStat
                    NewFromRibbon()
                Case OperatiiRibbon.KeyRenameStat
                    RenameFromRibbon()
                Case OperatiiRibbon.KeyDeleteStat
                    DeleteFromRibbon()
                Case OperatiiRibbon.KeyAddDocument
                    AddDocumentFromRibbon()
                Case OperatiiRibbon.KeyEditOperation
                    EditOperationFromRibbon()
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
