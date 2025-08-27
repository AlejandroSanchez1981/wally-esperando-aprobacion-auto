<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmbUsuariosEspAprobacion = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbEstado = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GBEsperandoAprobacion = New System.Windows.Forms.GroupBox()
        Me.DGVEsperandoAprobacion = New System.Windows.Forms.DataGridView()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtEsperandoAprobacion = New System.Windows.Forms.TextBox()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.btnActualizar = New System.Windows.Forms.ToolStripButton()
        Me.btnComenzar = New System.Windows.Forms.ToolStripButton()
        Me.btnPreparar = New System.Windows.Forms.ToolStripButton()
        Me.btnReciclar = New System.Windows.Forms.ToolStripButton()
        Me.GroupBox1.SuspendLayout()
        Me.GBEsperandoAprobacion.SuspendLayout()
        CType(Me.DGVEsperandoAprobacion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.cmbUsuariosEspAprobacion)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.cmbEstado)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.GroupBox1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(980, 70)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Filtros"
        '
        'cmbUsuariosEspAprobacion
        '
        Me.cmbUsuariosEspAprobacion.BackColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cmbUsuariosEspAprobacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbUsuariosEspAprobacion.DropDownWidth = 166
        Me.cmbUsuariosEspAprobacion.FormattingEnabled = True
        Me.cmbUsuariosEspAprobacion.Location = New System.Drawing.Point(387, 27)
        Me.cmbUsuariosEspAprobacion.Name = "cmbUsuariosEspAprobacion"
        Me.cmbUsuariosEspAprobacion.Size = New System.Drawing.Size(233, 25)
        Me.cmbUsuariosEspAprobacion.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(325, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 17)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Usuario:"
        '
        'cmbEstado
        '
        Me.cmbEstado.BackColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEstado.DropDownWidth = 166
        Me.cmbEstado.FormattingEnabled = True
        Me.cmbEstado.Location = New System.Drawing.Point(76, 27)
        Me.cmbEstado.Name = "cmbEstado"
        Me.cmbEstado.Size = New System.Drawing.Size(233, 25)
        Me.cmbEstado.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(19, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(51, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Estado:"
        '
        'GBEsperandoAprobacion
        '
        Me.GBEsperandoAprobacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GBEsperandoAprobacion.Controls.Add(Me.DGVEsperandoAprobacion)
        Me.GBEsperandoAprobacion.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.GBEsperandoAprobacion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.GBEsperandoAprobacion.Location = New System.Drawing.Point(12, 88)
        Me.GBEsperandoAprobacion.Name = "GBEsperandoAprobacion"
        Me.GBEsperandoAprobacion.Size = New System.Drawing.Size(925, 332)
        Me.GBEsperandoAprobacion.TabIndex = 1
        Me.GBEsperandoAprobacion.TabStop = False
        Me.GBEsperandoAprobacion.Text = "Registros"
        '
        'DGVEsperandoAprobacion
        '
        Me.DGVEsperandoAprobacion.AllowUserToAddRows = False
        Me.DGVEsperandoAprobacion.AllowUserToDeleteRows = False
        Me.DGVEsperandoAprobacion.AllowUserToResizeColumns = False
        Me.DGVEsperandoAprobacion.AllowUserToResizeRows = False
        Me.DGVEsperandoAprobacion.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DGVEsperandoAprobacion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.DGVEsperandoAprobacion.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.DGVEsperandoAprobacion.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.DGVEsperandoAprobacion.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DGVEsperandoAprobacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DGVEsperandoAprobacion.EnableHeadersVisualStyles = False
        Me.DGVEsperandoAprobacion.GridColor = System.Drawing.Color.Silver
        Me.DGVEsperandoAprobacion.Location = New System.Drawing.Point(6, 24)
        Me.DGVEsperandoAprobacion.Name = "DGVEsperandoAprobacion"
        Me.DGVEsperandoAprobacion.ReadOnly = True
        Me.DGVEsperandoAprobacion.RowHeadersVisible = False
        Me.DGVEsperandoAprobacion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DGVEsperandoAprobacion.Size = New System.Drawing.Size(913, 302)
        Me.DGVEsperandoAprobacion.TabIndex = 0
        Me.DGVEsperandoAprobacion.Tag = "0"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.txtEsperandoAprobacion)
        Me.GroupBox2.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.GroupBox2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.GroupBox2.Location = New System.Drawing.Point(12, 426)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(925, 223)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Visor de sucesos"
        '
        'txtEsperandoAprobacion
        '
        Me.txtEsperandoAprobacion.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtEsperandoAprobacion.BackColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.txtEsperandoAprobacion.Font = New System.Drawing.Font("Calibri", 8.75!)
        Me.txtEsperandoAprobacion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtEsperandoAprobacion.Location = New System.Drawing.Point(6, 24)
        Me.txtEsperandoAprobacion.Multiline = True
        Me.txtEsperandoAprobacion.Name = "txtEsperandoAprobacion"
        Me.txtEsperandoAprobacion.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtEsperandoAprobacion.Size = New System.Drawing.Size(913, 193)
        Me.txtEsperandoAprobacion.TabIndex = 3
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ToolStrip1.AutoSize = False
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnActualizar, Me.btnComenzar, Me.btnPreparar, Me.btnReciclar})
        Me.ToolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow
        Me.ToolStrip1.Location = New System.Drawing.Point(940, 88)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(66, 560)
        Me.ToolStrip1.TabIndex = 3
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'btnActualizar
        '
        Me.btnActualizar.BackColor = System.Drawing.Color.Transparent
        Me.btnActualizar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnActualizar.Image = CType(resources.GetObject("btnActualizar.Image"), System.Drawing.Image)
        Me.btnActualizar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.btnActualizar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnActualizar.Name = "btnActualizar"
        Me.btnActualizar.Size = New System.Drawing.Size(64, 36)
        Me.btnActualizar.Text = "Actualizar"
        '
        'btnComenzar
        '
        Me.btnComenzar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnComenzar.Image = CType(resources.GetObject("btnComenzar.Image"), System.Drawing.Image)
        Me.btnComenzar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.btnComenzar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnComenzar.Name = "btnComenzar"
        Me.btnComenzar.Size = New System.Drawing.Size(64, 36)
        Me.btnComenzar.Text = "Comenzar"
        '
        'btnPreparar
        '
        Me.btnPreparar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnPreparar.Image = CType(resources.GetObject("btnPreparar.Image"), System.Drawing.Image)
        Me.btnPreparar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.btnPreparar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPreparar.Name = "btnPreparar"
        Me.btnPreparar.Size = New System.Drawing.Size(64, 36)
        Me.btnPreparar.Text = "Preparar"
        '
        'btnReciclar
        '
        Me.btnReciclar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnReciclar.Image = CType(resources.GetObject("btnReciclar.Image"), System.Drawing.Image)
        Me.btnReciclar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.btnReciclar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnReciclar.Name = "btnReciclar"
        Me.btnReciclar.Size = New System.Drawing.Size(64, 36)
        Me.btnReciclar.Text = "Reciclar"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1004, 657)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GBEsperandoAprobacion)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PROCESOS AUTOMATICOS PARA VENTAS DE MOVISTAR"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GBEsperandoAprobacion.ResumeLayout(False)
        CType(Me.DGVEsperandoAprobacion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmbUsuariosEspAprobacion As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbEstado As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents GBEsperandoAprobacion As GroupBox
    Friend WithEvents DGVEsperandoAprobacion As DataGridView
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtEsperandoAprobacion As TextBox
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents btnActualizar As ToolStripButton
    Friend WithEvents btnComenzar As ToolStripButton
    Friend WithEvents btnPreparar As ToolStripButton
    Friend WithEvents btnReciclar As ToolStripButton
End Class
