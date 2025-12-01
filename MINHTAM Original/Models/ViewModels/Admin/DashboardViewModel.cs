using MINHTAM_Original.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels.Admin;

public class DashboardViewModel
{
    public DashboardStatistics Statistics { get; set; } = new();
    public List<RecentOrder> RecentOrders { get; set; } = new();
    public List<TopProduct> TopProducts { get; set; } = new();
    public RevenueChart RevenueData { get; set; } = new();
}

public class DashboardStatistics
{
    public decimal TodayRevenue { get; set; }
    public decimal MonthRevenue { get; set; }
    public decimal YearRevenue { get; set; }
    
    public int TodayOrders { get; set; }
    public int MonthOrders { get; set; }
    public int PendingOrders { get; set; }
    
    public int TotalProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public int LowStockProducts { get; set; }
    
    public int TotalCustomers { get; set; }
    public int NewCustomersThisMonth { get; set; }
    
    public int TotalReviews { get; set; }
    public int PendingReviews { get; set; }
}

public class RecentOrder
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
}

public class TopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int TotalSold { get; set; }
    public decimal Revenue { get; set; }
}

public class RevenueChart
{
    public List<string> Labels { get; set; } = new(); // Tháng/Ngày
    public List<decimal> Data { get; set; } = new(); // Doanh thu
}
