Imports Guna.UI2.WinForms

Public Class penutup

    ' === Warna tema ===
    Private ReadOnly warnaAktif As Color = ColorTranslator.FromHtml("#00A2EA") ' biru elegan
    Private ReadOnly warnaNonAktif As Color = Color.FromArgb(55, 55, 55)       ' abu gelap solid
    Private ReadOnly warnaHover As Color = ColorTranslator.FromHtml("#33B8FF") ' biru terang saat hover
    Private ReadOnly warnaTeksAktif As Color = Color.White
    Private ReadOnly warnaTeksNonAktif As Color = Color.LightGray

    Private Sub penutup_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === Warna dasar & transparansi ===
        Me.BackColor = Color.FromArgb(30, 30, 30)
        Me.TransparencyKey = Me.BackColor

        Guna2Panel1.FillColor = Color.Transparent
        Guna2Panel1.BackColor = Color.Transparent

        ' === Setup tombol ===
        SetupButtons()

        ' Default aktif tombol pertama
        SetButtonAktif(Guna2Button1)
        TampilkanForm(New jupup())
    End Sub

    Private Sub SetupButtons()
        For Each ctrl As Control In Me.Controls.OfType(Of Guna.UI2.WinForms.Guna2Button)
            Dim btn = CType(ctrl, Guna.UI2.WinForms.Guna2Button)

            With btn
                .AutoRoundedCorners = True
                .BorderRadius = .Height \ 2
                '.Animated = True ' nonaktifkan jika ingin lebih ringan
                .Cursor = Cursors.Hand
                .FillColor = warnaNonAktif
                .ForeColor = warnaTeksNonAktif
                .UseTransparentBackground = True
                .HoverState.FillColor = warnaHover
                .HoverState.ForeColor = warnaTeksAktif
                .PressedColor = Color.FromArgb(70, 70, 70)
            End With

            ' Efek kecil saat hover
            AddHandler btn.MouseEnter, Sub() btn.Size = New Size(btn.Width + 2, btn.Height + 2)
            AddHandler btn.MouseLeave, Sub() btn.Size = New Size(btn.Width - 2, btn.Height - 2)
        Next
    End Sub

    ' === Warna aktif/nonaktif ===
    Private Sub SetButtonAktif(btnAktif As Guna.UI2.WinForms.Guna2Button)
        Dim semuaBtn = {Guna2Button1, Guna2Button2, Guna2Button3, Guna2Button4} ' 🔹 tambah 1 tombol baru
        For Each b In semuaBtn
            If b Is btnAktif Then
                b.FillColor = warnaAktif
                b.ForeColor = warnaTeksAktif
            Else
                b.FillColor = warnaNonAktif
                b.ForeColor = warnaTeksNonAktif
            End If
        Next
    End Sub

    ' === Ganti form di panel ===
    Private Sub TampilkanForm(frm As Form)
        Guna2Panel1.Controls.Clear()
        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill
        Guna2Panel1.Controls.Add(frm)
        frm.Show()
    End Sub

    ' === Tombol navigasi ===
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        SetButtonAktif(Guna2Button1)
        TampilkanForm(New jupup())
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        SetButtonAktif(Guna2Button2)
        TampilkanForm(New bbh())
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        SetButtonAktif(Guna2Button3)
        TampilkanForm(New nsp())
    End Sub

    Private Sub Guna2Button4_Click(sender As Object, e As EventArgs) Handles Guna2Button4.Click
        SetButtonAktif(Guna2Button4)
        ' 🔹 Ganti dengan form yang kamu mau tampilkan
        TampilkanForm(New jupem())
    End Sub

End Class
