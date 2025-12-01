using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MINHTAM_Original.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderStatusHistoryKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrderStatusHistories",
                columns: table => new
                {
                    HistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    OldStatus = table.Column<int>(type: "int", nullable: false),
                    NewStatus = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderStatusHistories", x => x.HistoryId);
                    table.ForeignKey(
                        name: "FK_OrderStatusHistories_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderStatusHistories_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Coupons",
                columns: new[] { "CouponId", "CouponCode", "CreatedDate", "Description", "DiscountType", "DiscountValue", "EndDate", "IsActive", "MaxDiscountAmount", "MinOrderAmount", "StartDate", "UsageLimit", "UsedCount" },
                values: new object[,]
                {
                    { 1, "WELCOME2024", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mã giảm giá chào mừng khách hàng mới - Giảm 50,000đ", "FixedAmount", 50000m, new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, 300000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 100, 12 },
                    { 2, "FREESHIP50K", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miễn phí vận chuyển cho đơn từ 500k", "FreeShipping", 0m, new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, 500000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 45 },
                    { 3, "SALE20", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Giảm 20% tối đa 100k cho tất cả sản phẩm", "Percentage", 20m, new DateTime(2024, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 100000m, 200000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 200, 67 },
                    { 4, "SUMMER2024", new DateTime(2024, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mã hè 2024 - Giảm 15% tối đa 150k", "Percentage", 15m, new DateTime(2024, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 150000m, 500000m, new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 150, 28 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "BasePrice", "BrandId", "CategoryId", "CostPrice", "CreatedDate", "Description", "IsActive", "IsBestSeller", "IsFeatured", "IsNew", "MetaDescription", "MetaKeywords", "MetaTitle", "ProductName", "SKU", "SalePrice", "ShortDescription", "Slug", "TotalSold", "TotalStock", "UpdatedDate", "ViewCount" },
                values: new object[,]
                {
                    { 1, 199000m, 3, 6, 80000m, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Áo thun basic chất liệu cotton 100%, form regular, phù hợp mặc hàng ngày", true, false, true, true, "Áo thun basic chất liệu cotton cao cấp, thiết kế đơn giản, dễ phối đồ", null, "Áo Thun Basic Trắng - MINHTAM Original", "Áo Thun Basic Trắng", "PRD001", 149000m, "Áo thun basic cotton 100%", "ao-thun-basic-trang", 15, 0, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 234 },
                    { 2, 399000m, 2, 7, 150000m, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Áo sơ mi Oxford cao cấp, vải mềm mại, thoáng mát, phù hợp đi làm và dạo phố", true, true, true, false, "Áo sơ mi Oxford chất liệu cao cấp, thiết kế sang trọng cho phái mạnh", null, "Áo Sơ Mi Oxford Xanh Navy - MINHTAM Premium", "Áo Sơ Mi Oxford Xanh Navy", "PRD002", 299000m, "Áo sơ mi Oxford cao cấp", "ao-so-mi-oxford-xanh-navy", 28, 0, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 456 },
                    { 3, 499000m, 1, 9, 200000m, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quần jean slim fit co giãn nhẹ, form dáng ôm vừa vặn, tôn dáng", true, true, false, false, "Quần jean slim fit co giãn, form đẹp, phù hợp mọi vóc dáng", null, "Quần Jean Slim Fit Xanh Đen - MINHTAM Original", "Quần Jean Slim Fit Xanh Đen", "PRD003", 399000m, "Quần jean slim fit co giãn", "quan-jean-slim-fit-xanh-den", 42, 0, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 678 },
                    { 4, 599000m, 1, 8, 250000m, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Áo khoác hoodie chất nỉ bông ấm áp, phong cách streetwear hiện đại", true, true, true, true, "Áo hoodie nỉ bông cao cấp, thiết kế trẻ trung, năng động", null, "Áo Khoác Hoodie Đen - MINHTAM Original", "Áo Khoác Hoodie Đen", "PRD004", 499000m, "Áo hoodie nỉ bông ấm áp", "ao-khoac-hoodie-den", 35, 0, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 512 },
                    { 5, 449000m, 2, 10, 180000m, new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quần kaki slim fit chất liệu cao cấp, phù hợp đi làm và đi chơi", true, false, false, true, "Quần kaki cao cấp, form slim fit thanh lịch cho phái mạnh", null, "Quần Kaki Slim Fit Beige - MINHTAM Premium", "Quần Kaki Slim Fit Beige", "PRD005", 349000m, "Quần kaki slim fit công sở", "quan-kaki-slim-fit-beige", 22, 0, new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 389 }
                });

            migrationBuilder.InsertData(
                table: "ProductVariants",
                columns: new[] { "VariantId", "AdditionalPrice", "Color", "ColorCode", "CreatedDate", "ImageUrl", "IsActive", "ProductId", "SKU", "Size", "Stock", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, 0m, "Trắng", "#FFFFFF", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 1, "PRD001-M-WHITE", "M", 25, null },
                    { 2, 0m, "Trắng", "#FFFFFF", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 1, "PRD001-L-WHITE", "L", 30, null },
                    { 3, 10000m, "Trắng", "#FFFFFF", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 1, "PRD001-XL-WHITE", "XL", 20, null },
                    { 4, 0m, "Xanh Navy", "#001F3F", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 2, "PRD002-M-NAVY", "M", 18, null },
                    { 5, 0m, "Xanh Navy", "#001F3F", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 2, "PRD002-L-NAVY", "L", 22, null },
                    { 6, 20000m, "Xanh Navy", "#001F3F", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 2, "PRD002-XL-NAVY", "XL", 15, null },
                    { 7, 0m, "Xanh Đen", "#0A1929", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 3, "PRD003-29-DARKBLUE", "29", 12, null },
                    { 8, 0m, "Xanh Đen", "#0A1929", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 3, "PRD003-30-DARKBLUE", "30", 16, null },
                    { 9, 0m, "Xanh Đen", "#0A1929", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 3, "PRD003-31-DARKBLUE", "31", 14, null },
                    { 10, 0m, "Xanh Đen", "#0A1929", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 3, "PRD003-32-DARKBLUE", "32", 18, null },
                    { 11, 0m, "Đen", "#000000", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 4, "PRD004-M-BLACK", "M", 20, null },
                    { 12, 0m, "Đen", "#000000", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 4, "PRD004-L-BLACK", "L", 25, null },
                    { 13, 20000m, "Đen", "#000000", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 4, "PRD004-XL-BLACK", "XL", 15, null },
                    { 14, 0m, "Beige", "#F5F5DC", new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 5, "PRD005-29-BEIGE", "29", 10, null },
                    { 15, 0m, "Beige", "#F5F5DC", new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 5, "PRD005-30-BEIGE", "30", 14, null },
                    { 16, 0m, "Beige", "#F5F5DC", new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 5, "PRD005-31-BEIGE", "31", 12, null },
                    { 17, 0m, "Beige", "#F5F5DC", new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, 5, "PRD005-32-BEIGE", "32", 16, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderStatusHistories_ChangedByUserId",
                table: "OrderStatusHistories",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderStatusHistories_OrderId",
                table: "OrderStatusHistories",
                column: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderStatusHistories");

            migrationBuilder.DeleteData(
                table: "Coupons",
                keyColumn: "CouponId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Coupons",
                keyColumn: "CouponId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Coupons",
                keyColumn: "CouponId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Coupons",
                keyColumn: "CouponId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ProductVariants",
                keyColumn: "VariantId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);
        }
    }
}
