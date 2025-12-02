using System;
using System.Collections.Generic;

namespace MINHTAM_Original.Models.ViewModels.Reports
{
    public class CustomerReportViewModel
    {
        public string SortBy { get; set; } = "totalSpent";
        public string CustomerType { get; set; } = "all";
        public string Status { get; set; } = "all";
        public int TotalCustomers { get; set; }
        public int NewCustomersThisMonth { get; set; }
        public decimal ReturningRate { get; set; }
        public decimal AverageCustomerLifetimeValue { get; set; }
        public List<CustomerReportItem> Items { get; set; } = new();
    }

    public class CustomerReportItem
    {
        public int Rank { get; set; }
        public int CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AverageOrderValue { get; set; }
        public DateTime? LastOrderDate { get; set; }
        public DateTime RegisteredDate { get; set; }
        public string Segment { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
