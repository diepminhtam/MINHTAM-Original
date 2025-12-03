using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace MINHTAM_Original.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IProfileService _profileService;
        private readonly ISettingService _settingService;
        private readonly ILogger<CheckoutController> _logger;

        public CheckoutController(
            ICartService cartService,
            IOrderService orderService,
            IProfileService profileService,
            ISettingService settingService,
            ILogger<CheckoutController> logger)
        {
            _cartService = cartService;
            _orderService = orderService;
            _profileService = profileService;
            _settingService = settingService;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        private async Task<(int pointsPerAmount, decimal pointRedeemValue)> GetLoyaltySettingsAsync()
        {
            var settings = await _settingService.GetValuesAsync(new[] { "PointsPerAmount", "PointRedeemValue" });

            settings.TryGetValue("PointsPerAmount", out var pointsPerAmountRaw);
            settings.TryGetValue("PointRedeemValue", out var pointRedeemValueRaw);

            if (!int.TryParse(pointsPerAmountRaw, out var pointsPerAmount) || pointsPerAmount <= 0)
            {
                pointsPerAmount = 10000;
            }

            if (!decimal.TryParse(pointRedeemValueRaw, out var pointRedeemValue) || pointRedeemValue <= 0)
            {
                pointRedeemValue = 1000;
            }

            return (pointsPerAmount, pointRedeemValue);
        }

        private static int CalculateEarnedPoints(decimal totalAmount, int pointsPerAmount)
        {
            if (pointsPerAmount <= 0 || totalAmount <= 0)
            {
                return 0;
            }

            return (int)Math.Floor(totalAmount / pointsPerAmount);
        }

        private static (int appliedPoints, decimal discountAmount) CalculateLoyaltyRedemption(
            int requestedPoints,
            int availablePoints,
            decimal redeemValue,
            decimal baseAmount)
        {
            if (requestedPoints <= 0 || availablePoints <= 0 || redeemValue <= 0 || baseAmount <= 0)
            {
                return (0, 0);
            }

            var usablePoints = Math.Min(requestedPoints, availablePoints);
            var discount = usablePoints * redeemValue;

            if (discount > baseAmount)
            {
                usablePoints = (int)Math.Floor(baseAmount / redeemValue);
                discount = usablePoints * redeemValue;
            }

            return (usablePoints, discount);
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? selectedItems = null)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var selectedCartItemIds = ParseSelectedCartItemIds(selectedItems);
            var cart = await _cartService.GetCartAsync(userId, selectedCartItemIds);

            if (cart == null || !cart.Items.Any())
            {
                TempData["ErrorMessage"] = selectedCartItemIds.Any()
                    ? "Không tìm thấy sản phẩm đã chọn trong giỏ hàng"
                    : "Giỏ hàng của bạn đang trống";
                return RedirectToAction("Index", "Cart");
            }

            if (selectedCartItemIds.Any() && cart.Items.Count != selectedCartItemIds.Count)
            {
                TempData["ErrorMessage"] = "Một số sản phẩm đã không còn trong giỏ hàng. Vui lòng thử lại.";
                return RedirectToAction("Index", "Cart");
            }

            var effectiveSelectedIds = cart.Items.Select(i => i.CartItemId).ToList();

            // Load user profile for shipping info
            var profile = await _profileService.GetProfileAsync(userId);

            // Lấy danh sách địa chỉ từ service
            var savedAddresses = await _profileService.GetAddressesAsync(userId);

            var (pointsPerAmount, pointRedeemValue) = await GetLoyaltySettingsAsync();
            var availablePoints = profile?.LoyaltyPoints ?? 0;

            var checkoutModel = new MINHTAM_Original.Models.ViewModels.CheckoutViewModel
            {
                SavedAddresses = savedAddresses?.ToList() ?? new List<MINHTAM_Original.Models.DTOs.AddressDTO>(),
                Cart = new MINHTAM_Original.Models.ViewModels.CartViewModel
                {
                    Items = cart.Items.Select(i => new MINHTAM_Original.Models.ViewModels.CartItemViewModel
                    {
                        CartItemId = i.CartItemId,
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        ProductSlug = i.ProductSlug,
                        Slug = i.ProductSlug,
                        ProductImage = i.ProductImage,
                        Image = i.ProductImage,
                        VariantId = i.VariantId,
                        Size = i.Size,
                        Color = i.Color,
                        Price = i.Price,
                        Quantity = i.Quantity,
                        StockQuantity = i.MaxStock
                    }).ToList(),
                    Subtotal = cart.SubTotal,
                    ShippingFee = cart.ShippingFee,
                    ShippingFlatRate = cart.ShippingFlatRate,
                    FreeShippingThreshold = cart.FreeShippingThreshold,
                    DiscountAmount = cart.DiscountAmount,
                    Total = cart.TotalAmount,
                    CouponCode = cart.AppliedCouponCode
                },
                CouponCode = cart.AppliedCouponCode,
                SelectedCartItemIds = effectiveSelectedIds,
                AvailablePoints = availablePoints,
                PointsPerAmount = pointsPerAmount,
                PointRedeemValue = pointRedeemValue
            };

            // Optionally prefill recipient info from profile
            if (profile != null)
            {
                checkoutModel.RecipientName = profile.FullName ?? string.Empty;
                checkoutModel.RecipientPhone = profile.Phone ?? string.Empty;
            }

            var (appliedPoints, loyaltyDiscount) = CalculateLoyaltyRedemption(
                checkoutModel.PointsToRedeem,
                checkoutModel.AvailablePoints,
                checkoutModel.PointRedeemValue,
                checkoutModel.Cart.Total);

            checkoutModel.PointsToRedeem = appliedPoints;
            checkoutModel.LoyaltyDiscountAmount = loyaltyDiscount;
            checkoutModel.PointsEarnedPreview = CalculateEarnedPoints(
                checkoutModel.Cart.Total - loyaltyDiscount,
                checkoutModel.PointsPerAmount);

            return View(checkoutModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CreateOrderRequestDTO model)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            model.PointsToRedeem = Math.Max(0, model.PointsToRedeem);

            // Helper: map CreateOrderRequestDTO -> CheckoutViewModel
            async Task<MINHTAM_Original.Models.ViewModels.CheckoutViewModel> BuildCheckoutViewModelFromRequest(CreateOrderRequestDTO req)
            {
                var selectedIds = req.SelectedCartItemIds?
                    .Where(id => id > 0)
                    .Distinct()
                    .ToList();

                var cart = await _cartService.GetCartAsync(userId, selectedIds);
                var savedAddresses = await _profileService.GetAddressesAsync(userId);
                var profile = await _profileService.GetProfileAsync(userId);
                var (pointsPerAmount, pointRedeemValue) = await GetLoyaltySettingsAsync();
                var availablePoints = profile?.LoyaltyPoints ?? 0;
                var cartTotal = cart?.TotalAmount ?? 0;
                var effectiveSelectedIds = cart?.Items.Select(i => i.CartItemId).ToList() ?? new List<int>();
                var checkoutVm = new MINHTAM_Original.Models.ViewModels.CheckoutViewModel
                {
                    RecipientName = req.RecipientName,
                    RecipientPhone = req.RecipientPhone,
                    ShippingAddress = req.ShippingAddress,
                    City = req.City,
                    CityCode = req.CityCode,
                    District = req.District,
                    DistrictCode = req.DistrictCode,
                    Ward = req.Ward,
                    Note = req.CustomerNote,
                    PaymentMethod = req.PaymentMethod,
                    CouponCode = req.CouponCode,
                    SaveAddress = req.SaveAsDefaultAddress,
                    SavedAddressId = req.SavedAddressId,
                    SavedAddresses = savedAddresses?.ToList() ?? new List<MINHTAM_Original.Models.DTOs.AddressDTO>(),
                    Cart = new MINHTAM_Original.Models.ViewModels.CartViewModel
                    {
                        Items = cart?.Items.Select(i => new MINHTAM_Original.Models.ViewModels.CartItemViewModel
                        {
                            CartItemId = i.CartItemId,
                            ProductId = i.ProductId,
                            ProductName = i.ProductName,
                            ProductSlug = i.ProductSlug,
                            Slug = i.ProductSlug,
                            ProductImage = i.ProductImage,
                            Image = i.ProductImage,
                            VariantId = i.VariantId,
                            Size = i.Size,
                            Color = i.Color,
                            Price = i.Price,
                            Quantity = i.Quantity,
                            StockQuantity = i.MaxStock
                        }).ToList() ?? new List<MINHTAM_Original.Models.ViewModels.CartItemViewModel>(),
                        Subtotal = cart?.SubTotal ?? 0,
                        ShippingFee = cart?.ShippingFee ?? 0,
                        ShippingFlatRate = cart?.ShippingFlatRate ?? 0,
                        FreeShippingThreshold = cart?.FreeShippingThreshold ?? 0,
                        DiscountAmount = cart?.DiscountAmount ?? 0,
                        Total = cart?.TotalAmount ?? 0,
                        CouponCode = cart?.AppliedCouponCode
                    },
                    SelectedCartItemIds = effectiveSelectedIds,
                    AvailablePoints = availablePoints,
                    PointsPerAmount = pointsPerAmount,
                    PointRedeemValue = pointRedeemValue,
                    PointsToRedeem = req.PointsToRedeem
                };

                var (appliedPoints, loyaltyDiscount) = CalculateLoyaltyRedemption(
                    checkoutVm.PointsToRedeem,
                    checkoutVm.AvailablePoints,
                    checkoutVm.PointRedeemValue,
                    cartTotal);

                checkoutVm.PointsToRedeem = appliedPoints;
                checkoutVm.LoyaltyDiscountAmount = loyaltyDiscount;
                checkoutVm.PointsEarnedPreview = CalculateEarnedPoints(
                    cartTotal - loyaltyDiscount,
                    checkoutVm.PointsPerAmount);

                return checkoutVm;
            }

            if (!ModelState.IsValid)
            {
                var checkoutModel = await BuildCheckoutViewModelFromRequest(model);
                return View("Index", checkoutModel);
            }

            var result = await _orderService.CreateOrderAsync(userId, model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                var checkoutModel = await BuildCheckoutViewModelFromRequest(model);
                return View("Index", checkoutModel);
            }

            TempData["SuccessMessage"] = result.Message;

            // Redirect based on payment method
            if (model.PaymentMethod == PaymentMethod.BankTransfer || model.PaymentMethod == PaymentMethod.MoMo)
            {
                return RedirectToAction("Payment", new { orderId = result.OrderId });
            }

            return RedirectToAction("Success", new { orderId = result.OrderId });
        }

        [HttpGet]
        public async Task<IActionResult> Payment(int orderId)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var order = await _orderService.GetOrderDetailAsync(orderId, userId);
            
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        public async Task<IActionResult> Success(int orderId)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var order = await _orderService.GetOrderDetailAsync(orderId, userId);
            if (order == null)
            {
                return NotFound();
            }

            // Map OrderDetailDTO sang CheckoutSuccessViewModel
            var vm = new MINHTAM_Original.Models.ViewModels.CheckoutSuccessViewModel
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                TotalAmount = order.TotalAmount,
                PaymentMethod = Enum.TryParse<MINHTAM_Original.Models.Enums.PaymentMethod>(order.PaymentMethod, out var pm) ? pm : MINHTAM_Original.Models.Enums.PaymentMethod.COD,
                OrderDate = order.OrderDate,
                LoyaltyPointsEarned = order.LoyaltyPointsEarned,
                LoyaltyPointsUsed = order.LoyaltyPointsUsed,
                LoyaltyDiscountAmount = order.LoyaltyDiscountAmount
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ValidateCoupon(string couponCode, decimal orderAmount)
        {
            var result = await _cartService.ValidateCouponAsync(couponCode, orderAmount);

            if (result.IsValid)
            {
                return Json(new 
                { 
                    success = true, 
                    message = "Mã giảm giá hợp lệ!",
                    discountAmount = result.DiscountAmount
                });
            }

            return Json(new { success = false, message = result.Message });
        }

        private static List<int> ParseSelectedCartItemIds(string? selectedItems)
        {
            if (string.IsNullOrWhiteSpace(selectedItems))
            {
                return new List<int>();
            }

            return selectedItems
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(token => int.TryParse(token, out var id) ? id : 0)
                .Where(id => id > 0)
                .Distinct()
                .ToList();
        }
    }
}
