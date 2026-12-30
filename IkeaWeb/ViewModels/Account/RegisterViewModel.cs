using IkeaWeb.Validation;
using System.ComponentModel.DataAnnotations;

namespace IkeaWeb.ViewModels.Account
{
    public class RegisterViewModel : PersonalDataViewModel
    {
        [Display(Name = "Електронна пошта")]
        [Required(ErrorMessage = "Введіть електронну пошту.")]
        [EmailAddress(ErrorMessage = "Введіть коректну електронну пошту.")]
        [StringLength(256, ErrorMessage = "Не більше {1} символів.")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Пароль")]
        [Required(ErrorMessage = "Введіть пароль.")]
        [DataType(DataType.Password)]
        [StringLength(
            ValidationRules.PasswordMaxLength,
            MinimumLength = ValidationRules.PasswordMinLength,
            ErrorMessage = ValidationRules.PasswordLengthMessage)]
        [RegularExpression(
            ValidationRules.PasswordPattern,
            ErrorMessage = ValidationRules.PasswordPatternMessage)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Підтвердження пароля")]
        [Required(ErrorMessage = "Повторіть пароль.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Паролі не збігаються.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

}
