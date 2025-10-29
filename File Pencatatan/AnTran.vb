Imports System.Windows.Forms
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Globalization

Public Class Antran
    ' Komponen di Form:
    ' DateTimePicker1 = Tanggal
    ' ComboBox1 = Jenis (Masuk/Keluar)
    ' TextBox2 = Keterangan
    ' TextBox7 = Bukti Transaksi
    ' TextBox5 = Nominal
    ' DataGridView1 = Tabel Kas
    ' Guna2Button1 = Simpan
    ' Guna2Button2 = Hapus

    Private Sub Antran_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.AddRange(New String() {"Masuk", "Keluar"})
        ComboBox1.SelectedIndex = 0
        TampilkanKas()
        TampilkanSaldoAkhir()
    End Sub

    ' =====================================
    ' SIMPAN DATA TRANSAKSI KAS SEKOLAH
    ' =====================================
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        bukaDB()

        ' --- Ambil saldo terakhir ---
        Dim saldoTerakhir As Decimal = 0
        Dim querySaldo As String = "SELECT saldo_akhir FROM kas_sekolah ORDER BY id_kas DESC LIMIT 1"
        cmd = New MySqlCommand(querySaldo, conn)
        Dim reader = cmd.ExecuteReader()
        If reader.Read() Then
            saldoTerakhir = reader("saldo_akhir")
        End If
        reader.Close()

        ' --- Ambil nilai dari form ---
        Dim jenis As String = ComboBox1.Text
        Dim tanggal As Date = DateTimePicker1.Value.Date
        Dim keterangan As String = TextBox2.Text
        Dim bukti As String = TextBox7.Text
        Dim nominal As Decimal = Val(TextBox5.Text)
        Dim saldoBaru As Decimal

        ' --- Hitung saldo baru ---
        If jenis = "Masuk" Then
            saldoBaru = saldoTerakhir + nominal
        Else
            saldoBaru = saldoTerakhir - nominal
        End If

        ' --- Simpan ke database ---
        Dim query As String = "INSERT INTO kas_sekolah (tanggal, jenis, keterangan, nominal, bukti_transaksi, saldo_akhir)
                               VALUES (@tgl, @jenis, @ket, @nom, @bukti, @saldo)"
        cmd = New MySqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@tgl", tanggal)
        cmd.Parameters.AddWithValue("@jenis", jenis)
        cmd.Parameters.AddWithValue("@ket", keterangan)
        cmd.Parameters.AddWithValue("@nom", nominal)
        cmd.Parameters.AddWithValue("@bukti", bukti)
        cmd.Parameters.AddWithValue("@saldo", saldoBaru)

        cmd.ExecuteNonQuery()
        MessageBox.Show("Transaksi kas berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' --- Refresh DataGridView ---
        TampilkanKas()
        ResetForm()
    End Sub

    ' =====================================
    ' TAMPIL DATA KAS SEKOLAH
    ' =====================================
    Private Sub TampilkanKas()
        bukaDB()

        ' Pastikan koneksi terbuka
        If conn.State <> ConnectionState.Open Then
            Try
                conn.Open()
            Catch ex As Exception
                MessageBox.Show("Koneksi gagal: " & ex.Message)
                Exit Sub
            End Try
        End If

        Try
            Dim da As New MySqlDataAdapter("SELECT * FROM kas_sekolah ORDER BY id_kas DESC", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView1.DataSource = dt

            ' Format angka & header
            Dim cultureID As New CultureInfo("id-ID")
            If DataGridView1.Columns.Contains("nominal") Then
                DataGridView1.Columns("nominal").DefaultCellStyle.Format = "N0"
                DataGridView1.Columns("nominal").DefaultCellStyle.FormatProvider = cultureID
                DataGridView1.Columns("nominal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            If DataGridView1.Columns.Contains("saldo_akhir") Then
                DataGridView1.Columns("saldo_akhir").DefaultCellStyle.Format = "N0"
                DataGridView1.Columns("saldo_akhir").DefaultCellStyle.FormatProvider = cultureID
                DataGridView1.Columns("saldo_akhir").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
        Catch ex As Exception
            MessageBox.Show("Error menampilkan data: " & ex.Message)
        End Try
    End Sub


    ' =====================================
    ' HAPUS DATA
    ' =====================================
    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih baris yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idKas As Integer = DataGridView1.SelectedRows(0).Cells("id_kas").Value
        Dim hasil As DialogResult = MessageBox.Show("Yakin ingin menghapus transaksi ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If hasil = DialogResult.No Then Exit Sub

        bukaDB()
        Dim query As String = "DELETE FROM kas_sekolah WHERE id_kas=@id"
        cmd = New MySqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@id", idKas)
        cmd.ExecuteNonQuery()

        MessageBox.Show("Data kas berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        TampilkanKas()
    End Sub

    ' =====================================
    ' FUNGSI TAMBAHAN
    ' =====================================
    Private Sub ResetForm()
        TextBox2.Clear()
        TextBox7.Clear()
        TextBox5.Text = "0"
        ComboBox1.SelectedIndex = 0
        DateTimePicker1.Value = Date.Now
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        Dim querySaldo As String = "SELECT saldo_akhir FROM kas_sekolah ORDER BY id_kas DESC LIMIT 1"
        Dim cmdSaldo As New MySqlCommand(querySaldo, conn)
        Dim saldoTerakhir As Object = cmdSaldo.ExecuteScalar()
        If saldoTerakhir IsNot Nothing Then
            Label5.Text = "Saldo Akhir: Rp " & FormatNumber(saldoTerakhir, 0, , , TriState.True)
        End If
    End Sub
    Private Sub TampilkanSaldoAkhir()
        bukaDB()
        Dim querySaldo As String = "SELECT saldo_akhir FROM kas_sekolah ORDER BY id_kas DESC LIMIT 1"
        Dim cmdSaldo As New MySqlCommand(querySaldo, conn)
        Dim saldoTerakhir As Object = cmdSaldo.ExecuteScalar()
        If saldoTerakhir IsNot Nothing Then
            Label5.Text = "Saldo Akhir: Rp " & FormatNumber(saldoTerakhir, 0, , , TriState.True)
        Else
            Label5.Text = "Saldo Akhir: Rp 0"
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class
