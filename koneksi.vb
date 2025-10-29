Imports MySql.Data.MySqlClient

Module koneksiDB
    Public conn As MySqlConnection
    Public cmd As MySqlCommand
    Public da As MySqlDataAdapter
    Public rd As MySqlDataReader
    Public ds As DataSet

    Public Sub bukaDB()
        Dim connectionString As String = "server=localhost;user id=root;password=;database=keuangan_sekolah"
        conn = New MySqlConnection(connectionString)

        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Koneksi ke database gagal: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function GetConnection() As MySqlConnection
        bukaDB()
        Return conn
    End Function
End Module