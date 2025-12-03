# Cơ sở dữ liệu - MINHTAM Original Fashion Store

## Sơ đồ quan hệ (Database Schema)

### Bảng Users - Quản lý người dùng

```sql
Table Users {
  UserId int [pk, increment] // ID người dùng
  Username nvarchar(50) [not null, unique] // Tên đăng nhập
  Email nvarchar(100) [not null, unique] // Email
  PasswordHash nvarchar(255) [not null] // Mật khẩu đã mã hóa
  FullName nvarchar(100) [not null] // Họ tên đầy đủ
  Phone nvarchar(15) // Số điện thoại
  DateOfBirth date // Ngày sinh
  Gender nvarchar(10) // Giới tính: Male, Female, Other
  Avatar nvarchar(255) // Đường dẫn ảnh đại diện
  RoleId int [default: 3] // Vai trò: 1=Admin, 2=Staff, 3=Customer
  IsActive bit [default: 1] // Tài khoản còn hoạt động
  EmailVerified bit [default: 0] // Email đã xác thực
  LoyaltyPoints int [default: 0] // Điểm tích lũy
  CreatedDate datetime [default: `getdate()`]
  UpdatedDate datetime [default: `getdate()`]
}
```

**Ý nghĩa các trường:**

- `UserId`: ID duy nhất tự tăng
- `Username`: Tên đăng nhập, unique trong hệ thống
- `Email`: Email dùng để đăng nhập và liên lạc
- `PasswordHash`: Mật khẩu được mã hóa (BCrypt/SHA256)
- `RoleId`: Quyền truy cập (Admin, Staff, Customer)
- `LoyaltyPoints`: Điểm thưởng khi mua hàng, dùng để đổi voucher

---

### Bảng Roles - Vai trò người dùng

```sql
Table Roles {
  RoleId int [pk, increment]
  RoleName nvarchar(50) [not null, unique] // Admin, Staff, Customer
  Description nvarchar(200)
  CreatedDate datetime [default: `getdate()`]
}
```

**Các vai trò:**

- `Admin`: Quản trị viên - toàn quyền
- `Staff`: Nhân viên - quản lý đơn hàng, sản phẩm
- `Customer`: Khách hàng - mua sắm

---

### Bảng Categories - Danh mục sản phẩm

```sql
Table Categories {
  CategoryId int [pk, increment]
  CategoryName nvarchar(100) [not null]
  Slug nvarchar(100) [not null, unique] // URL-friendly name
  Description nvarchar(500)
  ParentCategoryId int [null] // Danh mục cha (cho danh mục con)
  ImageUrl nvarchar(255)
  DisplayOrder int [default: 0] // Thứ tự hiển thị
  IsActive bit [default: 1]
  CreatedDate datetime [default: `getdate()`]
  UpdatedDate datetime [default: `getdate()`]
}
```

**Ý nghĩa:**

- `ParentCategoryId`: NULL = danh mục gốc, NOT NULL = danh mục con
- `Slug`: Dùng cho SEO-friendly URL (vd: ao-thun, quan-jean)
- `DisplayOrder`: Sắp xếp thứ tự hiển thị trên menu

**Ví dụ cấu trúc:**

```
Áo (ParentCategoryId = NULL)
├── Áo Thun (ParentCategoryId = 1)
├── Áo Sơ Mi (ParentCategoryId = 1)
└── Áo Khoác (ParentCategoryId = 1)

Quần (ParentCategoryId = NULL)
├── Quần Jean (ParentCategoryId = 2)
└── Quần Tây (ParentCategoryId = 2)
```

---

### Bảng Brands - Thương hiệu

```sql
Table Brands {
  BrandId int [pk, increment]
  BrandName nvarchar(100) [not null, unique]
  Slug nvarchar(100) [not null, unique]
  Description nvarchar(500)
  LogoUrl nvarchar(255)
  Website nvarchar(255)
  IsActive bit [default: 1]
  CreatedDate datetime [default: `getdate()`]
  UpdatedDate datetime [default: `getdate()`]
}
```

**Ví dụ:** Nike, Adidas, Zara, H&M, Uniqlo...

---

### Bảng Products - Sản phẩm

```sql
Table Products {
  ProductId int [pk, increment]
  ProductName nvarchar(200) [not null]
  Slug nvarchar(200) [not null, unique]
  SKU nvarchar(50) [unique] // Mã sản phẩm
  Description nvarchar(max) // Mô tả chi tiết
  ShortDescription nvarchar(500) // Mô tả ngắn
  CategoryId int [not null]
  BrandId int
  BasePrice decimal(18,2) [not null] // Giá gốc
  SalePrice decimal(18,2) // Giá khuyến mãi (null = không giảm)
  CostPrice decimal(18,2) // Giá vốn (để tính lợi nhuận)
  TotalStock int [default: 0] // Tổng tồn kho (tính từ variants)
  TotalSold int [default: 0] // Tổng đã bán
  ViewCount int [default: 0] // Lượt xem
  IsFeatured bit [default: 0] // Sản phẩm nổi bật
  IsNew bit [default: 0] // Sản phẩm mới
  IsBestSeller bit [default: 0] // Bán chạy
  IsActive bit [default: 1]
  MetaTitle nvarchar(200) // SEO Title
  MetaDescription nvarchar(500) // SEO Description
  MetaKeywords nvarchar(200) // SEO Keywords
  CreatedDate datetime [default: `getdate()`]
  UpdatedDate datetime [default: `getdate()`]
}
```

**Ý nghĩa:**

- `SKU`: Stock Keeping Unit - mã định danh sản phẩm
- `BasePrice`: Giá niêm yết gốc
- `SalePrice`: Giá sau khi giảm (nếu có)
- `CostPrice`: Giá nhập hàng (chỉ admin thấy)
- `TotalStock`: Tổng số lượng tất cả các biến thể
- `IsFeatured/IsNew/IsBestSeller`: Các flag để hiển thị nhãn đặc biệt

---

### Bảng ProductVariants - Biến thể sản phẩm (Size + Color)

```sql
Table ProductVariants {
  VariantId int [pk, increment]
  ProductId int [not null]
  SKU nvarchar(50) [unique] // Mã riêng của biến thể
  Size nvarchar(20) [not null] // S, M, L, XL, XXL, 28, 29, 30...
  Color nvarchar(50) [not null] // Đỏ, Xanh, Trắng, Đen...
  ColorCode nvarchar(7) // Mã màu hex: #FF0000
  Stock int [default: 0] // Số lượng tồn kho
  AdditionalPrice decimal(18,2) [default: 0] // Giá tăng thêm (nếu có)
  IsActive bit [default: 1]
  CreatedDate datetime [default: `getdate()`]
}
```

**Ví dụ:**

```
Áo Thun Trơn (ProductId = 1)
├── Size S, Màu Đỏ, Stock: 10
├── Size S, Màu Xanh, Stock: 5
├── Size M, Màu Đỏ, Stock: 15
└── Size L, Màu Đen, Stock: 8
```

**Lưu ý:**

- Mỗi tổ hợp Size + Color = 1 variant
- Stock được quản lý ở cấp variant, không phải product
- AdditionalPrice: VD size XXL có thể tính thêm 20,000đ

---

### Bảng ProductImages - Hình ảnh sản phẩm

```sql
Table ProductImages {
  ImageId int [pk, increment]
  ProductId int [not null]
  VariantId int [null] // NULL = ảnh chung, NOT NULL = ảnh của variant cụ thể
  ImageUrl nvarchar(255) [not null]
  AltText nvarchar(200) // Text thay thế cho SEO
  DisplayOrder int [default: 0] // Thứ tự hiển thị
  IsMain bit [default: 0] // Ảnh chính (thumbnail)
  CreatedDate datetime [default: `getdate()`]
}
```

**Ý nghĩa:**

- `VariantId = NULL`: Ảnh chung cho tất cả variants
- `VariantId = X`: Ảnh riêng cho variant cụ thể (VD: ảnh màu đỏ)
- `IsMain = 1`: Ảnh đại diện hiển thị trên listing

---

### Bảng ShoppingCarts - Giỏ hàng

```sql
Table ShoppingCarts {
  CartId int [pk, increment]
  UserId int [unique] // Mỗi user chỉ có 1 giỏ hàng
  CreatedDate datetime [default: `getdate()`]
  UpdatedDate datetime [default: `getdate()`]
}
```

---

### Bảng CartItems - Sản phẩm trong giỏ hàng

```sql
Table CartItems {
  CartItemId int [pk, increment]
  CartId int [not null]
  ProductId int [not null]
  VariantId int [not null] // Phải chọn variant cụ thể
  Quantity int [not null, default: 1]
  Price decimal(18,2) [not null] // Giá tại thời điểm thêm vào giỏ
  AddedDate datetime [default: `getdate()`]
}
```

**Lưu ý:**

- Lưu `Price` tại thời điểm add để tránh thay đổi giá ảnh hưởng giỏ hàng
- `Quantity`: Số lượng sản phẩm trong giỏ

---

### Bảng Orders - Đơn hàng

```sql
Table Orders {
  OrderId int [pk, increment]
  OrderCode nvarchar(20) [not null, unique] // Mã đơn: ORD20251126001
  UserId int [not null]

  // Thông tin người nhận
  ReceiverName nvarchar(100) [not null]
  ReceiverPhone nvarchar(15) [not null]
  ReceiverEmail nvarchar(100)
  ShippingAddress nvarchar(500) [not null]
  Province nvarchar(100) [not null]
  District nvarchar(100) [not null]
  Ward nvarchar(100) [not null]

  // Thông tin đơn hàng
  SubTotal decimal(18,2) [not null] // Tổng tiền sản phẩm
  ShippingFee decimal(18,2) [default: 0] // Phí vận chuyển
  DiscountAmount decimal(18,2) [default: 0] // Giảm giá
  TotalAmount decimal(18,2) [not null] // Tổng cuối = SubTotal + ShippingFee - Discount

  // Trạng thái và thanh toán
  Status nvarchar(20) [default: 'Pending'] // Pending, Confirmed, Processing, Shipping, Delivered, Cancelled, Returned
  PaymentMethod nvarchar(50) [not null] // COD, BankTransfer, VNPay, MoMo
  PaymentStatus nvarchar(20) [default: 'Unpaid'] // Unpaid, Paid, Refunded
  IsPaid bit [default: 0]
  PaidDate datetime

  // Khuyến mãi
  CouponId int
  CouponCode nvarchar(50)

  // Ghi chú
  CustomerNote nvarchar(500) // Ghi chú của khách
  AdminNote nvarchar(500) // Ghi chú nội bộ
  CancelReason nvarchar(500) // Lý do hủy đơn

  // Điểm tích lũy
  LoyaltyPointsEarned int [default: 0] // Điểm được cộng từ đơn này
  LoyaltyPointsUsed int [default: 0] // Điểm đã dùng để giảm giá
  LoyaltyDiscountAmount decimal(18,2) [default: 0] // Số tiền giảm từ điểm

  // Thời gian
  OrderDate datetime [default: `getdate()`]
  ConfirmedDate datetime
  ShippedDate datetime
  DeliveredDate datetime
  CancelledDate datetime
  UpdatedDate datetime [default: `getdate()`]
}
```

**Trạng thái đơn hàng (Status):**

1. `Pending`: Chờ xác nhận
2. `Confirmed`: Đã xác nhận
3. `Processing`: Đang chuẩn bị hàng
4. `Shipping`: Đang giao hàng
5. `Delivered`: Đã giao thành công
6. `Cancelled`: Đã hủy
7. `Returned`: Đã trả hàng

**Trạng thái thanh toán (PaymentStatus):**

- `Unpaid`: Chưa thanh toán
- `Paid`: Đã thanh toán
- `Refunded`: Đã hoàn tiền

---

### Bảng OrderDetails - Chi tiết đơn hàng

```sql
Table OrderDetails {
  OrderDetailId int [pk, increment]
  OrderId int [not null]
  ProductId int [not null]
  VariantId int [not null]
  ProductName nvarchar(200) [not null] // Lưu tên tại thời điểm mua
  VariantInfo nvarchar(100) [not null] // "Size: M, Color: Đỏ"
  Quantity int [not null]
  UnitPrice decimal(18,2) [not null] // Giá tại thời điểm mua
  TotalPrice decimal(18,2) [not null] // = Quantity * UnitPrice
  CreatedDate datetime [default: `getdate()`]
}
```

**Lưu ý:**

- Lưu tên sản phẩm và thông tin variant để tránh mất dữ liệu khi sản phẩm bị xóa
- `UnitPrice`: Giá tại thời điểm đặt hàng (có thể khác giá hiện tại)

---

### Bảng Addresses - Địa chỉ giao hàng

```sql
Table Addresses {
  AddressId int [pk, increment]
  UserId int [not null]
  ReceiverName nvarchar(100) [not null]
  Phone nvarchar(15) [not null]
  Province nvarchar(100) [not null]
  District nvarchar(100) [not null]
  Ward nvarchar(100) [not null]
  DetailAddress nvarchar(500) [not null]
  IsDefault bit [default: 0] // Địa chỉ mặc định
  CreatedDate datetime [default: `getdate()`]
  UpdatedDate datetime [default: `getdate()`]
}
```

**Lưu ý:**

- Mỗi user có thể có nhiều địa chỉ
- Chỉ 1 địa chỉ được đánh dấu `IsDefault = 1`

---

### Bảng Reviews - Đánh giá sản phẩm

```sql
Table Reviews {
  ReviewId int [pk, increment]
  ProductId int [not null]
  UserId int [not null]
  OrderDetailId int // Chỉ cho review nếu đã mua
  Rating int [not null] // 1-5 sao
  Title nvarchar(200)
  Comment nvarchar(1000)
  IsVerifiedPurchase bit [default: 0] // Đã mua hàng xác nhận
  IsApproved bit [default: 0] // Admin duyệt
  LikesCount int [default: 0] // Số người thấy hữu ích
  CreatedDate datetime [default: `getdate()`]
  UpdatedDate datetime [default: `getdate()`]
}
```

---

### Bảng ReviewImages - Hình ảnh đánh giá

```sql
Table ReviewImages {
  ReviewImageId int [pk, increment]
  ReviewId int [not null]
  ImageUrl nvarchar(255) [not null]
  CreatedDate datetime [default: `getdate()`]
}
```

---

### Bảng Coupons - Mã giảm giá

```sql
Table Coupons {
  CouponId int [pk, increment]
  CouponCode nvarchar(50) [not null, unique]
  Description nvarchar(200)
  DiscountType nvarchar(20) [not null] // Percentage, FixedAmount
  DiscountValue decimal(18,2) [not null] // % hoặc số tiền
  MinOrderAmount decimal(18,2) // Giá trị đơn hàng tối thiểu
  MaxDiscountAmount decimal(18,2) // Giảm tối đa (cho Percentage)
  UsageLimit int // Số lần sử dụng tối đa (NULL = không giới hạn)
  UsedCount int [default: 0] // Số lần đã dùng
  StartDate datetime
  EndDate datetime
  IsActive bit [default: 1]
  CreatedDate datetime [default: `getdate()`]
}
```

**Ví dụ:**

- `FREESHIP50K`: Giảm 50,000đ phí ship cho đơn từ 500,000đ
- `SALE20`: Giảm 20% tối đa 100,000đ
- `NEWMEMBER`: Giảm 50,000đ cho khách hàng mới

---

### Bảng Wishlists - Sản phẩm yêu thích

```sql
Table Wishlists {
  WishlistId int [pk, increment]
  UserId int [not null]
  ProductId int [not null]
  AddedDate datetime [default: `getdate()`]
}
```

**Constraint:** UNIQUE(UserId, ProductId) - mỗi sản phẩm chỉ thêm 1 lần

---

### Bảng BlogCategories - Danh mục blog

```sql
Table BlogCategories {
  BlogCategoryId int [pk, increment]
  CategoryName nvarchar(100) [not null]
  Slug nvarchar(100) [not null, unique]
  Description nvarchar(500)
  IsActive bit [default: 1]
  CreatedDate datetime [default: `getdate()`]
}
```

---

### Bảng Blogs - Bài viết blog

```sql
Table Blogs {
  BlogId int [pk, increment]
  Title nvarchar(200) [not null]
  Slug nvarchar(200) [not null, unique]
  Summary nvarchar(500)
  Content nvarchar(max) [not null]
  FeaturedImage nvarchar(255)
  CategoryId int
  AuthorId int [not null]
  ViewCount int [default: 0]
  IsPublished bit [default: 0]
  PublishedDate datetime
  MetaTitle nvarchar(200)
  MetaDescription nvarchar(500)
  MetaKeywords nvarchar(200)
  CreatedDate datetime [default: `getdate()`]
  UpdatedDate datetime [default: `getdate()`]
}
```

---

### Bảng Banners - Banner quảng cáo

```sql
Table Banners {
  BannerId int [pk, increment]
  Title nvarchar(200)
  ImageUrl nvarchar(255) [not null]
  LinkUrl nvarchar(500)
  Position nvarchar(50) // Homepage, Category, Product
  DisplayOrder int [default: 0]
  StartDate datetime
  EndDate datetime
  IsActive bit [default: 1]
  CreatedDate datetime [default: `getdate()`]
}
```

---

### Bảng Settings - Cấu hình hệ thống

```sql
Table Settings {
  SettingId int [pk, increment]
  SettingKey nvarchar(50) [not null, unique]
  SettingValue nvarchar(max) [not null]
  Description nvarchar(200)
  UpdatedDate datetime [default: `getdate()`]
}
```

**Các setting:**

- `SiteName`: Tên website
- `SiteEmail`: Email liên hệ
- `SitePhone`: SĐT liên hệ
- `FreeShipAmount`: Miễn phí ship từ giá trị đơn hàng
- `PointsPerAmount`: 1 điểm được cộng khi mua X vnđ
- `PointRedeemValue`: Giá trị quy đổi 1 điểm (VNĐ)
- `DefaultShippingFee`: Phí ship mặc định
- `FacebookUrl`, `InstagramUrl`: Social media links

---

### Bảng Notifications - Thông báo

```sql
Table Notifications {
  NotificationId int [pk, increment]
  UserId int
  Title nvarchar(200) [not null]
  Message nvarchar(500) [not null]
  Type nvarchar(50) // Order, Promotion, System
  ReferenceId int // OrderId hoặc ID liên quan
  IsRead bit [default: 0]
  CreatedDate datetime [default: `getdate()`]
}
```

---

## Quan hệ giữa các bảng (Relationships)

```sql
// User relationships
Ref: Users.RoleId > Roles.RoleId
Ref: ShoppingCarts.UserId - Users.UserId [one-to-one]
Ref: Orders.UserId > Users.UserId
Ref: Addresses.UserId > Users.UserId
Ref: Reviews.UserId > Users.UserId
Ref: Wishlists.UserId > Users.UserId
Ref: Blogs.AuthorId > Users.UserId
Ref: Notifications.UserId > Users.UserId

// Product relationships
Ref: Products.CategoryId > Categories.CategoryId
Ref: Products.BrandId > Brands.BrandId
Ref: ProductVariants.ProductId > Products.ProductId
Ref: ProductImages.ProductId > Products.ProductId
Ref: ProductImages.VariantId > ProductVariants.VariantId
Ref: Reviews.ProductId > Products.ProductId
Ref: Wishlists.ProductId > Products.ProductId

// Category relationships
Ref: Categories.ParentCategoryId > Categories.CategoryId

// Cart relationships
Ref: CartItems.CartId > ShoppingCarts.CartId
Ref: CartItems.ProductId > Products.ProductId
Ref: CartItems.VariantId > ProductVariants.VariantId

// Order relationships
Ref: Orders.CouponId > Coupons.CouponId
Ref: OrderDetails.OrderId > Orders.OrderId
Ref: OrderDetails.ProductId > Products.ProductId
Ref: OrderDetails.VariantId > ProductVariants.VariantId
Ref: Reviews.OrderDetailId > OrderDetails.OrderDetailId

// Blog relationships
Ref: Blogs.CategoryId > BlogCategories.BlogCategoryId

// Review relationships
Ref: ReviewImages.ReviewId > Reviews.ReviewId
```

---

## Indexes để tối ưu performance

```sql
-- Users
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_Username ON Users(Username);
CREATE INDEX IX_Users_RoleId ON Users(RoleId);

-- Products
CREATE INDEX IX_Products_CategoryId ON Products(CategoryId);
CREATE INDEX IX_Products_BrandId ON Products(BrandId);
CREATE INDEX IX_Products_Slug ON Products(Slug);
CREATE INDEX IX_Products_IsActive ON Products(IsActive);

-- Orders
CREATE INDEX IX_Orders_UserId ON Orders(UserId);
CREATE INDEX IX_Orders_OrderCode ON Orders(OrderCode);
CREATE INDEX IX_Orders_Status ON Orders(Status);
CREATE INDEX IX_Orders_OrderDate ON Orders(OrderDate);

-- Reviews
CREATE INDEX IX_Reviews_ProductId ON Reviews(ProductId);
CREATE INDEX IX_Reviews_UserId ON Reviews(UserId);
```

---

## Trigger tự động cập nhật

```sql
-- Tự động cập nhật TotalStock của Product khi ProductVariant thay đổi
CREATE TRIGGER trg_UpdateProductStock
ON ProductVariants
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    UPDATE Products
    SET TotalStock = (
        SELECT ISNULL(SUM(Stock), 0)
        FROM ProductVariants
        WHERE ProductId = Products.ProductId
    )
    WHERE ProductId IN (
        SELECT ProductId FROM inserted
        UNION
        SELECT ProductId FROM deleted
    );
END;

-- Tự động tính TotalAmount của Order
CREATE TRIGGER trg_CalculateOrderTotal
ON Orders
AFTER INSERT, UPDATE
AS
BEGIN
    UPDATE Orders
    SET TotalAmount = SubTotal + ShippingFee - DiscountAmount
    WHERE OrderId IN (SELECT OrderId FROM inserted);
END;
```

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025
