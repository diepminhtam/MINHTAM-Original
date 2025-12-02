using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities;
using MINHTAM_Original.Utilities.Extensions;

namespace MINHTAM_Original.Services.Implementations
{
    public class BrandService : IBrandService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BrandService> _logger;

        public BrandService(ApplicationDbContext context, ILogger<BrandService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<BrandDTO>> GetAllBrandsAsync()
        {
            return await _context.Brands
                .OrderBy(b => b.BrandName)
                .Select(b => new BrandDTO
                {
                    BrandId = b.BrandId,
                    BrandName = b.BrandName,
                    Slug = b.Slug,
                    Description = b.Description,
                    LogoUrl = b.LogoUrl,
                    IsActive = b.IsActive,
                    ProductCount = b.Products.Count(p => p.IsActive),
                    CreatedDate = b.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<List<BrandDTO>> GetActiveBrandsAsync()
        {
            return await _context.Brands
                .Where(b => b.IsActive)
                .OrderBy(b => b.BrandName)
                .Select(b => new BrandDTO
                {
                    BrandId = b.BrandId,
                    BrandName = b.BrandName,
                    Slug = b.Slug,
                    Description = b.Description,
                    LogoUrl = b.LogoUrl,
                    IsActive = b.IsActive,
                    ProductCount = b.Products.Count(p => p.IsActive),
                    CreatedDate = b.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<BrandDTO?> GetBrandByIdAsync(int brandId)
        {
            var brand = await _context.Brands
                .Where(b => b.BrandId == brandId)
                .Select(b => new BrandDTO
                {
                    BrandId = b.BrandId,
                    BrandName = b.BrandName,
                    Slug = b.Slug,
                    Description = b.Description,
                    LogoUrl = b.LogoUrl,
                    IsActive = b.IsActive,
                    ProductCount = b.Products.Count(p => p.IsActive)
                })
                .FirstOrDefaultAsync();

            return brand;
        }

        public async Task<BrandDTO?> GetBrandBySlugAsync(string slug)
        {
            var brand = await _context.Brands
                .Where(b => b.Slug == slug)
                .Select(b => new BrandDTO
                {
                    BrandId = b.BrandId,
                    BrandName = b.BrandName,
                    Slug = b.Slug,
                    Description = b.Description,
                    LogoUrl = b.LogoUrl,
                    IsActive = b.IsActive,
                    ProductCount = b.Products.Count(p => p.IsActive)
                })
                .FirstOrDefaultAsync();

            return brand;
        }

        public async Task<int> CreateBrandAsync(BrandRequestDTO request)
        {
            var slug = !string.IsNullOrWhiteSpace(request.Slug)
                ? request.Slug.ToSlug()
                : request.BrandName.ToSlug();

            var brand = new Brand
            {
                BrandName = request.BrandName,
                Slug = slug,
                Description = request.Description,
                LogoUrl = request.LogoUrl,
                IsActive = request.IsActive,
                CreatedDate = DateTime.Now
            };

            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();

            return brand.BrandId;
        }

        public async Task<bool> UpdateBrandAsync(BrandRequestDTO request)
        {
            try
            {
                if (!request.BrandId.HasValue) return false;

                var brand = await _context.Brands.FindAsync(request.BrandId.Value);
                if (brand == null) return false;

                var slug = !string.IsNullOrWhiteSpace(request.Slug)
                    ? request.Slug.ToSlug()
                    : request.BrandName.ToSlug();

                brand.BrandName = request.BrandName;
                brand.Slug = slug;
                brand.Description = request.Description;
                brand.LogoUrl = request.LogoUrl;
                brand.IsActive = request.IsActive;
                brand.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating brand {BrandId}", request.BrandId);
                return false;
            }
        }

        public async Task<bool> DeleteBrandAsync(int brandId)
        {
            try
            {
                var brand = await _context.Brands
                    .Include(b => b.Products)
                    .FirstOrDefaultAsync(b => b.BrandId == brandId);

                if (brand == null) return false;

                // Kiểm tra có sản phẩm không
                if (brand.Products.Any())
                {
                    return false; // Không cho xóa nếu có sản phẩm
                }

                _context.Brands.Remove(brand);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting brand {BrandId}", brandId);
                return false;
            }
        }

        public async Task<bool> ToggleBrandStatusAsync(int brandId)
        {
            try
            {
                var brand = await _context.Brands.FindAsync(brandId);
                if (brand == null) return false;

                brand.IsActive = !brand.IsActive;
                brand.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling brand status {BrandId}", brandId);
                return false;
            }
        }

        public async Task<Dictionary<int, int>> GetProductCountByBrandAsync()
        {
            return await _context.Brands
                .Select(b => new { b.BrandId, Count = b.Products.Count(p => p.IsActive) })
                .ToDictionaryAsync(x => x.BrandId, x => x.Count);
        }
    }
}
