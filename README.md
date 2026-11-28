# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

**Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
**Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) và kết nối WinForms Client (CRUD)

## 🏗️ 1. Mô hình kiến trúc hệ thống

Solution gồm hai project riêng biệt theo mô hình Client–Server:

- **MiniSupermarket.API (Backend):** ASP.NET Core Web API, quản lý dữ liệu In-Memory và cung cấp các endpoint REST để quản lý nhóm hàng, khách hàng.
- **MiniSupermarket.WinForms (Frontend Client):** Ứng dụng Windows Forms, sử dụng `HttpClient` và `System.Net.Http.Json` để gọi API và hiển thị dữ liệu trên `DataGridView`.

## 🛠️ 2. Công nghệ và cấu hình thực tế

- Ngôn ngữ: C#.
- **MiniSupermarket.API:** target framework `net11.0` (.NET 11).
- **MiniSupermarket.WinForms:** target framework `net8.0-windows` (.NET 8 Windows Forms).
- Backend: ASP.NET Core Web API, Controllers, In-Memory `List<T>`, LINQ.
- API documentation/testing: Swagger UI với `Swashbuckle.AspNetCore`.
- Client: Windows Forms, `System.Net.Http.Json`.
- SDK có trên môi trường phát triển: .NET SDK `11.0.100`.

> Lưu ý: hai project hiện không cùng target framework. API đang dùng .NET 11; WinForms đang dùng .NET 8. Không nên ghi cả solution là .NET 8. Máy build/chạy API cần có SDK tương thích với `net11.0`; máy chạy WinForms cần .NET 8 Desktop Runtime.

## 📂 3. Cấu trúc Solution

Solution hiện tại là `Mini-SuperMarket-NguyenAnhPhat.slnx`:

```text
D:\MiniSupermarket.API\
├── Mini-SuperMarket-NguyenAnhPhat.slnx
├── MiniSupermarket.API/
│   ├── Controllers/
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
│   ├── FormCategoryManagement.cs
│   ├── FormCategoryManagement.Designer.cs
│   ├── FormCustomerManagement.cs
│   ├── FormCustomerManagement.Designer.cs
│   ├── Form1.cs                         # Form mặc định, hiện không được khởi chạy
│   ├── MiniSupermarket.WinForms.csproj
│   └── Program.cs
└── README.md
```

### Các phân hệ

- **Categories:** đọc toàn bộ/đọc theo ID, tìm kiếm theo tên, thêm, cập nhật và xóa.
- **Customers:** đọc toàn bộ/đọc theo ID, tìm kiếm theo tên hoặc số điện thoại, thêm, cập nhật và xóa. API từ chối số điện thoại trùng khi tạo khách hàng bằng HTTP `409 Conflict`.
- Dữ liệu hiện lưu trong RAM. Dữ liệu thay đổi sẽ mất khi API khởi động lại; chưa tích hợp SQL Server hoặc Entity Framework Core.

## 🚀 4. Chạy và kiểm thử

### Chạy Backend và kiểm tra Swagger

1. Mở `Mini-SuperMarket-NguyenAnhPhat.slnx` trong Visual Studio.
2. Chọn `MiniSupermarket.API` làm Startup Project rồi nhấn **F5**.
3. API dùng các địa chỉ được cấu hình trong `MiniSupermarket.API/Properties/launchSettings.json`:
   - HTTPS: `https://localhost:7259`
   - HTTP: `http://localhost:5008`
4. Swagger không tự mở trình duyệt trong cấu hình hiện tại. Mở thủ công `https://localhost:7259/swagger`.
5. Trong Swagger, kiểm tra các endpoint Categories và Customers. Với Customers, có thể thử tạo khách hàng trùng số điện thoại để xác nhận phản hồi `409 Conflict`.

### Chạy WinForms cùng API

1. Trong Visual Studio, nhấp phải **Solution** → **Configure Startup Projects…**.
2. Chọn **Multiple startup projects** và đặt **Action = Start** cho `MiniSupermarket.API` cùng `MiniSupermarket.WinForms`.
3. Bấm **Apply** → **OK**, rồi nhấn **F5**.
4. WinForms gọi API tại `https://localhost:7259/api/`; cần giữ API đang chạy.
5. Form được chọn làm cửa sổ khởi động ở `MiniSupermarket.WinForms/Program.cs` hiện là `FormCategoryManagement`. Để chạy `FormCustomerManagement`, đổi `Application.Run(new FormCategoryManagement());` thành `Application.Run(new FormCustomerManagement());` rồi lưu và chạy lại. Mỗi lần chương trình hiện một form quản lý theo lựa chọn này.

### Các thao tác giao diện

- Categories: tải danh sách, thêm, chọn dòng để sửa/xóa, tìm kiếm theo tên.
- Customers: tải danh sách, thêm, chọn dòng để sửa/xóa, tìm kiếm theo tên hoặc số điện thoại.
- Thử số điện thoại trùng trong form Customers: nhập số điện thoại đã có và bấm **Thêm**. API trả `409 Conflict`; form hiển thị thông báo thêm thất bại.

## 👨‍💻 5. Thông tin sinh viên

- **Họ tên:** Nguyễn Anh Phát
- **Mã sinh viên:** 2124110302
- **Lớp học phần:** CCQ2411F
