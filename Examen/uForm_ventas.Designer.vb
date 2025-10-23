<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uForm_ventas
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txt_total = New System.Windows.Forms.Label()
        Me.btn_reporteVentas = New System.Windows.Forms.Button()
        Me.dtp_fechaventa = New System.Windows.Forms.DateTimePicker()
        Me.btn_cancelar = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btn_modificar = New System.Windows.Forms.Button()
        Me.btn_eliminar = New System.Windows.Forms.Button()
        Me.btn_agregar = New System.Windows.Forms.Button()
        Me.lbl_total = New System.Windows.Forms.Label()
        Me.lbl_telefono = New System.Windows.Forms.Label()
        Me.lbl_cliente = New System.Windows.Forms.Label()
        Me.txt_cliente = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lbl_por = New System.Windows.Forms.Label()
        Me.lbl_textoFiltradoColumna = New System.Windows.Forms.Label()
        Me.cmb_filtrar = New System.Windows.Forms.ComboBox()
        Me.txt_filter = New System.Windows.Forms.TextBox()
        Me.lbl_titulo = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.dgv_detalleVenta = New System.Windows.Forms.DataGridView()
        Me.dgv_ventas = New System.Windows.Forms.DataGridView()
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.dgv_detalleVenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgv_ventas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txt_total)
        Me.Panel1.Controls.Add(Me.btn_reporteVentas)
        Me.Panel1.Controls.Add(Me.dtp_fechaventa)
        Me.Panel1.Controls.Add(Me.btn_cancelar)
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Controls.Add(Me.lbl_total)
        Me.Panel1.Controls.Add(Me.lbl_telefono)
        Me.Panel1.Controls.Add(Me.lbl_cliente)
        Me.Panel1.Controls.Add(Me.txt_cliente)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 292)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(647, 109)
        Me.Panel1.TabIndex = 2
        '
        'txt_total
        '
        Me.txt_total.AutoSize = True
        Me.txt_total.Location = New System.Drawing.Point(337, 44)
        Me.txt_total.Name = "txt_total"
        Me.txt_total.Size = New System.Drawing.Size(0, 13)
        Me.txt_total.TabIndex = 17
        '
        'btn_reporteVentas
        '
        Me.btn_reporteVentas.Location = New System.Drawing.Point(3, 75)
        Me.btn_reporteVentas.Name = "btn_reporteVentas"
        Me.btn_reporteVentas.Size = New System.Drawing.Size(127, 31)
        Me.btn_reporteVentas.TabIndex = 16
        Me.btn_reporteVentas.Text = "Generar reporte"
        Me.btn_reporteVentas.UseVisualStyleBackColor = True
        '
        'dtp_fechaventa
        '
        Me.dtp_fechaventa.CustomFormat = "dd/MM/yyyy"
        Me.dtp_fechaventa.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtp_fechaventa.Location = New System.Drawing.Point(191, 42)
        Me.dtp_fechaventa.Name = "dtp_fechaventa"
        Me.dtp_fechaventa.Size = New System.Drawing.Size(123, 20)
        Me.dtp_fechaventa.TabIndex = 15
        Me.dtp_fechaventa.Value = New Date(2025, 8, 10, 0, 0, 0, 0)
        '
        'btn_cancelar
        '
        Me.btn_cancelar.Location = New System.Drawing.Point(136, 75)
        Me.btn_cancelar.Name = "btn_cancelar"
        Me.btn_cancelar.Size = New System.Drawing.Size(70, 31)
        Me.btn_cancelar.TabIndex = 14
        Me.btn_cancelar.Text = "Cancelar"
        Me.btn_cancelar.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.btn_modificar, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btn_eliminar, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btn_agregar, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(535, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(112, 109)
        Me.TableLayoutPanel1.TabIndex = 12
        '
        'btn_modificar
        '
        Me.btn_modificar.Enabled = False
        Me.btn_modificar.Location = New System.Drawing.Point(3, 75)
        Me.btn_modificar.Name = "btn_modificar"
        Me.btn_modificar.Size = New System.Drawing.Size(106, 31)
        Me.btn_modificar.TabIndex = 15
        Me.btn_modificar.Text = "Modificar"
        Me.btn_modificar.UseVisualStyleBackColor = True
        '
        'btn_eliminar
        '
        Me.btn_eliminar.Enabled = False
        Me.btn_eliminar.Location = New System.Drawing.Point(3, 39)
        Me.btn_eliminar.Name = "btn_eliminar"
        Me.btn_eliminar.Size = New System.Drawing.Size(106, 30)
        Me.btn_eliminar.TabIndex = 14
        Me.btn_eliminar.Text = "Eliminar"
        Me.btn_eliminar.UseVisualStyleBackColor = True
        '
        'btn_agregar
        '
        Me.btn_agregar.Location = New System.Drawing.Point(3, 3)
        Me.btn_agregar.Name = "btn_agregar"
        Me.btn_agregar.Size = New System.Drawing.Size(106, 30)
        Me.btn_agregar.TabIndex = 13
        Me.btn_agregar.Text = "Agregar"
        Me.btn_agregar.UseVisualStyleBackColor = True
        '
        'lbl_total
        '
        Me.lbl_total.AutoSize = True
        Me.lbl_total.Location = New System.Drawing.Point(337, 22)
        Me.lbl_total.Name = "lbl_total"
        Me.lbl_total.Size = New System.Drawing.Size(31, 13)
        Me.lbl_total.TabIndex = 11
        Me.lbl_total.Text = "Total"
        '
        'lbl_telefono
        '
        Me.lbl_telefono.AutoSize = True
        Me.lbl_telefono.Location = New System.Drawing.Point(188, 22)
        Me.lbl_telefono.Name = "lbl_telefono"
        Me.lbl_telefono.Size = New System.Drawing.Size(37, 13)
        Me.lbl_telefono.TabIndex = 10
        Me.lbl_telefono.Text = "Fecha"
        '
        'lbl_cliente
        '
        Me.lbl_cliente.AutoSize = True
        Me.lbl_cliente.Location = New System.Drawing.Point(27, 20)
        Me.lbl_cliente.Name = "lbl_cliente"
        Me.lbl_cliente.Size = New System.Drawing.Size(39, 13)
        Me.lbl_cliente.TabIndex = 9
        Me.lbl_cliente.Text = "Cliente"
        '
        'txt_cliente
        '
        Me.txt_cliente.Enabled = False
        Me.txt_cliente.Location = New System.Drawing.Point(30, 41)
        Me.txt_cliente.Name = "txt_cliente"
        Me.txt_cliente.Size = New System.Drawing.Size(122, 20)
        Me.txt_cliente.TabIndex = 6
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.lbl_por)
        Me.Panel2.Controls.Add(Me.lbl_textoFiltradoColumna)
        Me.Panel2.Controls.Add(Me.cmb_filtrar)
        Me.Panel2.Controls.Add(Me.txt_filter)
        Me.Panel2.Controls.Add(Me.lbl_titulo)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(647, 68)
        Me.Panel2.TabIndex = 8
        '
        'lbl_por
        '
        Me.lbl_por.AutoSize = True
        Me.lbl_por.Location = New System.Drawing.Point(458, 31)
        Me.lbl_por.Name = "lbl_por"
        Me.lbl_por.Size = New System.Drawing.Size(26, 13)
        Me.lbl_por.TabIndex = 15
        Me.lbl_por.Text = "Por:"
        '
        'lbl_textoFiltradoColumna
        '
        Me.lbl_textoFiltradoColumna.AutoSize = True
        Me.lbl_textoFiltradoColumna.Location = New System.Drawing.Point(266, 31)
        Me.lbl_textoFiltradoColumna.Name = "lbl_textoFiltradoColumna"
        Me.lbl_textoFiltradoColumna.Size = New System.Drawing.Size(35, 13)
        Me.lbl_textoFiltradoColumna.TabIndex = 14
        Me.lbl_textoFiltradoColumna.Text = "Filtrar:"
        '
        'cmb_filtrar
        '
        Me.cmb_filtrar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_filtrar.Items.AddRange(New Object() {"Fecha", "Cliente", "Total"})
        Me.cmb_filtrar.Location = New System.Drawing.Point(483, 27)
        Me.cmb_filtrar.Name = "cmb_filtrar"
        Me.cmb_filtrar.Size = New System.Drawing.Size(102, 21)
        Me.cmb_filtrar.TabIndex = 13
        '
        'txt_filter
        '
        Me.txt_filter.Location = New System.Drawing.Point(317, 28)
        Me.txt_filter.Name = "txt_filter"
        Me.txt_filter.Size = New System.Drawing.Size(122, 20)
        Me.txt_filter.TabIndex = 12
        '
        'lbl_titulo
        '
        Me.lbl_titulo.AutoSize = True
        Me.lbl_titulo.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_titulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lbl_titulo.Location = New System.Drawing.Point(20, 31)
        Me.lbl_titulo.Name = "lbl_titulo"
        Me.lbl_titulo.Size = New System.Drawing.Size(182, 32)
        Me.lbl_titulo.TabIndex = 0
        Me.lbl_titulo.Text = "Lista de ventas"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Panel4)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 68)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(647, 224)
        Me.Panel3.TabIndex = 9
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.dgv_detalleVenta)
        Me.Panel4.Controls.Add(Me.dgv_ventas)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(647, 224)
        Me.Panel4.TabIndex = 5
        '
        'dgv_detalleVenta
        '
        Me.dgv_detalleVenta.AllowUserToAddRows = False
        Me.dgv_detalleVenta.AllowUserToDeleteRows = False
        Me.dgv_detalleVenta.AllowUserToResizeColumns = False
        Me.dgv_detalleVenta.AllowUserToResizeRows = False
        Me.dgv_detalleVenta.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_detalleVenta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_detalleVenta.Dock = System.Windows.Forms.DockStyle.Right
        Me.dgv_detalleVenta.Location = New System.Drawing.Point(346, 0)
        Me.dgv_detalleVenta.Name = "dgv_detalleVenta"
        Me.dgv_detalleVenta.ReadOnly = True
        Me.dgv_detalleVenta.RowHeadersVisible = False
        Me.dgv_detalleVenta.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_detalleVenta.Size = New System.Drawing.Size(301, 224)
        Me.dgv_detalleVenta.TabIndex = 5
        '
        'dgv_ventas
        '
        Me.dgv_ventas.AllowUserToAddRows = False
        Me.dgv_ventas.AllowUserToDeleteRows = False
        Me.dgv_ventas.AllowUserToResizeColumns = False
        Me.dgv_ventas.AllowUserToResizeRows = False
        Me.dgv_ventas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_ventas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_ventas.Dock = System.Windows.Forms.DockStyle.Left
        Me.dgv_ventas.Location = New System.Drawing.Point(0, 0)
        Me.dgv_ventas.Name = "dgv_ventas"
        Me.dgv_ventas.ReadOnly = True
        Me.dgv_ventas.RowHeadersVisible = False
        Me.dgv_ventas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_ventas.Size = New System.Drawing.Size(301, 224)
        Me.dgv_ventas.TabIndex = 4
        '
        'uForm_ventas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uForm_ventas"
        Me.Size = New System.Drawing.Size(647, 401)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.dgv_detalleVenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgv_ventas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Windows.Forms.Panel
    Friend WithEvents btn_cancelar As Windows.Forms.Button
    Friend WithEvents TableLayoutPanel1 As Windows.Forms.TableLayoutPanel
    Friend WithEvents btn_modificar As Windows.Forms.Button
    Friend WithEvents btn_eliminar As Windows.Forms.Button
    Friend WithEvents btn_agregar As Windows.Forms.Button
    Friend WithEvents lbl_total As Windows.Forms.Label
    Friend WithEvents lbl_telefono As Windows.Forms.Label
    Friend WithEvents lbl_cliente As Windows.Forms.Label
    Friend WithEvents txt_cliente As Windows.Forms.TextBox
    Friend WithEvents Panel2 As Windows.Forms.Panel
    Friend WithEvents lbl_titulo As Windows.Forms.Label
    Friend WithEvents Panel3 As Windows.Forms.Panel
    Friend WithEvents Panel4 As Windows.Forms.Panel
    Private WithEvents dgv_ventas As Windows.Forms.DataGridView
    Friend WithEvents dtp_fechaventa As Windows.Forms.DateTimePicker
    Private WithEvents dgv_detalleVenta As Windows.Forms.DataGridView
    Friend WithEvents txt_total As Windows.Forms.Label
    Friend WithEvents btn_reporteVentas As Windows.Forms.Button
    Friend WithEvents lbl_por As Windows.Forms.Label
    Friend WithEvents lbl_textoFiltradoColumna As Windows.Forms.Label
    Friend WithEvents cmb_filtrar As Windows.Forms.ComboBox
    Friend WithEvents txt_filter As Windows.Forms.TextBox
End Class
