Imports System.Collections.Generic

Public Class Venta
    Public Property ID As Integer
    Public Property IDCliente As Integer
    Public Property Fecha As Date
    Public Property Cliente As String
    Public Property Total As Decimal

    Public Property Items As List(Of DetalleVenta)
End Class
