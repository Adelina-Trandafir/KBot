Option Strict On
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' Slice CC00-01: fills a <see cref="ClasificatiiCombo"/> from the classifications of the database. The control knows no domain class, so this is the one
''' place that turns a <see cref="Clasificatie"/> and the names of the upper levels of a <see cref="ClasificatiiCatalog"/> into its own models.
''' </summary>
Public NotInheritable Class ClasificatiiComboFeed

    Private Sub New()
    End Sub

    ''' <summary>The combo's models for <paramref name="k_items"/>; each keeps the domain object in <see cref="ClasificatiiComboItem.Tag"/>.</summary>
    Public Shared Function ToItems(k_items As IEnumerable(Of Clasificatie)) As List(Of ClasificatiiComboItem)
        ArgumentNullException.ThrowIfNull(k_items)
        Dim k_list As New List(Of ClasificatiiComboItem)()
        For Each k_c As Clasificatie In k_items
            k_list.Add(New ClasificatiiComboItem With {
                .IdClsf = k_c.IdClsf,
                .Clsf = k_c.Clsf,
                .Denumire = k_c.Denumire,
                .Capitol = k_c.Capitol,
                .Subcapitol = k_c.Subcapitol,
                .Articol = k_c.Articol,
                .Alineat = k_c.Alineat,
                .Ss = k_c.Ss,
                .Tag = k_c})
        Next
        Return k_list
    End Function

    ' ── The shapes the windows already hold (the domain object stays in Tag; the code is cut into its levels) ──

    ''' <summary>A classification of the "Facturi si plati" / "Burse" windows.</summary>
    Public Shared Function FromFacturiPlati(k_c As FacturiPlatiClasificatie) As ClasificatiiComboItem
        ArgumentNullException.ThrowIfNull(k_c)
        Return ClasificatiiComboItem.FromCode(k_c.IdClsf, k_c.Clsf, k_c.Denumire, String.Empty, k_c)
    End Function

    ''' <summary>Slice OP01-01: a classification of the payer's account of an order of payment («Ordine de plata»).</summary>
    Public Shared Function FromOpuri(k_c As OpuriClasificatie) As ClasificatiiComboItem
        ArgumentNullException.ThrowIfNull(k_c)
        Return ClasificatiiComboItem.FromCode(k_c.IdClsf, k_c.Clsf, k_c.Denumire, String.Empty, k_c)
    End Function

    ''' <summary>A classification of an e-invoice booking; those the supplier is set up with are also listed in the group of the preferred ones.</summary>
    Public Shared Function FromContari(k_c As EFacturaContariClsf) As ClasificatiiComboItem
        ArgumentNullException.ThrowIfNull(k_c)
        Dim k_item As ClasificatiiComboItem = ClasificatiiComboItem.FromCode(k_c.IdClsf, k_c.Clsf, k_c.Denumire, String.Empty, k_c)
        k_item.Preferred = k_c.AlePartenerului
        Return k_item
    End Function

    ''' <summary>A classification of a template line (its sector + source is the item's source).</summary>
    Public Shared Function FromSablon(k_c As SablonClsfInfo) As ClasificatiiComboItem
        ArgumentNullException.ThrowIfNull(k_c)
        Return ClasificatiiComboItem.FromCode(k_c.IdClsf, k_c.Clsf, k_c.Denumire, k_c.SursaSector, k_c)
    End Function

    ''' <summary>A classification of the manual note window (<c>Cod</c> is the full code).</summary>
    Public Shared Function FromAlegere(k_c As NotaManualaAlegere) As ClasificatiiComboItem
        ArgumentNullException.ThrowIfNull(k_c)
        Return ClasificatiiComboItem.FromCode(k_c.Id, k_c.Cod, k_c.Denumire, String.Empty, k_c)
    End Function

    ''' <summary>A classification of section A of the DDF.</summary>
    Public Shared Function FromDdf(k_c As DdfClasificatie) As ClasificatiiComboItem
        ArgumentNullException.ThrowIfNull(k_c)
        Return ClasificatiiComboItem.FromCode(k_c.IdClsf, k_c.Clsf, k_c.Denumire, k_c.Ss, k_c)
    End Function

    ''' <summary>A classification an angajament holds as an indicator (it must have its id).</summary>
    Public Shared Function FromIndicator(k_i As EFacturaKeIndicator) As ClasificatiiComboItem
        ArgumentNullException.ThrowIfNull(k_i)
        Return ClasificatiiComboItem.FromCode(k_i.IdClsf.GetValueOrDefault(), k_i.Clsf, k_i.Denumire, k_i.Ss, k_i)
    End Function

    ''' <summary>The names of the upper levels of <paramref name="k_catalog"/>, as the combo wants them (the same keys as the catalog's).</summary>
    Public Shared Function ToNames(k_catalog As ClasificatiiCatalog) As ClasificatiiComboNames
        ArgumentNullException.ThrowIfNull(k_catalog)
        Return New ClasificatiiComboNames With {
            .Capitol = New Dictionary(Of String, String)(k_catalog.CapitolNames, StringComparer.Ordinal),
            .Subcapitol = New Dictionary(Of String, String)(k_catalog.SubcapitolNames, StringComparer.Ordinal),
            .Titlu = New Dictionary(Of String, String)(k_catalog.TitluNames, StringComparer.Ordinal),
            .Articol = New Dictionary(Of String, String)(k_catalog.ArticolNames, StringComparer.Ordinal),
            .Ss = New Dictionary(Of String, String)(k_catalog.SsNames, StringComparer.Ordinal)}
    End Function

    ''' <summary>Puts <paramref name="k_items"/> (the whole catalog, or the part a window works on) in <paramref name="k_combo"/>, with the names of <paramref name="k_catalog"/>.</summary>
    Public Shared Sub Fill(k_combo As ClasificatiiCombo, k_catalog As ClasificatiiCatalog, k_items As IEnumerable(Of Clasificatie))
        ArgumentNullException.ThrowIfNull(k_combo)
        k_combo.SetClasificatii(ToItems(k_items), ToNames(k_catalog))
    End Sub
End Class
