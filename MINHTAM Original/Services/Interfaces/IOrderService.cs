using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Order Service - Quản lý đơn hàng
    /// </summary>
    public interface IOrderService
    {
        /// <summary>
        /// Tạo đơn hàng mới (Checkout)
        /// </summary>
        Task<CreateOrderResultDTO> CreateOrderAsync(int userId, CreateOrderRequestDTO request);

        /// <summary>
        /// Lấy danh sách đơn hàng của user
        /// </summary>
        Task<PagedResultDTO<OrderListDTO>> GetUserOrdersAsync(int userId, OrderFilterDTO filter);

        /// <summary>
        /// Lấy chi tiết đơn hàng
        /// </summary>
        Task<OrderDetailDTO?> GetOrderDetailAsync(int orderId, int userId);

        /// <summary>
        /// Hủy đơn hàng (Customer)
        /// </summary>
        Task<bool> CancelOrderAsync(int userId, CancelOrderRequestDTO request);

        /// <summary>
        /// Trả hàng (Customer)
        /// </summary>
        Task<bool> ReturnOrderAsync(int userId, ReturnOrderRequestDTO request);

        /// <summary>
        /// Cập nhật trạng thái đơn hàng (Admin/Staff)
        /// </summary>
        Task<bool> UpdateOrderStatusAsync(UpdateOrderStatusRequestDTO request);

        /// <summary>
        /// Lấy danh sách tất cả đơn hàng (Admin)
        /// </summary>
        Task<PagedResultDTO<OrderListDTO>> GetAllOrdersAsync(OrderFilterDTO filter);

        /// <summary>
        /// Lấy chi tiết đơn hàng (Admin)
        /// </summary>
        Task<OrderDetailDTO?> GetOrderDetailAdminAsync(int orderId);

        /// <summary>
        /// Tìm đơn hàng theo OrderCode
        /// </summary>
        Task<OrderDetailDTO?> GetOrderByCodeAsync(string orderCode);

        /// <summary>
        /// Đánh dấu đơn hàng đã thanh toán
        /// </summary>
        Task<bool> MarkOrderAsPaidAsync(int orderId, int? changedByUserId = null);

        /// <summary>
        /// Thống kê đơn hàng theo trạng thái
        /// </summary>
        Task<Dictionary<string, int>> GetOrderStatisticsByStatusAsync();

        /// <summary>
        /// Generate OrderCode duy nhất
        /// </summary>
        Task<string> GenerateOrderCodeAsync();
    }
}
