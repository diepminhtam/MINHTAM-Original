using Microsoft.AspNetCore.Authorization;

namespace MINHTAM_Original.Utilities.Authorization
{
    /// <summary>
    /// Attribute để giới hạn truy cập chỉ cho Admin
    /// </summary>
    public class AdminOnlyAttribute : AuthorizeAttribute
    {
        public AdminOnlyAttribute()
        {
            Roles = "Admin";
        }
    }
}
