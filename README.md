# SIMPEDAK
Sistem Informasi Pengelolaan Stok dan Distribusi Alat Kesehatan
Template kode berdasarkan dokumen SKPL Kelompok 7.

Stack: **ASP.NET Core 8.0 MVC** + **Entity Framework Core** + **SQL Server**, sesuai bagian "Lingkungan Operasi" pada SKPL.

## 1. Persiapan
1. Install .NET 8 SDK: https://dotnet.microsoft.com/download
2. Install SQL Server (Express/Developer edition) atau gunakan SQL Server yang sudah ada.
3. Buka folder project ini di Visual Studio 2022 / VS Code.

## 2. Konfigurasi Database
Edit connection string di `appsettings.json` sesuai instance SQL Server Anda:
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=SIMPEDAK_DB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

## 3. Konfigurasi Awal dan Jalankan

Database baru memerlukan akun admin pertama dari konfigurasi eksternal (User Secrets untuk Development atau environment variables untuk deployment). Jangan commit kata sandi:

```bash
dotnet user-secrets set "BootstrapAdmin:Email" "admin@contoh.invalid"
dotnet user-secrets set "BootstrapAdmin:Name" "Admin Sistem"
dotnet user-secrets set "BootstrapAdmin:Password" "<kata-sandi-random-minimal-12-karakter>"
dotnet user-secrets set "Recaptcha:SiteKey" "<site-key-domain-anda>"
dotnet user-secrets set "Recaptcha:SecretKey" "<secret-key-domain-anda>"
```

Environment variables yang setara: `BootstrapAdmin__Email`, `BootstrapAdmin__Name`, `BootstrapAdmin__Password`, `Recaptcha__SiteKey`, dan `Recaptcha__SecretKey`. Login menolak CAPTCHA yang tidak dikonfigurasi atau gagal diverifikasi.

Saat database belum memiliki pengguna, aplikasi membuat satu akun Admin Sistem dari `BootstrapAdmin`. Admin tersebut dapat membuat akun ber-role lainnya. Jika database sudah berisi akun, kredensial bootstrap tidak digunakan.

```bash
dotnet restore
dotnet run
```
Saat pertama kali dijalankan, aplikasi menerapkan EF Core migrations, membuat bootstrap admin, dan mengisi 4 master data alat. Database lama yang dibuat dengan `EnsureCreated` akan diadopsi sebagai baseline, lalu dimigrasikan dengan mempertahankan relasi dan riwayatnya. Lihat `Data/DbInitializer.cs`.

## 4. Konfigurasi reCAPTCHA v2
Halaman login memakai reCAPTCHA v2 Checkbox. Daftarkan domain aplikasi pada Google reCAPTCHA untuk mendapatkan Site Key dan Secret Key. Site Key dipakai di halaman login, sedangkan Secret Key hanya dipakai server untuk memverifikasi token ke endpoint Google.

`appsettings.Development.json` berisi kunci uji resmi Google agar login dapat dicoba secara lokal. Kunci uji ini selalu meloloskan verifikasi dan tidak melindungi aplikasi. Untuk domain nyata/Production, atur kedua nilai berikut melalui environment variables atau secret manager; jangan gunakan kunci uji:
- `Recaptcha:SiteKey`
- `Recaptcha:SecretKey`

Contoh environment variables: `Recaptcha__SiteKey` dan `Recaptcha__SecretKey`. Login akan ditolak jika CAPTCHA belum dikonfigurasi, token tidak ada, atau verifikasi ke Google gagal.

## 5. Format ID
ID untuk pengguna, alat kesehatan, barang masuk, permintaan, dan distribusi memakai UUID (`uniqueidentifier` di SQL Server). Database lama dimigrasikan otomatis saat aplikasi mulai, dengan relasi dan riwayat transaksi dipertahankan.

## 6. Struktur Project
```
SIMPEDAK/
├── Models/                 # Entitas EF Core (sesuai ERD: User, AlatKesehatan, BarangMasuk, Permintaan, Distribusi)
│   └── ViewModels/         # Model khusus untuk form/halaman (Dashboard, Laporan, User)
├── Data/
│   ├── ApplicationDbContext.cs
│   └── DbInitializer.cs    # Seed master data dan bootstrap admin terkonfigurasi
├── Services/
│   ├── PasswordHasher.cs   # Hashing password (PBKDF2)
│   └── AuditLogService.cs  # Audit log tanpa kata sandi
├── Controllers/             # 1 controller per Use Case utama
├── Views/                   # Razor View, Bootstrap 5
└── Program.cs                # Konfigurasi DI, Auth Cookie + RBAC
```

## 7. Pemetaan ke Dokumen SKPL
| Kebutuhan Fungsional | Implementasi |
|---|---|
| KF-01 Login RBAC | `AccountController`, Cookie Authentication + `ClaimTypes.Role` |
| KF-02 Kelola Master Data Alat | `AlatKesehatanController` (CRUD) |
| KF-03 Catat Barang Masuk | `BarangMasukController` (otomatis menambah stok) |
| KF-04 Permintaan Digital | `PermintaanController.Create` (role Staf Unit) |
| KF-05 Validasi Permintaan | `PermintaanController.Setujui` / `Tolak` (role Admin Gudang) |
| KF-06 Auto-deduct Stok | `DistribusiController.Proses` (transaksi DB) |
| KF-07 Dashboard Real-time | `DashboardController` + `StokMinimum` per alat |
| KF-08 Laporan Mutasi | `LaporanController` |
| KF-09 Manajemen Pengguna | `UserController` (role Admin Sistem) |

## 8. Penyesuaian dari Dokumen Asli (perlu diketahui)
Beberapa hal kecil disesuaikan dari Struktur Tabel di SKPL karena alasan teknis/keamanan:
- **Tabel User.password** di dokumen didefinisikan `Varchar(10)`. Pada implementasi ini diganti menjadi `PasswordHash` (string, tanpa batas panjang tetap) karena hasil hash PBKDF2 jauh lebih panjang dari 10 karakter, dan menyimpan password asli (plain text) melanggar kebutuhan non-fungsional "Security" yang sudah disebut di SKPL Anda sendiri.
- **Tabel Alat_Kesehatan** ditambahkan kolom `StokMinimum` (int) — tidak ada di tabel struktur data asli, tapi diperlukan agar KF-07 ("peringatan stok minimum" di Dashboard) punya nilai ambang batas per item alat.
- **Tabel User** ditambahkan kolom `IsActive` (bool) untuk mendukung fitur "nonaktifkan akun" di UC-08 tanpa harus menghapus baris data (supaya riwayat Permintaan/Distribusi milik user tersebut tetap valid secara referensial).
- **Tabel Permintaan** ditambahkan kolom `AlasanTolak` (string, opsional) untuk menyimpan alasan penolakan sesuai skenario alternatif UC-03 dan UC-05.
- **AlatKesehatan** memiliki `RowVersion` untuk mendeteksi konflik saat stok diperbarui bersamaan, dan **AuditLogs** mencatat event keamanan tanpa menyimpan kata sandi.

Jika database lokal lama sudah pernah diisi akun demo, ganti/nonaktifkan akun tersebut sebelum digunakan karena kredensial demo lama pernah disimpan di source code.

## 9. Yang Masih Perlu Dikembangkan
Template ini mencakup seluruh alur fungsional inti (login, master data, barang masuk, permintaan → validasi → distribusi → laporan, kelola pengguna). Beberapa hal yang belum dibuat dan bisa Anda kembangkan sendiri sesuai kebutuhan tugas:
- Halaman Registrasi Akun mandiri (mockup 5.2) — saat ini akun hanya dibuat oleh Admin Sistem via "Kelola Pengguna", sesuai use case UC-08 di SKPL. Jika dosen meminta self-registration terbuka, tambahkan controller/view terpisah.
- Halaman Profil Saya & Pengaturan Sistem (mockup 5.11–5.12).
- Validasi sisi client (jQuery Validation) — saat ini validasi server-side via Data Annotations sudah berjalan, tapi belum ada script client-side untuk validasi instan.
- Ekspor laporan ke PDF/Excel asli (saat ini contoh ekspor menggunakan CSV sederhana).
- Unit test / integration test.

## 10. Catatan Penting
NuGet packages (`Microsoft.EntityFrameworkCore.SqlServer`, dll) **belum di-restore** karena dibuat di lingkungan sandbox tanpa akses internet ke nuget.org. Jalankan `dotnet restore` di komputer Anda yang terhubung internet sebelum `dotnet run`.
