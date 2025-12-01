# MINHTAM Original - Hệ Thống Bán Quần Áo Thời Trang

## Giới thiệu

MINHTAM Original là hệ thống quản lý và bán hàng quần áo thời trang trực tuyến, cung cấp trải nghiệm mua sắm hiện đại cho khách hàng và công cụ quản lý toàn diện cho người bán. Hệ thống được xây dựng theo mô hình kiến trúc phân lớp rõ ràng với ASP.NET Core MVC và Entity Framework Core.

---

## Tính năng chính

### 1. Quản lý sản phẩm

- Danh mục sản phẩm đa cấp (Categories & Subcategories)
- Quản lý sản phẩm với nhiều biến thể (Size, Color)
- Upload và quản lý hình ảnh sản phẩm
- Quản lý tồn kho theo từng biến thể
- Quản lý thương hiệu (Brands)
- Sản phẩm nổi bật, bán chạy, mới về

### 2. Giỏ hàng & Thanh toán

- Thêm/xóa/cập nhật sản phẩm trong giỏ hàng
- Áp dụng mã giảm giá/voucher
- Nhiều phương thức thanh toán (COD, Banking, VNPay, MoMo)
- Tính phí vận chuyển tự động
- Lưu giỏ hàng cho user đã đăng nhập

### 3. Quản lý đơn hàng

- Tạo đơn hàng từ giỏ hàng
- Theo dõi trạng thái đơn hàng (Pending, Confirmed, Shipping, Delivered, Cancelled)
- Lịch sử đơn hàng của khách hàng
- In hóa đơn/phiếu giao hàng
- Hủy đơn hàng (với điều kiện)

### 4. Quản lý khách hàng

- Đăng ký, đăng nhập, đăng xuất
- Cập nhật thông tin cá nhân
- Quản lý nhiều địa chỉ giao hàng
- Wishlist (Danh sách yêu thích)
- Theo dõi điểm thành viên (Loyalty Points)

### 5. Đánh giá & Nhận xét

- Đánh giá sản phẩm (1-5 sao)
- Viết review chi tiết
- Upload hình ảnh review
- Bình luận phản hồi
- Lọc và sắp xếp reviews

### 6. Khuyến mãi & Marketing

- Mã giảm giá (Coupons) - theo % hoặc số tiền cố định
- Flash Sale - giảm giá theo thời gian
- Bundle Deals - mua combo giảm giá
- Freeship cho đơn hàng đủ điều kiện
- Tích điểm thành viên

### 7. Quản lý nội dung

- Bài viết blog/tin tức thời trang
- Lookbook - bộ sưu tập ảnh
- Banner quảng cáo
- SEO-friendly URLs
- Trang tĩnh (About, Contact, Privacy Policy)

### 8. Báo cáo & Thống kê

- Doanh thu theo ngày/tháng/năm
- Sản phẩm bán chạy nhất
- Khách hàng tiềm năng
- Tồn kho và cảnh báo hết hàng
- Phân tích xu hướng mua sắm

---

## Quy trình hoạt động

### Khách hàng (Customer)

1. **Duyệt sản phẩm**: Xem danh mục, tìm kiếm, lọc theo giá/size/màu/thương hiệu
2. **Chi tiết sản phẩm**: Xem thông tin, hình ảnh, đánh giá, sản phẩm liên quan
3. **Thêm vào giỏ hàng**: Chọn size, màu, số lượng
4. **Thanh toán**: Nhập thông tin giao hàng, chọn phương thức thanh toán
5. **Theo dõi đơn hàng**: Xem trạng thái, lịch sử vận chuyển
6. **Nhận hàng và đánh giá**: Review sản phẩm sau khi nhận

### Quản trị viên (Admin)

- Quản lý toàn bộ sản phẩm, danh mục, thương hiệu
- Quản lý đơn hàng: xác nhận, cập nhật trạng thái vận chuyển
- Quản lý khách hàng, phân quyền
- Quản lý khuyến mãi, voucher, flash sale
- Xem báo cáo doanh thu, thống kê
- Quản lý nội dung: blog, banner, lookbook

### Nhân viên (Staff)

- Xem và xử lý đơn hàng
- Cập nhật tồn kho
- Hỗ trợ khách hàng qua chat/email
- Xem báo cáo cơ bản

---

## Kiến trúc dữ liệu (Cơ sở dữ liệu)

### Các bảng chính

- **Users**: Thông tin khách hàng, admin, staff
- **Roles**: Phân quyền (Admin, Staff, Customer)
- **Categories**: Danh mục sản phẩm (có cấp cha)
- **Brands**: Thương hiệu
- **Products**: Sản phẩm
- **ProductVariants**: Biến thể sản phẩm (Size + Color + Stock)
- **ProductImages**: Hình ảnh sản phẩm
- **ShoppingCarts**: Giỏ hàng
- **CartItems**: Chi tiết sản phẩm trong giỏ
- **Orders**: Đơn hàng
- **OrderDetails**: Chi tiết sản phẩm trong đơn
- **Addresses**: Địa chỉ giao hàng của khách
- **Reviews**: Đánh giá sản phẩm
- **Coupons**: Mã giảm giá
- **Wishlists**: Sản phẩm yêu thích
- **Blogs**: Bài viết blog
- **Banners**: Banner quảng cáo
- **Settings**: Cấu hình hệ thống

### Quan hệ giữa các bảng

- Users ↔ Roles (Many-to-One)
- Products ↔ Categories (Many-to-One)
- Products ↔ Brands (Many-to-One)
- Products ↔ ProductVariants (One-to-Many)
- Products ↔ ProductImages (One-to-Many)
- Products ↔ Reviews (One-to-Many)
- Users ↔ ShoppingCarts (One-to-One)
- ShoppingCarts ↔ CartItems (One-to-Many)
- Users ↔ Orders (One-to-Many)
- Orders ↔ OrderDetails (One-to-Many)
- Users ↔ Addresses (One-to-Many)
- Users ↔ Wishlists (One-to-Many)
- Orders ↔ Coupons (Many-to-One)

---

## Kiến trúc dự án

Dự án được phát triển theo mô hình kiến trúc MVC (Model-View-Controller) với nhiều lớp rõ ràng:

### Lớp trình bày (Presentation Layer)

- **Controllers**: Xử lý yêu cầu HTTP, điều phối luồng dữ liệu
- **Views**: Hiển thị giao diện người dùng bằng Razor Pages

### Lớp dịch vụ (Service Layer)

- **Interfaces**: Định nghĩa hợp đồng cho các dịch vụ
- **Implementations**: Triển khai logic nghiệp vụ

### Lớp truy cập dữ liệu (Data Access Layer)

- **ApplicationDbContext**: Quản lý kết nối database
- **Configurations**: Cấu hình Entity Framework
- **Seeders**: Khởi tạo dữ liệu mẫu

### Lớp mô hình (Model Layer)

- **Entities**: Định nghĩa cấu trúc dữ liệu
- **DTOs**: Đối tượng chuyển dữ liệu
- **ViewModels**: Mô hình dữ liệu cho views

### Tiện ích (Utilities)

- **Extensions**: Phương thức mở rộng
- **Filters**: Bộ lọc authorization
- **Helpers**: Các helper functions

Chi tiết kiến trúc dự án xem tại [PROJECT_ARCHITECTURE.md](docs/PROJECT_ARCHITECTURE.md).

---

## Công nghệ sử dụng

- **Backend**: ASP.NET Core 8.0 MVC
- **Database**: SQL Server 2019+
- **ORM**: Entity Framework Core 8.0
- **Frontend**: HTML5, CSS3, Bootstrap 5, JavaScript
- **Icons**: Font Awesome 6
- **Notifications**: SweetAlert2
- **Image Upload**: ImageSharp
- **Payment**: VNPay, MoMo SDK
- **Email**: SMTP Service

---

## Hướng dẫn cài đặt & khởi động

1. **Yêu cầu hệ thống:**

   - .NET 8.0 SDK
   - SQL Server 2019 hoặc cao hơn
   - Visual Studio 2022 hoặc VS Code
   - Node.js (optional - cho frontend tools)

2. **Cài đặt:**

   ```bash
   # Clone source code
   git clone [repository-url]
   cd MINHTAM-Original

   # Restore packages
   dotnet restore

   # Cấu hình connection string trong appsettings.json
   # Update: "DefaultConnection"

   # Chạy migrations (nếu có)
   dotnet ef database update

   # Build project
   dotnet build

   # Run project
   dotnet run
   ```

3. **Truy cập ứng dụng:**
   - URL: https://localhost:7001 hoặc http://localhost:5000
   - Admin: admin@minhtam.com / Admin@123
   - Customer: customer@test.com / Customer@123

---

## Cấu trúc thư mục

```
MINHTAM-Original/
├── Controllers/          # MVC Controllers
├── Views/               # Razor Views
├── Models/              # Data Models
│   ├── Entities/       # Database Entities
│   ├── DTOs/           # Data Transfer Objects
│   └── ViewModels/     # View Models
├── Services/            # Business Logic
│   ├── Interfaces/     # Service Interfaces
│   └── Implementations/ # Service Implementations
├── Data/                # Database Context
│   ├── Configurations/ # EF Configurations
│   └── Seeders/        # Data Seeders
├── Utilities/           # Helper Classes
│   ├── Extensions/     # Extension Methods
│   ├── Filters/        # Authorization Filters
│   └── Helpers/        # Helper Functions
├── wwwroot/             # Static Files
│   ├── css/            # Stylesheets
│   ├── js/             # JavaScript
│   ├── images/         # Images
│   └── uploads/        # User Uploads
└── docs/                # Documentation
```

---

## Đóng góp & phát triển

- Đọc thêm tài liệu trong thư mục `docs/` để hiểu về cấu trúc dự án
- Tuân thủ coding conventions và best practices
- Viết unit tests cho các features mới
- Tạo pull request với mô tả rõ ràng

---

## Tài liệu tham khảo

- [DATABASE.md](docs/DATABASE.md) - Sơ đồ và mô tả cơ sở dữ liệu
- [PROJECT_ARCHITECTURE.md](docs/PROJECT_ARCHITECTURE.md) - Kiến trúc dự án
- [API_DOCUMENTATION.md](docs/API_DOCUMENTATION.md) - Tài liệu API
- [SERVICES_INTERFACES.md](docs/SERVICES_INTERFACES.md) - Các service interfaces
- [ENUMS.md](docs/ENUMS.md) - Các enum trong hệ thống
- [SETUP.md](docs/SETUP.md) - Hướng dẫn cài đặt chi tiết
- [DEPLOYMENT.md](docs/DEPLOYMENT.md) - Hướng dẫn deploy lên server

---

## Liên hệ

- Email: support@minhtam.com
- Phone: +84 xxx xxx xxx
- Website: https://minhtam.com

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025  
**Author**: MINHTAM Development Team
