using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMPEDAK.Models
{
    /// <summary>
    /// Sesuai Tabel 4.15 (Permintaan) pada SKPL.
    /// </summary>
    public class Permintaan
    {
        [Key]
        public Guid IdPermintaan { get; set; }

        public Guid IdUser { get; set; }
        [ForeignKey(nameof(IdUser))]
        public User? User { get; set; }

        public Guid IdAlat { get; set; }
        [ForeignKey(nameof(IdAlat))]
        public AlatKesehatan? AlatKesehatan { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TanggalMinta { get; set; } = DateTime.Now;

        [Range(1, int.MaxValue)]
        public int JumlahMinta { get; set; }

        [Required, StringLength(20)]
        public string StatusPermintaan { get; set; } = StatusPermintaanType.Pending;

        // Tambahan: menyimpan alasan penolakan (dibutuhkan oleh UC-03 skenario alternatif)
        public string? AlasanTolak { get; set; }

        public Distribusi? Distribusi { get; set; }
    }

    /// <summary>
    /// Status permintaan sesuai narasi Use Case Scenario (UC-01, UC-02, UC-03, UC-05).
    /// </summary>
    public static class StatusPermintaanType
    {
        public const string Pending = "Pending";
        public const string Disetujui = "Disetujui";
        public const string Ditolak = "Ditolak";
        public const string Selesai = "Selesai";

        public static bool IsValid(string? status) =>
            status is Pending or Disetujui or Ditolak or Selesai;
    }
}
