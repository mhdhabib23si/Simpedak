using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIMPEDAK.Data;
using SIMPEDAK.Models;
using SIMPEDAK.Services;

namespace SIMPEDAK.Controllers
{
    // KF-02: hanya Admin Gudang yang dapat mengelola master data alat kesehatan
    [Authorize(Roles = RoleType.AdminGudang)]
    public class AlatKesehatanController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditLogService _auditLog;
        public AlatKesehatanController(ApplicationDbContext context, AuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IActionResult> Index(string? search)
        {
            if (search?.Length > 100) return BadRequest();

            var query = _context.AlatKesehatans.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(a => a.NamaAlat.Contains(search) || a.Kategori.Contains(search));

            return View(await query.OrderBy(a => a.NamaAlat).ToListAsync());
        }

        // UC-06 Skenario Normal - tampilkan form tambah
        public IActionResult Create() => View(new AlatKesehatan());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AlatKesehatan model)
        {
            // UC-06 Skenario Alternative - Field Wajib Kosong (divalidasi otomatis lewat ModelState)
            if (!ModelState.IsValid) return View(model);

            model.IdAlat = Guid.NewGuid();
            _context.AlatKesehatans.Add(model);
            _auditLog.Record("MasterData.AlkesCreated", nameof(AlatKesehatan), model.IdAlat);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Data Berhasil Disimpan";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var alat = await _context.AlatKesehatans.FindAsync(id);
            if (alat == null) return NotFound();
            return View(alat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, AlatKesehatan model)
        {
            if (!ModelState.IsValid) return View(model);

            var alat = await _context.AlatKesehatans.FindAsync(id);
            if (alat == null) return NotFound();

            alat.NamaAlat = model.NamaAlat;
            alat.Kategori = model.Kategori;
            alat.Satuan = model.Satuan;
            alat.JumlahStok = model.JumlahStok;
            alat.StokMinimum = model.StokMinimum;

            _auditLog.Record("MasterData.AlkesUpdated", nameof(AlatKesehatan), alat.IdAlat);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Data Berhasil Diperbarui";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var alat = await _context.AlatKesehatans.FindAsync(id);
            if (alat != null)
            {
                _context.AlatKesehatans.Remove(alat);
                _auditLog.Record("MasterData.AlkesDeleted", nameof(AlatKesehatan), alat.IdAlat);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Data Berhasil Dihapus";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
