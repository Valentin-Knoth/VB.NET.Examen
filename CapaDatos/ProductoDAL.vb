Imports System.Data.SqlClient
Imports System.Configuration
Imports CapaModelo
Imports System.Collections.Generic
Imports System.Data

Public Class ProductoDAL

    Private Shared Function ObtenerConexion() As SqlConnection
        Dim cadena = ConfigurationManager.ConnectionStrings("ConexionDB").ConnectionString
        Return New SqlConnection(cadena)
    End Function

    Public Shared Function ObtenerTodos() As List(Of Producto)
        Dim lista As New List(Of Producto)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("SELECT * FROM productos", conn)
            Dim reader = cmd.ExecuteReader()
            While reader.Read()
                Dim p As New Producto With {
                    .ID = reader("ID"),
                    .Nombre = reader("Nombre").ToString(),
                    .Precio = Convert.ToDecimal(reader("Precio")),
                    .Categoria = reader("Categoria").ToString()
                }
                lista.Add(p)
            End While
        End Using
        Return lista
    End Function

    Public Shared Sub Insertar(p As Producto)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("INSERT INTO productos (Nombre, Precio, Categoria) VALUES (@Nombre, @Precio, @Categoria)", conn)
            cmd.Parameters.AddWithValue("@Nombre", p.Nombre)
            cmd.Parameters.AddWithValue("@Precio", p.Precio)
            cmd.Parameters.AddWithValue("@Categoria", p.Categoria)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Shared Sub Actualizar(p As Producto)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("UPDATE productos SET Nombre=@Nombre, Precio=@Precio, Categoria=@Categoria WHERE ID=@ID", conn)
            cmd.Parameters.AddWithValue("@ID", p.ID)
            cmd.Parameters.AddWithValue("@Nombre", p.Nombre)
            cmd.Parameters.AddWithValue("@Precio", p.Precio)
            cmd.Parameters.AddWithValue("@Categoria", p.Categoria)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Shared Sub Eliminar(id As Integer)
        Using conn = ObtenerConexion()
            conn.Open()
            Dim cmd As New SqlCommand("DELETE FROM productos WHERE ID=@ID", conn)
            cmd.Parameters.AddWithValue("@ID", id)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Shared Function ObtenerVentasMensualesPorProducto() As DataTable
        Dim dt As New DataTable()
        Using conn = New SqlConnection(ConfigurationManager.ConnectionStrings("ConexionDB").ConnectionString)
            conn.Open()
            Dim query As String = "
                SELECT 
                    p.Nombre AS Producto,
                    YEAR(v.Fecha) AS Año,
                    MONTH(v.Fecha) AS Mes,
                    SUM(dv.Cantidad) AS CantidadVendida
                FROM ventasitems dv
                INNER JOIN Productos p ON p.ID = dv.IDProducto
                INNER JOIN Ventas v ON v.ID = dv.IDVenta
                GROUP BY p.Nombre, YEAR(v.Fecha), MONTH(v.Fecha)
                ORDER BY p.Nombre, Año, Mes"
            Using da As New SqlDataAdapter(query, conn)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

End Class
