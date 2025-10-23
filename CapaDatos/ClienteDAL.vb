Imports System.Collections.Generic
Imports System.Configuration
Imports System.Data.SqlClient
Imports CapaModelo

Public Class ClienteDAL


    Private Shared Function ObtenerConexion() As SqlConnection
        Dim cadena As String = ConfigurationManager.ConnectionStrings("ConexionDB").ConnectionString
        Return New SqlConnection(cadena)
    End Function


    Public Shared Function ObtenerTodos() As List(Of Cliente)
        Dim lista As New List(Of Cliente)
        Using conn As SqlConnection = ObtenerConexion()
            conn.Open()
            Dim query As String = "SELECT * FROM clientes"
            Using cmd As New SqlCommand(query, conn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        lista.Add(New Cliente With {
                            .ID = Convert.ToInt32(reader("ID")),
                            .Cliente = reader("Cliente").ToString(),
                            .Telefono = reader("Telefono").ToString(),
                            .Correo = reader("Correo").ToString()
                        })
                    End While
                End Using
            End Using
        End Using
        Return lista
    End Function

    Public Shared Sub Insertar(cliente As Cliente)
        Using conn As SqlConnection = ObtenerConexion()
            conn.Open()
            Dim query As String = "INSERT INTO clientes (Cliente, Telefono, Correo) VALUES (@Cliente, @Telefono, @Correo)"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Cliente", cliente.Cliente)
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono)
                cmd.Parameters.AddWithValue("@Correo", cliente.Correo)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Shared Sub Actualizar(cliente As Cliente)
        Using conn As SqlConnection = ObtenerConexion()
            conn.Open()
            Dim query As String = "UPDATE clientes SET Cliente = @Cliente, Telefono = @Telefono, Correo = @Correo WHERE ID = @ID"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@ID", cliente.ID)
                cmd.Parameters.AddWithValue("@Cliente", cliente.Cliente)
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono)
                cmd.Parameters.AddWithValue("@Correo", cliente.Correo)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Shared Sub Eliminar(id As Integer)
        Using conn As SqlConnection = ObtenerConexion()
            conn.Open()
            Dim query As String = "DELETE FROM clientes WHERE ID = @ID"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@ID", id)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class
