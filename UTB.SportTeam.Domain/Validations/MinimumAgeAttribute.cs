using System.ComponentModel.DataAnnotations;

namespace UTB.SportTeam.Domain.Validations
{
    /// <summary>
    /// Vlastni validacni atribut - datum narozeni nesmi byt v budoucnosti
    /// a osoba musi mit alespon zadany pocet let.
    /// </summary>
    public class MinimumAgeAttribute : ValidationAttribute
    {
        private readonly int minimumAge;

        public MinimumAgeAttribute(int minimumAge)
        {
            this.minimumAge = minimumAge;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // prazdnou hodnotu resi [Required], tady ji nechame projit
            if (value == null)
            {
                return ValidationResult.Success;
            }

            if (value is not DateTime dateOfBirth)
            {
                return new ValidationResult("Hodnota musí být datum.");
            }

            DateTime today = DateTime.Today;
            if (dateOfBirth.Date > today)
            {
                return new ValidationResult("Datum narození nesmí být v budoucnosti.");
            }

            // vypocet veku - pokud letos jeste nemel narozeniny, odecteme rok
            int age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }

            if (age < minimumAge)
            {
                return new ValidationResult(ErrorMessage ?? $"Hráč musí mít alespoň {minimumAge} let.");
            }

            return ValidationResult.Success;
        }
    }
}
