using Microsoft.AspNetCore.Authorization;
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
        private readonly ILogger<BrandController> _logger;

        public BrandController(
            IBrandService brandService,
            ILogger<BrandController> logger)
        {
            _brandService = brandService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 20, string searchTerm = "")
        {
            var allBrands = await _brandService.GetAllBrandsAsync();
            
            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                allBrands = allBrands
                    .Where(b => b.BrandName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                               (b.Description != null && b.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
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
        public async Task<IActionResult> Create(BrandRequestDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _brandService.CreateBrandAsync(model);

                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Tạo thương hiệu thành công";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Không thể tạo thương hiệu");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating brand");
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

            return View(brand);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BrandRequestDTO model)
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
                var result = await _brandService.UpdateBrandAsync(model);

                if (result)
                {
                    TempData["SuccessMessage"] = "Cập nhật thương hiệu thành công";
                    return RedirectToAction(nameof(Index));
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
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _brandService.DeleteBrandAsync(id);

                if (result)
                {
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
    }
}
