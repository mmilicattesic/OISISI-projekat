using System.Linq;

namespace WpfClient.Utils
{
    // Provjere unosa koje koriste dijalozi. Dugme "Potvrdi" se omogući tek kad sve prođe.
    public static class InputValidator
    {
        public static bool IsEmail(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            int at = value.IndexOf('@');
            return at > 0
                && value.IndexOf('.', at) > at + 1
                && !value.Contains(' ')
                && !value.EndsWith('.');
        }

        public static bool IsPhone(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            int digits = value.Count(char.IsDigit);
            bool onlyAllowed = value.All(c => char.IsDigit(c) || c == '+' || c == ' ' || c == '-' || c == '/');
            return onlyAllowed && digits >= 6 && digits <= 15;
        }

        public static bool IsInt(string? value, int min, int max, out int result)
        {
            result = 0;
            return int.TryParse(value?.Trim(), out result) && result >= min && result <= max;
        }
    }
}