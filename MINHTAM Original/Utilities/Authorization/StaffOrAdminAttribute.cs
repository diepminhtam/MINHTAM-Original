using Microsoft.AspNetCore.Authorization;

namespace MINHTAM_Original.Utilities.Authorization
{
    /// <summary>
    /// Attribute để giới hạn truy cập cho Admin hoặc Staff
    /// </summary>
    public class StaffOrAdminAttribute : AuthorizeAttribute
    {
        public StaffOrAdminAttribute()
        {
            Roles = "Admin,Staff";
        }
    }
}
