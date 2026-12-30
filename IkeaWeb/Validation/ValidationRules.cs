namespace IkeaWeb.Validation
{
    public static class ValidationRules
    {
        public const int PasswordMinLength = 8;

        public const int PasswordMaxLength = 100;

        public const string PasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9]).+$";

        public const string PasswordPatternMessage = "Пароль має містити велику й малу латинські літери та цифру.";

        public const string PasswordLengthMessage = "Пароль має містити від {2} до {1} символів.";

        public const string PhonePattern = @"^\+380[0-9]{9}$";

        public const string PhoneMessage = "Введіть номер у форматі +380XXXXXXXXX.";

        public const int MinimumAge = 14;

        public const int MaximumAge = 120;
    }
}
