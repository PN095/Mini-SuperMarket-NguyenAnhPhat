# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

**Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
**Bài thực hành:** Buổi 1–4 – RESTful Web API, WinForms Client, JWT/RBAC, Single-Form Shell và SQL Server với EF Core Code-First

## 🏗️ 1. Mô hình kiến trúc hệ thống

Solution gồm hai project riêng biệt theo mô hình Client–Server:

- **MiniSupermarket.API (Backend):** ASP.NET Core Web API, sử dụng Entity Framework Core và SQL Server để lưu trữ dữ liệu nhóm hàng, sản phẩm và khách hàng; cung cấp các endpoint REST.
- **MiniSupermarket.WinForms (Frontend Client):** Ứng dụng Windows Forms, sử dụng `HttpClient` và `System.Net.Http.Json` để gọi API và hiển thị dữ liệu trên `DataGridView`.

## 🛠️ 2. Công nghệ và cấu hình thực tế

- Ngôn ngữ: C#.
- **MiniSupermarket.API:** target framework `net11.0` (.NET 11).
- **MiniSupermarket.WinForms:** target framework `net8.0-windows` (.NET 8 Windows Forms).
- Backend: ASP.NET Core Web API, Entity Framework Core 11, SQL Server provider, LINQ and asynchronous CRUD.
- Database: SQL Server Express, EF Core Code-First migrations, seed data for 5 categories and 3 customers.
- API documentation/testing: Swagger UI với `Swashbuckle.AspNetCore` và Bearer authentication.
- Bảo mật API: JWT Bearer, role-based authorization (`Admin`, `Cashier`) và Data Annotations.
- Client: Windows Forms, `System.Net.Http.Json`, `SessionManager` và `ApiClientService`.

> Lưu ý: hai project hiện không cùng target framework. API đang dùng .NET 11; WinForms đang dùng .NET 8. Không nên ghi cả solution là .NET 8. Máy build/chạy API cần có SDK tương thích với `net11.0`; máy chạy WinForms cần .NET 8 Desktop Runtime.

## 📂 3. Cấu trúc Solution

Solution hiện tại là `Mini-SuperMarket-NguyenAnhPhat.slnx`, nằm ở thư mục gốc repository:

```text
Mini-SuperMarket-NguyenAnhPhat/
├── Mini-SuperMarket-NguyenAnhPhat.slnx
├── MiniSupermarket.API/
│   ├── Controllers/ (Auth, Categories, Customers, Orders, Products, Users)
│   ├── Data/SupermarketDbContext.cs
│   ├── Migrations/ (database schema and sample data)
│   ├── Models/ (Category, Customer, Order, OrderDetail, Product, SupermarketUser)
│   ├── Properties/launchSettings.json
│   ├── MiniSupermarket.API.csproj
│   └── Program.cs
├── MiniSupermarket.WinForms/
│   ├── FormLogin.cs / FormLogin.Designer.cs
│   ├── FormMainShell.cs
│   ├── FormPOS.cs
│   ├── FormCategoryManagement.cs / FormCategoryManagement.Designer.cs
│   ├── FormProductManagement.cs
│   ├── FormCustomerManagement.cs / FormCustomerManagement.Designer.cs
│   ├── FormQuickReport.cs
│   ├── FormUserManagement.cs
│   ├── SessionManager.cs
│   └── MiniSupermarket.WinForms.csproj
└── README.md
```

### Kiến trúc WinForms Buổi 4

- `FormMainShell` sử dụng bố cục Sidebar + Header + `panelMainContent` theo kiến trúc Single-Form.
- Các Form con được nhúng bằng `TopLevel = false`, `FormBorderStyle = None` và `Dock = Fill`.
- `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormUserManagement` và `FormQuickReport` là các màn hình nghiệp vụ động.

| Vai trò | Màn hình mặc định | Form được phép mở | Bị chặn |
|---|---|---|---|
| Admin | FormCategoryManagement | POS, Danh mục, Sản phẩm, Khách hàng, Báo cáo, Tài khoản | Không |
| Cashier | FormPOS | POS, Khách hàng | Danh mục, Sản phẩm, Báo cáo, Tài khoản |
| Warehouse | FormProductManagement | Danh mục, Sản phẩm | POS, Khách hàng, Báo cáo, Tài khoản |

### Các phân hệ

- **Đăng nhập:** `POST /api/auth/login` cấp JWT từ tài khoản được lưu trong SQL Server. Tên `admin` và `cashier` vẫn được hỗ trợ như bí danh cho `admin01` và `cashier01`.
- **Categories:** yêu cầu JWT với vai trò Admin hoặc Warehouse; hỗ trợ CRUD và tìm kiếm qua EF Core.
- **Customers:** đọc/tìm kiếm/thêm/sửa dành cho Admin và Cashier; xóa chỉ dành cho Admin. Dữ liệu được lưu trong SQL Server và được kiểm tra hợp lệ.
- **Products:** Admin và Warehouse quản lý sản phẩm; Cashier có thể đọc sản phẩm phục vụ bán hàng. Mã vạch là duy nhất.
- **Orders/POS:** Admin và Cashier được phép thanh toán; hệ thống kiểm tra tồn kho và lưu hóa đơn cùng chi tiết hóa đơn.
- **Users:** chỉ Admin được xem, tạo tài khoản, đặt lại mật khẩu và khóa/mở khóa tài khoản.
- **Báo cáo:** `GET /api/orders/summary?date=yyyy-MM-dd` chỉ dành cho Admin; trả về số hóa đơn, doanh thu và mặt hàng bán chạy trong ngày được chọn.

## 🚀 4. Chạy và kiểm thử

### Cấu hình khóa JWT cho máy phát triển

Khóa ký JWT được lưu bằng .NET User Secrets, không nằm trong source control. Tài liệu yêu cầu khóa bí mật có tối thiểu 256 bit; trên máy mới tạo khóa ngẫu nhiên và lưu bằng lệnh:

```powershell
$bytes = New-Object byte[] 48
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$secret = [Convert]::ToBase64String($bytes)
$rng.Dispose()
dotnet user-secrets set "JwtSettings:Secret" $secret --project .\MiniSupermarket.API\MiniSupermarket.API.csproj
```

### Cài đặt database SQL Server và EF Core

1. Cài SQL Server Express (instance hiện dùng trong môi trường phát triển là `SQLEXPRESS01`). Cài SSMS nếu cần duyệt bảng và chạy truy vấn thủ công.
2. Connection string nằm trong `MiniSupermarket.API/appsettings.json`. Với instance SQL Server Express mặc định của bài thực hành, dùng:

   `Server=localhost\SQLEXPRESS01;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;`

3. Các package EF Core SQL Server, Tools và Design được khai báo trong API project.
4. EF Core migrations hiện có trong `MiniSupermarket.API/Migrations`. Tạo migration mới và áp dụng database từ thư mục gốc repository bằng:

   ```powershell
   dotnet ef migrations add <MigrationName> --project .\MiniSupermarket.API\MiniSupermarket.API.csproj --startup-project .\MiniSupermarket.API\MiniSupermarket.API.csproj
   dotnet ef database update --project .\MiniSupermarket.API\MiniSupermarket.API.csproj --startup-project .\MiniSupermarket.API\MiniSupermarket.API.csproj
   ```

5. `InitialCreateDatabase` tạo bảng Categories/Products và seed 5 danh mục. `AddCustomersTable` tạo bảng Customers, unique index cho số điện thoại và seed 3 khách hàng mẫu. Sau khi thay đổi model, tạo migration và chạy `database update` để đồng bộ schema.

### Xác thực và phân quyền

1. `AuthController` cung cấp `POST /api/auth/login`; API tạo JWT sau khi xác minh mật khẩu băm và trạng thái tài khoản trong SQL Server.
2. API xác thực JWT bằng middleware; `UseAuthentication()` được gọi trước `UseAuthorization()`.
3. Quyền truy cập API được kiểm soát theo vai trò, độc lập với việc ẩn/hiện menu WinForms. Ví dụ: endpoint Users và báo cáo chỉ dành cho Admin; checkout dành cho Admin/Cashier; quản lý sản phẩm và danh mục dành cho Admin/Warehouse.
4. Khóa ký JWT không lưu trong repository. Trên máy phát triển mới, tạo và lưu khóa bằng .NET User Secrets theo hướng dẫn **Cấu hình khóa JWT**.

### Chạy Backend và kiểm tra Swagger

1. Mở `Mini-SuperMarket-NguyenAnhPhat.slnx` trong Visual Studio.
2. Chọn `MiniSupermarket.API` làm Startup Project rồi nhấn **F5**.
3. API dùng các địa chỉ được cấu hình trong `MiniSupermarket.API/Properties/launchSettings.json`:
   - HTTPS: `https://localhost:7259`
   - HTTP: `http://localhost:5008`
4. Swagger không tự mở trình duyệt trong cấu hình hiện tại. Mở thủ công `https://localhost:7259/swagger`.
5. Kiểm tra xác thực: gọi `GET /api/categories` khi chưa Authorize; kết quả mong đợi là `401 Unauthorized`.
6. Gọi `POST /api/auth/login` với một tài khoản mẫu, sao chép trường `token`, bấm **Authorize** trên Swagger và dán token (chỉ token, không thêm tiền tố `Bearer`).
7. Với Cashier: `GET /api/categories/staff-pos` trả `200`; `GET /api/categories/admin-dashboard` trả `403`; `DELETE /api/customers/{id}` trả `403`.
8. Đăng nhập lại bằng Admin và thay token trong **Authorize**: `GET /api/categories/admin-dashboard` và DELETE Customer hợp lệ được phép.
9. Gửi POST Customer với `phoneNumber` sai định dạng hoặc `rewardPoints` âm; kết quả mong đợi `400 Bad Request`. Gửi số điện thoại đã tồn tại để kiểm tra `409 Conflict`.

### Chạy và kiểm thử WinForms Buổi 4

1. Đảm bảo SQL Server Express đang chạy, đã cấu hình JWT User Secrets và đã cập nhật database bằng `dotnet ef database update`.
2. Trong Visual Studio, chọn **Configure Startup Projects…** → **Multiple startup projects**; đặt **Start** cho `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
3. Nhấn **F5**. Sau khi đăng nhập, `FormMainShell` hiển thị Sidebar và nạp màn hình mặc định theo vai trò.
4. Thử từng vai trò và xác nhận các nút trên Sidebar, màn hình mặc định, quyền chuyển màn hình và đăng xuất đúng theo bảng RBAC ở trên.
5. Đăng nhập Admin để kiểm tra quản lý tài khoản và báo cáo; Cashier để kiểm tra POS/khách hàng; Warehouse để kiểm tra danh mục/sản phẩm.

### Tài khoản kiểm thử

Các tài khoản mẫu được seed vào database trong migration; mật khẩu ban đầu của tất cả tài khoản là `123456`.

| Username | Vai trò | Họ tên |
|---|---|---|
| `admin01`, `admin02`, `admin_backup`, `supervisor` | Admin | Quản trị / giám sát |
| `cashier01`–`cashier06` | Cashier | Nhân viên thu ngân |
| `ware01`–`ware05` | Warehouse | Nhân viên kho |

## 👨‍💻 5. Thông tin sinh viên

- **Họ tên:** Nguyễn Anh Phát
- **Mã sinh viên:** 2124110302
- **Lớp học phần:** CCQ2411F
