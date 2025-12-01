using System.Text;
using System.Text.RegularExpressions;

namespace MINHTAM_Original.Utilities.Extensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// Chuyển string thành slug (URL-friendly)
        /// </summary>
        public static string ToSlug(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Chuyển về lowercase
            text = text.ToLowerInvariant();

            // Bỏ dấu tiếng Việt
            text = RemoveVietnameseTones(text);

            // Thay thế ký tự đặc biệt bằng dấu gạch ngang
            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");

            // Thay thế khoảng trắng bằng dấu gạch ngang
            text = Regex.Replace(text, @"\s+", "-").Trim();

            // Loại bỏ các dấu gạch ngang liên tiếp
            text = Regex.Replace(text, @"-+", "-");

            return text;
        }

        /// <summary>
        /// Bỏ dấu tiếng Việt
        /// </summary>
        private static string RemoveVietnameseTones(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>
        /// Truncate string với suffix
        /// </summary>
        public static string Truncate(this string text, int maxLength, string suffix = "...")
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
                return text;

            return text.Substring(0, maxLength - suffix.Length) + suffix;
        }

        /// <summary>
        /// Kiểm tra có phải email hợp lệ
        /// </summary>
        public static bool IsValidEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var emailRegex = new Regex(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$");
                return emailRegex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Kiểm tra có phải số điện thoại Việt Nam hợp lệ
        /// </summary>
        public static bool IsValidPhoneNumber(this string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Remove spaces, dashes, etc.
            phone = Regex.Replace(phone, @"[\s\-\(\)]", "");

            // Check Vietnamese phone format (10 digits, start with 0)
            var phoneRegex = new Regex(@"^0\d{9}$");
            return phoneRegex.IsMatch(phone);
        }

        /// <summary>
        /// Format số tiền VND
        /// </summary>
        public static string ToVND(this decimal amount)
        {
            return amount.ToString("#,##0") + "₫";
        }

        /// <summary>
        /// Format số tiền VND từ int
        /// </summary>
        public static string ToVND(this int amount)
        {
            return amount.ToString("#,##0") + "₫";
        }
    }
}
