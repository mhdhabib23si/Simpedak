using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIMPEDAK.Data;
using SIMPEDAK.Models;
using SIMPEDAK.Models.ViewModels;
using SIMPEDAK.Services;

namespace SIMPEDAK.Controllers
{
    [Authorize(Roles = RoleType.AdminSistem)]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditLogService _auditLog;
        public UserController(ApplicationDbContext context, AuditLogService auditLog)
        {
            _context = context;
            _auditLog = auditLog;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.OrderBy(u => u.Nama).ToListAsync());
        }

        public IActionResult Create() => View(new UserCreateViewModel());

        // UC-08 Skenario Normal & Alternative (Username Duplikat)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            if (!RoleType.IsValid(model.Role))
                ModelState.AddModelError(nameof(model.Role), "Role tidak valid.");

            if (!ModelState.IsValid) return View(model);

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Username sudah digunakan, silahkan pilih yang lain.");
                return View(model);
            }

            var user = new User
            {
                IdUser = Guid.NewGuid(),
                Nama = model.Nama,
                Email = model.Email,
                Role = model.Role,
                PasswordHash = PasswordHasher.Hash(model.Password), // password disimpan dalam bentuk Hashed
                IsActive = true
            };

            _context.Users.Add(user);
            _auditLog.Record("Account.Created", nameof(User), user.IdUser, $"Role: {user.Role}");
            await _context.SaveChangesAsync();

            TempData["Success"] = "User Berhasil Ditambahkan";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            return View(new UserEditViewModel
            {
                IdUser = user.IdUser,
                Nama = user.Nama,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UserEditViewModel model)
        {
            if (!RoleType.IsValid(model.Role))
                ModelState.AddModelError(nameof(model.Role), "Role tidak valid.");

            if (!ModelState.IsValid) return View(model);

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.Nama = model.Nama;
            user.Email = model.Email;
            user.Role = model.Role;
            user.IsActive = model.IsActive;

            if (!string.IsNullOrWhiteSpace(model.NewPassword))
                user.PasswordHash = PasswordHasher.Hash(model.NewPassword);

            _auditLog.Record("Account.Updated", nameof(User), user.IdUser, $"Role: {user.Role}; Active: {user.IsActive}");
            await _context.SaveChangesAsync();
            TempData["Success"] = "Data pengguna berhasil diperbarui";
            return RedirectToAction(nameof(Index));
        }

        // Menonaktifkan/mengaktifkan akun (dipakai alih-alih hard delete agar riwayat
        // transaksi -permintaan & distribusi- milik user tersebut tetap utuh untuk audit)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            _auditLog.Record("Account.StatusChanged", nameof(User), user.IdUser, $"Active: {user.IsActive}");
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
