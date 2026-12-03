using Microsoft.EntityFrameworkCore;
using SIMPEDAK.Models;
using SIMPEDAK.Services;
using System.ComponentModel.DataAnnotations;

namespace SIMPEDAK.Data
{
    /// <summary>
    /// Menerapkan EF Core migrations, membuat bootstrap admin dari konfigurasi,
    /// lalu mengisi master data awal.
    /// </summary>
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context, IConfiguration configuration)
        {
            // Database lama dibuat dengan EnsureCreated dan belum memiliki tabel riwayat migrasi.
            // Daftarkan skema lama sebagai baseline agar migrasi berikutnya dapat menaikkan
            // tipe ID ke UUID sambil mempertahankan hubungan antar tabel.
            if (context.Database.CanConnect())
                context.Database.ExecuteSqlRaw(@"
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL
BEGIN
    IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.__EFMigrationsHistory (
            MigrationId nvarchar(150) NOT NULL CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY,
            ProductVersion nvarchar(32) NOT NULL);
        INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
        VALUES (N'20261126065944_InitialCreate', N'8.0.12');
    END;

    IF COL_LENGTH(N'dbo.Users', N'FailedLoginAttempts') IS NOT NULL
       AND COL_LENGTH(N'dbo.Users', N'LockoutEndUtc') IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261126130000_AddLoginLockout')
        INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
        VALUES (N'20261126130000_AddLoginLockout', N'8.0.12');
END;");

            context.Database.Migrate();

            if (!context.Users.Any())
            {
                var email = configuration["BootstrapAdmin:Email"];
                var password = configuration["BootstrapAdmin:Password"];
                var name = configuration["BootstrapAdmin:Name"] ?? "Admin Sistem";

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    throw new InvalidOperationException(
                        "Database belum memiliki pengguna. Konfigurasikan BootstrapAdmin:Email dan BootstrapAdmin:Password melalui User Secrets atau environment variables.");
                }

                if (email.Length > 50 || string.IsNullOrWhiteSpace(name) || name.Length > 100 ||
                    password.Length < 12 || password.Length > 256 ||
                    !new EmailAddressAttribute().IsValid(email))
                {
                    throw new InvalidOperationException(
                        "Konfigurasi BootstrapAdmin tidak valid. Email harus valid; nama maksimal 100 karakter; kata sandi harus 12-256 karakter.");
                }

                context.Users.Add(new User
                {
                    IdUser = Guid.NewGuid(),
                    Nama = name,
                    Email = email.Trim(),
                    Role = RoleType.AdminSistem,
                    PasswordHash = PasswordHasher.Hash(password),
                    IsActive = true
                });
            }

            if (!context.AlatKesehatans.Any())
            {
                var alat = new[]
                {
                    new AlatKesehatan { IdAlat = Guid.Parse("20000000-0000-4000-8000-000000000001"), NamaAlat = "Sarung Tangan Medis (Box)", Kategori = "Consumable", Satuan = "Box", JumlahStok = 50, StokMinimum = 15 },
                    new AlatKesehatan { IdAlat = Guid.Parse("20000000-0000-4000-8000-000000000002"), NamaAlat = "Masker Bedah (Box)",         Kategori = "Consumable", Satuan = "Box", JumlahStok = 8,  StokMinimum = 20 },
                    new AlatKesehatan { IdAlat = Guid.Parse("20000000-0000-4000-8000-000000000003"), NamaAlat = "Infus Set",                  Kategori = "Consumable", Satuan = "Pcs", JumlahStok = 30, StokMinimum = 10 },
                    new AlatKesehatan { IdAlat = Guid.Parse("20000000-0000-4000-8000-000000000004"), NamaAlat = "Tensimeter Digital",         Kategori = "Alat Medis", Satuan = "Unit", JumlahStok = 12, StokMinimum = 3 },
                };
                context.AlatKesehatans.AddRange(alat);
            }

            context.SaveChanges();
        }
    }
}
