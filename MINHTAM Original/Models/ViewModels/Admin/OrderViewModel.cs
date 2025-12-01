using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;

namespace MINHTAM_Original.Models.ViewModels.Admin;

public class AdminOrderListViewModel
{
    public List<Order> Orders { get; set; } = new();
    public OrderFilterViewModel Filter { get; set; } = new();
    public PaginationViewModel Pagination { get; set; } = new();
}

public class OrderFilterViewModel
{
    public OrderStatus? Status { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? SearchQuery { get; set; } // Tìm theo mã đơn, tên KH, SĐT
}

public class AdminOrderDetailViewModel
{
    public Order Order { get; set; } = null!;
    public List<OrderDetail> OrderDetails { get; set; } = new();
    public Address? ShippingAddress { get; set; }
    public User Customer { get; set; } = null!;
    public List<OrderStatusHistory> StatusHistory { get; set; } = new();
}

public class UpdateOrderStatusViewModel
{
    public int OrderId { get; set; }
    public OrderStatus NewStatus { get; set; }
    public string? Note { get; set; }
}
