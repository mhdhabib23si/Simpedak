namespace SIMPEDAK.Models.ViewModels
{
    public class LaporanMutasiViewModel
    {
        public DateTime TanggalDari { get; set; }
        public DateTime TanggalSampai { get; set; }
        public string? Kategori { get; set; }
        public List<BarangMasuk> BarangMasukList { get; set; } = new();
        public List<Distribusi> DistribusiList { get; set; } = new();
        public List<string> KategoriList { get; set; } = new();
    }
}
