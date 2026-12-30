using System.ComponentModel.DataAnnotations;
using IkeaWeb.Validation;

namespace IkeaWeb.ViewModels.Account
{
    public class PersonalDataViewModel
    {
        [Display(Name = "Ім'я")]
        [Required(ErrorMessage = "Введіть ім'я.")]
        [StringLength(100, ErrorMessage = "Не більше {1} символів.")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Прізвище")]
        [Required(ErrorMessage = "Введіть прізвище.")]
        [StringLength(100, ErrorMessage = "Не більше {1} символів.")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Дата народження")]
        [DataType(DataType.Date)]
        [BirthDate]
        public DateOnly? DateOfBirth { get; set; }

        [Display(Name = "Країна")]
        [StringLength(100, ErrorMessage = "Не більше {1} символів.")]
        public string? Country { get; set; }

        [Display(Name = "Адреса")]
        [StringLength(300, ErrorMessage = "Не більше {1} символів.")]
        public string? Address { get; set; }

        [Display(Name = "Мобільний номер")]
        [Required(ErrorMessage = "Введіть мобільний номер.")]
        [RegularExpression(
            ValidationRules.PhonePattern,
            ErrorMessage = ValidationRules.PhoneMessage)]
        public string PhoneNumber { get; set; } = string.Empty;
    }

}
