# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

**Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
**Bài thực hành:** Buổi 1 và Buổi 2 – RESTful Web API, WinForms Client, JWT, phân quyền và validation

## 🏗️ 1. Mô hình kiến trúc hệ thống

Solution gồm hai project riêng biệt theo mô hình Client–Server:

- **MiniSupermarket.API (Backend):** ASP.NET Core Web API, quản lý dữ liệu In-Memory và cung cấp các endpoint REST để quản lý nhóm hàng, khách hàng.
- **MiniSupermarket.WinForms (Frontend Client):** Ứng dụng Windows Forms, sử dụng `HttpClient` và `System.Net.Http.Json` để gọi API và hiển thị dữ liệu trên `DataGridView`.

## 🛠️ 2. Công nghệ và cấu hình thực tế

- Ngôn ngữ: C#.
- **MiniSupermarket.API:** target framework `net11.0` (.NET 11).
- **MiniSupermarket.WinForms:** target framework `net8.0-windows` (.NET 8 Windows Forms).
- Backend: ASP.NET Core Web API, Controllers, In-Memory `List<T>`, LINQ.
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
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   └── WeatherForecastController.cs
│   ├── Models/
│   │   ├── Category.cs
│   │   └── Customer.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── MiniSupermarket.API.csproj
│   └── Program.cs
├── MiniSupermarket.WinForms/
│   ├── FormLogin.cs
│   ├── FormLogin.Designer.cs
│   ├── FormCategoryManagement.cs
│   ├── FormCategoryManagement.Designer.cs
│   ├── FormCustomerManagement.cs
│   ├── FormCustomerManagement.Designer.cs
│   ├── SessionManager.cs
│   ├── Form1.cs                         # Form mặc định, hiện không được khởi chạy
│   ├── MiniSupermarket.WinForms.csproj
│   └── Program.cs
└── README.md
```

### Các phân hệ

- **Đăng nhập:** `POST /api/auth/login` cấp JWT cho tài khoản mẫu `admin` hoặc `cashier` (mật khẩu mẫu: `123456`).
- **Categories:** mọi endpoint yêu cầu JWT hợp lệ; `admin-dashboard` chỉ dành cho Admin, `staff-pos` dành cho Admin và Cashier.
- **Customers:** đọc/tìm kiếm/thêm/sửa dành cho Admin và Cashier; xóa chỉ dành cho Admin. Model kiểm tra tên, số điện thoại, địa chỉ và điểm thưởng bằng Data Annotations. API từ chối số điện thoại trùng khi tạo khách hàng bằng HTTP `409 Conflict`.
- Dữ liệu nghiệp vụ hiện lưu trong RAM. Dữ liệu thay đổi sẽ mất khi API khởi động lại; chưa tích hợp SQL Server hoặc Entity Framework Core.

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

### Cách thực hiện Buổi 2: JWT, xác thực và phân quyền

1. Cài các gói `Microsoft.AspNetCore.Authentication.JwtBearer` và `System.IdentityModel.Tokens.Jwt` cho project API. Các package đã được khai báo trong `.csproj`.
2. `AuthController` cung cấp `POST /api/auth/login`. Tài khoản mẫu `admin` / `123456` nhận role `Admin`; `cashier` / `123456` nhận role `Cashier`.
3. API xác minh JWT trong middleware. Thứ tự phải là `UseAuthentication()` trước `UseAuthorization()`. `CategoriesController` yêu cầu JWT; `admin-dashboard` chỉ dành cho Admin và `staff-pos` dành cho Admin/Cashier.
4. `CustomersController` yêu cầu role Admin hoặc Cashier cho xem/tìm kiếm/thêm/sửa; riêng DELETE yêu cầu Admin. `Customer.cs` kiểm tra tên 2–100 ký tự, số điện thoại 10 chữ số bắt đầu bằng 0, địa chỉ tối đa 250 ký tự và điểm thưởng từ 0 đến 1.000.000.
5. Khóa ký JWT không lưu trong repository. Trên máy phát triển mới, tạo khóa ngẫu nhiên và lưu bằng .NET User Secrets theo lệnh ở mục **Cấu hình khóa JWT** bên dưới.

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

### Chạy WinForms cùng API

1. Trong Visual Studio, nhấp phải **Solution** → **Configure Startup Projects…**.
2. Chọn **Multiple startup projects** và đặt **Action = Start** cho `MiniSupermarket.API` cùng `MiniSupermarket.WinForms`.
3. Bấm **Apply** → **OK**, rồi nhấn **F5**.
4. WinForms hiển thị `FormLogin` trước. Đăng nhập bằng `admin` / `123456` hoặc `cashier` / `123456`; token và vai trò được lưu trong `SessionManager`.
5. Theo hướng dẫn chính của Buổi 2, đăng nhập thành công mở `FormCategoryManagement`. Các request Categories gửi JWT trong Authorization header.
6. Phần mở rộng Customers yêu cầu chạy `FormCustomerManagement` sau đăng nhập. Để kiểm thử đúng phiên đã đăng nhập, trong `FormLogin.cs` tạm thay `new FormCategoryManagement()` bằng `new FormCustomerManagement()`, lưu và chạy lại. Form Customers gửi JWT, hiển thị vai trò hiện tại và khóa nút xóa khi vai trò không phải Admin.

### Tài khoản kiểm thử

- Admin: username `admin`, password `123456`.
- Cashier: username `cashier`, password `123456`.

Các tài khoản này chỉ là dữ liệu mẫu phục vụ bài thực hành, chưa dùng cơ sở dữ liệu người dùng thực tế.

## 👨‍💻 5. Thông tin sinh viên

- **Họ tên:** Nguyễn Anh Phát
- **Mã sinh viên:** 2124110302
- **Lớp học phần:** CCQ2411F
