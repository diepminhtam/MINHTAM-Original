using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Brand Service - Quản lý thương hiệu
    /// </summary>
    public interface IBrandService
    {
        /// <summary>
        /// Lấy tất cả thương hiệu
        /// </summary>
        Task<List<BrandDTO>> GetAllBrandsAsync();

        /// <summary>
        /// Lấy thương hiệu active
        /// </summary>
        Task<List<BrandDTO>> GetActiveBrandsAsync();

        /// <summary>
        /// Lấy thương hiệu theo ID
        /// </summary>
        Task<BrandDTO?> GetBrandByIdAsync(int brandId);

        /// <summary>
        /// Lấy thương hiệu theo Slug
        /// </summary>
        Task<BrandDTO?> GetBrandBySlugAsync(string slug);

        /// <summary>
        /// Tạo thương hiệu mới
        /// </summary>
        Task<int> CreateBrandAsync(BrandRequestDTO request);

        /// <summary>
        /// Cập nhật thương hiệu
        /// </summary>
        Task<bool> UpdateBrandAsync(BrandRequestDTO request);

        /// <summary>
        /// Xóa thương hiệu
        /// </summary>
        Task<bool> DeleteBrandAsync(int brandId);

        /// <summary>
        /// Lấy số lượng sản phẩm theo thương hiệu
        /// </summary>
        Task<Dictionary<int, int>> GetProductCountByBrandAsync();
    }
}
