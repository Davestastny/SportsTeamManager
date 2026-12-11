using System.ComponentModel.DataAnnotations;

namespace UTB.SportTeam.Application.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Zadejte uživatelské jméno.")]
        [Display(Name = "Uživatelské jméno")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zadejte heslo.")]
        [DataType(DataType.Password)]
        [Display(Name = "Heslo")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Zapamatovat si mě")]
        public bool RememberMe { get; set; }

        // kam se ma uzivatel vratit po prihlaseni
        public string? ReturnUrl { get; set; }
    }
}
