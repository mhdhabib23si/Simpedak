using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMPEDAK.Models
{
    /// <summary>
    /// Sesuai Tabel 4.14 (Barang_Masuk) pada SKPL.
    /// </summary>
    public class BarangMasuk
    {
        [Key]
        public Guid IdMasuk { get; set; }

        public Guid IdAlat { get; set; }

        [ForeignKey(nameof(IdAlat))]
        public AlatKesehatan? AlatKesehatan { get; set; }

        [Range(1, int.MaxValue)]
        public int JumlahMasuk { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TanggalMasuk { get; set; } = DateTime.Now;

        [Required, StringLength(100)]
        public string Supplier { get; set; } = string.Empty;

        public string? Keterangan { get; set; }
    }
}
