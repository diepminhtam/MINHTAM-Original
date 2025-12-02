using System;
using System.Collections.Generic;

namespace MINHTAM_Original.Models.ViewModels.Reports
{
    public class RevenueReportViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string GroupBy { get; set; } = "day";
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public decimal RevenueGrowthPercentage { get; set; }
        public decimal PreviousRevenue { get; set; }
        public List<RevenueSeriesPoint> Series { get; set; } = new();
        public List<RevenueBreakdownRow> Breakdown { get; set; } = new();
    }

    public class RevenueSeriesPoint
    {
        public string Label { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public decimal GrowthPercentage { get; set; }
    }

    public class RevenueBreakdownRow
    {
        public string Label { get; set; } = string.Empty;
        public int Orders { get; set; }
        public decimal Revenue { get; set; }
        public decimal AverageOrderValue { get; set; }
        public decimal GrowthPercentage { get; set; }
    }
}
