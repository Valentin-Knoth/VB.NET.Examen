<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_principal
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnl_botones = New System.Windows.Forms.Panel()
        Me.tlp_botones = New System.Windows.Forms.TableLayoutPanel()
        Me.btn_ventas = New System.Windows.Forms.Button()
        Me.btn_productos = New System.Windows.Forms.Button()
        Me.btn_clientes = New System.Windows.Forms.Button()
        Me.pnl_vistas = New System.Windows.Forms.Panel()
        Me.pnl_botones.SuspendLayout()
        Me.tlp_botones.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnl_botones
        '
        Me.pnl_botones.Controls.Add(Me.tlp_botones)
        Me.pnl_botones.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnl_botones.Location = New System.Drawing.Point(0, 0)
        Me.pnl_botones.Name = "pnl_botones"
        Me.pnl_botones.Size = New System.Drawing.Size(187, 450)
        Me.pnl_botones.TabIndex = 1
        '
        'tlp_botones
        '
        Me.tlp_botones.ColumnCount = 1
        Me.tlp_botones.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlp_botones.Controls.Add(Me.btn_ventas, 0, 2)
        Me.tlp_botones.Controls.Add(Me.btn_productos, 0, 1)
        Me.tlp_botones.Controls.Add(Me.btn_clientes, 0, 0)
        Me.tlp_botones.Cursor = System.Windows.Forms.Cursors.Default
        Me.tlp_botones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlp_botones.Location = New System.Drawing.Point(0, 0)
        Me.tlp_botones.Name = "tlp_botones"
        Me.tlp_botones.RowCount = 3
        Me.tlp_botones.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlp_botones.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlp_botones.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlp_botones.Size = New System.Drawing.Size(187, 450)
        Me.tlp_botones.TabIndex = 1
        '
        'btn_ventas
        '
        Me.btn_ventas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_ventas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btn_ventas.Location = New System.Drawing.Point(0, 300)
        Me.btn_ventas.Margin = New System.Windows.Forms.Padding(0)
        Me.btn_ventas.Name = "btn_ventas"
        Me.btn_ventas.Size = New System.Drawing.Size(187, 150)
        Me.btn_ventas.TabIndex = 2
        Me.btn_ventas.Text = "VENTA"
        Me.btn_ventas.UseVisualStyleBackColor = True
        ' --- ESTILO PERSONALIZADO ---
        Me.btn_ventas.BackColor = System.Drawing.Color.FromArgb(52, 152, 219)
        Me.btn_ventas.ForeColor = System.Drawing.Color.White
        Me.btn_ventas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_ventas.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_ventas.FlatAppearance.BorderSize = 0
        '
        'btn_productos
        '
        Me.btn_productos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_productos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btn_productos.Location = New System.Drawing.Point(0, 150)
        Me.btn_productos.Margin = New System.Windows.Forms.Padding(0)
        Me.btn_productos.Name = "btn_productos"
        Me.btn_productos.Size = New System.Drawing.Size(187, 150)
        Me.btn_productos.TabIndex = 1
        Me.btn_productos.Text = "PRODUCTOS"
        Me.btn_productos.UseVisualStyleBackColor = True
        ' --- ESTILO PERSONALIZADO ---
        Me.btn_productos.BackColor = System.Drawing.Color.FromArgb(46, 204, 113)
        Me.btn_productos.ForeColor = System.Drawing.Color.White
        Me.btn_productos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_productos.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_productos.FlatAppearance.BorderSize = 0
        '
        'btn_clientes
        '
        Me.btn_clientes.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_clientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btn_clientes.Location = New System.Drawing.Point(0, 0)
        Me.btn_clientes.Margin = New System.Windows.Forms.Padding(0)
        Me.btn_clientes.Name = "btn_clientes"
        Me.btn_clientes.Size = New System.Drawing.Size(187, 150)
        Me.btn_clientes.TabIndex = 0
        Me.btn_clientes.Text = "CLIENTES"
        Me.btn_clientes.UseVisualStyleBackColor = True
        ' --- ESTILO PERSONALIZADO ---
        Me.btn_clientes.BackColor = System.Drawing.Color.FromArgb(231, 76, 60)
        Me.btn_clientes.ForeColor = System.Drawing.Color.White
        Me.btn_clientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_clientes.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_clientes.FlatAppearance.BorderSize = 0
        '
        'pnl_vistas
        '
        Me.pnl_vistas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnl_vistas.Location = New System.Drawing.Point(187, 0)
        Me.pnl_vistas.Name = "pnl_vistas"
        Me.pnl_vistas.Size = New System.Drawing.Size(733, 450)
        Me.pnl_vistas.TabIndex = 2
        '
        'frm_principal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(920, 450)
        Me.Controls.Add(Me.pnl_vistas)
        Me.Controls.Add(Me.pnl_botones)
        Me.Name = "frm_principal"
        Me.Text = "Inicio"
        Me.pnl_botones.ResumeLayout(False)
        Me.tlp_botones.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnl_botones As Windows.Forms.Panel
    Friend WithEvents tlp_botones As Windows.Forms.TableLayoutPanel
    Friend WithEvents btn_ventas As Windows.Forms.Button
    Friend WithEvents btn_productos As Windows.Forms.Button
    Friend WithEvents btn_clientes As Windows.Forms.Button
    Friend WithEvents pnl_vistas As Windows.Forms.Panel
End Class
