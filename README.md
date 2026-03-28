# FU School - Fullstack Project

Ứng dụng quản lý học tập gồm:
- Backend API: ASP.NET Core Web API (.NET 8)
- Frontend: Flutter (mobile + web)

## 1) Cấu trúc thư mục chính

```text
fuschool/
├─ Fu-SchoolSever/
│  └─ Fu-School/                 # ASP.NET Core Web API
├─ FuSchoolMobileApp/            # Flutter app
├─ runSever.bat                  # Chạy nhanh backend
└─ run.bat                       # Chạy backend + Flutter web
```

## 2) Tính năng nổi bật

- Đăng nhập bằng số điện thoại + mật khẩu
- Quản lý lịch học theo ngày/tuần
- Quản lý điểm, tổng kết học tập
- Quản lý điểm danh
- Lịch thi
- Tin tức, thông báo
- Học phí
- Vai trò người dùng: Student, Teacher, Parent, Admin

## 3) Công nghệ sử dụng

### Backend
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger/OpenAPI

### Mobile/Web
- Flutter (Dart SDK 3.10+)
- HTTP client
- Shared Preferences + Hive (lưu cục bộ)
- Connectivity Plus (hỗ trợ offline)

## 4) Yêu cầu môi trường

- .NET SDK 8.x
- SQL Server (hoặc SQL Server Express)
- Flutter SDK (kèm Android SDK nếu chạy Android)
- Chrome/Edge (nếu chạy Flutter web)
- Windows PowerShell hoặc Command Prompt

## 5) Chạy nhanh

### Cách A: Chạy toàn bộ bằng script

Tại thư mục gốc dự án:

```bat
run.bat
```

Script sẽ mở 2 cửa sổ:
- Backend: chạy dotnet run trong Fu-SchoolSever/Fu-School
- Frontend: chạy flutter run -d edge trong FuSchoolMobileApp

### Cách B: Chỉ chạy backend

```bat
runSever.bat
```

## 6) Chạy thủ công (khuyến nghị để debug)

### Bước 1: Chạy Backend API

```powershell
cd Fu-SchoolSever/Fu-School
dotnet restore
dotnet run
```

### Bước 2: Chạy Flutter app

Mở terminal mới:

```powershell
cd FuSchoolMobileApp
flutter pub get
flutter run -d edge
```

Có thể thay thiết bị khác, ví dụ:
- Android emulator: flutter run -d emulator-5554
- Windows desktop: flutter run -d windows

## 7) Cấu hình kết nối API cho Flutter

File cấu hình base URL:
- FuSchoolMobileApp/lib/services/api_service.dart

Hiện tại app đang dùng:
- Web: http://localhost:5182/api
- Android emulator: http://10.0.2.2:5182/api

Lưu ý:
- Nếu backend chạy cổng khác, cần sửa lại base URL cho phù hợp.
- 10.0.2.2 chỉ dùng cho Android Emulator. Nếu chạy trên thiết bị thật, thay bằng IP LAN của máy chạy backend.

## 8) Cấu hình database cho backend

File cấu hình:
- Fu-SchoolSever/Fu-School/appsettings.json

Connection string mẫu:

```json
"ConnectionStrings": {
  "MyCnn": "Server=YOUR_SERVER;Database=FUSchool;User Id=sa;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=True;"
}
```

Sau khi đổi connection string, chạy lại backend để áp dụng.

## 9) API documentation

Khi chạy ở môi trường Development, mở Swagger tại:
- https://localhost:<port>/swagger

Tài liệu endpoint chi tiết:
- Fu-SchoolSever/Fu-School/API_DOCUMENTATION.md
- Fu-SchoolSever/Fu-School/openapi.yaml

## 10) Tài khoản test

Một số tài khoản được seed sẵn (mật khẩu mặc định: 123456):

- Admin: 0900000001
- Teacher: 0900000011
- Student: 0123456789
- Parent: 0800000001

Ghi chú:
- Endpoint seed dữ liệu có yêu cầu quyền Admin.
- Nếu database trống hoàn toàn, cần chuẩn bị dữ liệu ban đầu theo cách phù hợp với môi trường của bạn (script seed/migration hiện có trong dự án).

## 11) Một số lỗi thường gặp

### Flutter không gọi được API
- Kiểm tra backend đã chạy chưa.
- Kiểm tra đúng cổng backend và base URL trong api_service.dart.
- Nếu chạy Android emulator, bắt buộc dùng 10.0.2.2 thay cho localhost.

### Lỗi kết nối SQL Server
- Kiểm tra Server, tài khoản SQL và quyền truy cập trong connection string.
- Kiểm tra SQL Server service đang chạy.

### Lỗi CORS
- Backend đã bật AllowAnyOrigin/AllowAnyHeader/AllowAnyMethod.
- Nếu vẫn lỗi, kiểm tra URL frontend thực tế và proxy/network local.

## 12) Gợi ý phát triển tiếp

- Tách cấu hình base URL theo từng môi trường (dev/staging/prod)
- Quản lý secret JWT và connection string bằng biến môi trường
- Bổ sung test tự động cho API và Flutter
- Hoàn thiện CI/CD cho build backend + mobile

---

Nếu bạn muốn, mình có thể viết thêm:
- README riêng cho backend (clean, chuẩn UTF-8)
- README riêng cho Flutter app
- Bộ lệnh setup nhanh từ đầu cho máy mới
