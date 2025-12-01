using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Enums;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Banner Service - Quản lý banners
    /// </summary>
    public interface IBannerService
    {
        /// <summary>
        /// Lấy tất cả banners
        /// </summary>
        Task<List<BannerDTO>> GetAllBannersAsync();

        /// <summary>
        /// Lấy banners active theo vị trí
        /// </summary>
        Task<List<BannerDTO>> GetBannersByPositionAsync(BannerPosition position);

        /// <summary>
        /// Lấy banner theo ID
        /// </summary>
        Task<BannerDTO?> GetBannerByIdAsync(int bannerId);

        /// <summary>
        /// Tạo banner mới
        /// </summary>
        Task<AdminOperationResultDTO> CreateBannerAsync(BannerRequestDTO request);

        /// <summary>
        /// Cập nhật banner
        /// </summary>
        Task<AdminOperationResultDTO> UpdateBannerAsync(BannerRequestDTO request);

        /// <summary>
        /// Xóa banner
        /// </summary>
        Task<bool> DeleteBannerAsync(int bannerId);

        /// <summary>
        /// Kích hoạt/Vô hiệu hóa banner
        /// </summary>
        Task<bool> ToggleBannerStatusAsync(int bannerId);
    }
}
