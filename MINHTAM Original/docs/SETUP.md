# Hướng dẫn cài đặt - MINHTAM Original Fashion Store

Tài liệu này hướng dẫn chi tiết cách cài đặt và chạy dự án trên môi trường local development.

---

## Yêu cầu hệ thống

### Phần mềm bắt buộc

1. **.NET SDK 8.0 hoặc cao hơn**

   - Download: https://dotnet.microsoft.com/download
   - Kiểm tra phiên bản: `dotnet --version`

2. **SQL Server 2019 hoặc cao hơn**

   - SQL Server Express (miễn phí): https://www.microsoft.com/sql-server/sql-server-downloads
   - Hoặc SQL Server Developer Edition
   - SQL Server Management Studio (SSMS) - khuyến nghị

3. **Visual Studio 2022 hoặc VS Code**

   - Visual Studio 2022 Community (khuyến nghị cho Windows)
   - Visual Studio Code với C# extension

4. **Git** (optional nhưng khuyến nghị)
   - Download: https://git-scm.com/downloads

### Phần mềm tùy chọn

- **Node.js** (nếu sử dụng npm packages cho frontend)
- **Postman** (để test API)
- **Docker Desktop** (nếu muốn chạy SQL Server trong container)

---

## Các bước cài đặt

### Bước 1: Clone hoặc Download source code

#### Sử dụng Git:

```bash
git clone https://github.com/your-repo/minhtam-original.git
cd minhtam-original
```

#### Hoặc Download ZIP:

- Download ZIP từ GitHub
- Giải nén vào thư mục làm việc
- Mở Command Prompt/PowerShell tại thư mục đó

---

### Bước 2: Cài đặt SQL Server

#### Windows - SQL Server Express:

1. Download SQL Server Express từ Microsoft
2. Chạy installer
3. Chọn "Basic" installation
4. Sau khi cài đặt, lưu lại **Server name** (thường là `localhost\SQLEXPRESS`)

#### Kiểm tra SQL Server đang chạy:

```powershell
# Mở Services (services.msc)
# Tìm "SQL Server (SQLEXPRESS)" - đảm bảo Status = Running
```

#### Tạo Database:

**Cách 1: Sử dụng SSMS**

```sql
-- Mở SQL Server Management Studio
-- Connect tới localhost\SQLEXPRESS
-- Tạo database mới:

CREATE DATABASE MinhTamFashion;
GO
```

**Cách 2: Sử dụng Command Line**

```bash
sqlcmd -S localhost\SQLEXPRESS -Q "CREATE DATABASE MinhTamFashion"
```

---

### Bước 3: Cấu hình Connection String

Mở file `appsettings.json` hoặc `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=YOUR_SERVER_NAME;Initial Catalog=MinhTamFashion;Integrated Security=True;Trust Server Certificate=True;MultipleActiveResultSets=True"
  }
}
```

**Thay đổi `YOUR_SERVER_NAME`:**

- **SQL Server Express trên Windows:**

  ```
  localhost\SQLEXPRESS
  ```

  hoặc

  ```
  .\SQLEXPRESS
  ```

- **SQL Server với tên máy:**

  ```
  DESKTOP-ABC123\SQLEXPRESS
  ```

- **SQL Server không dùng Windows Authentication:**
  ```json
  "DefaultConnection": "Data Source=localhost;Initial Catalog=MinhTamFashion;User ID=sa;Password=YourPassword;Trust Server Certificate=True"
  ```

**Các tham số quan trọng:**

- `Data Source`: Tên SQL Server instance
- `Initial Catalog`: Tên database (MinhTamFashion)
- `Integrated Security=True`: Dùng Windows Authentication
- `User ID` và `Password`: Dùng khi không dùng Windows Auth
- `Trust Server Certificate=True`: Tin tưởng SSL certificate của server
- `MultipleActiveResultSets=True`: Cho phép nhiều query cùng lúc

---

### Bước 4: Restore NuGet Packages

Mở terminal tại thư mục project:

```bash
dotnet restore
```

**Các packages chính sẽ được cài:**

- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.AspNetCore.Authentication.Cookies
- AutoMapper.Extensions.Microsoft.DependencyInjection
- Newtonsoft.Json
- BCrypt.Net-Next (cho mã hóa mật khẩu)
- SixLabors.ImageSharp (xử lý ảnh)

---

### Bước 5: Tạo Database Schema bằng Entity Framework Migrations

#### A. Tạo Migration đầu tiên:

```bash
dotnet ef migrations add InitialCreate
```

**Lưu ý:** Nếu gặp lỗi `dotnet ef not found`, cài đặt tool:

```bash
dotnet tool install --global dotnet-ef
```

#### B. Áp dụng Migration vào Database:

```bash
dotnet ef database update
```

Lệnh này sẽ:

- Tạo tất cả các bảng trong database
- Thiết lập relationships, indexes, constraints
- Chạy các Configurations đã định nghĩa

#### C. Kiểm tra Database:

Mở SSMS và kiểm tra database `MinhTamFashion`:

- Bảng `Users`, `Products`, `Categories`, `Orders`... đã được tạo
- Bảng `__EFMigrationsHistory` lưu lịch sử migrations

---

### Bước 6: Seed dữ liệu mẫu (Optional)

Có 2 cách để seed dữ liệu:

#### Cách 1: Tự động seed khi chạy app

Uncomment code trong `Program.cs`:

```csharp
// Sau khi build app
var app = builder.Build();

// Uncomment phần này:
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
    context.SeedData(); // Method seed dữ liệu mẫu
}
```

#### Cách 2: Chạy SQL Script

Tạo file `SeedData.sql` với nội dung:

```sql
-- Seed Roles
INSERT INTO Roles (RoleName, Description) VALUES
('Admin', 'Quản trị viên hệ thống'),
('Staff', 'Nhân viên bán hàng'),
('Customer', 'Khách hàng');

-- Seed Admin Account (password: Admin@123)
INSERT INTO Users (Username, Email, PasswordHash, FullName, RoleId, IsActive, EmailVerified) VALUES
('admin', 'admin@minhtam.com', '$2a$11$hashed_password_here', 'Administrator', 1, 1, 1);

-- Seed Categories
INSERT INTO Categories (CategoryName, Slug, ParentCategoryId, DisplayOrder, IsActive) VALUES
('Áo', 'ao', NULL, 1, 1),
('Quần', 'quan', NULL, 2, 1),
('Phụ kiện', 'phu-kien', NULL, 3, 1);

-- Seed Brands
INSERT INTO Brands (BrandName, Slug, IsActive) VALUES
('Nike', 'nike', 1),
('Adidas', 'adidas', 1),
('Zara', 'zara', 1);

-- Seed Settings
INSERT INTO Settings (SettingKey, SettingValue, Description) VALUES
('SiteName', 'MINHTAM Original', 'Tên website'),
('SiteEmail', 'support@minhtam.com', 'Email liên hệ'),
('SitePhone', '0123456789', 'Số điện thoại'),
('FreeShipAmount', '500000', 'Miễn phí ship từ 500k'),
('DefaultShippingFee', '30000', 'Phí ship mặc định 30k'),
('PointsPerAmount', '10000', 'Cứ 10k được 1 điểm'),
('PointRedeemValue', '1000', 'Giá trị quy đổi 1 điểm (VNĐ)');
```

Chạy trong SSMS hoặc:

```bash
sqlcmd -S localhost\SQLEXPRESS -d MinhTamFashion -i SeedData.sql
```

---

### Bước 7: Cấu hình Email (Optional)

Nếu muốn sử dụng tính năng gửi email, cấu hình trong `appsettings.json`:

```json
{
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "FromEmail": "your-email@gmail.com",
    "FromName": "MINHTAM Original",
    "EnableSsl": true
  }
}
```

**Lưu ý với Gmail:**

- Cần bật "2-Step Verification"
- Tạo "App Password" thay vì dùng mật khẩu thường
- Link: https://myaccount.google.com/apppasswords

---

### Bước 8: Build và Run Project

#### Sử dụng Visual Studio:

1. Mở file `.sln` trong Visual Studio
2. Chọn project startup (nếu có nhiều project)
3. Nhấn F5 hoặc click "Run" (IIS Express hoặc Kestrel)
4. Browser sẽ tự động mở tại `https://localhost:7001`

#### Sử dụng Command Line:

```bash
# Build project
dotnet build

# Run project
dotnet run
```

Hoặc run với môi trường cụ thể:

```bash
# Development mode
dotnet run --environment Development

# Production mode
dotnet run --environment Production
```

#### Sử dụng VS Code:

1. Mở thư mục project trong VS Code
2. Nhấn F5 hoặc chọn "Run > Start Debugging"
3. Chọn ".NET Core" nếu được hỏi
4. Browser sẽ mở tại địa chỉ được cấu hình

---

### Bước 9: Kiểm tra ứng dụng

#### Trang chủ:

```
https://localhost:7001/
http://localhost:5000/
```

#### Đăng nhập Admin:

```
URL: https://localhost:7001/account/login
Email: admin@minhtam.com
Password: Admin@123
```

#### Test các chức năng:

- [ ] Xem danh sách sản phẩm
- [ ] Thêm sản phẩm vào giỏ hàng
- [ ] Tạo đơn hàng
- [ ] Đăng nhập/Đăng xuất
- [ ] Vào trang admin (nếu là admin)

---

## Troubleshooting - Xử lý lỗi thường gặp

### Lỗi 1: Cannot connect to SQL Server

**Triệu chứng:**

```
A network-related or instance-specific error occurred while establishing a connection to SQL Server
```

**Giải pháp:**

1. Kiểm tra SQL Server đang chạy:

   ```
   services.msc → SQL Server (SQLEXPRESS) → Start
   ```

2. Kiểm tra tên server:

   ```powershell
   sqlcmd -L
   # Liệt kê tất cả SQL Server instances
   ```

3. Enable TCP/IP protocol:

   - Mở SQL Server Configuration Manager
   - SQL Server Network Configuration → Protocols for SQLEXPRESS
   - Enable "TCP/IP"
   - Restart SQL Server service

4. Kiểm tra firewall:
   ```
   Control Panel → Windows Firewall → Allow an app
   Tìm và allow "SQL Server"
   ```

---

### Lỗi 2: Login failed for user

**Triệu chứng:**

```
Login failed for user 'NT AUTHORITY\SYSTEM'
```

**Giải pháp:**

1. Nếu dùng Windows Authentication:

   ```json
   "DefaultConnection": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=MinhTamFashion;Integrated Security=True;Trust Server Certificate=True"
   ```

2. Nếu dùng SQL Authentication:
   - Enable SQL Server Authentication trong SSMS
   - Tạo user mới hoặc dùng 'sa'
   ```json
   "DefaultConnection": "Data Source=localhost;Initial Catalog=MinhTamFashion;User ID=sa;Password=YourPassword;Trust Server Certificate=True"
   ```

---

### Lỗi 3: Database does not exist

**Triệu chứng:**

```
Cannot open database "MinhTamFashion" requested by the login
```

**Giải pháp:**

```bash
# Tạo database trước khi chạy migrations
sqlcmd -S localhost\SQLEXPRESS -Q "CREATE DATABASE MinhTamFashion"

# Hoặc chạy lại migrations
dotnet ef database update
```

---

### Lỗi 4: The term 'dotnet-ef' is not recognized

**Giải pháp:**

```bash
# Cài đặt EF Core tools globally
dotnet tool install --global dotnet-ef

# Hoặc update nếu đã cài
dotnet tool update --global dotnet-ef

# Verify
dotnet ef --version
```

---

### Lỗi 5: Port already in use

**Triệu chứng:**

```
Unable to bind to https://localhost:7001 on the IPv4 loopback interface: 'Address already in use'
```

**Giải pháp:**

1. Thay đổi port trong `Properties/launchSettings.json`:

```json
{
  "profiles": {
    "https": {
      "applicationUrl": "https://localhost:7002;http://localhost:5001"
    }
  }
}
```

2. Hoặc kill process đang dùng port:

```powershell
# Tìm process
netstat -ano | findstr :7001

# Kill process (thay PID bằng số tìm được)
taskkill /PID [PID] /F
```

---

### Lỗi 6: Unable to track entity

**Triệu chứng:**

```
The instance of entity type cannot be tracked because another instance with the same key value is already being tracked
```

**Giải pháp:**
Sử dụng `AsNoTracking()` khi query read-only:

```csharp
var products = await _context.Products
    .AsNoTracking()
    .ToListAsync();
```

---

## Cấu hình nâng cao

### Chạy môi trường Development

Tạo file `appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  },
  "DetailedErrors": true,
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=MinhTamFashion_Dev;Integrated Security=True;Trust Server Certificate=True"
  }
}
```

Set environment variable:

```bash
# Windows PowerShell
$env:ASPNETCORE_ENVIRONMENT = "Development"

# Windows CMD
set ASPNETCORE_ENVIRONMENT=Development

# Linux/Mac
export ASPNETCORE_ENVIRONMENT=Development
```

---

### Enable HTTPS Development Certificate

```bash
# Trust development certificate
dotnet dev-certs https --trust

# Clean and regenerate
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

---

### Cấu hình CORS (nếu có frontend riêng)

Trong `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Sau khi build app
app.UseCors("AllowFrontend");
```

---

### Hot Reload

Enable hot reload để tự động refresh khi sửa code:

```bash
dotnet watch run
```

Hoặc trong Visual Studio: Tools → Options → Debugging → .NET/C++ Hot Reload

---

## Kiểm tra logs

### Console logs:

Logs hiển thị trực tiếp trong terminal khi chạy `dotnet run`

### File logs:

Nếu cấu hình file logging trong `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    },
    "File": {
      "Path": "Logs/app-.log",
      "RollingInterval": "Day"
    }
  }
}
```

Logs sẽ lưu trong thư mục `Logs/`

---

## Database Management

### Xem tất cả migrations:

```bash
dotnet ef migrations list
```

### Xóa migration cuối:

```bash
dotnet ef migrations remove
```

### Rollback về migration cụ thể:

```bash
dotnet ef database update [MigrationName]
```

### Xóa database và tạo lại:

```bash
dotnet ef database drop
dotnet ef database update
```

### Generate SQL script từ migrations:

```bash
dotnet ef migrations script -o migration.sql
```

---

## Tài khoản mẫu sau khi seed

| Email             | Password     | Role     |
| ----------------- | ------------ | -------- |
| admin@minhtam.com | Admin@123    | Admin    |
| staff@minhtam.com | Staff@123    | Staff    |
| customer@test.com | Customer@123 | Customer |

---

## Next Steps

Sau khi cài đặt thành công:

1. Đọc [PROJECT_ARCHITECTURE.md](PROJECT_ARCHITECTURE.md) để hiểu cấu trúc dự án
2. Đọc [DATABASE.md](DATABASE.md) để hiểu schema database
3. Đọc [API_DOCUMENTATION.md](API_DOCUMENTATION.md) để biết các endpoints
4. Bắt đầu phát triển features mới

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025
