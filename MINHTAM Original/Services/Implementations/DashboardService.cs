using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities;

namespace MINHTAM_Original.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(ApplicationDbContext context, ILogger<DashboardService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DashboardStatisticsDTO> GetDashboardStatisticsAsync()
        {
            var today = DateTime.Today;
            var thisMonthStart = new DateTime(today.Year, today.Month, 1);
            var thisYearStart = new DateTime(today.Year, 1, 1);

            // Today and Month Orders
            var todayOrders = await _context.Orders.CountAsync(o => o.OrderDate >= DateTime.Today);
            var monthOrders = await _context.Orders.CountAsync(o => o.OrderDate >= thisMonthStart);

            // Today, Month, and Year Revenue
            var todayRevenue = await _context.Orders
                .Where(o => o.Status == nameof(OrderStatus.Delivered) && o.OrderDate >= DateTime.Today)
                .SumAsync(o => o.TotalAmount);
            var monthRevenue = await _context.Orders
                .Where(o => o.Status == nameof(OrderStatus.Delivered) && o.OrderDate >= thisMonthStart)
                .SumAsync(o => o.TotalAmount);
            var yearRevenue = await _context.Orders
                .Where(o => o.Status == nameof(OrderStatus.Delivered) && o.OrderDate >= thisYearStart)
                .SumAsync(o => o.TotalAmount);

            // Total Customers
            var totalCustomers = await _context.Users.CountAsync();
            var newCustomersThisMonth = await _context.Users.CountAsync(u => u.CreatedDate >= thisMonthStart);

            // Total Products
            var totalProducts = await _context.Products.CountAsync();
            var outOfStockProducts = await _context.Products.CountAsync(p => p.TotalStock == 0 && p.IsActive);
            var lowStockProducts = await _context.Products.CountAsync(p => p.TotalStock > 0 && p.TotalStock < 10 && p.IsActive);

            // Pending and Processing Orders
            var pendingOrders = await _context.Orders.CountAsync(o => o.Status == nameof(OrderStatus.Pending));
            var processingOrders = await _context.Orders.CountAsync(o => o.Status == nameof(OrderStatus.Processing));

            // Review statistics
            var totalReviews = await _context.Reviews.CountAsync();
            var pendingReviews = await _context.Reviews.CountAsync(r => !r.IsApproved);

            // Last 7 Days Revenue
            var last7DaysRevenue = await GetDailyRevenueAsync(DateTime.Today.AddDays(-6), DateTime.Today);

            // Top Selling Products
            var topSellingProducts = await GetTopSellingProductsAsync(5);

            // Recent Orders
            var recentOrders = await GetRecentOrdersAsync(10);

            return new DashboardStatisticsDTO
            {
                TodayOrders = todayOrders,
                MonthOrders = monthOrders,
                TodayRevenue = todayRevenue,
                MonthRevenue = monthRevenue,
                YearRevenue = yearRevenue,
                TotalCustomers = totalCustomers,
                NewCustomersThisMonth = newCustomersThisMonth,
                TotalProducts = totalProducts,
                OutOfStockProducts = outOfStockProducts,
                LowStockProducts = lowStockProducts,
                PendingOrders = pendingOrders,
                ProcessingOrders = processingOrders,
                TotalReviews = totalReviews,
                PendingReviews = pendingReviews,
                Last7DaysRevenue = last7DaysRevenue,
                TopSellingProducts = topSellingProducts,
                RecentOrders = recentOrders
            };
        }

        public async Task<SalesReportDTO> GetSalesReportAsync(DateTime fromDate, DateTime toDate)
        {
            return await GenerateSalesReportAsync(fromDate, toDate);
        }

        public async Task<List<TopProductDTO>> GetTopSellingProductsAsync(int count = 10, DateTime? fromDate = null, DateTime? toDate = null)
        {
            fromDate ??= DateTime.Today.AddMonths(-3);
            toDate ??= DateTime.Today;

            var topProducts = await _context.OrderDetails
                .Include(od => od.Order)
                .Include(od => od.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                        .ThenInclude(p => p.ProductImages)
                .Where(od => od.Order.OrderDate >= fromDate && od.Order.OrderDate <= toDate && od.Order.Status == nameof(OrderStatus.Delivered))
                .GroupBy(od => new { od.ProductVariant.ProductId, od.ProductVariant.Product.ProductName })
                .Select(g => new TopProductDTO
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    ProductImage = g.First().ProductVariant.Product.ProductImages.FirstOrDefault(i => i.IsMain) != null 
                        ? g.First().ProductVariant.Product.ProductImages.FirstOrDefault(i => i.IsMain)!.ImageUrl 
                        : "/images/no-image.svg",
                    TotalQuantitySold = g.Sum(od => od.Quantity),
                    TotalRevenue = g.Sum(od => od.Quantity * od.UnitPrice)
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(count)
                .ToListAsync();

            return topProducts;
        }

        public async Task<List<DailyRevenueDTO>> GetDailyRevenueAsync(DateTime fromDate, DateTime toDate)
        {
            var orders = await _context.Orders
                .Where(o => o.Status == nameof(OrderStatus.Delivered) && o.OrderDate >= fromDate && o.OrderDate <= toDate)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new DailyRevenueDTO
                {
                    Date = g.Key,
                    Revenue = g.Sum(o => o.TotalAmount),
                    OrderCount = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return orders;
        }

        public async Task<List<CategoryRevenueDTO>> GetRevenueByCategoryAsync(DateTime fromDate, DateTime toDate)
        {
            var categoryRevenue = await _context.Categories
                .Select(c => new CategoryRevenueDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Revenue = c.Products
                        .SelectMany(p => p.ProductVariants)
                        .SelectMany(pv => pv.OrderDetails)
                        .Where(od => od.Order.Status == nameof(OrderStatus.Delivered) 
                                  && od.Order.OrderDate >= fromDate 
                                  && od.Order.OrderDate <= toDate)
                        .Sum(od => od.Quantity * od.UnitPrice),
                    ProductsSold = c.Products
                        .SelectMany(p => p.ProductVariants)
                        .SelectMany(pv => pv.OrderDetails)
                        .Where(od => od.Order.Status == nameof(OrderStatus.Delivered) 
                                  && od.Order.OrderDate >= fromDate 
                                  && od.Order.OrderDate <= toDate)
                        .Sum(od => od.Quantity),
                    OrderCount = c.Products
                        .SelectMany(p => p.ProductVariants)
                        .SelectMany(pv => pv.OrderDetails)
                        .Where(od => od.Order.Status == nameof(OrderStatus.Delivered) 
                                  && od.Order.OrderDate >= fromDate 
                                  && od.Order.OrderDate <= toDate)
                        .Select(od => od.OrderId)
                        .Distinct()
                        .Count()
                })
                .Where(c => c.Revenue > 0)
                .OrderByDescending(c => c.Revenue)
                .ToListAsync();

            return categoryRevenue;
        }

        public async Task<List<CategoryStatisticDTO>> GetCategoryStatisticsAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.Products)
                .Select(c => new CategoryStatisticDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    TotalProducts = c.Products.Count,
                    ActiveProducts = c.Products.Count(p => p.IsActive),
                    TotalRevenue = c.Products
                        .SelectMany(p => p.ProductVariants)
                        .SelectMany(pv => pv.OrderDetails)
                        .Where(od => od.Order.Status == nameof(OrderStatus.Delivered))
                        .Sum(od => od.Quantity * od.UnitPrice),
                    TotalSold = c.Products
                        .SelectMany(p => p.ProductVariants)
                        .SelectMany(pv => pv.OrderDetails)
                        .Where(od => od.Order.Status == nameof(OrderStatus.Delivered))
                        .Sum(od => od.Quantity)
                })
                .OrderByDescending(x => x.TotalRevenue)
                .ToListAsync();

            return categories;
        }

        public async Task<List<BrandStatisticDTO>> GetBrandStatisticsAsync()
        {
            var brands = await _context.Brands
                .Include(b => b.Products)
                .Select(b => new BrandStatisticDTO
                {
                    BrandId = b.BrandId,
                    BrandName = b.BrandName,
                    TotalProducts = b.Products.Count,
                    ActiveProducts = b.Products.Count(p => p.IsActive),
                    TotalRevenue = b.Products
                        .SelectMany(p => p.ProductVariants)
                        .SelectMany(pv => pv.OrderDetails)
                        .Where(od => od.Order.Status == nameof(OrderStatus.Delivered))
                        .Sum(od => od.Quantity * od.UnitPrice),
                    TotalSold = b.Products
                        .SelectMany(p => p.ProductVariants)
                        .SelectMany(pv => pv.OrderDetails)
                        .Where(od => od.Order.Status == nameof(OrderStatus.Delivered))
                        .Sum(od => od.Quantity)
                })
                .OrderByDescending(x => x.TotalRevenue)
                .ToListAsync();

            return brands;
        }

        public async Task<List<OrderListDTO>> GetRecentOrdersAsync(int count = 10)
        {
            return await _context.Orders
                .Include(o => o.OrderDetails)
                .OrderByDescending(o => o.OrderDate)
                .Take(count)
                .Select(o => new OrderListDTO
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    OrderDate = o.OrderDate,
                    Status = Enum.Parse<OrderStatus>(o.Status),
                    StatusDisplay = EnumMapper.GetDisplayName(Enum.Parse<OrderStatus>(o.Status)),
                    PaymentMethod = Enum.Parse<PaymentMethod>(o.PaymentMethod),
                    PaymentMethodDisplay = EnumMapper.GetDisplayName(Enum.Parse<PaymentMethod>(o.PaymentMethod)),
                    TotalAmount = o.TotalAmount,
                    TotalItems = o.OrderDetails.Sum(od => od.Quantity),
                    RecipientName = o.RecipientName,
                    RecipientPhone = o.RecipientPhone,
                    IsPaid = o.PaymentStatus == nameof(PaymentStatus.Paid)
                })
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetOrderCountByStatusAsync()
        {
            return await GetOrderStatusDistributionAsync();
        }

        public async Task<List<ProductReviewSummaryDTO>> GetTopRatedProductsAsync(int topCount = 10)
        {
            var products = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Reviews)
                .Where(p => p.IsActive && p.Reviews.Any(r => r.IsApproved))
                .Select(p => new
                {
                    Product = p,
                    AverageRating = p.Reviews.Where(r => r.IsApproved).Average(r => (int)r.Rating),
                    ReviewCount = p.Reviews.Count(r => r.IsApproved)
                })
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewCount)
                .Take(topCount)
                .ToListAsync();

            return products.Select(x => new ProductReviewSummaryDTO
            {
                ProductId = x.Product.ProductId,
                ProductName = x.Product.ProductName,
                ProductImage = x.Product.ProductImages.FirstOrDefault(i => i.IsMain) != null 
                    ? x.Product.ProductImages.FirstOrDefault(i => i.IsMain)!.ImageUrl 
                    : "/images/no-image.svg",
                TotalReviews = x.ReviewCount,
                AverageRating = Math.Round(x.AverageRating, 1),
                FiveStarCount = x.Product.Reviews.Count(r => r.IsApproved && r.Rating == 5),
                FourStarCount = x.Product.Reviews.Count(r => r.IsApproved && r.Rating == 4),
                ThreeStarCount = x.Product.Reviews.Count(r => r.IsApproved && r.Rating == 3),
                TwoStarCount = x.Product.Reviews.Count(r => r.IsApproved && r.Rating == 2),
                OneStarCount = x.Product.Reviews.Count(r => r.IsApproved && r.Rating == 1)
            }).ToList();
        }

        public async Task<List<ProductCardDTO>> GetLowStockProductsAsync(int threshold = 10)
        {
            return await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Reviews)
                .Include(p => p.ProductVariants)
                .Where(p => p.IsActive && p.TotalStock < threshold && p.TotalStock > 0)
                .OrderBy(p => p.TotalStock)
                .Select(p => new ProductCardDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Slug = p.Slug,
                    ShortDescription = p.ShortDescription,
                    BasePrice = p.BasePrice,
                    SalePrice = p.SalePrice,
                    MainImageUrl = p.ProductImages.FirstOrDefault(i => i.IsMain) != null 
                        ? p.ProductImages.FirstOrDefault(i => i.IsMain)!.ImageUrl 
                        : "/images/no-image.jpg",
                    IsFeatured = p.IsFeatured,
                    IsNew = p.IsNew,
                    IsBestSeller = p.IsBestSeller,
                    TotalSold = p.TotalSold,
                    AverageRating = p.Reviews.Any(r => r.IsApproved) 
                        ? Math.Round(p.Reviews.Where(r => r.IsApproved).Average(r => r.Rating), 1) 
                        : 0,
                    TotalReviews = p.Reviews.Count(r => r.IsApproved),
                    AvailableSizes = p.ProductVariants.Where(pv => pv.Stock > 0).Select(pv => pv.Size).Distinct().ToList(),
                    AvailableColors = p.ProductVariants.Where(pv => pv.Stock > 0).Select(pv => pv.Color).Distinct().ToList()
                })
                .ToListAsync();
        }

        public async Task<List<ProductCardDTO>> GetOutOfStockProductsAsync()
        {
            return await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Reviews)
                .Include(p => p.ProductVariants)
                .Where(p => p.TotalStock == 0)
                .OrderByDescending(p => p.UpdatedDate)
                .Select(p => new ProductCardDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Slug = p.Slug,
                    ShortDescription = p.ShortDescription,
                    BasePrice = p.BasePrice,
                    SalePrice = p.SalePrice,
                    MainImageUrl = p.ProductImages.FirstOrDefault(i => i.IsMain) != null 
                        ? p.ProductImages.FirstOrDefault(i => i.IsMain)!.ImageUrl 
                        : "/images/no-image.jpg",
                    IsFeatured = p.IsFeatured,
                    IsNew = p.IsNew,
                    IsBestSeller = p.IsBestSeller,
                    TotalSold = p.TotalSold,
                    AverageRating = p.Reviews.Any(r => r.IsApproved) 
                        ? Math.Round(p.Reviews.Where(r => r.IsApproved).Average(r => r.Rating), 1) 
                        : 0,
                    TotalReviews = p.Reviews.Count(r => r.IsApproved),
                    AvailableSizes = p.ProductVariants.Where(pv => pv.Stock > 0).Select(pv => pv.Size).Distinct().ToList(),
                    AvailableColors = p.ProductVariants.Where(pv => pv.Stock > 0).Select(pv => pv.Color).Distinct().ToList()
                })
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetOrderStatusDistributionAsync()
        {
            var distribution = await _context.Orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            return distribution.ToDictionary(
                x => EnumMapper.GetDisplayName(Enum.Parse<OrderStatus>(x.Status)),
                x => x.Count
            );
        }

        public async Task<Dictionary<string, decimal>> GetPaymentMethodDistributionAsync()
        {
            var total = await _context.Orders.CountAsync();
            if (total == 0) return new Dictionary<string, decimal>();

            var distribution = await _context.Orders
                .GroupBy(o => o.PaymentMethod)
                .Select(g => new { Method = g.Key, Count = g.Count() })
                .ToListAsync();

            return distribution.ToDictionary(
                x => EnumMapper.GetDisplayName(Enum.Parse<PaymentMethod>(x.Method)),
                x => Math.Round((x.Count * 100.0m / total), 2)
            );
        }

        public async Task<byte[]> ExportSalesReportAsync(DateTime fromDate, DateTime toDate)
        {
            var report = await GenerateSalesReportAsync(fromDate, toDate);
            
            // Simple CSV export - can be enhanced with EPPlus for Excel
            var csv = new System.Text.StringBuilder();
            csv.AppendLine($"Sales Report from {fromDate:dd/MM/yyyy} to {toDate:dd/MM/yyyy}");
            csv.AppendLine();
            csv.AppendLine($"Total Orders,{report.TotalOrders}");
            csv.AppendLine($"Completed Orders,{report.CompletedOrders}");
            csv.AppendLine($"Cancelled Orders,{report.CancelledOrders}");
            csv.AppendLine($"Pending Orders,{report.PendingOrders}");
            csv.AppendLine($"Total Revenue,{report.TotalRevenue:N0}");
            csv.AppendLine($"Total Discount,{report.TotalDiscount:N0}");
            csv.AppendLine($"Total Shipping Fee,{report.TotalShippingFee:N0}");
            csv.AppendLine($"Total Items Sold,{report.TotalItemsSold}");
            csv.AppendLine($"Average Order Value,{report.AverageOrderValue:N0}");

            return System.Text.Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<SalesReportDTO> GenerateSalesReportAsync(DateTime fromDate, DateTime toDate)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.OrderDate >= fromDate && o.OrderDate <= toDate)
                .ToListAsync();

            var completedOrders = orders.Where(o => o.Status == nameof(OrderStatus.Delivered)).ToList();

            return new SalesReportDTO
            {
                FromDate = fromDate,
                ToDate = toDate,
                TotalOrders = orders.Count,
                CompletedOrders = completedOrders.Count,
                CancelledOrders = orders.Count(o => o.Status == nameof(OrderStatus.Cancelled)),
                PendingOrders = orders.Count(o => o.Status == nameof(OrderStatus.Pending)),
                TotalRevenue = completedOrders.Sum(o => o.TotalAmount),
                TotalDiscount = completedOrders.Sum(o => o.DiscountAmount),
                TotalShippingFee = completedOrders.Sum(o => o.ShippingFee),
                TotalItemsSold = completedOrders.SelectMany(o => o.OrderDetails).Sum(od => od.Quantity),
                AverageOrderValue = completedOrders.Any() ? completedOrders.Average(o => o.TotalAmount) : 0m
            };
        }
    }
}





