# Hướng dẫn sử dụng SweetAlert2 trong MINHTAM Fashion

## Tổng quan

Project đã được tích hợp **SweetAlert2** để hiển thị thông báo đẹp mắt và chuyên nghiệp.

## Cài đặt

SweetAlert2 đã được tích hợp vào cả 2 layout:

- ✅ **Client Layout**: `Views/Shared/_Layout.cshtml`
- ✅ **Admin Layout**: `Areas/Admin/Views/Shared/_Layout.cshtml`

### Files đã thêm:

1. **JavaScript Helper**: `wwwroot/js/sweetalert-helper.js`
2. **Custom CSS**: `wwwroot/css/sweetalert-custom.css`
3. **Partial View**:
   - `Views/Shared/_SweetAlertNotifications.cshtml`
   - `Areas/Admin/Views/Shared/_SweetAlertNotifications.cshtml`

## Cách sử dụng

### 1. Sử dụng TempData (Khuyến nghị)

Trong Controller, set TempData và notification sẽ tự động hiển thị:

```csharp
// Thông báo thành công
TempData["SuccessMessage"] = "Đăng nhập thành công!";
// hoặc
TempData["Success"] = "Sản phẩm đã được thêm vào giỏ hàng!";

// Thông báo lỗi
TempData["ErrorMessage"] = "Đăng nhập thất bại!";
// hoặc
TempData["Error"] = "Email hoặc mật khẩu không đúng!";

// Thông báo cảnh báo
TempData["WarningMessage"] = "Sản phẩm sắp hết hàng!";
// hoặc
TempData["Warning"] = "Vui lòng xác nhận email của bạn!";

// Thông báo thông tin
TempData["InfoMessage"] = "Đơn hàng đang được xử lý...";
// hoặc
TempData["Info"] = "Hệ thống sẽ bảo trì vào 2h sáng mai!";
```

### 2. Sử dụng JavaScript trực tiếp

#### Success Alert

```javascript
// Basic
showSuccess("Thành công!", "Dữ liệu đã được lưu!");

// Với timer tùy chỉnh (ms)
showSuccess("Xong!", "File đã được upload!", 5000);
```

#### Error Alert

```javascript
showError("Lỗi!", "Không thể kết nối đến server!");
```

#### Warning Alert

```javascript
showWarning("Cảnh báo!", "Mật khẩu của bạn quá yếu!");
```

#### Info Alert

```javascript
showInfo("Thông tin!", "Phiên bản mới đã có sẵn!");
```

#### Confirm Dialog (Hỏi xác nhận)

```javascript
showConfirm(
  "Xác nhận xóa?",
  "Bạn có chắc chắn muốn xóa sản phẩm này?",
  "Có, xóa đi!",
  "Hủy bỏ",
  "question"
).then((result) => {
  if (result.isConfirmed) {
    // User clicked "Có, xóa đi!"
    console.log("Confirmed!");
  }
});
```

#### Delete Confirm (Xóa với cảnh báo)

```javascript
showDeleteConfirm("sản phẩm này", "Dữ liệu đã xóa không thể khôi phục!").then(
  (result) => {
    if (result.isConfirmed) {
      // Thực hiện xóa
      fetch("/api/product/delete/" + id, { method: "DELETE" }).then(() => {
        showSuccess("Đã xóa!", "Sản phẩm đã được xóa thành công!");
      });
    }
  }
);
```

#### Toast Notification (góc màn hình)

```javascript
// Success toast
showToast("success", "Lưu thành công!", 3000, "top-end");

// Error toast
showToast("error", "Có lỗi xảy ra!", 3000, "top-end");

// Warning toast
showToast("warning", "Cảnh báo!", 3000, "bottom-start");

// Info toast
showToast("info", "Thông tin mới!", 3000, "top-start");
```

#### Loading Overlay

```javascript
// Hiển thị loading
showLoading("Đang xử lý...", "Vui lòng đợi...");

// Ẩn loading sau khi xong
setTimeout(() => {
  hideLoading();
  showSuccess("Hoàn tất!", "Dữ liệu đã được xử lý!");
}, 2000);
```

#### Input Form Dialog

```javascript
showInputForm(
  "Nhập tên danh mục",
  "Tên danh mục",
  "Ví dụ: Áo thun",
  "",
  "text"
).then((result) => {
  if (result.isConfirmed) {
    const categoryName = result.value;
    console.log("Category name:", categoryName);
  }
});
```

#### Progress Bar

```javascript
// Hiển thị progress
showProgress("Đang upload file...", "Vui lòng đợi...");

// Cập nhật progress
let progress = 0;
const interval = setInterval(() => {
  progress += 10;
  updateProgress(progress, `Đang xử lý... ${progress}%`);

  if (progress >= 100) {
    clearInterval(interval);
    hideLoading();
    showSuccess("Hoàn tất!", "File đã được upload thành công!");
  }
}, 500);
```

#### Custom HTML

```javascript
showCustomHTML(
  "Chi tiết sản phẩm",
  `
        <div class="text-start">
            <p><strong>Tên:</strong> Áo thun nam</p>
            <p><strong>Giá:</strong> 299,000đ</p>
            <p><strong>Số lượng:</strong> 50</p>
        </div>
    `,
  "info"
);
```

## Ví dụ thực tế

### 1. Login Controller

```csharp
[HttpPost]
public async Task<IActionResult> Login(LoginViewModel model)
{
    if (ModelState.IsValid)
    {
        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Đăng nhập thành công! Chào mừng bạn trở lại.";
            return RedirectToAction("Index", "Home");
        }
        else
        {
            TempData["ErrorMessage"] = "Email hoặc mật khẩu không đúng!";
        }
    }

    return View(model);
}
```

### 2. Product Delete (Ajax)

```javascript
function deleteProduct(productId) {
  showDeleteConfirm("sản phẩm này").then((result) => {
    if (result.isConfirmed) {
      showLoading("Đang xóa...", "Vui lòng đợi...");

      fetch(`/Admin/Product/Delete/${productId}`, {
        method: "DELETE",
        headers: {
          "Content-Type": "application/json",
        },
      })
        .then((response) => response.json())
        .then((data) => {
          hideLoading();
          if (data.success) {
            showSuccess("Đã xóa!", "Sản phẩm đã được xóa thành công!");
            // Reload table hoặc remove row
            location.reload();
          } else {
            showError("Lỗi!", data.message || "Không thể xóa sản phẩm!");
          }
        })
        .catch((error) => {
          hideLoading();
          showError("Lỗi!", "Có lỗi xảy ra khi xóa sản phẩm!");
        });
    }
  });
}
```

### 3. Form Submit

```javascript
document.getElementById("productForm").addEventListener("submit", function (e) {
  e.preventDefault();

  const formData = new FormData(this);
  showLoading("Đang lưu...", "Vui lòng đợi...");

  fetch("/Admin/Product/Create", {
    method: "POST",
    body: formData,
  })
    .then((response) => response.json())
    .then((data) => {
      hideLoading();
      if (data.success) {
        showSuccess("Thành công!", "Sản phẩm đã được thêm!").then(() => {
          window.location.href = "/Admin/Product";
        });
      } else {
        showError("Lỗi!", data.message || "Không thể thêm sản phẩm!");
      }
    })
    .catch((error) => {
      hideLoading();
      showError("Lỗi!", "Có lỗi xảy ra!");
    });
});
```

## Customization

### Thay đổi màu sắc

Edit file `wwwroot/css/sweetalert-custom.css`:

```css
/* Confirm button - Primary color */
.swal2-styled.swal2-confirm {
  background-color: #0d6efd !important;
}

/* Success icon color */
.swal2-icon.swal2-success {
  border-color: #198754 !important;
  color: #198754 !important;
}
```

### Thay đổi default config

Edit file `wwwroot/js/sweetalert-helper.js`:

```javascript
var defaultSwalConfig = {
  customClass: {
    confirmButton: "btn btn-primary me-2",
    cancelButton: "btn btn-secondary",
  },
  buttonsStyling: false,
  showCloseButton: true,
  allowOutsideClick: false, // Thay đổi thành true nếu muốn click outside để đóng
  allowEscapeKey: true,
};
```

## Best Practices

1. **Sử dụng TempData cho server-side notifications** (đăng nhập, đăng ký, CRUD)
2. **Sử dụng JavaScript cho client-side interactions** (delete confirm, ajax actions)
3. **Sử dụng Toast cho notifications nhỏ** (thêm vào giỏ hàng, wishlist)
4. **Sử dụng Loading cho long-running operations** (upload file, import data)
5. **Luôn có fallback error handling** trong catch blocks

## Tài liệu tham khảo

- SweetAlert2 Official: https://sweetalert2.github.io/
- Demo examples: https://sweetalert2.github.io/#examples
