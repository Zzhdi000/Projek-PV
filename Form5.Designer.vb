<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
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
        Me.TahapPenutupToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.JurnalPenutupToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BBSetelahPenutupanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NeracaSaldoSthPenutupanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.JurnalPembalikToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DwasdwaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TahapPenutupToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'TahapPenutupToolStripMenuItem
        '
        Me.TahapPenutupToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.JurnalPenutupToolStripMenuItem, Me.BBSetelahPenutupanToolStripMenuItem, Me.NeracaSaldoSthPenutupanToolStripMenuItem, Me.JurnalPembalikToolStripMenuItem, Me.DwasdwaToolStripMenuItem})
        Me.TahapPenutupToolStripMenuItem.Name = "TahapPenutupToolStripMenuItem"
        Me.TahapPenutupToolStripMenuItem.Size = New System.Drawing.Size(98, 20)
        Me.TahapPenutupToolStripMenuItem.Text = "Tahap Penutup"
        '
        'JurnalPenutupToolStripMenuItem
        '
        Me.JurnalPenutupToolStripMenuItem.Name = "JurnalPenutupToolStripMenuItem"
        Me.JurnalPenutupToolStripMenuItem.Size = New System.Drawing.Size(226, 22)
        Me.JurnalPenutupToolStripMenuItem.Text = "Jurnal Penutup"
        '
        'BBSetelahPenutupanToolStripMenuItem
        '
        Me.BBSetelahPenutupanToolStripMenuItem.Name = "BBSetelahPenutupanToolStripMenuItem"
        Me.BBSetelahPenutupanToolStripMenuItem.Size = New System.Drawing.Size(226, 22)
        Me.BBSetelahPenutupanToolStripMenuItem.Text = "BB setelah Penutupan"
        '
        'NeracaSaldoSthPenutupanToolStripMenuItem
        '
        Me.NeracaSaldoSthPenutupanToolStripMenuItem.Name = "NeracaSaldoSthPenutupanToolStripMenuItem"
        Me.NeracaSaldoSthPenutupanToolStripMenuItem.Size = New System.Drawing.Size(226, 22)
        Me.NeracaSaldoSthPenutupanToolStripMenuItem.Text = "Neraca saldo St;h Penutupan"
        '
        'JurnalPembalikToolStripMenuItem
        '
        Me.JurnalPembalikToolStripMenuItem.Name = "JurnalPembalikToolStripMenuItem"
        Me.JurnalPembalikToolStripMenuItem.Size = New System.Drawing.Size(226, 22)
        Me.JurnalPembalikToolStripMenuItem.Text = "Jurnal Pembalik"
        '
        'DwasdwaToolStripMenuItem
        '
        Me.DwasdwaToolStripMenuItem.Name = "DwasdwaToolStripMenuItem"
        Me.DwasdwaToolStripMenuItem.Size = New System.Drawing.Size(226, 22)
        Me.DwasdwaToolStripMenuItem.Text = "dwasdwa"
        '
        'Form5
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form5"
        Me.Text = "Form5"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents TahapPenutupToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents JurnalPenutupToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BBSetelahPenutupanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NeracaSaldoSthPenutupanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents JurnalPembalikToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DwasdwaToolStripMenuItem As ToolStripMenuItem
End Class
