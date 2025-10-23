
Imports System.Windows.Forms

Public Class frm_principal
    Private Sub MostrarVista(control As UserControl)
        pnl_vistas.Controls.Clear()
        control.Dock = DockStyle.Fill
        pnl_vistas.Controls.Add(control)
    End Sub

    Private Sub btnClientes_Click(sender As Object, e As EventArgs) Handles btn_clientes.Click
        MostrarVista(New uForm_clientes())
    End Sub

    Private Sub btnProductos_Click(sender As Object, e As EventArgs) Handles btn_productos.Click
        MostrarVista(New uForm_productos())
    End Sub
    Private Sub btnVentas_Click(sender As Object, e As EventArgs) Handles btn_ventas.Click
        MostrarVista(New uForm_ventas())
    End Sub

    Private Sub Frm_principal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarVista(New uForm_clientes())
    End Sub

End Class