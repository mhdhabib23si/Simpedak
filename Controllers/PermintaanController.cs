using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIMPEDAK.Data;
using SIMPEDAK.Models;
using SIMPEDAK.Services;

namespace SIMPEDAK.Controllers
{
    [Authorize]
    public class PermintaanController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditLogService _auditLog;
        public PermintaanController(ApplicationDbContext context, AuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // UC-02: Staf Unit Layanan melihat status permintaan miliknya
        [Authorize(Roles = RoleType.StafUnit)]
        public async Task<IActionResult> Index()
        {
            var data = await _context.Permintaans
                .Include(p => p.AlatKesehatan)
                .Where(p => p.IdUser == CurrentUserId)
                .OrderByDescending(p => p.TanggalMinta)
                .ToListAsync();

            // UC-02 Skenario Alternative - Belum Ada Permintaan ditangani di View (cek Model.Any())
            return View(data);
        }

        // UC-01: Staf Unit Layanan membuat permintaan baru
        [Authorize(Roles = RoleType.StafUnit)]
        public async Task<IActionResult> Create()
        {
            ViewBag.AlatList = await _context.AlatKesehatans.OrderBy(a => a.NamaAlat).ToListAsync();
            return View(new Permintaan { TanggalMinta = DateTime.Now });
        }

        [HttpPost]
        [Authorize(Roles = RoleType.StafUnit)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Permintaan model)
        {
            var alat = await _context.AlatKesehatans.FindAsync(model.IdAlat);

            if (alat == null)
            {
                ModelState.AddModelError(nameof(model.IdAlat), "Alat kesehatan tidak ditemukan.");
            }
            // UC-01 Skenario Alternative - Jumlah Melebihi Stok
            else if (model.JumlahMinta > alat.JumlahStok)
            {
                ModelState.AddModelError(nameof(model.JumlahMinta), "Stok tidak mencukupi untuk jumlah yang diminta.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.AlatList = await _context.AlatKesehatans.OrderBy(a => a.NamaAlat).ToListAsync();
                return View(model);
            }

            model.IdPermintaan = Guid.NewGuid();
            model.IdUser = CurrentUserId;
            model.StatusPermintaan = StatusPermintaanType.Pending;
            model.AlasanTolak = null;

            _context.Permintaans.Add(model);
            _auditLog.Record("Request.Created", nameof(Permintaan), model.IdPermintaan, $"Quantity: {model.JumlahMinta}");
            await _context.SaveChangesAsync();

            TempData["Success"] = "Permintaan Berhasil Dikirim";
            return RedirectToAction(nameof(Index));
        }

        // UC-03: Admin Gudang melihat & memvalidasi daftar permintaan
        [Authorize(Roles = RoleType.AdminGudang)]
        public async Task<IActionResult> DaftarPermintaan(string? status)
        {
            if (!string.IsNullOrWhiteSpace(status) && !StatusPermintaanType.IsValid(status))
                return BadRequest();

            var query = _context.Permintaans
                .Include(p => p.AlatKesehatan)
                .Include(p => p.User)
                .AsQueryable();

            query = string.IsNullOrWhiteSpace(status)
                ? query.Where(p => p.StatusPermintaan == StatusPermintaanType.Pending)
                : query.Where(p => p.StatusPermintaan == status);

            return View(await query.OrderByDescending(p => p.TanggalMinta).ToListAsync());
        }

        // UC-03 Skenario Normal - menyetujui permintaan
        [HttpPost]
        [Authorize(Roles = RoleType.AdminGudang)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Setujui(Guid id)
        {
            var permintaan = await _context.Permintaans
                .Include(p => p.AlatKesehatan)
                .FirstOrDefaultAsync(p => p.IdPermintaan == id);

            if (permintaan == null) return NotFound();

            if (permintaan.AlatKesehatan!.JumlahStok < permintaan.JumlahMinta)
            {
                TempData["Error"] = "Stok tidak lagi mencukupi untuk menyetujui permintaan ini.";
                return RedirectToAction(nameof(DaftarPermintaan));
            }

            permintaan.StatusPermintaan = StatusPermintaanType.Disetujui;
            _auditLog.Record("Request.Approved", nameof(Permintaan), permintaan.IdPermintaan);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Permintaan telah disetujui dan siap didistribusikan.";
            return RedirectToAction(nameof(DaftarPermintaan));
        }

        // UC-03 Skenario Alternative - menolak permintaan
        [HttpPost]
        [Authorize(Roles = RoleType.AdminGudang)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tolak(Guid id, [FromForm, Required, StringLength(1000)] string alasanTolak)
        {
            if (!ModelState.IsValid) return BadRequest();

            var permintaan = await _context.Permintaans.FindAsync(id);
            if (permintaan == null) return NotFound();

            permintaan.StatusPermintaan = StatusPermintaanType.Ditolak;
            permintaan.AlasanTolak = alasanTolak;
            _auditLog.Record("Request.Rejected", nameof(Permintaan), permintaan.IdPermintaan);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Permintaan telah ditolak.";
            return RedirectToAction(nameof(DaftarPermintaan));
        }
    }
}
