using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Review Service - Quản lý đánh giá sản phẩm
    /// </summary>
    public interface IReviewService
    {
        /// <summary>
        /// Lấy danh sách đánh giá của user
        /// </summary>
        Task<List<MINHTAM_Original.Models.DTOs.ReviewDTO>> GetUserReviewsAsync(int userId, int pageNumber = 1, int pageSize = 10);
            /// <summary>
            /// Lấy danh sách các mục đánh giá đủ điều kiện
            /// </summary>
            Task<List<EligibleReviewItemDTO>> GetEligibleReviewItemsAsync(int userId, int orderId);
        /// <summary>
        /// Lấy reviews của sản phẩm
        /// </summary>
        Task<PagedResultDTO<ReviewDTO>> GetProductReviewsAsync(int productId, int pageNumber = 1, int pageSize = 10, bool onlyApproved = true);

        /// <summary>
        /// Lấy review theo ID
        /// </summary>
        Task<ReviewDTO?> GetReviewByIdAsync(int reviewId);

        /// <summary>
        /// Tạo review mới
        /// </summary>
        Task<ProfileOperationResultDTO> CreateReviewAsync(int userId, CreateReviewRequestDTO request);

        /// <summary>
        /// Duyệt review (Admin)
        /// </summary>
        Task<bool> ApproveReviewAsync(int reviewId);

        /// <summary>
        /// Từ chối review (Admin)
        /// </summary>
        Task<bool> RejectReviewAsync(int reviewId);

        /// <summary>
        /// Admin reply review
        /// </summary>
        Task<bool> ReplyReviewAsync(int reviewId, string adminReply);

        /// <summary>
        /// Xóa review
        /// </summary>
        Task<bool> DeleteReviewAsync(int reviewId);

        /// <summary>
        /// Lấy tất cả reviews (Admin)
        /// </summary>
        Task<PagedResultDTO<ReviewDTO>> GetAllReviewsAsync(int pageNumber = 1, int pageSize = 20, bool? isApproved = null);

        /// <summary>
        /// Tính điểm đánh giá trung bình của sản phẩm
        /// </summary>
        Task<double> GetAverageRatingAsync(int productId);

        /// <summary>
        /// Đếm số lượng reviews theo sao
        /// </summary>
        Task<Dictionary<int, int>> GetRatingCountAsync(int productId);

        /// <summary>
        /// Kiểm tra user đã review sản phẩm chưa
        /// </summary>
        Task<bool> HasUserReviewedProductAsync(int userId, int productId);
    }
}
