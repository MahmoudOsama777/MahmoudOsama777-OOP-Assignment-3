namespace Collections;

using System.Text.RegularExpressions;

public static class StringValidationExtensions
{
    extension(string value)
    {
        public bool IsValidEgyptianPhone()
        {
            return !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^(\+2)?01[0125]\d{8}$");
        }

        public bool IsValidEgyptianNationalId()
        {
            return !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[23]\d{13}$");
        }
    }
}
