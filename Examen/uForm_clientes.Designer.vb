<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uForm_clientes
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
        Me.lbl_titulo = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btn_cancelar = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btn_modificar = New System.Windows.Forms.Button()
        Me.btn_eliminar = New System.Windows.Forms.Button()
        Me.btn_agregar = New System.Windows.Forms.Button()
        Me.lbl_correo = New System.Windows.Forms.Label()
        Me.lbl_telefono = New System.Windows.Forms.Label()
        Me.lbl_cliente = New System.Windows.Forms.Label()
        Me.txt_correo = New System.Windows.Forms.TextBox()
        Me.txt_telefono = New System.Windows.Forms.TextBox()
        Me.txt_cliente = New System.Windows.Forms.TextBox()
        Me.pnl_titutlo = New System.Windows.Forms.Panel()
        Me.lbl_por = New System.Windows.Forms.Label()
        Me.lbl_textoFiltradoColumna = New System.Windows.Forms.Label()
        Me.cmb_filtrar = New System.Windows.Forms.ComboBox()
        Me.txt_filter = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.dgv_clientes = New System.Windows.Forms.DataGridView()
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.pnl_titutlo.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.dgv_clientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_titulo
        '
        Me.lbl_titulo.AutoSize = True
        Me.lbl_titulo.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_titulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lbl_titulo.Location = New System.Drawing.Point(20, 31)
        Me.lbl_titulo.Name = "lbl_titulo"
        Me.lbl_titulo.Size = New System.Drawing.Size(195, 32)
        Me.lbl_titulo.TabIndex = 0
        Me.lbl_titulo.Text = "Lista de clientes"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btn_cancelar)
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Controls.Add(Me.lbl_correo)
        Me.Panel1.Controls.Add(Me.lbl_telefono)
        Me.Panel1.Controls.Add(Me.lbl_cliente)
        Me.Panel1.Controls.Add(Me.txt_correo)
        Me.Panel1.Controls.Add(Me.txt_telefono)
        Me.Panel1.Controls.Add(Me.txt_cliente)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 321)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(648, 109)
        Me.Panel1.TabIndex = 1
        '
        'btn_cancelar
        '
        Me.btn_cancelar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.btn_cancelar.FlatAppearance.BorderSize = 0
        Me.btn_cancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_cancelar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btn_cancelar.ForeColor = System.Drawing.Color.White
        Me.btn_cancelar.Location = New System.Drawing.Point(3, 74)
        Me.btn_cancelar.Name = "btn_cancelar"
        Me.btn_cancelar.Size = New System.Drawing.Size(74, 31)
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
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(536, 0)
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
        'lbl_correo
        '
        Me.lbl_correo.AutoSize = True
        Me.lbl_correo.Location = New System.Drawing.Point(359, 20)
        Me.lbl_correo.Name = "lbl_correo"
        Me.lbl_correo.Size = New System.Drawing.Size(38, 13)
        Me.lbl_correo.TabIndex = 11
        Me.lbl_correo.Text = "Correo"
        '
        'lbl_telefono
        '
        Me.lbl_telefono.AutoSize = True
        Me.lbl_telefono.Location = New System.Drawing.Point(202, 20)
        Me.lbl_telefono.Name = "lbl_telefono"
        Me.lbl_telefono.Size = New System.Drawing.Size(49, 13)
        Me.lbl_telefono.TabIndex = 10
        Me.lbl_telefono.Text = "Telefono"
        '
        'lbl_cliente
        '
        Me.lbl_cliente.AutoSize = True
        Me.lbl_cliente.Location = New System.Drawing.Point(33, 23)
        Me.lbl_cliente.Name = "lbl_cliente"
        Me.lbl_cliente.Size = New System.Drawing.Size(39, 13)
        Me.lbl_cliente.TabIndex = 9
        Me.lbl_cliente.Text = "Cliente"
        '
        'txt_correo
        '
        Me.txt_correo.Location = New System.Drawing.Point(340, 41)
        Me.txt_correo.Name = "txt_correo"
        Me.txt_correo.Size = New System.Drawing.Size(122, 20)
        Me.txt_correo.TabIndex = 8
        '
        'txt_telefono
        '
        Me.txt_telefono.Location = New System.Drawing.Point(191, 41)
        Me.txt_telefono.Name = "txt_telefono"
        Me.txt_telefono.Size = New System.Drawing.Size(122, 20)
        Me.txt_telefono.TabIndex = 7
        '
        'txt_cliente
        '
        Me.txt_cliente.Location = New System.Drawing.Point(30, 41)
        Me.txt_cliente.Name = "txt_cliente"
        Me.txt_cliente.Size = New System.Drawing.Size(122, 20)
        Me.txt_cliente.TabIndex = 6
        '
        'pnl_titutlo
        '
        Me.pnl_titutlo.Controls.Add(Me.lbl_por)
        Me.pnl_titutlo.Controls.Add(Me.lbl_textoFiltradoColumna)
        Me.pnl_titutlo.Controls.Add(Me.cmb_filtrar)
        Me.pnl_titutlo.Controls.Add(Me.txt_filter)
        Me.pnl_titutlo.Controls.Add(Me.lbl_titulo)
        Me.pnl_titutlo.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnl_titutlo.Location = New System.Drawing.Point(0, 0)
        Me.pnl_titutlo.Name = "pnl_titutlo"
        Me.pnl_titutlo.Size = New System.Drawing.Size(648, 68)
        Me.pnl_titutlo.TabIndex = 2
        '
        'lbl_por
        '
        Me.lbl_por.AutoSize = True
        Me.lbl_por.Location = New System.Drawing.Point(470, 31)
        Me.lbl_por.Name = "lbl_por"
        Me.lbl_por.Size = New System.Drawing.Size(26, 13)
        Me.lbl_por.TabIndex = 15
        Me.lbl_por.Text = "Por:"
        '
        'lbl_textoFiltradoColumna
        '
        Me.lbl_textoFiltradoColumna.AutoSize = True
        Me.lbl_textoFiltradoColumna.Location = New System.Drawing.Point(278, 31)
        Me.lbl_textoFiltradoColumna.Name = "lbl_textoFiltradoColumna"
        Me.lbl_textoFiltradoColumna.Size = New System.Drawing.Size(35, 13)
        Me.lbl_textoFiltradoColumna.TabIndex = 14
        Me.lbl_textoFiltradoColumna.Text = "Filtrar:"
        '
        'cmb_filtrar
        '
        Me.cmb_filtrar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_filtrar.Items.AddRange(New Object() {"Cliente", "Precio", "Categoria"})
        Me.cmb_filtrar.Location = New System.Drawing.Point(495, 27)
        Me.cmb_filtrar.Name = "cmb_filtrar"
        Me.cmb_filtrar.Size = New System.Drawing.Size(102, 21)
        Me.cmb_filtrar.TabIndex = 13
        '
        'txt_filter
        '
        Me.txt_filter.Location = New System.Drawing.Point(329, 28)
        Me.txt_filter.Name = "txt_filter"
        Me.txt_filter.Size = New System.Drawing.Size(122, 20)
        Me.txt_filter.TabIndex = 12
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.dgv_clientes)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 68)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(648, 253)
        Me.Panel3.TabIndex = 3
        '
        'dgv_clientes
        '
        Me.dgv_clientes.AllowUserToAddRows = False
        Me.dgv_clientes.AllowUserToDeleteRows = False
        Me.dgv_clientes.AllowUserToResizeColumns = False
        Me.dgv_clientes.AllowUserToResizeRows = False
        Me.dgv_clientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_clientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_clientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgv_clientes.Location = New System.Drawing.Point(0, 0)
        Me.dgv_clientes.MultiSelect = False
        Me.dgv_clientes.Name = "dgv_clientes"
        Me.dgv_clientes.ReadOnly = True
        Me.dgv_clientes.RowHeadersVisible = False
        Me.dgv_clientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_clientes.Size = New System.Drawing.Size(648, 253)
        Me.dgv_clientes.TabIndex = 4
        '
        'uForm_clientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.pnl_titutlo)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "uForm_clientes"
        Me.Size = New System.Drawing.Size(648, 430)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.pnl_titutlo.ResumeLayout(False)
        Me.pnl_titutlo.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        CType(Me.dgv_clientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lbl_titulo As Windows.Forms.Label
    Friend WithEvents Panel1 As Windows.Forms.Panel
    Friend WithEvents pnl_titutlo As Windows.Forms.Panel
    Friend WithEvents Panel3 As Windows.Forms.Panel
    Private WithEvents dgv_clientes As Windows.Forms.DataGridView
    Friend WithEvents lbl_correo As Windows.Forms.Label
    Friend WithEvents lbl_telefono As Windows.Forms.Label
    Friend WithEvents lbl_cliente As Windows.Forms.Label
    Friend WithEvents txt_correo As Windows.Forms.TextBox
    Friend WithEvents txt_telefono As Windows.Forms.TextBox
    Friend WithEvents txt_cliente As Windows.Forms.TextBox
    Friend WithEvents TableLayoutPanel1 As Windows.Forms.TableLayoutPanel
    Friend WithEvents btn_modificar As Windows.Forms.Button
    Friend WithEvents btn_eliminar As Windows.Forms.Button
    Friend WithEvents btn_agregar As Windows.Forms.Button
    Friend WithEvents btn_cancelar As Windows.Forms.Button
    Friend WithEvents lbl_por As Windows.Forms.Label
    Friend WithEvents lbl_textoFiltradoColumna As Windows.Forms.Label
    Friend WithEvents cmb_filtrar As Windows.Forms.ComboBox
    Friend WithEvents txt_filter As Windows.Forms.TextBox
End Class
