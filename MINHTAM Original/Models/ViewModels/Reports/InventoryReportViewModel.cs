using System.Collections.Generic;

namespace MINHTAM_Original.Models.ViewModels.Reports
{
    public class InventoryReportViewModel
    {
        public string Filter { get; set; } = "all";
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }

        public int TotalProducts { get; set; }
        public int OutOfStockCount { get; set; }
        public int LowStockCount { get; set; }
        public int OverStockCount { get; set; }
        public decimal TotalInventoryValue { get; set; }

        public List<InventoryStatusDistributionItem> StatusDistribution { get; set; } = new();
        public List<InventoryCategoryValueItem> CategoryValues { get; set; } = new();
        public List<InventoryItemViewModel> Items { get; set; } = new();
    }

    public class InventoryStatusDistributionItem
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }
        public string Color { get; set; } = "#4e73df";
    }

    public class InventoryCategoryValueItem
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    public class InventoryItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? BrandName { get; set; }
        public int Stock { get; set; }
        public int Sold { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public decimal InventoryValue { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
