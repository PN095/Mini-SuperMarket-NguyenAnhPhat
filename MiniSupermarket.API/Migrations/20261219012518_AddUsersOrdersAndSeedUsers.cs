using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations;

/// <inheritdoc />
public partial class _20261219012518_AddUsersOrdersAndSeedUsers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                OrderId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CustomerId = table.Column<int>(type: "int", nullable: true),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.OrderId);
                table.ForeignKey(
                    name: "FK_Orders_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "CustomerId");
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                UserId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.UserId);
            });

        migrationBuilder.CreateTable(
            name: "OrderDetails",
            columns: table => new
            {
                OrderDetailId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderId = table.Column<int>(type: "int", nullable: false),
                ProductId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                table.ForeignKey(
                    name: "FK_OrderDetails_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "OrderId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_OrderDetails_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "ProductId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
            values: new object[,]
            {
                { 1, "Nguyễn Quản Trị", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Admin", "admin01" },
                { 2, "Trần Giám Đốc", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Admin", "admin02" },
                { 3, "Lê Thu Ngân", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Cashier", "cashier01" },
                { 4, "Phạm Bán Hàng", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Cashier", "cashier02" },
                { 5, "Hoàng Thu Ngân", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Cashier", "cashier03" },
                { 6, "Vũ Thị Quầy", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Cashier", "cashier04" },
                { 7, "Đỗ Bán Lẻ", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Cashier", "cashier05" },
                { 8, "Ngô Quản Kho", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Warehouse", "ware01" },
                { 9, "Bùi Kiểm Kê", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Warehouse", "ware02" },
                { 10, "Dương Thủ Kho", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Warehouse", "ware03" },
                { 11, "Lý Nhập Hàng", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Warehouse", "ware04" },
                { 12, "Đặng Hỗ Trợ", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Admin", "admin_backup" },
                { 13, "Hồ Ca Chiều", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Cashier", "cashier06" },
                { 14, "Trương Vận Chuyển", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Warehouse", "ware05" },
                { 15, "Mai Giám Sát", true, "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=", "Admin", "supervisor" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Products_Barcode",
            table: "Products",
            column: "Barcode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OrderDetails_OrderId",
            table: "OrderDetails",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderDetails_ProductId",
            table: "OrderDetails",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CustomerId",
            table: "Orders",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderDetails");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropIndex(
            name: "IX_Products_Barcode",
            table: "Products");
    }
}
