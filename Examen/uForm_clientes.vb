Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports CapaDatos
Imports CapaModelo

Public Class uForm_clientes
    Dim ListaCliente As List(Of Cliente)
    Dim ID As Integer

    Private Sub uForm_clientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ListaCliente = ClienteDAL.ObtenerTodos()
        dgv_clientes.DataSource = ListaCliente
        dgv_clientes.Columns("ID").Visible = False
        cmb_filtrar.SelectedIndex = 0
        dgv_clientes.CurrentCell = Nothing
        AlternarBotones(False)
        ResetearCampos()
        AplicarEstiloFormulario()

    End Sub

    Private Sub ResetearCampos()
        txt_cliente.Text = ""
        txt_correo.Text = ""
        txt_telefono.Text = ""
        ID = Nothing
        dgv_clientes.ClearSelection()
    End Sub

    Private Sub AlternarBotones(modoEdicion As Boolean)
        btn_agregar.Enabled = Not modoEdicion
        btn_modificar.Enabled = modoEdicion
        btn_eliminar.Enabled = modoEdicion
    End Sub

    Private Sub btn_agregar_Click(sender As Object, e As EventArgs) Handles btn_agregar.Click
        Dim nuevoCliente As New Cliente With {
            .Cliente = txt_cliente.Text,
            .Correo = txt_correo.Text,
            .Telefono = txt_telefono.Text
        }

        ClienteDAL.Insertar(nuevoCliente)
        ListaCliente = ClienteDAL.ObtenerTodos()
        dgv_clientes.DataSource = Nothing
        dgv_clientes.DataSource = ListaCliente
        dgv_clientes.Columns("ID").Visible = False

        ResetearCampos()
        AlternarBotones(False)
    End Sub

    Private Sub btn_modificar_Click(sender As Object, e As EventArgs) Handles btn_modificar.Click
        Dim clienteModificado As New Cliente With {
            .ID = ID,
            .Cliente = txt_cliente.Text,
            .Correo = txt_correo.Text,
            .Telefono = txt_telefono.Text
        }

        ClienteDAL.Actualizar(clienteModificado)
        ListaCliente = ClienteDAL.ObtenerTodos()
        dgv_clientes.DataSource = Nothing
        dgv_clientes.DataSource = ListaCliente
        dgv_clientes.Columns("ID").Visible = False

        ResetearCampos()
        AlternarBotones(False)
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click

        If MessageBox.Show("¿Está seguro de eliminar al cliente?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If
        ClienteDAL.Eliminar(ID)
        ListaCliente = ClienteDAL.ObtenerTodos()
        dgv_clientes.DataSource = Nothing
        dgv_clientes.DataSource = ListaCliente
        dgv_clientes.Columns("ID").Visible = False

        ResetearCampos()
        AlternarBotones(False)
    End Sub

    Private Sub btn_cancelar_Click(sender As Object, e As EventArgs) Handles btn_cancelar.Click
        ResetearCampos()
        AlternarBotones(False)
    End Sub

    Private Sub dgvClientes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_clientes.CellClick
        If e.RowIndex <> -1 Then
            ID = dgv_clientes.Rows(e.RowIndex).Cells("ID").Value
            txt_cliente.Text = dgv_clientes.Rows(e.RowIndex).Cells("Cliente").Value.ToString()
            txt_correo.Text = dgv_clientes.Rows(e.RowIndex).Cells("Correo").Value.ToString()
            txt_telefono.Text = dgv_clientes.Rows(e.RowIndex).Cells("Telefono").Value.ToString()
            AlternarBotones(True)
        End If
    End Sub
    Private Sub txt_filter_TextChanged(sender As Object, e As EventArgs) Handles txt_filter.TextChanged
        Dim filtroTexto As String = txt_filter.Text.Trim().ToLower()
        Dim columnaFiltro As String = cmb_filtrar.SelectedItem.ToString()
        Dim listaFiltrada As List(Of Cliente) = ListaCliente.Where(Function(c)
                                                                       Select Case columnaFiltro
                                                                           Case "Cliente"
                                                                               Return c.Cliente IsNot Nothing AndAlso c.Cliente.ToLower().Contains(filtroTexto)
                                                                           Case "Telefono"
                                                                               Return c.Telefono IsNot Nothing AndAlso c.Telefono.ToLower().Contains(filtroTexto)
                                                                           Case "Correo"
                                                                               Return c.Correo IsNot Nothing AndAlso c.Correo.ToLower().Contains(filtroTexto)
                                                                           Case Else
                                                                               Return True
                                                                       End Select
                                                                   End Function).ToList()

        dgv_clientes.DataSource = Nothing
        dgv_clientes.DataSource = listaFiltrada
        dgv_clientes.Columns("ID").Visible = False


    End Sub
    Private Sub AplicarEstiloFormulario()
        ' Estilo general del formulario
        Me.BackColor = Color.WhiteSmoke
        Me.Font = New Font("Segoe UI", 10, FontStyle.Regular)

        ' Estilo para todos los botones
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Button Then
                Dim btn As Button = CType(ctrl, Button)
                btn.BackColor = Color.FromArgb(52, 152, 219)
                btn.ForeColor = Color.White
                btn.FlatStyle = FlatStyle.Flat
                btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                btn.FlatAppearance.BorderSize = 0
            End If
        Next

        ' Estilo para todos los DataGridView
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is DataGridView Then
                Dim dgv As DataGridView = CType(ctrl, DataGridView)
                dgv.BackgroundColor = Color.White
                dgv.BorderStyle = BorderStyle.None
                dgv.EnableHeadersVisualStyles = False
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185)
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                dgv.DefaultCellStyle.BackColor = Color.White
                dgv.DefaultCellStyle.ForeColor = Color.Black
                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(189, 195, 199)
                dgv.DefaultCellStyle.SelectionForeColor = Color.Black
                dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 241)
                dgv.RowHeadersVisible = False
                dgv.Font = New Font("Segoe UI", 10, FontStyle.Regular)
            End If
        Next
    End Sub

    Private Sub dgv_clientes_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles dgv_clientes.DataBindingComplete
        dgv_clientes.ClearSelection()
    End Sub
End Class
