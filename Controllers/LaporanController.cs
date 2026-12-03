using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIMPEDAK.Data;
using SIMPEDAK.Models;
using SIMPEDAK.Models.ViewModels;

namespace SIMPEDAK.Controllers
{
    [Authorize(Roles = $"{RoleType.AdminGudang},{RoleType.ManajemenRS}")]
    public class LaporanController : Controller
    {
        private readonly ApplicationDbContext _context;
        public LaporanController(ApplicationDbContext context) => _context = context;

        // UC-09 Skenario Normal & Alternative
        public async Task<IActionResult> Index(DateTime? dari, DateTime? sampai, string? kategori)
        {
            if (!ModelState.IsValid || (dari.HasValue && sampai.HasValue && dari > sampai) ||
                kategori?.Length > 50)
                return BadRequest();

            var kategoriTerdaftar = await _context.AlatKesehatans
                .Select(a => a.Kategori)
                .Distinct()
                .ToListAsync();
            if (!string.IsNullOrWhiteSpace(kategori) &&
                !kategoriTerdaftar.Contains(kategori, StringComparer.Ordinal))
                return BadRequest();

            var tglDari = dari ?? DateTime.Now.AddMonths(-1);
            var tglSampai = sampai ?? DateTime.Now;

            var masukQuery = _context.BarangMasuks
                .Include(b => b.AlatKesehatan)
                .Where(b => b.TanggalMasuk >= tglDari && b.TanggalMasuk <= tglSampai);

            var keluarQuery = _context.Distribusis
                .Include(d => d.Permintaan).ThenInclude(p => p!.AlatKesehatan)
                .Include(d => d.Permintaan).ThenInclude(p => p!.User)
                .Where(d => d.TanggalDistribusi >= tglDari && d.TanggalDistribusi <= tglSampai);

            if (!string.IsNullOrWhiteSpace(kategori))
            {
                masukQuery = masukQuery.Where(b => b.AlatKesehatan!.Kategori == kategori);
                keluarQuery = keluarQuery.Where(d => d.Permintaan!.AlatKesehatan!.Kategori == kategori);
            }

            var viewModel = new LaporanMutasiViewModel
            {
                TanggalDari = tglDari,
                TanggalSampai = tglSampai,
                Kategori = kategori,
                BarangMasukList = await masukQuery.OrderByDescending(b => b.TanggalMasuk).ToListAsync(),
                DistribusiList = await keluarQuery.OrderByDescending(d => d.TanggalDistribusi).ToListAsync(),
                KategoriList = kategoriTerdaftar
            };

            // "Data tidak ditemukan untuk periode tersebut" ditangani di View

            return View(viewModel);
        }

        // UC-10: Unduh/Cetak Laporan (contoh ekspor sederhana ke CSV, bisa dikembangkan ke PDF/Excel)
        public async Task<IActionResult> Export(DateTime? dari, DateTime? sampai)
        {
            if (!ModelState.IsValid || (dari.HasValue && sampai.HasValue && dari > sampai))
                return BadRequest();

            try
            {
                var tglDari = dari ?? DateTime.Now.AddMonths(-1);
                var tglSampai = sampai ?? DateTime.Now;

                var masuk = await _context.BarangMasuks.Include(b => b.AlatKesehatan)
                    .Where(b => b.TanggalMasuk >= tglDari && b.TanggalMasuk <= tglSampai)
                    .ToListAsync();

                var keluar = await _context.Distribusis.Include(d => d.Permintaan).ThenInclude(p => p!.AlatKesehatan)
                    .Where(d => d.TanggalDistribusi >= tglDari && d.TanggalDistribusi <= tglSampai)
                    .ToListAsync();

                var sb = new StringBuilder();
                sb.AppendLine("Tipe,Tanggal,Nama Alat,Jumlah,Keterangan");

                foreach (var m in masuk)
                    sb.AppendLine($"Masuk,{m.TanggalMasuk:yyyy-MM-dd},{CsvText(m.AlatKesehatan?.NamaAlat)},{m.JumlahMasuk},{CsvText(m.Supplier)}");

                foreach (var d in keluar)
                    sb.AppendLine($"Keluar,{d.TanggalDistribusi:yyyy-MM-dd},{CsvText(d.Permintaan?.AlatKesehatan?.NamaAlat)},-{d.JumlahKeluar},Distribusi");

                var bytes = Encoding.UTF8.GetBytes(sb.ToString());
                return File(bytes, "text/csv", $"LaporanMutasi_{DateTime.Now:yyyyMMdd}.csv");
            }
            catch
            {
                // UC-10 Skenario Alternative - Gagal Ekspor
                TempData["Error"] = "Gagal menghasilkan laporan. Silakan coba lagi.";
                return RedirectToAction(nameof(Index));
            }
        }

        private static string CsvText(string? value)
        {
            var safeValue = value ?? string.Empty;
            var firstNonWhitespace = safeValue.TrimStart();
            if ((firstNonWhitespace.Length > 0 && "=+-@".Contains(firstNonWhitespace[0])) ||
                (safeValue.Length > 0 && safeValue[0] is '\t' or '\r' or '\n'))
                safeValue = "'" + safeValue;

            return $"\"{safeValue.Replace("\"", "\"\"")}\"";
        }
    }
}
