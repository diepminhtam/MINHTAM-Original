# Service Interfaces Documentation - MINHTAM Original Fashion Store

Tài liệu này mô tả chi tiết tất cả các Service Interfaces trong hệ thống, bao gồm các phương thức, tham số và giá trị trả về.

---

## Mục lục

1. [IAccountService](#1-iaccountservice)
2. [IProductService](#2-iproductservice)
3. [IProductVariantService](#3-iproductvariantservice)
4. [ICategoryService](#4-icategoryservice)
5. [IBrandService](#5-ibrandservice)
6. [ICartService](#6-icartservice)
7. [IOrderService](#7-iorderservice)
8. [ICouponService](#8-icouponservice)
9. [IReviewService](#9-ireviewservice)
10. [IWishlistService](#10-iwishlistservice)
11. [IAddressService](#11-iaddressservice)
12. [IBlogService](#12-iblogservice)
13. [IEmailService](#13-iemailservice)
14. [IFileService](#14-ifileservice)
15. [IReportService](#15-ireportservice)

---

## 1. IAccountService

Quản lý xác thực và tài khoản người dùng.

### Methods:

#### RegisterAsync

```csharp
Task<ServiceResult<UserDto>> RegisterAsync(RegisterDto dto)
```

**Mô tả:** Đăng ký tài khoản mới

**Parameters:**

- `dto.Email` (string, required): Email đăng ký
- `dto.Password` (string, required): Mật khẩu (tối thiểu 6 ký tự)
- `dto.FullName` (string, required): Họ tên
- `dto.Phone` (string, optional): Số điện thoại
- `dto.DateOfBirth` (DateTime?, optional): Ngày sinh

**Returns:** `ServiceResult<UserDto>`

- `Success = true`: Đăng ký thành công, trả về thông tin user
- `Success = false`: Đăng ký thất bại, Message chứa lỗi

**Business Rules:**

- Email phải unique trong hệ thống
- Username tự động = Email
- Password được hash bằng BCrypt
- Mặc định Role = Customer
- Gửi email xác thực sau khi đăng ký
- LoyaltyPoints = 0

---

#### LoginAsync

```csharp
Task<ServiceResult<UserDto>> LoginAsync(LoginDto dto)
```

**Mô tả:** Đăng nhập vào hệ thống

**Parameters:**

- `dto.Email` (string, required): Email
- `dto.Password` (string, required): Mật khẩu
- `dto.RememberMe` (bool): Ghi nhớ đăng nhập

**Returns:** `ServiceResult<UserDto>`

**Business Rules:**

- Kiểm tra email tồn tại
- Verify password hash
- Kiểm tra IsActive = true
- Cập nhật LastLoginDate
- Trả về thông tin user + role

---

#### ChangePasswordAsync

```csharp
Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordDto dto)
```

**Mô tả:** Đổi mật khẩu

**Parameters:**

- `userId` (int): ID người dùng
- `dto.CurrentPassword` (string, required): Mật khẩu hiện tại
- `dto.NewPassword` (string, required): Mật khẩu mới
- `dto.ConfirmPassword` (string, required): Xác nhận mật khẩu mới

**Returns:** `ServiceResult`

**Business Rules:**

- Verify current password
- NewPassword != CurrentPassword
- NewPassword = ConfirmPassword
- Hash và lưu mật khẩu mới
- Gửi email thông báo đổi mật khẩu

---

#### ForgotPasswordAsync

```csharp
Task<ServiceResult> ForgotPasswordAsync(string email)
```

**Mô tả:** Yêu cầu reset mật khẩu

**Parameters:**

- `email` (string): Email tài khoản

**Returns:** `ServiceResult`

**Business Rules:**

- Kiểm tra email tồn tại
- Tạo reset token (GUID, expires sau 1 giờ)
- Lưu token vào database
- Gửi email chứa link reset

---

#### ResetPasswordAsync

```csharp
Task<ServiceResult> ResetPasswordAsync(ResetPasswordDto dto)
```

**Mô tả:** Reset mật khẩu với token

**Parameters:**

- `dto.Token` (string, required): Reset token từ email
- `dto.NewPassword` (string, required): Mật khẩu mới
- `dto.ConfirmPassword` (string, required): Xác nhận mật khẩu

**Returns:** `ServiceResult`

**Business Rules:**

- Validate token (chưa expire, chưa sử dụng)
- NewPassword = ConfirmPassword
- Hash và lưu mật khẩu mới
- Đánh dấu token đã sử dụng
- Gửi email xác nhận

---

#### VerifyEmailAsync

```csharp
Task<ServiceResult> VerifyEmailAsync(string token)
```

**Mô tả:** Xác thực email

**Parameters:**

- `token` (string): Email verification token

**Returns:** `ServiceResult`

**Business Rules:**

- Validate token
- Set EmailVerified = true
- Cộng 50 loyalty points (bonus đăng ký)

---

#### UpdateProfileAsync

```csharp
Task<ServiceResult<UserDto>> UpdateProfileAsync(int userId, UpdateProfileDto dto)
```

**Mô tả:** Cập nhật thông tin cá nhân

**Parameters:**

- `userId` (int): ID người dùng
- `dto.FullName` (string): Họ tên
- `dto.Phone` (string): SĐT
- `dto.DateOfBirth` (DateTime?): Ngày sinh
- `dto.Gender` (Gender?): Giới tính
- `dto.Avatar` (string): URL ảnh đại diện

**Returns:** `ServiceResult<UserDto>`

**Business Rules:**

- Không cho phép thay đổi Email, Username, Role
- Validate phone format nếu có
- Cập nhật UpdatedDate

---

## 2. IProductService

Quản lý sản phẩm.

### Methods:

#### GetAllProductsAsync

```csharp
Task<ServiceResult<IEnumerable<ProductDto>>> GetAllProductsAsync(bool includeInactive = false)
```

**Mô tả:** Lấy tất cả sản phẩm

**Parameters:**

- `includeInactive` (bool): Có bao gồm sản phẩm inactive không

**Returns:** Danh sách ProductDto

---

#### GetProductsPagedAsync

```csharp
Task<ServiceResult<PagedResult<ProductDto>>> GetProductsPagedAsync(ProductFilterDto filter)
```

**Mô tả:** Lấy sản phẩm có phân trang và filter

**Parameters:**

```csharp
public class ProductFilterDto
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Size { get; set; }
    public string? Color { get; set; }
    public string? SearchKeyword { get; set; }
    public ProductSortBy SortBy { get; set; } = ProductSortBy.Newest;
    public bool? IsFeatured { get; set; }
    public bool? IsNew { get; set; }
    public bool? IsBestSeller { get; set; }
}
```

**Returns:** `PagedResult<ProductDto>`

```csharp
public class PagedResult<T>
{
    public List<T> Items { get; set; }
    public int TotalItems { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrevious { get; set; }
    public bool HasNext { get; set; }
}
```

---

#### GetProductByIdAsync

```csharp
Task<ServiceResult<ProductDetailsDto>> GetProductByIdAsync(int productId)
```

**Mô tả:** Lấy chi tiết sản phẩm theo ID

**Returns:** `ProductDetailsDto` (bao gồm variants, images, category, brand)

---

#### GetProductBySlugAsync

```csharp
Task<ServiceResult<ProductDetailsDto>> GetProductBySlugAsync(string slug)
```

**Mô tả:** Lấy chi tiết sản phẩm theo slug (SEO-friendly URL)

---

#### CreateProductAsync

```csharp
Task<ServiceResult<int>> CreateProductAsync(CreateProductDto dto)
```

**Mô tả:** Tạo sản phẩm mới

**Parameters:**

```csharp
public class CreateProductDto
{
    public string ProductName { get; set; }
    public string Description { get; set; }
    public string ShortDescription { get; set; }
    public int CategoryId { get; set; }
    public int? BrandId { get; set; }
    public decimal BasePrice { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal? CostPrice { get; set; }
    public string? SKU { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsNew { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }
}
```

**Returns:** ID sản phẩm vừa tạo

**Business Rules:**

- Tự động generate Slug từ ProductName
- SKU tự động nếu không cung cấp: "PRD" + Timestamp
- TotalStock = 0 (sẽ update khi add variants)
- IsActive = true

---

#### UpdateProductAsync

```csharp
Task<ServiceResult> UpdateProductAsync(int productId, UpdateProductDto dto)
```

**Mô tả:** Cập nhật sản phẩm

---

#### DeleteProductAsync

```csharp
Task<ServiceResult> DeleteProductAsync(int productId)
```

**Mô tả:** Xóa sản phẩm (soft delete)

**Business Rules:**

- Set IsActive = false thay vì xóa vật lý
- Kiểm tra sản phẩm không có trong đơn hàng đang xử lý

---

#### GetFeaturedProductsAsync

```csharp
Task<ServiceResult<IEnumerable<ProductDto>>> GetFeaturedProductsAsync(int take = 8)
```

**Mô tả:** Lấy sản phẩm nổi bật (IsFeatured = true)

---

#### GetNewProductsAsync

```csharp
Task<ServiceResult<IEnumerable<ProductDto>>> GetNewProductsAsync(int take = 8)
```

**Mô tả:** Lấy sản phẩm mới (IsNew = true hoặc CreatedDate gần nhất)

---

#### GetBestSellerProductsAsync

```csharp
Task<ServiceResult<IEnumerable<ProductDto>>> GetBestSellerProductsAsync(int take = 8)
```

**Mô tả:** Lấy sản phẩm bán chạy (sort by TotalSold DESC)

---

#### GetRelatedProductsAsync

```csharp
Task<ServiceResult<IEnumerable<ProductDto>>> GetRelatedProductsAsync(int productId, int take = 4)
```

**Mô tả:** Lấy sản phẩm liên quan (cùng category, khác product)

---

#### SearchProductsAsync

```csharp
Task<ServiceResult<IEnumerable<ProductDto>>> SearchProductsAsync(string keyword)
```

**Mô tả:** Tìm kiếm sản phẩm theo keyword

**Business Rules:**

- Search trong ProductName, Description, SKU
- Case-insensitive

---

#### IncrementViewCountAsync

```csharp
Task<ServiceResult> IncrementViewCountAsync(int productId)
```

**Mô tả:** Tăng lượt xem sản phẩm

---

## 3. IProductVariantService

Quản lý biến thể sản phẩm (Size + Color).

### Methods:

#### GetVariantsByProductIdAsync

```csharp
Task<ServiceResult<IEnumerable<ProductVariantDto>>> GetVariantsByProductIdAsync(int productId)
```

**Mô tả:** Lấy tất cả variants của sản phẩm

---

#### GetVariantByIdAsync

```csharp
Task<ServiceResult<ProductVariantDto>> GetVariantByIdAsync(int variantId)
```

**Mô tả:** Lấy thông tin variant cụ thể

---

#### CreateVariantAsync

```csharp
Task<ServiceResult<int>> CreateVariantAsync(CreateProductVariantDto dto)
```

**Mô tả:** Tạo variant mới

**Parameters:**

```csharp
public class CreateProductVariantDto
{
    public int ProductId { get; set; }
    public string Size { get; set; }
    public string Color { get; set; }
    public string? ColorCode { get; set; }
    public int Stock { get; set; }
    public decimal AdditionalPrice { get; set; } = 0;
}
```

**Business Rules:**

- SKU tự động: ProductSKU + "-" + Size + "-" + Color
- Kiểm tra unique (ProductId, Size, Color)
- Tự động cập nhật TotalStock của Product

---

#### UpdateVariantAsync

```csharp
Task<ServiceResult> UpdateVariantAsync(int variantId, UpdateProductVariantDto dto)
```

**Mô tả:** Cập nhật variant

---

#### DeleteVariantAsync

```csharp
Task<ServiceResult> DeleteVariantAsync(int variantId)
```

**Mô tả:** Xóa variant

**Business Rules:**

- Kiểm tra variant không có trong đơn hàng đang xử lý
- Cập nhật lại TotalStock của Product

---

#### CheckStockAsync

```csharp
Task<ServiceResult<bool>> CheckStockAsync(int variantId, int quantity)
```

**Mô tả:** Kiểm tra còn đủ hàng không

**Returns:** true nếu Stock >= quantity

---

#### UpdateStockAsync

```csharp
Task<ServiceResult> UpdateStockAsync(int variantId, int quantity, StockOperation operation)
```

**Mô tả:** Cập nhật tồn kho

**Parameters:**

- `variantId`: ID variant
- `quantity`: Số lượng
- `operation`: Add | Subtract | Set | Adjust

**Business Rules:**

- Add: Stock += quantity
- Subtract: Stock -= quantity (kiểm tra Stock >= quantity)
- Set: Stock = quantity
- Adjust: Stock = quantity (dùng khi kiểm kho)

---

## 4. ICategoryService

Quản lý danh mục sản phẩm.

### Methods:

#### GetAllCategoriesAsync

```csharp
Task<ServiceResult<IEnumerable<CategoryDto>>> GetAllCategoriesAsync(bool includeInactive = false)
```

---

#### GetRootCategoriesAsync

```csharp
Task<ServiceResult<IEnumerable<CategoryDto>>> GetRootCategoriesAsync()
```

**Mô tả:** Lấy danh mục gốc (ParentCategoryId = null)

---

#### GetSubCategoriesAsync

```csharp
Task<ServiceResult<IEnumerable<CategoryDto>>> GetSubCategoriesAsync(int parentId)
```

**Mô tả:** Lấy danh mục con của một danh mục

---

#### GetCategoryTreeAsync

```csharp
Task<ServiceResult<List<CategoryTreeDto>>> GetCategoryTreeAsync()
```

**Mô tả:** Lấy cấu trúc cây danh mục đầy đủ

**Returns:**

```csharp
public class CategoryTreeDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string Slug { get; set; }
    public int DisplayOrder { get; set; }
    public List<CategoryTreeDto> Children { get; set; }
}
```

---

#### CreateCategoryAsync

```csharp
Task<ServiceResult<int>> CreateCategoryAsync(CreateCategoryDto dto)
```

**Business Rules:**

- Tự động generate Slug
- Kiểm tra ParentCategoryId tồn tại
- DisplayOrder tự động = max + 1

---

#### UpdateCategoryAsync

```csharp
Task<ServiceResult> UpdateCategoryAsync(int categoryId, UpdateCategoryDto dto)
```

**Business Rules:**

- Không cho phép set ParentCategoryId = chính nó
- Không tạo vòng lặp trong cây danh mục

---

#### DeleteCategoryAsync

```csharp
Task<ServiceResult> DeleteCategoryAsync(int categoryId)
```

**Business Rules:**

- Kiểm tra không có sản phẩm nào thuộc danh mục này
- Kiểm tra không có danh mục con
- Soft delete: IsActive = false

---

## 5. IBrandService

Quản lý thương hiệu.

### Methods:

#### GetAllBrandsAsync

```csharp
Task<ServiceResult<IEnumerable<BrandDto>>> GetAllBrandsAsync(bool includeInactive = false)
```

#### GetBrandByIdAsync

```csharp
Task<ServiceResult<BrandDto>> GetBrandByIdAsync(int brandId)
```

#### CreateBrandAsync

```csharp
Task<ServiceResult<int>> CreateBrandAsync(CreateBrandDto dto)
```

#### UpdateBrandAsync

```csharp
Task<ServiceResult> UpdateBrandAsync(int brandId, UpdateBrandDto dto)
```

#### DeleteBrandAsync

```csharp
Task<ServiceResult> DeleteBrandAsync(int brandId)
```

**Business Rules:** Kiểm tra không có sản phẩm nào của brand này

---

## 6. ICartService

Quản lý giỏ hàng.

### Methods:

#### GetCartByUserIdAsync

```csharp
Task<ServiceResult<ShoppingCartDto>> GetCartByUserIdAsync(int userId)
```

**Returns:**

```csharp
public class ShoppingCartDto
{
    public int CartId { get; set; }
    public List<CartItemDto> Items { get; set; }
    public decimal SubTotal { get; set; }
    public int TotalItems { get; set; }
}

public class CartItemDto
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public int VariantId { get; set; }
    public string Size { get; set; }
    public string Color { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Total { get; set; }
    public string ImageUrl { get; set; }
    public int AvailableStock { get; set; }
}
```

---

#### AddToCartAsync

```csharp
Task<ServiceResult> AddToCartAsync(int userId, AddToCartDto dto)
```

**Parameters:**

```csharp
public class AddToCartDto
{
    public int ProductId { get; set; }
    public int VariantId { get; set; }
    public int Quantity { get; set; } = 1;
}
```

**Business Rules:**

- Tạo cart nếu user chưa có
- Kiểm tra variant còn đủ stock
- Nếu item đã có trong cart: tăng quantity
- Lưu Price tại thời điểm add (để tránh thay đổi giá)

---

#### UpdateCartItemAsync

```csharp
Task<ServiceResult> UpdateCartItemAsync(int cartItemId, int quantity)
```

**Business Rules:**

- Kiểm tra quantity > 0
- Kiểm tra stock đủ
- Nếu quantity = 0: xóa item

---

#### RemoveFromCartAsync

```csharp
Task<ServiceResult> RemoveFromCartAsync(int cartItemId)
```

---

#### ClearCartAsync

```csharp
Task<ServiceResult> ClearCartAsync(int userId)
```

**Mô tả:** Xóa tất cả items trong cart (sau khi đặt hàng thành công)

---

#### GetCartTotalAsync

```csharp
Task<ServiceResult<decimal>> GetCartTotalAsync(int userId)
```

---

#### GetCartItemCountAsync

```csharp
Task<ServiceResult<int>> GetCartItemCountAsync(int userId)
```

---

## 7. IOrderService

Quản lý đơn hàng.

### Methods:

#### CreateOrderAsync

```csharp
Task<ServiceResult<string>> CreateOrderAsync(int userId, CreateOrderDto dto)
```

**Parameters:**

```csharp
public class CreateOrderDto
{
    public int AddressId { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? CouponCode { get; set; }
    public string? CustomerNote { get; set; }
}
```

**Returns:** OrderCode (VD: "ORD20251126001")

**Business Rules:**

1. Validate cart không rỗng
2. Validate address thuộc user
3. Validate và apply coupon (nếu có)
4. Tính ShippingFee dựa vào SubTotal
5. Tạo Order với Status = Pending
6. Tạo OrderDetails từ CartItems
7. Trừ stock của các variants
8. Cộng TotalSold cho products
9. Cộng/Trừ loyalty points
10. Clear cart
11. Gửi email xác nhận
12. Tạo notification

**Tính SubTotal:**

```
SubTotal = Sum(CartItem.Price * CartItem.Quantity)
```

**Tính ShippingFee:**

```
IF SubTotal >= FreeShipAmount THEN ShippingFee = 0
ELSE ShippingFee = DefaultShippingFee
```

**Tính DiscountAmount (nếu có coupon):**

```
IF DiscountType = Percentage THEN
    Discount = SubTotal * (DiscountValue / 100)
    Discount = MIN(Discount, MaxDiscountAmount)
ELSE IF DiscountType = FixedAmount THEN
    Discount = DiscountValue
ELSE IF DiscountType = FreeShipping THEN
    Discount = ShippingFee
    ShippingFee = 0
```

**Tính TotalAmount:**

```
TotalAmount = SubTotal + ShippingFee - DiscountAmount - LoyaltyDiscountAmount
```

---

#### GetOrderByIdAsync

```csharp
Task<ServiceResult<OrderDetailsDto>> GetOrderByIdAsync(int orderId)
```

---

#### GetOrderByCodeAsync

```csharp
Task<ServiceResult<OrderDetailsDto>> GetOrderByCodeAsync(string orderCode)
```

---

#### GetOrdersByUserIdAsync

```csharp
Task<ServiceResult<IEnumerable<OrderDto>>> GetOrdersByUserIdAsync(int userId, OrderStatus? status = null)
```

---

#### GetAllOrdersPagedAsync

```csharp
Task<ServiceResult<PagedResult<OrderDto>>> GetAllOrdersPagedAsync(OrderFilterDto filter)
```

**Parameters:**

```csharp
public class OrderFilterDto
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public OrderStatus? Status { get; set; }
    public PaymentStatus? PaymentStatus { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? SearchKeyword { get; set; } // OrderCode, CustomerName, Phone
    public string? SortBy { get; set; } = "OrderDate";
    public string? SortOrder { get; set; } = "DESC";
}
```

---

#### UpdateOrderStatusAsync

```csharp
Task<ServiceResult> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus, string? note = null)
```

**Business Rules:**

- Kiểm tra quyền chuyển trạng thái (theo flow)
- Cập nhật các date fields tương ứng:
  - Confirmed → ConfirmedDate
  - Shipping → ShippedDate
  - Delivered → DeliveredDate
  - Cancelled → CancelledDate
- Gửi email thông báo
- Tạo notification
- Nếu Cancelled/Returned: hoàn lại stock

---

#### CancelOrderAsync

```csharp
Task<ServiceResult> CancelOrderAsync(int orderId, string reason)
```

**Business Rules:**

- Chỉ cancel được khi Status = Pending/Confirmed/Processing
- Lưu CancelReason
- Hoàn lại stock
- Nếu đã thanh toán: hoàn tiền (Status = Refunded)

---

#### ConfirmPaymentAsync

```csharp
Task<ServiceResult> ConfirmPaymentAsync(int orderId)
```

**Business Rules:**

- Set PaymentStatus = Paid
- Set IsPaid = true
- Set PaidDate = DateTime.Now
- Cộng loyalty points cho user

---

#### GetOrderStatisticsAsync

```csharp
Task<ServiceResult<OrderStatisticsDto>> GetOrderStatisticsAsync(DateTime? from, DateTime? to)
```

**Returns:**

```csharp
public class OrderStatisticsDto
{
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int PendingOrders { get; set; }
    public int ProcessingOrders { get; set; }
    public int ShippingOrders { get; set; }
    public int DeliveredOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
}
```

---

## 8. ICouponService

Quản lý mã giảm giá.

### Methods:

#### GetCouponByCodeAsync

```csharp
Task<ServiceResult<CouponDto>> GetCouponByCodeAsync(string code)
```

---

#### ValidateCouponAsync

```csharp
Task<ServiceResult<bool>> ValidateCouponAsync(string code, decimal orderAmount)
```

**Validation Rules:**

1. Coupon tồn tại
2. IsActive = true
3. Chưa hết hạn (StartDate <= Now <= EndDate)
4. Chưa hết lượt dùng (UsedCount < UsageLimit)
5. Đơn hàng đạt MinOrderAmount

---

#### CalculateDiscountAsync

```csharp
Task<ServiceResult<decimal>> CalculateDiscountAsync(string code, decimal orderAmount)
```

**Returns:** Số tiền được giảm

---

#### UseCouponAsync

```csharp
Task<ServiceResult> UseCouponAsync(string code)
```

**Mô tả:** Tăng UsedCount khi apply coupon thành công

---

#### CreateCouponAsync

```csharp
Task<ServiceResult<int>> CreateCouponAsync(CreateCouponDto dto)
```

---

#### UpdateCouponAsync

```csharp
Task<ServiceResult> UpdateCouponAsync(int couponId, UpdateCouponDto dto)
```

---

#### DeleteCouponAsync

```csharp
Task<ServiceResult> DeleteCouponAsync(int couponId)
```

---

## 9. IReviewService

Quản lý đánh giá sản phẩm.

### Methods:

#### GetReviewsByProductIdAsync

```csharp
Task<ServiceResult<PagedResult<ReviewDto>>> GetReviewsByProductIdAsync(int productId, int pageNumber = 1, int pageSize = 10, ReviewRating? filterRating = null)
```

---

#### CreateReviewAsync

```csharp
Task<ServiceResult<int>> CreateReviewAsync(CreateReviewDto dto)
```

**Parameters:**

```csharp
public class CreateReviewDto
{
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public int? OrderDetailId { get; set; }
    public int Rating { get; set; } // 1-5
    public string? Title { get; set; }
    public string Comment { get; set; }
    public List<IFormFile>? Images { get; set; }
}
```

**Business Rules:**

- Kiểm tra user đã mua sản phẩm (nếu có OrderDetailId)
- Rating từ 1-5
- IsVerifiedPurchase = true nếu có OrderDetailId
- IsApproved = false (cần admin duyệt)
- Upload images nếu có

---

#### UpdateReviewAsync

```csharp
Task<ServiceResult> UpdateReviewAsync(int reviewId, UpdateReviewDto dto)
```

**Business Rules:**

- Chỉ user tạo review mới được sửa
- Không cho sửa nếu đã quá 7 ngày

---

#### DeleteReviewAsync

```csharp
Task<ServiceResult> DeleteReviewAsync(int reviewId, int userId)
```

**Business Rules:**

- User chỉ xóa được review của mình
- Admin xóa được mọi review

---

#### ApproveReviewAsync

```csharp
Task<ServiceResult> ApproveReviewAsync(int reviewId)
```

**Mô tả:** Admin duyệt review

---

#### GetProductReviewStatisticsAsync

```csharp
Task<ServiceResult<ReviewStatisticsDto>> GetProductReviewStatisticsAsync(int productId)
```

**Returns:**

```csharp
public class ReviewStatisticsDto
{
    public int TotalReviews { get; set; }
    public double AverageRating { get; set; }
    public int FiveStars { get; set; }
    public int FourStars { get; set; }
    public int ThreeStars { get; set; }
    public int TwoStars { get; set; }
    public int OneStar { get; set; }
}
```

---

#### CanUserReviewProductAsync

```csharp
Task<ServiceResult<bool>> CanUserReviewProductAsync(int userId, int productId)
```

**Business Rules:**

- User đã mua sản phẩm
- Chưa review sản phẩm này

---

## 10. IWishlistService

Quản lý danh sách yêu thích.

### Methods:

#### GetWishlistByUserIdAsync

```csharp
Task<ServiceResult<IEnumerable<ProductDto>>> GetWishlistByUserIdAsync(int userId)
```

#### AddToWishlistAsync

```csharp
Task<ServiceResult> AddToWishlistAsync(int userId, int productId)
```

#### RemoveFromWishlistAsync

```csharp
Task<ServiceResult> RemoveFromWishlistAsync(int userId, int productId)
```

#### IsInWishlistAsync

```csharp
Task<ServiceResult<bool>> IsInWishlistAsync(int userId, int productId)
```

#### GetWishlistCountAsync

```csharp
Task<ServiceResult<int>> GetWishlistCountAsync(int userId)
```

---

## 11. IAddressService

Quản lý địa chỉ giao hàng.

### Methods:

#### GetAddressesByUserIdAsync

```csharp
Task<ServiceResult<IEnumerable<AddressDto>>> GetAddressesByUserIdAsync(int userId)
```

#### GetDefaultAddressAsync

```csharp
Task<ServiceResult<AddressDto>> GetDefaultAddressAsync(int userId)
```

#### CreateAddressAsync

```csharp
Task<ServiceResult<int>> CreateAddressAsync(CreateAddressDto dto)
```

#### UpdateAddressAsync

```csharp
Task<ServiceResult> UpdateAddressAsync(int addressId, UpdateAddressDto dto)
```

#### DeleteAddressAsync

```csharp
Task<ServiceResult> DeleteAddressAsync(int addressId)
```

#### SetDefaultAddressAsync

```csharp
Task<ServiceResult> SetDefaultAddressAsync(int addressId)
```

**Business Rules:**

- Set IsDefault = false cho các address khác của user
- Set IsDefault = true cho address này

---

## 12. IBlogService

Quản lý blog/bài viết.

### Methods:

#### GetBlogsPagedAsync

```csharp
Task<ServiceResult<PagedResult<BlogDto>>> GetBlogsPagedAsync(BlogFilterDto filter)
```

#### GetBlogBySlugAsync

```csharp
Task<ServiceResult<BlogDetailsDto>> GetBlogBySlugAsync(string slug)
```

#### CreateBlogAsync

```csharp
Task<ServiceResult<int>> CreateBlogAsync(CreateBlogDto dto)
```

#### UpdateBlogAsync

```csharp
Task<ServiceResult> UpdateBlogAsync(int blogId, UpdateBlogDto dto)
```

#### DeleteBlogAsync

```csharp
Task<ServiceResult> DeleteBlogAsync(int blogId)
```

#### PublishBlogAsync

```csharp
Task<ServiceResult> PublishBlogAsync(int blogId)
```

**Business Rules:**

- Set IsPublished = true
- Set PublishedDate = DateTime.Now

#### IncrementViewCountAsync

```csharp
Task<ServiceResult> IncrementViewCountAsync(int blogId)
```

---

## 13. IEmailService

Gửi email.

### Methods:

#### SendEmailAsync

```csharp
Task<ServiceResult> SendEmailAsync(string to, string subject, string body, bool isHtml = true)
```

#### SendWelcomeEmailAsync

```csharp
Task<ServiceResult> SendWelcomeEmailAsync(string to, string userName, string verificationLink)
```

#### SendOrderConfirmationEmailAsync

```csharp
Task<ServiceResult> SendOrderConfirmationEmailAsync(string to, string orderCode, OrderDetailsDto order)
```

#### SendPasswordResetEmailAsync

```csharp
Task<ServiceResult> SendPasswordResetEmailAsync(string to, string resetLink)
```

#### SendOrderStatusUpdateEmailAsync

```csharp
Task<ServiceResult> SendOrderStatusUpdateEmailAsync(string to, string orderCode, OrderStatus newStatus)
```

---

## 14. IFileService

Quản lý file upload.

### Methods:

#### UploadImageAsync

```csharp
Task<ServiceResult<string>> UploadImageAsync(IFormFile file, string folder = "products")
```

**Returns:** URL của ảnh đã upload

**Business Rules:**

- Kiểm tra file extension (.jpg, .jpeg, .png, .gif)
- Kiểm tra file size (max 5MB)
- Resize ảnh nếu quá lớn
- Generate unique filename
- Save vào /wwwroot/uploads/{folder}/
- Return relative URL

---

#### DeleteImageAsync

```csharp
Task<ServiceResult> DeleteImageAsync(string imageUrl)
```

---

#### UploadMultipleImagesAsync

```csharp
Task<ServiceResult<List<string>>> UploadMultipleImagesAsync(List<IFormFile> files, string folder = "products")
```

---

## 15. IReportService

Báo cáo và thống kê.

### Methods:

#### GetDashboardStatisticsAsync

```csharp
Task<ServiceResult<DashboardStatisticsDto>> GetDashboardStatisticsAsync()
```

**Returns:**

```csharp
public class DashboardStatisticsDto
{
    public decimal TodayRevenue { get; set; }
    public decimal MonthRevenue { get; set; }
    public decimal YearRevenue { get; set; }
    public int TodayOrders { get; set; }
    public int MonthOrders { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int PendingOrders { get; set; }
    public List<ChartDataDto> RevenueChart { get; set; }
    public List<TopProductDto> TopProducts { get; set; }
}
```

---

#### GetRevenueReportAsync

```csharp
Task<ServiceResult<RevenueReportDto>> GetRevenueReportAsync(DateTime from, DateTime to, string groupBy = "day")
```

**Parameters:**

- `groupBy`: "day" | "week" | "month" | "year"

---

#### GetTopSellingProductsAsync

```csharp
Task<ServiceResult<IEnumerable<TopProductDto>>> GetTopSellingProductsAsync(int take = 10, DateTime? from = null, DateTime? to = null)
```

---

#### GetTopCustomersAsync

```csharp
Task<ServiceResult<IEnumerable<TopCustomerDto>>> GetTopCustomersAsync(int take = 10)
```

---

#### ExportOrdersToExcelAsync

```csharp
Task<ServiceResult<byte[]>> ExportOrdersToExcelAsync(OrderFilterDto filter)
```

**Returns:** Excel file as byte array

---

#### ExportProductsToExcelAsync

```csharp
Task<ServiceResult<byte[]>> ExportProductsToExcelAsync()
```

---

## Common Types

### ServiceResult

```csharp
public class ServiceResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public List<string> Errors { get; set; }
}

public class ServiceResult<T> : ServiceResult
{
    public T Data { get; set; }
}
```

### Usage Example:

```csharp
var result = await _productService.GetProductByIdAsync(productId);

if (result.Success)
{
    var product = result.Data;
    // Do something with product
}
else
{
    // Handle error
    var errorMessage = result.Message;
}
```

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025
