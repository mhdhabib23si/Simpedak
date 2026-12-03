using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using SIMPEDAK.Data;
using SIMPEDAK.Services;

namespace SIMPEDAK.Controllers
{
    public class AccountController : Controller
    {
        private const int MaxFailedLoginAttempts = 5;
        private static readonly TimeSpan LoginLockoutDuration = TimeSpan.FromMinutes(5);
        private const string GenericLoginError = "Login gagal. Periksa data dan coba lagi nanti.";

        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly AuditLogService _auditLog;

        public AccountController(
            ApplicationDbContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            AuditLogService auditLog)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _auditLog = auditLog;
        }

        // UC-00: Skenario Normal - tampilkan form login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Dashboard");

            ViewBag.RecaptchaSiteKey = _configuration["Recaptcha:SiteKey"];
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            ViewBag.RecaptchaSiteKey = _configuration["Recaptcha:SiteKey"];

            // UC-00 Skenario Alternatif 2 - Field Kosong
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) ||
                email.Length > 50 || password.Length > 256)
            {
                _auditLog.Record("Authentication.LoginFailed", "Authentication", details: "Invalid input");
                await _context.SaveChangesAsync();
                ModelState.AddModelError(string.Empty, GenericLoginError);
                return View();
            }

            var normalizedEmail = email.Trim();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);

            if (user?.LockoutEndUtc is DateTime lockoutEndUtc && lockoutEndUtc > DateTime.UtcNow)
            {
                _auditLog.Record("Authentication.LoginFailed", "Authentication", details: "Account temporarily locked");
                await _context.SaveChangesAsync();
                ModelState.AddModelError(string.Empty, GenericLoginError);
                return View();
            }

            var captchaToken = Request.Form["g-recaptcha-response"].ToString();
            if (!await VerifyRecaptchaAsync(captchaToken))
            {
                _auditLog.Record("Authentication.LoginFailed", "Authentication", details: "CAPTCHA verification failed");
                await _context.SaveChangesAsync();
                ModelState.AddModelError(string.Empty, GenericLoginError);
                return View();
            }

            // UC-00 Skenario Alternatif - Kredensial Salah
            if (user == null || !user.IsActive || !PasswordHasher.Verify(password, user.PasswordHash))
            {
                if (user is { IsActive: true })
                {
                    var now = DateTime.UtcNow;
                    var lockoutEnd = now.Add(LoginLockoutDuration);
                    await _context.Users
                        .Where(u => u.IdUser == user.IdUser && u.IsActive)
                        .ExecuteUpdateAsync(updates => updates
                            .SetProperty(
                                u => u.FailedLoginAttempts,
                                u => u.LockoutEndUtc != null && u.LockoutEndUtc <= now
                                    ? 1
                                    : u.FailedLoginAttempts + 1)
                            .SetProperty(
                                u => u.LockoutEndUtc,
                                u => u.LockoutEndUtc != null && u.LockoutEndUtc <= now
                                    ? (DateTime?)null
                                    : u.FailedLoginAttempts + 1 >= MaxFailedLoginAttempts
                                        ? lockoutEnd
                                        : u.LockoutEndUtc));
                }

                _auditLog.Record("Authentication.LoginFailed", "Authentication", details: "Invalid credentials");
                await _context.SaveChangesAsync();
                ModelState.AddModelError(string.Empty, GenericLoginError);
                return View();
            }

            var successfulLoginAt = DateTime.UtcNow;
            var resetCount = await _context.Users
                .Where(u => u.IdUser == user.IdUser && u.IsActive &&
                            (u.LockoutEndUtc == null || u.LockoutEndUtc <= successfulLoginAt))
                .ExecuteUpdateAsync(updates => updates
                    .SetProperty(u => u.FailedLoginAttempts, 0)
                    .SetProperty(u => u.LockoutEndUtc, (DateTime?)null));

            if (resetCount == 0)
            {
                _auditLog.Record("Authentication.LoginFailed", "Authentication", details: "Account temporarily locked");
                await _context.SaveChangesAsync();
                ModelState.AddModelError(string.Empty, GenericLoginError);
                return View();
            }

            _auditLog.Record("Authentication.LoginSucceeded", "User", user.IdUser, actorUserId: user.IdUser);
            await _context.SaveChangesAsync();

            // Sistem mengidentifikasi hak akses pengguna (Role-Based Access Control)
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.IdUser.ToString()),
                new(ClaimTypes.Name, user.Nama),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            // Sistem mengarahkan pengguna ke halaman Dashboard sesuai perannya
            return RedirectToAction("Index", "Dashboard");
        }

        private async Task<bool> VerifyRecaptchaAsync(string? token)
        {
            var secretKey = _configuration["Recaptcha:SecretKey"];
            if (string.IsNullOrWhiteSpace(secretKey) || string.IsNullOrWhiteSpace(token))
                return false;

            try
            {
                using var response = await _httpClientFactory.CreateClient("Recaptcha").PostAsync(
                    "https://www.google.com/recaptcha/api/siteverify",
                    new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        ["secret"] = secretKey,
                        ["response"] = token
                    }));

                if (!response.IsSuccessStatusCode)
                    return false;

                var result = await response.Content.ReadFromJsonAsync<RecaptchaVerificationResponse>();
                return result?.Success == true;
            }
            catch (HttpRequestException)
            {
                return false;
            }
            catch (TaskCanceledException)
            {
                return false;
            }
        }

        private sealed class RecaptchaVerificationResponse
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }
        }

        // UC-11: Logout
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied() => View();
    }
}
