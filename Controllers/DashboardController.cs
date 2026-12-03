using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIMPEDAK.Data;
using SIMPEDAK.Models;
using SIMPEDAK.Models.ViewModels;

namespace SIMPEDAK.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DashboardController(ApplicationDbContext context) => _context = context;

        // UC-07 Skenario Normal
        public async Task<IActionResult> Index()
        {
            var alatList = await _context.AlatKesehatans.AsNoTracking().ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalJenisAlat = alatList.Count,
                TotalStok = alatList.Sum(a => a.JumlahStok),
                AlatStokKritis = alatList.Where(a => a.JumlahStok <= a.StokMinimum)
                                          .OrderBy(a => a.JumlahStok)
                                          .ToList(),
                PermintaanPending = await _context.Permintaans.CountAsync(p => p.StatusPermintaan == StatusPermintaanType.Pending),
                MutasiTerkini = await _context.BarangMasuks
                    .Include(b => b.AlatKesehatan)
                    .OrderByDescending(b => b.TanggalMasuk)
                    .Take(5)
                    .ToListAsync()
            };

            // UC-07 Skenario Alternative - Koneksi Database Terputus ditangani otomatis
            // oleh exception handler global (lihat Program.cs -> UseExceptionHandler).

            return View(viewModel);
        }
    }
}
