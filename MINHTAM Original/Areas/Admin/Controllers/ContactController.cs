using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Models.ViewModels.Contact;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;
using System.Security.Claims;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [StaffOrAdmin]
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;
        private readonly ILogger<ContactController> _logger;

        public ContactController(IContactService contactService, ILogger<ContactController> logger)
        {
            _contactService = contactService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(ContactThreadFilterDTO filter)
        {
            var threads = await _contactService.GetThreadsAsync(filter);
            ViewBag.StatusOptions = Enum.GetValues(typeof(ContactStatus));
            ViewBag.Filter = filter;
            return View(threads);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var detail = await _contactService.GetThreadDetailAsync(id);

            if (detail == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy yêu cầu liên hệ";
                return RedirectToAction(nameof(Index));
            }

            await _contactService.MarkMessagesAsReadAsync(id, ContactSenderType.Admin);

            ViewBag.StatusOptions = Enum.GetValues(typeof(ContactStatus));
            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(AdminContactReplyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Nội dung phản hồi không được để trống";
                return RedirectToAction(nameof(Details), new { id = model.ContactThreadId });
            }

            try
            {
                var request = new ContactMessageRequestDTO
                {
                    ContactThreadId = model.ContactThreadId,
                    Message = model.Message,
                    SenderType = ContactSenderType.Admin,
                    UserId = GetCurrentUserId()
                };

                var message = await _contactService.AddMessageAsync(request);

                if (message == null)
                {
                    TempData["ErrorMessage"] = "Không thể gửi phản hồi. Vui lòng thử lại";
                }
                else
                {
                    TempData["SuccessMessage"] = "Đã gửi phản hồi tới khách hàng";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to reply contact thread {ThreadId}", model.ContactThreadId);
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi gửi phản hồi";
            }

            return RedirectToAction(nameof(Details), new { id = model.ContactThreadId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ContactStatus status)
        {
            var result = await _contactService.UpdateStatusAsync(id, status, GetCurrentUserId());

            TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                ? "Đã cập nhật trạng thái yêu cầu"
                : "Không thể cập nhật trạng thái";

            return RedirectToAction(nameof(Details), new { id });
        }

        private int? GetCurrentUserId()
        {
            var identifier = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(identifier, out var userId) ? userId : null;
        }
    }
}
