using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [StaffOrAdmin]
    public class BrandController : Controller
    {
        private readonly IBrandService _brandService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<BrandController> _logger;
        private const string BrandLogoFolder = "brands";

        public BrandController(
            IBrandService brandService,
            IFileUploadService fileUploadService,
            ILogger<BrandController> logger)
        {
            _brandService = brandService;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery(Name = "page")] int pageNumber = 1, int pageSize = 20, string search = "", bool? isActive = null)
        {
            var allBrands = await _brandService.GetAllBrandsAsync();
            
            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(search))
            {
                allBrands = allBrands
                    .Where(b => b.BrandName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                               (b.Description != null && b.Description.Contains(search, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            if (isActive.HasValue)
            {
                allBrands = allBrands
                    .Where(b => b.IsActive == isActive.Value)
                    .ToList();
            }
            
            // Apply pagination
            var totalItems = allBrands.Count;
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var pagedBrands = allBrands
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            
            var pagedResult = new PagedResultDTO<BrandDTO>
            {
                Items = pagedBrands,
                TotalItems = totalItems,
                CurrentPage = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
            
            ViewBag.SearchTerm = search;
            ViewBag.IsActive = isActive;
            return View(pagedResult);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new BrandRequestDTO
            {
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BrandRequestDTO model, IFormFile? logoFile)
        {
            var isAjax = IsAjaxRequest();
            if (!ModelState.IsValid)
            {
                if (isAjax)
                {
                    return Json(new { success = false, message = GetFirstModelError() });
                }

                return View(model);
            }

            string? uploadedLogoUrl = null;

            try
            {
                if (logoFile != null)
                {
                    if (!_fileUploadService.ValidateFile(logoFile))
                    {
                        var invalidMessage = "Hình ảnh không hợp lệ. Chỉ chấp nhận file ảnh dưới 5MB.";
                        if (isAjax)
                        {
                            return Json(new { success = false, message = invalidMessage });
                        }

                        ModelState.AddModelError(nameof(model.LogoUrl), invalidMessage);
                        return View(model);
                    }

                    uploadedLogoUrl = await _fileUploadService.UploadImageAsync(logoFile, BrandLogoFolder);
                    if (string.IsNullOrEmpty(uploadedLogoUrl))
                    {
                        var uploadError = "Không thể tải hình ảnh lên. Vui lòng thử lại.";
                        if (isAjax)
                        {
                            return Json(new { success = false, message = uploadError });
                        }

                        ModelState.AddModelError(nameof(model.LogoUrl), uploadError);
                        return View(model);
                    }

                    model.LogoUrl = uploadedLogoUrl;
                }

                var result = await _brandService.CreateBrandAsync(model);

                if (result > 0)
                {
                    if (isAjax)
                    {
                        return Json(new { success = true, message = "Tạo thương hiệu thành công" });
                    }

                    TempData["SuccessMessage"] = "Tạo thương hiệu thành công";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(uploadedLogoUrl))
                {
                    await _fileUploadService.DeleteFileAsync(uploadedLogoUrl);
                }

                if (isAjax)
                {
                    return Json(new { success = false, message = "Không thể tạo thương hiệu" });
                }

                ModelState.AddModelError(string.Empty, "Không thể tạo thương hiệu");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating brand");
                if (!string.IsNullOrEmpty(uploadedLogoUrl))
                {
                    await _fileUploadService.DeleteFileAsync(uploadedLogoUrl);
                }

                if (isAjax)
                {
                    return Json(new { success = false, message = "Có lỗi khi tạo thương hiệu" });
                }

                ModelState.AddModelError(string.Empty, "Có lỗi khi tạo thương hiệu");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var brand = await _brandService.GetBrandByIdAsync(id);
            
            if (brand == null)
            {
                return NotFound();
            }

            var model = new BrandRequestDTO
            {
                BrandId = brand.BrandId,
                BrandName = brand.BrandName,
                Slug = brand.Slug,
                Description = brand.Description,
                LogoUrl = brand.LogoUrl,
                IsActive = brand.IsActive
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var brand = await _brandService.GetBrandByIdAsync(id);

            if (brand == null)
            {
                return NotFound();
            }

            return Json(new
            {
                brand.BrandId,
                brand.BrandName,
                brand.Slug,
                brand.Description,
                brand.LogoUrl,
                brand.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BrandRequestDTO model, IFormFile? logoFile)
        {
            if (id != model.BrandId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var existingBrand = await _brandService.GetBrandByIdAsync(id);
                if (existingBrand == null)
                {
                    return NotFound();
                }

                string? newLogoUrl = null;

                if (logoFile != null)
                {
                    if (!_fileUploadService.ValidateFile(logoFile))
                    {
                        ModelState.AddModelError(nameof(model.LogoUrl), "Hình ảnh không hợp lệ. Chỉ chấp nhận file ảnh dưới 5MB.");
                        return View(model);
                    }

                    newLogoUrl = await _fileUploadService.UploadImageAsync(logoFile, BrandLogoFolder);
                    if (string.IsNullOrEmpty(newLogoUrl))
                    {
                        ModelState.AddModelError(nameof(model.LogoUrl), "Không thể tải hình ảnh lên. Vui lòng thử lại.");
                        return View(model);
                    }

                    model.LogoUrl = newLogoUrl;
                }
                else
                {
                    model.LogoUrl = existingBrand.LogoUrl;
                }

                var result = await _brandService.UpdateBrandAsync(model);

                if (result)
                {
                    if (!string.IsNullOrEmpty(newLogoUrl) && !string.IsNullOrWhiteSpace(existingBrand.LogoUrl))
                    {
                        await _fileUploadService.DeleteFileAsync(existingBrand.LogoUrl);
                    }

                    TempData["SuccessMessage"] = "Cập nhật thương hiệu thành công";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(newLogoUrl))
                {
                    await _fileUploadService.DeleteFileAsync(newLogoUrl);
                }

                ModelState.AddModelError(string.Empty, "Không thể cập nhật thương hiệu");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating brand {BrandId}", id);
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật thương hiệu");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(BrandRequestDTO model, IFormFile? logoFile)
        {
            if (!model.BrandId.HasValue)
            {
                return Json(new { success = false, message = "Không xác định được thương hiệu" });
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = GetFirstModelError() });
            }

            var existingBrand = await _brandService.GetBrandByIdAsync(model.BrandId.Value);
            if (existingBrand == null)
            {
                return Json(new { success = false, message = "Thương hiệu không tồn tại" });
            }

            string? newLogoUrl = null;

            try
            {
                if (logoFile != null)
                {
                    if (!_fileUploadService.ValidateFile(logoFile))
                    {
                        return Json(new { success = false, message = "Hình ảnh không hợp lệ. Chỉ chấp nhận file ảnh dưới 5MB." });
                    }

                    newLogoUrl = await _fileUploadService.UploadImageAsync(logoFile, BrandLogoFolder);
                    if (string.IsNullOrEmpty(newLogoUrl))
                    {
                        return Json(new { success = false, message = "Không thể tải hình ảnh lên. Vui lòng thử lại." });
                    }

                    model.LogoUrl = newLogoUrl;
                }
                else
                {
                    model.LogoUrl = existingBrand.LogoUrl;
                }

                var result = await _brandService.UpdateBrandAsync(model);

                if (result)
                {
                    if (!string.IsNullOrEmpty(newLogoUrl) && !string.IsNullOrWhiteSpace(existingBrand.LogoUrl))
                    {
                        await _fileUploadService.DeleteFileAsync(existingBrand.LogoUrl);
                    }

                    return Json(new { success = true, message = "Cập nhật thương hiệu thành công" });
                }

                if (!string.IsNullOrEmpty(newLogoUrl))
                {
                    await _fileUploadService.DeleteFileAsync(newLogoUrl);
                }

                return Json(new { success = false, message = "Không thể cập nhật thương hiệu" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating brand {BrandId}", model.BrandId);

                if (!string.IsNullOrEmpty(newLogoUrl))
                {
                    await _fileUploadService.DeleteFileAsync(newLogoUrl);
                }

                return Json(new { success = false, message = "Có lỗi khi cập nhật thương hiệu" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existingBrand = await _brandService.GetBrandByIdAsync(id);
                var result = await _brandService.DeleteBrandAsync(id);

                if (result)
                {
                    if (!string.IsNullOrWhiteSpace(existingBrand?.LogoUrl))
                    {
                        await _fileUploadService.DeleteFileAsync(existingBrand.LogoUrl);
                    }

                    return Json(new { success = true, message = "Xóa thương hiệu thành công" });
                }

                return Json(new { success = false, message = "Không thể xóa thương hiệu" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting brand {BrandId}", id);
                return Json(new { success = false, message = "Có lỗi khi xóa thương hiệu" });
            }
        }

        private bool IsAjaxRequest()
        {
            return string.Equals(Request?.Headers?["X-Requested-With"].ToString(), "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
        }

        private string GetFirstModelError()
        {
            return ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Dữ liệu không hợp lệ" : e.ErrorMessage)
                .FirstOrDefault() ?? "Dữ liệu không hợp lệ";
        }
    }
}
