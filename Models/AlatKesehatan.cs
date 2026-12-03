using System.ComponentModel.DataAnnotations;

namespace SIMPEDAK.Models
{
    /// <summary>
    /// Sesuai Tabel 4.13 (Alat_Kesehatan) pada SKPL.
    /// </summary>
    public class AlatKesehatan
    {
        [Key]
        public Guid IdAlat { get; set; }

        [Required, StringLength(100)]
        public string NamaAlat { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Kategori { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string Satuan { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int JumlahStok { get; set; }

        // Tambahan (tidak ada di tabel struktur data asli): diperlukan agar
        // KF-07 "peringatan stok minimum" pada Dashboard punya nilai ambang batas per item.
        [Range(0, int.MaxValue)]
        public int StokMinimum { get; set; } = 10;

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public ICollection<BarangMasuk>? BarangMasuks { get; set; }
        public ICollection<Permintaan>? Permintaans { get; set; }
    }
}
