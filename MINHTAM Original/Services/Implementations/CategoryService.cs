using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Extensions;
using MINHTAM_Original.Utilities;

namespace MINHTAM_Original.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ApplicationDbContext context, ILogger<CategoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<CategoryDTO>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryName)
                .Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Slug = c.Slug,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    ParentCategoryId = c.ParentCategoryId,
                    ParentCategoryName = c.ParentCategory != null ? c.ParentCategory.CategoryName : null,
                    IsActive = c.IsActive,
                    DisplayOrder = c.DisplayOrder,
                    ProductCount = c.Products.Count(p => p.IsActive),
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<List<CategoryDTO>> GetActiveCategoriesAsync()
        {
            return await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryName)
                .Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Slug = c.Slug,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    ParentCategoryId = c.ParentCategoryId,
                    ParentCategoryName = c.ParentCategory != null ? c.ParentCategory.CategoryName : null,
                    IsActive = c.IsActive,
                    DisplayOrder = c.DisplayOrder,
                    ProductCount = c.Products.Count(p => p.IsActive),
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<CategoryDTO?> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _context.Categories
                .Where(c => c.CategoryId == categoryId)
                .Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Slug = c.Slug,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    ParentCategoryId = c.ParentCategoryId,
                    ParentCategoryName = c.ParentCategory != null ? c.ParentCategory.CategoryName : null,
                    IsActive = c.IsActive,
                    DisplayOrder = c.DisplayOrder,
                    ProductCount = c.Products.Count(p => p.IsActive),
                    CreatedDate = c.CreatedDate
                })
                .FirstOrDefaultAsync();

            return category;
        }

        public async Task<CategoryDTO?> GetCategoryBySlugAsync(string slug)
        {
            var category = await _context.Categories
                .Where(c => c.Slug == slug)
                .Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Slug = c.Slug,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    ParentCategoryId = c.ParentCategoryId,
                    ParentCategoryName = c.ParentCategory != null ? c.ParentCategory.CategoryName : null,
                    IsActive = c.IsActive,
                    DisplayOrder = c.DisplayOrder,
                    ProductCount = c.Products.Count(p => p.IsActive),
                    CreatedDate = c.CreatedDate
                })
                .FirstOrDefaultAsync();

            return category;
        }

        public async Task<int> CreateCategoryAsync(CategoryRequestDTO request)
        {
            var slug = !string.IsNullOrWhiteSpace(request.Slug)
                ? request.Slug.ToSlug()
                : request.CategoryName.ToSlug();

            var category = new Category
            {
                CategoryName = request.CategoryName,
                Slug = slug,
                Description = request.Description,
                ImageUrl = request.ImageUrl,
                ParentCategoryId = request.ParentCategoryId,
                IsActive = request.IsActive,
                DisplayOrder = request.DisplayOrder,
                CreatedDate = DateTime.Now
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return category.CategoryId;
        }

        public async Task<bool> UpdateCategoryAsync(CategoryRequestDTO request)
        {
            try
            {
                if (!request.CategoryId.HasValue) return false;

                var category = await _context.Categories.FindAsync(request.CategoryId.Value);
                if (category == null) return false;

                category.CategoryName = request.CategoryName;
                category.Slug = !string.IsNullOrWhiteSpace(request.Slug)
                    ? request.Slug.ToSlug()
                    : request.CategoryName.ToSlug();
                category.Description = request.Description;
                category.ImageUrl = request.ImageUrl ?? category.ImageUrl;
                category.ParentCategoryId = request.ParentCategoryId;
                category.IsActive = request.IsActive;
                category.DisplayOrder = request.DisplayOrder;
                category.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category {CategoryId}", request.CategoryId);
                return false;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            try
            {
                var category = await _context.Categories
                    .Include(c => c.Products)
                    .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

                if (category == null) return false;

                // Kiểm tra có sản phẩm không
                if (category.Products.Any())
                {
                    return false; // Không cho xóa nếu có sản phẩm
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category {CategoryId}", categoryId);
                return false;
            }
        }

        public async Task<bool> ToggleCategoryStatusAsync(int categoryId)
        {
            try
            {
                var category = await _context.Categories.FindAsync(categoryId);
                if (category == null) return false;

                category.IsActive = !category.IsActive;
                category.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling category status {CategoryId}", categoryId);
                return false;
            }
        }

        public async Task<List<CategoryDTO>> GetParentCategoriesAsync()
        {
            return await _context.Categories
                .Where(c => c.ParentCategoryId == null && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryName)
                .Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Slug = c.Slug,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    IsActive = c.IsActive,
                    DisplayOrder = c.DisplayOrder,
                    ProductCount = c.Products.Count(p => p.IsActive),
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<List<CategoryDTO>> GetSubCategoriesAsync(int parentId)
        {
            return await _context.Categories
                .Where(c => c.ParentCategoryId == parentId && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryName)
                .Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Slug = c.Slug,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    ParentCategoryId = c.ParentCategoryId,
                    IsActive = c.IsActive,
                    DisplayOrder = c.DisplayOrder,
                    ProductCount = c.Products.Count(p => p.IsActive),
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<Dictionary<int, int>> GetProductCountByCategoryAsync()
        {
            return await _context.Categories
                .Select(c => new { c.CategoryId, Count = c.Products.Count(p => p.IsActive) })
                .ToDictionaryAsync(x => x.CategoryId, x => x.Count);
        }
    }
}
