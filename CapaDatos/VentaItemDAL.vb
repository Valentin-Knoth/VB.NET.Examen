Imports System.Data.SqlClient
Imports System.Configuration
Imports CapaModelo
Imports System.Collections.Generic

Public Class VentaItemDAL

    Private Shared Function ObtenerConexion() As SqlConnection
        Dim cadena = ConfigurationManager.ConnectionStrings("ConexionDB").ConnectionString
        Return New SqlConnection(cadena)
    End Function

    Public Shared Function ObtenerPorVenta(idVenta As Integer) As List(Of DetalleVenta)
        Dim lista As New List(Of DetalleVenta)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("SELECT vi.*, p.Nombre as 'NombreProducto' FROM ventasitems vi JOIN productos p ON p.ID = vi.IDProducto WHERE IDVenta = @IDVenta", conn)
            cmd.Parameters.AddWithValue("@IDVenta", idVenta)
            Dim reader = cmd.ExecuteReader()
            While reader.Read()
                Dim item As New DetalleVenta With {
                    .ID = reader("ID"),
                    .IDVenta = reader("IDVenta"),
                    .IDProducto = reader("IDProducto"),
                    .NombreProducto = reader("NombreProducto"),
                    .PrecioUnitario = Convert.ToDecimal(reader("PrecioUnitario")),
                    .Cantidad = reader("Cantidad")
                }
                lista.Add(item)
            End While
        End Using
        Return lista
    End Function

    Public Shared Sub Insertar(item As DetalleVenta)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("INSERT INTO ventasitems (IDVenta, IDProducto, PrecioUnitario, Cantidad, PrecioTotal) VALUES (@IDVenta, @IDProducto, @PrecioUnitario, @Cantidad, @PrecioTotal)", conn)
            cmd.Parameters.AddWithValue("@IDVenta", item.IDVenta)
            cmd.Parameters.AddWithValue("@IDProducto", item.IDProducto)
            cmd.Parameters.AddWithValue("@PrecioUnitario", item.PrecioUnitario)
            cmd.Parameters.AddWithValue("@Cantidad", item.Cantidad)
            cmd.Parameters.AddWithValue("@PrecioTotal", item.PrecioTotal)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Shared Sub EliminarPorVenta(idVenta As Integer)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("DELETE FROM ventasitems WHERE IDVenta=@IDVenta", conn)
            cmd.Parameters.AddWithValue("@IDVenta", idVenta)
            cmd.ExecuteNonQuery()
        End Using
    End Sub
    Public Shared Function ObtenerDetalleVenta(idVenta As Integer) As List(Of DetalleVenta)
        Dim lista As New List(Of DetalleVenta)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim query As String =
            "SELECT vi.ID, vi.IDVenta, vi.IDProducto, p.Nombre AS NombreProducto, \
                    vi.PrecioUnitario, vi.Cantidad, vi.PrecioTotal\n             FROM ventasitems vi\n             INNER JOIN productos p ON vi.IDProducto = p.ID\n             WHERE vi.IDVenta = @IDVenta"

            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@IDVenta", idVenta)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim detalle As New DetalleVenta With {
                            .ID = Convert.ToInt32(reader("ID")),
                            .IDVenta = Convert.ToInt32(reader("IDVenta")),
                            .IDProducto = Convert.ToInt32(reader("IDProducto")),
                            .NombreProducto = reader("NombreProducto").ToString(),
                            .PrecioUnitario = Convert.ToDecimal(reader("PrecioUnitario")),
                            .Cantidad = Convert.ToInt32(reader("Cantidad"))
                        }
                        lista.Add(detalle)
                    End While
                End Using
            End Using
        End Using
        Return lista
    End Function

End Class
