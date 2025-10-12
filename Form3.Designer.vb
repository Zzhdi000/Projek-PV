<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.LaporanKeuanganToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NeracaSaldoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.JurnalPenyesuaianToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.KertasKerjaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NeracaSaldoToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LaporanKeuanganToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'LaporanKeuanganToolStripMenuItem
        '
        Me.LaporanKeuanganToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NeracaSaldoToolStripMenuItem, Me.JurnalPenyesuaianToolStripMenuItem, Me.KertasKerjaToolStripMenuItem, Me.NeracaSaldoToolStripMenuItem1})
        Me.LaporanKeuanganToolStripMenuItem.Name = "LaporanKeuanganToolStripMenuItem"
        Me.LaporanKeuanganToolStripMenuItem.Size = New System.Drawing.Size(131, 20)
        Me.LaporanKeuanganToolStripMenuItem.Text = "Tahap Pengikhtisaran"
        '
        'NeracaSaldoToolStripMenuItem
        '
        Me.NeracaSaldoToolStripMenuItem.Name = "NeracaSaldoToolStripMenuItem"
        Me.NeracaSaldoToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.NeracaSaldoToolStripMenuItem.Text = "Neraca Saldo"
        '
        'JurnalPenyesuaianToolStripMenuItem
        '
        Me.JurnalPenyesuaianToolStripMenuItem.Name = "JurnalPenyesuaianToolStripMenuItem"
        Me.JurnalPenyesuaianToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.JurnalPenyesuaianToolStripMenuItem.Text = "Jurnal Penyesuaian"
        '
        'KertasKerjaToolStripMenuItem
        '
        Me.KertasKerjaToolStripMenuItem.Name = "KertasKerjaToolStripMenuItem"
        Me.KertasKerjaToolStripMenuItem.Size = New System.Drawing.Size(174, 22)
        Me.KertasKerjaToolStripMenuItem.Text = "Kertas Kerja"
        '
        'NeracaSaldoToolStripMenuItem1
        '
        Me.NeracaSaldoToolStripMenuItem1.Name = "NeracaSaldoToolStripMenuItem1"
        Me.NeracaSaldoToolStripMenuItem1.Size = New System.Drawing.Size(174, 22)
        Me.NeracaSaldoToolStripMenuItem1.Text = "Neraca Saldo"
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form3"
        Me.Text = "Form3"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents LaporanKeuanganToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NeracaSaldoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents JurnalPenyesuaianToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents KertasKerjaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NeracaSaldoToolStripMenuItem1 As ToolStripMenuItem
End Class
