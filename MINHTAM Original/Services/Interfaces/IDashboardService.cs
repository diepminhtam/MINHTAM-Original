using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Dashboard Service - Thống kê và báo cáo
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Lấy thống kê tổng quan cho dashboard
        /// </summary>
        Task<DashboardStatisticsDTO> GetDashboardStatisticsAsync();

        /// <summary>
        /// Lấy báo cáo doanh thu theo khoảng thời gian
        /// </summary>
        Task<SalesReportDTO> GetSalesReportAsync(DateTime fromDate, DateTime toDate);

        /// <summary>
        /// Lấy top sản phẩm bán chạy
        /// </summary>
        Task<List<TopProductDTO>> GetTopSellingProductsAsync(int count = 10, DateTime? fromDate = null, DateTime? toDate = null);

        /// <summary>
        /// Lấy doanh thu theo ngày
        /// </summary>
        Task<List<DailyRevenueDTO>> GetDailyRevenueAsync(DateTime fromDate, DateTime toDate);

        /// <summary>
        /// Lấy doanh thu theo danh mục
        /// </summary>
        Task<List<CategoryRevenueDTO>> GetRevenueByCategoryAsync(DateTime fromDate, DateTime toDate);

        /// <summary>
        /// Lấy đơn hàng gần nhất
        /// </summary>
        Task<List<OrderListDTO>> GetRecentOrdersAsync(int count = 10);

        /// <summary>
        /// Lấy số lượng đơn hàng theo trạng thái
        /// </summary>
        Task<Dictionary<string, int>> GetOrderCountByStatusAsync();

        /// <summary>
        /// Lấy sản phẩm sắp hết hàng
        /// </summary>
        Task<List<ProductCardDTO>> GetLowStockProductsAsync(int threshold = 10);

        /// <summary>
        /// Lấy sản phẩm hết hàng
        /// </summary>
        Task<List<ProductCardDTO>> GetOutOfStockProductsAsync();

        /// <summary>
        /// Export báo cáo ra Excel
        /// </summary>
        Task<byte[]> ExportSalesReportAsync(DateTime fromDate, DateTime toDate);

        /// <summary>
        /// Lấy phân phối đơn hàng theo trạng thái
        /// </summary>
        Task<Dictionary<string, int>> GetOrderStatusDistributionAsync();

        /// <summary>
        /// Lấy phân phối theo phương thức thanh toán
        /// </summary>
        Task<Dictionary<string, decimal>> GetPaymentMethodDistributionAsync();
    }
}
