Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' The classification of a new salary-template article (slice AV04-03): the tree Titlu &gt; Articol &gt; Alineat of the unit's classifications on the
''' chapter's sector+source, with the names of the economic classification nomenclature. A double click on a paragraph (the last level) takes it and
''' closes the window with OK (<see cref="SelectedClsf"/>, NN.NN.NN).
''' </summary>
Public Class SablonSalariiClsfForm

    ''' <summary>The chosen classification, NN.NN.NN; Nothing until one is chosen.</summary>
    Public Property SelectedClsf As String

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <param name="k_clsf">The classifications offered.</param>
    ''' <param name="k_names">The names of the economic classification nomenclature, by six-digit code.</param>
    Public Sub New(k_clsf As IReadOnlyList(Of SablonSalariiClsfInfo), k_names As IReadOnlyDictionary(Of String, String))
        Try
            ArgumentNullException.ThrowIfNull(k_clsf)
            ArgumentNullException.ThrowIfNull(k_names)
            InitializeComponent()
            BuildTree(k_clsf, k_names)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiClsfForm.New", ex)
            Throw
        End Try
    End Sub

    ' Title > article > paragraph. Only the paragraphs carry a Tag (their code), so only they can be chosen.
    Private Sub BuildTree(k_clsf As IReadOnlyList(Of SablonSalariiClsfInfo), k_names As IReadOnlyDictionary(Of String, String))
        tree.Clear()
        Dim k_folder As Image = My.Resources.Resources.folder_open
        Dim k_titles As New Dictionary(Of String, AdvancedTreeControl.TreeItem)(StringComparer.Ordinal)
        Dim k_articles As New Dictionary(Of String, AdvancedTreeControl.TreeItem)(StringComparer.Ordinal)
        Dim k_done As New HashSet(Of String)(StringComparer.Ordinal)
        For Each k_c As SablonSalariiClsfInfo In k_clsf.OrderBy(Function(k_x) k_x.Articol, StringComparer.Ordinal).
                ThenBy(Function(k_x) k_x.Alineat, StringComparer.Ordinal)
            Dim k_code As String = $"{k_c.Articol}.{k_c.Alineat}"
            If Not k_done.Add(k_code) Then Continue For
            Dim k_digits As String = k_c.Articol.Replace(".", String.Empty)
            Dim k_titleCode As String = k_digits.Substring(0, Math.Min(2, k_digits.Length))
            Dim k_title As AdvancedTreeControl.TreeItem = Nothing
            If Not k_titles.TryGetValue(k_titleCode, k_title) Then
                k_title = tree.AddItem($"T|{k_titleCode}", Escape(NameOfCode(k_names, k_titleCode & "0000", "TITLUL " & k_titleCode)),
                                       pLeftIconClosed:=k_folder, pLeftIconOpen:=k_folder, pExpanded:=True)
                k_title.Bold = True
                k_titles(k_titleCode) = k_title
            End If
            Dim k_article As AdvancedTreeControl.TreeItem = Nothing
            If Not k_articles.TryGetValue(k_c.Articol, k_article) Then
                k_article = tree.AddItem($"R|{k_c.Articol}", $"({k_c.Articol}) {Escape(NameOfCode(k_names, k_digits & "00", String.Empty))}", k_title,
                                         pLeftIconClosed:=k_folder, pLeftIconOpen:=k_folder)
                k_articles(k_c.Articol) = k_article
            End If
            Dim k_name As String = NameOfCode(k_names, k_digits & k_c.Alineat, String.Empty)
            Dim k_leaf As AdvancedTreeControl.TreeItem = tree.AddItem(
                $"C|{k_code}", If(k_name.Length = 0, k_code, $"{k_code} - {Escape(k_name)}"), k_article)
            k_leaf.Tag = k_code
            k_leaf.Tooltip = k_name
        Next
        tree.Invalidate()
    End Sub

    Private Shared Function NameOfCode(k_names As IReadOnlyDictionary(Of String, String), k_code As String, k_fallback As String) As String
        Dim k_name As String = Nothing
        If k_names.TryGetValue(k_code, k_name) AndAlso Not String.IsNullOrWhiteSpace(k_name) Then Return k_name.Trim()
        Return k_fallback
    End Function

    ' The tree reads «<» as the start of its markup; names are plain text.
    Private Shared Function Escape(k_text As String) As String
        Return If(k_text, String.Empty).Replace("<", "‹").Replace(">", "›").Replace("~~~", "~ ~ ~")
    End Function

    Private Sub Tree_NodeDoubleClicked(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeDoubleClicked
        Try
            Dim k_code As String = TryCast(k_node?.Tag, String)
            If k_code Is Nothing Then Return
            SelectedClsf = k_code
            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiClsfForm.Tree_NodeDoubleClicked", ex)
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim k_scheme As ThemeScheme = ThemeManager.Current
            BackColor = k_scheme.Palette.BorderColor
            lblIndiciu.ForeColor = k_scheme.Palette.TextDimColor
            ButtonStyles.ApplySecondary(btnRenunta, k_scheme)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiClsfForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
