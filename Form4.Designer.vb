<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Me.LabaRugiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PerubahanModalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NeracaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DebToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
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
        Me.LaporanKeuanganToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LabaRugiToolStripMenuItem, Me.PerubahanModalToolStripMenuItem, Me.NeracaToolStripMenuItem, Me.DebToolStripMenuItem})
        Me.LaporanKeuanganToolStripMenuItem.Name = "LaporanKeuanganToolStripMenuItem"
        Me.LaporanKeuanganToolStripMenuItem.Size = New System.Drawing.Size(118, 20)
        Me.LaporanKeuanganToolStripMenuItem.Text = "Laporan Keuangan"
        '
        'LabaRugiToolStripMenuItem
        '
        Me.LabaRugiToolStripMenuItem.Name = "LabaRugiToolStripMenuItem"
        Me.LabaRugiToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.LabaRugiToolStripMenuItem.Text = "Laba-Rugi"
        '
        'PerubahanModalToolStripMenuItem
        '
        Me.PerubahanModalToolStripMenuItem.Name = "PerubahanModalToolStripMenuItem"
        Me.PerubahanModalToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.PerubahanModalToolStripMenuItem.Text = "Perubahan Modal"
        '
        'NeracaToolStripMenuItem
        '
        Me.NeracaToolStripMenuItem.Name = "NeracaToolStripMenuItem"
        Me.NeracaToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.NeracaToolStripMenuItem.Text = "Neraca"
        '
        'DebToolStripMenuItem
        '
        Me.DebToolStripMenuItem.Name = "DebToolStripMenuItem"
        Me.DebToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.DebToolStripMenuItem.Text = "Debit-Kredit"
        '
        'Form4
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form4"
        Me.Text = "Form4"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents LaporanKeuanganToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LabaRugiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PerubahanModalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NeracaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DebToolStripMenuItem As ToolStripMenuItem
End Class
