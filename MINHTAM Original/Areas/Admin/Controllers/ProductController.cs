using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;
using System.Linq;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [StaffOrAdmin]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IBrandService _brandService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<ProductController> _logger;
        private const string ProductImageFolder = "products";
        private const string VariantImageFolder = "products/variants";

        public ProductController(
            IProductService productService,
            ICategoryService categoryService,
            IBrandService brandService,
            IFileUploadService fileUploadService,
            ILogger<ProductController> logger)
        {
            _productService = productService;
            _categoryService = categoryService;
            _brandService = brandService;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(ProductFilterDTO filter)
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            var products = await _productService.GetProductsForAdminAsync(filter);
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductRequestDTO model, List<IFormFile>? images)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.Brands = await _brandService.GetAllBrandsAsync();
                return View(model);
            }

            try
            {
                model.BasePrice = model.Price;
                model.SalePrice = model.DiscountPrice;

                // Upload images if provided
                if (images != null && images.Any())
                {
                    var imageUrls = new List<string>();
                    foreach (var image in images)
                    {
                        var result = await _fileUploadService.UploadImageAsync(image, ProductImageFolder);
                        if (!string.IsNullOrEmpty(result))
                        {
                            imageUrls.Add(result);
                        }
                    }
                    // Set main image
                    if (imageUrls.Any())
                    {
                        model.ImageUrls = imageUrls;
                    }
                }

                var createResult = await _productService.CreateProductAsync(model);

                if (createResult > 0)
                {
                    TempData["SuccessMessage"] = "Tạo sản phẩm thành công";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Không thể tạo sản phẩm");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                ModelState.AddModelError(string.Empty, "Có lỗi khi tạo sản phẩm");
            }

            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductDetailAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();
            ViewBag.ProductId = product.ProductId;

            var model = new UpdateProductRequestDTO
            {
                ProductId = product.ProductId,
                Slug = product.Slug,
                ProductName = product.ProductName,
                ShortDescription = product.ShortDescription,
                Description = product.Description,
                Price = product.BasePrice,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                BasePrice = product.BasePrice,
                DiscountPrice = product.SalePrice,
                SalePrice = product.SalePrice,
                CostPrice = product.CostPrice,
                SKU = product.SKU,
                IsFeatured = product.IsFeatured,
                IsNew = product.IsNew,
                IsBestSeller = product.IsBestSeller,
                IsActive = product.IsActive,
                MetaTitle = product.MetaTitle,
                MetaDescription = product.MetaDescription,
                MetaKeywords = product.MetaKeywords,
                ImageUrls = product.Images.Select(i => i.ImageUrl).ToList(),
                Variants = product.Variants.Select(v => new ProductVariantRequestDTO
                {
                    VariantId = v.VariantId,
                    Size = v.Size,
                    Color = v.Color,
                    ColorCode = v.ColorCode,
                    Stock = v.Stock,
                    AdditionalPrice = v.AdditionalPrice,
                    SKU = v.SKU,
                    ImageUrl = v.ImageUrl,
                    IsActive = v.IsActive
                }).ToList()
            };

            ViewBag.ProductDetail = product;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateProductRequestDTO model, List<IFormFile>? newImages)
        {
            if (id != model.ProductId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.Brands = await _brandService.GetAllBrandsAsync();
                var productDetail = await _productService.GetProductDetailAsync(id);
                ViewBag.ProductDetail = productDetail;
                ViewBag.ProductId = id;
                return View(model);
            }

            try
            {
                model.BasePrice = model.Price;
                model.SalePrice = model.DiscountPrice;

                // Upload new images if provided
                if (newImages != null && newImages.Any())
                {
                    foreach (var image in newImages)
                    {
                        var uploadResult = await _fileUploadService.UploadImageAsync(image, ProductImageFolder);
                        if (!string.IsNullOrEmpty(uploadResult))
                        {
                            // Add image to product via service
                            await _productService.AddProductImageAsync(id, uploadResult, false);
                        }
                    }
                }

                var latestProductDetail = await _productService.GetProductDetailAsync(id);
                var persistedImages = latestProductDetail?.Images.Select(i => i.ImageUrl).ToList() ?? new List<string>();
                var persistedVariants = latestProductDetail?.Variants.Select(v => new ProductVariantRequestDTO
                {
                    VariantId = v.VariantId,
                    Size = v.Size,
                    Color = v.Color,
                    ColorCode = v.ColorCode,
                    Stock = v.Stock,
                    AdditionalPrice = v.AdditionalPrice,
                    SKU = v.SKU,
                    ImageUrl = v.ImageUrl,
                    IsActive = v.IsActive
                }).ToList() ?? new List<ProductVariantRequestDTO>();

                // Convert UpdateProductRequestDTO to ProductRequestDTO for service
                var productRequest = new ProductRequestDTO
                {
                    ProductId = model.ProductId,
                    ProductName = model.ProductName,
                    ShortDescription = model.ShortDescription,
                    Description = model.Description,
                    Price = model.Price,
                    BasePrice = model.BasePrice,
                    DiscountPrice = model.DiscountPrice,
                    SalePrice = model.SalePrice,
                    CostPrice = model.CostPrice,
                    SKU = model.SKU,
                    IsFeatured = model.IsFeatured,
                    IsNew = model.IsNew,
                    IsBestSeller = model.IsBestSeller,
                    IsActive = model.IsActive,
                    Tags = model.Tags,
                    CategoryId = model.CategoryId,
                    BrandId = model.BrandId,
                    MetaTitle = model.MetaTitle,
                    MetaDescription = model.MetaDescription,
                    MetaKeywords = model.MetaKeywords,
                    ImageUrls = persistedImages,
                    Variants = persistedVariants
                };

                var updateResult = await _productService.UpdateProductAsync(productRequest);

                if (updateResult)
                {
                    TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Không thể cập nhật sản phẩm";
                ModelState.AddModelError(string.Empty, "Không thể cập nhật sản phẩm");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId}", id);
                TempData["ErrorMessage"] = "Có lỗi khi cập nhật sản phẩm: " + ex.Message;
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật sản phẩm");
            }

            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();
            var product = await _productService.GetProductDetailAsync(id);
            ViewBag.ProductDetail = product;
            ViewBag.ProductId = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _productService.DeleteProductAsync(id);
                
                if (result)
                {
                    return Json(new { success = true, message = "Xóa sản phẩm thành công" });
                }

                return Json(new { success = false, message = "Không thể xóa sản phẩm" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", id);
                return Json(new { success = false, message = "Có lỗi khi xóa sản phẩm" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            try
            {
                var product = await _productService.GetProductDetailAsync(id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }

                var model = new ProductRequestDTO
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    ShortDescription = product.ShortDescription,
                    Description = product.Description,
                    CategoryId = product.CategoryId,
                    BrandId = product.BrandId,
                    BasePrice = product.BasePrice,
                    SalePrice = product.SalePrice,
                    SKU = product.SKU,
                    IsFeatured = product.IsFeatured,
                    IsNew = product.IsNew,
                    IsBestSeller = product.IsBestSeller,
                    IsActive = !product.IsActive
                };

                var result = await _productService.UpdateProductAsync(model);

                if (result)
                {
                    return Json(new { success = true, message = "Cập nhật trạng thái thành công", isActive = model.IsActive });
                }

                return Json(new { success = false, message = "Không thể cập nhật trạng thái" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling product active status {ProductId}", id);
                return Json(new { success = false, message = "Có lỗi khi cập nhật trạng thái" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int productId, int imageId)
        {
            try
            {
                var result = await _productService.DeleteProductImageAsync(imageId);
                
                if (result)
                {
                    return Json(new { success = true, message = "Xóa ảnh thành công" });
                }

                return Json(new { success = false, message = "Không thể xóa ảnh" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product image {ImageId}", imageId);
                return Json(new { success = false, message = "Có lỗi khi xóa ảnh" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetMainImage(int productId, int imageId)
        {
            try
            {
                var result = await _productService.SetMainImageAsync(productId, imageId);
                
                if (result)
                {
                    return Json(new { success = true, message = "Đặt ảnh chính thành công" });
                }

                return Json(new { success = false, message = "Không thể đặt ảnh chính" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting main image {ImageId}", imageId);
                return Json(new { success = false, message = "Có lỗi khi đặt ảnh chính" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Variants(int productId)
        {
            var product = await _productService.GetProductDetailAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Product = product;
            return View(product.Variants);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVariant(int productId, [FromForm] ProductVariantRequestDTO model, IFormFile? variantImage)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
                return Json(new { success = false, message = error ?? "Dữ liệu không hợp lệ" });
            }

            try
            {
                if (variantImage != null)
                {
                    var uploadResult = await _fileUploadService.UploadImageAsync(variantImage, VariantImageFolder);
                    if (!string.IsNullOrEmpty(uploadResult))
                    {
                        model.ImageUrl = uploadResult;
                    }
                }

                var result = await _productService.AddProductVariantAsync(productId, model);

                if (result)
                {
                    return Json(new { success = true, message = "Thêm biến thể thành công" });
                }

                return Json(new { success = false, message = "Không thể thêm biến thể" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product variant");
                return Json(new { success = false, message = "Có lỗi khi thêm biến thể" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateVariant(int variantId, [FromForm] ProductVariantRequestDTO model, IFormFile? variantImage, bool removeImage = false, string? existingImageUrl = null)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
                return Json(new { success = false, message = error ?? "Dữ liệu không hợp lệ" });
            }

            try
            {
                if (variantImage != null)
                {
                    if (!string.IsNullOrEmpty(existingImageUrl))
                    {
                        await _fileUploadService.DeleteFileAsync(existingImageUrl);
                    }

                    var uploadResult = await _fileUploadService.UploadImageAsync(variantImage, VariantImageFolder);
                    if (!string.IsNullOrEmpty(uploadResult))
                    {
                        model.ImageUrl = uploadResult;
                    }
                }
                else if (removeImage)
                {
                    if (!string.IsNullOrEmpty(existingImageUrl))
                    {
                        await _fileUploadService.DeleteFileAsync(existingImageUrl);
                    }
                    model.ImageUrl = string.Empty; // signal removal
                }

                var result = await _productService.UpdateProductVariantAsync(variantId, model);

                if (result)
                {
                    return Json(new { success = true, message = "Cập nhật biến thể thành công" });
                }

                return Json(new { success = false, message = "Không thể cập nhật biến thể" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product variant");
                return Json(new { success = false, message = "Có lỗi khi cập nhật biến thể" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVariant(int variantId)
        {
            try
            {
                var result = await _productService.DeleteProductVariantAsync(variantId);
                
                if (result)
                {
                    return Json(new { success = true, message = "Xóa biến thể thành công" });
                }

                return Json(new { success = false, message = "Không thể xóa biến thể" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product variant {VariantId}", variantId);
                return Json(new { success = false, message = "Có lỗi khi xóa biến thể" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStock(int variantId, int stock)
        {
            try
            {
                var result = await _productService.UpdateStockAsync(variantId, stock);

                if (result)
                {
                    return Json(new { success = true, message = "Cập nhật tồn kho thành công" });
                }

                return Json(new { success = false, message = "Không thể cập nhật tồn kho" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock for variant {VariantId}", variantId);
                return Json(new { success = false, message = "Có lỗi khi cập nhật tồn kho" });
            }
        }

        /// <summary>
        /// Get product details for modal view
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetProductDetails(int id)
        {
            try
            {
                var product = await _productService.GetProductDetailAsync(id);
                
                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }

                return Json(new
                {
                    success = true,
                    message = "Tải thông tin sản phẩm thành công",
                    data = new
                    {
                        productId = product.ProductId,
                        productName = product.ProductName,
                        shortDescription = product.ShortDescription,
                        description = product.Description,
                        sku = product.SKU,
                        price = product.BasePrice,
                        discountPrice = product.SalePrice,
                        imageUrl = product.MainImageUrl,
                        categoryName = product.CategoryName,
                        brandName = product.BrandName,
                        isFeatured = product.IsFeatured,
                        isNew = product.IsNew,
                        isBestSeller = product.IsBestSeller,
                        isActive = product.IsActive,
                        averageRating = product.AverageRating,
                        reviewCount = product.TotalReviews,
                        totalStock = product.TotalStock,
                        soldCount = product.TotalSold,
                        createdDate = product.CreatedDate,
                        images = product.Images.Select(i => new {
                            imageUrl = i.ImageUrl,
                            altText = i.AltText,
                            isMain = i.IsMain
                        }),
                        variants = product.Variants.Select(v => new {
                            variantId = v.VariantId,
                            size = v.Size,
                            color = v.Color,
                            colorCode = v.ColorCode,
                            stock = v.Stock,
                            additionalPrice = v.AdditionalPrice,
                            imageUrl = v.ImageUrl
                        })
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product details {ProductId}", id);
                return Json(new { success = false, message = "Có lỗi khi tải thông tin sản phẩm" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProductImages(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }

                var images = product.Images.Select(i => new
                {
                    imageId = i.ImageId,
                    imageUrl = i.ImageUrl,
                    altText = i.AltText,
                    isMain = i.IsMain,
                    displayOrder = i.DisplayOrder
                });

                return Json(new { success = true, message = "Tải hình ảnh thành công", data = images });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product images {ProductId}", id);
                return Json(new { success = false, message = "Có lỗi khi tải hình ảnh" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProductVariants(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }

                var variants = product.Variants.Select(v => new
                {
                    variantId = v.VariantId,
                    size = v.Size,
                    color = v.Color,
                    colorCode = v.ColorCode,
                    stock = v.Stock,
                    additionalPrice = v.AdditionalPrice,
                    sku = v.SKU,
                    isActive = v.IsActive,
                    imageUrl = v.ImageUrl
                });

                return Json(new { success = true, message = "Tải biến thể thành công", data = variants });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product variants {ProductId}", id);
                return Json(new { success = false, message = "Có lỗi khi tải biến thể" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProductStats(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }

                var stats = new
                {
                    totalStock = product.TotalStock,
                    soldCount = product.TotalSold,
                    averageRating = product.AverageRating,
                    reviewCount = product.TotalReviews,
                    createdDate = product.CreatedDate
                };

                return Json(new { success = true, message = "Tải thống kê thành công", data = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product stats {ProductId}", id);
                return Json(new { success = false, message = "Có lỗi khi tải thống kê" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImages(int id, List<IFormFile> images)
        {
            if (images == null || images.Count == 0)
            {
                return Json(new { success = false, message = "Vui lòng chọn hình ảnh" });
            }
            try
            {
                int added = 0;
                foreach (var image in images)
                {
                    var uploadResult = await _fileUploadService.UploadImageAsync(image, ProductImageFolder);
                    if (!string.IsNullOrEmpty(uploadResult))
                    {
                        await _productService.AddProductImageAsync(id, uploadResult, false);
                        added++;
                    }
                }
                if (added > 0)
                {
                    return Json(new { success = true, message = $"Đã thêm {added} hình ảnh thành công" });
                }
                return Json(new { success = false, message = "Không thể thêm hình ảnh" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading images for product {ProductId}", id);
                return Json(new { success = false, message = "Có lỗi khi upload hình ảnh" });
            }
        }
    }
}
