Imports System.Windows.Forms.DataVisualization.Charting

Public Class Dashboard

    ' === Data Keuangan (Jan - Des) ===
    Private bulan() As String = {"Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agu", "Sep", "Okt", "Nov", "Des"}
    Private dataPemasukan() As Integer = {3200000, 4100000, 3800000, 4600000, 5000000, 4700000, 5200000, 5600000, 6000000, 6300000, 6500000, 7000000}
    Private dataPengeluaran() As Integer = {2200000, 2700000, 2500000, 2900000, 3100000, 3300000, 3500000, 3700000, 3900000, 4100000, 4200000, 4400000}

    ' === Enum untuk menghindari kesalahan ketik string ===
    Private Enum JenisDataChart
        Pemasukan
        Pengeluaran
    End Enum

    ' === Warna tema tombol terpusat ===
    Private ReadOnly warnaNonAktif As Color = Color.FromArgb(55, 55, 55)
    Private ReadOnly warnaHover As Color = Color.FromArgb(80, 80, 80)
    Private ReadOnly warnaAktifPemasukan As Color = Color.FromArgb(46, 204, 113)
    Private ReadOnly warnaAktifPengeluaran As Color = Color.FromArgb(200, 60, 60)
    Private ReadOnly warnaTeksNonAktif As Color = Color.Gainsboro
    Private ReadOnly warnaTeksAktif As Color = Color.White

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === Setup tombol ===
        SetupButtons()

        ' === Ubah warna label (lebih ringkas) ===
        Dim warnaBiruElegan As Color = ColorTranslator.FromHtml("#00A2EA")
        For Each lbl As Label In {Label2, Label3, Label4}
            lbl.ForeColor = Color.White
            lbl.BackColor = warnaBiruElegan
        Next

        ' === Setup Chart ===
        SetupChart()

        ' === Default tampil Pemasukan ===
        TampilkanData(JenisDataChart.Pemasukan)
        ' Langsung aktifkan tombol Pemasukan saat load
        UpdateTombolAktif(Guna2Button1)
    End Sub

    Private Sub SetupChart()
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
    End Sub

    Private Sub TampilkanData(jenis As JenisDataChart)
        Chart1.Series.Clear()

        Dim s As New Series(jenis.ToString()) ' Menggunakan Enum.ToString() sebagai nama
        With s
            .ChartType = SeriesChartType.SplineArea
            .BorderWidth = 3
            .MarkerStyle = MarkerStyle.Circle
            .MarkerSize = 6
            .Font = New Font("Segoe UI", 8, FontStyle.Bold)
            .IsValueShownAsLabel = True
            .LabelForeColor = Color.White
        End With

        ' Variabel untuk menampung data dan warna
        Dim seriColor As Color
        Dim markerColor As Color
        Dim dataArray As Integer()

        ' Tentukan data dan warna berdasarkan jenis
        If jenis = JenisDataChart.Pemasukan Then
            seriColor = Color.FromArgb(180, 0, 255, 128) ' hijau neon transparan
            markerColor = Color.Lime
            dataArray = dataPemasukan
        ElseIf jenis = JenisDataChart.Pengeluaran Then
            seriColor = Color.FromArgb(180, 255, 80, 80) ' merah lembut transparan
            markerColor = Color.FromArgb(255, 120, 120)
            dataArray = dataPengeluaran
        End If

        ' Terapkan warna
        s.Color = seriColor
        s.MarkerColor = markerColor

        ' Isi data (hanya satu loop)
        For i = 0 To bulan.Length - 1
            s.Points.AddXY(bulan(i), dataArray(i))
        Next

        Chart1.Series.Add(s)
    End Sub

    ' === Tombol Modern ===
    Private Sub SetupButtons()
        ' === Terapkan gaya ke semua tombol Guna2 ===
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Guna.UI2.WinForms.Guna2Button Then
                Dim btn = CType(ctrl, Guna.UI2.WinForms.Guna2Button)
                With btn
                    .AutoRoundedCorners = True
                    .BorderRadius = .Height \ 2
                    .BorderThickness = 0
                    '.Animated = True
                    .UseTransparentBackground = True
                    .BackColor = Color.Transparent
                    .ShadowDecoration.Enabled = False
                    .Cursor = Cursors.Hand
                    .FillColor = warnaNonAktif ' Menggunakan variabel terpusat
                    .ForeColor = warnaTeksNonAktif ' Menggunakan variabel terpusat
                    .Font = New Font("Segoe UI Semibold", 10, FontStyle.Bold)
                End With

                ' Event Handler untuk Hover (Masuk)
                AddHandler btn.MouseEnter, Sub(sender, e)
                                               Dim b = CType(sender, Guna.UI2.WinForms.Guna2Button)
                                               ' Hanya ubah warna jika BUKAN tombol yang sedang aktif
                                               If b.FillColor <> warnaAktifPemasukan AndAlso b.FillColor <> warnaAktifPengeluaran Then
                                                   b.FillColor = warnaHover
                                                   b.ForeColor = Color.White
                                               End If
                                           End Sub

                ' Event Handler untuk Hover (Keluar)
                AddHandler btn.MouseLeave, Sub(sender, e)
                                               Dim b = CType(sender, Guna.UI2.WinForms.Guna2Button)
                                               ' Hanya ubah warna jika BUKAN tombol yang sedang aktif
                                               If b.FillColor <> warnaAktifPemasukan AndAlso b.FillColor <> warnaAktifPengeluaran Then
                                                   b.FillColor = warnaNonAktif
                                                   b.ForeColor = warnaTeksNonAktif
                                               End If
                                           End Sub
            End If
        Next
    End Sub

    ' === Metode terpusat untuk mengelola status tombol aktif ===
    Private Sub UpdateTombolAktif(tombolAktif As Guna.UI2.WinForms.Guna2Button)
        ' 1. Reset semua tombol ke status non-aktif
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Guna.UI2.WinForms.Guna2Button Then
                Dim btn = CType(ctrl, Guna.UI2.WinForms.Guna2Button)
                btn.FillColor = warnaNonAktif
                btn.ForeColor = warnaTeksNonAktif
            End If
        Next

        ' 2. Atur warna untuk tombol yang dipilih (aktif)
        If tombolAktif Is Guna2Button1 Then
            tombolAktif.FillColor = warnaAktifPemasukan
        ElseIf tombolAktif Is Guna2Button2 Then
            tombolAktif.FillColor = warnaAktifPengeluaran
        End If
        tombolAktif.ForeColor = warnaTeksAktif
    End Sub

    ' === Klik Tombol Pemasukan ===
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        TampilkanData(JenisDataChart.Pemasukan)
        UpdateTombolAktif(Guna2Button1)
    End Sub

    ' === Klik Tombol Pengeluaran ===
    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        TampilkanData(JenisDataChart.Pengeluaran)
        UpdateTombolAktif(Guna2Button2)
    End Sub

End Class