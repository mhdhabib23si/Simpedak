namespace SIMPEDAK.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalJenisAlat { get; set; }
        public int TotalStok { get; set; }
        public List<AlatKesehatan> AlatStokKritis { get; set; } = new();
        public int PermintaanPending { get; set; }
        public List<BarangMasuk> MutasiTerkini { get; set; } = new();
    }
}
