using System.ComponentModel.DataAnnotations;

namespace IkeaWeb.Validation
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class BirthDateAttribute : ValidationAttribute
    {
        public static DateOnly Latest => DateOnly.FromDateTime(DateTime.Today).AddYears(-ValidationRules.MinimumAge);

        public static DateOnly Earliest =>
            DateOnly.FromDateTime(DateTime.Today).AddYears(-ValidationRules.MaximumAge);

        public static string TooYoungMessage => $"Вам має бути не менше {ValidationRules.MinimumAge} років.";

        public static string TooOldMessage => "Перевірте рік народження.";

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateOnly date)
            {
                return ValidationResult.Success;
            }

            string[] members = [validationContext.MemberName!];

            if (date > Latest)
            {
                return new ValidationResult(TooYoungMessage, members);
            }

            if (date < Earliest)
            {
                return new ValidationResult(TooOldMessage, members);
            }

            return ValidationResult.Success;
        }

    }
}
