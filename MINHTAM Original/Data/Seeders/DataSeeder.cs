using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Utilities;

namespace MINHTAM_Original.Data.Seeders
{
    public class DataSeeder
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            SeedRoles(modelBuilder);
            SeedUsers(modelBuilder);
            SeedCategories(modelBuilder);
            SeedBrands(modelBuilder);
            SeedSettings(modelBuilder);
            SeedProducts(modelBuilder);
            SeedProductVariants(modelBuilder);
            SeedCoupons(modelBuilder);
        }

        private static void SeedRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    RoleId = 1,
                    RoleName = "Admin",
                    Description = "Quản trị viên - Toàn quyền trên hệ thống",
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Role
                {
                    RoleId = 2,
                    RoleName = "Staff",
                    Description = "Nhân viên - Quản lý đơn hàng và sản phẩm",
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Role
                {
                    RoleId = 3,
                    RoleName = "Customer",
                    Description = "Khách hàng - Mua sắm và quản lý tài khoản",
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            );
        }

        private static void SeedUsers(ModelBuilder modelBuilder)
        {
            // Fixed BCrypt hashes - DO NOT CHANGE (will cause migration issues)
            // Admin@123 - Use this exact password to login
            var adminHash = "$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIbRVHT.fW";
            // Staff@123 - Use this exact password to login  
            var staffHash = "$2a$12$ef/jOxHV4YohQdY9.7jNu.eJ6fGMk6RQ4FJw6PfnCRKZcOGp5JK5u";

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Email = "admin@minhtam.com",
                    PasswordHash = adminHash,
                    FullName = "Administrator",
                    Phone = "0901234567",
                    Gender = "Male",
                    RoleId = 1,
                    IsActive = true,
                    EmailVerified = true,
                    LoyaltyPoints = 0,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new User
                {
                    UserId = 2,
                    Email = "staff@minhtam.com",
                    PasswordHash = staffHash,
                    FullName = "Staff User",
                    Phone = "0907654321",
                    Gender = "Female",
                    RoleId = 2,
                    IsActive = true,
                    EmailVerified = true,
                    LoyaltyPoints = 0,
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            );
        }

        private static void SeedCategories(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                // Main categories
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Áo Nam",
                    Slug = "ao-nam",
                    Description = "Các loại áo dành cho nam",
                    ParentCategoryId = null,
                    DisplayOrder = 1,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Quần Nam",
                    Slug = "quan-nam",
                    Description = "Các loại quần dành cho nam",
                    ParentCategoryId = null,
                    DisplayOrder = 2,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Category
                {
                    CategoryId = 3,
                    CategoryName = "Áo Nữ",
                    Slug = "ao-nu",
                    Description = "Các loại áo dành cho nữ",
                    ParentCategoryId = null,
                    DisplayOrder = 3,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Category
                {
                    CategoryId = 4,
                    CategoryName = "Quần Nữ",
                    Slug = "quan-nu",
                    Description = "Các loại quần dành cho nữ",
                    ParentCategoryId = null,
                    DisplayOrder = 4,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Category
                {
                    CategoryId = 5,
                    CategoryName = "Phụ Kiện",
                    Slug = "phu-kien",
                    Description = "Phụ kiện thời trang",
                    ParentCategoryId = null,
                    DisplayOrder = 5,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },

                // Sub categories - Áo Nam
                new Category
                {
                    CategoryId = 6,
                    CategoryName = "Áo Thun Nam",
                    Slug = "ao-thun-nam",
                    Description = "Áo thun basic, polo cho nam",
                    ParentCategoryId = 1,
                    DisplayOrder = 1,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Category
                {
                    CategoryId = 7,
                    CategoryName = "Áo Sơ Mi Nam",
                    Slug = "ao-so-mi-nam",
                    Description = "Áo sơ mi công sở, casual",
                    ParentCategoryId = 1,
                    DisplayOrder = 2,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Category
                {
                    CategoryId = 8,
                    CategoryName = "Áo Khoác Nam",
                    Slug = "ao-khoac-nam",
                    Description = "Áo khoác, jacket, hoodie",
                    ParentCategoryId = 1,
                    DisplayOrder = 3,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },

                // Sub categories - Quần Nam
                new Category
                {
                    CategoryId = 9,
                    CategoryName = "Quần Jean Nam",
                    Slug = "quan-jean-nam",
                    Description = "Quần jean các kiểu dáng",
                    ParentCategoryId = 2,
                    DisplayOrder = 1,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Category
                {
                    CategoryId = 10,
                    CategoryName = "Quần Kaki Nam",
                    Slug = "quan-kaki-nam",
                    Description = "Quần kaki công sở, casual",
                    ParentCategoryId = 2,
                    DisplayOrder = 2,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            );
        }

        private static void SeedBrands(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Brand>().HasData(
                new Brand
                {
                    BrandId = 1,
                    BrandName = "MINHTAM Original",
                    Slug = "minhtam-original",
                    Description = "Thương hiệu thời trang MINHTAM Original",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Brand
                {
                    BrandId = 2,
                    BrandName = "MINHTAM Premium",
                    Slug = "minhtam-premium",
                    Description = "Dòng sản phẩm cao cấp của MINHTAM",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Brand
                {
                    BrandId = 3,
                    BrandName = "MINHTAM Basic",
                    Slug = "minhtam-basic",
                    Description = "Dòng sản phẩm basic thiết yếu",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            );
        }

        private static void SeedSettings(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Setting>().HasData(
                new Setting
                {
                    SettingId = 1,
                    SettingKey = "SiteName",
                    SettingValue = "MINHTAM Original Fashion Store",
                    Description = "Tên website",
                    UpdatedDate = new DateTime(2024, 1, 1)
                },
                new Setting
                {
                    SettingId = 2,
                    SettingKey = "SiteEmail",
                    SettingValue = "contact@minhtam.com",
                    Description = "Email liên hệ",
                    UpdatedDate = new DateTime(2024, 1, 1)
                },
                new Setting
                {
                    SettingId = 3,
                    SettingKey = "SitePhone",
                    SettingValue = "0901234567",
                    Description = "Số điện thoại liên hệ",
                    UpdatedDate = new DateTime(2024, 1, 1)
                },
                new Setting
                {
                    SettingId = 4,
                    SettingKey = "ShippingFee",
                    SettingValue = "30000",
                    Description = "Phí vận chuyển mặc định (VNĐ)",
                    UpdatedDate = new DateTime(2024, 1, 1)
                },
                new Setting
                {
                    SettingId = 5,
                    SettingKey = "FreeShippingAmount",
                    SettingValue = "500000",
                    Description = "Miễn phí vận chuyển cho đơn từ (VNĐ)",
                    UpdatedDate = new DateTime(2024, 1, 1)
                },
                new Setting
                {
                    SettingId = 6,
                    SettingKey = "PointsPerAmount",
                    SettingValue = "10000",
                    Description = "Tích điểm: 1 điểm cho mỗi X VNĐ",
                    UpdatedDate = new DateTime(2024, 1, 1)
                },
                new Setting
                {
                    SettingId = 7,
                    SettingKey = "PointRedeemValue",
                    SettingValue = "1000",
                    Description = "Giá trị quy đổi 1 điểm (VNĐ)",
                    UpdatedDate = new DateTime(2024, 1, 1)
                }
            );
        }

        private static void SeedProducts(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    ProductName = "Áo Thun Basic Trắng",
                    Slug = "ao-thun-basic-trang",
                    SKU = "PRD001",
                    Description = "Áo thun basic chất liệu cotton 100%, form regular, phù hợp mặc hàng ngày",
                    ShortDescription = "Áo thun basic cotton 100%",
                    CategoryId = 6, // Áo Thun Nam
                    BrandId = 3, // MINHTAM Basic
                    BasePrice = 199000,
                    SalePrice = 149000,
                    CostPrice = 80000,
                    TotalStock = 0, // Will be calculated from variants
                    TotalSold = 0,
                    ViewCount = 0,
                    IsFeatured = true,
                    IsNew = true,
                    IsBestSeller = false,
                    IsActive = true,
                    MetaTitle = "Áo Thun Basic Trắng - MINHTAM Original",
                    MetaDescription = "Áo thun basic chất liệu cotton cao cấp, thiết kế đơn giản, dễ phối đồ",
                    CreatedDate = new DateTime(2024, 1, 15),
                    UpdatedDate = new DateTime(2024, 1, 15)
                },
                new Product
                {
                    ProductId = 2,
                    ProductName = "Áo Sơ Mi Oxford Xanh Navy",
                    Slug = "ao-so-mi-oxford-xanh-navy",
                    SKU = "PRD002",
                    Description = "Áo sơ mi Oxford cao cấp, vải mềm mại, thoáng mát, phù hợp đi làm và dạo phố",
                    ShortDescription = "Áo sơ mi Oxford cao cấp",
                    CategoryId = 7, // Áo Sơ Mi Nam
                    BrandId = 2, // MINHTAM Premium
                    BasePrice = 399000,
                    SalePrice = 299000,
                    CostPrice = 150000,
                    TotalStock = 0,
                    TotalSold = 0,
                    ViewCount = 0,
                    IsFeatured = true,
                    IsNew = false,
                    IsBestSeller = true,
                    IsActive = true,
                    MetaTitle = "Áo Sơ Mi Oxford Xanh Navy - MINHTAM Premium",
                    MetaDescription = "Áo sơ mi Oxford chất liệu cao cấp, thiết kế sang trọng cho phái mạnh",
                    CreatedDate = new DateTime(2024, 1, 10),
                    UpdatedDate = new DateTime(2024, 1, 10)
                },
                new Product
                {
                    ProductId = 3,
                    ProductName = "Quần Jean Slim Fit Xanh Đen",
                    Slug = "quan-jean-slim-fit-xanh-den",
                    SKU = "PRD003",
                    Description = "Quần jean slim fit co giãn nhẹ, form dáng ôm vừa vặn, tôn dáng",
                    ShortDescription = "Quần jean slim fit co giãn",
                    CategoryId = 9, // Quần Jean Nam
                    BrandId = 1, // MINHTAM Original
                    BasePrice = 499000,
                    SalePrice = 399000,
                    CostPrice = 200000,
                    TotalStock = 0,
                    TotalSold = 0,
                    ViewCount = 0,
                    IsFeatured = false,
                    IsNew = false,
                    IsBestSeller = true,
                    IsActive = true,
                    MetaTitle = "Quần Jean Slim Fit Xanh Đen - MINHTAM Original",
                    MetaDescription = "Quần jean slim fit co giãn, form đẹp, phù hợp mọi vóc dáng",
                    CreatedDate = new DateTime(2024, 1, 5),
                    UpdatedDate = new DateTime(2024, 1, 5)
                },
                new Product
                {
                    ProductId = 4,
                    ProductName = "Áo Khoác Hoodie Đen",
                    Slug = "ao-khoac-hoodie-den",
                    SKU = "PRD004",
                    Description = "Áo khoác hoodie chất nỉ bông ấm áp, phong cách streetwear hiện đại",
                    ShortDescription = "Áo hoodie nỉ bông ấm áp",
                    CategoryId = 8, // Áo Khoác Nam
                    BrandId = 1, // MINHTAM Original
                    BasePrice = 599000,
                    SalePrice = 499000,
                    CostPrice = 250000,
                    TotalStock = 0,
                    TotalSold = 0,
                    ViewCount = 0,
                    IsFeatured = true,
                    IsNew = true,
                    IsBestSeller = true,
                    IsActive = true,
                    MetaTitle = "Áo Khoác Hoodie Đen - MINHTAM Original",
                    MetaDescription = "Áo hoodie nỉ bông cao cấp, thiết kế trẻ trung, năng động",
                    CreatedDate = new DateTime(2024, 1, 20),
                    UpdatedDate = new DateTime(2024, 1, 20)
                },
                new Product
                {
                    ProductId = 5,
                    ProductName = "Quần Kaki Slim Fit Beige",
                    Slug = "quan-kaki-slim-fit-beige",
                    SKU = "PRD005",
                    Description = "Quần kaki slim fit chất liệu cao cấp, phù hợp đi làm và đi chơi",
                    ShortDescription = "Quần kaki slim fit công sở",
                    CategoryId = 10, // Quần Kaki Nam
                    BrandId = 2, // MINHTAM Premium
                    BasePrice = 449000,
                    SalePrice = 349000,
                    CostPrice = 180000,
                    TotalStock = 0,
                    TotalSold = 0,
                    ViewCount = 0,
                    IsFeatured = false,
                    IsNew = true,
                    IsBestSeller = false,
                    IsActive = true,
                    MetaTitle = "Quần Kaki Slim Fit Beige - MINHTAM Premium",
                    MetaDescription = "Quần kaki cao cấp, form slim fit thanh lịch cho phái mạnh",
                    CreatedDate = new DateTime(2024, 1, 18),
                    UpdatedDate = new DateTime(2024, 1, 18)
                }
            );
        }

        private static void SeedProductVariants(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductVariant>().HasData(
                // Variants for Product 1: Áo Thun Basic Trắng
                new ProductVariant
                {
                    VariantId = 1,
                    ProductId = 1,
                    SKU = "PRD001-M-WHITE",
                    Size = "M",
                    Color = "Trắng",
                    ColorCode = "#FFFFFF",
                    Stock = 25,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 15)
                },
                new ProductVariant
                {
                    VariantId = 2,
                    ProductId = 1,
                    SKU = "PRD001-L-WHITE",
                    Size = "L",
                    Color = "Trắng",
                    ColorCode = "#FFFFFF",
                    Stock = 30,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 15)
                },
                new ProductVariant
                {
                    VariantId = 3,
                    ProductId = 1,
                    SKU = "PRD001-XL-WHITE",
                    Size = "XL",
                    Color = "Trắng",
                    ColorCode = "#FFFFFF",
                    Stock = 20,
                    AdditionalPrice = 10000,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 15)
                },

                // Variants for Product 2: Áo Sơ Mi Oxford
                new ProductVariant
                {
                    VariantId = 4,
                    ProductId = 2,
                    SKU = "PRD002-M-NAVY",
                    Size = "M",
                    Color = "Xanh Navy",
                    ColorCode = "#001F3F",
                    Stock = 18,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 10)
                },
                new ProductVariant
                {
                    VariantId = 5,
                    ProductId = 2,
                    SKU = "PRD002-L-NAVY",
                    Size = "L",
                    Color = "Xanh Navy",
                    ColorCode = "#001F3F",
                    Stock = 22,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 10)
                },
                new ProductVariant
                {
                    VariantId = 6,
                    ProductId = 2,
                    SKU = "PRD002-XL-NAVY",
                    Size = "XL",
                    Color = "Xanh Navy",
                    ColorCode = "#001F3F",
                    Stock = 15,
                    AdditionalPrice = 20000,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 10)
                },

                // Variants for Product 3: Quần Jean Slim Fit
                new ProductVariant
                {
                    VariantId = 7,
                    ProductId = 3,
                    SKU = "PRD003-29-DARKBLUE",
                    Size = "29",
                    Color = "Xanh Đen",
                    ColorCode = "#0A1929",
                    Stock = 12,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 5)
                },
                new ProductVariant
                {
                    VariantId = 8,
                    ProductId = 3,
                    SKU = "PRD003-30-DARKBLUE",
                    Size = "30",
                    Color = "Xanh Đen",
                    ColorCode = "#0A1929",
                    Stock = 16,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 5)
                },
                new ProductVariant
                {
                    VariantId = 9,
                    ProductId = 3,
                    SKU = "PRD003-31-DARKBLUE",
                    Size = "31",
                    Color = "Xanh Đen",
                    ColorCode = "#0A1929",
                    Stock = 14,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 5)
                },
                new ProductVariant
                {
                    VariantId = 10,
                    ProductId = 3,
                    SKU = "PRD003-32-DARKBLUE",
                    Size = "32",
                    Color = "Xanh Đen",
                    ColorCode = "#0A1929",
                    Stock = 18,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 5)
                },

                // Variants for Product 4: Áo Khoác Hoodie
                new ProductVariant
                {
                    VariantId = 11,
                    ProductId = 4,
                    SKU = "PRD004-M-BLACK",
                    Size = "M",
                    Color = "Đen",
                    ColorCode = "#000000",
                    Stock = 20,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 20)
                },
                new ProductVariant
                {
                    VariantId = 12,
                    ProductId = 4,
                    SKU = "PRD004-L-BLACK",
                    Size = "L",
                    Color = "Đen",
                    ColorCode = "#000000",
                    Stock = 25,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 20)
                },
                new ProductVariant
                {
                    VariantId = 13,
                    ProductId = 4,
                    SKU = "PRD004-XL-BLACK",
                    Size = "XL",
                    Color = "Đen",
                    ColorCode = "#000000",
                    Stock = 15,
                    AdditionalPrice = 20000,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 20)
                },

                // Variants for Product 5: Quần Kaki Slim Fit
                new ProductVariant
                {
                    VariantId = 14,
                    ProductId = 5,
                    SKU = "PRD005-29-BEIGE",
                    Size = "29",
                    Color = "Beige",
                    ColorCode = "#F5F5DC",
                    Stock = 10,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 18)
                },
                new ProductVariant
                {
                    VariantId = 15,
                    ProductId = 5,
                    SKU = "PRD005-30-BEIGE",
                    Size = "30",
                    Color = "Beige",
                    ColorCode = "#F5F5DC",
                    Stock = 14,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 18)
                },
                new ProductVariant
                {
                    VariantId = 16,
                    ProductId = 5,
                    SKU = "PRD005-31-BEIGE",
                    Size = "31",
                    Color = "Beige",
                    ColorCode = "#F5F5DC",
                    Stock = 12,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 18)
                },
                new ProductVariant
                {
                    VariantId = 17,
                    ProductId = 5,
                    SKU = "PRD005-32-BEIGE",
                    Size = "32",
                    Color = "Beige",
                    ColorCode = "#F5F5DC",
                    Stock = 16,
                    AdditionalPrice = 0,
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 18)
                }
            );
        }

        private static void SeedCoupons(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Coupon>().HasData(
                new Coupon
                {
                    CouponId = 1,
                    CouponCode = "WELCOME2024",
                    Description = "Mã giảm giá chào mừng khách hàng mới - Giảm 50,000đ",
                    DiscountType = "FixedAmount",
                    DiscountValue = 50000,
                    MinOrderAmount = 300000,
                    MaxDiscountAmount = null,
                    UsageLimit = 100,
                    UsedCount = 12,
                    StartDate = new DateTime(2024, 1, 1),
                    EndDate = new DateTime(2024, 12, 31),
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Coupon
                {
                    CouponId = 2,
                    CouponCode = "FREESHIP50K",
                    Description = "Miễn phí vận chuyển cho đơn từ 500k",
                    DiscountType = "FreeShipping",
                    DiscountValue = 0,
                    MinOrderAmount = 500000,
                    MaxDiscountAmount = null,
                    UsageLimit = null, // Unlimited
                    UsedCount = 45,
                    StartDate = new DateTime(2024, 1, 1),
                    EndDate = new DateTime(2024, 12, 31),
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Coupon
                {
                    CouponId = 3,
                    CouponCode = "SALE20",
                    Description = "Giảm 20% tối đa 100k cho tất cả sản phẩm",
                    DiscountType = "Percentage",
                    DiscountValue = 20,
                    MinOrderAmount = 200000,
                    MaxDiscountAmount = 100000,
                    UsageLimit = 200,
                    UsedCount = 67,
                    StartDate = new DateTime(2024, 1, 1),
                    EndDate = new DateTime(2024, 6, 30),
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Coupon
                {
                    CouponId = 4,
                    CouponCode = "SUMMER2024",
                    Description = "Mã hè 2024 - Giảm 15% tối đa 150k",
                    DiscountType = "Percentage",
                    DiscountValue = 15,
                    MinOrderAmount = 500000,
                    MaxDiscountAmount = 150000,
                    UsageLimit = 150,
                    UsedCount = 28,
                    StartDate = new DateTime(2024, 6, 1),
                    EndDate = new DateTime(2024, 8, 31),
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 5, 15)
                }
            );
        }
    }
}

