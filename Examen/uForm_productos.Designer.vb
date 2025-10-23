<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uForm_productos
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
        Me.lbl_por = New System.Windows.Forms.Label()
        Me.lbl_textoFiltradoColumna = New System.Windows.Forms.Label()
        Me.cmb_filtrar = New System.Windows.Forms.ComboBox()
        Me.lbl_titulo = New System.Windows.Forms.Label()
        Me.txt_filter = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btn_reporteProductos = New System.Windows.Forms.Button()
        Me.nud_precio = New System.Windows.Forms.NumericUpDown()
        Me.btn_cancelar = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btn_modificar = New System.Windows.Forms.Button()
        Me.btn_eliminar = New System.Windows.Forms.Button()
        Me.btn_agregar = New System.Windows.Forms.Button()
        Me.lbl_categoria = New System.Windows.Forms.Label()
        Me.lbl_precio = New System.Windows.Forms.Label()
        Me.lbl_nombre = New System.Windows.Forms.Label()
        Me.txt_categoria = New System.Windows.Forms.TextBox()
        Me.txt_nombre = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.dgv_productos = New System.Windows.Forms.DataGridView()
        Me.btn_reporteMensual = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.nud_precio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.dgv_productos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lbl_por)
        Me.Panel1.Controls.Add(Me.lbl_textoFiltradoColumna)
        Me.Panel1.Controls.Add(Me.cmb_filtrar)
        Me.Panel1.Controls.Add(Me.lbl_titulo)
        Me.Panel1.Controls.Add(Me.txt_filter)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(626, 68)
        Me.Panel1.TabIndex = 0
        '
        'lbl_por
        '
        Me.lbl_por.AutoSize = True
        Me.lbl_por.Location = New System.Drawing.Point(492, 34)
        Me.lbl_por.Name = "lbl_por"
        Me.lbl_por.Size = New System.Drawing.Size(26, 13)
        Me.lbl_por.TabIndex = 11
        Me.lbl_por.Text = "Por:"
        '
        'lbl_textoFiltradoColumna
        '
        Me.lbl_textoFiltradoColumna.AutoSize = True
        Me.lbl_textoFiltradoColumna.Location = New System.Drawing.Point(300, 34)
        Me.lbl_textoFiltradoColumna.Name = "lbl_textoFiltradoColumna"
        Me.lbl_textoFiltradoColumna.Size = New System.Drawing.Size(35, 13)
        Me.lbl_textoFiltradoColumna.TabIndex = 10
        Me.lbl_textoFiltradoColumna.Text = "Filtrar:"
        '
        'cmb_filtrar
        '
        Me.cmb_filtrar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_filtrar.Items.AddRange(New Object() {"Nombre", "Precio", "Categoria"})
        Me.cmb_filtrar.Location = New System.Drawing.Point(517, 30)
        Me.cmb_filtrar.Name = "cmb_filtrar"
        Me.cmb_filtrar.Size = New System.Drawing.Size(102, 21)
        Me.cmb_filtrar.TabIndex = 9
        '
        'lbl_titulo
        '
        Me.lbl_titulo.AutoSize = True
        Me.lbl_titulo.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_titulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lbl_titulo.Location = New System.Drawing.Point(20, 31)
        Me.lbl_titulo.Name = "lbl_titulo"
        Me.lbl_titulo.Size = New System.Drawing.Size(225, 32)
        Me.lbl_titulo.TabIndex = 0
        Me.lbl_titulo.Text = "Lista de productos"
        '
        'txt_filter
        '
        Me.txt_filter.Location = New System.Drawing.Point(351, 31)
        Me.txt_filter.Name = "txt_filter"
        Me.txt_filter.Size = New System.Drawing.Size(122, 20)
        Me.txt_filter.TabIndex = 8
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btn_reporteMensual)
        Me.Panel2.Controls.Add(Me.btn_reporteProductos)
        Me.Panel2.Controls.Add(Me.nud_precio)
        Me.Panel2.Controls.Add(Me.btn_cancelar)
        Me.Panel2.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel2.Controls.Add(Me.lbl_categoria)
        Me.Panel2.Controls.Add(Me.lbl_precio)
        Me.Panel2.Controls.Add(Me.lbl_nombre)
        Me.Panel2.Controls.Add(Me.txt_categoria)
        Me.Panel2.Controls.Add(Me.txt_nombre)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 340)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(626, 109)
        Me.Panel2.TabIndex = 1
        '
        'btn_reporteProductos
        '
        Me.btn_reporteProductos.Location = New System.Drawing.Point(3, 75)
        Me.btn_reporteProductos.Name = "btn_reporteProductos"
        Me.btn_reporteProductos.Size = New System.Drawing.Size(115, 31)
        Me.btn_reporteProductos.TabIndex = 24
        Me.btn_reporteProductos.Text = "Generar reporte"
        Me.btn_reporteProductos.UseVisualStyleBackColor = True
        '
        'nud_precio
        '
        Me.nud_precio.Location = New System.Drawing.Point(176, 38)
        Me.nud_precio.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.nud_precio.Name = "nud_precio"
        Me.nud_precio.Size = New System.Drawing.Size(120, 20)
        Me.nud_precio.TabIndex = 23
        '
        'btn_cancelar
        '
        Me.btn_cancelar.Location = New System.Drawing.Point(303, 75)
        Me.btn_cancelar.Name = "btn_cancelar"
        Me.btn_cancelar.Size = New System.Drawing.Size(74, 31)
        Me.btn_cancelar.TabIndex = 22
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
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(514, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(112, 109)
        Me.TableLayoutPanel1.TabIndex = 21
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
        'lbl_categoria
        '
        Me.lbl_categoria.AutoSize = True
        Me.lbl_categoria.Location = New System.Drawing.Point(322, 17)
        Me.lbl_categoria.Name = "lbl_categoria"
        Me.lbl_categoria.Size = New System.Drawing.Size(52, 13)
        Me.lbl_categoria.TabIndex = 20
        Me.lbl_categoria.Text = "Categoria"
        '
        'lbl_precio
        '
        Me.lbl_precio.AutoSize = True
        Me.lbl_precio.Location = New System.Drawing.Point(187, 17)
        Me.lbl_precio.Name = "lbl_precio"
        Me.lbl_precio.Size = New System.Drawing.Size(37, 13)
        Me.lbl_precio.TabIndex = 19
        Me.lbl_precio.Text = "Precio"
        '
        'lbl_nombre
        '
        Me.lbl_nombre.AutoSize = True
        Me.lbl_nombre.Location = New System.Drawing.Point(18, 20)
        Me.lbl_nombre.Name = "lbl_nombre"
        Me.lbl_nombre.Size = New System.Drawing.Size(44, 13)
        Me.lbl_nombre.TabIndex = 18
        Me.lbl_nombre.Text = "Nombre"
        '
        'txt_categoria
        '
        Me.txt_categoria.Location = New System.Drawing.Point(325, 38)
        Me.txt_categoria.Name = "txt_categoria"
        Me.txt_categoria.Size = New System.Drawing.Size(122, 20)
        Me.txt_categoria.TabIndex = 17
        '
        'txt_nombre
        '
        Me.txt_nombre.Location = New System.Drawing.Point(15, 38)
        Me.txt_nombre.Name = "txt_nombre"
        Me.txt_nombre.Size = New System.Drawing.Size(122, 20)
        Me.txt_nombre.TabIndex = 15
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.dgv_productos)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 68)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(626, 272)
        Me.Panel3.TabIndex = 2
        '
        'dgv_productos
        '
        Me.dgv_productos.AllowUserToAddRows = False
        Me.dgv_productos.AllowUserToDeleteRows = False
        Me.dgv_productos.AllowUserToResizeColumns = False
        Me.dgv_productos.AllowUserToResizeRows = False
        Me.dgv_productos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_productos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_productos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgv_productos.Location = New System.Drawing.Point(0, 0)
        Me.dgv_productos.MultiSelect = False
        Me.dgv_productos.Name = "dgv_productos"
        Me.dgv_productos.ReadOnly = True
        Me.dgv_productos.RowHeadersVisible = False
        Me.dgv_productos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_productos.Size = New System.Drawing.Size(626, 272)
        Me.dgv_productos.TabIndex = 7
        '
        'btn_reporteMensual
        '
        Me.btn_reporteMensual.Location = New System.Drawing.Point(128, 75)
        Me.btn_reporteMensual.Name = "btn_reporteMensual"
        Me.btn_reporteMensual.Size = New System.Drawing.Size(168, 31)
        Me.btn_reporteMensual.TabIndex = 25
        Me.btn_reporteMensual.Text = "Generar reporte mensual"
        Me.btn_reporteMensual.UseVisualStyleBackColor = True
        '
        'uForm_productos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uForm_productos"
        Me.Size = New System.Drawing.Size(626, 449)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.nud_precio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.dgv_productos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Windows.Forms.Panel
    Friend WithEvents Panel2 As Windows.Forms.Panel
    Friend WithEvents Panel3 As Windows.Forms.Panel
    Friend WithEvents cmb_filtrar As Windows.Forms.ComboBox
    Friend WithEvents txt_filter As Windows.Forms.TextBox
    Private WithEvents dgv_productos As Windows.Forms.DataGridView
    Friend WithEvents lbl_titulo As Windows.Forms.Label
    Friend WithEvents btn_cancelar As Windows.Forms.Button
    Friend WithEvents TableLayoutPanel1 As Windows.Forms.TableLayoutPanel
    Friend WithEvents btn_modificar As Windows.Forms.Button
    Friend WithEvents btn_eliminar As Windows.Forms.Button
    Friend WithEvents btn_agregar As Windows.Forms.Button
    Friend WithEvents lbl_categoria As Windows.Forms.Label
    Friend WithEvents lbl_precio As Windows.Forms.Label
    Friend WithEvents lbl_nombre As Windows.Forms.Label
    Friend WithEvents txt_categoria As Windows.Forms.TextBox
    Friend WithEvents txt_nombre As Windows.Forms.TextBox
    Friend WithEvents nud_precio As Windows.Forms.NumericUpDown
    Friend WithEvents btn_reporteProductos As Windows.Forms.Button
    Friend WithEvents lbl_textoFiltradoColumna As Windows.Forms.Label
    Friend WithEvents lbl_por As Windows.Forms.Label
    Friend WithEvents btn_reporteMensual As Windows.Forms.Button
End Class
