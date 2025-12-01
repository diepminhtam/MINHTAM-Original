# DATA INSERT ORDER - MINHTAM Original

Tài liệu này chỉ rõ thứ tự insert/seed dữ liệu (data insert order) khi khởi tạo database. Thứ tự seed đúng giúp tránh ràng buộc FK lỗi và đảm bảo dữ liệu tham chiếu tồn tại.

Gợi ý thứ tự seed:

1. `Roles` (Admin, Staff, Customer)
2. `Settings` (SiteName, SiteEmail, FreeShipAmount, DefaultShippingFee, PointsPerAmount)
3. `Users` (Admin account, Staff accounts) - lưu ý hash password
4. `Categories` (root categories)
5. `Brands`
6. `Product` (sản phẩm cơ bản, không cần variants ngay lập tức)
7. `ProductVariants` (variants cho từng product)
8. `ProductImages` (ảnh sản phẩm liên quan)
9. `Coupons` (mã giảm giá mẫu)
10. `Blogs` và `BlogCategories` (nếu có)
11. `Banners`
12. `Settings` bổ sung nếu cần (SEO defaults, payment config)

Ghi chú khi seed:

- Luôn tạo admin user (email/password) và gán role trước khi seed dữ liệu liên quan đến người tạo.
- Nếu seed dữ liệu có sử dụng GUID tokens (email verify, password reset), tạo các token có expiration hợp lý.
- Seed `ProductVariants` sau khi `Products` được tạo để đảm bảo `ProductId` tồn tại.
- Seed `ProductImages` có thể dùng variantId = null để làm ảnh chung, hoặc variantId để map ảnh từng biến thể.
- Nếu dùng EF Core migrations + EnsureCreated/SeedData(), kiểm tra idempotency: seed script phải an toàn chạy nhiều lần (skip if exists).

Ví dụ SQL/EF seed order (tóm tắt):

1. Roles

2. Settings

3. Users (Admin)

4. Categories -> Brands -> Products

5. ProductVariants -> ProductImages

6. Coupons

7. Blogs/Banners

8. Optional demo orders (tạo Order + OrderDetails + giảm trừ stock)

Phiên bản: 1.0.0
Last Updated: November 27, 2025
