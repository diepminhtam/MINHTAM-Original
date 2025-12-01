# Enum Definitions - MINHTAM Original Fashion Store

Tài liệu này liệt kê tất cả các Enum được sử dụng trong hệ thống, bao gồm ý nghĩa và giá trị của từng enum.

---

## 1. Gender - Giới tính

**Sử dụng cho:** `User.Gender`

```csharp
public enum Gender
{
    [Display(Name = "Nam")]
    Male,

    [Display(Name = "Nữ")]
    Female,

    [Display(Name = "Khác")]
    Other
}
```

**Mô tả:**

- `Male`: Nam
- `Female`: Nữ
- `Other`: Giới tính khác hoặc không xác định

---

## 2. RoleType - Vai trò người dùng

**Sử dụng cho:** `Role.RoleName`

```csharp
public enum RoleType
{
    [Display(Name = "Quản trị viên")]
    Admin = 1,

    [Display(Name = "Nhân viên")]
    Staff = 2,

    [Display(Name = "Khách hàng")]
    Customer = 3
}
```

**Mô tả:**

- `Admin` (1): Quản trị viên - toàn quyền hệ thống
- `Staff` (2): Nhân viên - quản lý đơn hàng, sản phẩm
- `Customer` (3): Khách hàng - mua sắm trực tuyến

**Phân quyền:**

```
Admin:
  ✓ Tất cả quyền của Staff
  ✓ Quản lý người dùng
  ✓ Cấu hình hệ thống
  ✓ Xem tất cả báo cáo
  ✓ Quản lý coupons

Staff:
  ✓ Quản lý sản phẩm (CRUD)
  ✓ Quản lý đơn hàng
  ✓ Xem báo cáo cơ bản
  ✓ Quản lý tồn kho

Customer:
  ✓ Mua sắm
  ✓ Quản lý giỏ hàng
  ✓ Quản lý đơn hàng của mình
  ✓ Đánh giá sản phẩm
  ✓ Quản lý wishlist
```

---

## 3. OrderStatus - Trạng thái đơn hàng

**Sử dụng cho:** `Order.Status`

```csharp
public enum OrderStatus
{
    [Display(Name = "Chờ xác nhận")]
    Pending,

    [Display(Name = "Đã xác nhận")]
    Confirmed,

    [Display(Name = "Đang chuẩn bị hàng")]
    Processing,

    [Display(Name = "Đang giao hàng")]
    Shipping,

    [Display(Name = "Đã giao hàng")]
    Delivered,

    [Display(Name = "Đã hủy")]
    Cancelled,

    [Display(Name = "Đã trả hàng")]
    Returned,

    [Display(Name = "Hoàn tiền")]
    Refunded
}
```

**Chu trình đơn hàng:**

```
Pending (Chờ xác nhận)
    ↓ [Admin xác nhận]
Confirmed (Đã xác nhận)
    ↓ [Chuẩn bị hàng]
Processing (Đang chuẩn bị)
    ↓ [Giao cho shipper]
Shipping (Đang giao)
    ↓ [Giao thành công]
Delivered (Đã giao)

Các trạng thái khác:
- Cancelled: Hủy ở bất kỳ giai đoạn nào (trước Shipping)
- Returned: Khách trả hàng (sau Delivered)
- Refunded: Đã hoàn tiền (sau Returned hoặc Cancelled nếu đã thanh toán)
```

**Quy tắc chuyển trạng thái:**

```
Pending → Confirmed ✓
Pending → Cancelled ✓

Confirmed → Processing ✓
Confirmed → Cancelled ✓

Processing → Shipping ✓
Processing → Cancelled ✓

Shipping → Delivered ✓
Shipping → Cancelled ✗ (không cho phép)

Delivered → Returned ✓ (trong 7 ngày)

Cancelled → Refunded ✓ (nếu đã thanh toán)
Returned → Refunded ✓
```

---

## 4. PaymentMethod - Phương thức thanh toán

**Sử dụng cho:** `Order.PaymentMethod`

```csharp
public enum PaymentMethod
{
    [Display(Name = "Thanh toán khi nhận hàng (COD)")]
    COD,

    [Display(Name = "Chuyển khoản ngân hàng")]
    BankTransfer,

    [Display(Name = "VNPay")]
    VNPay,

    [Display(Name = "MoMo")]
    MoMo,

    [Display(Name = "Thẻ tín dụng/ghi nợ")]
    CreditCard
}
```

**Mô tả:**

- `COD`: Cash On Delivery - Thanh toán tiền mặt khi nhận hàng
- `BankTransfer`: Chuyển khoản trực tiếp qua ngân hàng
- `VNPay`: Cổng thanh toán VNPay
- `MoMo`: Ví điện tử MoMo
- `CreditCard`: Thanh toán qua thẻ Visa/Master/JCB

---

## 5. PaymentStatus - Trạng thái thanh toán

**Sử dụng cho:** `Order.PaymentStatus`

```csharp
public enum PaymentStatus
{
    [Display(Name = "Chưa thanh toán")]
    Unpaid,

    [Display(Name = "Đã thanh toán")]
    Paid,

    [Display(Name = "Đã hoàn tiền")]
    Refunded,

    [Display(Name = "Thanh toán một phần")]
    PartiallyPaid,

    [Display(Name = "Thất bại")]
    Failed
}
```

**Mapping với PaymentMethod:**

```
COD:
  - Unpaid (khi tạo đơn)
  - Paid (khi giao hàng thành công)

VNPay/MoMo:
  - Unpaid → Paid (ngay khi thanh toán thành công)
  - Failed (nếu thanh toán thất bại)

BankTransfer:
  - Unpaid (khi tạo đơn)
  - Paid (Admin xác nhận đã nhận tiền)
```

---

## 6. DiscountType - Loại giảm giá

**Sử dụng cho:** `Coupon.DiscountType`

```csharp
public enum DiscountType
{
    [Display(Name = "Giảm theo phần trăm")]
    Percentage,

    [Display(Name = "Giảm số tiền cố định")]
    FixedAmount,

    [Display(Name = "Miễn phí vận chuyển")]
    FreeShipping
}
```

**Ví dụ:**

```csharp
// Giảm 20%
DiscountType = Percentage
DiscountValue = 20
MaxDiscountAmount = 100000 // Giảm tối đa 100k

// Giảm 50,000đ
DiscountType = FixedAmount
DiscountValue = 50000

// Freeship
DiscountType = FreeShipping
DiscountValue = 0
```

---

## 7. ProductSortBy - Sắp xếp sản phẩm

**Sử dụng cho:** Filter/Sort trong Product List

```csharp
public enum ProductSortBy
{
    [Display(Name = "Mới nhất")]
    Newest,

    [Display(Name = "Bán chạy nhất")]
    BestSelling,

    [Display(Name = "Giá thấp đến cao")]
    PriceLowToHigh,

    [Display(Name = "Giá cao đến thấp")]
    PriceHighToLow,

    [Display(Name = "Tên A-Z")]
    NameAZ,

    [Display(Name = "Tên Z-A")]
    NameZA,

    [Display(Name = "Đánh giá cao nhất")]
    HighestRating
}
```

---

## 8. NotificationType - Loại thông báo

**Sử dụng cho:** `Notification.Type`

```csharp
public enum NotificationType
{
    [Display(Name = "Đơn hàng")]
    Order,

    [Display(Name = "Khuyến mãi")]
    Promotion,

    [Display(Name = "Sản phẩm")]
    Product,

    [Display(Name = "Hệ thống")]
    System,

    [Display(Name = "Tài khoản")]
    Account,

    [Display(Name = "Đánh giá")]
    Review
}
```

**Ví dụ thông báo:**

```
Order:
  - "Đơn hàng #ORD123 đã được xác nhận"
  - "Đơn hàng #ORD123 đang được giao"
  - "Đơn hàng #ORD123 đã giao thành công"

Promotion:
  - "Flash Sale 50% - Chỉ còn 2 giờ!"
  - "Bạn có voucher giảm 100k mới"

Product:
  - "Sản phẩm yêu thích đã có hàng trở lại"
  - "Sản phẩm bạn quan tâm đang giảm giá"

System:
  - "Hệ thống bảo trì từ 2h-4h sáng"
  - "Cập nhật chính sách mới"

Account:
  - "Đổi mật khẩu thành công"
  - "Đăng nhập từ thiết bị mới"

Review:
  - "Đánh giá của bạn đã được phê duyệt"
  - "Có người phản hồi đánh giá của bạn"
```

---

## 9. BannerPosition - Vị trí banner

**Sử dụng cho:** `Banner.Position`

```csharp
public enum BannerPosition
{
    [Display(Name = "Trang chủ - Banner chính")]
    HomeHero,

    [Display(Name = "Trang chủ - Banner phụ")]
    HomeSecondary,

    [Display(Name = "Sidebar")]
    Sidebar,

    [Display(Name = "Trang danh mục")]
    Category,

    [Display(Name = "Trang sản phẩm")]
    Product,

    [Display(Name = "Popup")]
    Popup
}
```

---

## 10. ReviewRating - Mức đánh giá

**Sử dụng cho:** Filter đánh giá

```csharp
public enum ReviewRating
{
    [Display(Name = "Tất cả")]
    All = 0,

    [Display(Name = "1 sao")]
    OneStar = 1,

    [Display(Name = "2 sao")]
    TwoStars = 2,

    [Display(Name = "3 sao")]
    ThreeStars = 3,

    [Display(Name = "4 sao")]
    FourStars = 4,

    [Display(Name = "5 sao")]
    FiveStars = 5
}
```

---

## 11. StockOperation - Loại thao tác kho

**Sử dụng cho:** Quản lý tồn kho

```csharp
public enum StockOperation
{
    [Display(Name = "Thêm hàng nhập")]
    Add,

    [Display(Name = "Trừ hàng bán")]
    Subtract,

    [Display(Name = "Đặt lại số lượng")]
    Set,

    [Display(Name = "Kiểm kho")]
    Adjust
}
```

---

## Helper Methods - Các phương thức hỗ trợ

### EnumExtensions.cs

```csharp
public static class EnumExtensions
{
    /// <summary>
    /// Lấy Display Name từ enum
    /// </summary>
    public static string GetDisplayName(this Enum enumValue)
    {
        var displayAttribute = enumValue.GetType()
            .GetField(enumValue.ToString())
            ?.GetCustomAttribute<DisplayAttribute>();

        return displayAttribute?.Name ?? enumValue.ToString();
    }

    /// <summary>
    /// Chuyển enum thành SelectListItem cho dropdown
    /// </summary>
    public static List<SelectListItem> ToSelectList<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
            .Cast<T>()
            .Select(e => new SelectListItem
            {
                Value = e.ToString(),
                Text = e.GetDisplayName()
            })
            .ToList();
    }

    /// <summary>
    /// Parse string to enum với default value
    /// </summary>
    public static T ParseEnum<T>(string value, T defaultValue) where T : struct, Enum
    {
        if (Enum.TryParse<T>(value, true, out var result))
        {
            return result;
        }
        return defaultValue;
    }
}
```

### Sử dụng trong View:

```cshtml
@using static EnumExtensions

<!-- Dropdown giới tính -->
<select asp-for="Gender" class="form-select">
    <option value="">-- Chọn giới tính --</option>
    @foreach (var item in ToSelectList<Gender>())
    {
        <option value="@item.Value">@item.Text</option>
    }
</select>

<!-- Hiển thị trạng thái đơn hàng -->
<span class="badge @GetOrderStatusBadgeClass(Model.Status)">
    @Model.Status.GetDisplayName()
</span>
```

### Utility Methods cho OrderStatus:

```csharp
public static class OrderStatusHelper
{
    /// <summary>
    /// Lấy CSS class cho badge của trạng thái đơn hàng
    /// </summary>
    public static string GetBadgeClass(OrderStatus status)
    {
        return status switch
        {
            OrderStatus.Pending => "bg-warning",
            OrderStatus.Confirmed => "bg-info",
            OrderStatus.Processing => "bg-primary",
            OrderStatus.Shipping => "bg-primary",
            OrderStatus.Delivered => "bg-success",
            OrderStatus.Cancelled => "bg-danger",
            OrderStatus.Returned => "bg-secondary",
            OrderStatus.Refunded => "bg-dark",
            _ => "bg-secondary"
        };
    }

    /// <summary>
    /// Kiểm tra có thể hủy đơn hàng không
    /// </summary>
    public static bool CanCancel(OrderStatus status)
    {
        return status == OrderStatus.Pending
            || status == OrderStatus.Confirmed
            || status == OrderStatus.Processing;
    }

    /// <summary>
    /// Kiểm tra có thể trả hàng không
    /// </summary>
    public static bool CanReturn(OrderStatus status, DateTime deliveredDate)
    {
        if (status != OrderStatus.Delivered) return false;

        // Cho phép trả hàng trong vòng 7 ngày
        return (DateTime.Now - deliveredDate).TotalDays <= 7;
    }

    /// <summary>
    /// Lấy danh sách trạng thái có thể chuyển đến
    /// </summary>
    public static List<OrderStatus> GetNextStatuses(OrderStatus currentStatus)
    {
        return currentStatus switch
        {
            OrderStatus.Pending => new() { OrderStatus.Confirmed, OrderStatus.Cancelled },
            OrderStatus.Confirmed => new() { OrderStatus.Processing, OrderStatus.Cancelled },
            OrderStatus.Processing => new() { OrderStatus.Shipping, OrderStatus.Cancelled },
            OrderStatus.Shipping => new() { OrderStatus.Delivered },
            OrderStatus.Delivered => new() { OrderStatus.Returned },
            OrderStatus.Cancelled => new() { OrderStatus.Refunded },
            OrderStatus.Returned => new() { OrderStatus.Refunded },
            _ => new()
        };
    }
}
```

---

## Validation với Enum

```csharp
public class CreateOrderDto
{
    [Required]
    [EnumDataType(typeof(PaymentMethod), ErrorMessage = "Phương thức thanh toán không hợp lệ")]
    public PaymentMethod PaymentMethod { get; set; }
}
```

---

## Mapping Enum trong AutoMapper

```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Enum to String
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.StatusName,
                opt => opt.MapFrom(src => src.Status.GetDisplayName()));

        // String to Enum
        CreateMap<CreateOrderDto, Order>()
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => OrderStatus.Pending));
    }
}
```

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025
