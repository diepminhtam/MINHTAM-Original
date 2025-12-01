# Deployment - MINHTAM Original

Hướng dẫn nhanh để deploy ứng dụng MINHTAM Original lên môi trường production (IIS hoặc Docker). Bao gồm các bước cấu hình, bảo mật, và tips để vận hành.

1. Chuẩn bị môi trường

- Windows Server với IIS (hoặc Linux server với reverse proxy như Nginx)
- .NET 8.0 Hosting Bundle (nếu dùng IIS)
- SQL Server (production) hoặc Managed DB
- Storage cho uploads (local `wwwroot/uploads` hoặc Azure Blob/ S3)

2. Cấu hình appsettings

- Tạo `appsettings.Production.json` chứa:

  - `ConnectionStrings:DefaultConnection` trỏ tới production DB
  - `EmailSettings` (SMTP) secure
  - `Payment` config (VNPay/MoMo) - lấy từ secrets/store env variables
  - `Logging` level (Information or Warning)

- Không commit secrets vào repo. Dùng environment variables hoặc secret manager.

3. Migrations & DB

- Trước khi deploy, build và chạy migrations:

```powershell
# Trên máy deploy (PowerShell)
dotnet ef database update --no-build
```

- Hoặc generate SQL script và chạy qua DBA:

```powershell
dotnet ef migrations script -o migration.sql
# Gửi file migration.sql cho DBA hoặc chạy với sqlcmd
```

4. Publish ứng dụng

- Publish release build:

```powershell
dotnet publish -c Release -o C:\publish\MINHTAM.Web
```

- Trên IIS: Tạo site pointing tới folder `C:\publish\MINHTAM.Web`, cấu hình binding (HTTPS), app pool chạy `No Managed Code` và identity có quyền đọc/ghi nếu cần upload.

5. HTTPS & Certificates

- Bắt buộc dùng HTTPS. Cài CA-signed certificate (Let's Encrypt / commercial CA).
- Nếu dùng reverse proxy (Nginx), terminate TLS tại proxy.

6. File uploads

- Nếu dùng local `wwwroot/uploads`, đảm bảo folder có quota và backup policy.
- Khuyến nghị: dùng cloud storage (Azure Blob, AWS S3) cho production để dễ scale.

7. Background jobs & scheduled tasks

- Nếu có job seed/cleanup/report generation, dùng `Hangfire` hoặc Windows Task Scheduler / cron to run background tasks.

8. Logging & Monitoring

- Kết nối logging vào centralized system (Seq, ELK, Application Insights)
- Thiết lập healthchecks endpoint (`/health`) và giám sát bằng uptime checker

9. CI/CD

- Sử dụng GitHub Actions / Azure DevOps để:
  - Build, run tests
  - Publish artifacts
  - Deploy to target server (via web-deploy / ssh / docker)

10. Rollback plan

- Giữ migration scripts versioned
- Có snapshot/backup DB trước khi apply migration
- Triển khai theo blue/green hoặc canary khi có traffic lớn

Kiểm tra sau deploy

- Migrate ok (tables & seed)
- File upload works
- Email sending works (test SMTP)
- Payment gateways sandbox → production test
- Monitor logs for 24-48h

Phiên bản: 1.0.0
Last Updated: November 27, 2025
