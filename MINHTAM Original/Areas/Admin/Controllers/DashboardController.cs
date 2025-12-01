using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.ViewModels.Admin;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [StaffOrAdmin]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly IOrderService _orderService;
        private readonly IUserManagementService _userManagementService;
        private readonly IProductService _productService;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(
            IDashboardService dashboardService,
            IOrderService orderService,
            IUserManagementService userManagementService,
            IProductService productService,
            ILogger<DashboardController> logger)
        {
            _dashboardService = dashboardService;
            _orderService = orderService;
            _userManagementService = userManagementService;
            _productService = productService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var statistics = await _dashboardService.GetDashboardStatisticsAsync();
                
                // Map DTO to ViewModel
                var viewModel = new DashboardViewModel
                {
                    Statistics = new DashboardStatistics
                    {
                        TodayRevenue = statistics.TodayRevenue,
                        MonthRevenue = statistics.MonthRevenue,
                        YearRevenue = statistics.YearRevenue,
                        TodayOrders = statistics.TodayOrders,
                        MonthOrders = statistics.MonthOrders,
                        PendingOrders = statistics.PendingOrders,
                        TotalProducts = statistics.TotalProducts,
                        OutOfStockProducts = statistics.OutOfStockProducts,
                        LowStockProducts = statistics.LowStockProducts,
                        TotalCustomers = statistics.TotalCustomers,
                        NewCustomersThisMonth = statistics.NewCustomersThisMonth,
                        TotalReviews = 0, // TODO: Add to service
                        PendingReviews = 0 // TODO: Add to service
                    },
                    RecentOrders = statistics.RecentOrders.Select(o => new RecentOrder
                    {
                        OrderId = o.OrderId,
                        OrderCode = o.OrderCode,
                        CustomerName = o.RecipientName,
                        TotalAmount = o.TotalAmount,
                        Status = o.StatusDisplay,
                        OrderDate = o.OrderDate
                    }).ToList(),
                    TopProducts = statistics.TopSellingProducts.Select(p => new TopProduct
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        ImageUrl = p.ProductImage,
                        TotalSold = p.TotalQuantitySold,
                        Revenue = p.TotalRevenue
                    }).ToList(),
                    RevenueData = new RevenueChart
                    {
                        Labels = statistics.Last7DaysRevenue.Select(d => d.Date.ToString("dd/MM")).ToList(),
                        Data = statistics.Last7DaysRevenue.Select(d => d.Revenue).ToList()
                    }
                };
                
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard: {Message}", ex.Message);
                TempData["WarningMessage"] = "Chức năng Dashboard đang được phát triển. Vui lòng quay lại sau!";
                // Return null model để view hiển thị quick links thay vì crash
                return View(model: null);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentOrders(int count = 10)
        {
            try
            {
                var orders = await _dashboardService.GetRecentOrdersAsync(count);
                return Json(new { success = true, data = orders });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading recent orders");
                return Json(new { success = false, message = "Có lỗi khi tải đơn hàng" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDailyRevenue(int days = 7)
        {
            try
            {
                var toDate = DateTime.Now.Date;
                var fromDate = toDate.AddDays(-days + 1);
                var revenue = await _dashboardService.GetDailyRevenueAsync(fromDate, toDate);
                return Json(new { success = true, data = revenue });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading daily revenue");
                return Json(new { success = false, message = "Có lỗi khi tải doanh thu" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetRevenueByCategory(int topN = 10)
        {
            try
            {
                var toDate = DateTime.Now.Date;
                var fromDate = toDate.AddMonths(-1);
                var revenue = await _dashboardService.GetRevenueByCategoryAsync(fromDate, toDate);
                return Json(new { success = true, data = revenue });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading revenue by category");
                return Json(new { success = false, message = "Có lỗi khi tải dữ liệu" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTopSellingProducts(int topN = 10)
        {
            try
            {
                var products = await _dashboardService.GetTopSellingProductsAsync(topN);
                return Json(new { success = true, data = products });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading top selling products");
                return Json(new { success = false, message = "Có lỗi khi tải dữ liệu" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLowStockProducts(int threshold = 10)
        {
            try
            {
                var products = await _dashboardService.GetLowStockProductsAsync(threshold);
                return Json(new { success = true, data = products });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading low stock products");
                return Json(new { success = false, message = "Có lỗi khi tải dữ liệu" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetOutOfStockProducts()
        {
            try
            {
                var products = await _dashboardService.GetOutOfStockProductsAsync();
                return Json(new { success = true, data = products });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading out of stock products");
                return Json(new { success = false, message = "Có lỗi khi tải dữ liệu" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetOrderStatusDistribution()
        {
            try
            {
                var distribution = await _dashboardService.GetOrderStatusDistributionAsync();
                return Json(new { success = true, data = distribution });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading order status distribution");
                return Json(new { success = false, message = "Có lỗi khi tải dữ liệu" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPaymentMethodDistribution()
        {
            try
            {
                var distribution = await _dashboardService.GetPaymentMethodDistributionAsync();
                return Json(new { success = true, data = distribution });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading payment method distribution");
                return Json(new { success = false, message = "Có lỗi khi tải dữ liệu" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetOrderStatistics()
        {
            try
            {
                var statistics = await _orderService.GetOrderStatisticsByStatusAsync();
                return Json(new { success = true, data = statistics });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading order statistics");
                return Json(new { success = false, message = "Có lỗi khi tải dữ liệu" });
            }
        }
    }
}
