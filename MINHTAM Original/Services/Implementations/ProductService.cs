using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Extensions;
using System.Linq;

namespace MINHTAM_Original.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductService> _logger;
        private readonly IFileUploadService _fileUploadService;

        public ProductService(ApplicationDbContext context, ILogger<ProductService> logger, IFileUploadService fileUploadService)
        {
            _context = context;
            _logger = logger;
            _fileUploadService = fileUploadService;
        }

        public async Task<PagedResultDTO<ProductListDTO>> GetProductsForAdminAsync(ProductFilterDTO filter)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.Reviews)
                .AsQueryable();

            // Apply filters (same as GetProductsAsync but without IsActive filter for Admin)
            if (!string.IsNullOrEmpty(filter.SearchKeyword))
            {
                query = query.Where(p => p.ProductName.Contains(filter.SearchKeyword) ||
                                        p.Description.Contains(filter.SearchKeyword) ||
                                        p.SKU.Contains(filter.SearchKeyword));
            }

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            }

            if (filter.BrandId.HasValue)
            {
                query = query.Where(p => p.BrandId == filter.BrandId.Value);
            }

            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => (p.SalePrice ?? p.BasePrice) >= filter.MinPrice.Value);
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => (p.SalePrice ?? p.BasePrice) <= filter.MaxPrice.Value);
            }

            // Apply sorting
            query = filter.SortBy switch
            {
                ProductSortBy.PriceLowToHigh => query.OrderBy(p => p.SalePrice ?? p.BasePrice),
                ProductSortBy.PriceHighToLow => query.OrderByDescending(p => p.SalePrice ?? p.BasePrice),
                ProductSortBy.BestSelling => query.OrderByDescending(p => p.TotalSold),
                ProductSortBy.MostViewed => query.OrderByDescending(p => p.ViewCount),
                ProductSortBy.TopRated => query.OrderByDescending(p => p.Reviews.Where(r => r.IsApproved).Average(r => (double?)r.Rating) ?? 0),
                _ => query.OrderByDescending(p => p.CreatedDate) // Newest
            };

            // Get total count
            var totalItems = await query.CountAsync();

            // Apply pagination
            var products = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .AsSplitQuery()
                .Select(p => new ProductListDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    ShortDescription = p.ShortDescription,
                    SKU = p.SKU,
                    ImageUrl = p.ProductImages.Where(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault() ?? 
                               p.ProductImages.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl).FirstOrDefault() ?? 
                               "/images/no-image.svg",
                    Price = p.BasePrice,
                    DiscountPrice = p.SalePrice,
                    TotalStock = p.ProductVariants
                        .Where(v => v.IsActive)
                        .Sum(v => (int?)v.Stock) ?? 0,
                    SoldCount = p.TotalSold,
                    AverageRating = p.Reviews.Any(r => r.IsApproved) 
                        ? p.Reviews.Where(r => r.IsApproved).Average(r => (double)r.Rating) 
                        : 0,
                    ReviewCount = p.Reviews.Count(r => r.IsApproved),
                    CategoryName = p.Category.CategoryName,
                    BrandName = p.Brand.BrandName,
                    IsActive = p.IsActive,
                    CreatedDate = p.CreatedDate
                })
                .ToListAsync();

            return new PagedResultDTO<ProductListDTO>
            {
                Items = products,
                TotalItems = totalItems,
                CurrentPage = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(totalItems / (double)filter.PageSize)
            };
        }

        public async Task<PagedResultDTO<ProductCardDTO>> GetProductsAsync(ProductFilterDTO filter)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.Reviews)
                .Where(p => p.IsActive)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(filter.SearchKeyword))
            {
                query = query.Where(p => p.ProductName.Contains(filter.SearchKeyword) ||
                                        p.Description.Contains(filter.SearchKeyword));
            }

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            }

            if (filter.BrandId.HasValue)
            {
                query = query.Where(p => p.BrandId == filter.BrandId.Value);
            }

            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => (p.SalePrice ?? p.BasePrice) >= filter.MinPrice.Value);
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => (p.SalePrice ?? p.BasePrice) <= filter.MaxPrice.Value);
            }

            if (filter.Sizes != null && filter.Sizes.Any())
            {
                query = query.Where(p => p.ProductVariants.Any(v => filter.Sizes.Contains(v.Size) && v.IsActive));
            }

            if (filter.Colors != null && filter.Colors.Any())
            {
                query = query.Where(p => p.ProductVariants.Any(v => filter.Colors.Contains(v.Color) && v.IsActive));
            }

            if (filter.IsFeatured.HasValue)
            {
                query = query.Where(p => p.IsFeatured == filter.IsFeatured.Value);
            }

            if (filter.IsNew.HasValue)
            {
                query = query.Where(p => p.IsNew == filter.IsNew.Value);
            }

            if (filter.IsBestSeller.HasValue)
            {
                query = query.Where(p => p.IsBestSeller == filter.IsBestSeller.Value);
            }

            // Apply sorting
            query = filter.SortBy switch
            {
                ProductSortBy.PriceLowToHigh => query.OrderBy(p => p.SalePrice ?? p.BasePrice),
                ProductSortBy.PriceHighToLow => query.OrderByDescending(p => p.SalePrice ?? p.BasePrice),
                ProductSortBy.BestSelling => query.OrderByDescending(p => p.TotalSold),
                ProductSortBy.MostViewed => query.OrderByDescending(p => p.ViewCount),
                ProductSortBy.TopRated => query.OrderByDescending(p => p.Reviews.Where(r => r.IsApproved).Average(r => (double?)r.Rating) ?? 0),
                _ => query.OrderByDescending(p => p.CreatedDate) // Newest
            };

            // Get total count
            var totalItems = await query.CountAsync();

            // Apply pagination with AsSplitQuery for better performance
            var products = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .AsSplitQuery()
                .Select(p => new ProductCardDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Slug = p.Slug,
                    ShortDescription = p.ShortDescription,
                    BasePrice = p.BasePrice,
                    SalePrice = p.SalePrice,
                    MainImageUrl = p.ProductImages.Where(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault() ?? 
                                   p.ProductImages.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl).FirstOrDefault() ?? 
                                   "/images/no-image.svg",
                    IsFeatured = p.IsFeatured,
                    IsNew = p.IsNew,
                    IsBestSeller = p.IsBestSeller,
                    TotalSold = p.TotalSold,
                    AverageRating = 0, // Tính sau để tránh timeout
                    TotalReviews = 0,
                    AvailableSizes = p.ProductVariants.Where(v => v.IsActive).Select(v => v.Size).Distinct().ToList(),
                    AvailableColors = p.ProductVariants.Where(v => v.IsActive).Select(v => v.Color).Distinct().ToList(),
                    TotalStock = p.ProductVariants.Where(v => v.IsActive).Sum(v => v.Stock)
                })
                .ToListAsync();

            return new PagedResultDTO<ProductCardDTO>
            {
                Items = products,
                TotalItems = totalItems,
                CurrentPage = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(totalItems / (double)filter.PageSize)
            };
        }

        public async Task<ProductDetailDTO?> GetProductByIdAsync(int productId)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.Reviews.Where(r => r.IsApproved))
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product == null) return null;

            return MapToProductDetailDTO(product);
        }

        public async Task<ProductDetailDTO?> GetProductBySlugAsync(string slug)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.Reviews.Where(r => r.IsApproved))
                .FirstOrDefaultAsync(p => p.Slug == slug);

            if (product == null) return null;

            return MapToProductDetailDTO(product);
        }

        public async Task<int> CreateProductAsync(ProductRequestDTO request)
        {
            var product = new Product
            {
                ProductName = request.ProductName,
                Slug = request.ProductName.ToSlug(),
                ShortDescription = request.ShortDescription,
                Description = request.Description,
                BasePrice = request.BasePrice,
                SalePrice = request.SalePrice,
                CostPrice = request.CostPrice,
                SKU = request.SKU,
                TotalStock = request.Variants.Sum(v => v.Stock),
                IsFeatured = request.IsFeatured,
                IsNew = request.IsNew,
                IsBestSeller = request.IsBestSeller,
                IsActive = request.IsActive,
                MetaTitle = request.MetaTitle,
                MetaDescription = request.MetaDescription,
                MetaKeywords = request.MetaKeywords,
                CategoryId = request.CategoryId,
                BrandId = request.BrandId,
                CreatedDate = DateTime.Now
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Add images
            for (int i = 0; i < request.ImageUrls.Count; i++)
            {
                var image = new ProductImage
                {
                    ProductId = product.ProductId,
                    ImageUrl = request.ImageUrls[i],
                    IsMain = i == 0,
                    DisplayOrder = i,
                    CreatedDate = DateTime.Now
                };
                _context.ProductImages.Add(image);
            }

            // Add variants
            foreach (var variantDto in request.Variants)
            {
                var variantSku = string.IsNullOrWhiteSpace(variantDto.SKU)
                    ? $"{product.SKU}-{variantDto.Size}-{variantDto.Color}"
                    : variantDto.SKU.Trim();

                var variant = new ProductVariant
                {
                    ProductId = product.ProductId,
                    Size = variantDto.Size,
                    Color = variantDto.Color,
                    ColorCode = variantDto.ColorCode,
                    Stock = variantDto.Stock,
                    AdditionalPrice = variantDto.AdditionalPrice,
                    SKU = variantSku,
                    ImageUrl = variantDto.ImageUrl,
                    IsActive = variantDto.IsActive,
                    CreatedDate = DateTime.Now
                };
                _context.ProductVariants.Add(variant);
            }

            await _context.SaveChangesAsync();
            return product.ProductId;
        }

        public async Task<bool> UpdateProductAsync(ProductRequestDTO request)
        {
            if (!request.ProductId.HasValue) return false;

            var product = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .FirstOrDefaultAsync(p => p.ProductId == request.ProductId.Value);

            if (product == null) return false;

            product.ProductName = request.ProductName;
            product.Slug = request.ProductName.ToSlug();
            product.ShortDescription = request.ShortDescription;
            product.Description = request.Description;
            product.BasePrice = request.BasePrice;
            product.SalePrice = request.SalePrice;
            product.CostPrice = request.CostPrice;
            product.SKU = request.SKU;
            product.TotalStock = request.Variants.Sum(v => v.Stock);
            product.IsFeatured = request.IsFeatured;
            product.IsNew = request.IsNew;
            product.IsBestSeller = request.IsBestSeller;
            product.IsActive = request.IsActive;
            product.MetaTitle = request.MetaTitle;
            product.MetaDescription = request.MetaDescription;
            product.MetaKeywords = request.MetaKeywords;
            product.CategoryId = request.CategoryId;
            product.BrandId = request.BrandId;
            product.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return false;

            // Soft delete
            product.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task IncrementViewCountAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                product.ViewCount++;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<ProductCardDTO>> GetFeaturedProductsAsync(int count = 8)
        {
            return await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.Reviews)
                .Where(p => p.IsActive && p.IsFeatured)
                .OrderByDescending(p => p.CreatedDate)
                .Take(count)
                .Select(p => MapToProductCardDTO(p))
                .ToListAsync();
        }

        public async Task<List<ProductCardDTO>> GetNewProductsAsync(int count = 8)
        {
            return await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.Reviews)
                .Where(p => p.IsActive && p.IsNew)
                .OrderByDescending(p => p.CreatedDate)
                .Take(count)
                .Select(p => MapToProductCardDTO(p))
                .ToListAsync();
        }

        public async Task<List<ProductCardDTO>> GetBestSellingProductsAsync(int count = 8)
        {
            return await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.Reviews)
                .Where(p => p.IsActive && p.IsBestSeller)
                .OrderByDescending(p => p.TotalSold)
                .Take(count)
                .Select(p => MapToProductCardDTO(p))
                .ToListAsync();
        }

        public async Task<List<ProductCardDTO>> GetRelatedProductsAsync(int productId, int count = 4)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return new List<ProductCardDTO>();

            return await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.Reviews)
                .Where(p => p.IsActive && p.ProductId != productId && p.CategoryId == product.CategoryId)
                .OrderByDescending(p => p.CreatedDate)
                .Take(count)
                .Select(p => MapToProductCardDTO(p))
                .ToListAsync();
        }

        public async Task<PagedResultDTO<ProductCardDTO>> SearchProductsAsync(string keyword, int pageNumber = 1, int pageSize = 12)
        {
            var filter = new ProductFilterDTO
            {
                SearchKeyword = keyword,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return await GetProductsAsync(filter);
        }

        public async Task<bool> CheckVariantStockAsync(int variantId, int quantity)
        {
            var variant = await _context.ProductVariants.FindAsync(variantId);
            return variant != null && variant.Stock >= quantity && variant.IsActive;
        }

        public async Task<bool> UpdateVariantStockAsync(int variantId, int quantity, bool isIncrease)
        {
            var variant = await _context.ProductVariants
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.VariantId == variantId);

            if (variant == null) return false;

            if (isIncrease)
            {
                variant.Stock += quantity;
            }
            else
            {
                if (variant.Stock < quantity) return false;
                variant.Stock -= quantity;
            }

            // Update product total stock
            variant.Product.TotalStock = await _context.ProductVariants
                .Where(v => v.ProductId == variant.ProductId)
                .SumAsync(v => v.Stock);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<string>> GetAvailableSizesAsync()
        {
            return await _context.ProductVariants
                .Where(v => v.IsActive)
                .Select(v => v.Size)
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<string>> GetAvailableColorsAsync()
        {
            return await _context.ProductVariants
                .Where(v => v.IsActive)
                .Select(v => v.Color)
                .Distinct()
                .ToListAsync();
        }

        public async Task<ProductDetailDTO?> GetProductDetailAsync(int productId)
        {
            return await GetProductByIdAsync(productId);
        }

        public async Task<bool> AddProductImageAsync(int productId, string imageUrl, bool isMainImage)
        {
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.ProductId == productId);
            if (product == null) return false;

            var displayOrder = product.ProductImages.Any() ? product.ProductImages.Max(i => i.DisplayOrder) + 1 : 1;
            var newImage = new ProductImage
            {
                ProductId = productId,
                ImageUrl = imageUrl,
                IsMain = isMainImage,
                DisplayOrder = displayOrder
            };

            // Ensure there is always exactly one main image
            if (isMainImage || !product.ProductImages.Any(i => i.IsMain))
            {
                foreach (var existing in product.ProductImages)
                {
                    existing.IsMain = false;
                }
                newImage.IsMain = true;
            }

            product.ProductImages.Add(newImage);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductImageAsync(int imageId)
        {
            var image = await _context.ProductImages
                .Include(pi => pi.Product)
                .FirstOrDefaultAsync(pi => pi.ImageId == imageId);
            if (image == null) return false;

            // Xóa file vật lý trong thư mục wwwroot
            if (!string.IsNullOrEmpty(image.ImageUrl))
            {
                await _fileUploadService.DeleteFileAsync(image.ImageUrl);
            }

            var remainingImages = await _context.ProductImages
                .Where(pi => pi.ProductId == image.ProductId && pi.ImageId != imageId)
                .OrderBy(pi => pi.DisplayOrder)
                .ToListAsync();

            // Xóa record trong database
            _context.ProductImages.Remove(image);

            if (image.IsMain && remainingImages.Any())
            {
                remainingImages.First().IsMain = true;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetMainImageAsync(int productId, int imageId)
        {
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.ProductId == productId);
            if (product == null) return false;

            foreach (var img in product.ProductImages)
            {
                img.IsMain = img.ImageId == imageId;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddProductVariantAsync(int productId, ProductVariantRequestDTO variantDto)
        {
            var product = await _context.Products
                .Include(p => p.ProductVariants)
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product == null) return false;

            var sku = string.IsNullOrWhiteSpace(variantDto.SKU)
                ? $"{product.SKU}-{variantDto.Size}-{variantDto.Color}"
                : variantDto.SKU.Trim();

            var variant = new ProductVariant
            {
                ProductId = productId,
                Size = variantDto.Size,
                Color = variantDto.Color,
                ColorCode = variantDto.ColorCode,
                Stock = variantDto.Stock,
                AdditionalPrice = variantDto.AdditionalPrice,
                SKU = sku,
                ImageUrl = variantDto.ImageUrl,
                IsActive = variantDto.IsActive,
                CreatedDate = DateTime.Now
            };

            product.ProductVariants.Add(variant);
            product.TotalStock = product.ProductVariants.Sum(v => v.Stock);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateProductVariantAsync(int variantId, ProductVariantRequestDTO variantDto)
        {
            var variant = await _context.ProductVariants
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.VariantId == variantId);

            if (variant == null) return false;

            variant.Size = variantDto.Size;
            variant.Color = variantDto.Color;
            variant.ColorCode = variantDto.ColorCode;
            variant.Stock = variantDto.Stock;
            variant.AdditionalPrice = variantDto.AdditionalPrice;
            variant.IsActive = variantDto.IsActive;
            variant.UpdatedDate = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(variantDto.SKU))
            {
                variant.SKU = variantDto.SKU.Trim();
            }

            if (variantDto.ImageUrl != null)
            {
                variant.ImageUrl = string.IsNullOrWhiteSpace(variantDto.ImageUrl)
                    ? null
                    : variantDto.ImageUrl;
            }

            variant.Product.TotalStock = await _context.ProductVariants
                .Where(v => v.ProductId == variant.ProductId)
                .SumAsync(v => v.Stock);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductVariantAsync(int variantId)
        {
            var variant = await _context.ProductVariants.Include(v => v.Product).FirstOrDefaultAsync(v => v.VariantId == variantId);
            if (variant == null) return false;

            _context.ProductVariants.Remove(variant);
            variant.Product.TotalStock = await _context.ProductVariants.Where(v => v.ProductId == variant.ProductId && v.VariantId != variantId).SumAsync(v => v.Stock);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStockAsync(int variantId, int quantity)
        {
            return await UpdateVariantStockAsync(variantId, quantity, false);
        }

        private ProductDetailDTO MapToProductDetailDTO(Product product)
        {
            return new ProductDetailDTO
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Slug = product.Slug,
                ShortDescription = product.ShortDescription,
                Description = product.Description,
                BasePrice = product.BasePrice,
                SalePrice = product.SalePrice,
                CostPrice = product.CostPrice,
                SKU = product.SKU,
                TotalStock = product.TotalStock,
                ViewCount = product.ViewCount,
                TotalSold = product.TotalSold,
                IsFeatured = product.IsFeatured,
                IsNew = product.IsNew,
                IsBestSeller = product.IsBestSeller,
                IsActive = product.IsActive,
                CreatedDate = product.CreatedDate,
                MetaTitle = product.MetaTitle,
                MetaDescription = product.MetaDescription,
                MetaKeywords = product.MetaKeywords,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.CategoryName,
                BrandId = product.BrandId,
                BrandName = product.Brand?.BrandName,
                Images = product.ProductImages.OrderBy(i => i.DisplayOrder).Select(i => new ProductImageDTO
                {
                    ImageId = i.ImageId,
                    ImageUrl = i.ImageUrl,
                    AltText = i.AltText,
                    IsMain = i.IsMain,
                    DisplayOrder = i.DisplayOrder
                }).ToList(),
                Variants = product.ProductVariants.Select(v => new ProductVariantDTO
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
                }).ToList(),
                AverageRating = product.Reviews.Any() ? product.Reviews.Average(r => (double)r.Rating) : 0,
                TotalReviews = product.Reviews.Count
            };
        }

        private ProductCardDTO MapToProductCardDTO(Product p)
        {
            return new ProductCardDTO
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Slug = p.Slug,
                ShortDescription = p.ShortDescription,
                BasePrice = p.BasePrice,
                SalePrice = p.SalePrice,
                MainImageUrl = p.ProductImages.Where(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault() ?? 
                               p.ProductImages.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl).FirstOrDefault() ?? 
                               "/images/no-image.svg",
                IsFeatured = p.IsFeatured,
                IsNew = p.IsNew,
                IsBestSeller = p.IsBestSeller,
                TotalSold = p.TotalSold,
                AverageRating = p.Reviews.Where(r => r.IsApproved).Average(r => (double?)r.Rating) ?? 0,
                TotalReviews = p.Reviews.Count(r => r.IsApproved),
                AvailableSizes = p.ProductVariants.Where(v => v.IsActive).Select(v => v.Size).Distinct().ToList(),
                AvailableColors = p.ProductVariants.Where(v => v.IsActive).Select(v => v.Color).Distinct().ToList()
            };
        }
    }
}
