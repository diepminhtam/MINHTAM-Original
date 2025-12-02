using System;
using System.Collections.Generic;

namespace MINHTAM_Original.Models.ViewModels.Reports
{
    public class TopProductReportViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Top { get; set; } = 10;
        public decimal TotalRevenue { get; set; }
        public int TotalQuantity { get; set; }
        public decimal AverageRevenuePerProduct { get; set; }
        public List<TopProductItemViewModel> Items { get; set; } = new();
        public List<TopProductChartItem> ChartData { get; set; } = new();
    }

    public class TopProductItemViewModel
    {
        public int Rank { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? BrandName { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class TopProductChartItem
    {
        public string Label { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
    }
}
