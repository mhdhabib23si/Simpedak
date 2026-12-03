using System.ComponentModel.DataAnnotations;

namespace SIMPEDAK.Models
{
    /// <summary>
    /// Sesuai Tabel 4.12 (User) pada SKPL.
    /// Catatan: kolom "password" pada dokumen asli didefinisikan Varchar(10).
    /// Ukuran tersebut diperbesar di sini karena hasil hash password (PBKDF2)
    /// jauh lebih panjang dari 10 karakter dan menyimpan password asli (plain text)
    /// melanggar kebutuhan non-fungsional "Security" yang sudah disebutkan di dokumen.
    /// </summary>
    public class User
    {
        [Key]
        public Guid IdUser { get; set; }

        [Required, StringLength(100)]
        public string Nama { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Menyimpan hasil hash password (PBKDF2), bukan password asli
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Role { get; set; } = RoleType.StafUnit;

        // Tambahan: dipakai untuk "nonaktifkan akun" (UC-08) tanpa menghapus riwayat transaksi
        public bool IsActive { get; set; } = true;

        // Proteksi brute force pada login. Waktu lockout disimpan dalam UTC.
        public int FailedLoginAttempts { get; set; }
        public DateTime? LockoutEndUtc { get; set; }

        public ICollection<Permintaan>? Permintaans { get; set; }
        public ICollection<Distribusi>? Distribusis { get; set; }
    }

    /// <summary>
    /// Daftar role sesuai Tabel Stakeholder (2.2.1) pada SKPL.
    /// </summary>
    public static class RoleType
    {
        public const string AdminGudang = "AdminGudang";
        public const string StafUnit = "StafUnit";
        public const string ManajemenRS = "ManajemenRS";
        public const string AdminSistem = "AdminSistem";

        public static bool IsValid(string? role) =>
            role is AdminGudang or StafUnit or ManajemenRS or AdminSistem;
    }
}
