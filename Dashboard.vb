Public Class Dashboard
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim maincolor As Color =
            ColorTranslator.FromHtml("#000142")
        Guna2Button1.FillColor = maincolor
        Guna2Button2.FillColor = maincolor
        Guna2Button3.FillColor = maincolor
        Guna2Button4.FillColor = maincolor
        Guna2Button5.FillColor = maincolor


    End Sub

End Class