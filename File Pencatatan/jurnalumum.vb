Imports System
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Globalization
Public Class jurnalumum
    ' Fungsi ini mencari Nama Akun berdasarkan Kode Akun yang diinput
    Private Function GetNamaAkun(kodeAkun As String) As String
        Dim namaAkun As String = ""
        Using conn As MySqlConnection = koneksiDB.GetConnection()
            ' Pastikan nama tabel dan kolom sesuai dengan DB Anda (daftar_akun, kode_akun, nama_akun)
            Dim sql As String = "SELECT nama_akun FROM daftar_akun WHERE kode_akun = @kode"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@kode", kodeAkun)
                Try
                    conn.Open()
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                        namaAkun = result.ToString()
                    Else
                        namaAkun = "Akun Tidak Ditemukan"
                    End If
                Catch ex As Exception
                    namaAkun = "Error DB: " & ex.Message
                End Try
            End Using
        End Using
        Return namaAkun
    End Function
    Private Sub DataGridView1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellValueChanged
        ' Asumsi Kolom Kode Akun berada di Index 0
        Const COL_KODE_AKUN As Integer = 0
        ' Asumsi Kolom Nama Akun berada di Index 1
        Const COL_NAMA_AKUN As Integer = 1

        ' Hanya proses jika perubahan terjadi pada Kolom Kode Akun
        If e.ColumnIndex = COL_KODE_AKUN AndAlso e.RowIndex >= 0 Then
            Dim kodeInput As String = DataGridView1.Rows(e.RowIndex).Cells(COL_KODE_AKUN).Value?.ToString()

            If Not String.IsNullOrWhiteSpace(kodeInput) Then
                Dim namaAkunHasil As String = GetNamaAkun(kodeInput)

                ' Isi kolom Nama Akun dengan hasil pencarian
                DataGridView1.Rows(e.RowIndex).Cells(COL_NAMA_AKUN).Value = namaAkunHasil

                ' Opsional: Pindahkan kursor ke kolom Debet setelah Nama Akun terisi
                ' DataGridView1.CurrentCell = DataGridView1.Rows(e.RowIndex).Cells(2) 
            End If
        End If
    End Sub
    Private Function HitungTotalDK() As (Decimal, Decimal)
        Dim totalD As Decimal = 0D
        Dim totalK As Decimal = 0D

        ' Asumsi kolom Debet di Index 2, Kredit di Index 3
        Const COL_DEBET As String = "Debet"
        Const COL_KREDIT As String = "Kredit"

        For Each row As DataGridViewRow In DataGridView1.Rows
            ' Lewati baris kosong atau baris baru (new row)
            If row.IsNewRow Then Continue For

            Dim valD As Decimal = 0D
            Dim valK As Decimal = 0D

            ' Coba konversi nilai Debet
            Dim cellD As DataGridViewCell = row.Cells(COL_DEBET)
            If cellD.Value IsNot Nothing AndAlso cellD.Value IsNot DBNull.Value Then
                Dim strD As String = cellD.Value.ToString().Trim()
                If Decimal.TryParse(cellD.Value.ToString(), valD) Then
                    totalD += valD
                End If
            End If

            ' Coba konversi nilai Kredit
            Dim cellK As DataGridViewCell = row.Cells(COL_KREDIT)
            If cellK.Value IsNot Nothing AndAlso cellK.Value IsNot DBNull.Value Then
                Dim strK As String = cellK.Value.ToString().Trim()
                If Decimal.TryParse(cellK.Value.ToString(), valK) Then
                    totalK += valK
                End If
            End If
        Next
        Return (totalD, totalK)
    End Function
    Private tanggalHeader As Date
    ' Ganti Sub New() default dengan ini:
    Public Sub New(ByVal tgl As Date)
        ' Panggilan wajib untuk initialize components
        InitializeComponent()

        ' Simpan data yang dikirim
        tanggalHeader = tgl
    End Sub

    ' --- PENTING: TAMPILKAN DATA DI FORM LOAD ---
    Private Sub FormJurnalUmum_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ... (kode load lainnya)
        ' Isi baris pertama DGV dengan data Header yang dikirim
        If DataGridView1.Rows.Count = 1 AndAlso DataGridView1.Rows(0).IsNewRow Then
            ' Asumsi Index Kolom: Tanggal=1, Keterangan=2
            DataGridView1.Rows(0).Cells("Tanggal").Value = tanggalHeader
            DataGridView1.Rows(0).Cells("Keterangan").Value = ""
        End If

    End Sub

    ' JIKA PENGGUNA MENAMBAH BARIS BARU:
    Private Sub DataGridView1_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DataGridView1.RowsAdded
        ' Isi otomatis untuk baris baru
        For i As Integer = e.RowIndex To e.RowIndex + e.RowCount - 1
            If DataGridView1.Rows(i).IsNewRow = False Then
                ' Asumsi Index Kolom: Tanggal=1, Keterangan=2
                DataGridView1.Rows(i).Cells("Tanggal").Value = tanggalHeader
                DataGridView1.Rows(i).Cells("Keterangan").Value = ""
            End If
        Next

    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Dim totals = HitungTotalDK()
        Dim totalDebet As Decimal = totals.Item1
        Dim totalKredit As Decimal = totals.Item2

        ' --- A. VALIDASI KRITIS ---
        If totalDebet <> totalKredit Then
            MessageBox.Show("Jurnal tidak seimbang. Total Debet harus sama dengan Total Kredit.", "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If totalDebet = 0 Then
            MessageBox.Show("Tidak ada nominal transaksi yang dimasukkan.", "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Asumsi Data Header (Tanggal, Bukti Transaksi) diambil dari kontrol di Form Analisis Transaksi
        Dim tanggalTransaksi As Date = tanggalHeader ' Diambil dari Constructor

        ' Ambil Bukti Transaksi dari TextBox di Form Analisis Transaksi (Jika Anda tidak menghapusnya)
        ' Karena Anda menghapus Keterangan, mari kita fokus pada TANGGAL dan TOTAL saja.
        ' Jika Bukti Transaksi ada di Form Analisis dan Anda tidak bisa mengaksesnya:
        Dim buktiTransaksi As String = "TRX-" & DateTime.Now.ToString("yyyyMMddhhmmss") ' Default / Buat Otomatis


        ' --- B. PROSES TRANSAKSI (SIMPAN KE DUA TABEL) ---
        Using conn As MySqlConnection = koneksiDB.GetConnection()
            conn.Open()
            Dim trans As MySqlTransaction = conn.BeginTransaction()
            Dim lastID As ULong = 0 ' Untuk menyimpan ID Transaksi yang baru dibuat

            Try
                ' --- LANGKAH 1: SIMPAN KE TABEL HEADER (transaksi) ---
                Dim sqlHeader As String = "INSERT INTO transaksi (tanggal, keterangan, bukti_transaksi, total) " &
                                          "VALUES (@tgl, @ket, @bukti, @total);" &
                                          "SELECT LAST_INSERT_ID();" ' Ambil ID yang baru dibuat

                Using cmdHeader As New MySqlCommand(sqlHeader, conn, trans)
                    cmdHeader.Parameters.AddWithValue("@tgl", tanggalTransaksi)
                    cmdHeader.Parameters.AddWithValue("@ket", "Jurnal Umum Otomatis") ' Keterangan default
                    cmdHeader.Parameters.AddWithValue("@bukti", buktiTransaksi)
                    cmdHeader.Parameters.AddWithValue("@total", totalDebet)

                    ' Eksekusi dan ambil ID Transaksi baru
                    lastID = Convert.ToUInt64(cmdHeader.ExecuteScalar())
                End Using

                ' --- LANGKAH 2: SIMPAN KE TABEL DETAIL (jurnal_umum) ---
                Dim sqlDetail As String = "INSERT INTO jurnal_umum (id_transaksi, kode_akun, posisi, jumlah) " &
                                          "VALUES (@id_transaksi, @kode_akun, @posisi, @jumlah)"

                Using cmdDetail As New MySqlCommand(sqlDetail, conn, trans)

                    ' Siapkan parameter sekali, lalu ubah nilainya di dalam loop
                    cmdDetail.Parameters.Add("@id_transaksi", MySqlDbType.UInt64).Value = lastID
                    cmdDetail.Parameters.Add("@kode_akun", MySqlDbType.VarChar)
                    cmdDetail.Parameters.Add("@posisi", MySqlDbType.VarChar, 1) ' D/K
                    cmdDetail.Parameters.Add("@jumlah", MySqlDbType.Decimal)

                    ' Loop melalui setiap baris DGV yang BUKAN baris baru
                    For Each row As DataGridViewRow In DataGridView1.Rows
                        If row.IsNewRow Then Continue For

                        ' Pastikan kolom diisi (Asumsi Index Kode Akun=3, Debet=4, Kredit=5)
                        Dim kodeAkun As String = row.Cells("Kode Akun").Value.ToString()
                        Dim debetVal As Decimal
                        Dim kreditVal As Decimal

                        Decimal.TryParse(row.Cells("Debet").Value?.ToString(), debetVal)
                        Decimal.TryParse(row.Cells("Kredit").Value?.ToString(), kreditVal)

                        If String.IsNullOrWhiteSpace(kodeAkun) Then Continue For ' Lewati baris tanpa akun

                        ' Logika Penyimpanan Debet
                        If debetVal > 0 Then
                            cmdDetail.Parameters("@kode_akun").Value = kodeAkun
                            cmdDetail.Parameters("@posisi").Value = "D"
                            cmdDetail.Parameters("@jumlah").Value = debetVal
                            cmdDetail.ExecuteNonQuery()
                        End If

                        ' Logika Penyimpanan Kredit
                        If kreditVal > 0 Then
                            cmdDetail.Parameters("@kode_akun").Value = kodeAkun
                            cmdDetail.Parameters("@posisi").Value = "K"
                            cmdDetail.Parameters("@jumlah").Value = kreditVal
                            cmdDetail.ExecuteNonQuery()
                        End If
                    Next
                End Using

                ' --- LANGKAH 3: COMMIT (Simpan permanen) ---
                trans.Commit()
                MessageBox.Show("Transaksi Jurnal Umum berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Bersihkan DGV setelah simpan
                ' FormJurnalUmum_Load(Nothing, Nothing) ' Panggil ulang load untuk refresh form

            Catch ex As Exception
                ' Jika ada error di salah satu langkah, lakukan ROLLBACK
                trans.Rollback()
                MessageBox.Show("Penyimpanan Gagal. Semua perubahan dibatalkan. Error: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
End Class
