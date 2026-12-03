using System.ComponentModel.DataAnnotations;

namespace SIMPEDAK.Models.ViewModels
{
    public class UserCreateViewModel
    {
        [Required(ErrorMessage = "Nama wajib diisi")]
        [StringLength(100)]
        public string Nama { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username/Email wajib diisi")]
        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password wajib diisi")]
        [StringLength(256, MinimumLength = 12, ErrorMessage = "Password harus 12-256 karakter")]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = RoleType.StafUnit;
    }

    public class UserEditViewModel
    {
        public Guid IdUser { get; set; }

        [Required, StringLength(100)]
        public string Nama { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(50)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = RoleType.StafUnit;

        public bool IsActive { get; set; }

        // Kosongkan jika tidak ingin mengubah password
        [StringLength(256, MinimumLength = 12, ErrorMessage = "Password baru harus 12-256 karakter")]
        public string? NewPassword { get; set; }
    }
}
