using System;

namespace MINHTAM_Original.Models.DTOs
{
    /// <summary>
    /// DTO cho mã giảm giá
    /// </summary>
    public class CouponDTO
    {
        public int CouponId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DiscountType { get; set; } = "Percent"; // "Percent" hoặc "Amount"
        public decimal DiscountValue { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? UsageLimit { get; set; }
        public int? UsedCount { get; set; }
        public bool IsActive { get; set; }
    }
}
