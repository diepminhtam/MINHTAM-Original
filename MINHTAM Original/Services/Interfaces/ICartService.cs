using System.Collections.Generic;
using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Cart Service - Quản lý giỏ hàng
    /// </summary>
    public interface ICartService
    {
        /// <summary>
        /// Lấy giỏ hàng của user
        /// </summary>
        Task<CartResponseDTO?> GetCartAsync(int userId, IEnumerable<int>? selectedCartItemIds = null);

        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng
        /// </summary>
        Task<CartOperationResultDTO> AddToCartAsync(int userId, AddToCartRequestDTO request);

        /// <summary>
        /// Cập nhật số lượng sản phẩm trong giỏ
        /// </summary>
        Task<CartOperationResultDTO> UpdateCartItemAsync(int userId, UpdateCartItemRequestDTO request);

        /// <summary>
        /// Xóa sản phẩm khỏi giỏ hàng
        /// </summary>
        Task<CartOperationResultDTO> RemoveCartItemAsync(int userId, int cartItemId);

        /// <summary>
        /// Xóa toàn bộ giỏ hàng
        /// </summary>
        Task<bool> ClearCartAsync(int userId);

        /// <summary>
        /// Xóa các sản phẩm cụ thể khỏi giỏ hàng
        /// </summary>
        Task<bool> RemoveCartItemsAsync(int userId, IEnumerable<int> cartItemIds);

        /// <summary>
        /// Áp dụng mã giảm giá
        /// </summary>
        Task<CouponValidationResultDTO> ValidateCouponAsync(string couponCode, decimal orderAmount);

        /// <summary>
        /// Tính tổng giỏ hàng với shipping và coupon
        /// </summary>
        Task<CartResponseDTO> CalculateCartTotalAsync(int userId, string? couponCode = null);

        /// <summary>
        /// Đếm số lượng items trong giỏ
        /// </summary>
        Task<int> GetCartItemCountAsync(int userId);

        /// <summary>
        /// Merge giỏ hàng từ session vào database khi đăng nhập
        /// </summary>
        Task<bool> MergeCartAsync(int userId, List<CartItemDTO> sessionCartItems);

        /// <summary>
        /// Lấy danh sách mã giảm giá hợp lệ cho user
        /// </summary>
        Task<List<CouponDTO>> GetValidCouponsAsync(int userId);
    }
}
