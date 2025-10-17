Imports System.Windows.Forms.DataVisualization.Charting

Public Class Dashboard

    ' === Data Keuangan (Jan - Des) ===
    Private bulan() As String = {"Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agu", "Sep", "Okt", "Nov", "Des"}
    Private dataPemasukan() As Integer = {3200000, 4100000, 3800000, 4600000, 5000000, 4700000, 5200000, 5600000, 6000000, 6300000, 6500000, 7000000}
    Private dataPengeluaran() As Integer = {2200000, 2700000, 2500000, 2900000, 3100000, 3300000, 3500000, 3700000, 3900000, 4100000, 4200000, 4400000}

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === Setup tombol ===
        SetupButtons()

        ' === Bersihkan Chart ===
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()
        Chart1.Titles.Clear()
        Chart1.Legends.Clear()

        ' === Tema Chart ===
        Dim area As New ChartArea("MainArea")
        With area
            .BackColor = Color.FromArgb(30, 30, 30)
            .AxisX.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
            .AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
            .AxisX.LabelStyle.ForeColor = Color.Gainsboro
            .AxisY.LabelStyle.ForeColor = Color.Gainsboro
            .AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dot
            .AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot
            .AxisX.Interval = 1
            .AxisX.Title = "Bulan"
            .AxisY.Title = "Jumlah (Rp)"
            .AxisX.TitleForeColor = Color.Silver
            .AxisY.TitleForeColor = Color.Silver
        End With
        Chart1.ChartAreas.Add(area)

        ' === Legend ===
        Dim legend As New Legend("MainLegend")
        With legend
            .Docking = Docking.Bottom
            .Alignment = StringAlignment.Center
            .ForeColor = Color.White
            .BackColor = Color.Transparent
        End With
        Chart1.Legends.Add(legend)

        ' === Judul ===
        Dim title As New Title("Statistik Keuangan Bulanan")
        With title
            .ForeColor = Color.White
            .Font = New Font("Segoe UI Semibold", 13, FontStyle.Bold)
        End With
        Chart1.Titles.Add(title)

        ' === Properti Chart ===
        Chart1.BackColor = Color.FromArgb(25, 25, 25)
        Chart1.BorderlineColor = Color.Transparent
        Chart1.AntiAliasing = AntiAliasingStyles.All
        Chart1.TextAntiAliasingQuality = TextAntiAliasingQuality.High

        ' === Default tampil Pemasukan ===
        TampilkanData("Pemasukan")
    End Sub

    Private Sub TampilkanData(jenis As String)
        Chart1.Series.Clear()

        Dim s As New Series(jenis)
        With s
            .ChartType = SeriesChartType.SplineArea
            .BorderWidth = 3
            .MarkerStyle = MarkerStyle.Circle
            .MarkerSize = 6
            .Font = New Font("Segoe UI", 8, FontStyle.Bold)
            .IsValueShownAsLabel = True
            .LabelForeColor = Color.White
        End With

        If jenis = "Pemasukan" Then
            s.Color = Color.FromArgb(180, 0, 255, 128) ' hijau neon transparan
            s.MarkerColor = Color.Lime
            For i = 0 To bulan.Length - 1
                s.Points.AddXY(bulan(i), dataPemasukan(i))
            Next
        ElseIf jenis = "Pengeluaran" Then
            s.Color = Color.FromArgb(180, 255, 80, 80) ' merah lembut transparan
            s.MarkerColor = Color.FromArgb(255, 120, 120)
            For i = 0 To bulan.Length - 1
                s.Points.AddXY(bulan(i), dataPengeluaran(i))
            Next
        End If

        Chart1.Series.Add(s)
    End Sub

    ' === Tombol Modern ===
    Private Sub SetupButtons()
        ' Tombol Pemasukan
        With Guna2Button1
            .Text = "Pemasukan"
            .FillColor = Color.FromArgb(46, 204, 113)
            .ForeColor = Color.White
            .Font = New Font("Segoe UI Semibold", 10, FontStyle.Bold)
            .BorderRadius = 25
            .Animated = True
            .BackColor = Color.Transparent
            .UseTransparentBackground = True
            .ShadowDecoration.Enabled = False
            .BorderThickness = 0
            .Cursor = Cursors.Hand
        End With

        ' Tombol Pengeluaran
        With Guna2Button2
            .Text = "Pengeluaran"
            .FillColor = Color.FromArgb(25, 25, 25) ' Hitam elegan by default
            .ForeColor = Color.White
            .Font = New Font("Segoe UI Semibold", 10, FontStyle.Bold)
            .BorderRadius = 25
            .Animated = True
            .BackColor = Color.Transparent
            .UseTransparentBackground = True
            .ShadowDecoration.Enabled = False
            .BorderThickness = 0
            .Cursor = Cursors.Hand
        End With
    End Sub

    ' === Klik Tombol Pemasukan ===
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        TampilkanData("Pemasukan")
        Guna2Button1.FillColor = Color.FromArgb(46, 204, 113)
        Guna2Button2.FillColor = Color.FromArgb(25, 25, 25) ' Hitam saat nonaktif
    End Sub

    ' === Klik Tombol Pengeluaran ===
    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        TampilkanData("Pengeluaran")
        Guna2Button2.FillColor = Color.FromArgb(200, 60, 60)
        Guna2Button1.FillColor = Color.FromArgb(25, 25, 25) ' Hitam saat nonaktif
    End Sub

End Class
