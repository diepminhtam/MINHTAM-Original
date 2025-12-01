using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Category Service - Quản lý danh mục
    /// </summary>
    public interface ICategoryService
    {
        /// <summary>
        /// Lấy tất cả danh mục
        /// </summary>
        Task<List<CategoryDTO>> GetAllCategoriesAsync();

        /// <summary>
        /// Lấy danh mục cha (không có parent)
        /// </summary>
        Task<List<CategoryDTO>> GetParentCategoriesAsync();

        /// <summary>
        /// Lấy danh mục con theo parent ID
        /// </summary>
        Task<List<CategoryDTO>> GetSubCategoriesAsync(int parentId);

        /// <summary>
        /// Lấy danh mục theo ID
        /// </summary>
        Task<CategoryDTO?> GetCategoryByIdAsync(int categoryId);

        /// <summary>
        /// Lấy danh mục theo Slug
        /// </summary>
        Task<CategoryDTO?> GetCategoryBySlugAsync(string slug);

        /// <summary>
        /// Tạo danh mục mới
        /// </summary>
        Task<int> CreateCategoryAsync(CategoryRequestDTO request);

        /// <summary>
        /// Cập nhật danh mục
        /// </summary>
        Task<bool> UpdateCategoryAsync(CategoryRequestDTO request);

        /// <summary>
        /// Xóa danh mục
        /// </summary>
        Task<bool> DeleteCategoryAsync(int categoryId);

        /// <summary>
        /// Lấy số lượng sản phẩm theo danh mục
        /// </summary>
        Task<Dictionary<int, int>> GetProductCountByCategoryAsync();
    }
}
