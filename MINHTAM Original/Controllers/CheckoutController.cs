using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using System.Security.Claims;

namespace MINHTAM_Original.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IProfileService _profileService;
        private readonly ILogger<CheckoutController> _logger;

        public CheckoutController(
            ICartService cartService,
            IOrderService orderService,
            IProfileService profileService,
            ILogger<CheckoutController> logger)
        {
            _cartService = cartService;
            _orderService = orderService;
            _profileService = profileService;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var cart = await _cartService.GetCartAsync(userId);
            if (cart == null || cart.TotalItems == 0)
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống";
                return RedirectToAction("Index", "Cart");
            }

            // Load user profile for shipping info
            var profile = await _profileService.GetProfileAsync(userId);

            // Lấy danh sách địa chỉ từ service
            var savedAddresses = await _profileService.GetAddressesAsync(userId);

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
                    DiscountAmount = cart.DiscountAmount,
                    Total = cart.TotalAmount,
                    CouponCode = cart.AppliedCouponCode
                },
                CouponCode = cart.AppliedCouponCode
            };

            // Optionally prefill recipient info from profile
            if (profile != null)
            {
                checkoutModel.RecipientName = profile.FullName ?? string.Empty;
                checkoutModel.RecipientPhone = profile.Phone ?? string.Empty;
            }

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

            // Helper: map CreateOrderRequestDTO -> CheckoutViewModel
            async Task<MINHTAM_Original.Models.ViewModels.CheckoutViewModel> BuildCheckoutViewModelFromRequest(CreateOrderRequestDTO req)
            {
                var cart = await _cartService.GetCartAsync(userId);
                var savedAddresses = await _profileService.GetAddressesAsync(userId);
                return new MINHTAM_Original.Models.ViewModels.CheckoutViewModel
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
                        DiscountAmount = cart?.DiscountAmount ?? 0,
                        Total = cart?.TotalAmount ?? 0,
                        CouponCode = cart?.AppliedCouponCode
                    }
                };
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
                OrderDate = order.OrderDate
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
    }
}
