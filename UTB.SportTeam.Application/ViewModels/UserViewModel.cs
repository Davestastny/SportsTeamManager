using System.ComponentModel.DataAnnotations;

namespace UTB.SportTeam.Application.ViewModels
{
    /// <summary>
    /// Data uzivatele pro spravu v administraci. Zamerne neobsahuje heslo ani jeho hash -
    /// admin ho nesmi menit.
    /// </summary>
    public class UserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Zadejte uživatelské jméno.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Jméno musí mít 3 až 50 znaků.")]
        [Display(Name = "Uživatelské jméno")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zadejte e-mail.")]
        [EmailAddress(ErrorMessage = "Neplatný e-mail.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Neplatné telefonní číslo.")]
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Vyberte roli.")]
        [Display(Name = "Role")]
        public string Role { get; set; } = string.Empty;

        [Display(Name = "Propojený hráč")]
        public int? PlayerId { get; set; }

        // jen pro zobrazeni v seznamu
        public string? PlayerName { get; set; }
    }
}
