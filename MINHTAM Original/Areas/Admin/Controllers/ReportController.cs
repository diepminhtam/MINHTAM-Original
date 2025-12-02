using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Models.ViewModels.Reports;
using MINHTAM_Original.Utilities.Authorization;
using System.Linq;

namespace MINHTAM_Original.Areas.Admin.Controllers;

[Area("Admin")]
[StaffOrAdmin]
public class ReportController : Controller
{
    private readonly ILogger<ReportController> _logger;
    private readonly ApplicationDbContext _context;

    private static readonly string[] RevenueOrderStatuses = new[]
    {
        OrderStatus.Pending.ToString(),
        OrderStatus.Confirmed.ToString(),
        OrderStatus.Packing.ToString(),
        OrderStatus.Processing.ToString(),
        OrderStatus.Shipping.ToString(),
        OrderStatus.Delivered.ToString()
    };

    public ReportController(ILogger<ReportController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    /// <summary>
    /// Báo cáo doanh thu - Admin & Staff
    /// </summary>
    public async Task<IActionResult> Revenue(DateTime? startDate, DateTime? endDate, string groupBy = "day")
    {
        var normalizedGroupBy = NormalizeGroupBy(groupBy);
        var today = DateTime.Today;
        var fromDate = (startDate ?? today.AddDays(-30)).Date;
        var toDate = (endDate ?? today).Date;

        if (fromDate > toDate)
        {
            (fromDate, toDate) = (toDate, fromDate);
        }

        var toDateInclusive = toDate.AddDays(1).AddTicks(-1);

        var revenueOrders = await _context.Orders
            .Where(o => o.OrderDate >= fromDate && o.OrderDate <= toDateInclusive && RevenueOrderStatuses.Contains(o.Status))
            .Select(o => new RevenueOrderData
            {
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount
            })
            .ToListAsync();

        var totalRevenue = revenueOrders.Sum(o => o.TotalAmount);
        var totalOrders = revenueOrders.Count;
        var averageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;

        var rangeLength = (int)(toDate - fromDate).TotalDays + 1;
        var previousRangeEndDate = fromDate.AddDays(-1);
        var previousRangeStartDate = previousRangeEndDate.AddDays(-rangeLength + 1);
        var previousRangeEnd = previousRangeEndDate.AddDays(1).AddTicks(-1);

        var previousRevenue = await _context.Orders
            .Where(o => o.OrderDate >= previousRangeStartDate && o.OrderDate <= previousRangeEnd && RevenueOrderStatuses.Contains(o.Status))
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

        var revenueGrowthPercentage = previousRevenue > 0
            ? (totalRevenue - previousRevenue) / previousRevenue * 100
            : totalRevenue > 0 ? 100 : 0;

        var breakdown = BuildRevenueBreakdown(revenueOrders, normalizedGroupBy);
        var series = breakdown.Select(row => new RevenueSeriesPoint
        {
            Label = row.Label,
            Revenue = row.Revenue,
            Orders = row.Orders,
            AverageOrderValue = row.AverageOrderValue,
            GrowthPercentage = row.GrowthPercentage
        }).ToList();

        var viewModel = new RevenueReportViewModel
        {
            StartDate = fromDate,
            EndDate = toDate,
            GroupBy = normalizedGroupBy,
            TotalRevenue = totalRevenue,
            TotalOrders = totalOrders,
            AverageOrderValue = averageOrderValue,
            RevenueGrowthPercentage = revenueGrowthPercentage,
            PreviousRevenue = previousRevenue,
            Breakdown = breakdown,
            Series = series
        };

        return View(viewModel);
    }

    /// <summary>
    /// Báo cáo sản phẩm bán chạy - Admin & Staff
    /// </summary>
    public async Task<IActionResult> TopProducts(DateTime? startDate, DateTime? endDate, int top = 10)
    {
        var today = DateTime.Today;
        var fromDate = (startDate ?? today.AddMonths(-1)).Date;
        var toDate = (endDate ?? today).Date;

        if (fromDate > toDate)
        {
            (fromDate, toDate) = (toDate, fromDate);
        }

        top = Math.Clamp(top, 5, 100);
        var toDateInclusive = toDate.AddDays(1).AddTicks(-1);

        var aggregates = await _context.OrderDetails
            .Where(od => od.Order.OrderDate >= fromDate && od.Order.OrderDate <= toDateInclusive && RevenueOrderStatuses.Contains(od.Order.Status))
            .GroupBy(od => od.ProductId)
            .Select(g => new TopProductAggregate
            {
                ProductId = g.Key,
                Quantity = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.TotalPrice)
            })
            .OrderByDescending(x => x.Quantity)
            .ThenByDescending(x => x.Revenue)
            .Take(top)
            .ToListAsync();

        var productIds = aggregates.Select(a => a.ProductId).ToList();
        var productInfo = productIds.Count == 0
            ? new Dictionary<int, ProductMetadata>()
            : await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .Select(p => new ProductMetadata
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    CategoryName = p.Category.CategoryName,
                    BrandName = p.Brand != null ? p.Brand.BrandName : null,
                    ImageUrl = p.ProductImages.Where(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault() ??
                               p.ProductImages.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl).FirstOrDefault() ??
                               "/images/no-image.svg",
                    UnitPrice = p.SalePrice ?? p.BasePrice
                })
                .ToDictionaryAsync(p => p.ProductId);

        var items = new List<TopProductItemViewModel>();
        for (int i = 0; i < aggregates.Count; i++)
        {
            var aggregate = aggregates[i];
            if (!productInfo.TryGetValue(aggregate.ProductId, out var metadata))
            {
                continue;
            }

            items.Add(new TopProductItemViewModel
            {
                Rank = i + 1,
                ProductId = aggregate.ProductId,
                ProductName = metadata.ProductName,
                CategoryName = metadata.CategoryName,
                BrandName = metadata.BrandName,
                ImageUrl = metadata.ImageUrl,
                QuantitySold = aggregate.Quantity,
                Revenue = aggregate.Revenue,
                UnitPrice = metadata.UnitPrice
            });
        }

        var totalRevenue = items.Sum(i => i.Revenue);
        var totalQuantity = items.Sum(i => i.QuantitySold);
        var averageRevenuePerProduct = items.Count > 0 ? totalRevenue / items.Count : 0;

        var viewModel = new TopProductReportViewModel
        {
            StartDate = fromDate,
            EndDate = toDate,
            Top = top,
            TotalRevenue = totalRevenue,
            TotalQuantity = totalQuantity,
            AverageRevenuePerProduct = averageRevenuePerProduct,
            Items = items,
            ChartData = items.Select(i => new TopProductChartItem
            {
                Label = i.ProductName,
                Quantity = i.QuantitySold,
                Revenue = i.Revenue
            }).ToList()
        };

        return View(viewModel);
    }

    /// <summary>
    /// Báo cáo khách hàng - Admin only
    /// </summary>
    [AdminOnly]
    public async Task<IActionResult> Customers(string sortBy = "totalSpent", string customerType = "all", string status = "all")
    {
        var normalizedSort = NormalizeCustomerSort(sortBy);
        var normalizedCustomerType = NormalizeCustomerType(customerType);
        var normalizedStatus = NormalizeCustomerStatus(status);

        var customerAggregates = await _context.Users
            .Where(u => u.RoleId == (int)RoleType.Customer)
            .Select(u => new CustomerAggregate
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                IsActive = u.IsActive,
                RegisteredDate = u.CreatedDate,
                TotalOrders = u.Orders.Count(o => RevenueOrderStatuses.Contains(o.Status)),
                TotalSpent = u.Orders.Where(o => RevenueOrderStatuses.Contains(o.Status)).Sum(o => (decimal?)o.TotalAmount) ?? 0,
                LastOrderDate = u.Orders.Where(o => RevenueOrderStatuses.Contains(o.Status)).Max(o => (DateTime?)o.OrderDate)
            })
            .ToListAsync();

        var items = customerAggregates
            .Select(c => new CustomerReportItem
            {
                CustomerId = c.UserId,
                FullName = c.FullName,
                Email = c.Email,
                Phone = c.Phone,
                OrderCount = c.TotalOrders,
                TotalSpent = c.TotalSpent,
                AverageOrderValue = c.TotalOrders > 0 ? c.TotalSpent / c.TotalOrders : 0,
                LastOrderDate = c.LastOrderDate,
                RegisteredDate = c.RegisteredDate,
                Segment = GetCustomerSegment(c.TotalSpent),
                IsActive = c.IsActive
            })
            .ToList();

        if (normalizedCustomerType != "all")
        {
            items = items.Where(i => MatchesCustomerType(i.TotalSpent, normalizedCustomerType)).ToList();
        }

        if (normalizedStatus != "all")
        {
            var isActiveTarget = normalizedStatus == "active";
            items = items.Where(i => i.IsActive == isActiveTarget).ToList();
        }

        items = normalizedSort switch
        {
            "orderCount" => items
                .OrderByDescending(i => i.OrderCount)
                .ThenByDescending(i => i.TotalSpent)
                .ToList(),
            "lastOrder" => items
                .OrderByDescending(i => i.LastOrderDate ?? DateTime.MinValue)
                .ToList(),
            "registerDate" => items
                .OrderByDescending(i => i.RegisteredDate)
                .ToList(),
            _ => items
                .OrderByDescending(i => i.TotalSpent)
                .ThenByDescending(i => i.OrderCount)
                .ToList()
        };

        for (int i = 0; i < items.Count; i++)
        {
            items[i].Rank = i + 1;
        }

        var now = DateTime.Now;
        var customersWithOrders = items.Count(i => i.OrderCount > 0);
        var returningCustomers = items.Count(i => i.OrderCount > 1);
        var viewModel = new CustomerReportViewModel
        {
            SortBy = normalizedSort,
            CustomerType = normalizedCustomerType,
            Status = normalizedStatus,
            TotalCustomers = items.Count,
            NewCustomersThisMonth = items.Count(i => i.RegisteredDate.Year == now.Year && i.RegisteredDate.Month == now.Month),
            ReturningRate = customersWithOrders > 0 ? (decimal)returningCustomers / customersWithOrders * 100 : 0,
            AverageCustomerLifetimeValue = items.Count > 0 ? items.Average(i => i.TotalSpent) : 0,
            Items = items
        };

        return View(viewModel);
    }

    /// <summary>
    /// Báo cáo tồn kho - Admin & Staff
    /// </summary>
    public async Task<IActionResult> Inventory(string filter = "all", int? categoryId = null, int? brandId = null)
    {
        var productDataQuery = _context.Products
            .AsNoTracking()
            .Select(p => new InventoryProductData
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                SKU = p.SKU,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.CategoryName,
                BrandId = p.BrandId,
                BrandName = p.Brand != null ? p.Brand.BrandName : null,
                Stock = p.ProductVariants.Where(v => v.IsActive).Sum(v => (int?)v.Stock) ?? p.TotalStock,
                Sold = p.TotalSold,
                CostPrice = p.CostPrice ?? p.BasePrice,
                SalePrice = p.SalePrice ?? p.BasePrice
            });

        if (categoryId.HasValue)
        {
            productDataQuery = productDataQuery.Where(p => p.CategoryId == categoryId.Value);
        }

        if (brandId.HasValue)
        {
            productDataQuery = productDataQuery.Where(p => p.BrandId == brandId.Value);
        }

        var productData = await productDataQuery.ToListAsync();

        var filteredProducts = filter switch
        {
            "outOfStock" => productData.Where(p => p.Stock <= 0),
            "lowStock" => productData.Where(p => p.Stock > 0 && p.Stock < 10),
            "inStock" => productData.Where(p => p.Stock >= 10 && p.Stock <= 100),
            "overStock" => productData.Where(p => p.Stock > 100),
            _ => productData.AsEnumerable()
        };

        var summaryProducts = filteredProducts.ToList();
        var totalProducts = summaryProducts.Count;
        var outOfStockCount = summaryProducts.Count(p => p.Stock <= 0);
        var lowStockCount = summaryProducts.Count(p => p.Stock > 0 && p.Stock < 10);
        var overStockCount = summaryProducts.Count(p => p.Stock > 100);
        var totalInventoryValue = summaryProducts.Sum(p => p.CostPrice * p.Stock);

        var items = summaryProducts
            .OrderByDescending(p => p.Stock)
            .Select(p => new InventoryItemViewModel
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                SKU = p.SKU,
                CategoryName = p.CategoryName ?? "Không xác định",
                BrandName = p.BrandName,
                Stock = p.Stock,
                Sold = p.Sold,
                CostPrice = p.CostPrice,
                SalePrice = p.SalePrice,
                InventoryValue = p.CostPrice * p.Stock,
                Status = p.Stock <= 0 ? "Hết hàng" : p.Stock < 10 ? "Sắp hết" : p.Stock > 100 ? "Tồn kho nhiều" : "Còn hàng"
            })
            .ToList();

        var statusDistribution = new List<InventoryStatusDistributionItem>
        {
            new() { Label = "Hết hàng", Value = outOfStockCount, Color = "rgba(255, 99, 132, 0.8)" },
            new() { Label = "Sắp hết", Value = lowStockCount, Color = "rgba(255, 206, 86, 0.8)" },
            new() { Label = "Còn hàng", Value = summaryProducts.Count(p => p.Stock >= 10 && p.Stock <= 100), Color = "rgba(75, 192, 192, 0.8)" },
            new() { Label = "Tồn nhiều", Value = overStockCount, Color = "rgba(54, 162, 235, 0.8)" }
        };

        var categoryValues = summaryProducts
            .GroupBy(p => p.CategoryName ?? "Khác")
            .Select(g => new InventoryCategoryValueItem
            {
                Label = g.Key,
                Value = g.Sum(p => p.CostPrice * p.Stock)
            })
            .OrderByDescending(g => g.Value)
            .ToList();

        var viewModel = new InventoryReportViewModel
        {
            Filter = filter,
            CategoryId = categoryId,
            BrandId = brandId,
            TotalProducts = totalProducts,
            OutOfStockCount = outOfStockCount,
            LowStockCount = lowStockCount,
            OverStockCount = overStockCount,
            TotalInventoryValue = totalInventoryValue,
            StatusDistribution = statusDistribution,
            CategoryValues = categoryValues,
            Items = items
        };

        var categories = await _context.Categories.OrderBy(c => c.CategoryName).AsNoTracking().ToListAsync();
        var brands = await _context.Brands.OrderBy(b => b.BrandName).AsNoTracking().ToListAsync();

        ViewBag.Categories = categories;
        ViewBag.Brands = brands;

        return View(viewModel);
    }

    /// <summary>
    /// Export báo cáo doanh thu - Admin & Staff
    /// </summary>
    [HttpPost]
    public IActionResult ExportRevenueExcel(DateTime? startDate, DateTime? endDate)
    {
        // TODO: Implement Excel export using ClosedXML or EPPlus
        // - Generate Excel file with revenue data
        // - Include charts and summary
        
        _logger.LogInformation("Export revenue report: {StartDate} - {EndDate}", startDate, endDate);
        
        return File(Array.Empty<byte>(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "revenue_report.xlsx");
    }

    /// <summary>
    /// Export báo cáo sản phẩm bán chạy - Admin & Staff
    /// </summary>
    [HttpPost]
    public IActionResult ExportTopProductsExcel(DateTime? startDate, DateTime? endDate)
    {
        // TODO: Implement Excel export for top products
        
        _logger.LogInformation("Export top products report: {StartDate} - {EndDate}", startDate, endDate);
        
        return File(Array.Empty<byte>(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "top_products_report.xlsx");
    }

    /// <summary>
    /// Export báo cáo khách hàng - Admin only
    /// </summary>
    [HttpPost]
    [AdminOnly]
    public IActionResult ExportCustomersExcel()
    {
        // TODO: Implement Excel export for customers
        
        _logger.LogInformation("Export customers report");
        
        return File(Array.Empty<byte>(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "customers_report.xlsx");
    }

    /// <summary>
    /// Export báo cáo tồn kho - Admin & Staff
    /// </summary>
    [HttpPost]
    public IActionResult ExportInventoryExcel(string filter = "all")
    {
        // TODO: Implement Excel export for inventory
        
        _logger.LogInformation("Export inventory report: {Filter}", filter);
        
        return File(Array.Empty<byte>(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "inventory_report.xlsx");
    }

    private static string NormalizeGroupBy(string groupBy)
    {
        return groupBy?.ToLower() switch
        {
            "week" => "week",
            "month" => "month",
            "year" => "year",
            _ => "day"
        };
    }

    private static List<RevenueBreakdownRow> BuildRevenueBreakdown(IEnumerable<RevenueOrderData> orders, string groupBy)
    {
        var normalizedGroupBy = NormalizeGroupBy(groupBy);
        var groupedRows = orders
            .GroupBy(o => GetGroupSortKey(o.OrderDate, normalizedGroupBy))
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var revenue = g.Sum(x => x.TotalAmount);
                var orderCount = g.Count();
                return new RevenueBreakdownRow
                {
                    Label = FormatGroupLabel(g.Key, normalizedGroupBy),
                    Orders = orderCount,
                    Revenue = revenue,
                    AverageOrderValue = orderCount > 0 ? revenue / orderCount : 0
                };
            })
            .ToList();

        decimal? previousRevenue = null;
        foreach (var row in groupedRows)
        {
            row.GrowthPercentage = previousRevenue.HasValue && previousRevenue.Value > 0
                ? (row.Revenue - previousRevenue.Value) / previousRevenue.Value * 100
                : 0;
            previousRevenue = row.Revenue;
        }

        return groupedRows;
    }

    private static DateTime GetGroupSortKey(DateTime date, string groupBy)
    {
        var localDate = date.Date;
        return groupBy switch
        {
            "week" =>
                localDate.AddDays(-((7 + (int)localDate.DayOfWeek - (int)DayOfWeek.Monday) % 7)),
            "month" => new DateTime(localDate.Year, localDate.Month, 1),
            "year" => new DateTime(localDate.Year, 1, 1),
            _ => localDate
        };
    }

    private static string FormatGroupLabel(DateTime sortKey, string groupBy)
    {
        return groupBy switch
        {
            "week" =>
                $"Tuần {sortKey:dd/MM} - {sortKey.AddDays(6):dd/MM}",
            "month" => $"Tháng {sortKey:MM/yyyy}",
            "year" => $"Năm {sortKey:yyyy}",
            _ => sortKey.ToString("dd/MM")
        };
    }

    private static string NormalizeCustomerSort(string sortBy)
    {
        return sortBy?.ToLower() switch
        {
            "ordercount" => "orderCount",
            "lastorder" => "lastOrder",
            "registerdate" => "registerDate",
            _ => "totalSpent"
        };
    }

    private static string NormalizeCustomerType(string customerType)
    {
        return customerType?.ToLower() switch
        {
            "vip" => "vip",
            "regular" => "regular",
            "new" => "new",
            _ => "all"
        };
    }

    private static string NormalizeCustomerStatus(string status)
    {
        return status?.ToLower() switch
        {
            "active" => "active",
            "inactive" => "inactive",
            _ => "all"
        };
    }

    private static bool MatchesCustomerType(decimal totalSpent, string customerType)
    {
        return customerType switch
        {
            "vip" => totalSpent >= 10_000_000m,
            "regular" => totalSpent >= 5_000_000m && totalSpent < 10_000_000m,
            "new" => totalSpent < 5_000_000m,
            _ => true
        };
    }

    private static string GetCustomerSegment(decimal totalSpent)
    {
        if (totalSpent >= 10_000_000m)
        {
            return "VIP";
        }

        if (totalSpent >= 5_000_000m)
        {
            return "Thường xuyên";
        }

        return "Mới";
    }

            private sealed class InventoryProductData
            {
                public int ProductId { get; set; }
                public string ProductName { get; set; } = string.Empty;
                public string SKU { get; set; } = string.Empty;
                public int CategoryId { get; set; }
                public string? CategoryName { get; set; }
                public int? BrandId { get; set; }
                public string? BrandName { get; set; }
                public int Stock { get; set; }
                public int Sold { get; set; }
                public decimal CostPrice { get; set; }
                public decimal SalePrice { get; set; }
            }

            private sealed class RevenueOrderData
            {
                public DateTime OrderDate { get; set; }
                public decimal TotalAmount { get; set; }
            }

            private sealed class TopProductAggregate
            {
                public int ProductId { get; set; }
                public int Quantity { get; set; }
                public decimal Revenue { get; set; }
            }

            private sealed class ProductMetadata
            {
                public int ProductId { get; set; }
                public string ProductName { get; set; } = string.Empty;
                public string CategoryName { get; set; } = string.Empty;
                public string? BrandName { get; set; }
                public string ImageUrl { get; set; } = string.Empty;
                public decimal UnitPrice { get; set; }
            }

            private sealed class CustomerAggregate
            {
                public int UserId { get; set; }
                public string FullName { get; set; } = string.Empty;
                public string Email { get; set; } = string.Empty;
                public string? Phone { get; set; }
                public bool IsActive { get; set; }
                public DateTime RegisteredDate { get; set; }
                public int TotalOrders { get; set; }
                public decimal TotalSpent { get; set; }
                public DateTime? LastOrderDate { get; set; }
            }
}
