using MINHTAM_Original.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.DTOs
{
    #region Request DTOs

    /// <summary>
    /// DTO cho tạo/cập nhật sản phẩm
    /// </summary>
    public class ProductRequestDTO
    {
        public int? ProductId { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ShortDescription { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Giá gốc là bắt buộc")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }
        public decimal BasePrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá khuyến mãi phải lớn hơn 0")]
        public decimal? DiscountPrice { get; set; }
        public decimal? SalePrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? CostPrice { get; set; }

        [Required(ErrorMessage = "SKU là bắt buộc")]
        [MaxLength(50)]
        public string SKU { get; set; } = string.Empty;

        public bool IsFeatured { get; set; }
        public bool IsNew { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsActive { get; set; } = true;

        public string? Tags { get; set; }

        [MaxLength(200)]
        public string? MetaTitle { get; set; }

        [MaxLength(500)]
        public string? MetaDescription { get; set; }

        [MaxLength(200)]
        public string? MetaKeywords { get; set; }

        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        public int CategoryId { get; set; }

        public int? BrandId { get; set; }

        // Danh sách hình ảnh (URLs)
        public List<string> ImageUrls { get; set; } = new();

        // Danh sách biến thể
        public List<ProductVariantRequestDTO> Variants { get; set; } = new();
    }

    /// <summary>
    /// DTO cho biến thể sản phẩm
    /// </summary>
    public class ProductVariantRequestDTO
    {
        public int? VariantId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Size { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Color { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? ColorCode { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public decimal AdditionalPrice { get; set; }

        [MaxLength(100)]
        public string? SKU { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// DTO cho bộ lọc sản phẩm
    /// </summary>
    public class ProductFilterDTO
    {
        public string? SearchKeyword { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<string>? Sizes { get; set; }
        public List<string>? Colors { get; set; }
        public bool? IsFeatured { get; set; }
        public bool? IsNew { get; set; }
        public bool? IsBestSeller { get; set; }
        public ProductSortBy SortBy { get; set; } = ProductSortBy.Newest;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }

    /// <summary>
    /// DTO cho request hình ảnh sản phẩm
    /// </summary>
    public class ProductImageRequestDTO
    {
        public int ProductId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public bool IsMain { get; set; }
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// DTO cho update sản phẩm
    /// </summary>
    public class UpdateProductRequestDTO
    {
        public int ProductId { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal BasePrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? CostPrice { get; set; }
        public string SKU { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public bool IsNew { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsActive { get; set; }
        public string? Tags { get; set; }
        public int CategoryId { get; set; }
        public int? BrandId { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaKeywords { get; set; }
        public List<string> ImageUrls { get; set; } = new();
        public List<ProductVariantRequestDTO> Variants { get; set; } = new();
    }

    #endregion

    #region Response DTOs

    /// <summary>
    /// DTO trả về thông tin sản phẩm chi tiết
    /// </summary>
    public class ProductDetailDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? CostPrice { get; set; }
        public decimal DisplayPrice => SalePrice ?? BasePrice;
        public int? DiscountPercent => SalePrice.HasValue ? (int)((BasePrice - SalePrice.Value) / BasePrice * 100) : null;
        public string SKU { get; set; } = string.Empty;
        public int TotalStock { get; set; }
        public int ViewCount { get; set; }
        public int TotalSold { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsNew { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaKeywords { get; set; }

        // Category & Brand
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int? BrandId { get; set; }
        public string? BrandName { get; set; }

        // Images
        public List<ProductImageDTO> Images { get; set; } = new();
        public string MainImageUrl => Images.FirstOrDefault(i => i.IsMain)?.ImageUrl ?? Images.FirstOrDefault()?.ImageUrl ?? "/images/no-image.svg";

        // Variants
        public List<ProductVariantDTO> Variants { get; set; } = new();

        // Available options
        public List<string> AvailableSizes => Variants.Where(v => v.IsActive).Select(v => v.Size).Distinct().ToList();
        public List<string> AvailableColors => Variants.Where(v => v.IsActive).Select(v => v.Color).Distinct().ToList();

        // Reviews
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }

    /// <summary>
    /// DTO cho danh sách sản phẩm (dạng card/grid)
    /// </summary>
    public class ProductCardDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public decimal BasePrice { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal DisplayPrice => SalePrice ?? BasePrice;
        public int? DiscountPercent => SalePrice.HasValue ? (int)((BasePrice - SalePrice.Value) / BasePrice * 100) : null;
        public string MainImageUrl { get; set; } = "/images/no-image.svg";
        public bool IsFeatured { get; set; }
        public bool IsNew { get; set; }
        public bool IsBestSeller { get; set; }
        public int TotalSold { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public List<string> AvailableSizes { get; set; } = new();
        public List<string> AvailableColors { get; set; } = new();
        // Tổng tồn kho cho sản phẩm (tính tổng tồn kho các biến thể)
        public int TotalStock { get; set; }
    }

    /// <summary>
    /// DTO cho Admin Product List (bảng sản phẩm)
    /// </summary>
    public class ProductListDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int TotalStock { get; set; }
        public int SoldCount { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// DTO cho hình ảnh sản phẩm
    /// </summary>
    public class ProductImageDTO
    {
        public int ImageId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public bool IsMain { get; set; }
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// DTO cho biến thể sản phẩm
    /// </summary>
    public class ProductVariantDTO
    {
        public int VariantId { get; set; }
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string? ColorCode { get; set; }
        public int Stock { get; set; }
        public decimal AdditionalPrice { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public bool IsInStock => Stock > 0 && IsActive;
    }

    /// <summary>
    /// DTO cho phân trang
    /// </summary>
    public class PagedResultDTO<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;
    }

    #endregion
}
