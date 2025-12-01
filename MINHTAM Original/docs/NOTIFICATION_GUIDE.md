# Hướng Dẫn Sử Dụng Thông Báo SweetAlert2

## Tổng Quan

Project đã tích hợp SweetAlert2 để hiển thị thông báo đẹp mắt, chuyên nghiệp. Hệ thống tự động hiển thị thông báo khi có TempData được set.

## Cách Sử Dụng Trong Controller

### 1. Thông Báo Thành Công (Success)

```csharp
TempData["SuccessMessage"] = "Thao tác thành công!";
// hoặc
TempData["Success"] = "Tạo sản phẩm thành công!";
```

**Ví dụ thực tế:**

```csharp
[HttpPost]
public async Task<IActionResult> Create(ProductRequestDTO model)
{
    var result = await _productService.CreateProductAsync(model);

    if (result > 0)
    {
        TempData["SuccessMessage"] = "Tạo sản phẩm thành công";
        return RedirectToAction(nameof(Index));
    }

    return View(model);
}
```

### 2. Thông Báo Lỗi (Error)

```csharp
TempData["ErrorMessage"] = "Có lỗi xảy ra!";
// hoặc
TempData["Error"] = "Không tìm thấy dữ liệu";
```

**Ví dụ thực tế:**

```csharp
[HttpGet]
public async Task<IActionResult> Edit(int id)
{
    var product = await _productService.GetProductByIdAsync(id);

    if (product == null)
    {
        TempData["ErrorMessage"] = "Không tìm thấy sản phẩm";
        return RedirectToAction(nameof(Index));
    }

    return View(product);
}
```

### 3. Thông Báo Cảnh Báo (Warning)

```csharp
TempData["WarningMessage"] = "Vui lòng kiểm tra lại!";
// hoặc
TempData["Warning"] = "Chức năng đang được phát triển";
```

**Ví dụ thực tế:**

```csharp
public async Task<IActionResult> Index()
{
    try
    {
        var statistics = await _dashboardService.GetDashboardStatisticsAsync();
        return View(statistics);
    }
    catch (Exception ex)
    {
        TempData["WarningMessage"] = "Chức năng Dashboard đang được phát triển. Vui lòng quay lại sau!";
        return View(model: null);
    }
}
```

### 4. Thông Báo Thông Tin (Info)

```csharp
TempData["InfoMessage"] = "Thông tin hữu ích";
// hoặc
TempData["Info"] = "Đã đăng xuất thành công";
```

**Ví dụ thực tế:**

```csharp
[HttpPost]
public async Task<IActionResult> Logout()
{
    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

    TempData["InfoMessage"] = "Đã đăng xuất thành công. Hẹn gặp lại!";
    return RedirectToAction("Index", "Home");
}
```

## Sử Dụng JavaScript Trực Tiếp

Nếu cần hiển thị thông báo từ JavaScript (trong View), sử dụng các helper functions:

### 1. Success

```javascript
showSuccess("Thành công!", "Thao tác đã được hoàn thành");
```

### 2. Error

```javascript
showError("Lỗi!", "Đã xảy ra lỗi khi thực hiện");
```

### 3. Warning

```javascript
showWarning("Cảnh báo!", "Vui lòng kiểm tra lại thông tin");
```

### 4. Info

```javascript
showInfo("Thông tin", "Chức năng đang được phát triển");
```

### 5. Confirm Dialog

```javascript
showConfirm("Xác nhận xóa?", "Bạn có chắc chắn muốn xóa?", "warning").then(
  (result) => {
    if (result.isConfirmed) {
      // User clicked Yes
      console.log("Confirmed!");
    }
  }
);
```

### 6. Delete Confirmation (Custom)

```javascript
showDeleteConfirm("Bạn có chắc chắn muốn xóa?").then((result) => {
  if (result.isConfirmed) {
    // Proceed with delete
    fetch("/Admin/Product/Delete/" + id, { method: "POST" })
      .then((response) => response.json())
      .then((data) => {
        if (data.success) {
          showSuccess("Đã xóa!", data.message);
          location.reload();
        }
      });
  }
});
```

### 7. Toast Notification (Góc màn hình)

```javascript
showToast("success", "Lưu thành công!");
// Types: success, error, warning, info
```

### 8. Loading Spinner

```javascript
// Show loading
showLoading("Đang xử lý...");

// Hide loading after operation
fetch("/api/data")
  .then((response) => response.json())
  .then((data) => {
    hideLoading();
    showSuccess("Hoàn thành!", "Dữ liệu đã được tải");
  });
```

### 9. Input Form

```javascript
showInputForm("Nhập mã giảm giá", "Vui lòng nhập mã của bạn", "text").then(
  (result) => {
    if (result.isConfirmed && result.value) {
      console.log("User entered:", result.value);
    }
  }
);
```

### 10. Custom HTML Content

```javascript
showCustomHTML(
  "Chi tiết sản phẩm",
  '<div class="text-start"><p><strong>Tên:</strong> Product ABC</p><p><strong>Giá:</strong> 100,000đ</p></div>'
);
```

### 11. Progress Bar

```javascript
let progress = 0;
showProgress("Đang tải...", progress);

// Update progress
const interval = setInterval(() => {
  progress += 10;
  updateProgress(progress);

  if (progress >= 100) {
    clearInterval(interval);
    hideLoading();
    showSuccess("Hoàn thành!", "Tải lên thành công");
  }
}, 500);
```

## Customization

Tất cả thông báo đã được tùy chỉnh với màu sắc Bootstrap theme tại:

- `wwwroot/css/sweetalert-custom.css`

Helper functions tại:

- `wwwroot/js/sweetalert-helper.js`

Partial view tự động hiển thị:

- `Views/Shared/_SweetAlertNotifications.cshtml` (Client)
- `Areas/Admin/Views/Shared/_SweetAlertNotifications.cshtml` (Admin)

## Best Practices

1. **Luôn sử dụng TempData** cho redirect scenarios
2. **Sử dụng JavaScript helpers** cho client-side operations
3. **Message ngắn gọn, rõ ràng** - dễ hiểu cho người dùng
4. **Consistent naming** - dùng SuccessMessage/ErrorMessage/WarningMessage/InfoMessage
5. **Test notifications** sau mỗi action quan trọng

## Ví Dụ Hoàn Chỉnh

### Controller Action với Notification

```csharp
[HttpPost]
[AdminOnly]
public async Task<IActionResult> Create(CouponRequestDTO model)
{
    if (!ModelState.IsValid)
    {
        TempData["ErrorMessage"] = "Vui lòng kiểm tra lại thông tin nhập";
        return View(model);
    }

    try
    {
        var result = await _couponService.CreateCouponAsync(model);

        if (result.Success)
        {
            TempData["SuccessMessage"] = "Tạo mã giảm giá thành công!";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result.Message;
        return View(model);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating coupon");
        TempData["ErrorMessage"] = "Có lỗi khi tạo mã giảm giá. Vui lòng thử lại!";
        return View(model);
    }
}
```

### View với JavaScript Confirmation

```html
<button
  type="button"
  class="btn btn-danger"
  onclick="deleteCoupon(@coupon.CouponId)"
>
  <i class="fas fa-trash"></i> Xóa
</button>

<script>
  function deleteCoupon(couponId) {
    showDeleteConfirm("Bạn có chắc chắn muốn xóa mã giảm giá này?").then(
      (result) => {
        if (result.isConfirmed) {
          fetch(`/Admin/Coupon/Delete/${couponId}`, {
            method: "POST",
            headers: {
              "Content-Type": "application/json",
              RequestVerificationToken: document.querySelector(
                '[name="__RequestVerificationToken"]'
              ).value,
            },
          })
            .then((response) => response.json())
            .then((data) => {
              if (data.success) {
                showSuccess("Đã xóa!", data.message).then(() =>
                  location.reload()
                );
              } else {
                showError("Lỗi!", data.message);
              }
            })
            .catch((error) => {
              showError("Lỗi!", "Có lỗi khi xóa mã giảm giá");
            });
        }
      }
    );
  }
</script>
```

## Kết Luận

SweetAlert2 đã được tích hợp hoàn chỉnh và sẵn sàng sử dụng. Chỉ cần set TempData trong controller là thông báo sẽ tự động hiển thị đẹp mắt như project hiến máu! 🎉
