using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MINHTAM_Original.Utilities
{
    public static class EnumMapper
    {
        /// <summary>
        /// Lấy Display Name của enum value
        /// </summary>
        public static string GetDisplayName(this Enum enumValue)
        {
            var displayAttribute = enumValue.GetType()
                .GetMember(enumValue.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<DisplayAttribute>();

            return displayAttribute?.Name ?? enumValue.ToString();
        }

        /// <summary>
        /// Lấy tất cả giá trị của enum dưới dạng dictionary
        /// </summary>
        public static Dictionary<string, string> GetAllValues<TEnum>() where TEnum : Enum
        {
            return Enum.GetValues(typeof(TEnum))
                .Cast<TEnum>()
                .ToDictionary(
                    e => e.ToString(),
                    e => e.GetDisplayName()
                );
        }

        /// <summary>
        /// Lấy tất cả giá trị enum với key là int value
        /// </summary>
        public static Dictionary<int, string> GetAllValuesWithIntKey<TEnum>() where TEnum : Enum
        {
            return Enum.GetValues(typeof(TEnum))
                .Cast<TEnum>()
                .ToDictionary(
                    e => Convert.ToInt32(e),
                    e => e.GetDisplayName()
                );
        }

        /// <summary>
        /// Parse string sang enum value
        /// </summary>
        public static TEnum? ParseEnum<TEnum>(string value) where TEnum : struct, Enum
        {
            if (Enum.TryParse<TEnum>(value, true, out var result))
            {
                return result;
            }
            return null;
        }

        /// <summary>
        /// Parse int sang enum value
        /// </summary>
        public static TEnum? ParseEnum<TEnum>(int value) where TEnum : struct, Enum
        {
            if (Enum.IsDefined(typeof(TEnum), value))
            {
                return (TEnum)(object)value;
            }
            return null;
        }

        /// <summary>
        /// Kiểm tra enum value có hợp lệ không
        /// </summary>
        public static bool IsValid<TEnum>(string value) where TEnum : struct, Enum
        {
            return Enum.TryParse<TEnum>(value, true, out _);
        }
    }
}
