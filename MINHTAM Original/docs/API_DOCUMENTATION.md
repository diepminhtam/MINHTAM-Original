# API Documentation - MINHTAM Original Fashion Store

Tài liệu này mô tả các API endpoints của hệ thống bán quần áo thời trang.

---

## Mục lục

1. [Thông tin chung](#1-thông-tin-chung)
2. [Authentication APIs](#2-authentication-apis)
3. [Product APIs](#3-product-apis)
4. [Cart APIs](#4-cart-apis)
5. [Order APIs](#5-order-apis)
6. [User Profile APIs](#6-user-profile-apis)
7. [Review APIs](#7-review-apis)
8. [Admin APIs](#8-admin-apis)

---

## 1. Thông tin chung

### Base URL

```
Development: https://localhost:7001
Production: https://api.minhtamoriginal.com
```

### Authentication

```
Scheme: Cookie-based Authentication
Cookie Name: .AspNetCore.Cookies
```

### Response Format

```json
{
  "success": true,
  "message": "Success message",
  "data": { ... },
  "errors": []
}
```

### Error Codes

```
200: Success
201: Created
400: Bad Request
401: Unauthorized
403: Forbidden
404: Not Found
500: Internal Server Error
```

---

## 2. Authentication APIs

### 2.1. Register

**POST** `/api/account/register`

Đăng ký tài khoản mới.

**Request Body:**

```json
{
  "email": "user@example.com",
  "password": "Password123!",
  "confirmPassword": "Password123!",
  "fullName": "Nguyen Van A",
  "phone": "0901234567",
  "dateOfBirth": "1990-01-01",
  "gender": "Male"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Đăng ký thành công! Vui lòng kiểm tra email để xác thực tài khoản.",
  "data": {
    "userId": 123,
    "email": "user@example.com",
    "fullName": "Nguyen Van A"
  }
}
```

**Validation:**

- Email: Required, valid email format, unique
- Password: Required, min 6 characters
- FullName: Required, max 100 characters
- Phone: Optional, 10 digits
- DateOfBirth: Optional, must be in past

---

### 2.2. Login

**POST** `/api/account/login`

Đăng nhập vào hệ thống.

**Request Body:**

```json
{
  "email": "user@example.com",
  "password": "Password123!",
  "rememberMe": true
}
```

**Response:**

```json
{
  "success": true,
  "message": "Đăng nhập thành công!",
  "data": {
    "userId": 123,
    "email": "user@example.com",
    "fullName": "Nguyen Van A",
    "role": "Customer",
    "token": null
  }
}
```

**Cookies Set:**

```
.AspNetCore.Cookies
Expires: 30 days (if rememberMe) or session
HttpOnly: true
Secure: true
SameSite: Lax
```

---

### 2.3. Logout

**POST** `/api/account/logout`

Đăng xuất khỏi hệ thống.

**Response:**

```json
{
  "success": true,
  "message": "Đăng xuất thành công!"
}
```

---

### 2.4. Verify Email

**GET** `/api/account/verify-email?token={token}`

Xác thực email sau khi đăng ký.

**Query Parameters:**

- `token`: Verification token (GUID)

**Response:**

```json
{
  "success": true,
  "message": "Xác thực email thành công! Bạn đã nhận 50 điểm thưởng.",
  "data": {
    "emailVerified": true,
    "loyaltyPoints": 50
  }
}
```

---

### 2.5. Forgot Password

**POST** `/api/account/forgot-password`

Yêu cầu reset mật khẩu.

**Request Body:**

```json
{
  "email": "user@example.com"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Email reset mật khẩu đã được gửi. Vui lòng kiểm tra hộp thư."
}
```

---

### 2.6. Reset Password

**POST** `/api/account/reset-password`

Reset mật khẩu với token.

**Request Body:**

```json
{
  "token": "guid-token",
  "newPassword": "NewPassword123!",
  "confirmPassword": "NewPassword123!"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Đổi mật khẩu thành công!"
}
```

---

### 2.7. Change Password

**POST** `/api/account/change-password`

Đổi mật khẩu (yêu cầu đăng nhập).

**Headers:**

```
Cookie: .AspNetCore.Cookies=...
```

**Request Body:**

```json
{
  "currentPassword": "OldPassword123!",
  "newPassword": "NewPassword123!",
  "confirmPassword": "NewPassword123!"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Đổi mật khẩu thành công!"
}
```

---

## 3. Product APIs

### 3.1. Get Products (Paged)

**GET** `/api/products`

Lấy danh sách sản phẩm có phân trang và filter.

**Query Parameters:**

```
pageNumber: int (default: 1)
pageSize: int (default: 12, max: 50)
categoryId: int? (optional)
brandId: int? (optional)
minPrice: decimal? (optional)
maxPrice: decimal? (optional)
size: string? (optional, e.g., "M", "L", "XL")
color: string? (optional)
searchKeyword: string? (optional)
sortBy: string? (optional: "newest", "bestseller", "price-asc", "price-desc")
isNew: bool? (optional)
isFeatured: bool? (optional)
isBestSeller: bool? (optional)
```

**Example Request:**

```
GET /api/products?categoryId=5&minPrice=100000&maxPrice=500000&sortBy=price-asc&pageNumber=1&pageSize=12
```

**Response:**

```json
{
  "success": true,
  "data": {
    "items": [
      {
        "productId": 1,
        "productName": "Áo Thun Basic",
        "slug": "ao-thun-basic",
        "shortDescription": "Áo thun cotton 100%",
        "basePrice": 199000,
        "salePrice": 149000,
        "discount": 25,
        "mainImage": "/images/products/ao-thun-basic.jpg",
        "categoryName": "Áo Thun",
        "brandName": "MINHTAM",
        "isNew": true,
        "isFeatured": false,
        "isBestSeller": true,
        "rating": 4.5,
        "reviewCount": 128,
        "totalSold": 350,
        "hasStock": true
      }
    ],
    "pageNumber": 1,
    "pageSize": 12,
    "totalPages": 5,
    "totalCount": 58,
    "hasPrevious": false,
    "hasNext": true
  }
}
```

---

### 3.2. Get Product Details

**GET** `/api/products/{slug}`

Lấy chi tiết sản phẩm.

**Path Parameters:**

- `slug`: Product slug (string)

**Response:**

```json
{
  "success": true,
  "data": {
    "productId": 1,
    "productName": "Áo Thun Basic",
    "slug": "ao-thun-basic",
    "description": "<p>Áo thun cotton 100% cao cấp...</p>",
    "shortDescription": "Áo thun cotton 100%",
    "basePrice": 199000,
    "salePrice": 149000,
    "discount": 25,
    "sku": "PRD001",
    "totalStock": 150,
    "viewCount": 1234,
    "totalSold": 350,
    "isNew": true,
    "isFeatured": false,
    "isBestSeller": true,
    "category": {
      "categoryId": 5,
      "categoryName": "Áo Thun",
      "slug": "ao-thun"
    },
    "brand": {
      "brandId": 2,
      "brandName": "MINHTAM",
      "logo": "/images/brands/minhtam.png"
    },
    "images": [
      {
        "imageId": 1,
        "imageUrl": "/images/products/ao-thun-basic-1.jpg",
        "altText": "Áo Thun Basic - Màu Trắng",
        "isMain": true,
        "displayOrder": 1
      },
      {
        "imageId": 2,
        "imageUrl": "/images/products/ao-thun-basic-2.jpg",
        "altText": "Áo Thun Basic - Màu Đen",
        "isMain": false,
        "displayOrder": 2
      }
    ],
    "variants": [
      {
        "variantId": 1,
        "size": "M",
        "color": "Trắng",
        "colorCode": "#FFFFFF",
        "stock": 50,
        "additionalPrice": 0,
        "finalPrice": 149000,
        "sku": "PRD001-M-WHITE",
        "image": "/images/variants/ao-thun-basic-m-white.jpg"
      },
      {
        "variantId": 2,
        "size": "L",
        "color": "Đen",
        "colorCode": "#000000",
        "stock": 30,
        "additionalPrice": 10000,
        "finalPrice": 159000,
        "sku": "PRD001-L-BLACK",
        "image": "/images/variants/ao-thun-basic-l-black.jpg"
      }
    ],
    "reviewSummary": {
      "averageRating": 4.5,
      "totalReviews": 128,
      "ratingDistribution": {
        "5": 80,
        "4": 30,
        "3": 10,
        "2": 5,
        "1": 3
      }
    },
    "relatedProducts": [
      {
        "productId": 2,
        "productName": "Áo Thun Premium",
        "slug": "ao-thun-premium",
        "salePrice": 249000,
        "mainImage": "/images/products/ao-thun-premium.jpg"
      }
    ]
  }
}
```

---

### 3.3. Get Featured Products

**GET** `/api/products/featured`

Lấy danh sách sản phẩm nổi bật.

**Query Parameters:**

```
limit: int (default: 8)
```

**Response:**

```json
{
  "success": true,
  "data": [
    {
      "productId": 1,
      "productName": "Áo Thun Basic",
      "slug": "ao-thun-basic",
      "salePrice": 149000,
      "mainImage": "/images/products/ao-thun-basic.jpg",
      "rating": 4.5,
      "isBestSeller": true
    }
  ]
}
```

---

### 3.4. Search Products

**GET** `/api/products/search`

Tìm kiếm sản phẩm.

**Query Parameters:**

```
q: string (search keyword)
pageNumber: int (default: 1)
pageSize: int (default: 12)
```

**Response:** Tương tự Get Products (Paged)

---

## 4. Cart APIs

### 4.1. Get Cart

**GET** `/api/cart`

Lấy giỏ hàng của user hiện tại.

**Headers:**

```
Cookie: .AspNetCore.Cookies=...
```

**Response:**

```json
{
  "success": true,
  "data": {
    "cartId": 123,
    "userId": 456,
    "items": [
      {
        "cartItemId": 1,
        "productId": 10,
        "productName": "Áo Thun Basic",
        "productSlug": "ao-thun-basic",
        "productImage": "/images/products/ao-thun-basic.jpg",
        "variantId": 15,
        "size": "M",
        "color": "Trắng",
        "price": 149000,
        "quantity": 2,
        "subtotal": 298000,
        "stock": 50,
        "isAvailable": true
      }
    ],
    "subtotal": 298000,
    "itemCount": 2,
    "createdDate": "2024-11-20T10:00:00Z",
    "updatedDate": "2024-11-26T15:30:00Z"
  }
}
```

---

### 4.2. Add to Cart

**POST** `/api/cart/add`

Thêm sản phẩm vào giỏ hàng.

**Headers:**

```
Cookie: .AspNetCore.Cookies=...
```

**Request Body:**

```json
{
  "productId": 10,
  "variantId": 15,
  "quantity": 2
}
```

**Response:**

```json
{
  "success": true,
  "message": "Đã thêm sản phẩm vào giỏ hàng!",
  "data": {
    "cartItemId": 1,
    "cartId": 123,
    "itemCount": 2,
    "subtotal": 298000
  }
}
```

**Errors:**

```json
{
  "success": false,
  "message": "Sản phẩm không đủ hàng",
  "errors": ["Chỉ còn 1 sản phẩm trong kho"]
}
```

---

### 4.3. Update Cart Item

**PUT** `/api/cart/items/{cartItemId}`

Cập nhật số lượng sản phẩm trong giỏ.

**Path Parameters:**

- `cartItemId`: int

**Request Body:**

```json
{
  "quantity": 3
}
```

**Response:**

```json
{
  "success": true,
  "message": "Cập nhật giỏ hàng thành công!",
  "data": {
    "cartItemId": 1,
    "quantity": 3,
    "subtotal": 447000,
    "cartSubtotal": 447000
  }
}
```

---

### 4.4. Remove from Cart

**DELETE** `/api/cart/items/{cartItemId}`

Xóa sản phẩm khỏi giỏ hàng.

**Path Parameters:**

- `cartItemId`: int

**Response:**

```json
{
  "success": true,
  "message": "Đã xóa sản phẩm khỏi giỏ hàng!",
  "data": {
    "cartId": 123,
    "itemCount": 1,
    "subtotal": 149000
  }
}
```

---

### 4.5. Clear Cart

**DELETE** `/api/cart/clear`

Xóa toàn bộ giỏ hàng.

**Response:**

```json
{
  "success": true,
  "message": "Đã xóa toàn bộ giỏ hàng!"
}
```

---

## 5. Order APIs

### 5.1. Get My Orders

**GET** `/api/orders/my-orders`

Lấy danh sách đơn hàng của user.

**Headers:**

```
Cookie: .AspNetCore.Cookies=...
```

**Query Parameters:**

```
status: string? (optional: "Pending", "Confirmed", "Processing", "Shipping", "Delivered", "Cancelled")
pageNumber: int (default: 1)
pageSize: int (default: 10)
```

**Response:**

```json
{
  "success": true,
  "data": {
    "items": [
      {
        "orderId": 1001,
        "orderCode": "ORD20241126001",
        "orderDate": "2024-11-26T10:00:00Z",
        "status": "Shipping",
        "paymentMethod": "COD",
        "paymentStatus": "Unpaid",
        "totalAmount": 598000,
        "itemCount": 3,
        "shippingAddress": "123 Nguyen Hue, Quan 1, TP.HCM"
      }
    ],
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 2,
    "totalCount": 15
  }
}
```

---

### 5.2. Get Order Details

**GET** `/api/orders/{orderCode}`

Lấy chi tiết đơn hàng.

**Path Parameters:**

- `orderCode`: string

**Response:**

```json
{
  "success": true,
  "data": {
    "orderId": 1001,
    "orderCode": "ORD20241126001",
    "orderDate": "2024-11-26T10:00:00Z",
    "status": "Shipping",
    "paymentMethod": "COD",
    "paymentStatus": "Unpaid",
    "isPaid": false,
    "customerName": "Nguyen Van A",
    "customerEmail": "user@example.com",
    "customerPhone": "0901234567",
    "shippingAddress": "123 Nguyen Hue",
    "ward": "Phuong Ben Nghe",
    "district": "Quan 1",
    "city": "TP.HCM",
    "subtotal": 598000,
    "shippingFee": 30000,
    "discountAmount": 50000,
    "totalAmount": 578000,
    "customerNote": "Giao giờ hành chính",
    "items": [
      {
        "orderDetailId": 1,
        "productId": 10,
        "productName": "Áo Thun Basic",
        "variantInfo": "Size M - Màu Trắng",
        "productImage": "/images/products/ao-thun-basic.jpg",
        "unitPrice": 149000,
        "quantity": 2,
        "totalPrice": 298000
      },
      {
        "orderDetailId": 2,
        "productId": 11,
        "productName": "Quần Jean Slim",
        "variantInfo": "Size 30 - Màu Xanh",
        "productImage": "/images/products/quan-jean-slim.jpg",
        "unitPrice": 300000,
        "quantity": 1,
        "totalPrice": 300000
      }
    ],
    "timeline": [
      {
        "status": "Pending",
        "timestamp": "2024-11-26T10:00:00Z",
        "note": "Đơn hàng đã được tạo"
      },
      {
        "status": "Confirmed",
        "timestamp": "2024-11-26T11:00:00Z",
        "note": "Đơn hàng đã được xác nhận"
      },
      {
        "status": "Shipping",
        "timestamp": "2024-11-26T14:00:00Z",
        "note": "Đơn hàng đang được giao"
      }
    ]
  }
}
```

---

### 5.3. Create Order

**POST** `/api/orders/create`

Tạo đơn hàng mới.

**Headers:**

```
Cookie: .AspNetCore.Cookies=...
```

**Request Body:**

```json
{
  "addressId": 5,
  "paymentMethod": "COD",
  "customerNote": "Giao giờ hành chính",
  "couponCode": "FREESHIP50K"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Đặt hàng thành công!",
  "data": {
    "orderId": 1001,
    "orderCode": "ORD20241126001",
    "totalAmount": 578000,
    "paymentMethod": "COD",
    "paymentUrl": null
  }
}
```

**For VNPay/MoMo:**

```json
{
  "success": true,
  "message": "Đơn hàng đã được tạo. Vui lòng thanh toán.",
  "data": {
    "orderId": 1001,
    "orderCode": "ORD20241126001",
    "totalAmount": 578000,
    "paymentMethod": "VNPay",
    "paymentUrl": "https://sandbox.vnpayment.vn/paymentv2/..."
  }
}
```

---

### 5.4. Cancel Order

**POST** `/api/orders/{orderId}/cancel`

Hủy đơn hàng.

**Path Parameters:**

- `orderId`: int

**Request Body:**

```json
{
  "cancelReason": "Đổi ý không muốn mua"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Đơn hàng đã được hủy thành công!"
}
```

**Errors:**

```json
{
  "success": false,
  "message": "Không thể hủy đơn hàng",
  "errors": ["Đơn hàng đang được giao, không thể hủy"]
}
```

---

## 6. User Profile APIs

### 6.1. Get Profile

**GET** `/api/profile`

Lấy thông tin profile user.

**Headers:**

```
Cookie: .AspNetCore.Cookies=...
```

**Response:**

```json
{
  "success": true,
  "data": {
    "userId": 123,
    "email": "user@example.com",
    "fullName": "Nguyen Van A",
    "phone": "0901234567",
    "dateOfBirth": "1990-01-01",
    "gender": "Male",
    "avatar": "/images/avatars/user123.jpg",
    "emailVerified": true,
    "loyaltyPoints": 250,
    "createdDate": "2024-01-01T00:00:00Z",
    "lastLoginDate": "2024-11-26T09:00:00Z"
  }
}
```

---

### 6.2. Update Profile

**PUT** `/api/profile`

Cập nhật thông tin profile.

**Request Body:**

```json
{
  "fullName": "Nguyen Van A",
  "phone": "0901234567",
  "dateOfBirth": "1990-01-01",
  "gender": "Male"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Cập nhật thông tin thành công!",
  "data": {
    "userId": 123,
    "fullName": "Nguyen Van A",
    "phone": "0901234567"
  }
}
```

---

### 6.3. Upload Avatar

**POST** `/api/profile/avatar`

Upload ảnh đại diện.

**Headers:**

```
Cookie: .AspNetCore.Cookies=...
Content-Type: multipart/form-data
```

**Request Body (Form Data):**

```
avatar: [file] (image/jpeg, image/png, max 5MB)
```

**Response:**

```json
{
  "success": true,
  "message": "Upload ảnh đại diện thành công!",
  "data": {
    "avatarUrl": "/images/avatars/user123.jpg"
  }
}
```

---

### 6.4. Get Addresses

**GET** `/api/profile/addresses`

Lấy danh sách địa chỉ của user.

**Response:**

```json
{
  "success": true,
  "data": [
    {
      "addressId": 1,
      "recipientName": "Nguyen Van A",
      "phone": "0901234567",
      "addressLine": "123 Nguyen Hue",
      "ward": "Phuong Ben Nghe",
      "district": "Quan 1",
      "city": "TP.HCM",
      "isDefault": true
    },
    {
      "addressId": 2,
      "recipientName": "Nguyen Van A",
      "phone": "0901234567",
      "addressLine": "456 Le Loi",
      "ward": "Phuong Ben Thanh",
      "district": "Quan 1",
      "city": "TP.HCM",
      "isDefault": false
    }
  ]
}
```

---

### 6.5. Add Address

**POST** `/api/profile/addresses`

Thêm địa chỉ mới.

**Request Body:**

```json
{
  "recipientName": "Nguyen Van A",
  "phone": "0901234567",
  "addressLine": "789 Tran Hung Dao",
  "ward": "Phuong Co Giang",
  "district": "Quan 1",
  "city": "TP.HCM",
  "isDefault": false
}
```

**Response:**

```json
{
  "success": true,
  "message": "Thêm địa chỉ thành công!",
  "data": {
    "addressId": 3,
    "recipientName": "Nguyen Van A",
    "isDefault": false
  }
}
```

---

### 6.6. Update Address

**PUT** `/api/profile/addresses/{addressId}`

Cập nhật địa chỉ.

**Path Parameters:**

- `addressId`: int

**Request Body:** Tương tự Add Address

**Response:**

```json
{
  "success": true,
  "message": "Cập nhật địa chỉ thành công!"
}
```

---

### 6.7. Delete Address

**DELETE** `/api/profile/addresses/{addressId}`

Xóa địa chỉ.

**Response:**

```json
{
  "success": true,
  "message": "Xóa địa chỉ thành công!"
}
```

---

### 6.8. Set Default Address

**POST** `/api/profile/addresses/{addressId}/set-default`

Đặt địa chỉ mặc định.

**Response:**

```json
{
  "success": true,
  "message": "Đã đặt làm địa chỉ mặc định!"
}
```

---

## 7. Review APIs

### 7.1. Get Product Reviews

**GET** `/api/reviews/product/{productId}`

Lấy danh sách đánh giá của sản phẩm.

**Path Parameters:**

- `productId`: int

**Query Parameters:**

```
rating: int? (1-5, filter by rating)
pageNumber: int (default: 1)
pageSize: int (default: 10)
sortBy: string? ("newest", "oldest", "highest", "lowest")
```

**Response:**

```json
{
  "success": true,
  "data": {
    "items": [
      {
        "reviewId": 1,
        "userId": 123,
        "userName": "Nguyen Van A",
        "userAvatar": "/images/avatars/user123.jpg",
        "rating": 5,
        "title": "Sản phẩm rất tốt!",
        "comment": "Chất lượng vải mềm mại, form chuẩn...",
        "images": [
          "/images/reviews/review1-1.jpg",
          "/images/reviews/review1-2.jpg"
        ],
        "isVerifiedPurchase": true,
        "createdDate": "2024-11-20T10:00:00Z",
        "adminReply": {
          "replyText": "Cảm ơn bạn đã đánh giá!",
          "repliedBy": "Admin",
          "repliedDate": "2024-11-21T09:00:00Z"
        }
      }
    ],
    "pageNumber": 1,
    "pageSize": 10,
    "totalCount": 128
  }
}
```

---

### 7.2. Create Review

**POST** `/api/reviews`

Tạo đánh giá sản phẩm.

**Headers:**

```
Cookie: .AspNetCore.Cookies=...
Content-Type: multipart/form-data
```

**Request Body (Form Data):**

```
productId: int
orderDetailId: int
rating: int (1-5)
title: string (optional)
comment: string
images: [file] (optional, multiple, max 5 files)
```

**Response:**

```json
{
  "success": true,
  "message": "Cảm ơn bạn đã đánh giá! Review của bạn sẽ được hiển thị sau khi admin phê duyệt.",
  "data": {
    "reviewId": 1,
    "loyaltyPointsEarned": 10
  }
}
```

**Errors:**

```json
{
  "success": false,
  "message": "Không thể đánh giá",
  "errors": ["Bạn chưa mua sản phẩm này"]
}
```

---

### 7.3. Update Review

**PUT** `/api/reviews/{reviewId}`

Cập nhật đánh giá (trong 7 ngày).

**Path Parameters:**

- `reviewId`: int

**Request Body:** Tương tự Create Review

**Response:**

```json
{
  "success": true,
  "message": "Cập nhật đánh giá thành công!"
}
```

---

### 7.4. Delete Review

**DELETE** `/api/reviews/{reviewId}`

Xóa đánh giá.

**Response:**

```json
{
  "success": true,
  "message": "Xóa đánh giá thành công!"
}
```

---

## 8. Admin APIs

### 8.1. Dashboard Statistics

**GET** `/api/admin/dashboard/statistics`

Lấy thống kê dashboard.

**Headers:**

```
Cookie: .AspNetCore.Cookies=...
Authorization: Role = Admin
```

**Query Parameters:**

```
fromDate: date? (optional)
toDate: date? (optional)
```

**Response:**

```json
{
  "success": true,
  "data": {
    "totalRevenue": 15000000,
    "totalOrders": 350,
    "totalCustomers": 1200,
    "totalProducts": 450,
    "pendingOrders": 15,
    "lowStockProducts": 8,
    "revenueByDay": [
      {
        "date": "2024-11-20",
        "revenue": 500000,
        "orderCount": 12
      },
      {
        "date": "2024-11-21",
        "revenue": 750000,
        "orderCount": 18
      }
    ],
    "topSellingProducts": [
      {
        "productId": 10,
        "productName": "Áo Thun Basic",
        "totalSold": 350,
        "revenue": 5250000
      }
    ],
    "recentOrders": [
      {
        "orderId": 1001,
        "orderCode": "ORD20241126001",
        "customerName": "Nguyen Van A",
        "totalAmount": 578000,
        "status": "Pending"
      }
    ]
  }
}
```

---

### 8.2. Manage Products

**GET** `/api/admin/products`

Lấy danh sách sản phẩm (admin).

**Query Parameters:**

```
pageNumber: int
pageSize: int
searchKeyword: string?
categoryId: int?
isActive: bool?
```

**Response:** Tương tự Get Products với thêm các trường admin

---

**POST** `/api/admin/products`

Tạo sản phẩm mới.

**Request Body (multipart/form-data):**

```
productName: string
categoryId: int
brandId: int?
description: string
shortDescription: string
basePrice: decimal
salePrice: decimal?
sku: string?
isFeatured: bool
isNew: bool
isBestSeller: bool
mainImage: [file]
images: [file] (multiple)
variants: JSON array [{size, color, stock, additionalPrice}]
```

---

**PUT** `/api/admin/products/{productId}`

Cập nhật sản phẩm.

---

**DELETE** `/api/admin/products/{productId}`

Xóa sản phẩm (soft delete: IsActive = false).

---

### 8.3. Manage Orders

**GET** `/api/admin/orders`

Lấy danh sách đơn hàng (admin).

**Query Parameters:**

```
pageNumber: int
pageSize: int
status: string?
paymentStatus: string?
fromDate: date?
toDate: date?
searchKeyword: string?
```

---

**PUT** `/api/admin/orders/{orderId}/status`

Cập nhật trạng thái đơn hàng.

**Request Body:**

```json
{
  "newStatus": "Confirmed",
  "note": "Đã xác nhận đơn hàng"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Cập nhật trạng thái thành công!"
}
```

---

### 8.4. Manage Users

**GET** `/api/admin/users`

Lấy danh sách users.

**Query Parameters:**

```
pageNumber: int
pageSize: int
roleId: int?
isActive: bool?
searchKeyword: string?
```

---

**PUT** `/api/admin/users/{userId}/toggle-active`

Kích hoạt/vô hiệu hóa user.

**Response:**

```json
{
  "success": true,
  "message": "Cập nhật trạng thái user thành công!",
  "data": {
    "userId": 123,
    "isActive": false
  }
}
```

---

### 8.5. Manage Reviews

**GET** `/api/admin/reviews`

Lấy danh sách reviews chờ duyệt.

**Query Parameters:**

```
isApproved: bool?
pageNumber: int
pageSize: int
```

---

**POST** `/api/admin/reviews/{reviewId}/approve`

Duyệt review.

**Response:**

```json
{
  "success": true,
  "message": "Duyệt đánh giá thành công!"
}
```

---

**POST** `/api/admin/reviews/{reviewId}/reply`

Phản hồi review.

**Request Body:**

```json
{
  "replyText": "Cảm ơn bạn đã đánh giá sản phẩm!"
}
```

---

**DELETE** `/api/admin/reviews/{reviewId}`

Xóa review (spam/vi phạm).

---

### 8.6. Manage Coupons

**GET** `/api/admin/coupons`

Lấy danh sách mã giảm giá.

---

**POST** `/api/admin/coupons`

Tạo mã giảm giá mới.

**Request Body:**

```json
{
  "couponCode": "FREESHIP50K",
  "description": "Miễn phí ship cho đơn từ 500k",
  "discountType": "FixedAmount",
  "discountValue": 50000,
  "maxDiscountAmount": null,
  "minOrderAmount": 500000,
  "usageLimit": 100,
  "startDate": "2024-12-01T00:00:00Z",
  "endDate": "2024-12-31T23:59:59Z",
  "isActive": true
}
```

---

**PUT** `/api/admin/coupons/{couponId}`

Cập nhật mã giảm giá.

---

**DELETE** `/api/admin/coupons/{couponId}`

Xóa mã giảm giá.

---

## Rate Limiting

API áp dụng rate limiting để tránh spam:

```
General APIs: 100 requests/minute
Auth APIs: 10 requests/minute (login, register)
Admin APIs: 200 requests/minute
```

Response khi vượt limit:

```json
{
  "success": false,
  "message": "Too many requests",
  "errors": ["Please try again later"]
}
```

---

## CORS Policy

```csharp
AllowedOrigins:
- https://minhtamoriginal.com
- https://www.minhtamoriginal.com
- http://localhost:3000 (development)

AllowedMethods: GET, POST, PUT, DELETE
AllowCredentials: true
AllowedHeaders: Content-Type, Authorization
```

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025  
**Contact**: api@minhtamoriginal.com
