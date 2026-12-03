using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMPEDAK.Models
{
    /// <summary>
    /// Sesuai Tabel 4.16 (Distribusi) pada SKPL.
    /// </summary>
    public class Distribusi
    {
        [Key]
        public Guid IdDistribusi { get; set; }

        public Guid IdPermintaan { get; set; }
        [ForeignKey(nameof(IdPermintaan))]
        public Permintaan? Permintaan { get; set; }

        // ID_User di sini merujuk pada Admin Gudang yang memproses distribusi (UC-05)
        public Guid IdUser { get; set; }
        [ForeignKey(nameof(IdUser))]
        public User? User { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TanggalDistribusi { get; set; } = DateTime.Now;

        [Range(1, int.MaxValue)]
        public int JumlahKeluar { get; set; }
    }
}
