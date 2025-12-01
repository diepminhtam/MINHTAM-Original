using MINHTAM_Original.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels.Admin;

public class AdminProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public ProductFilterViewModel Filter { get; set; } = new();
    public PaginationViewModel Pagination { get; set; } = new();
}

public class ProductFilterViewModel
{
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsFeatured { get; set; }
    public string? SearchQuery { get; set; }
}

public class CreateProductViewModel
{
    [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "SKU là bắt buộc")]
    [Display(Name = "Mã SKU")]
    public string SKU { get; set; } = string.Empty;

    [Display(Name = "Mô tả ngắn")]
    public string? ShortDescription { get; set; }

    [Display(Name = "Mô tả chi tiết")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Giá gốc là bắt buộc")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá gốc phải lớn hơn 0")]
    [Display(Name = "Giá gốc")]
    public decimal OriginalPrice { get; set; }

    [Display(Name = "Giá khuyến mãi")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá khuyến mãi không hợp lệ")]
    public decimal? SalePrice { get; set; }

    [Required(ErrorMessage = "Danh mục là bắt buộc")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Thương hiệu là bắt buộc")]
    [Display(Name = "Thương hiệu")]
    public int BrandId { get; set; }

    [Display(Name = "Sản phẩm nổi bật")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Sản phẩm mới")]
    public bool IsNew { get; set; }

    [Display(Name = "Bán chạy")]
    public bool IsBestSeller { get; set; }

    [Display(Name = "Kích hoạt")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Hình ảnh chính")]
    public IFormFile? MainImage { get; set; }

    [Display(Name = "Hình ảnh bổ sung")]
    public List<IFormFile>? AdditionalImages { get; set; }

    // Danh sách cho dropdown
    public List<Category> Categories { get; set; } = new();
    public List<Brand> Brands { get; set; } = new();
}

public class EditProductViewModel
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "SKU là bắt buộc")]
    [Display(Name = "Mã SKU")]
    public string SKU { get; set; } = string.Empty;

    [Display(Name = "Mô tả ngắn")]
    public string? ShortDescription { get; set; }

    [Display(Name = "Mô tả chi tiết")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Giá gốc là bắt buộc")]
    [Display(Name = "Giá gốc")]
    public decimal OriginalPrice { get; set; }

    [Display(Name = "Giá khuyến mãi")]
    public decimal? SalePrice { get; set; }

    [Required(ErrorMessage = "Danh mục là bắt buộc")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Thương hiệu là bắt buộc")]
    [Display(Name = "Thương hiệu")]
    public int BrandId { get; set; }

    [Display(Name = "Sản phẩm nổi bật")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Sản phẩm mới")]
    public bool IsNew { get; set; }

    [Display(Name = "Bán chạy")]
    public bool IsBestSeller { get; set; }

    [Display(Name = "Kích hoạt")]
    public bool IsActive { get; set; }

    [Display(Name = "Hình ảnh chính mới")]
    public IFormFile? MainImage { get; set; }

    [Display(Name = "Hình ảnh bổ sung")]
    public List<IFormFile>? AdditionalImages { get; set; }

    public string? CurrentMainImage { get; set; }
    public List<ProductImage> ExistingImages { get; set; } = new();

    // Danh sách cho dropdown
    public List<Category> Categories { get; set; } = new();
    public List<Brand> Brands { get; set; } = new();
}

public class ProductVariantViewModel
{
    public int VariantId { get; set; }
    public int ProductId { get; set; }

    [Required(ErrorMessage = "SKU là bắt buộc")]
    [Display(Name = "Mã SKU")]
    public string SKU { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kích thước là bắt buộc")]
    [Display(Name = "Kích thước")]
    public string Size { get; set; } = string.Empty;

    [Required(ErrorMessage = "Màu sắc là bắt buộc")]
    [Display(Name = "Màu sắc")]
    public string Color { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số lượng tồn kho là bắt buộc")]
    [Range(0, int.MaxValue, ErrorMessage = "Số lượng không hợp lệ")]
    [Display(Name = "Tồn kho")]
    public int StockQuantity { get; set; }

    [Display(Name = "Hình ảnh")]
    public IFormFile? Image { get; set; }
    
    public string? CurrentImage { get; set; }

    [Display(Name = "Kích hoạt")]
    public bool IsActive { get; set; } = true;
}
