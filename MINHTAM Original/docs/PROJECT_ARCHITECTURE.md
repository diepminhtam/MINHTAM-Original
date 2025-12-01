# Kiến trúc dự án MINHTAM Original Fashion Store

Tài liệu này mô tả kiến trúc chi tiết của dự án MINHTAM Original - Website bán quần áo thời trang, giải thích vai trò và trách nhiệm của từng thành phần.

---

## Tổng quan dự án

MINHTAM Original là một hệ thống thương mại điện tử (e-commerce) chuyên về thời trang, được xây dựng trên nền tảng ASP.NET Core 8.0 MVC. Dự án tuân theo kiến trúc phân lớp rõ ràng (Layered Architecture) với sự tách biệt hoàn toàn giữa các tầng, đảm bảo tính mở rộng, bảo trì và kiểm thử.

---

## Các lớp kiến trúc (Architecture Layers)

Ứng dụng được tổ chức theo 5 lớp chính:

1. **Presentation Layer** - Giao diện người dùng (Controllers + Views)
2. **Service Layer** - Logic nghiệp vụ (Business Logic)
3. **Data Access Layer** - Truy cập cơ sở dữ liệu (EF Core)
4. **Domain Model Layer** - Các mô hình dữ liệu (Entities, DTOs, ViewModels)
5. **Cross-Cutting Concerns** - Các chức năng chung (Logging, Security, Validation)

---

## 1. Presentation Layer (Lớp trình bày)

### 1.1. Controllers

**Vị trí:** `/Controllers/`

**Vai trò:**

- Nhận và xử lý HTTP requests từ client
- Điều phối các service để thực thi business logic
- Trả về Views hoặc JSON responses
- Xử lý validation đầu vào
- Quản lý authentication và authorization

**Các Controllers chính:**

#### A. Frontend Controllers (Dành cho khách hàng)

**HomeController** - Trang chủ và trang tĩnh

```
Routes: /, /about, /contact, /privacy
Chức năng:
- Hiển thị trang chủ với sản phẩm nổi bật
- Trang giới thiệu
- Trang liên hệ
- Chính sách bảo mật
```

**ProductsController** - Quản lý hiển thị sản phẩm

```
Routes: /products, /products/{slug}, /products/category/{slug}
Chức năng:
- Danh sách sản phẩm với filter/sort
- Chi tiết sản phẩm
- Sản phẩm theo danh mục
- Tìm kiếm sản phẩm
- Sản phẩm liên quan
```

**CartController** - Giỏ hàng

```
Routes: /cart, /cart/add, /cart/update, /cart/remove
Chức năng:
- Xem giỏ hàng
- Thêm sản phẩm vào giỏ
- Cập nhật số lượng
- Xóa sản phẩm khỏi giỏ
- Áp dụng mã giảm giá
```

**CheckoutController** - Thanh toán

```
Routes: /checkout, /checkout/payment, /checkout/complete
Chức năng:
- Trang thanh toán
- Chọn địa chỉ giao hàng
- Chọn phương thức thanh toán
- Xử lý thanh toán
- Trang xác nhận đơn hàng
```

**AccountController** - Tài khoản khách hàng

```
Routes: /account/*, /login, /register, /logout
Chức năng:
- Đăng nhập/đăng ký/đăng xuất
- Quên mật khẩu/Đổi mật khẩu
- Xem thông tin cá nhân
- Cập nhật profile
- Xác thực email
```

**MyOrdersController** - Đơn hàng của tôi

```
Routes: /my-orders, /my-orders/{id}
Chức năng:
- Danh sách đơn hàng
- Chi tiết đơn hàng
- Theo dõi vận chuyển
- Hủy đơn hàng
- Đánh giá sản phẩm
```

**WishlistController** - Danh sách yêu thích

```
Routes: /wishlist, /wishlist/add, /wishlist/remove
Chức năng:
- Xem sản phẩm yêu thích
- Thêm/xóa sản phẩm
```

**ReviewsController** - Đánh giá sản phẩm

```
Routes: /reviews/create, /reviews/edit, /reviews/delete
Chức năng:
- Viết đánh giá
- Sửa đánh giá
- Xóa đánh giá
- Upload hình ảnh review
```

**BlogController** - Blog thời trang

```
Routes: /blog, /blog/{slug}, /blog/category/{slug}
Chức năng:
- Danh sách bài viết
- Chi tiết bài viết
- Bài viết theo danh mục
- Tìm kiếm bài viết
```

#### B. Admin Controllers (Dành cho quản trị)

**AdminDashboardController** - Trang tổng quan

```
Routes: /admin, /admin/dashboard
Chức năng:
- Thống kê tổng quan (doanh thu, đơn hàng, khách hàng)
- Biểu đồ phân tích
- Sản phẩm bán chạy
- Đơn hàng mới
```

**AdminProductsController** - Quản lý sản phẩm

```
Routes: /admin/products/*
Chức năng:
- CRUD sản phẩm
- Quản lý variants (size, màu)
- Upload hình ảnh
- Quản lý tồn kho
- Import/Export sản phẩm
```

**AdminCategoriesController** - Quản lý danh mục

```
Routes: /admin/categories/*
Chức năng:
- CRUD danh mục
- Quản lý cấu trúc cây danh mục
- Sắp xếp thứ tự hiển thị
```

**AdminBrandsController** - Quản lý thương hiệu

```
Routes: /admin/brands/*
Chức năng:
- CRUD thương hiệu
- Upload logo
```

**AdminOrdersController** - Quản lý đơn hàng

```
Routes: /admin/orders/*
Chức năng:
- Danh sách đơn hàng
- Chi tiết đơn hàng
- Cập nhật trạng thái
- In hóa đơn
- Xuất báo cáo
```

**AdminCustomersController** - Quản lý khách hàng

```
Routes: /admin/customers/*
Chức năng:
- Danh sách khách hàng
- Chi tiết khách hàng
- Lịch sử mua hàng
- Khóa/Mở khóa tài khoản
```

**AdminCouponsController** - Quản lý mã giảm giá

```
Routes: /admin/coupons/*
Chức năng:
- CRUD mã giảm giá
- Theo dõi số lượt sử dụng
- Kích hoạt/Vô hiệu hóa
```

**AdminBlogsController** - Quản lý blog

```
Routes: /admin/blogs/*
Chức năng:
- CRUD bài viết blog
- Quản lý danh mục blog
- Phê duyệt bài viết
```

**AdminReviewsController** - Quản lý đánh giá

```
Routes: /admin/reviews/*
Chức năng:
- Danh sách đánh giá
- Phê duyệt đánh giá
- Xóa đánh giá spam
```

**AdminReportsController** - Báo cáo & Thống kê

```
Routes: /admin/reports/*
Chức năng:
- Báo cáo doanh thu
- Báo cáo sản phẩm
- Báo cáo khách hàng
- Xuất Excel/PDF
```

**AdminSettingsController** - Cấu hình hệ thống

```
Routes: /admin/settings/*
Chức năng:
- Cấu hình chung
- Cấu hình email
- Cấu hình thanh toán
- Cấu hình vận chuyển
```

### 1.2. Views

**Vị trí:** `/Views/`

**Cấu trúc thư mục:**

```
Views/
├── Shared/                  # Views dùng chung
│   ├── _Layout.cshtml      # Layout chính
│   ├── _AdminLayout.cshtml # Layout admin
│   ├── _LoginPartial.cshtml
│   ├── _Pagination.cshtml
│   ├── _ProductCard.cshtml
│   └── Error.cshtml
├── Home/
│   ├── Index.cshtml        # Trang chủ
│   ├── About.cshtml
│   ├── Contact.cshtml
│   └── Privacy.cshtml
├── Products/
│   ├── Index.cshtml        # Danh sách sản phẩm
│   ├── Details.cshtml      # Chi tiết sản phẩm
│   ├── Category.cshtml     # Sản phẩm theo danh mục
│   └── Search.cshtml       # Kết quả tìm kiếm
├── Cart/
│   └── Index.cshtml        # Giỏ hàng
├── Checkout/
│   ├── Index.cshtml        # Thông tin đặt hàng
│   ├── Payment.cshtml      # Thanh toán
│   └── Complete.cshtml     # Hoàn tất
├── Account/
│   ├── Login.cshtml
│   ├── Register.cshtml
│   ├── Profile.cshtml
│   ├── ChangePassword.cshtml
│   └── Addresses.cshtml
├── MyOrders/
│   ├── Index.cshtml        # Danh sách đơn hàng
│   └── Details.cshtml      # Chi tiết đơn hàng
├── Wishlist/
│   └── Index.cshtml
├── Blog/
│   ├── Index.cshtml
│   └── Details.cshtml
└── Admin/
    ├── Dashboard/
    ├── Products/
    ├── Categories/
    ├── Orders/
    ├── Customers/
    ├── Coupons/
    ├── Blogs/
    ├── Reviews/
    ├── Reports/
    └── Settings/
```

---

## 2. Service Layer (Lớp dịch vụ)

### 2.1. Service Interfaces

**Vị trí:** `/Services/Interfaces/`

**Vai trò:**

- Định nghĩa các phương thức nghiệp vụ
- Tạo contract cho các implementations
- Hỗ trợ Dependency Injection
- Dễ dàng mock để testing

**Các Interfaces chính:**

**IAccountService** - Quản lý tài khoản

```csharp
- Task<bool> RegisterAsync(RegisterDto dto)
- Task<bool> LoginAsync(LoginDto dto)
- Task LogoutAsync()
- Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
- Task<bool> ResetPasswordAsync(string email, string newPassword)
- Task<bool> VerifyEmailAsync(string token)
- Task<UserDto> GetUserByIdAsync(int userId)
- Task<UserDto> GetUserByEmailAsync(string email)
- Task<bool> UpdateProfileAsync(int userId, UpdateProfileDto dto)
```

**IProductService** - Quản lý sản phẩm

```csharp
- Task<IEnumerable<ProductDto>> GetAllProductsAsync()
- Task<PagedResult<ProductDto>> GetProductsPagedAsync(ProductFilterDto filter)
- Task<ProductDetailsDto> GetProductByIdAsync(int productId)
- Task<ProductDetailsDto> GetProductBySlugAsync(string slug)
- Task<int> CreateProductAsync(CreateProductDto dto)
- Task<bool> UpdateProductAsync(int productId, UpdateProductDto dto)
- Task<bool> DeleteProductAsync(int productId)
- Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int take)
- Task<IEnumerable<ProductDto>> GetNewProductsAsync(int take)
- Task<IEnumerable<ProductDto>> GetBestSellerProductsAsync(int take)
- Task<IEnumerable<ProductDto>> GetRelatedProductsAsync(int productId, int take)
- Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId)
- Task<IEnumerable<ProductDto>> SearchProductsAsync(string keyword)
- Task<bool> UpdateStockAsync(int variantId, int quantity)
- Task<bool> IncrementViewCountAsync(int productId)
```

**IProductVariantService** - Quản lý biến thể sản phẩm

```csharp
- Task<IEnumerable<ProductVariantDto>> GetVariantsByProductIdAsync(int productId)
- Task<ProductVariantDto> GetVariantByIdAsync(int variantId)
- Task<int> CreateVariantAsync(CreateProductVariantDto dto)
- Task<bool> UpdateVariantAsync(int variantId, UpdateProductVariantDto dto)
- Task<bool> DeleteVariantAsync(int variantId)
- Task<bool> CheckStockAsync(int variantId, int quantity)
- Task<bool> UpdateStockAsync(int variantId, int quantity, string type) // type: Add, Subtract, Set
```

**ICategoryService** - Quản lý danh mục

```csharp
- Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
- Task<IEnumerable<CategoryDto>> GetRootCategoriesAsync()
- Task<IEnumerable<CategoryDto>> GetSubCategoriesAsync(int parentId)
- Task<CategoryDto> GetCategoryByIdAsync(int categoryId)
- Task<CategoryDto> GetCategoryBySlugAsync(string slug)
- Task<int> CreateCategoryAsync(CreateCategoryDto dto)
- Task<bool> UpdateCategoryAsync(int categoryId, UpdateCategoryDto dto)
- Task<bool> DeleteCategoryAsync(int categoryId)
- Task<CategoryTreeDto> GetCategoryTreeAsync()
```

**IBrandService** - Quản lý thương hiệu

```csharp
- Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
- Task<BrandDto> GetBrandByIdAsync(int brandId)
- Task<int> CreateBrandAsync(CreateBrandDto dto)
- Task<bool> UpdateBrandAsync(int brandId, UpdateBrandDto dto)
- Task<bool> DeleteBrandAsync(int brandId)
```

**ICartService** - Quản lý giỏ hàng

```csharp
- Task<ShoppingCartDto> GetCartByUserIdAsync(int userId)
- Task<bool> AddToCartAsync(int userId, AddToCartDto dto)
- Task<bool> UpdateCartItemAsync(int cartItemId, int quantity)
- Task<bool> RemoveFromCartAsync(int cartItemId)
- Task<bool> ClearCartAsync(int userId)
- Task<decimal> GetCartTotalAsync(int userId)
- Task<int> GetCartItemCountAsync(int userId)
```

**IOrderService** - Quản lý đơn hàng

```csharp
- Task<string> CreateOrderAsync(int userId, CreateOrderDto dto)
- Task<OrderDetailsDto> GetOrderByIdAsync(int orderId)
- Task<OrderDetailsDto> GetOrderByCodeAsync(string orderCode)
- Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(int userId)
- Task<PagedResult<OrderDto>> GetAllOrdersPagedAsync(OrderFilterDto filter)
- Task<bool> UpdateOrderStatusAsync(int orderId, string status)
- Task<bool> CancelOrderAsync(int orderId, string reason)
- Task<bool> ConfirmPaymentAsync(int orderId)
- Task<OrderStatisticsDto> GetOrderStatisticsAsync(DateTime? from, DateTime? to)
```

**ICouponService** - Quản lý mã giảm giá

```csharp
- Task<CouponDto> GetCouponByCodeAsync(string code)
- Task<bool> ValidateCouponAsync(string code, decimal orderAmount)
- Task<decimal> CalculateDiscountAsync(string code, decimal orderAmount)
- Task<bool> UseCouponAsync(string code)
- Task<int> CreateCouponAsync(CreateCouponDto dto)
- Task<bool> UpdateCouponAsync(int couponId, UpdateCouponDto dto)
- Task<bool> DeleteCouponAsync(int couponId)
```

**IReviewService** - Quản lý đánh giá

```csharp
- Task<IEnumerable<ReviewDto>> GetReviewsByProductIdAsync(int productId)
- Task<ReviewDto> GetReviewByIdAsync(int reviewId)
- Task<int> CreateReviewAsync(CreateReviewDto dto)
- Task<bool> UpdateReviewAsync(int reviewId, UpdateReviewDto dto)
- Task<bool> DeleteReviewAsync(int reviewId)
- Task<bool> ApproveReviewAsync(int reviewId)
- Task<ReviewStatisticsDto> GetProductReviewStatisticsAsync(int productId)
- Task<bool> CanUserReviewProductAsync(int userId, int productId)
```

**IWishlistService** - Quản lý yêu thích

```csharp
- Task<IEnumerable<ProductDto>> GetWishlistByUserIdAsync(int userId)
- Task<bool> AddToWishlistAsync(int userId, int productId)
- Task<bool> RemoveFromWishlistAsync(int userId, int productId)
- Task<bool> IsInWishlistAsync(int userId, int productId)
- Task<int> GetWishlistCountAsync(int userId)
```

**IAddressService** - Quản lý địa chỉ

```csharp
- Task<IEnumerable<AddressDto>> GetAddressesByUserIdAsync(int userId)
- Task<AddressDto> GetAddressByIdAsync(int addressId)
- Task<AddressDto> GetDefaultAddressAsync(int userId)
- Task<int> CreateAddressAsync(CreateAddressDto dto)
- Task<bool> UpdateAddressAsync(int addressId, UpdateAddressDto dto)
- Task<bool> DeleteAddressAsync(int addressId)
- Task<bool> SetDefaultAddressAsync(int addressId)
```

**IBlogService** - Quản lý blog

```csharp
- Task<PagedResult<BlogDto>> GetBlogsPagedAsync(BlogFilterDto filter)
- Task<BlogDetailsDto> GetBlogByIdAsync(int blogId)
- Task<BlogDetailsDto> GetBlogBySlugAsync(string slug)
- Task<int> CreateBlogAsync(CreateBlogDto dto)
- Task<bool> UpdateBlogAsync(int blogId, UpdateBlogDto dto)
- Task<bool> DeleteBlogAsync(int blogId)
- Task<bool> PublishBlogAsync(int blogId)
- Task<bool> IncrementViewCountAsync(int blogId)
```

**IEmailService** - Gửi email

```csharp
- Task SendEmailAsync(string to, string subject, string body)
- Task SendWelcomeEmailAsync(string to, string userName)
- Task SendOrderConfirmationEmailAsync(string to, string orderCode)
- Task SendPasswordResetEmailAsync(string to, string resetLink)
- Task SendEmailVerificationAsync(string to, string verificationLink)
```

**IFileService** - Quản lý file

```csharp
- Task<string> UploadImageAsync(IFormFile file, string folder)
- Task<bool> DeleteImageAsync(string imageUrl)
- Task<List<string>> UploadMultipleImagesAsync(List<IFormFile> files, string folder)
```

**IReportService** - Báo cáo & Thống kê

```csharp
- Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
- Task<RevenueReportDto> GetRevenueReportAsync(DateTime from, DateTime to)
- Task<IEnumerable<TopProductDto>> GetTopSellingProductsAsync(int take)
- Task<IEnumerable<TopCustomerDto>> GetTopCustomersAsync(int take)
- Task<byte[]> ExportOrdersToExcelAsync(OrderFilterDto filter)
- Task<byte[]> ExportProductsToExcelAsync()
```

### 2.2. Service Implementations

**Vị trí:** `/Services/Implementations/`

**Vai trò:**

- Triển khai các interface đã định nghĩa
- Xử lý business logic
- Tương tác với DbContext
- Validation dữ liệu
- Xử lý exceptions

**Quy tắc:**

- 1 Service chỉ quản lý 1 domain entity chính
- Sử dụng DTOs để trao đổi dữ liệu
- Không trả về Entity trực tiếp
- Log các operations quan trọng
- Handle exceptions properly

---

## 3. Data Access Layer (Lớp truy cập dữ liệu)

### 3.1. DbContext

**Vị trí:** `/Data/ApplicationDbContext.cs`

**Vai trò:**

- Quản lý kết nối database
- Định nghĩa DbSets
- Cấu hình relationships
- Seed dữ liệu mẫu

```csharp
public class ApplicationDbContext : DbContext
{
    // DbSets
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductVariant> ProductVariants { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<ShoppingCart> ShoppingCarts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<Blog> Blogs { get; set; }
    public DbSet<Banner> Banners { get; set; }
    public DbSet<Setting> Settings { get; set; }
    // ... more DbSets
}
```

### 3.2. Configurations

**Vị trí:** `/Data/Configurations/`

**Vai trò:**

- Cấu hình Entity bằng Fluent API
- Định nghĩa relationships
- Indexes, constraints
- Default values

**Ví dụ:**

```csharp
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.ProductId);

        builder.Property(p => p.ProductName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.BasePrice)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        builder.HasIndex(p => p.Slug).IsUnique();
    }
}
```

### 3.3. Seeders

**Vị trí:** `/Data/Seeders/`

**Vai trò:**

- Khởi tạo dữ liệu mẫu
- Tạo admin account
- Seed categories, brands
- Tạo sản phẩm demo

---

## 4. Domain Model Layer

### 4.1. Entities

**Vị trí:** `/Models/Entities/`

**Vai trò:**

- Ánh xạ tới database tables
- Định nghĩa properties và relationships
- Data annotations

### 4.2. DTOs (Data Transfer Objects)

**Vị trí:** `/Models/DTOs/`

**Vai trò:**

- Truyền dữ liệu giữa các layers
- Validation rules
- Tách biệt Entity và View

**Phân loại:**

- `{Entity}Dto`: DTO cơ bản
- `Create{Entity}Dto`: Dùng để tạo mới
- `Update{Entity}Dto`: Dùng để cập nhật
- `{Entity}DetailsDto`: Chứa thông tin chi tiết + related entities

### 4.3. ViewModels

**Vị trí:** `/Models/ViewModels/`

**Vai trò:**

- Dữ liệu cụ thể cho Views
- Kết hợp nhiều DTOs
- Display-specific properties

---

## 5. Cross-Cutting Concerns

### 5.1. Utilities

**Extensions** - `/Utilities/Extensions/`

- StringExtensions.cs
- DateTimeExtensions.cs
- EnumExtensions.cs

**Helpers** - `/Utilities/Helpers/`

- SlugHelper.cs
- PriceHelper.cs
- ImageHelper.cs
- PaginationHelper.cs

**Filters** - `/Utilities/Filters/`

- AdminOnlyAttribute.cs
- CustomerOnlyAttribute.cs
- ValidateModelAttribute.cs

**Constants** - `/Utilities/Constants/`

- AppConstants.cs
- ErrorMessages.cs
- SuccessMessages.cs

### 5.2. Middleware

- ExceptionHandlingMiddleware
- RequestLoggingMiddleware

---

## Luồng dữ liệu (Data Flow)

```
User Request
    ↓
Controller (Presentation Layer)
    ↓
Service (Business Logic Layer)
    ↓
DbContext (Data Access Layer)
    ↓
Database
    ↓
Entity → DTO → ViewModel
    ↓
View (Razor)
    ↓
Response to User
```

---

## Dependency Injection Container

**Đăng ký trong Program.cs:**

```csharp
// Services
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
// ... more services

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));
```

---

## Design Patterns sử dụng

1. **Repository Pattern** (implicit via EF Core)
2. **Service Pattern** - Business logic isolation
3. **DTO Pattern** - Data transfer
4. **Dependency Injection Pattern**
5. **MVC Pattern**
6. **Factory Pattern** - Object creation
7. **Singleton Pattern** - Shared services

---

## Best Practices

1. **Separation of Concerns** - Tách biệt rõ ràng các layers
2. **DRY (Don't Repeat Yourself)** - Tránh code trùng lặp
3. **SOLID Principles**
4. **Async/Await** - Tất cả I/O operations
5. **Exception Handling** - Try-catch ở service layer
6. **Logging** - Log critical operations
7. **Input Validation** - Validate ở nhiều layers
8. **Security** - Authentication, Authorization, CSRF protection

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025
