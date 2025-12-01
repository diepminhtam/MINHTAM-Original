using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MINHTAM_Original.Migrations
{
    /// <inheritdoc />
    public partial class FixAdminPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIbRVHT.fW");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$12$ef/jOxHV4YohQdY9.7jNu.eJ6fGMk6RQ4FJw6PfnCRKZcOGp5JK5u");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$12$KIXVz7H5h8vYLm6PqYHl1.R5YJZqVq8qZGxEJvHbVmQZ3l3Y6xJ3O");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$12$OI5tKJ9H3h7vXLp5RzJm5uR4ZKYrWq7rZFxFKwIcWnRZ4m4Z7yK4P");
        }
    }
}
