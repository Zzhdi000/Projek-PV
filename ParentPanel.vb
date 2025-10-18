Imports Guna.UI2.WinForms

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim mainColor As Color =
            ColorTranslator.FromHtml("#000142")
        Guna2Button1.FillColor = mainColor
        Guna2Button2.FillColor = mainColor
        Guna2Button3.FillColor = mainColor
        Guna2Button4.FillColor = mainColor
        Guna2Button5.FillColor = mainColor

        ShowFormInPanel(New Dashboard)
    End Sub

    Private Sub ShowFormInPanel(childForm As Form)
        Panel1.Controls.Clear()

        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        Panel1.Controls.Add(childForm)
        childForm.Show()
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        ShowFormInPanel(New Dashboard)
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        ShowFormInPanel(New pencatatan)
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        ShowFormInPanel(New pengikhitisaran)
    End Sub

    Private Sub Guna2Button4_Click(sender As Object, e As EventArgs) Handles Guna2Button4.Click
        ShowFormInPanel(New laporan)
    End Sub

    Private Sub Guna2Button5_Click(sender As Object, e As EventArgs) Handles Guna2Button5.Click
        ShowFormInPanel(New penutup)
    End Sub

End Class
