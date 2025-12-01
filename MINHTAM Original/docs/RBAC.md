# Bảng phân quyền - MINHTAM Original Fashion Store

Tài liệu này định nghĩa quyền truy cập và thao tác cho các vai trò trong hệ thống.

---

## Tổng quan các vai trò (Roles)

### 1. Admin (Quản trị viên)

- Toàn quyền trên hệ thống
- Quản lý tất cả dữ liệu
- Cấu hình hệ thống
- Xem tất cả báo cáo

### 2. Staff (Nhân viên)

- Quản lý sản phẩm, đơn hàng
- Hỗ trợ khách hàng
- Xem báo cáo cơ bản
- Không thể quản lý users và settings

### 3. Customer (Khách hàng)

- Mua sắm trực tuyến
- Quản lý đơn hàng của mình
- Đánh giá sản phẩm
- Quản lý wishlist

---

## Bảng phân quyền chi tiết

| Chức năng                        | Admin | Staff | Customer | Guest |
| -------------------------------- | :---: | :---: | :------: | :---: |
| **Trang chủ & Sản phẩm**         |       |       |          |       |
| Xem trang chủ                    |   ✓   |   ✓   |    ✓     |   ✓   |
| Xem danh sách sản phẩm           |   ✓   |   ✓   |    ✓     |   ✓   |
| Xem chi tiết sản phẩm            |   ✓   |   ✓   |    ✓     |   ✓   |
| Tìm kiếm sản phẩm                |   ✓   |   ✓   |    ✓     |   ✓   |
| Lọc, sắp xếp sản phẩm            |   ✓   |   ✓   |    ✓     |   ✓   |
| **Giỏ hàng**                     |       |       |          |       |
| Thêm vào giỏ hàng                |   ✓   |   ✓   |    ✓     |  ✓\*  |
| Xem giỏ hàng                     |   ✓   |   ✓   |    ✓     |  ✓\*  |
| Cập nhật số lượng                |   ✓   |   ✓   |    ✓     |  ✓\*  |
| Xóa khỏi giỏ hàng                |   ✓   |   ✓   |    ✓     |  ✓\*  |
| Áp dụng mã giảm giá              |   ✓   |   ✓   |    ✓     |  ✓\*  |
| **Thanh toán**                   |       |       |          |       |
| Đặt hàng                         |   ✓   |   ✓   |    ✓     |   ✗   |
| Chọn địa chỉ giao hàng           |   ✓   |   ✓   |    ✓     |   ✗   |
| Chọn phương thức thanh toán      |   ✓   |   ✓   |    ✓     |   ✗   |
| **Đơn hàng của tôi**             |       |       |          |       |
| Xem đơn hàng của mình            |   ✓   |   ✓   |    ✓     |   ✗   |
| Xem chi tiết đơn hàng            |   ✓   |   ✓   |    ✓     |   ✗   |
| Hủy đơn hàng (Pending/Confirmed) |   ✓   |   ✓   |    ✓     |   ✗   |
| Yêu cầu trả hàng                 |   ✓   |   ✓   |    ✓     |   ✗   |
| In hóa đơn                       |   ✓   |   ✓   |    ✓     |   ✗   |
| **Đánh giá sản phẩm**            |       |       |          |       |
| Xem đánh giá                     |   ✓   |   ✓   |    ✓     |   ✓   |
| Viết đánh giá                    |   ✓   |   ✓   |  ✓\*\*   |   ✗   |
| Sửa đánh giá của mình            |   ✓   |   ✓   |    ✓     |   ✗   |
| Xóa đánh giá của mình            |   ✓   |   ✓   |    ✓     |   ✗   |
| Upload ảnh review                |   ✓   |   ✓   |  ✓\*\*   |   ✗   |
| **Wishlist**                     |       |       |          |       |
| Thêm vào wishlist                |   ✓   |   ✓   |    ✓     |   ✗   |
| Xem wishlist                     |   ✓   |   ✓   |    ✓     |   ✗   |
| Xóa khỏi wishlist                |   ✓   |   ✓   |    ✓     |   ✗   |
| **Tài khoản**                    |       |       |          |       |
| Đăng ký tài khoản                |   ✗   |   ✗   |    ✗     |   ✓   |
| Đăng nhập                        |   ✗   |   ✗   |    ✗     |   ✓   |
| Đăng xuất                        |   ✓   |   ✓   |    ✓     |   ✗   |
| Xem thông tin cá nhân            |   ✓   |   ✓   |    ✓     |   ✗   |
| Cập nhật thông tin cá nhân       |   ✓   |   ✓   |    ✓     |   ✗   |
| Đổi mật khẩu                     |   ✓   |   ✓   |    ✓     |   ✗   |
| Quản lý địa chỉ giao hàng        |   ✓   |   ✓   |    ✓     |   ✗   |
| Xem điểm tích lũy                |   ✓   |   ✓   |    ✓     |   ✗   |
| **Blog**                         |       |       |          |       |
| Xem danh sách blog               |   ✓   |   ✓   |    ✓     |   ✓   |
| Xem chi tiết blog                |   ✓   |   ✓   |    ✓     |   ✓   |
| **Admin - Quản lý sản phẩm**     |       |       |          |       |
| Xem danh sách sản phẩm           |   ✓   |   ✓   |    ✗     |   ✗   |
| Thêm sản phẩm mới                |   ✓   |   ✓   |    ✗     |   ✗   |
| Sửa sản phẩm                     |   ✓   |   ✓   |    ✗     |   ✗   |
| Xóa sản phẩm                     |   ✓   |   ✓   |    ✗     |   ✗   |
| Quản lý variants (Size/Color)    |   ✓   |   ✓   |    ✗     |   ✗   |
| Upload hình ảnh sản phẩm         |   ✓   |   ✓   |    ✗     |   ✗   |
| Cập nhật tồn kho                 |   ✓   |   ✓   |    ✗     |   ✗   |
| Kích hoạt/Vô hiệu hóa            |   ✓   |   ✓   |    ✗     |   ✗   |
| Import sản phẩm từ Excel         |   ✓   |   ✗   |    ✗     |   ✗   |
| Export sản phẩm ra Excel         |   ✓   |   ✓   |    ✗     |   ✗   |
| **Admin - Quản lý danh mục**     |       |       |          |       |
| Xem danh sách danh mục           |   ✓   |   ✓   |    ✗     |   ✗   |
| Thêm danh mục mới                |   ✓   |   ✓   |    ✗     |   ✗   |
| Sửa danh mục                     |   ✓   |   ✓   |    ✗     |   ✗   |
| Xóa danh mục                     |   ✓   |   ✓   |    ✗     |   ✗   |
| Quản lý cấu trúc cây danh mục    |   ✓   |   ✓   |    ✗     |   ✗   |
| Sắp xếp thứ tự                   |   ✓   |   ✓   |    ✗     |   ✗   |
| **Admin - Quản lý thương hiệu**  |       |       |          |       |
| Xem danh sách thương hiệu        |   ✓   |   ✓   |    ✗     |   ✗   |
| Thêm thương hiệu mới             |   ✓   |   ✓   |    ✗     |   ✗   |
| Sửa thương hiệu                  |   ✓   |   ✓   |    ✗     |   ✗   |
| Xóa thương hiệu                  |   ✓   |   ✓   |    ✗     |   ✗   |
| **Admin - Quản lý đơn hàng**     |       |       |          |       |
| Xem tất cả đơn hàng              |   ✓   |   ✓   |    ✗     |   ✗   |
| Xem chi tiết đơn hàng            |   ✓   |   ✓   |    ✗     |   ✗   |
| Xác nhận đơn hàng                |   ✓   |   ✓   |    ✗     |   ✗   |
| Cập nhật trạng thái              |   ✓   |   ✓   |    ✗     |   ✗   |
| Hủy đơn hàng                     |   ✓   |   ✓   |    ✗     |   ✗   |
| Xử lý trả hàng                   |   ✓   |   ✓   |    ✗     |   ✗   |
| Xác nhận thanh toán              |   ✓   |   ✓   |    ✗     |   ✗   |
| In hóa đơn/phiếu giao hàng       |   ✓   |   ✓   |    ✗     |   ✗   |
| Ghi chú nội bộ                   |   ✓   |   ✓   |    ✗     |   ✗   |
| **Admin - Quản lý khách hàng**   |       |       |          |       |
| Xem danh sách khách hàng         |   ✓   |   ✓   |    ✗     |   ✗   |
| Xem chi tiết khách hàng          |   ✓   |   ✓   |    ✗     |   ✗   |
| Xem lịch sử mua hàng             |   ✓   |   ✓   |    ✗     |   ✗   |
| Khóa/Mở khóa tài khoản           |   ✓   |   ✗   |    ✗     |   ✗   |
| Cập nhật thông tin khách         |   ✓   |   ✗   |    ✗     |   ✗   |
| Xóa khách hàng                   |   ✓   |   ✗   |    ✗     |   ✗   |
| **Admin - Quản lý mã giảm giá**  |       |       |          |       |
| Xem danh sách coupon             |   ✓   |   ✓   |    ✗     |   ✗   |
| Tạo coupon mới                   |   ✓   |   ✗   |    ✗     |   ✗   |
| Sửa coupon                       |   ✓   |   ✗   |    ✗     |   ✗   |
| Xóa coupon                       |   ✓   |   ✗   |    ✗     |   ✗   |
| Kích hoạt/Vô hiệu hóa            |   ✓   |   ✗   |    ✗     |   ✗   |
| Xem lịch sử sử dụng              |   ✓   |   ✓   |    ✗     |   ✗   |
| **Admin - Quản lý blog**         |       |       |          |       |
| Xem danh sách blog               |   ✓   |   ✓   |    ✗     |   ✗   |
| Tạo bài viết mới                 |   ✓   |   ✓   |    ✗     |   ✗   |
| Sửa bài viết                     |   ✓   |   ✓   |    ✗     |   ✗   |
| Xóa bài viết                     |   ✓   |   ✓   |    ✗     |   ✗   |
| Phê duyệt bài viết               |   ✓   |   ✗   |    ✗     |   ✗   |
| Xuất bản bài viết                |   ✓   |   ✗   |    ✗     |   ✗   |
| Quản lý danh mục blog            |   ✓   |   ✓   |    ✗     |   ✗   |
| **Admin - Quản lý đánh giá**     |       |       |          |       |
| Xem tất cả đánh giá              |   ✓   |   ✓   |    ✗     |   ✗   |
| Phê duyệt đánh giá               |   ✓   |   ✓   |    ✗     |   ✗   |
| Xóa đánh giá spam                |   ✓   |   ✓   |    ✗     |   ✗   |
| Phản hồi đánh giá                |   ✓   |   ✓   |    ✗     |   ✗   |
| **Admin - Quản lý banner**       |       |       |          |       |
| Xem danh sách banner             |   ✓   |   ✗   |    ✗     |   ✗   |
| Tạo banner mới                   |   ✓   |   ✗   |    ✗     |   ✗   |
| Sửa banner                       |   ✓   |   ✗   |    ✗     |   ✗   |
| Xóa banner                       |   ✓   |   ✗   |    ✗     |   ✗   |
| Kích hoạt/Vô hiệu hóa            |   ✓   |   ✗   |    ✗     |   ✗   |
| **Admin - Báo cáo & Thống kê**   |       |       |          |       |
| Xem dashboard tổng quan          |   ✓   |   ✓   |    ✗     |   ✗   |
| Báo cáo doanh thu                |   ✓   |   ✓   |    ✗     |   ✗   |
| Báo cáo sản phẩm bán chạy        |   ✓   |   ✓   |    ✗     |   ✗   |
| Báo cáo khách hàng               |   ✓   |   ✗   |    ✗     |   ✗   |
| Báo cáo tồn kho                  |   ✓   |   ✓   |    ✗     |   ✗   |
| Export báo cáo Excel/PDF         |   ✓   |   ✓   |    ✗     |   ✗   |
| Xem biểu đồ phân tích            |   ✓   |   ✓   |    ✗     |   ✗   |
| **Admin - Cấu hình hệ thống**    |       |       |          |       |
| Xem cấu hình                     |   ✓   |   ✗   |    ✗     |   ✗   |
| Cập nhật cấu hình chung          |   ✓   |   ✗   |    ✗     |   ✗   |
| Cấu hình email                   |   ✓   |   ✗   |    ✗     |   ✗   |
| Cấu hình thanh toán              |   ✓   |   ✗   |    ✗     |   ✗   |
| Cấu hình vận chuyển              |   ✓   |   ✗   |    ✗     |   ✗   |
| Quản lý SEO                      |   ✓   |   ✗   |    ✗     |   ✗   |
| **Admin - Quản lý users**        |       |       |          |       |
| Xem danh sách users              |   ✓   |   ✗   |    ✗     |   ✗   |
| Tạo user mới                     |   ✓   |   ✗   |    ✗     |   ✗   |
| Sửa user                         |   ✓   |   ✗   |    ✗     |   ✗   |
| Xóa user                         |   ✓   |   ✗   |    ✗     |   ✗   |
| Gán vai trò                      |   ✓   |   ✗   |    ✗     |   ✗   |
| Reset mật khẩu                   |   ✓   |   ✗   |    ✗     |   ✗   |

**Chú thích:**

- ✓ : Có quyền
- ✗ : Không có quyền
- ✓\* : Guest chỉ lưu giỏ hàng trong session, mất khi đóng browser
- ✓\*\* : Customer chỉ review được sản phẩm đã mua

---

## Authorization Attributes

### Sử dụng trong Controllers:

```csharp
// Chỉ Admin
[Authorize(Roles = "Admin")]
public class AdminSettingsController : Controller
{
    // ...
}

// Admin hoặc Staff
[Authorize(Roles = "Admin,Staff")]
public class AdminProductsController : Controller
{
    // ...
}

// Chỉ Customer
[Authorize(Roles = "Customer")]
public class MyOrdersController : Controller
{
    // ...
}

// Yêu cầu đăng nhập (tất cả roles)
[Authorize]
public class CheckoutController : Controller
{
    // ...
}

// Không yêu cầu đăng nhập
[AllowAnonymous]
public class HomeController : Controller
{
    // ...
}
```

### Custom Authorization Filters:

**AdminOnlyAttribute.cs:**

```csharp
public class AdminOnlyAttribute : AuthorizeAttribute
{
    public AdminOnlyAttribute()
    {
        Roles = "Admin";
    }
}

// Sử dụng:
[AdminOnly]
public class AdminUsersController : Controller { }
```

**StaffOrAdminAttribute.cs:**

```csharp
public class StaffOrAdminAttribute : AuthorizeAttribute
{
    public StaffOrAdminAttribute()
    {
        Roles = "Admin,Staff";
    }
}

// Sử dụng:
[StaffOrAdmin]
public class AdminOrdersController : Controller { }
```

---

## Route Protection trong Program.cs

```csharp
// Cấu hình Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));

    options.AddPolicy("StaffOrAdmin", policy =>
        policy.RequireRole("Admin", "Staff"));

    options.AddPolicy("CustomerOnly", policy =>
        policy.RequireRole("Customer"));

    options.AddPolicy("MustOwnResource", policy =>
        policy.Requirements.Add(new ResourceOwnerRequirement()));
});

// Sử dụng policy trong Controller
[Authorize(Policy = "AdminOnly")]
public class AdminSettingsController : Controller { }
```

---

## Kiểm tra quyền trong View

```cshtml
@using Microsoft.AspNetCore.Authorization
@inject IAuthorizationService AuthorizationService

@if (User.IsInRole("Admin"))
{
    <a asp-controller="Admin" asp-action="Dashboard">Admin Panel</a>
}

@if (User.IsInRole("Admin") || User.IsInRole("Staff"))
{
    <a asp-controller="AdminProducts" asp-action="Index">Quản lý sản phẩm</a>
}

@if (User.Identity.IsAuthenticated)
{
    <a asp-controller="MyOrders" asp-action="Index">Đơn hàng của tôi</a>
}
else
{
    <a asp-controller="Account" asp-action="Login">Đăng nhập</a>
}
```

---

## Kiểm tra quyền trong Service/Controller

```csharp
public class OrderService : IOrderService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public async Task<bool> CanCancelOrderAsync(int orderId, int userId)
    {
        var order = await GetOrderByIdAsync(orderId);

        // Admin có thể hủy bất kỳ đơn hàng nào
        var userRole = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
        if (userRole == "Admin")
            return true;

        // Customer chỉ hủy được đơn của mình và chỉ khi status = Pending/Confirmed
        if (order.UserId != userId)
            return false;

        return order.Status == OrderStatus.Pending
            || order.Status == OrderStatus.Confirmed;
    }
}
```

---

## Menu Admin theo Role

```cshtml
<!-- _AdminLayout.cshtml -->
<ul class="nav flex-column">
    <!-- Tất cả Admin và Staff -->
    <li class="nav-item">
        <a asp-controller="AdminDashboard" asp-action="Index">
            <i class="fas fa-tachometer-alt"></i> Dashboard
        </a>
    </li>

    <li class="nav-item">
        <a asp-controller="AdminProducts" asp-action="Index">
            <i class="fas fa-tshirt"></i> Sản phẩm
        </a>
    </li>

    <li class="nav-item">
        <a asp-controller="AdminOrders" asp-action="Index">
            <i class="fas fa-shopping-cart"></i> Đơn hàng
        </a>
    </li>

    <!-- Chỉ Admin -->
    @if (User.IsInRole("Admin"))
    {
        <li class="nav-item">
            <a asp-controller="AdminCustomers" asp-action="Index">
                <i class="fas fa-users"></i> Khách hàng
            </a>
        </li>

        <li class="nav-item">
            <a asp-controller="AdminCoupons" asp-action="Index">
                <i class="fas fa-tags"></i> Mã giảm giá
            </a>
        </li>

        <li class="nav-item">
            <a asp-controller="AdminSettings" asp-action="Index">
                <i class="fas fa-cog"></i> Cấu hình
            </a>
        </li>

        <li class="nav-item">
            <a asp-controller="AdminUsers" asp-action="Index">
                <i class="fas fa-user-shield"></i> Quản lý Users
            </a>
        </li>
    }

    <!-- Báo cáo -->
    <li class="nav-item">
        <a asp-controller="AdminReports" asp-action="Index">
            <i class="fas fa-chart-bar"></i> Báo cáo
        </a>
    </li>
</ul>
```

---

## API Authorization

Nếu có REST API cho mobile/SPA:

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsApiController : ControllerBase
{
    // Public - không cần auth
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetProducts() { }

    // Yêu cầu đăng nhập
    [HttpPost("reviews")]
    [Authorize]
    public async Task<IActionResult> CreateReview() { }

    // Chỉ Admin
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateProduct() { }

    // Admin hoặc Staff
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> UpdateProduct(int id) { }
}
```

---

## Best Practices

1. **Principle of Least Privilege**: Chỉ cấp quyền tối thiểu cần thiết
2. **Defense in Depth**: Kiểm tra quyền ở nhiều lớp (Controller, Service, View)
3. **Fail Secure**: Mặc định từ chối truy cập nếu không chắc chắn
4. **Audit Trail**: Log các thao tác quan trọng (xóa, sửa, cấp quyền)
5. **Regular Review**: Định kỳ review và cập nhật bảng phân quyền

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025
