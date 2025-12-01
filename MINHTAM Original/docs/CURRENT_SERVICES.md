# Danh sách dịch vụ (Current Services) - MINHTAM Original

Tài liệu này liệt kê các service interfaces/implementations chính trong dự án MINHTAM Original (tham khảo cách tổ chức dịch vụ trong dự án Blood-Donation để đảm bảo tính nhất quán và dễ mở rộng).

Mỗi service nên có: một interface trong `Services/Interfaces/` và một implementation trong `Services/Implementations/`.

Danh sách dịch vụ đề xuất:

- `IAccountService` / `AccountService` — Quản lý đăng ký, đăng nhập, reset password, profile, verify email, hash/verify password, lock/unlock, last login
- `IProductService` / `ProductService` — CRUD product, tìm kiếm, paging, featured/new/bestseller, related products
- `IProductVariantService` / `ProductVariantService` — Quản lý variants (size/color/stock), SKU, kiểm tra tồn kho
- `ICategoryService` / `CategoryService` — CRUD category, cây danh mục, slug generation
- `IBrandService` / `BrandService` — CRUD brand
- `ICartService` / `CartService` — Giỏ hàng: add/update/remove/clear, totals
- `IOrderService` / `OrderService` — Tạo đơn, cập nhật trạng thái, tính totals, thanh toán, refunds, order statistics
- `ICouponService` / `CouponService` — Validate coupon, calculate discount, use coupon, admin CRUD
- `IReviewService` / `ReviewService` — CRUD review, approve, statistics, images upload
- `IWishlistService` / `WishlistService` — Thêm/xóa/list wishlist
- `IAddressService` / `AddressService` — CRUD addresses, default address
- `IBlogService` / `BlogService` — CRUD blog, publish, viewcount
- `IEmailService` / `EmailService` — Gửi email (welcome, reset, order confirmations, reminders)
- `IFileService` / `FileService` — Upload/delete images, resize, store in `/wwwroot/uploads`
- `IReportService` / `ReportService` — Dashboard statistics, export excel/pdf
- `ISettingService` / `SettingService` — Read/write application settings

Gợi ý tổ chức và best practices:

- Mỗi service chỉ quản lý 1 domain concern chính.
- Trả về `ServiceResult<T>` hoặc tương tự để uniform hóa handling lỗi.
- Không trả trực tiếp entity lên controller; use DTOs/ViewModels.
- Log các thao tác quan trọng (create/update/delete) trong service layer.
- Viết unit tests cho service layer (mock DbContext, IFileService, IEmailService...).

Phiên bản: 1.0.0
Last Updated: November 27, 2025
