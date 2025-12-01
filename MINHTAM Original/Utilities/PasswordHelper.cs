using BCrypt.Net;

namespace MINHTAM_Original.Utilities
{
    public static class PasswordHelper
    {
        /// <summary>
        /// Hash password sử dụng BCrypt
        /// </summary>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt(12));
        }

        /// <summary>
        /// Verify password với hash
        /// </summary>
        public static bool VerifyPassword(string password, string hash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hash);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Validate password requirements
        /// </summary>
        public static bool IsPasswordValid(string password, out List<string> errors)
        {
            errors = new List<string>();

            if (string.IsNullOrWhiteSpace(password))
            {
                errors.Add("Mật khẩu không được để trống");
                return false;
            }

            if (password.Length < 8)
            {
                errors.Add("Mật khẩu phải có ít nhất 8 ký tự");
            }

            if (!password.Any(char.IsUpper))
            {
                errors.Add("Mật khẩu phải chứa ít nhất 1 chữ viết hoa (A-Z)");
            }

            if (!password.Any(char.IsLower))
            {
                errors.Add("Mật khẩu phải chứa ít nhất 1 chữ viết thường (a-z)");
            }

            if (!password.Any(char.IsDigit))
            {
                errors.Add("Mật khẩu phải chứa ít nhất 1 chữ số (0-9)");
            }

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
            {
                errors.Add("Mật khẩu phải chứa ít nhất 1 ký tự đặc biệt (!@#$%^&*...)");
            }

            return errors.Count == 0;
        }

        /// <summary>
        /// Generate random password
        /// </summary>
        public static string GenerateRandomPassword(int length = 8)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%";
            var random = new Random();
            var password = new char[length];

            for (int i = 0; i < length; i++)
            {
                password[i] = validChars[random.Next(validChars.Length)];
            }

            return new string(password);
        }
    }
}
