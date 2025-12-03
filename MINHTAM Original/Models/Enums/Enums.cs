using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.Enums
{
    public enum Gender
    {
        [Display(Name = "Nam")]
        Male,

        [Display(Name = "Nữ")]
        Female,

        [Display(Name = "Khác")]
        Other
    }

    public enum RoleType
    {
        [Display(Name = "Quản trị viên")]
        Admin = 1,

        [Display(Name = "Nhân viên")]
        Staff = 2,

        [Display(Name = "Khách hàng")]
        Customer = 3,

        [Display(Name = "Khách")]
        Guest = 4
    }

    public enum OrderStatus
    {
        [Display(Name = "Chờ xác nhận")]
        Pending,

        [Display(Name = "Đã xác nhận")]
        Confirmed,

        [Display(Name = "Đang đóng gói")]
        Packing,

        [Display(Name = "Đang xử lý")]
        Processing,

        [Display(Name = "Đang giao hàng")]
        Shipping,

        [Display(Name = "Đã giao hàng")]
        Delivered,

        [Display(Name = "Đã hủy")]
        Cancelled,

        [Display(Name = "Trả hàng")]
        Returned,

        [Display(Name = "Đã hoàn tiền")]
        Refunded
    }

    public enum PaymentMethod
    {
        [Display(Name = "Thanh toán khi nhận hàng (COD)")]
        COD,

        [Display(Name = "Chuyển khoản ngân hàng")]
        BankTransfer,

        [Display(Name = "VNPay")]
        VNPay,

        [Display(Name = "MoMo")]
        MoMo
    }

    public enum PaymentStatus
    {
        [Display(Name = "Chưa thanh toán")]
        Unpaid,

        [Display(Name = "Đã thanh toán")]
        Paid,

        [Display(Name = "Thanh toán thất bại")]
        Failed,

        [Display(Name = "Đã hoàn tiền")]
        Refunded
    }

    public enum DiscountType
    {
        [Display(Name = "Giảm theo phần trăm")]
        Percentage,

        [Display(Name = "Giảm giá cố định")]
        FixedAmount,

        [Display(Name = "Miễn phí vận chuyển")]
        FreeShipping
    }

    public enum ProductSortBy
    {
        [Display(Name = "Mới nhất")]
        Newest,

        [Display(Name = "Bán chạy nhất")]
        BestSeller,

        [Display(Name = "Bán chạy")]
        BestSelling,

        [Display(Name = "Xem nhiều nhất")]
        MostViewed,

        [Display(Name = "Đánh giá cao nhất")]
        TopRated,

        [Display(Name = "Giá thấp đến cao")]
        PriceLowToHigh,

        [Display(Name = "Giá cao đến thấp")]
        PriceHighToLow,

        [Display(Name = "Tên A-Z")]
        NameAtoZ,

        [Display(Name = "Tên Z-A")]
        NameZtoA
    }

    public enum NotificationType
    {
        [Display(Name = "Đơn hàng mới")]
        NewOrder,

        [Display(Name = "Xác nhận đơn hàng")]
        OrderConfirmed,

        [Display(Name = "Đang giao hàng")]
        OrderShipping,

        [Display(Name = "Đã giao hàng")]
        OrderDelivered,

        [Display(Name = "Đơn hàng bị hủy")]
        OrderCancelled,

        [Display(Name = "Đánh giá mới")]
        NewReview,

        [Display(Name = "Sản phẩm sắp hết hàng")]
        LowStock,

        [Display(Name = "Khuyến mãi")]
        Promotion
    }

    public enum BannerPosition
    {
        [Display(Name = "Slider chính")]
        MainSlider,

        [Display(Name = "Banner phụ")]
        SideBar,

        [Display(Name = "Banner giữa trang")]
        MiddleBanner,

        [Display(Name = "Banner footer")]
        Footer
    }

    public enum ReviewRating
    {
        [Display(Name = "1 sao - Rất tệ")]
        OneStar = 1,

        [Display(Name = "2 sao - Tệ")]
        TwoStars = 2,

        [Display(Name = "3 sao - Trung bình")]
        ThreeStars = 3,

        [Display(Name = "4 sao - Tốt")]
        FourStars = 4,

        [Display(Name = "5 sao - Rất tốt")]
        FiveStars = 5
    }

    public enum StockOperation
    {
        [Display(Name = "Nhập hàng")]
        Add,

        [Display(Name = "Xuất hàng")]
        Subtract,

        [Display(Name = "Đặt lại")]
        Set,

        [Display(Name = "Kiểm kho")]
        Adjust
    }

    public enum ContactStatus
    {
        [Display(Name = "Mới")]
        New,

        [Display(Name = "Đang xử lý")]
        InProgress,

        [Display(Name = "Đã phản hồi")]
        Responded,

        [Display(Name = "Đã đóng")]
        Closed
    }

    public enum ContactSenderType
    {
        [Display(Name = "Khách hàng")]
        Customer,

        [Display(Name = "Quản trị viên")]
        Admin
    }
}
