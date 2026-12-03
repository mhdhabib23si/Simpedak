using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIMPEDAK.Data;
using SIMPEDAK.Models;
using SIMPEDAK.Services;

namespace SIMPEDAK.Controllers
{
    [Authorize(Roles = RoleType.AdminGudang)]
    public class BarangMasukController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditLogService _auditLog;
        public BarangMasukController(ApplicationDbContext context, AuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _context.BarangMasuks
                .Include(b => b.AlatKesehatan)
                .OrderByDescending(b => b.TanggalMasuk)
                .ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.AlatList = await _context.AlatKesehatans.OrderBy(a => a.NamaAlat).ToListAsync();
            return View(new BarangMasuk { TanggalMasuk = DateTime.Now });
        }

        // UC-04 Skenario Normal & Alternative
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BarangMasuk model)
        {
            var alat = await _context.AlatKesehatans.FindAsync(model.IdAlat);

            // UC-04 Skenario Alternative - ID alkes tidak terdaftar / format salah
            if (alat == null)
                ModelState.AddModelError(nameof(model.IdAlat), "Data tidak ditemukan atau format salah.");

            if (model.Keterangan?.Length > 1000)
                ModelState.AddModelError(nameof(model.Keterangan), "Keterangan maksimal 1000 karakter.");

            if (!ModelState.IsValid)
            {
                ViewBag.AlatList = await _context.AlatKesehatans.OrderBy(a => a.NamaAlat).ToListAsync();
                return View(model);
            }

            // Transaksi: simpan riwayat barang masuk + tambah stok otomatis (atomic)
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                model.IdMasuk = Guid.NewGuid();
                _context.BarangMasuks.Add(model);

                alat!.JumlahStok += model.JumlahMasuk;
                _context.AlatKesehatans.Update(alat);
                _auditLog.Record("Inventory.InboundRecorded", nameof(BarangMasuk), model.IdMasuk);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            TempData["Success"] = "Data Barang Masuk Berhasil Disimpan";
            return RedirectToAction(nameof(Index));
        }
    }
}
