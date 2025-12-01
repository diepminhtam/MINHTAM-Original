using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Product Service - Quản lý sản phẩm
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Lấy danh sách sản phẩm có phân trang và bộ lọc
        /// </summary>
        Task<PagedResultDTO<ProductCardDTO>> GetProductsAsync(ProductFilterDTO filter);

        /// <summary>
        /// Lấy danh sách sản phẩm cho Admin (bao gồm Category, Brand, SKU, etc.)
        /// </summary>
        Task<PagedResultDTO<ProductListDTO>> GetProductsForAdminAsync(ProductFilterDTO filter);

        /// <summary>
        /// Lấy chi tiết sản phẩm theo ID
        /// </summary>
        Task<ProductDetailDTO?> GetProductByIdAsync(int productId);

        /// <summary>
        /// Lấy chi tiết sản phẩm theo Slug
        /// </summary>
        Task<ProductDetailDTO?> GetProductBySlugAsync(string slug);

        /// <summary>
        /// Tạo sản phẩm mới (Admin)
        /// </summary>
        Task<int> CreateProductAsync(ProductRequestDTO request);

        /// <summary>
        /// Cập nhật sản phẩm (Admin)
        /// </summary>
        Task<bool> UpdateProductAsync(ProductRequestDTO request);

        /// <summary>
        /// Xóa sản phẩm (Admin)
        /// </summary>
        Task<bool> DeleteProductAsync(int productId);

        /// <summary>
        /// Tăng view count khi xem sản phẩm
        /// </summary>
        Task IncrementViewCountAsync(int productId);

        /// <summary>
        /// Lấy sản phẩm nổi bật
        /// </summary>
        Task<List<ProductCardDTO>> GetFeaturedProductsAsync(int count = 8);

        /// <summary>
        /// Lấy sản phẩm mới
        /// </summary>
        Task<List<ProductCardDTO>> GetNewProductsAsync(int count = 8);

        /// <summary>
        /// Lấy sản phẩm bán chạy
        /// </summary>
        Task<List<ProductCardDTO>> GetBestSellingProductsAsync(int count = 8);

        /// <summary>
        /// Lấy sản phẩm liên quan
        /// </summary>
        Task<List<ProductCardDTO>> GetRelatedProductsAsync(int productId, int count = 4);

        /// <summary>
        /// Tìm kiếm sản phẩm
        /// </summary>
        Task<PagedResultDTO<ProductCardDTO>> SearchProductsAsync(string keyword, int pageNumber = 1, int pageSize = 12);

        /// <summary>
        /// Kiểm tra tồn kho variant
        /// </summary>
        Task<bool> CheckVariantStockAsync(int variantId, int quantity);

        /// <summary>
        /// Cập nhật tồn kho variant
        /// </summary>
        Task<bool> UpdateVariantStockAsync(int variantId, int quantity, bool isIncrease);

        /// <summary>
        /// Lấy tất cả sizes có sẵn
        /// </summary>
        Task<List<string>> GetAvailableSizesAsync();

        /// <summary>
        /// Lấy tất cả colors có sẵn
        /// </summary>
        Task<List<string>> GetAvailableColorsAsync();

        /// <summary>
        /// Lấy chi tiết sản phẩm (cho admin)
        /// </summary>
        Task<ProductDetailDTO?> GetProductDetailAsync(int productId);

        /// <summary>
        /// Thêm hình ảnh sản phẩm
        /// </summary>
        Task<bool> AddProductImageAsync(int productId, string imageUrl, bool isMainImage);

        /// <summary>
        /// Xóa hình ảnh sản phẩm
        /// </summary>
        Task<bool> DeleteProductImageAsync(int imageId);

        /// <summary>
        /// Đặt làm hình ảnh chính
        /// </summary>
        Task<bool> SetMainImageAsync(int productId, int imageId);

        /// <summary>
        /// Thêm biến thể sản phẩm
        /// </summary>
        Task<bool> AddProductVariantAsync(int productId, string size, string color, int stock, string? sku = null);

        /// <summary>
        /// Cập nhật biến thể sản phẩm
        /// </summary>
        Task<bool> UpdateProductVariantAsync(int variantId, string size, string color, int stock);

        /// <summary>
        /// Xóa biến thể sản phẩm
        /// </summary>
        Task<bool> DeleteProductVariantAsync(int variantId);

        /// <summary>
        /// Cập nhật tồn kho
        /// </summary>
        Task<bool> UpdateStockAsync(int variantId, int quantity);
    }
}
