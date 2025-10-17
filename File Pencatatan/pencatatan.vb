Public Class pencatatan

    Private Sub Guna2Button4_Click(sender As Object, e As EventArgs) Handles Guna2Button4.Click

        Guna2Panel1.Controls.Clear()

        Dim frm As New jurnalumum()

        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill

        Guna2Panel1.Controls.Add(frm)
        frm.Show()
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click

        Guna2Panel1.Controls.Clear()

        Dim atn As New Antran()

        atn.TopLevel = False
        atn.FormBorderStyle = FormBorderStyle.None
        atn.Dock = DockStyle.Fill

        Guna2Panel1.Controls.Add(atn)
        atn.Show()
    End Sub
End Class
