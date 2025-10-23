Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports CapaDatos
Imports CapaModelo

Public Class uForm_productos
    Dim listaProductos As List(Of Producto)
    Dim ID As Integer

    Private Sub ResetearCampos()
        txt_categoria.Text = ""
        txt_filter.Text = ""
        txt_nombre.Text = ""
        nud_precio.Value = 0
        ID = Nothing
        AlternarBotones(False)
        dgv_productos.ClearSelection()
    End Sub

    Private Sub AlternarBotones(modoEdicion As Boolean)
        btn_agregar.Enabled = Not modoEdicion
        btn_modificar.Enabled = modoEdicion
        btn_eliminar.Enabled = modoEdicion
    End Sub
    Private Sub uForm_productos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        listaProductos = ProductoDAL.ObtenerTodos()
        dgv_productos.DataSource = listaProductos
        dgv_productos.Columns("ID").Visible = False
        cmb_filtrar.SelectedIndex = 0
        dgv_productos.ClearSelection()

        AplicarEstiloFormulario()
    End Sub

    Private Sub dgv_productos_CellClick(sender As Object, e As Windows.Forms.DataGridViewCellEventArgs) Handles dgv_productos.CellClick
        If e.RowIndex <> -1 Then
            ID = dgv_productos.Rows(e.RowIndex).Cells("ID").Value
            txt_nombre.Text = dgv_productos.Rows(e.RowIndex).Cells("Nombre").Value.ToString()
            txt_categoria.Text = dgv_productos.Rows(e.RowIndex).Cells("Categoria").Value.ToString()
            nud_precio.Value = dgv_productos.Rows(e.RowIndex).Cells("Precio").Value.ToString()

            AlternarBotones(True)
        End If
    End Sub

    Private Sub btn_cancelar_Click(sender As Object, e As EventArgs) Handles btn_cancelar.Click

        ResetearCampos()
        AlternarBotones(False)
    End Sub

    Private Sub btn_modificar_Click(sender As Object, e As EventArgs) Handles btn_modificar.Click
        Dim productoModificado As New Producto With {
            .ID = ID,
            .Nombre = txt_nombre.Text,
            .Categoria = txt_categoria.Text,
            .Precio = nud_precio.Text
        }
        ProductoDAL.Actualizar(productoModificado)
        listaProductos = ProductoDAL.ObtenerTodos()
        dgv_productos.DataSource = Nothing
        dgv_productos.DataSource = listaProductos
        dgv_productos.Columns("ID").Visible = False
        dgv_productos.ClearSelection()
        ResetearCampos()
        AlternarBotones(False)
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click

        If MessageBox.Show("¿Está seguro de eliminar el producto?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If
        ProductoDAL.Eliminar(ID)
        listaProductos = ProductoDAL.ObtenerTodos()
        dgv_productos.DataSource = Nothing
        dgv_productos.DataSource = listaProductos
        dgv_productos.Columns("ID").Visible = False
        dgv_productos.ClearSelection()
        ResetearCampos()
        AlternarBotones(False)
    End Sub

    Private Sub btn_agregar_Click(sender As Object, e As EventArgs) Handles btn_agregar.Click
        Dim nuevoProducto As New Producto With {
            .Nombre = txt_nombre.Text,
            .Categoria = txt_categoria.Text,
            .Precio = nud_precio.Text
        }

        ProductoDAL.Insertar(nuevoProducto)
        listaProductos = ProductoDAL.ObtenerTodos()
        dgv_productos.DataSource = Nothing
        dgv_productos.DataSource = listaProductos
        dgv_productos.Columns("ID").Visible = False
        dgv_productos.ClearSelection()
        ResetearCampos()
        AlternarBotones(False)

    End Sub

    Private Sub txt_filter_TextChanged(sender As Object, e As EventArgs) Handles txt_filter.TextChanged
        Dim filtroTexto As String = txt_filter.Text.Trim().ToLower()
        Dim columnaFiltro As String = cmb_filtrar.SelectedItem.ToString()

        Dim listaFiltrada As List(Of Producto) = listaProductos.Where(Function(c)
                                                                          Select Case columnaFiltro
                                                                              Case "Nombre"
                                                                                  Return c.Nombre IsNot Nothing AndAlso c.Nombre.ToLower().Contains(filtroTexto)
                                                                              Case "Categoria"
                                                                                  Return c.Categoria IsNot Nothing AndAlso c.Categoria.ToLower().Contains(filtroTexto)
                                                                              Case "Precio"
                                                                                  Return c.Precio.ToString().Contains(filtroTexto)
                                                                              Case Else
                                                                                  Return True
                                                                          End Select
                                                                      End Function).ToList()

        dgv_productos.DataSource = Nothing
        dgv_productos.DataSource = listaFiltrada
        dgv_productos.Columns("ID").Visible = False
        dgv_productos.ClearSelection()
    End Sub
    Private Sub uForm_productos_HandleCreated(sender As Object, e As EventArgs) Handles Me.HandleCreated
        dgv_productos.ClearSelection()
    End Sub

    Private Sub btn_reporteProductos_Click(sender As Object, e As EventArgs) Handles btn_reporteProductos.Click
        Dim sfd As New SaveFileDialog()
        sfd.Filter = "CSV (*.csv)|*.csv"
        sfd.FileName = "ListadoProductos.csv"
        If sfd.ShowDialog() = DialogResult.OK Then
            Using sw As New IO.StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)
                sw.WriteLine("ID,Nombre,Precio")
                For Each producto As Producto In listaProductos
                    sw.WriteLine($"{producto.ID},{producto.Nombre},{producto.Precio}")
                Next
            End Using
            MessageBox.Show("Listado de productos generado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btn_reporteMensual_Click(sender As Object, e As EventArgs) Handles btn_reporteMensual.Click
        Dim dt As DataTable = ProductoDAL.ObtenerVentasMensualesPorProducto()
        Dim sfd As New SaveFileDialog()
        sfd.Filter = "CSV (*.csv)|*.csv"
        sfd.FileName = "ReporteMensualProductos.csv"
        If sfd.ShowDialog() = DialogResult.OK Then
            Using sw As New IO.StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)
                ' Escribir encabezados
                sw.WriteLine("Producto,Año,Mes,CantidadVendida")
                ' Escribir datos
                For Each row As DataRow In dt.Rows
                    sw.WriteLine($"{row("Producto")},{row("Año")},{row("Mes")},{row("CantidadVendida")}")
                Next
            End Using
            MessageBox.Show("Reporte mensual generado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub dgv_productos_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles dgv_productos.DataBindingComplete
        dgv_productos.ClearSelection()
    End Sub
End Class
