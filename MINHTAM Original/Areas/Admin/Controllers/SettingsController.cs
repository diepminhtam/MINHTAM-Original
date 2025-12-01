using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Utilities.Authorization;
using System.Linq;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminOnly]
    public class SettingsController : Controller
    {
        private readonly ILogger<SettingsController> _logger;

        public SettingsController(ILogger<SettingsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult General()
        {
            // TODO: Load general settings from database
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> General(Dictionary<string, string> settings)
        {
            try
            {
                // TODO: Save general settings to database
                TempData["SuccessMessage"] = "Cập nhật cấu hình chung thành công";
                return RedirectToAction(nameof(General));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating general settings");
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật cấu hình");
                return View(settings);
            }
        }

        [HttpGet]
        public IActionResult Payment()
        {
            // TODO: Load payment settings
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Payment(Dictionary<string, string> settings)
        {
            try
            {
                // TODO: Save payment settings
                TempData["SuccessMessage"] = "Cập nhật cấu hình thanh toán thành công";
                return RedirectToAction(nameof(Payment));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment settings");
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật cấu hình");
                return View(settings);
            }
        }

        [HttpGet]
        public IActionResult Email()
        {
            // TODO: Load email settings
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Email(Dictionary<string, string> settings)
        {
            try
            {
                // TODO: Save email settings
                TempData["SuccessMessage"] = "Cập nhật cấu hình email thành công";
                return RedirectToAction(nameof(Email));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating email settings");
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật cấu hình");
                return View(settings);
            }
        }

        [HttpGet]
        public IActionResult Shipping()
        {
            // TODO: Load shipping settings
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Shipping(Dictionary<string, string> settings)
        {
            try
            {
                // TODO: Save shipping settings
                TempData["SuccessMessage"] = "Cập nhật cấu hình vận chuyển thành công";
                return RedirectToAction(nameof(Shipping));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating shipping settings");
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật cấu hình");
                return View(settings);
            }
        }

        [HttpGet]
        public IActionResult SEO()
        {
            // TODO: Load SEO settings
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SEO(Dictionary<string, string> settings)
        {
            try
            {
                // TODO: Save SEO settings
                TempData["SuccessMessage"] = "Cập nhật cấu hình SEO thành công";
                return RedirectToAction(nameof(SEO));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating SEO settings");
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật cấu hình");
                return View(settings);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([FromForm] string? formId)
        {
            try
            {
                var collectedValues = Request.Form
                    .Where(kvp => !string.Equals(kvp.Key, "__RequestVerificationToken", StringComparison.OrdinalIgnoreCase)
                               && !string.Equals(kvp.Key, "FormId", StringComparison.OrdinalIgnoreCase))
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToString());

                // TODO: Persist collectedValues (and Request.Form.Files) based on formId
                await Task.CompletedTask;

                return Json(new
                {
                    success = true,
                    message = "Đã lưu cài đặt thành công",
                    formId = formId ?? string.Empty
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving settings for form {FormId}", formId);
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return Json(new { success = false, message = "Có lỗi khi lưu cài đặt" });
            }
        }
    }
}
