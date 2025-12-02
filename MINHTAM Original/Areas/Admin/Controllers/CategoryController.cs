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
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<CategoryController> _logger;
        private const string CategoryImageFolder = "categories";

        public CategoryController(
            ICategoryService categoryService,
            IFileUploadService fileUploadService,
            ILogger<CategoryController> logger)
        {
            _categoryService = categoryService;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 20, string searchTerm = "", int? parentId = null, bool? isActive = null)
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

            if (parentId.HasValue)
            {
                allCategories = parentId.Value == 0
                    ? allCategories.Where(c => c.ParentCategoryId == null).ToList()
                    : allCategories.Where(c => c.ParentCategoryId == parentId.Value).ToList();
            }

            if (isActive.HasValue)
            {
                allCategories = allCategories.Where(c => c.IsActive == isActive.Value).ToList();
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
            ViewBag.ParentId = parentId;
            ViewBag.IsActive = isActive;
            ViewBag.ParentCategories = await _categoryService.GetParentCategoriesAsync();
            return View(pagedResult);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateParentCategoriesAsync();
            return View(new CategoryRequestDTO
            {
                IsActive = true,
                DisplayOrder = 0
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryRequestDTO model, IFormFile? imageFile)
        {
            var isAjax = IsAjaxRequest();
            if (!ModelState.IsValid)
            {
                if (isAjax)
                {
                    return Json(new { success = false, message = GetFirstModelError() });
                }

                await PopulateParentCategoriesAsync();
                return View(model);
            }

            string? uploadedImageUrl = null;

            try
            {
                if (imageFile != null)
                {
                    if (!_fileUploadService.ValidateFile(imageFile))
                    {
                        var invalidMessage = "Hình ảnh không hợp lệ. Chỉ chấp nhận file ảnh dưới 5MB.";
                        if (isAjax)
                        {
                            return Json(new { success = false, message = invalidMessage });
                        }

                        ModelState.AddModelError(nameof(model.ImageUrl), invalidMessage);
                        await PopulateParentCategoriesAsync();
                        return View(model);
                    }

                    uploadedImageUrl = await _fileUploadService.UploadImageAsync(imageFile, CategoryImageFolder);
                    if (string.IsNullOrEmpty(uploadedImageUrl))
                    {
                        var uploadError = "Không thể tải hình ảnh lên. Vui lòng thử lại.";
                        if (isAjax)
                        {
                            return Json(new { success = false, message = uploadError });
                        }

                        ModelState.AddModelError(nameof(model.ImageUrl), uploadError);
                        await PopulateParentCategoriesAsync();
                        return View(model);
                    }

                    model.ImageUrl = uploadedImageUrl;
                }

                var result = await _categoryService.CreateCategoryAsync(model);

                if (result > 0)
                {
                    if (isAjax)
                    {
                        return Json(new { success = true, message = "Tạo danh mục thành công" });
                    }

                    TempData["SuccessMessage"] = "Tạo danh mục thành công";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(uploadedImageUrl))
                {
                    await _fileUploadService.DeleteFileAsync(uploadedImageUrl);
                }

                if (isAjax)
                {
                    return Json(new { success = false, message = "Không thể tạo danh mục" });
                }

                ModelState.AddModelError(string.Empty, "Không thể tạo danh mục");
                await PopulateParentCategoriesAsync();
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");

                if (!string.IsNullOrEmpty(uploadedImageUrl))
                {
                    await _fileUploadService.DeleteFileAsync(uploadedImageUrl);
                }

                if (isAjax)
                {
                    return Json(new { success = false, message = "Có lỗi khi tạo danh mục" });
                }

                ModelState.AddModelError(string.Empty, "Có lỗi khi tạo danh mục");
                await PopulateParentCategoriesAsync();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            
            if (category == null)
            {
                return NotFound();
            }

            await PopulateParentCategoriesAsync(id);
            var model = new CategoryRequestDTO
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Slug = category.Slug,
                Description = category.Description,
                ParentCategoryId = category.ParentCategoryId,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive,
                ImageUrl = category.ImageUrl
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return Json(new
            {
                category.CategoryId,
                category.CategoryName,
                category.Slug,
                category.Description,
                category.ImageUrl,
                category.ParentCategoryId,
                category.IsActive,
                category.DisplayOrder
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetParentCategories(int? excludeId = null)
        {
            var categories = await _categoryService.GetAllCategoriesAsync();

            if (excludeId.HasValue)
            {
                categories = categories.Where(c => c.CategoryId != excludeId.Value).ToList();
            }

            var result = categories
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryName)
                .Select(c => new { c.CategoryId, c.CategoryName });

            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryRequestDTO model, IFormFile? imageFile)
        {
            if (id != model.CategoryId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await PopulateParentCategoriesAsync(id);
                return View(model);
            }

            try
            {
                var existingCategory = await _categoryService.GetCategoryByIdAsync(id);
                if (existingCategory == null)
                {
                    return NotFound();
                }

                string? newImageUrl = null;

                if (imageFile != null)
                {
                    if (!_fileUploadService.ValidateFile(imageFile))
                    {
                        ModelState.AddModelError(nameof(model.ImageUrl), "Hình ảnh không hợp lệ. Chỉ chấp nhận file ảnh dưới 5MB.");
                        await PopulateParentCategoriesAsync(id);
                        return View(model);
                    }

                    newImageUrl = await _fileUploadService.UploadImageAsync(imageFile, CategoryImageFolder);
                    if (string.IsNullOrEmpty(newImageUrl))
                    {
                        ModelState.AddModelError(nameof(model.ImageUrl), "Không thể tải hình ảnh lên. Vui lòng thử lại.");
                        await PopulateParentCategoriesAsync(id);
                        return View(model);
                    }

                    model.ImageUrl = newImageUrl;
                }
                else
                {
                    model.ImageUrl = existingCategory.ImageUrl;
                }

                var result = await _categoryService.UpdateCategoryAsync(model);

                if (result)
                {
                    if (!string.IsNullOrEmpty(newImageUrl) && !string.IsNullOrWhiteSpace(existingCategory.ImageUrl))
                    {
                        await _fileUploadService.DeleteFileAsync(existingCategory.ImageUrl);
                    }

                    TempData["SuccessMessage"] = "Cập nhật danh mục thành công";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(newImageUrl))
                {
                    await _fileUploadService.DeleteFileAsync(newImageUrl);
                }

                ModelState.AddModelError(string.Empty, "Không thể cập nhật danh mục");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category {CategoryId}", id);
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật danh mục");
            }

            await PopulateParentCategoriesAsync(id);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CategoryRequestDTO model, IFormFile? imageFile)
        {
            if (!model.CategoryId.HasValue)
            {
                return Json(new { success = false, message = "Không xác định được danh mục" });
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = GetFirstModelError() });
            }

            var existingCategory = await _categoryService.GetCategoryByIdAsync(model.CategoryId.Value);
            if (existingCategory == null)
            {
                return Json(new { success = false, message = "Danh mục không tồn tại" });
            }

            string? newImageUrl = null;

            try
            {
                if (imageFile != null)
                {
                    if (!_fileUploadService.ValidateFile(imageFile))
                    {
                        return Json(new { success = false, message = "Hình ảnh không hợp lệ. Chỉ chấp nhận file ảnh dưới 5MB." });
                    }

                    newImageUrl = await _fileUploadService.UploadImageAsync(imageFile, CategoryImageFolder);
                    if (string.IsNullOrEmpty(newImageUrl))
                    {
                        return Json(new { success = false, message = "Không thể tải hình ảnh lên. Vui lòng thử lại." });
                    }

                    model.ImageUrl = newImageUrl;
                }
                else
                {
                    model.ImageUrl = existingCategory.ImageUrl;
                }

                var result = await _categoryService.UpdateCategoryAsync(model);

                if (result)
                {
                    if (!string.IsNullOrEmpty(newImageUrl) && !string.IsNullOrWhiteSpace(existingCategory.ImageUrl))
                    {
                        await _fileUploadService.DeleteFileAsync(existingCategory.ImageUrl);
                    }

                    return Json(new { success = true, message = "Cập nhật danh mục thành công" });
                }

                if (!string.IsNullOrEmpty(newImageUrl))
                {
                    await _fileUploadService.DeleteFileAsync(newImageUrl);
                }

                return Json(new { success = false, message = "Không thể cập nhật danh mục" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category {CategoryId}", model.CategoryId);

                if (!string.IsNullOrEmpty(newImageUrl))
                {
                    await _fileUploadService.DeleteFileAsync(newImageUrl);
                }

                return Json(new { success = false, message = "Có lỗi khi cập nhật danh mục" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existingCategory = await _categoryService.GetCategoryByIdAsync(id);
                if (existingCategory == null)
                {
                    return Json(new { success = false, message = "Danh mục không tồn tại" });
                }

                var result = await _categoryService.DeleteCategoryAsync(id);

                if (result)
                {
                    if (!string.IsNullOrWhiteSpace(existingCategory.ImageUrl))
                    {
                        await _fileUploadService.DeleteFileAsync(existingCategory.ImageUrl);
                    }

                    return Json(new { success = true, message = "Xóa danh mục thành công" });
                }

                return Json(new { success = false, message = "Không thể xóa danh mục (có thể đang chứa sản phẩm)" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category {CategoryId}", id);
                return Json(new { success = false, message = "Có lỗi khi xóa danh mục" });
            }
        }

        private string GetFirstModelError()
        {
            var error = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault();
            return error?.ErrorMessage ?? "Dữ liệu không hợp lệ";
        }

        private async Task PopulateParentCategoriesAsync(int? excludeId = null)
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            if (excludeId.HasValue)
            {
                categories = categories.Where(c => c.CategoryId != excludeId.Value).ToList();
            }
            ViewBag.ParentCategories = categories;
        }

        private bool IsAjaxRequest()
        {
            if (Request.Headers.TryGetValue("X-Requested-With", out var headerValue))
            {
                return string.Equals(headerValue, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }
    }
}
