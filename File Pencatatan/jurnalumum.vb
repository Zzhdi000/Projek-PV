Imports MySql.Data.MySqlClient
Imports System.Globalization

Public Class jurnalumum  ' boleh tetap pakai nama ini

    Private Sub jurnalumum_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DateTimePicker1.Value = New Date(Now.Year, Now.Month, 1)
        DateTimePicker2.Value = Date.Now
        TampilkanLaporan()
    End Sub

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        TampilkanLaporan()
    End Sub

    Private Sub TampilkanLaporan()
        bukaDB()

        Dim query As String =
            "SELECT tanggal, jenis, keterangan, nominal, bukti_transaksi, saldo_akhir 
             FROM kas_sekolah 
             WHERE tanggal BETWEEN @tglAwal AND @tglAkhir 
             ORDER BY tanggal ASC"

        Dim da As New MySqlDataAdapter(query, conn)
        da.SelectCommand.Parameters.AddWithValue("@tglAwal", DateTimePicker1.Value.Date)
        da.SelectCommand.Parameters.AddWithValue("@tglAkhir", DateTimePicker2.Value.Date)

        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt

        ' Format tampilan angka
        Dim cultureID As New CultureInfo("id-ID")
        For Each col As DataGridViewColumn In DataGridView1.Columns
            If col.Name = "nominal" Or col.Name = "saldo_akhir" Then
                col.DefaultCellStyle.Format = "N0"
                col.DefaultCellStyle.FormatProvider = cultureID
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
        Next

        HitungTotal(dt)
    End Sub

    Private Sub HitungTotal(dt As DataTable)
        Dim totalMasuk As Decimal = 0
        Dim totalKeluar As Decimal = 0
        Dim saldoAkhir As Decimal = 0

        For Each row As DataRow In dt.Rows
            Dim jenis As String = row("jenis").ToString().ToLower()
            Dim nominal As Decimal = Convert.ToDecimal(row("nominal"))

            If jenis = "masuk" Then
                totalMasuk += nominal
            ElseIf jenis = "keluar" Then
                totalKeluar += nominal
            End If

            saldoAkhir = row("saldo_akhir")
        Next

        Label4.Text = "Total Kas Masuk: Rp " & totalMasuk.ToString("N0", New CultureInfo("id-ID"))
        Label5.Text = "Total Kas Keluar: Rp " & totalKeluar.ToString("N0", New CultureInfo("id-ID"))
        Label6.Text = "Saldo Akhir: Rp " & saldoAkhir.ToString("N0", New CultureInfo("id-ID"))
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        'button untuk cetak laporan
    End Sub
End Class
