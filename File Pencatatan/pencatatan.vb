Public Class pencatatan

    Private Sub Guna2Button4_Click(sender As Object, e As EventArgs) Handles Guna2Button4.Click

        Guna2Panel1.Controls.Clear()
        jurnalumum.TopLevel = False
        jurnalumum.FormBorderStyle = FormBorderStyle.None
        jurnalumum.Dock = DockStyle.Fill

        Guna2Panel1.Controls.Add(jurnalumum)
        jurnalumum.Show()
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click

        Guna2Panel1.Controls.Clear()
        Antran.TopLevel = False
        Antran.FormBorderStyle = FormBorderStyle.None
        Antran.Dock = DockStyle.Fill

        Guna2Panel1.Controls.Add(Antran)
        Antran.Show()
    End Sub

    Private Sub Guna2Button5_Click(sender As Object, e As EventArgs) Handles Guna2Button5.Click

        Guna2Panel1.Controls.Clear()
        bukbes.TopLevel = False
        bukbes.FormBorderStyle = FormBorderStyle.None
        bukbes.Dock = DockStyle.Fill

        Guna2Panel1.Controls.Add(bukbes)
        bukbes.Show()
    End Sub

    Private Sub pencatatan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2Panel1.Controls.Clear()
        Antran.TopLevel = False
        Antran.FormBorderStyle = FormBorderStyle.None
        Antran.Dock = DockStyle.Fill
        Guna2Panel1.Controls.Add(Antran)
        Antran.Show()
    End Sub
End Class
