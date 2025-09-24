using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace CorePracticeMiddleware.Utils
{
    public static class ValidationHelpers
    {
        private static Regex emailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static Regex phoneDigits = new(@"\d{7,}", RegexOptions.Compiled);

        public static bool IsValidEmail(string email) => !string.IsNullOrWhiteSpace(email) && emailRegex.IsMatch(email.Trim());

        public static bool IsPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Remove spaces, dashes, parentheses
            string cleaned = Regex.Replace(phone, @"[\s\-\(\)]", "");

            // Must be all digits
            if (!Regex.IsMatch(cleaned, @"^\d+$"))
                return false;

            // Optional: reasonable length check
            if (cleaned.Length < 6 || cleaned.Length > 15)
                return false;

            return true;
        }

        public static bool TryParseDate(string s, out DateTime dt)
        {
            dt = default;
            if (string.IsNullOrWhiteSpace(s)) return false;
            s = s.Trim();
            string[] formats = new[] { "yyyy-MM-dd", "yyyy/MM/dd", "MM/dd/yyyy", "dd/MM/yyyy", "M/d/yyyy", "d/M/yyyy", "yyyyMMdd" };
            if (DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)) return true;
            if (DateTime.TryParse(s, out dt)) return true;
            return false;
        }

        public static bool TryParseDecimal(string s, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(s)) return false;
            var cleaned = s.Trim().Replace("$", "").Replace(",", "");
            return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        public static bool ParseBool(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            var v = s.Trim().ToLowerInvariant();
            return v == "1" || v == "true" || v == "yes" || v == "y";
        }

        public static bool ParseBoolOrNumericPaidIndicator(string s, out decimal numeric)
        {
            numeric = 0m;
            if (string.IsNullOrWhiteSpace(s)) return false;
            if (TryParseDecimal(s, out var d)) { numeric = d; return d > 0m; }
            if (ParseBool(s)) { numeric = 1m; return true; }
            return false;
        }
    }
}
