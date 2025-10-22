Imports System.Windows.Forms
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Globalization
Imports Google.Protobuf.WellKnownTypes
Public Class Antran

    ' Pastikan nama kontrol sesuai:
    ' DateTimePicker1 = Tanggal
    ' TextBox2 = Keterangan (Analisis)
    ' TextBox7 = Bukti Transaksi
    ' TextBox5 = Total Debet (Kita gunakan sebagai Nominal Total)
    ' DataGridView1 = Tabel Log Harian

    Private Sub Antran_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Muat data log saat form pertama kali dibuka
        LoadLogHarian(DateTimePicker1.Value.Date)
    End Sub

    ' ========================================================
    ' FUNGSI UTILITY & DB ACCESS
    ' ========================================================

    Private Sub SimpanLogHarian(tanggal As DateTime, keterangan As String, bukti As String, nominal As Decimal)

        Using conn As MySqlConnection = koneksiDB.GetConnection()

            ' Catatan: Jika Anda tidak punya kolom 'nominal_total', Anda bisa menggunakan 'total_debet'
            Dim sqlInsert As String =
            "INSERT INTO transaksi (tanggal, analisis_transaksi, bukti_transaksi, total_nilai) " &
            "VALUES (@tgl, @analisis, @bukti, @nominal)"

            Using cmd As New MySqlCommand(sqlInsert, conn)
                cmd.Parameters.AddWithValue("@tgl", tanggal.Date)
                cmd.Parameters.AddWithValue("@analisis", keterangan)
                cmd.Parameters.AddWithValue("@bukti", bukti)
                cmd.Parameters.AddWithValue("@nominal", nominal)

                Try
                    conn.Open()
                    cmd.ExecuteNonQuery()

                    MessageBox.Show("Catatan Transaksi Harian Berhasil Disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Langsung muat ulang DGV di sebelah kanan
                    ResetFormInput()
                    LoadLogHarian(tanggal.Date)

                Catch ex As Exception
                    MessageBox.Show("Penyimpanan Gagal. Error: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub LoadLogHarian(tanggalFilter As DateTime)
        Using conn As MySqlConnection = koneksiDB.GetConnection()
            ' Ambil data yang relevan: tanggal, keterangan_analisis, bukti, dan nominal
            Dim sqlSelect As String =
            "SELECT id_transaksi, tanggal, analisis_transaksi, bukti_transaksi, total_nilai AS nominal FROM transaksi WHERE tanggal = @tgl ORDER BY id_transaksi DESC"

            Try
                Dim dt As New DataTable()
                Using cmd As New MySqlCommand(sqlSelect, conn)
                    cmd.Parameters.AddWithValue("@tgl", tanggalFilter.Date)

                    Using adapter As New MySqlDataAdapter(cmd)
                        conn.Open()
                        adapter.Fill(dt)
                    End Using
                End Using

                DataGridView1.DataSource = dt

                Dim cultureID As New CultureInfo("id-ID")

                ' Opsional: Atur ulang tampilan header kolom DGV
                If DataGridView1.Columns.Contains("analisis_transaksi") Then
                    DataGridView1.Columns("analisis_transaksi").HeaderText = "Keterangan Transaksi"
                End If
                If DataGridView1.Columns.Contains("bukti_transaksi") Then
                    DataGridView1.Columns("bukti_transaksi").HeaderText = "Bukti Pembayaran"
                End If
                If DataGridView1.Columns.Contains("nominal") Then
                    DataGridView1.Columns("nominal").HeaderText = "Total Nominal"
                    DataGridView1.Columns("nominal").DefaultCellStyle.Format = "N0"
                    DataGridView1.Columns("nominal").DefaultCellStyle.FormatProvider = cultureID
                    DataGridView1.Columns("nominal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End If

            Catch ex As Exception
                MessageBox.Show("Gagal memuat Log Transaksi: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub ResetFormInput()
        TextBox2.Clear() ' Keterangan
        TextBox7.Clear() ' Bukti Transaksi
        TextBox5.Text = "0" ' Nominal Total (Total Debet)
        TextBox2.Focus()
    End Sub

    ' ========================================================
    ' EVENT HANDLER
    ' ========================================================

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click ' Tombol Simpan

        If String.IsNullOrWhiteSpace(TextBox2.Text) OrElse String.IsNullOrWhiteSpace(TextBox7.Text) Then
            MessageBox.Show("Keterangan dan Bukti Transaksi wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' --- FOKUS: INI ADALAH BAGIAN KRITIS ---
        Dim cultureID As New CultureInfo("id-ID")
        Dim nominalTransaksi As Decimal = 0D
        Dim textToParse As String = TextBox5.Text.Trim()


        ' Opsional: Bersihkan simbol 'Rp' jika pengguna menginputkannya
        textToParse = textToParse.Replace("Rp", "").Trim()

        ' Gunakan TryParse dengan NumberStyles.Number untuk mengakomodasi titik sebagai pemisah ribuan
        If Not Decimal.TryParse(textToParse, NumberStyles.Number, cultureID, nominalTransaksi) Then
            MessageBox.Show("Nominal Transaksi tidak valid. Pastikan format angka benar.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If nominalTransaksi <= 0 Then
            MessageBox.Show("Nominal Transaksi harus lebih besar dari nol.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Panggil Fungsi Simpan Log Harian
        SimpanLogHarian(DateTimePicker1.Value, TextBox2.Text, TextBox7.Text, nominalTransaksi)
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        ' Muat ulang log setiap kali tanggal diubah
        LoadLogHarian(DateTimePicker1.Value.Date)
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih baris yang ingin dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim barisTerpilih As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim result As DialogResult = MessageBox.Show("Anda yakin ingin menghapus data transaksi ini secara permanen dari Database?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If result = DialogResult.No Then
            Exit Sub
        End If
        Dim analisis_transaksi As Integer
        Dim id_transaksi As Integer
        If barisTerpilih.Cells("id_transaksi") IsNot Nothing AndAlso
   barisTerpilih.Cells("id_transaksi").Value IsNot Nothing AndAlso
   Integer.TryParse(barisTerpilih.Cells("id_transaksi").Value.ToString(), id_transaksi) Then
        Else
            MessageBox.Show("Gagal mendapatkan ID Transaksi. Pastikan kolom 'id_transaksi' ada di data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Using conn As MySqlConnection = koneksiDB.GetConnection()
            Dim sqlDelete As String = "DELETE FROM transaksi WHERE id_transaksi = @id"
            Using cmd As New MySqlCommand(sqlDelete, conn)
                cmd.Parameters.AddWithValue("@id", analisis_transaksi)
                Try
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    Dim dataRowView As DataRowView = CType(barisTerpilih.DataBoundItem, DataRowView)
                    dataRowView.Delete() ' Hapus dari DataTable yang terikat

                    MessageBox.Show("Baris transaksi berhasil dihapus dari Database.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Penghapusan Gagal. Error Database: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub
    Public ReadOnly Property TanggalInput() As Date
        Get
            Return DateTimePicker1.Value.Date
        End Get
    End Property
End Class