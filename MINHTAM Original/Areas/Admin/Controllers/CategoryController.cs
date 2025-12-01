using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [StaffOrAdmin]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(
            ICategoryService categoryService,
            ILogger<CategoryController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 20, string searchTerm = "")
        {
            var allCategories = await _categoryService.GetAllCategoriesAsync();
            
            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                allCategories = allCategories
                    .Where(c => c.CategoryName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                               (c.Description != null && c.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }
            
            // Apply pagination
            var totalItems = allCategories.Count;
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var pagedCategories = allCategories
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            
            var pagedResult = new PagedResultDTO<CategoryDTO>
            {
                Items = pagedCategories,
                TotalItems = totalItems,
                CurrentPage = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
            
            ViewBag.SearchTerm = searchTerm;
            return View(pagedResult);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryRequestDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _categoryService.CreateCategoryAsync(model);

                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Tạo danh mục thành công";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Không thể tạo danh mục");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                ModelState.AddModelError(string.Empty, "Có lỗi khi tạo danh mục");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryRequestDTO model)
        {
            if (id != model.CategoryId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _categoryService.UpdateCategoryAsync(model);

                if (result)
                {
                    TempData["SuccessMessage"] = "Cập nhật danh mục thành công";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Không thể cập nhật danh mục");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category {CategoryId}", id);
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật danh mục");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _categoryService.DeleteCategoryAsync(id);

                if (result)
                {
                    return Json(new { success = true, message = "Xóa danh mục thành công" });
                }

                return Json(new { success = false, message = "Không thể xóa danh mục" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category {CategoryId}", id);
                return Json(new { success = false, message = "Có lỗi khi xóa danh mục" });
            }
        }
    }
}
