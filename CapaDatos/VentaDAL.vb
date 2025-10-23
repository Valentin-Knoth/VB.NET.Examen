Imports System.Data.SqlClient
Imports System.Configuration
Imports CapaModelo
Imports System.Collections.Generic

Public Class VentaDAL

    Private Shared Function ObtenerConexion() As SqlConnection
        Dim cadena = ConfigurationManager.ConnectionStrings("ConexionDB").ConnectionString
        Return New SqlConnection(cadena)
    End Function

    Public Shared Function ObtenerTodos() As List(Of Venta)
        Dim lista As New List(Of Venta)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("SELECT V.*, C.Cliente FROM Ventas V INNER JOIN clientes C ON C.ID = V.IDCliente", conn)
            Dim reader = cmd.ExecuteReader()
            While reader.Read()
                Dim v As New Venta With {
                    .ID = Convert.ToInt32(reader("ID")),
                    .IDCliente = Convert.ToInt32(reader("IDCliente")),
                    .Cliente = reader("Cliente").ToString(),
                    .Fecha = Convert.ToDateTime(reader("Fecha")),
                    .Total = Convert.ToDecimal(reader("Total"))
                }
                lista.Add(v)
            End While

        End Using
        Return lista
    End Function

    Public Shared Function Insertar(v As Venta) As Integer
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("INSERT INTO ventas (IDCliente, Fecha, Total) OUTPUT INSERTED.ID VALUES (@IDCliente, @Fecha, @Total)", conn)
            cmd.Parameters.AddWithValue("@IDCliente", v.IDCliente)
            cmd.Parameters.AddWithValue("@Fecha", v.Fecha)
            cmd.Parameters.AddWithValue("@Total", v.Total)
            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using
    End Function

    Public Shared Sub Actualizar(v As Venta)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("UPDATE ventas SET IDCliente=@IDCliente, Fecha=@Fecha, Total=@Total WHERE ID=@ID", conn)
            cmd.Parameters.AddWithValue("@ID", v.ID)
            cmd.Parameters.AddWithValue("@IDCliente", v.IDCliente)
            cmd.Parameters.AddWithValue("@Fecha", v.Fecha)
            cmd.Parameters.AddWithValue("@Total", v.Total)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Shared Sub Eliminar(id As Integer)
        Using conn = ObtenerConexion()
            conn.Open()
            ' Primero elimina los detalles
            Using cmdDetalle As New SqlCommand("DELETE FROM ventas WHERE ID=@ID", conn)
                cmdDetalle.Parameters.AddWithValue("@ID", id)
                cmdDetalle.ExecuteNonQuery()
            End Using
            ' Luego elimina la venta
            Using cmdVenta As New SqlCommand("DELETE FROM ventasitems WHERE IDVenta=@ID", conn)
                cmdVenta.Parameters.AddWithValue("@ID", id)
                cmdVenta.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Class
