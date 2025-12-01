using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Coupon Service - Quản lý mã giảm giá
    /// </summary>
    public interface ICouponService
    {
        /// <summary>
        /// Lấy danh sách coupons
        /// </summary>
        Task<PagedResultDTO<CouponManagementDTO>> GetCouponsAsync(int pageNumber = 1, int pageSize = 20, bool? isActive = null);

        /// <summary>
        /// Lấy coupon theo ID
        /// </summary>
        Task<CouponManagementDTO?> GetCouponByIdAsync(int couponId);

        /// <summary>
        /// Lấy coupon theo code
        /// </summary>
        Task<CouponManagementDTO?> GetCouponByCodeAsync(string couponCode);

        /// <summary>
        /// Tạo coupon mới
        /// </summary>
        Task<AdminOperationResultDTO> CreateCouponAsync(CouponRequestDTO request);

        /// <summary>
        /// Cập nhật coupon
        /// </summary>
        Task<AdminOperationResultDTO> UpdateCouponAsync(CouponRequestDTO request);

        /// <summary>
        /// Xóa coupon
        /// </summary>
        Task<bool> DeleteCouponAsync(int couponId);

        /// <summary>
        /// Validate coupon (cho checkout)
        /// </summary>
        Task<CouponManagementDTO> ValidateCouponAsync(string couponCode, decimal orderAmount);

        /// <summary>
        /// Sử dụng coupon (tăng UsedCount)
        /// </summary>
        Task<bool> UseCouponAsync(int couponId);

        /// <summary>
        /// Lấy coupons đang active cho customer
        /// </summary>
        Task<List<CouponManagementDTO>> GetActiveCouponsAsync();

        /// <summary>
        /// Bật/tắt trạng thái coupon
        /// </summary>
        Task<bool> ToggleCouponActiveAsync(int couponId);

        /// <summary>
        /// Lấy lịch sử sử dụng coupon
        /// </summary>
        Task<List<CouponUsageDTO>> GetCouponUsageHistoryAsync(int couponId);

        /// <summary>
        /// Lấy thống kê coupon
        /// </summary>
        Task<CouponStatisticsDTO> GetCouponStatisticsAsync(int couponId);
    }
}
