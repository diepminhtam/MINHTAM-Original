using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Profile Service - Quản lý thông tin cá nhân
    /// </summary>
    public interface IProfileService
    {
        /// <summary>
        /// Lấy thông tin profile
        /// </summary>
        Task<ProfileDTO?> GetProfileAsync(int userId);

        /// <summary>
        /// Cập nhật thông tin profile
        /// </summary>
        Task<ProfileOperationResultDTO> UpdateProfileAsync(int userId, UpdateProfileRequestDTO request);

        /// <summary>
        /// Upload avatar
        /// </summary>
        Task<ProfileOperationResultDTO> UpdateAvatarAsync(int userId, string avatarUrl);

        /// <summary>
        /// Lấy danh sách địa chỉ
        /// </summary>
        Task<List<AddressDTO>> GetAddressesAsync(int userId);

        /// <summary>
        /// Lấy địa chỉ mặc định
        /// </summary>
        Task<AddressDTO?> GetDefaultAddressAsync(int userId);

        /// <summary>
        /// Thêm địa chỉ mới
        /// </summary>
        Task<ProfileOperationResultDTO> AddAddressAsync(int userId, AddressRequestDTO request);

        /// <summary>
        /// Cập nhật địa chỉ
        /// </summary>
        Task<ProfileOperationResultDTO> UpdateAddressAsync(int userId, AddressRequestDTO request);

        /// <summary>
        /// Xóa địa chỉ
        /// </summary>
        Task<bool> DeleteAddressAsync(int userId, int addressId);

        /// <summary>
        /// Đặt địa chỉ làm mặc định
        /// </summary>
        Task<bool> SetDefaultAddressAsync(int userId, int addressId);

        /// <summary>
        /// Lấy wishlist
        /// </summary>
        Task<List<WishlistItemDTO>> GetWishlistAsync(int userId);

        /// <summary>
        /// Thêm sản phẩm vào wishlist
        /// </summary>
        Task<bool> AddToWishlistAsync(int userId, int productId);

        /// <summary>
        /// Xóa sản phẩm khỏi wishlist
        /// </summary>
        Task<bool> RemoveFromWishlistAsync(int userId, int wishlistId);

        /// <summary>
        /// Kiểm tra sản phẩm có trong wishlist không
        /// </summary>
        Task<bool> IsInWishlistAsync(int userId, int productId);

        /// <summary>
        /// Tạo đánh giá sản phẩm
        /// </summary>
        Task<ProfileOperationResultDTO> CreateReviewAsync(int userId, CreateReviewRequestDTO request);

        /// <summary>
        /// Lấy đánh giá của user
        /// </summary>
        Task<List<ReviewDTO>> GetUserReviewsAsync(int userId);

        /// <summary>
        /// Cập nhật loyalty points
        /// </summary>
        Task<bool> UpdateLoyaltyPointsAsync(int userId, int points, bool isAdd);
    }
}
