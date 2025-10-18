# 📊 Projek Aplikasi Keuangan Sekolah (VB.NET)

Aplikasi desktop berbasis Windows Forms Application (.NET Framework) yang dirancang untuk mengelola dan mencatat aktivitas keuangan di lingkungan sekolah. 

Aplikasi ini dibuat sebagai bagian dari [**Proyek Tugas Akhir / Mata Kuliah...**] dan mencakup siklus akuntansi dasar mulai dari pencatatan hingga pelaporan.

![VB.NET](https://img.shields.io/badge/VB.NET-512BD4?style=for-the-badge&logo=dot-net&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
*(Ganti badge di atas jika kamu pakai database lain seperti MySQL atau Access)*

---

## 📸 Tampilan Aplikasi (Screenshots)

*(Sangat disarankan untuk menambahkan screenshot di sini!)*

| Dashboard Utama | Form Pencatatan Jurnal |
| :---: | :---: |
| [Tempatkan screenshot dashboard di sini] | [Tempatkan screenshot jurnal umum di sini] |
| *(Contoh: `![Dashboard](screenshot/dashboard.png)`)* | *(Contoh: `![Jurnal](screenshot/jurnal.png)`)* |

| Tahap Pengikhtisaran | Laporan Keuangan |
| :---: | :---: |
| [Tempatkan screenshot kertas kerja di sini] | [Tempatkan screenshot neraca/laba rugi di sini] |
| *(Contoh: `![Worksheet](screenshot/worksheet.png)`)* | *(Contoh: `![Laporan](screenshot/laporan.png)`)* |

---

## ✨ Fitur Utama

Aplikasi ini dibagi menjadi beberapa modul utama yang mencerminkan siklus akuntansi:

* **Dashboard:** Tampilan navigasi utama untuk mengakses semua fitur.
* **Modul Pencatatan:**
    * **Jurnal Umum (`jurnalumum.vb`):** Form untuk menginput semua transaksi harian (debit/kredit).
    * **Buku Besar (`bukbes.vb`):** Menampilkan posting otomatis dari jurnal umum ke masing-masing akun.
* **Modul Pengikhtisaran (Siklus Akhir):**
    * **Neraca Saldo (`ner.vb`):** Menampilkan daftar saldo akun sebelum penyesuaian.
    * **Jurnal Penyesuaian (`jupe.vb`):** Form khusus untuk menginput transaksi penyesuaian di akhir periode.
    * **Kertas Kerja / Worksheet (`kerker.vb`):** Tabel kerja 10 kolom yang menggabungkan Neraca Saldo, Penyesuaian, N.S. Disesuaikan, Laba Rugi, dan Neraca.
* **Modul Laporan Keuangan:**
    * **Laporan Laba Rugi (`laru.vb`):** Menghasilkan laporan pendapatan dan beban.
    * **Laporan Neraca (`nera.vb`):** Menghasilkan laporan posisi keuangan (aset, liabilitas, ekuitas).
    * **Laporan Perubahan Modal (`pemo.vb`):** Menampilkan perubahan modal selama periode.
* **Modul Penutup:**
    * Fitur untuk membuat jurnal penutup dan neraca saldo setelah penutupan.
* **Koneksi Database:** Terhubung ke database [**Sebutkan database kamu, misal: SQL Server / MySQL / MS Access**] untuk menyimpan semua data secara persisten.

---

## 🛠️ Teknologi yang Digunakan

* **IDE:** Visual Studio 2019 [**Sesuaikan versi VS kamu**]
* **Bahasa:** Visual Basic .NET (.NET Framework 4.7.2)
* **UI:** Windows Forms (WinForms)
* **Database:** [**Sebutkan database kamu, misal: SQL Server / MySQL / MS Access**]
* **Lain-lain:** [**Sebutkan jika pakai komponen lain, misal: Crystal Reports untuk cetak, GunaUI/Bunifu untuk desain**]

---

## 🚀 Cara Menjalankan Proyek

Untuk menjalankan proyek ini di komputermu, ikuti langkah-langkah berikut:

1.  **Clone Repositori**
    ```bash
    git clone [https://github.com/](https://github.com/)[UsernameKamu]/ProjekKeuanganSekolah.git
    ```

2.  **Buka di Visual Studio**
    * Buka file `ProjekKeuanganSekolah.sln` menggunakan Visual Studio.

3.  **Setup Database (PENTING!)**
    * Impor file database `[nama_file_database].sql` atau `[nama_file].bak` yang ada di folder `/Database` ke server database (SQL Server/MySQL) kamu.
    * Buka file module koneksi (biasanya `ModuleKoneksi.vb` atau `App.config`)
    * Cari bagian **Connection String**.
    * Sesuaikan `Data Source` (nama server), `Initial Catalog` (nama database), `User ID`, dan `Password` dengan pengaturan database di komputermu.

    *Contoh Connection String (jika pakai SQL Server):*
    ```vb
    "Data Source=NAMASERVER\\SQLEXPRESS;Initial Catalog=NamaDatabaseKamu;Integrated Security=True"
    ```
    *Atau jika pakai MS Access:*
    ```vb
    "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Database\NamaDatabaseKamu.accdb"
    ```

4.  **Jalankan Aplikasi**
    * Pastikan semua *reference* / *packages* (jika ada) sudah ter-install.
    * Tekan **F5** atau klik tombol "Start" di Visual Studio untuk menjalankan aplikasi.

---

## 📁 Struktur Folder Proyek

Berikut adalah gambaran singkat struktur folder proyek ini:
