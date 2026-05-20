# CuaHangTao

Website bán hàng demo bằng **ASP.NET Core MVC .NET 8**, **ASP.NET Core Identity**, **Entity Framework Core** và **SQL Server**.

## Chức năng

- Trang cửa hàng public
- Lọc sản phẩm theo danh mục từ header: Mac, iPhone, iPad, Watch, AirPods
- Tìm kiếm, sắp xếp, phân trang sản phẩm
- Trang chi tiết sản phẩm
- Thư viện ảnh sản phẩm, cho phép chuyển ảnh trong trang detail
- Khu admin riêng với đăng nhập
- CRUD sản phẩm
- CRUD danh mục
- Seed sẵn tài khoản admin và danh mục

## Công nghệ

- ASP.NET Core MVC .NET 8
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server / SQL Server Express

## Yêu cầu trước khi chạy

- .NET SDK 8 hoặc mới hơn
- SQL Server Express hoặc một SQL Server instance khác
- Một trong các IDE/công cụ:
  - Visual Studio 2022
  - VS Code
  - Antigravity
  - Terminal/PowerShell

## Connection string

File cấu hình:

```text
CuaHangTao/appsettings.json
```

Mặc định dự án dùng SQL Server Express:

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=CuaHangTaoDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;MultipleActiveResultSets=true"
```

Nếu máy bạn dùng SQL Server instance khác, hãy sửa `Server=.\\SQLEXPRESS` cho đúng.

Ví dụ dùng LocalDB:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CuaHangTaoDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

## Cách chạy bằng Visual Studio 2022

Phù hợp khi bạn clone và chạy trực tiếp trong Visual Studio.

### 1. Clone repository

Trong Visual Studio:

```text
File > Clone Repository
```

Sau đó nhập URL GitHub của repository.

### 2. Mở solution

Mở file:

```text
CuaHangTao.sln
```

Không nên mở lẻ file `.csproj` nếu IDE đã có solution.

### 3. Kiểm tra database

Mở file:

```text
CuaHangTao/appsettings.json
```

Kiểm tra `DefaultConnection` có đúng với SQL Server trên máy bạn không.

### 4. Restore NuGet packages

Visual Studio thường tự restore package khi mở solution.

Nếu chưa restore, bấm:

```text
Build > Restore NuGet Packages
```

Hoặc build solution một lần.

### 5. Chạy dự án

Chọn project `CuaHangTao` làm startup project, sau đó bấm:

```text
Start / IIS Express / http
```

Dự án sẽ tự chạy migration và seed dữ liệu khi khởi động lần đầu nếu connection string đúng.

## Cách chạy bằng VS Code / Antigravity / Terminal

Phù hợp khi bạn làm việc bằng terminal hoặc editor nhẹ.

### 1. Clone repository

```bash
git clone <repo-url>
cd CongNghePhanMem
```

### 2. Restore package

```bash
dotnet restore
```

### 3. Kiểm tra connection string

Mở file:

```text
CuaHangTao/appsettings.json
```

Sửa `DefaultConnection` nếu máy bạn không dùng `SQLEXPRESS`.

### 4. Tạo database

Dự án có thể tự migrate khi chạy lần đầu.

Nếu muốn tạo database thủ công:

```bash
dotnet ef database update --project CuaHangTao/CuaHangTao.csproj --startup-project CuaHangTao/CuaHangTao.csproj
```

Nếu máy chưa có `dotnet-ef`, cài bằng:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Chạy ứng dụng

```bash
dotnet run --project CuaHangTao/CuaHangTao.csproj
```

Sau đó mở URL được terminal hiển thị, ví dụ:

```text
http://localhost:5120
```

## Tài khoản admin mặc định

```text
Email: admin@cuahangtao.local
Password: Admin123
```

## Dữ liệu seed

Dự án seed sẵn:

- Tài khoản admin
- Role `Admin`
- Danh mục:
  - Mac
  - iPhone
  - iPad
  - Apple Watch
  - AirPods

Sản phẩm mẫu đã được bỏ để bạn tự demo CRUD.

## Lưu ý khi clone về

- Trang public chỉ cho người dùng xem sản phẩm
- Các nút quản trị chỉ hiện khi đăng nhập admin
- Header lọc sản phẩm theo danh mục
- Nếu database chưa tồn tại, app sẽ tự migrate khi chạy
- Nếu dùng Visual Studio hoặc Antigravity, nên mở `CuaHangTao.sln`

## Lỗi thường gặp

### MSB1009: Project file does not exist

Mở đúng solution:

```text
CuaHangTao.sln
```

Không mở nhầm thư mục con hoặc đường dẫn cũ trong editor.

### Cannot connect to SQL Server

Kiểm tra:

- SQL Server Express đã cài chưa
- Service `SQL Server (SQLEXPRESS)` có đang chạy không
- Connection string trong `appsettings.json` có đúng tên server không

### dotnet ef không chạy

Cài `dotnet-ef`:

```bash
dotnet tool install --global dotnet-ef
```

Sau đó đóng và mở lại terminal.

### File bị khóa khi build

Nếu thấy lỗi file `.dll` hoặc `.exe` bị khóa, hãy dừng IIS Express hoặc app đang chạy rồi build lại.

## Cấu trúc chính

```text
CuaHangTao/Controllers       Trang public
CuaHangTao/Areas/Admin       Khu quản trị
CuaHangTao/Areas/Identity    Trang đăng nhập custom
CuaHangTao/Data              DbContext, migration, seed data
CuaHangTao/Models            Entity models
CuaHangTao/ViewModels        View models
CuaHangTao/Views             Razor views
```

