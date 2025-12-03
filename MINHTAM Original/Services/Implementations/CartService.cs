using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using System.Collections.Generic;
using System.Linq;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;

namespace MINHTAM_Original.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CartService> _logger;

        public CartService(
            ApplicationDbContext context,
            IConfiguration configuration,
            ILogger<CartService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<CartResponseDTO?> GetCartAsync(int userId, IEnumerable<int>? selectedCartItemIds = null)
        {
            var cart = await _context.ShoppingCarts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.ProductImages)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.ProductVariant)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null) return null;

            var selectedIds = selectedCartItemIds?
                .Where(id => id > 0)
                .Distinct()
                .ToHashSet();

            var cartDto = new CartResponseDTO
            {
                CartId = cart.CartId,
                Items = cart.CartItems.Select(ci => new CartItemDTO
                {
                    CartItemId = ci.CartItemId,
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.ProductName,
                    ProductSlug = ci.Product.Slug,
                    ProductImage = ci.Product.ProductImages.FirstOrDefault(i => i.IsMain)?.ImageUrl ?? "/images/no-image.svg",
                    VariantId = ci.VariantId,
                    Size = ci.ProductVariant.Size,
                    Color = ci.ProductVariant.Color,
                    ColorCode = ci.ProductVariant.ColorCode,
                    Quantity = ci.Quantity,
                    Price = ci.Price,
                    MaxStock = ci.ProductVariant.Stock,
                    AddedDate = ci.AddedDate
                }).ToList(),
                UpdatedDate = cart.UpdatedDate
            };

            if (selectedIds != null && selectedIds.Count > 0)
            {
                cartDto.Items = cartDto.Items
                    .Where(item => selectedIds.Contains(item.CartItemId))
                    .ToList();
            }

            // Calculate shipping fee
            var shippingFee = decimal.Parse(_configuration["AppSettings:ShippingFee"] ?? "30000");
            var freeShippingAmount = decimal.Parse(_configuration["AppSettings:FreeShippingAmount"] ?? "500000");

            cartDto.ShippingFlatRate = shippingFee;
            cartDto.FreeShippingThreshold = freeShippingAmount;

            if (!cartDto.Items.Any())
            {
                cartDto.ShippingFee = 0;
                return cartDto;
            }

            cartDto.ShippingFee = cartDto.SubTotal >= freeShippingAmount ? 0 : shippingFee;

            return cartDto;
        }

        public async Task<CartOperationResultDTO> AddToCartAsync(int userId, AddToCartRequestDTO request)
        {
            try
            {
                // Kiểm tra sản phẩm và variant tồn tại
                var variant = await _context.ProductVariants
                    .Include(v => v.Product)
                    .FirstOrDefaultAsync(v => v.VariantId == request.VariantId && v.ProductId == request.ProductId);

                if (variant == null)
                {
                    return new CartOperationResultDTO
                    {
                        Success = false,
                        Message = "Sản phẩm không tồn tại"
                    };
                }

                if (!variant.IsActive || !variant.Product.IsActive)
                {
                    return new CartOperationResultDTO
                    {
                        Success = false,
                        Message = "Sản phẩm không còn kinh doanh"
                    };
                }

                // Kiểm tra tồn kho
                if (variant.Stock < request.Quantity)
                {
                    return new CartOperationResultDTO
                    {
                        Success = false,
                        Message = $"Sản phẩm chỉ còn {variant.Stock} sản phẩm trong kho"
                    };
                }

                // Lấy giỏ hàng
                var cart = await _context.ShoppingCarts
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null)
                {
                    // Tạo giỏ hàng mới nếu chưa có
                    cart = new ShoppingCart
                    {
                        UserId = userId,
                        CreatedDate = DateTime.Now
                    };
                    _context.ShoppingCarts.Add(cart);
                    await _context.SaveChangesAsync();
                }

                // Kiểm tra sản phẩm đã có trong giỏ chưa
                var existingItem = cart.CartItems.FirstOrDefault(ci => 
                    ci.ProductId == request.ProductId && ci.VariantId == request.VariantId);

                if (existingItem != null)
                {
                    // Cộng dồn số lượng
                    var newQuantity = existingItem.Quantity + request.Quantity;
                    if (newQuantity > variant.Stock)
                    {
                        return new CartOperationResultDTO
                        {
                            Success = false,
                            Message = $"Tổng số lượng vượt quá tồn kho ({variant.Stock} sản phẩm)"
                        };
                    }

                    existingItem.Quantity = newQuantity;
                    existingItem.Price = variant.Product.SalePrice ?? variant.Product.BasePrice;
                }
                else
                {
                    // Thêm item mới
                    var cartItem = new CartItem
                    {
                        CartId = cart.CartId,
                        ProductId = request.ProductId,
                        VariantId = request.VariantId,
                        Quantity = request.Quantity,
                        Price = variant.Product.SalePrice ?? variant.Product.BasePrice,
                        AddedDate = DateTime.Now
                    };
                    _context.CartItems.Add(cartItem);
                }

                cart.UpdatedDate = DateTime.Now;
                await _context.SaveChangesAsync();

                var updatedCart = await GetCartAsync(userId);

                return new CartOperationResultDTO
                {
                    Success = true,
                    Message = "Đã thêm sản phẩm vào giỏ hàng",
                    Cart = updatedCart
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding to cart for user {UserId}", userId);
                return new CartOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra khi thêm vào giỏ hàng"
                };
            }
        }

        public async Task<CartOperationResultDTO> UpdateCartItemAsync(int userId, UpdateCartItemRequestDTO request)
        {
            try
            {
                var cartItem = await _context.CartItems
                    .Include(ci => ci.ShoppingCart)
                    .Include(ci => ci.ProductVariant)
                    .FirstOrDefaultAsync(ci => ci.CartItemId == request.CartItemId && ci.ShoppingCart.UserId == userId);

                if (cartItem == null)
                {
                    return new CartOperationResultDTO
                    {
                        Success = false,
                        Message = "Không tìm thấy sản phẩm trong giỏ hàng"
                    };
                }

                // Kiểm tra tồn kho
                if (cartItem.ProductVariant.Stock < request.Quantity)
                {
                    return new CartOperationResultDTO
                    {
                        Success = false,
                        Message = $"Sản phẩm chỉ còn {cartItem.ProductVariant.Stock} sản phẩm trong kho"
                    };
                }

                cartItem.Quantity = request.Quantity;
                cartItem.ShoppingCart.UpdatedDate = DateTime.Now;
                await _context.SaveChangesAsync();

                var updatedCart = await GetCartAsync(userId);

                return new CartOperationResultDTO
                {
                    Success = true,
                    Message = "Đã cập nhật giỏ hàng",
                    Cart = updatedCart
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cart item for user {UserId}", userId);
                return new CartOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra khi cập nhật giỏ hàng"
                };
            }
        }

        public async Task<CartOperationResultDTO> RemoveCartItemAsync(int userId, int cartItemId)
        {
            try
            {
                var cartItem = await _context.CartItems
                    .Include(ci => ci.ShoppingCart)
                    .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId && ci.ShoppingCart.UserId == userId);

                if (cartItem == null)
                {
                    return new CartOperationResultDTO
                    {
                        Success = false,
                        Message = "Không tìm thấy sản phẩm trong giỏ hàng"
                    };
                }

                _context.CartItems.Remove(cartItem);
                cartItem.ShoppingCart.UpdatedDate = DateTime.Now;
                await _context.SaveChangesAsync();

                var updatedCart = await GetCartAsync(userId);

                return new CartOperationResultDTO
                {
                    Success = true,
                    Message = "Đã xóa sản phẩm khỏi giỏ hàng",
                    Cart = updatedCart
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cart item for user {UserId}", userId);
                return new CartOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra khi xóa sản phẩm"
                };
            }
        }

        public async Task<bool> ClearCartAsync(int userId)
        {
            try
            {
                var cart = await _context.ShoppingCarts
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null) return false;

                _context.CartItems.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cart for user {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> RemoveCartItemsAsync(int userId, IEnumerable<int> cartItemIds)
        {
            try
            {
                var ids = cartItemIds?
                    .Where(id => id > 0)
                    .Distinct()
                    .ToList();

                if (ids == null || !ids.Any())
                {
                    return false;
                }

                var items = await _context.CartItems
                    .Include(ci => ci.ShoppingCart)
                    .Where(ci => ids.Contains(ci.CartItemId) && ci.ShoppingCart.UserId == userId)
                    .ToListAsync();

                if (!items.Any())
                {
                    return false;
                }

                _context.CartItems.RemoveRange(items);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cart items for user {UserId}", userId);
                return false;
            }
        }

        public async Task<CouponValidationResultDTO> ValidateCouponAsync(string couponCode, decimal orderAmount)
        {
            var coupon = await _context.Coupons
                .FirstOrDefaultAsync(c => c.CouponCode == couponCode);

            if (coupon == null)
            {
                return new CouponValidationResultDTO { IsValid = false, Message = "Mã giảm giá không tồn tại" };
            }

            if (!coupon.IsActive)
            {
                return new CouponValidationResultDTO { IsValid = false, Message = "Mã giảm giá đã bị vô hiệu hóa" };
            }

            if (DateTime.Now < coupon.StartDate)
            {
                return new CouponValidationResultDTO { IsValid = false, Message = "Mã giảm giá chưa đến thời gian sử dụng" };
            }

            if (DateTime.Now > coupon.EndDate)
            {
                return new CouponValidationResultDTO { IsValid = false, Message = "Mã giảm giá đã hết hạn" };
            }

            if (orderAmount < coupon.MinOrderAmount)
            {
                return new CouponValidationResultDTO
                {
                    IsValid = false,
                    Message = $"Đơn hàng phải từ {coupon.MinOrderAmount:N0} VNĐ để sử dụng mã này"
                };
            }

            if (coupon.UsageLimit.HasValue && coupon.UsedCount >= coupon.UsageLimit.Value)
            {
                return new CouponValidationResultDTO { IsValid = false, Message = "Mã giảm giá đã hết lượt sử dụng" };
            }

            // Calculate discount amount
            decimal discountAmount = 0;
            var discountType = Enum.Parse<DiscountType>(coupon.DiscountType);
            
            if (discountType == DiscountType.Percentage)
            {
                discountAmount = orderAmount * (coupon.DiscountValue / 100);
                if (coupon.MaxDiscountAmount.HasValue)
                {
                    discountAmount = Math.Min(discountAmount, coupon.MaxDiscountAmount.Value);
                }
            }
            else // FixedAmount
            {
                discountAmount = coupon.DiscountValue;
            }

            return new CouponValidationResultDTO
            {
                IsValid = true,
                Message = "Mã giảm giá hợp lệ",
                CouponId = coupon.CouponId,
                DiscountAmount = discountAmount
            };
        }

        public async Task<CartResponseDTO> CalculateCartTotalAsync(int userId, string? couponCode = null)
        {
            var cart = await GetCartAsync(userId);
            if (cart == null) return new CartResponseDTO();

            // Apply coupon nếu có
            if (!string.IsNullOrEmpty(couponCode))
            {
                var validationResult = await ValidateCouponAsync(couponCode, cart.SubTotal);
                if (validationResult.IsValid && validationResult.CouponId.HasValue)
                {
                    cart.AppliedCouponId = validationResult.CouponId.Value;
                    cart.AppliedCouponCode = couponCode;
                    cart.DiscountAmount = validationResult.DiscountAmount;
                }
            }

            return cart;
        }

        public async Task<int> GetCartItemCountAsync(int userId)
        {
            var cart = await _context.ShoppingCarts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            return cart?.CartItems.Sum(ci => ci.Quantity) ?? 0;
        }

        public async Task<bool> MergeCartAsync(int userId, List<CartItemDTO> sessionCartItems)
        {
            try
            {
                if (sessionCartItems == null || !sessionCartItems.Any())
                    return true;

                foreach (var sessionItem in sessionCartItems)
                {
                    var request = new AddToCartRequestDTO
                    {
                        ProductId = sessionItem.ProductId,
                        VariantId = sessionItem.VariantId,
                        Quantity = sessionItem.Quantity
                    };

                    await AddToCartAsync(userId, request);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error merging cart for user {UserId}", userId);
                return false;
            }
        }

        public async Task<List<CouponDTO>> GetValidCouponsAsync(int userId)
        {
            var now = DateTime.Now;
            var coupons = await _context.Coupons
                .Where(c => c.IsActive
                    && c.StartDate <= now
                    && c.EndDate >= now
                    && (c.UsageLimit == null || c.UsedCount < c.UsageLimit))
                .Select(c => new CouponDTO
                {
                    CouponId = c.CouponId,
                    Code = c.CouponCode,
                    Description = c.Description ?? "",
                    DiscountType = c.DiscountType == "Percent" ? "Percent" : "Amount",
                    DiscountValue = c.DiscountValue,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    UsageLimit = c.UsageLimit,
                    UsedCount = c.UsedCount,
                    IsActive = c.IsActive
                })
                .ToListAsync();
            return coupons;
        }
    }
}

