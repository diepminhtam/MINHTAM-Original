# Application Workflow - MINHTAM Original Fashion Store

Tài liệu này mô tả chi tiết các luồng hoạt động trong hệ thống bán quần áo thời trang.

---

## Mục lục

1. [Luồng đăng ký và đăng nhập](#1-luồng-đăng-ký-và-đăng-nhập)
2. [Luồng mua sắm và thanh toán](#2-luồng-mua-sắm-và-thanh-toán)
3. [Luồng quản lý đơn hàng](#3-luồng-quản-lý-đơn-hàng)
4. [Luồng đánh giá sản phẩm](#4-luồng-đánh-giá-sản-phẩm)
5. [Luồng quản lý sản phẩm (Admin)](#5-luồng-quản-lý-sản-phẩm-admin)
6. [Luồng áp dụng mã giảm giá](#6-luồng-áp-dụng-mã-giảm-giá)

---

## 1. Luồng đăng ký và đăng nhập

### 1.1. Đăng ký tài khoản mới

```
Bước 1: User truy cập trang đăng ký
├─ URL: /account/register
└─ View: Account/Register.cshtml

Bước 2: Nhập thông tin đăng ký
├─ Email (required, unique)
├─ Password (required, min 6 ký tự)
├─ Confirm Password (required, phải match)
├─ Full Name (required)
├─ Phone (optional)
└─ Date of Birth (optional)

Bước 3: Submit form
├─ POST /account/register
├─ Controller: AccountController.Register(RegisterViewModel model)
└─ Validation:
    ├─ ModelState.IsValid
    ├─ Email chưa tồn tại
    ├─ Password match ConfirmPassword
    └─ Password đủ mạnh

Bước 4: Service xử lý đăng ký
├─ IAccountService.RegisterAsync(RegisterDto dto)
├─ Hash password (BCrypt)
├─ Tạo User với RoleId = 3 (Customer)
├─ IsActive = true, EmailVerified = false
├─ LoyaltyPoints = 0
├─ CreatedDate = DateTime.Now
└─ Save vào database

Bước 5: Gửi email xác thực
├─ Tạo verification token (GUID)
├─ Lưu token vào bảng EmailVerificationTokens
├─ IEmailService.SendWelcomeEmailAsync()
├─ Email chứa link: /account/verify-email?token={token}
└─ Token expire sau 24 giờ

Bước 6: Redirect và thông báo
├─ TempData["Success"] = "Đăng ký thành công! Vui lòng kiểm tra email để xác thực tài khoản."
└─ RedirectToAction("Login")
```

### 1.2. Xác thực email

```
Bước 1: User click link trong email
├─ GET /account/verify-email?token={token}
└─ Controller: AccountController.VerifyEmail(string token)

Bước 2: Validate token
├─ Token tồn tại
├─ Token chưa expire
└─ Token chưa được sử dụng

Bước 3: Service xử lý
├─ IAccountService.VerifyEmailAsync(token)
├─ Set User.EmailVerified = true
├─ Cộng 50 loyalty points (bonus đăng ký)
├─ Đánh dấu token đã sử dụng
└─ Save database

Bước 4: Thông báo
├─ TempData["Success"] = "Xác thực email thành công! Bạn đã nhận 50 điểm thưởng."
└─ RedirectToAction("Login")
```

### 1.3. Đăng nhập

```
Bước 1: User truy cập trang đăng nhập
├─ URL: /account/login
└─ View: Account/Login.cshtml

Bước 2: Nhập thông tin
├─ Email
├─ Password
└─ Remember Me (checkbox)

Bước 3: Submit form
├─ POST /account/login
└─ Controller: AccountController.Login(LoginViewModel model, string? returnUrl)

Bước 4: Xác thực thông tin
├─ IAccountService.LoginAsync(LoginDto dto)
├─ Kiểm tra email tồn tại
├─ Verify password hash
├─ Kiểm tra IsActive = true
└─ Cập nhật LastLoginDate

Bước 5: Tạo Cookie Authentication
├─ Tạo Claims:
│   ├─ ClaimTypes.NameIdentifier = UserId
│   ├─ ClaimTypes.Name = FullName
│   ├─ ClaimTypes.Email = Email
│   └─ ClaimTypes.Role = RoleName
├─ ClaimsIdentity với scheme = CookieAuthenticationDefaults.AuthenticationScheme
├─ AuthenticationProperties:
│   ├─ IsPersistent = RememberMe
│   └─ ExpiresUtc = RememberMe ? 30 days : 30 minutes
└─ HttpContext.SignInAsync()

Bước 6: Chuyển hướng
├─ Nếu có returnUrl và IsLocalUrl: Redirect(returnUrl)
├─ Nếu Role = Admin hoặc Staff: RedirectToAction("Dashboard", "Admin")
└─ Mặc định: RedirectToAction("Index", "Home")
```

### 1.4. Quên mật khẩu

```
Bước 1: Click "Quên mật khẩu?"
├─ GET /account/forgot-password
└─ View: Account/ForgotPassword.cshtml

Bước 2: Nhập email
├─ POST /account/forgot-password
└─ Email của tài khoản

Bước 3: Service xử lý
├─ IAccountService.ForgotPasswordAsync(email)
├─ Kiểm tra email tồn tại
├─ Tạo reset token (GUID)
├─ Lưu token vào bảng PasswordResetTokens
├─ Token expire sau 1 giờ
└─ IEmailService.SendPasswordResetEmailAsync()

Bước 4: User nhận email
├─ Email chứa link reset
├─ Link: /account/reset-password?token={token}
└─ Click vào link

Bước 5: Trang reset password
├─ GET /account/reset-password?token={token}
├─ Validate token
└─ Hiển thị form nhập mật khẩu mới

Bước 6: Submit mật khẩu mới
├─ POST /account/reset-password
├─ NewPassword, ConfirmPassword
└─ IAccountService.ResetPasswordAsync()

Bước 7: Hoàn tất
├─ Hash password mới
├─ Cập nhật User.PasswordHash
├─ Đánh dấu token đã dùng
├─ Gửi email xác nhận đã đổi mật khẩu
└─ Redirect về Login
```

---

## 2. Luồng mua sắm và thanh toán

### 2.1. Duyệt và chọn sản phẩm

```
Bước 1: Xem danh sách sản phẩm
├─ URL: /products hoặc /products/category/{slug}
├─ Controller: ProductsController.Index(ProductFilterDto filter)
└─ Service: IProductService.GetProductsPagedAsync(filter)

Filter Options:
├─ CategoryId: Lọc theo danh mục
├─ BrandId: Lọc theo thương hiệu
├─ MinPrice, MaxPrice: Lọc theo khoảng giá
├─ Size, Color: Lọc theo size/màu
├─ SearchKeyword: Tìm kiếm
└─ SortBy: Newest, BestSelling, PriceLowToHigh, PriceHighToLow

Bước 2: Xem chi tiết sản phẩm
├─ URL: /products/{slug}
├─ Controller: ProductsController.Details(string slug)
├─ Service: IProductService.GetProductBySlugAsync(slug)
├─ Increment ViewCount
└─ Lấy thêm:
    ├─ ProductVariants (Size + Color + Stock)
    ├─ ProductImages
    ├─ Reviews với statistics
    └─ Related Products

Bước 3: Chọn Size và Color
├─ User chọn variant từ dropdown/buttons
├─ JavaScript kiểm tra stock còn hàng
├─ Hiển thị giá (BasePrice + AdditionalPrice)
└─ Enable/Disable nút "Thêm vào giỏ"
```

### 2.2. Thêm vào giỏ hàng

```
Bước 1: Click "Thêm vào giỏ hàng"
├─ POST /cart/add
├─ Data: { ProductId, VariantId, Quantity }
└─ Controller: CartController.Add(AddToCartDto dto)

Bước 2: Kiểm tra đăng nhập
├─ Nếu chưa đăng nhập:
│   ├─ Guest cart: Lưu vào Session
│   └─ Thông báo: "Đăng nhập để lưu giỏ hàng"
└─ Nếu đã đăng nhập:
    └─ Tiếp tục bước 3

Bước 3: Service xử lý
├─ ICartService.AddToCartAsync(userId, dto)
├─ Validate:
│   ├─ Product tồn tại và IsActive = true
│   ├─ Variant tồn tại và IsActive = true
│   └─ Stock >= Quantity
├─ Lấy Cart của user (tạo mới nếu chưa có)
├─ Kiểm tra item đã có trong cart:
│   ├─ Có: Cập nhật Quantity (cộng thêm)
│   └─ Không: Tạo CartItem mới
├─ Lưu Price tại thời điểm add
└─ Save database

Bước 4: Response
├─ Success:
│   ├─ AJAX Response: { success: true, cartCount: X }
│   ├─ Update cart icon badge số lượng
│   └─ Show toast notification
└─ Error:
    └─ Show error message
```

### 2.3. Xem và cập nhật giỏ hàng

```
Bước 1: Vào trang giỏ hàng
├─ URL: /cart
├─ Controller: CartController.Index()
└─ Service: ICartService.GetCartByUserIdAsync(userId)

Hiển thị:
├─ Danh sách CartItems:
│   ├─ Hình ảnh sản phẩm
│   ├─ Tên sản phẩm
│   ├─ Size, Color
│   ├─ Giá (Price)
│   ├─ Số lượng (input để update)
│   ├─ Thành tiền (Price * Quantity)
│   └─ Nút xóa
├─ SubTotal
├─ Ô nhập mã giảm giá
├─ ShippingFee
├─ DiscountAmount
├─ TotalAmount
└─ Nút "Thanh toán"

Bước 2: Update số lượng
├─ User thay đổi quantity input
├─ AJAX POST /cart/update
├─ Data: { CartItemId, Quantity }
├─ Controller: CartController.Update(int cartItemId, int quantity)
└─ Service: ICartService.UpdateCartItemAsync(cartItemId, quantity)

Validation:
├─ Quantity > 0
├─ Stock >= Quantity
└─ Update database

Response:
├─ Re-calculate cart totals
├─ Return JSON với totals mới
└─ JavaScript update UI

Bước 3: Xóa item
├─ Click nút xóa
├─ POST /cart/remove
├─ Data: { CartItemId }
└─ Service: ICartService.RemoveFromCartAsync(cartItemId)
```

### 2.4. Áp dụng mã giảm giá

```
Bước 1: Nhập mã giảm giá
├─ User nhập CouponCode vào input
├─ Click "Áp dụng"
└─ POST /cart/apply-coupon

Bước 2: Validate coupon
├─ Controller: CartController.ApplyCoupon(string couponCode)
├─ Service: ICouponService.ValidateCouponAsync(code, subTotal)
└─ Kiểm tra:
    ├─ Coupon tồn tại
    ├─ IsActive = true
    ├─ Trong thời gian sử dụng (StartDate <= Now <= EndDate)
    ├─ Chưa hết lượt dùng (UsedCount < UsageLimit)
    └─ SubTotal >= MinOrderAmount

Bước 3: Tính discount
├─ ICouponService.CalculateDiscountAsync(code, subTotal)
├─ Nếu DiscountType = Percentage:
│   ├─ Discount = SubTotal * (DiscountValue / 100)
│   └─ Discount = MIN(Discount, MaxDiscountAmount)
├─ Nếu DiscountType = FixedAmount:
│   └─ Discount = DiscountValue
└─ Nếu DiscountType = FreeShipping:
    ├─ Discount = ShippingFee
    └─ ShippingFee = 0

Bước 4: Lưu coupon vào Session
├─ Session["AppliedCoupon"] = couponCode
├─ Session["DiscountAmount"] = discountAmount
└─ Re-calculate TotalAmount

Bước 5: Update UI
├─ Hiển thị mã đã áp dụng
├─ Hiển thị số tiền giảm
└─ Update TotalAmount
```

### 2.5. Thanh toán

```
Bước 1: Click "Thanh toán"
├─ Kiểm tra đăng nhập
├─ Nếu chưa đăng nhập: Redirect to Login with returnUrl = /checkout
└─ Nếu đã đăng nhập: GET /checkout

Bước 2: Trang Checkout
├─ Controller: CheckoutController.Index()
├─ Lấy thông tin:
│   ├─ Cart items
│   ├─ User addresses
│   ├─ Applied coupon (nếu có)
│   └─ Calculate totals
└─ View: Checkout/Index.cshtml

Hiển thị:
├─ Bước 1: Chọn địa chỉ giao hàng
│   ├─ Danh sách địa chỉ đã lưu
│   ├─ Nút "Thêm địa chỉ mới"
│   └─ Radio button chọn địa chỉ
├─ Bước 2: Phương thức thanh toán
│   ├─ COD (Thanh toán khi nhận hàng)
│   ├─ Bank Transfer
│   ├─ VNPay
│   └─ MoMo
├─ Bước 3: Xem lại đơn hàng
│   ├─ Danh sách sản phẩm
│   ├─ SubTotal
│   ├─ ShippingFee
│   ├─ Discount
│   ├─ TotalAmount
│   └─ Ô nhập ghi chú
└─ Nút "Đặt hàng"

Bước 3: Submit đặt hàng
├─ POST /checkout/place-order
├─ Data: { AddressId, PaymentMethod, CustomerNote, CouponCode }
└─ Controller: CheckoutController.PlaceOrder(CreateOrderDto dto)

Bước 4: Service tạo đơn hàng
├─ IOrderService.CreateOrderAsync(userId, dto)
├─ Validate:
│   ├─ Cart không rỗng
│   ├─ Address thuộc về user
│   ├─ Stock còn đủ cho tất cả items
│   └─ Coupon hợp lệ (nếu có)
│
├─ Tính toán:
│   ├─ SubTotal = Sum(item.Price * item.Quantity)
│   ├─ ShippingFee = SubTotal >= FreeShipAmount ? 0 : DefaultShippingFee
│   ├─ DiscountAmount = CalculateDiscount(coupon)
│   └─ TotalAmount = SubTotal + ShippingFee - DiscountAmount
│
├─ Tạo Order:
│   ├─ OrderCode = "ORD" + DateTime.Now.ToString("yyyyMMdd") + sequence
│   ├─ Status = Pending
│   ├─ PaymentStatus = Unpaid
│   ├─ Copy thông tin từ Address
│   └─ Save Order
│
├─ Tạo OrderDetails:
│   ├─ Foreach CartItem:
│   │   ├─ Tạo OrderDetail
│   │   ├─ Copy ProductName, VariantInfo, Price
│   │   └─ TotalPrice = UnitPrice * Quantity
│   └─ Save OrderDetails
│
├─ Cập nhật dữ liệu:
│   ├─ Trừ Stock của các Variants
│   ├─ Tăng TotalSold của Products
│   ├─ Tăng UsedCount của Coupon
│   └─ Clear Cart
│
├─ Xử lý thanh toán:
│   ├─ Nếu COD: Giữ PaymentStatus = Unpaid
│   ├─ Nếu VNPay/MoMo: Redirect đến payment gateway
│   └─ Nếu BankTransfer: Hiển thị thông tin chuyển khoản
│
├─ Thông báo:
│   ├─ IEmailService.SendOrderConfirmationEmailAsync()
│   ├─ INotificationService.CreateNotificationAsync()
│   └─ SMS thông báo (optional)
│
└─ Return OrderCode

Bước 5: Xử lý theo payment method
```

#### 2.5.1. COD (Cash On Delivery)

```
├─ Order đã tạo với PaymentStatus = Unpaid
├─ Redirect to /checkout/complete?orderCode={orderCode}
└─ Hiển thị:
    ├─ Thông báo đặt hàng thành công
    ├─ Mã đơn hàng
    ├─ Thông tin đơn hàng
    └─ "Thanh toán khi nhận hàng"
```

#### 2.5.2. VNPay

```
├─ Tạo VNPay payment request
├─ Parameters:
│   ├─ vnp_Amount = TotalAmount * 100
│   ├─ vnp_OrderInfo = OrderCode
│   ├─ vnp_ReturnUrl = /checkout/vnpay-return
│   └─ vnp_TxnRef = OrderCode
├─ Generate secure hash
├─ Redirect to VNPay payment URL
│
└─ User thanh toán trên VNPay:
    ├─ Thành công:
    │   ├─ VNPay redirect về vnp_ReturnUrl
    │   ├─ Validate response hash
    │   ├─ Update Order:
    │   │   ├─ PaymentStatus = Paid
    │   │   ├─ IsPaid = true
    │   │   └─ PaidDate = DateTime.Now
    │   └─ Redirect to /checkout/complete?orderCode={orderCode}
    │
    └─ Thất bại:
        ├─ Update PaymentStatus = Failed
        ├─ Hoàn lại stock
        └─ Redirect to /checkout/failed
```

#### 2.5.3. MoMo

```
├─ Tương tự VNPay với MoMo API
├─ Tạo payment request
├─ Redirect to MoMo app/web
└─ Handle callback
```

#### 2.5.4. Bank Transfer

```
├─ Hiển thị thông tin ngân hàng:
│   ├─ Tên ngân hàng
│   ├─ Số tài khoản
│   ├─ Tên chủ tài khoản
│   ├─ Số tiền cần chuyển
│   └─ Nội dung: OrderCode
├─ PaymentStatus = Unpaid
├─ Admin sẽ xác nhận khi nhận được tiền
└─ Redirect to /checkout/complete
```

---

## 3. Luồng quản lý đơn hàng

### 3.1. Xem đơn hàng của tôi (Customer)

```
Bước 1: Vào trang đơn hàng
├─ URL: /my-orders
├─ Controller: MyOrdersController.Index(OrderStatus? status)
└─ Service: IOrderService.GetOrdersByUserIdAsync(userId, status)

Hiển thị:
├─ Tabs theo trạng thái:
│   ├─ Tất cả
│   ├─ Chờ xác nhận (Pending)
│   ├─ Đang xử lý (Confirmed, Processing)
│   ├─ Đang giao (Shipping)
│   ├─ Hoàn thành (Delivered)
│   └─ Đã hủy (Cancelled)
│
└─ Danh sách đơn hàng:
    ├─ OrderCode
    ├─ OrderDate
    ├─ Status badge
    ├─ TotalAmount
    ├─ Số sản phẩm
    └─ Actions:
        ├─ Xem chi tiết
        ├─ Hủy đơn (nếu Pending/Confirmed)
        └─ Đánh giá (nếu Delivered)

Bước 2: Xem chi tiết đơn hàng
├─ URL: /my-orders/{orderCode}
├─ Controller: MyOrdersController.Details(string orderCode)
└─ Service: IOrderService.GetOrderByCodeAsync(orderCode)

Hiển thị:
├─ Thông tin đơn hàng:
│   ├─ OrderCode, OrderDate
│   ├─ Status với timeline
│   └─ PaymentStatus
├─ Thông tin người nhận:
│   ├─ ReceiverName, Phone
│   └─ ShippingAddress đầy đủ
├─ Chi tiết sản phẩm (OrderDetails):
│   ├─ Hình ảnh
│   ├─ Tên sản phẩm, variant
│   ├─ Số lượng
│   ├─ Đơn giá
│   └─ Thành tiền
├─ Thanh toán:
│   ├─ SubTotal
│   ├─ ShippingFee
│   ├─ Discount
│   └─ TotalAmount
└─ Actions:
    ├─ Hủy đơn
    ├─ In hóa đơn
    └─ Liên hệ hỗ trợ
```

### 3.2. Hủy đơn hàng

```
Bước 1: Click "Hủy đơn hàng"
├─ Kiểm tra điều kiện:
│   └─ Status = Pending hoặc Confirmed hoặc Processing
├─ Hiển thị modal nhập lý do hủy
└─ Dropdown chọn lý do:
    ├─ Đổi ý không muốn mua
    ├─ Tìm được giá tốt hơn
    ├─ Thay đổi địa chỉ giao hàng
    ├─ Thời gian giao hàng quá lâu
    └─ Lý do khác

Bước 2: Xác nhận hủy
├─ POST /my-orders/cancel
├─ Data: { OrderId, CancelReason }
└─ Controller: MyOrdersController.Cancel(int orderId, string reason)

Bước 3: Service xử lý
├─ IOrderService.CancelOrderAsync(orderId, reason)
├─ Validate:
│   ├─ Order thuộc user
│   └─ Status cho phép hủy
├─ Update Order:
│   ├─ Status = Cancelled
│   ├─ CancelReason = reason
│   └─ CancelledDate = DateTime.Now
├─ Hoàn lại stock cho các variants
├─ Nếu đã thanh toán:
│   ├─ PaymentStatus = Refunded
│   └─ Tạo yêu cầu hoàn tiền
├─ Gửi email thông báo
└─ Tạo notification

Bước 4: Thông báo
├─ Success message
└─ Reload trang đơn hàng
```

### 3.3. Quản lý đơn hàng (Admin/Staff)

```
Bước 1: Vào trang quản lý đơn hàng
├─ URL: /admin/orders
├─ Controller: AdminOrdersController.Index(OrderFilterDto filter)
└─ Service: IOrderService.GetAllOrdersPagedAsync(filter)

Filter:
├─ Status
├─ PaymentStatus
├─ DateRange (FromDate, ToDate)
├─ SearchKeyword (OrderCode, CustomerName, Phone)
└─ SortBy, SortOrder

Bước 2: Xem chi tiết và cập nhật
├─ URL: /admin/orders/{orderId}
└─ Hiển thị đầy đủ thông tin + Actions

Actions:
├─ Xác nhận đơn (Pending → Confirmed)
├─ Chuẩn bị hàng (Confirmed → Processing)
├─ Bắt đầu giao (Processing → Shipping)
├─ Đã giao hàng (Shipping → Delivered)
├─ Hủy đơn (→ Cancelled)
│   ├─ Chỉ cho phép khi chưa giao hàng (Pending/Confirmed/Processing)
│   ├─ Nhấn nút "Hủy đơn hàng" sẽ mở modal nhập lý do hủy (textarea, bắt buộc)
│   ├─ Khi xác nhận, JS sẽ gửi fetch POST `/Admin/Order/CancelOrder/{orderId}`
│   │   ├─ Body: { cancelReason }
│   │   ├─ Header: RequestVerificationToken (AntiForgeryToken)
│   ├─ Controller nhận orderId (route) + cancelReason (body), ValidateAntiForgeryToken
│   ├─ Tạo UpdateOrderStatusRequestDTO (OrderId, NewStatus=Cancelled, CancelReason)
│   ├─ Service cập nhật:
│   │   ├─ Đổi trạng thái, lưu CancelReason vào AdminNote, CancelledDate
│   │   ├─ Hoàn lại tồn kho các sản phẩm
│   │   ├─ Ghi lịch sử trạng thái (OrderStatusHistory)
│   │   ├─ Gửi email thông báo hủy đơn cho khách hàng
│   │   └─ Nếu đã thanh toán: PaymentStatus=Refunded, tạo yêu cầu hoàn tiền
│   └─ Trả về JSON kết quả
├─ Xác nhận thanh toán (cho Bank Transfer)
├─ Ghi chú nội bộ
└─ In hóa đơn/phiếu giao hàng

Bước 3: Cập nhật trạng thái
├─ POST /admin/orders/update-status
├─ Data: { OrderId, NewStatus, Note }
└─ Service: IOrderService.UpdateOrderStatusAsync(orderId, newStatus, note)

Flow cập nhật:
├─ Validate quyền chuyển trạng thái
├─ Update Order.Status
├─ Update date fields tương ứng:
│   ├─ Confirmed → ConfirmedDate
│   ├─ Shipping → ShippedDate
│   └─ Delivered → DeliveredDate
├─ Nếu Delivered và COD:
│   └─ Update PaymentStatus = Paid
├─ Gửi email cho khách hàng
├─ Tạo notification
└─ Nếu Delivered: Cộng loyalty points
```

---

## 4. Luồng đánh giá sản phẩm

### 4.1. Viết đánh giá

```
Bước 1: Điều kiện để review
├─ User đã đăng nhập
├─ Đã mua sản phẩm (Order Delivered)
├─ Chưa review sản phẩm này
└─ Trong vòng 30 ngày sau khi nhận hàng

Bước 2: Vào trang viết đánh giá
├─ Từ trang đơn hàng: Click "Đánh giá"
├─ Từ trang sản phẩm: Click "Viết đánh giá"
└─ URL: /reviews/create?productId={id}&orderDetailId={id}

Bước 3: Form đánh giá
├─ Rating: Chọn 1-5 sao
├─ Title: Tiêu đề đánh giá (optional)
├─ Comment: Nội dung chi tiết (required)
├─ Images: Upload ảnh (max 5, optional)
└─ Checkbox: "Tôi đã sử dụng sản phẩm này"

Bước 4: Submit review
├─ POST /reviews/create
├─ Data: CreateReviewDto
├─ Controller: ReviewsController.Create(CreateReviewDto dto)
└─ Service: IReviewService.CreateReviewAsync(dto)

Bước 5: Xử lý
├─ Validate:
│   ├─ Rating từ 1-5
│   ├─ Comment không rỗng
│   └─ User đã mua sản phẩm
├─ Upload images (nếu có):
│   ├─ IFileService.UploadMultipleImagesAsync()
│   └─ Lưu vào ReviewImages
├─ Tạo Review:
│   ├─ IsVerifiedPurchase = true (có OrderDetailId)
│   ├─ IsApproved = false (cần admin duyệt)
│   └─ CreatedDate = DateTime.Now
├─ Save database
├─ Gửi notification cho admin
└─ Cộng 10 loyalty points cho user

Bước 6: Thông báo
├─ Success: "Cảm ơn bạn đã đánh giá! Review của bạn sẽ được hiển thị sau khi admin phê duyệt."
└─ Redirect về trang sản phẩm
```

### 4.2. Duyệt đánh giá (Admin)

```
Bước 1: Vào trang quản lý đánh giá
├─ URL: /admin/reviews
├─ Filter: Pending, Approved, All
└─ Danh sách reviews chờ duyệt

Bước 2: Xem chi tiết và duyệt
├─ Xem:
│   ├─ Rating, Title, Comment
│   ├─ Images
│   ├─ Thông tin user
│   └─ Sản phẩm được review
├─ Actions:
│   ├─ Approve (IsApproved = true)
│   ├─ Reject/Delete (xóa review spam)
│   └─ Reply (phản hồi đánh giá)

Bước 3: Approve
├─ POST /admin/reviews/approve
├─ Service: IReviewService.ApproveReviewAsync(reviewId)
├─ Update IsApproved = true
├─ Gửi notification cho user
└─ Review hiển thị trên trang sản phẩm
```

---

## 5. Luồng quản lý sản phẩm (Admin)

### 5.1. Thêm sản phẩm mới

```
Bước 1: Vào trang thêm sản phẩm
├─ URL: /admin/products/create
└─ Form nhập thông tin

Bước 2: Nhập thông tin cơ bản
├─ ProductName (required)
├─ Category (dropdown, required)
├─ Brand (dropdown, optional)
├─ Description (WYSIWYG editor)
├─ ShortDescription
├─ BasePrice (required)
├─ SalePrice (optional)
├─ CostPrice (optional)
├─ SKU (auto-generate nếu không nhập)
├─ Checkboxes:
│   ├─ IsFeatured
│   ├─ IsNew
│   └─ IsBestSeller
└─ SEO:
    ├─ MetaTitle
    ├─ MetaDescription
    └─ MetaKeywords

Bước 3: Upload hình ảnh
├─ Main image (required)
├─ Gallery images (optional, multiple)
└─ Drag & drop reorder

Bước 4: Thêm variants
├─ Table nhập variants:
│   ├─ Size (dropdown hoặc input)
│   ├─ Color (color picker + name)
│   ├─ Stock
│   ├─ AdditionalPrice
│   └─ Image (optional, specific cho variant)
├─ Nút "Thêm variant"
└─ Tối thiểu 1 variant

Bước 5: Submit
├─ POST /admin/products/create
├─ Data: CreateProductDto + Images + Variants
└─ Controller: AdminProductsController.Create(CreateProductDto dto)

Bước 6: Service xử lý
├─ IProductService.CreateProductAsync(dto)
├─ Generate Slug từ ProductName
├─ SKU auto nếu không có: "PRD" + timestamp
├─ Save Product
├─ Upload và save ProductImages:
│   ├─ Resize images (optimize)
│   ├─ Generate thumbnails
│   └─ Set IsMain cho ảnh đầu
├─ Tạo ProductVariants:
│   ├─ Generate SKU cho variant
│   └─ TotalStock = Sum(variant.Stock)
└─ Return ProductId

Bước 7: Redirect
└─ RedirectToAction("Details", new { id = productId })
```

### 5.2. Cập nhật tồn kho

```
Bước 1: Vào trang quản lý tồn kho
├─ URL: /admin/products/{id}/stock
└─ Hiển thị tất cả variants với stock hiện tại

Bước 2: Cập nhật stock
├─ Input mới cho từng variant
├─ Dropdown chọn operation:
│   ├─ Add (Nhập hàng)
│   ├─ Subtract (Xuất hàng)
│   ├─ Set (Đặt lại)
│   └─ Adjust (Kiểm kho)
└─ Note (ghi chú lý do)

Bước 3: Submit
├─ POST /admin/products/update-stock
└─ Service: IProductVariantService.UpdateStockAsync(variantId, quantity, operation)

Bước 4: Xử lý
├─ Validate quantity
├─ Update stock theo operation
├─ Log vào StockHistory (optional):
│   ├─ VariantId
│   ├─ OldStock
│   ├─ NewStock
│   ├─ Operation
│   ├─ Note
│   └─ UpdatedBy, UpdatedDate
└─ Update Product.TotalStock
```

---

## 6. Luồng áp dụng mã giảm giá

### 6.1. Tạo mã giảm giá (Admin)

```
Bước 1: Vào trang tạo coupon
├─ URL: /admin/coupons/create
└─ Form nhập thông tin

Bước 2: Cấu hình coupon
├─ CouponCode (unique, uppercase)
├─ Description
├─ DiscountType:
│   ├─ Percentage
│   ├─ FixedAmount
│   └─ FreeShipping
├─ DiscountValue
├─ MaxDiscountAmount (cho Percentage)
├─ MinOrderAmount
├─ UsageLimit (null = unlimited)
├─ StartDate, EndDate
└─ IsActive

Ví dụ cấu hình:
├─ "FREESHIP50K":
│   ├─ DiscountType = FixedAmount
│   ├─ DiscountValue = 50000
│   ├─ MinOrderAmount = 500000
│   └─ Description = "Miễn phí ship cho đơn từ 500k"
│
└─ "SALE20":
    ├─ DiscountType = Percentage
    ├─ DiscountValue = 20
    ├─ MaxDiscountAmount = 100000
    └─ Description = "Giảm 20% tối đa 100k"

Bước 3: Submit
├─ POST /admin/coupons/create
└─ Service: ICouponService.CreateCouponAsync(dto)
```

### 6.2. Sử dụng mã giảm giá (Customer)

```
Đã mô tả ở phần 2.4 - Áp dụng mã giảm giá trong giỏ hàng
```

---

## Timeline Events

### Order Timeline

```
Pending → Confirmed → Processing → Shipping → Delivered

Có thể Cancelled ở bất kỳ bước nào trước Shipping
Delivered có thể → Returned trong 7 ngày
Cancelled/Returned có thể → Refunded nếu đã thanh toán
```

### Email Notifications

```
├─ Đăng ký: Welcome email + verification link
├─ Đặt hàng: Order confirmation
├─ Xác nhận: Order confirmed
├─ Giao hàng: Order shipped
├─ Hoàn thành: Order delivered + request review
├─ Hủy đơn: Order cancelled
└─ Review approved: Review published
```

### Loyalty Points

```
├─ Đăng ký + verify email: +50 points
├─ Viết review: +10 points
├─ Đặt hàng thành công: +(TotalAmount / PointsPerAmount) points
└─ Sinh nhật: +100 points (auto)
```

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025
