Imports MySql.Data.MySqlClient
Module koneksi
End Module
Public Module koneksiDB
    Private connString As String = "Server=localhost;Database=keuangan;Uid=root;"

    Public Function GetConnection() As MySql.Data.MySqlClient.MySqlConnection
        Return New MySqlConnection(connString)
    End Function
End Module
