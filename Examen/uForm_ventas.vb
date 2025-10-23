Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports CapaDatos
Imports CapaModelo

Public Class uForm_ventas

    Dim ListaVentas As List(Of Venta)
    Dim ID As Integer
    Dim IDCliente As Integer

    ' Evento que se ejecuta al cargar el formulario. Inicializa la lista de ventas y configura el DataGridView.
    Private Sub uForm_ventas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListaVentas = VentaDAL.ObtenerTodos()
        For Each venta As Venta In ListaVentas
            Console.WriteLine($"ID: {venta.ID}, Cliente: {venta.Cliente}, Fecha: {venta.Fecha}, Total: {venta.Total}")
        Next

        dgv_ventas.DataSource = Nothing
        dgv_ventas.DataSource = ListaVentas
        dgv_ventas.Columns("ID").Visible = False
        dgv_ventas.Columns("IDCliente").Visible = False
        cmb_filtrar.SelectedIndex = 0

        AlternarBotones(False)
        ResetearCampos()
        AplicarEstiloFormulario()
    End Sub

    ' Evento que se ejecuta al hacer clic en una celda del DataGridView de ventas.
    ' Carga los datos de la venta seleccionada y sus ítems en los controles correspondientes.
    Private Sub dgv_ventas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_ventas.CellClick
        If e.RowIndex <> -1 Then
            Dim listaDetalleVenta As List(Of DetalleVenta) = VentaItemDAL.ObtenerPorVenta(Convert.ToInt32(dgv_ventas.Rows(e.RowIndex).Cells("ID").Value))
            ID = dgv_ventas.Rows(e.RowIndex).Cells("ID").Value
            IDCliente = dgv_ventas.Rows(e.RowIndex).Cells("IDCliente").Value
            txt_cliente.Text = dgv_ventas.Rows(e.RowIndex).Cells("Cliente").Value.ToString()
            txt_total.Text = dgv_ventas.Rows(e.RowIndex).Cells("Total").Value.ToString()
            dtp_fechaventa.Value = CDate(dgv_ventas.Rows(e.RowIndex).Cells("Fecha").Value)
            dgv_detalleVenta.DataSource = Nothing
            dgv_detalleVenta.DataSource = listaDetalleVenta
            dgv_detalleVenta.Columns("ID").Visible = False
            dgv_detalleVenta.Columns("IDVenta").Visible = False
            dgv_detalleVenta.Columns("IDProducto").Visible = False
            AlternarBotones(True)
        End If
    End Sub

    ' Limpia los campos del formulario y deselecciona las filas.
    Private Sub ResetearCampos()
        txt_cliente.Text = ""
        txt_total.Text = ""
        dtp_fechaventa.Value = Date.Now
        ID = Nothing
        IDCliente = Nothing
        dgv_detalleVenta.DataSource = Nothing
        dgv_ventas.ClearSelection()
    End Sub

    ' Habilita o deshabilita los botones según el modo de edición.
    Private Sub AlternarBotones(modoEdicion As Boolean)
        btn_agregar.Enabled = Not modoEdicion
        btn_modificar.Enabled = modoEdicion
        btn_eliminar.Enabled = modoEdicion
    End Sub

    ' Agrega una nueva venta con los datos ingresados en el formulario.
    Private Sub btn_agregar_Click(sender As Object, e As EventArgs) Handles btn_agregar.Click
        Dim nuevaVenta As New Venta With {
            .IDCliente = IDCliente,
            .Cliente = txt_cliente.Text,
            .Total = Convert.ToDecimal(txt_total.Text),
            .Fecha = dtp_fechaventa.Value
        }

        VentaDAL.Insertar(nuevaVenta)
        ListaVentas = VentaDAL.ObtenerTodos()
        dgv_ventas.DataSource = Nothing
        dgv_ventas.DataSource = ListaVentas
        dgv_ventas.Columns("ID").Visible = False
        dgv_ventas.Columns("IDCliente").Visible = False

        ResetearCampos()
        AlternarBotones(False)
    End Sub

    ' Modifica la venta seleccionada con los datos actuales del formulario.
    Private Sub btn_modificar_Click(sender As Object, e As EventArgs) Handles btn_modificar.Click
        Dim ventaModificada As New Venta With {
            .ID = ID,
            .IDCliente = IDCliente,
            .Total = Convert.ToDecimal(txt_total.Text),
            .Fecha = dtp_fechaventa.Value
        }

        VentaDAL.Actualizar(ventaModificada)
        ListaVentas = VentaDAL.ObtenerTodos()
        dgv_ventas.DataSource = Nothing
        dgv_ventas.DataSource = ListaVentas
        dgv_ventas.Columns("ID").Visible = False
        dgv_ventas.Columns("IDCliente").Visible = False

        ResetearCampos()
        AlternarBotones(False)
    End Sub

    ' Elimina una o varias ventas seleccionadas del DataGridView.
    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        If dgv_ventas.SelectedRows.Count = 0 Then
            MessageBox.Show("Seleccione al menos una venta para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("¿Está seguro de eliminar las ventas seleccionadas?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If

        For Each row As DataGridViewRow In dgv_ventas.SelectedRows
            Dim idVenta As Integer = Convert.ToInt32(row.Cells("ID").Value)
            VentaDAL.Eliminar(idVenta)
        Next

        ListaVentas = VentaDAL.ObtenerTodos()
        dgv_ventas.DataSource = Nothing
        dgv_ventas.DataSource = ListaVentas
        dgv_ventas.Columns("ID").Visible = False
        dgv_ventas.Columns("IDCliente").Visible = False

        ResetearCampos()
        AlternarBotones(False)
    End Sub

    ' Cancela la edición y limpia los campos.
    Private Sub btn_cancelar_Click(sender As Object, e As EventArgs) Handles btn_cancelar.Click
        ResetearCampos()
        AlternarBotones(False)
    End Sub

    ' Filtra la lista de ventas según el texto ingresado y la columna seleccionada.
    Private Sub txt_filter_TextChanged(sender As Object, e As EventArgs) Handles txt_filter.TextChanged
        Dim filtroTexto As String = txt_filter.Text.Trim().ToLower()
        Dim columnaFiltro As String = cmb_filtrar.SelectedItem.ToString()

        Dim listaFiltrada As List(Of Venta) = ListaVentas.Where(Function(v)
                                                                    Select Case columnaFiltro
                                                                        Case "Cliente"
                                                                            Return v.Cliente IsNot Nothing AndAlso v.Cliente.ToLower().Contains(filtroTexto)
                                                                        Case "Total"
                                                                            Return v.Total.ToString().ToLower().Contains(filtroTexto)
                                                                        Case "Fecha"
                                                                            Return v.Fecha.ToString("dd/MM/yyyy").Contains(filtroTexto)
                                                                        Case Else
                                                                            Return True
                                                                    End Select
                                                                End Function).ToList()

        dgv_ventas.DataSource = Nothing
        dgv_ventas.DataSource = listaFiltrada
        dgv_ventas.Columns("ID").Visible = False
        dgv_ventas.Columns("IDCliente").Visible = False
    End Sub

    ' Calcula y actualiza el total general de los ítems de la venta seleccionada.
    Private Sub ActualizarTotalGeneral()
        Dim totalGeneral As Decimal = 0
        For Each row As DataGridViewRow In dgv_detalleVenta.Rows
            If row.Cells("PrecioTotal").Value IsNot Nothing Then
                totalGeneral += Convert.ToDecimal(row.Cells("PrecioTotal").Value)
            End If
        Next
        txt_total.Text = totalGeneral.ToString("N2")
    End Sub

    ' Genera un reporte de ventas en formato CSV.
    Private Sub btn_reporteVentas_Click(sender As Object, e As EventArgs) Handles btn_reporteVentas.Click
        If dgv_ventas.SelectedRows.Count = 0 Then
            MessageBox.Show("Seleccione una venta para generar el reporte.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim row As DataGridViewRow = dgv_ventas.SelectedRows(0)
        Dim idVenta As Integer = Convert.ToInt32(row.Cells("ID").Value)
        Dim cliente As String = row.Cells("Cliente").Value.ToString()
        Dim fecha As String = Convert.ToDateTime(row.Cells("Fecha").Value).ToString("dd/MM/yyyy")
        Dim total As String = row.Cells("Total").Value.ToString()

        Dim detalles As List(Of DetalleVenta) = VentaItemDAL.ObtenerPorVenta(idVenta)

        Dim sfd As New SaveFileDialog()
        sfd.Filter = "CSV (*.csv)|*.csv"
        sfd.FileName = $"Venta_{idVenta}_Detalle.csv"
        If sfd.ShowDialog() = DialogResult.OK Then
            Using sw As New IO.StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)
                sw.WriteLine("Datos del Cliente")
                sw.WriteLine($"Cliente:,{cliente}")
                sw.WriteLine($"Fecha:,{fecha}")
                sw.WriteLine($"Total:,{total}")
                sw.WriteLine()
                sw.WriteLine("Productos")
                sw.WriteLine("Producto,Cantidad,PrecioUnitario,PrecioTotal")
                For Each det As DetalleVenta In detalles
                    sw.WriteLine($"{det.NombreProducto},{det.Cantidad},{det.PrecioUnitario},{det.PrecioTotal}")
                Next
            End Using
            MessageBox.Show("Reporte detallado de la venta generado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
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

    Private Sub uForm_ventas_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        dgv_detalleVenta.ClearSelection()
        dgv_ventas.ClearSelection()
    End Sub

    Private Sub dgv_ventas_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles dgv_ventas.DataBindingComplete
        dgv_ventas.ClearSelection()
    End Sub
End Class
