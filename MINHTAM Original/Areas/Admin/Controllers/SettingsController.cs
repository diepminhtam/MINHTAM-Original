using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.ViewModels.Settings;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;
using MINHTAM_Original.Utilities.Constants;
using System.Linq;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminOnly]
    public class SettingsController : Controller
    {
        private readonly ILogger<SettingsController> _logger;
        private readonly ISettingService _settingService;

        public SettingsController(ILogger<SettingsController> logger, ISettingService settingService)
        {
            _logger = logger;
            _settingService = settingService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> General()
        {
            var keys = new[]
            {
                SettingKeys.ShopName,
                SettingKeys.ShopTagline,
                SettingKeys.SupportEmail,
                SettingKeys.SupportHotline,
                SettingKeys.SupportAddress
            };

            var values = await _settingService.GetValuesAsync(keys);

            var model = new GeneralSettingsViewModel
            {
                ShopName = !string.IsNullOrWhiteSpace(values.GetValueOrDefault(SettingKeys.ShopName))
                    ? values[SettingKeys.ShopName]
                    : "MINHTAM Original",
                ShopTagline = values.GetValueOrDefault(SettingKeys.ShopTagline),
                SupportEmail = values.GetValueOrDefault(SettingKeys.SupportEmail),
                SupportHotline = values.GetValueOrDefault(SettingKeys.SupportHotline),
                SupportAddress = values.GetValueOrDefault(SettingKeys.SupportAddress)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> General(GeneralSettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var payload = new Dictionary<string, string>
                {
                    [SettingKeys.ShopName] = model.ShopName.Trim(),
                    [SettingKeys.ShopTagline] = model.ShopTagline?.Trim() ?? string.Empty,
                    [SettingKeys.SupportEmail] = model.SupportEmail?.Trim() ?? string.Empty,
                    [SettingKeys.SupportHotline] = model.SupportHotline?.Trim() ?? string.Empty,
                    [SettingKeys.SupportAddress] = model.SupportAddress?.Trim() ?? string.Empty
                };

                var updateResult = await _settingService.UpsertAsync(payload, "General settings");

                if (updateResult)
                {
                    TempData["SuccessMessage"] = "Cập nhật cấu hình chung thành công";
                    return RedirectToAction(nameof(General));
                }

                ModelState.AddModelError(string.Empty, "Không thể cập nhật cài đặt. Vui lòng thử lại.");
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating general settings");
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật cấu hình");
                return View(model);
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
