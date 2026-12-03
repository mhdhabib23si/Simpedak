using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using SIMPEDAK.Data;
using SIMPEDAK.Models;
using SIMPEDAK.Services;

namespace SIMPEDAK.Controllers
{
    [Authorize(Roles = RoleType.AdminGudang)]
    public class DistribusiController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditLogService _auditLog;
        public DistribusiController(ApplicationDbContext context, AuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index()
        {
            var data = await _context.Permintaans
                .Include(p => p.AlatKesehatan)
                .Include(p => p.User)
                .Where(p => p.StatusPermintaan == StatusPermintaanType.Disetujui)
                .OrderBy(p => p.TanggalMinta)
                .ToListAsync();
            return View(data);
        }

        // UC-05 Skenario Normal: proses distribusi + pemotongan stok otomatis (KF-06)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Proses(Guid idPermintaan)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var permintaan = await _context.Permintaans
                    .Include(p => p.AlatKesehatan)
                    .FirstOrDefaultAsync(p => p.IdPermintaan == idPermintaan);

                if (permintaan == null || permintaan.StatusPermintaan != StatusPermintaanType.Disetujui)
                {
                    TempData["Error"] = "Permintaan tidak valid atau belum disetujui.";
                    return RedirectToAction(nameof(Index));
                }

                if (permintaan.AlatKesehatan!.JumlahStok < permintaan.JumlahMinta)
                {
                    TempData["Error"] = "Stok tidak mencukupi untuk memproses distribusi ini.";
                    return RedirectToAction(nameof(Index));
                }

                // Auto-deduct stok (KF-06)
                permintaan.AlatKesehatan.JumlahStok -= permintaan.JumlahMinta;
                permintaan.StatusPermintaan = StatusPermintaanType.Selesai;

                var distribusi = new Distribusi
                {
                    IdDistribusi = Guid.NewGuid(),
                    IdPermintaan = permintaan.IdPermintaan,
                    IdUser = CurrentUserId,
                    TanggalDistribusi = DateTime.Now,
                    JumlahKeluar = permintaan.JumlahMinta
                };

                _context.Distribusis.Add(distribusi);
                _auditLog.Record("Distribution.Processed", nameof(Distribusi), distribusi.IdDistribusi,
                    $"Request: {permintaan.IdPermintaan}; Quantity: {distribusi.JumlahKeluar}");
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();
                TempData["Error"] = "Stok berubah karena transaksi lain. Periksa stok dan coba lagi.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            TempData["Success"] = "Distribusi Berhasil Diproses";
            return RedirectToAction(nameof(Index));
        }

        // UC-05 Skenario Alternative - Distribusi Dibatalkan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Batalkan(
            Guid idPermintaan,
            [FromForm, Required, StringLength(1000)] string alasanTolak)
        {
            if (!ModelState.IsValid) return BadRequest();

            var permintaan = await _context.Permintaans.FindAsync(idPermintaan);
            if (permintaan == null) return NotFound();

            permintaan.StatusPermintaan = StatusPermintaanType.Ditolak;
            permintaan.AlasanTolak = alasanTolak;
            _auditLog.Record("Distribution.Cancelled", nameof(Permintaan), permintaan.IdPermintaan);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Distribusi dibatalkan.";
            return RedirectToAction(nameof(Index));
        }
    }
}
