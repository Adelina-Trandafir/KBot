Option Strict On

' Slice AV02-15 -- GENERATED from the Access report rptOP2 (AVACONT/EXPORT_VBA/Reports/rptOP2_header.txt, the section GroupHeader0 = ONE exemplar of the order of payment) by a script; do not edit by hand.
' Every number is in twips (1/1440 inch) from the top-left corner of the exemplar, as the report has them. The second exemplar is the same with the offset of the section height + the dashed line.

''' <summary>The elements of one exemplar of the PDF «Ordin de plata», in the order the report draws them (slice AV02-15).</summary>
Friend NotInheritable Class OpPdfLayout

    Private Sub New()
    End Sub

    Friend Enum ItemKind
        Rect
        Line
        Label
        Field
        Circle
        Barcode
    End Enum

    Friend NotInheritable Class Item
        Friend ReadOnly Kind As ItemKind
        Friend ReadOnly Left As Integer
        Friend ReadOnly Top As Integer
        Friend ReadOnly Width As Integer
        Friend ReadOnly Height As Integer
        Friend ReadOnly Size As Integer
        Friend ReadOnly Bold As Boolean
        ''' <summary>Access TextAlign: 0 general, 1 left, 2 center, 3 right.</summary>
        Friend ReadOnly Align As Integer
        ''' <summary>A label: its text. A field: the key of the value (empty = an empty box).</summary>
        Friend ReadOnly Text As String

        Friend Sub New(k_kind As ItemKind, k_left As Integer, k_top As Integer, k_width As Integer, k_height As Integer, k_size As Integer, k_bold As Boolean, k_align As Integer, k_text As String)
            Kind = k_kind
            Left = k_left
            Top = k_top
            Width = k_width
            Height = k_height
            Size = k_size
            Bold = k_bold
            Align = k_align
            Text = k_text
        End Sub
    End Class

    Friend Const ExemplarHeight As Integer = 7263
    Friend Const ExemplarWidth As Integer = 10830
    ''' <summary>The section «Detail» between the two exemplars (height) and where its dashed line stands in it.</summary>
    Friend Const SeparatorHeight As Integer = 623
    Friend Const SeparatorLineTop As Integer = 345
    Friend Const SeparatorLineLeft As Integer = 60
    Friend Const SeparatorLineWidth As Integer = 10772

    Friend Shared ReadOnly Items As Item() = {
        New Item(ItemKind.Rect, 0, 0, 10830, 7263, 0, False, 0, ""),
        New Item(ItemKind.Label, 120, 90, 2745, 392, 14, True, 0, "ORDIN DE PLATĂ"),
        New Item(ItemKind.Field, 3636, 113, 1077, 315, 9, False, 2, "nrop"),
        New Item(ItemKind.Label, 3231, 113, 405, 315, 8, True, 0, "Nr."),
        New Item(ItemKind.Field, 5725, 113, 3885, 315, 12, False, 2, "valoare"),
        New Item(ItemKind.Label, 4810, 113, 915, 315, 8, True, 0, "PLĂTIȚI"),
        New Item(ItemKind.Label, 9817, 113, 1035, 315, 10, True, 0, "LEI, adică"),
        New Item(ItemKind.Field, 120, 510, 10596, 315, 9, False, 2, "sumalit"),
        New Item(ItemKind.Rect, 6122, 907, 4706, 3005, 0, False, 0, ""),
        New Item(ItemKind.Rect, 0, 907, 6123, 2665, 0, False, 0, ""),
        New Item(ItemKind.Rect, 6122, 3911, 4706, 851, 0, False, 0, ""),
        New Item(ItemKind.Rect, 6122, 4762, 4706, 2501, 0, False, 0, ""),
        New Item(ItemKind.Field, 1275, 1020, 4740, 315, 9, False, 2, "denunitate"),
        New Item(ItemKind.Label, 120, 1020, 1140, 315, 8, True, 0, "PLĂTITOR"),
        New Item(ItemKind.Field, 2325, 4365, 2370, 315, 9, False, 2, "cfpartener"),
        New Item(ItemKind.Label, 120, 4365, 2205, 315, 8, True, 0, "Cod de identificare fiscală"),
        New Item(ItemKind.Field, 120, 1770, 5895, 315, 9, False, 2, "adresa"),
        New Item(ItemKind.Label, 4695, 1530, 1320, 240, 8, True, 0, "       Adresa"),
        New Item(ItemKind.Field, 4920, 2340, 1095, 315, 9, False, 2, "pbic"),
        New Item(ItemKind.Label, 4920, 2085, 1095, 255, 8, True, 2, "Codul BIC"),
        New Item(ItemKind.Field, 1260, 2340, 3660, 315, 9, False, 2, "contunitate"),
        New Item(ItemKind.Label, 120, 2205, 1140, 450, 8, True, 0, "Cod IBAN" & vbLf & "plătitor"),
        New Item(ItemKind.Field, 675, 2715, 5340, 315, 9, False, 2, "bancaplatitor"),
        New Item(ItemKind.Label, 120, 2715, 570, 315, 8, True, 0, "De la"),
        New Item(ItemKind.Field, 113, 3203, 1980, 315, 9, False, 0, "codangajament"),
        New Item(ItemKind.Label, 113, 2982, 1980, 210, 7, False, 0, "Angajament :  Cod"),
        New Item(ItemKind.Field, 2211, 3203, 567, 315, 9, False, 0, "codindicator"),
        New Item(ItemKind.Label, 2046, 2982, 735, 210, 7, False, 0, "Indicator"),
        New Item(ItemKind.Field, 3288, 3203, 2160, 315, 9, False, 2, "codprogram"),
        New Item(ItemKind.Label, 3288, 2982, 2160, 210, 7, False, 2, "Cod program"),
        New Item(ItemKind.Field, 113, 3911, 5895, 315, 9, False, 2, "denpartener"),
        New Item(ItemKind.Label, 113, 3691, 1140, 225, 8, True, 0, "BENEFICIAR"),
        New Item(ItemKind.Field, 4920, 4740, 1095, 315, 9, False, 2, "bbic"),
        New Item(ItemKind.Label, 4920, 4485, 1095, 255, 8, True, 2, "Codul BIC"),
        New Item(ItemKind.Field, 1260, 4740, 3660, 315, 9, False, 2, "contbeneficiar"),
        New Item(ItemKind.Label, 120, 4605, 1140, 450, 8, True, 0, "Cod IBAN" & vbLf & "beneficiar"),
        New Item(ItemKind.Field, 450, 5100, 5565, 315, 9, False, 2, "bancabeneficiar"),
        New Item(ItemKind.Label, 120, 5100, 345, 315, 8, True, 0, "La"),
        New Item(ItemKind.Field, 2036, 5464, 3975, 315, 9, False, 2, ""),
        New Item(ItemKind.Label, 116, 5389, 1905, 390, 7, False, 0, "Nr. de evidență a plății " & vbLf & "pt. Decizie de impunere/ PV"),
        New Item(ItemKind.Field, 120, 6055, 5895, 630, 8, False, 2, "explicatie"),
        New Item(ItemKind.Label, 120, 5835, 5895, 225, 8, True, 2, "Reprezentând :"),
        New Item(ItemKind.Label, 113, 6689, 345, 315, 10, False, 0, "(1)"),
        New Item(ItemKind.Label, 6236, 3458, 2895, 315, 8, True, 0, "Semnătura  _____________________"),
        New Item(ItemKind.Label, 6240, 3060, 2895, 315, 8, True, 0, "Primirea/ Acceptarea  ____________"),
        New Item(ItemKind.Circle, 9870, 2955, 915, 915, 0, False, 0, ""),
        New Item(ItemKind.Field, 9360, 6885, 360, 315, 9, False, 0, ""),
        New Item(ItemKind.Label, 9360, 6630, 360, 255, 8, True, 0, "EXP."),
        New Item(ItemKind.Field, 7485, 6885, 1650, 315, 9, False, 0, ""),
        New Item(ItemKind.Label, 6180, 6870, 1140, 330, 8, True, 0, "Data debitării"),
        New Item(ItemKind.Label, 10095, 6870, 675, 315, 8, False, 0, "v. 2025"),
        New Item(ItemKind.Label, 6180, 6525, 2895, 315, 8, True, 0, "Semnătura plătitorului și Stamplia"),
        New Item(ItemKind.Line, 6181, 6534, 2901, 0, 0, False, 0, ""),
        New Item(ItemKind.Field, 7485, 5745, 1650, 315, 9, False, 2, "data"),
        New Item(ItemKind.Label, 6180, 5730, 1140, 330, 8, True, 0, "Data emiterii"),
        New Item(ItemKind.Circle, 9870, 5160, 915, 915, 0, False, 0, ""),
        New Item(ItemKind.Label, 6236, 4251, 1575, 315, 8, True, 0, "Tipul transferului"),
        New Item(ItemKind.Field, 8445, 4290, 360, 315, 9, False, 0, ""),
        New Item(ItemKind.Label, 8220, 4035, 870, 255, 8, True, 2, "NORMAL"),
        New Item(ItemKind.Field, 9465, 4290, 360, 315, 9, False, 0, ""),
        New Item(ItemKind.Label, 9240, 4035, 870, 255, 8, True, 2, "URGENT"),
        New Item(ItemKind.Field, 2325, 1395, 2370, 315, 9, False, 2, "cfunitate"),
        New Item(ItemKind.Label, 120, 1395, 2205, 315, 8, True, 0, "Cod de identificare fiscală"),
        New Item(ItemKind.Label, 10065, 3150, 465, 315, 12, True, 0, "L.S."),
        New Item(ItemKind.Label, 10065, 5370, 465, 315, 12, True, 0, "L.S."),
        New Item(ItemKind.Barcode, 6179, 1020, 4596, 1890, 8, False, 0, "")}

End Class
