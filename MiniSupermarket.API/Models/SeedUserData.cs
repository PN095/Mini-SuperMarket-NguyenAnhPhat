namespace MiniSupermarket.API.Models;

public static class SeedUserData
{
    public const string PasswordHash = "PBKDF2-SHA256$120000$nVosfxG4ReCROrbUwOgqdQ==$SnLUfd9sYSU6FGPbni++52bM8Ws4fdDS/0q0m1M8f6E=";

    public static readonly SupermarketUser[] Users =
    [
        New(1, "admin01", "Nguyễn Quản Trị", "Admin"),
        New(2, "admin02", "Trần Giám Đốc", "Admin"),
        New(3, "cashier01", "Lê Thu Ngân", "Cashier"),
        New(4, "cashier02", "Phạm Bán Hàng", "Cashier"),
        New(5, "cashier03", "Hoàng Thu Ngân", "Cashier"),
        New(6, "cashier04", "Vũ Thị Quầy", "Cashier"),
        New(7, "cashier05", "Đỗ Bán Lẻ", "Cashier"),
        New(8, "ware01", "Ngô Quản Kho", "Warehouse"),
        New(9, "ware02", "Bùi Kiểm Kê", "Warehouse"),
        New(10, "ware03", "Dương Thủ Kho", "Warehouse"),
        New(11, "ware04", "Lý Nhập Hàng", "Warehouse"),
        New(12, "admin_backup", "Đặng Hỗ Trợ", "Admin"),
        New(13, "cashier06", "Hồ Ca Chiều", "Cashier"),
        New(14, "ware05", "Trương Vận Chuyển", "Warehouse"),
        New(15, "supervisor", "Mai Giám Sát", "Admin")
    ];

    private static SupermarketUser New(int id, string username, string fullName, string role) => new()
    {
        UserId = id,
        Username = username,
        FullName = fullName,
        Role = role,
        IsActive = true,
        PasswordHash = PasswordHash
    };
}
