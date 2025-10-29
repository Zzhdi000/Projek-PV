<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class jupup
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2Button1 = New Guna.UI2.WinForms.Guna2Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.tanggal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nomor_akun = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.nama_akun = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.debet = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.kredit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Guna2Panel1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Guna2Panel1.Controls.Add(Me.Guna2Button1)
        Me.Guna2Panel1.Controls.Add(Me.Label1)
        Me.Guna2Panel1.Controls.Add(Me.DataGridView1)
        Me.Guna2Panel1.Location = New System.Drawing.Point(2, 0)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.Size = New System.Drawing.Size(869, 420)
        Me.Guna2Panel1.TabIndex = 24
        '
        'Guna2Button1
        '
        Me.Guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2Button1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Guna2Button1.ForeColor = System.Drawing.Color.White
        Me.Guna2Button1.Location = New System.Drawing.Point(414, 381)
        Me.Guna2Button1.Name = "Guna2Button1"
        Me.Guna2Button1.Size = New System.Drawing.Size(143, 35)
        Me.Guna2Button1.TabIndex = 26
        Me.Guna2Button1.Text = "Simpan"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(333, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(224, 33)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Jurnal Penutup"
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.tanggal, Me.nomor_akun, Me.nama_akun, Me.debet, Me.kredit})
        Me.DataGridView1.Location = New System.Drawing.Point(319, 67)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(540, 298)
        Me.DataGridView1.TabIndex = 25
        '
        'tanggal
        '
        Me.tanggal.HeaderText = "Tanggal"
        Me.tanggal.Name = "tanggal"
        '
        'nomor_akun
        '
        Me.nomor_akun.HeaderText = "No. Akun"
        Me.nomor_akun.Items.AddRange(New Object() {"111", "112", "211", "311", "511"})
        Me.nomor_akun.Name = "nomor_akun"
        Me.nomor_akun.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.nomor_akun.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'nama_akun
        '
        Me.nama_akun.HeaderText = "Nama Akun"
        Me.nama_akun.Items.AddRange(New Object() {"Kas", "Piutang", "Modal", "Utang", "Beban"})
        Me.nama_akun.Name = "nama_akun"
        Me.nama_akun.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.nama_akun.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'debet
        '
        Me.debet.HeaderText = "Debet"
        Me.debet.Name = "debet"
        '
        'kredit
        '
        Me.kredit.HeaderText = "Kredit"
        Me.kredit.Name = "kredit"
        '
        'jupup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(873, 420)
        Me.Controls.Add(Me.Guna2Panel1)
        Me.Name = "jupup"
        Me.Text = "jupup"
        Me.Guna2Panel1.ResumeLayout(False)
        Me.Guna2Panel1.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Guna2Button1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents tanggal As DataGridViewTextBoxColumn
    Friend WithEvents nomor_akun As DataGridViewComboBoxColumn
    Friend WithEvents nama_akun As DataGridViewComboBoxColumn
    Friend WithEvents debet As DataGridViewTextBoxColumn
    Friend WithEvents kredit As DataGridViewTextBoxColumn
End Class
