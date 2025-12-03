using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.ViewModels.Contact;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Constants;
using System.Security.Claims;

namespace MINHTAM_Original.Controllers
{
    public class ContactController : Controller
    {
        private readonly ILogger<ContactController> _logger;
        private readonly IContactService _contactService;
        private readonly ISettingService _settingService;

        public ContactController(
            ILogger<ContactController> logger,
            IContactService contactService,
            ISettingService settingService)
        {
            _logger = logger;
            _contactService = contactService;
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new ContactFormViewModel();
            var isAuthenticated = User.Identity?.IsAuthenticated == true;

            if (isAuthenticated)
            {
                model.FullName = User.Identity?.Name ?? string.Empty;
                model.Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
                model.Phone = User.FindFirstValue(ClaimTypes.MobilePhone);
            }

            if (TempData.TryGetValue("ContactSuccess", out var successMessage))
            {
                ViewBag.SuccessMessage = successMessage?.ToString();
                ViewBag.ThreadCode = TempData["ContactThreadCode"]?.ToString();
            }

            if (TempData.TryGetValue("ContactError", out var errorMessage))
            {
                ViewBag.ErrorMessage = errorMessage?.ToString();
            }

            ViewBag.CanViewHistory = isAuthenticated;

            await LoadSupportInfoAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSupportInfoAsync();
                return View("Index", model);
            }

            try
            {
                var request = new CreateContactRequestDTO
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    Subject = model.Subject,
                    Message = model.Message,
                    UserId = GetCurrentUserId()
                };

                var thread = await _contactService.CreateThreadAsync(request);

                TempData["ContactSuccess"] = "Cảm ơn bạn đã liên hệ! Chúng tôi sẽ phản hồi sớm nhất có thể.";
                TempData["ContactThreadCode"] = thread.ThreadCode;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting contact message");
                TempData["ContactError"] = "Đã xảy ra lỗi. Vui lòng thử lại sau.";
                await LoadSupportInfoAsync();
                return View("Index", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Conversation(string? code, string? email)
        {
            var model = new ContactConversationViewModel
            {
                ThreadCode = code?.Trim() ?? string.Empty,
                Email = email?.Trim() ?? string.Empty
            };

            if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(email))
            {
                var detail = await _contactService.GetThreadDetailByCodeAsync(model.ThreadCode, model.Email);
                if (detail == null)
                {
                    ModelState.AddModelError(string.Empty, "Không tìm thấy yêu cầu phù hợp.");
                }
                else
                {
                    model.ThreadDetail = detail;
                    await _contactService.MarkMessagesAsReadAsync(detail.Thread.ContactThreadId, ContactSenderType.Customer);
                }
            }

            return View("Conversation", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Conversation(ContactConversationViewModel model)
        {
            var hasLookupInfo = !string.IsNullOrWhiteSpace(model.ThreadCode) && !string.IsNullOrWhiteSpace(model.Email);
            ContactThreadDetailDTO? detail = null;

            if (hasLookupInfo)
            {
                detail = await _contactService.GetThreadDetailByCodeAsync(model.ThreadCode.Trim(), model.Email.Trim());
            }

            if (detail == null)
            {
                ModelState.AddModelError(string.Empty, "Không tìm thấy yêu cầu phù hợp.");
            }

            if (!ModelState.IsValid)
            {
                if (detail != null)
                {
                    model.ThreadDetail = detail;
                }
                return View("Conversation", model);
            }

            await _contactService.AddMessageAsync(new ContactMessageRequestDTO
            {
                ContactThreadId = detail!.Thread.ContactThreadId,
                Message = model.Message,
                SenderType = ContactSenderType.Customer,
                UserId = GetCurrentUserId()
            });

            await _contactService.MarkMessagesAsReadAsync(detail.Thread.ContactThreadId, ContactSenderType.Customer);

            var refreshedDetail = await _contactService.GetThreadDetailByCodeAsync(model.ThreadCode.Trim(), model.Email.Trim()) ?? detail;

            var refreshedModel = new ContactConversationViewModel
            {
                ThreadDetail = refreshedDetail,
                ThreadCode = model.ThreadCode.Trim(),
                Email = model.Email.Trim()
            };

            ViewBag.ConversationSuccess = "Đã gửi tin nhắn đến đội ngũ CSKH";
            return View("Conversation", refreshedModel);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> History()
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
            var threads = await _contactService.GetThreadsForUserAsync(email, GetCurrentUserId());

            var model = new ContactHistoryViewModel
            {
                CustomerName = User.Identity?.Name ?? email,
                Email = email,
                Threads = threads
            };

            return View(model);
        }

        private int? GetCurrentUserId()
        {
            var identifier = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(identifier, out var userId) ? userId : null;
        }

        private async Task LoadSupportInfoAsync()
        {
            var settings = await _settingService.GetValuesAsync(new[]
            {
                SettingKeys.ShopName,
                SettingKeys.SupportEmail,
                SettingKeys.SupportHotline,
                SettingKeys.SupportAddress
            });

            ViewBag.ShopName = settings.TryGetValue(SettingKeys.ShopName, out var shopName)
                ? shopName
                : "MINHTAM Original";
            ViewBag.SupportEmail = settings.TryGetValue(SettingKeys.SupportEmail, out var email)
                ? email
                : "contact@minhtam.com";
            ViewBag.SupportHotline = settings.TryGetValue(SettingKeys.SupportHotline, out var hotline)
                ? hotline
                : "0123 456 789";
            ViewBag.SupportAddress = settings.TryGetValue(SettingKeys.SupportAddress, out var address)
                ? address
                : "123 Đường ABC, Quận 1, TP.HCM";
        }
    }
}
