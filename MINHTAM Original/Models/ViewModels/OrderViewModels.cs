using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;

namespace MINHTAM_Original.Models.ViewModels;

public class OrderListViewModel
{
    public List<Order> Orders { get; set; } = new();
    public OrderStatus? StatusFilter { get; set; }
    public int TotalOrders { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalPages => (int)Math.Ceiling((double)TotalOrders / PageSize);
    public PaginationViewModel Pagination { get; set; } = new();
}

public class OrderDetailViewModel
{
    public Order Order { get; set; } = null!;
    public int OrderId => Order.OrderId;
    public string OrderCode => Order.OrderCode;
    public DateTime OrderDate => Order.OrderDate;
    public string Status => Order.Status;
    public string PaymentMethod => Order.PaymentMethod;
    public bool IsPaid => Order.IsPaid;
    public decimal TotalAmount => Order.TotalAmount;
    public decimal Subtotal => Order.SubTotal;
    public decimal ShippingFee => Order.ShippingFee;
    public decimal DiscountAmount => Order.DiscountAmount;
    public string RecipientName => Order.RecipientName;
    public string RecipientPhone => Order.RecipientPhone;
    public string? Note => Order.CustomerNote;
    public string? CouponCode => Coupon?.CouponCode;
    public Coupon? Coupon => Order.Coupon;
    public List<OrderDetail> Items => OrderDetails;
    public List<OrderStatusHistory> OrderHistory => StatusHistory;
    public List<OrderDetail> OrderDetails { get; set; } = new();
    public Address? ShippingAddress { get; set; }
    public List<OrderStatusHistory> StatusHistory { get; set; } = new();
    public bool CanCancel { get; set; }
    public bool CanReview { get; set; }
    public bool CanReturn { get; set; }
}

public class OrderTrackingViewModel
{
    public string OrderCode { get; set; } = string.Empty;
    public OrderStatus CurrentStatus { get; set; }
    public List<OrderStatusHistory> StatusHistory { get; set; } = new();
    public DateTime OrderDate { get; set; }
    public DateTime? EstimatedDeliveryDate { get; set; }
}

public class CancelOrderViewModel
{
    public int OrderId { get; set; }
    public string? CancelReason { get; set; }
}
