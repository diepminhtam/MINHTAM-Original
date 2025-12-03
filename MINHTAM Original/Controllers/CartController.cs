using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.ViewModels;
using MINHTAM_Original.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;


namespace MINHTAM_Original.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IProductService _productService;
        private readonly ILogger<CartController> _logger;

        public CartController(
            ICartService cartService,
            IProductService productService,
            ILogger<CartController> logger)
        {
            _cartService = cartService;
            _productService = productService;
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

            var cartDTO = await _cartService.GetCartAsync(userId);
            if (cartDTO == null)
            {
                return View(new CartViewModel());
            }
            
            // Map CartResponseDTO to CartViewModel
            var cartViewModel = new CartViewModel
            {
                Items = cartDTO.Items.Select(i => new CartItemViewModel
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
                Subtotal = cartDTO.SubTotal,
                ShippingFee = cartDTO.ShippingFee,
                ShippingFlatRate = cartDTO.ShippingFlatRate,
                FreeShippingThreshold = cartDTO.FreeShippingThreshold,
                DiscountAmount = cartDTO.DiscountAmount,
                Total = cartDTO.TotalAmount,
                CouponCode = cartDTO.AppliedCouponCode
            };
            
            return View(cartViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int variantId, int quantity = 1)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            var request = new AddToCartRequestDTO
            {
                ProductId = productId,
                VariantId = variantId,
                Quantity = quantity
            };

            var result = await _cartService.AddToCartAsync(userId, request);

            if (result.Success)
            {
                var cart = await _cartService.GetCartAsync(userId);
                return Json(new 
                { 
                    success = true, 
                    message = result.Message,
                    cartItemCount = cart?.TotalItems ?? 0,
                    cartTotal = cart?.TotalAmount ?? 0
                });
            }

            return Json(new { success = false, message = result.Message });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            var request = new UpdateCartItemRequestDTO
            {
                CartItemId = cartItemId,
                Quantity = quantity
            };

            var result = await _cartService.UpdateCartItemAsync(userId, request);

            if (result.Success)
            {
                var cart = await _cartService.GetCartAsync(userId);
                return Json(new 
                { 
                    success = true, 
                    message = result.Message,
                    cartItemCount = cart?.TotalItems ?? 0,
                    cartTotal = cart?.TotalAmount ?? 0
                });
            }

            return Json(new { success = false, message = result.Message });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            var result = await _cartService.RemoveCartItemAsync(userId, cartItemId);

            if (result.Success)
            {
                var cart = await _cartService.GetCartAsync(userId);
                return Json(new 
                { 
                    success = true, 
                    message = result.Message,
                    cartItemCount = cart?.TotalItems ?? 0,
                    cartTotal = cart?.TotalAmount ?? 0
                });
            }

            return Json(new { success = false, message = result.Message });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            var success = await _cartService.ClearCartAsync(userId);

            if (success)
            {
                return Json(new { success = true, message = "Đã xóa toàn bộ giỏ hàng" });
            }

            return Json(new { success = false, message = "Không thể xóa giỏ hàng" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyCoupon(string couponCode, List<int>? cartItemIds)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            var filteredIds = cartItemIds?
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            var cart = await _cartService.GetCartAsync(userId, filteredIds != null && filteredIds.Any() ? filteredIds : null);
            if (cart == null)
            {
                return Json(new { success = false, message = "Giỏ hàng trống" });
            }

            var orderAmount = cart.SubTotal + cart.ShippingFee;
            var result = await _cartService.ValidateCouponAsync(couponCode, orderAmount);

            if (result.IsValid)
            {
                var discountAmount = result.DiscountAmount;
                var finalAmount = Math.Max(orderAmount - discountAmount, 0);

                return Json(new 
                { 
                    success = true, 
                    message = "Áp dụng mã giảm giá thành công!",
                    discountAmount = discountAmount,
                    finalAmount = finalAmount,
                    subtotal = cart.SubTotal,
                    shippingFee = cart.ShippingFee
                });
            }

            return Json(new { success = false, message = result.Message });
        }

        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { count = 0 });
            }

            var cart = await _cartService.GetCartAsync(userId);
            return Json(new { count = cart?.TotalItems ?? 0 });
        }

        [HttpGet]
        [Route("api/cart/count")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCartCountApi()
        {
            try
            {
                var userId = GetUserId();
                if (userId == 0)
                {
                    return Json(new { count = 0 });
                }

                var cart = await _cartService.GetCartAsync(userId);
                return Json(new { count = cart?.TotalItems ?? 0 });
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                return Json(new { count = 0, error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetValidCoupons()
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new List<object>());
            }

            var cart = await _cartService.GetCartAsync(userId);
            if (cart == null)
            {
                return Json(new List<object>());
            }

            // Lấy tất cả coupon còn hạn, còn lượt, đủ điều kiện áp dụng
            var now = DateTime.Now;
            var validCoupons = await _cartService.GetValidCouponsAsync(userId);
            // Giả sử GetValidCouponsAsync trả về List<CouponDTO> với các trường: CouponId, CouponCode, Description, DiscountType, DiscountValue, ExpiryDate, UsedCount, MaxUsage, MinOrderAmount
            var result = validCoupons.Select(c => new {
                id = c.CouponId,
                code = c.Code,
                description = c.Description,
                discountDisplay = c.DiscountType == "Percent" ? $"{c.DiscountValue}%" : $"{c.DiscountValue:N0}₫",
                expiry = c.EndDate?.ToString("dd/MM/yyyy") ?? "Không giới hạn"
            });
            return Json(result);
        }
    }
}
