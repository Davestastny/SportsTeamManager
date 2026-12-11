using System.ComponentModel.DataAnnotations;

namespace UTB.SportTeam.Application.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Zadejte uživatelské jméno.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Jméno musí mít 3 až 50 znaků.")]
        [Display(Name = "Uživatelské jméno")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zadejte e-mail.")]
        [EmailAddress(ErrorMessage = "Neplatný e-mail.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zadejte heslo.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Heslo musí mít alespoň 6 znaků.")]
        [DataType(DataType.Password)]
        [Display(Name = "Heslo")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zopakujte heslo.")]
        [Compare(nameof(Password), ErrorMessage = "Hesla se neshodují.")]
        [DataType(DataType.Password)]
        [Display(Name = "Heslo znovu")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
