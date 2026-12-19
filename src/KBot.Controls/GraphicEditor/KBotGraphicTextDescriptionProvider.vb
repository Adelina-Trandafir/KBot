Option Strict On
Imports System.ComponentModel
Imports System.Collections.Generic

''' <summary>Exposes the text properties according to the element's current automatic/manual mode.</summary>
Public NotInheritable Class KBotGraphicTextDescriptionProvider
    Inherits TypeDescriptionProvider

    Public Sub New()
        MyBase.New(TypeDescriptor.GetProvider(GetType(KBotGraphicElement)))
    End Sub

    Public Overrides Function GetTypeDescriptor(p_objectType As Type, p_instance As Object) As ICustomTypeDescriptor
        Dim p_parent As ICustomTypeDescriptor = MyBase.GetTypeDescriptor(p_objectType, p_instance)
        Try
            Dim p_text As KBotGraphicText = TryCast(p_instance, KBotGraphicText)
            If p_text Is Nothing Then Return p_parent
            Return New TextDescriptor(p_parent, p_text)
        Catch p_error As Exception
            GlobalErrorLog.Write("KBotGraphicTextDescriptionProvider.GetTypeDescriptor", p_error)
            Return p_parent
        End Try
    End Function

    Private NotInheritable Class TextDescriptor
        Inherits CustomTypeDescriptor

        Private ReadOnly p_text As KBotGraphicText

        Public Sub New(p_parent As ICustomTypeDescriptor, p_element As KBotGraphicText)
            MyBase.New(p_parent)
            p_text = p_element
        End Sub

        Public Overrides Function GetProperties() As PropertyDescriptorCollection
            Return GetProperties(Nothing)
        End Function

        Public Overrides Function GetProperties(p_attributes As Attribute()) As PropertyDescriptorCollection
            Dim p_properties As PropertyDescriptorCollection = MyBase.GetProperties(p_attributes)
            Try
                Dim p_result As New List(Of PropertyDescriptor)(p_properties.Count)
                For Each p_property As PropertyDescriptor In p_properties
                    Dim p_readOnly As Boolean = (p_property.Name = NameOf(KBotGraphicText.Text) AndAlso p_text.UseAutomaticText) OrElse
                        (p_property.Name = NameOf(KBotGraphicText.AutomaticField) AndAlso Not p_text.UseAutomaticText)
                    If p_readOnly Then
                        p_result.Add(TypeDescriptor.CreateProperty(GetType(KBotGraphicText), p_property, ReadOnlyAttribute.Yes))
                    Else
                        p_result.Add(p_property)
                    End If
                Next
                Return New PropertyDescriptorCollection(p_result.ToArray(), True)
            Catch p_error As Exception
                GlobalErrorLog.Write("KBotGraphicTextDescriptionProvider.GetProperties", p_error)
                Return p_properties
            End Try
        End Function
    End Class
End Class
