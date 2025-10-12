<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.LaporanKeuanganToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AnalisisTransaksiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.JurnalUmumToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BukuBesarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LaporanKeuanganToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.MenuStrip1.Size = New System.Drawing.Size(784, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'LaporanKeuanganToolStripMenuItem
        '
        Me.LaporanKeuanganToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AnalisisTransaksiToolStripMenuItem, Me.JurnalUmumToolStripMenuItem, Me.BukuBesarToolStripMenuItem})
        Me.LaporanKeuanganToolStripMenuItem.Name = "LaporanKeuanganToolStripMenuItem"
        Me.LaporanKeuanganToolStripMenuItem.Size = New System.Drawing.Size(112, 20)
        Me.LaporanKeuanganToolStripMenuItem.Text = "Tahap Pencatatan"
        '
        'AnalisisTransaksiToolStripMenuItem
        '
        Me.AnalisisTransaksiToolStripMenuItem.Name = "AnalisisTransaksiToolStripMenuItem"
        Me.AnalisisTransaksiToolStripMenuItem.Size = New System.Drawing.Size(164, 22)
        Me.AnalisisTransaksiToolStripMenuItem.Text = "Analisis Transaksi"
        '
        'JurnalUmumToolStripMenuItem
        '
        Me.JurnalUmumToolStripMenuItem.Name = "JurnalUmumToolStripMenuItem"
        Me.JurnalUmumToolStripMenuItem.Size = New System.Drawing.Size(164, 22)
        Me.JurnalUmumToolStripMenuItem.Text = "Jurnal Umum"
        '
        'BukuBesarToolStripMenuItem
        '
        Me.BukuBesarToolStripMenuItem.Name = "BukuBesarToolStripMenuItem"
        Me.BukuBesarToolStripMenuItem.Size = New System.Drawing.Size(164, 22)
        Me.BukuBesarToolStripMenuItem.Text = "Buku Besar"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 461)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form2"
        Me.Text = "Form2"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents LaporanKeuanganToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents JurnalUmumToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BukuBesarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AnalisisTransaksiToolStripMenuItem As ToolStripMenuItem
End Class
