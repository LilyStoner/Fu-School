# FU-School API

API Backend cho ?ng d?ng Android FU-School - H? th?ng qu?n l? h?c t?p FPT University.

## ?? Tính nãng chính

- ?? **Authentication**: Ðãng nh?p ðõn gi?n v?i s? ði?n tho?i
- ?? **Schedule Management**: Qu?n l? l?ch h?c theo ngày/tu?n
- ?? **Grade Management**: Xem ði?m và tính GPA
- ?? **User Management**: Qu?n l? thông tin cá nhân
- ?? **News**: Xem tin t?c thông báo t? trý?ng
- ?? **Seed Data**: Kh?i t?o d? li?u m?u

## ??? Công ngh? s? d?ng

- **.NET 8** - Framework chính
- **Entity Framework Core** - ORM
- **SQL Server** - Database
- **ASP.NET Core Web API** - REST API
- **Swagger/OpenAPI** - API Documentation

## ?? C?u trúc d? án

```
Fu-School/
??? Controllers/           # API Controllers
?   ??? AuthController.cs      # Ðãng nh?p
?   ??? ScheduleController.cs  # L?ch h?c
?   ??? GradeController.cs     # Ði?m s?
?   ??? UserController.cs      # Thông tin user
?   ??? NewsController.cs      # Tin t?c
?   ??? SeedController.cs      # Seed data
??? Models/               # Entity Models
?   ??? DTOs/                  # Data Transfer Objects
?   ??? User.cs
?   ??? Schedule.cs
?   ??? Grade.cs
?   ??? Subject.cs
?   ??? Semester.cs
?   ??? News.cs
?   ??? Slot.cs
?   ??? Attendance.cs
?   ??? FuSchoolContext.cs     # Database Context
??? Program.cs            # Entry point
??? appsettings.json      # Configuration
```

## ?? Cách ch?y d? án

### Yêu c?u
- .NET 8 SDK
- SQL Server (ho?c SQL Server Express)
- Visual Studio 2022 / VS Code

### Bý?c 1: Clone d? án
```bash
git clone <repository-url>
cd Fu-School
```

### Bý?c 2: C?u h?nh Database
C?p nh?t connection string trong `appsettings.json`:
```json
{
    "ConnectionStrings": {
        "MyCnn": "Server=YourServer;Database=FU-School;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"
    }
}
```

### Bý?c 3: Ch?y ?ng d?ng
```bash
dotnet run
```

?ng d?ng s? ch?y t?i:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: https://localhost:5001/swagger

### Bý?c 4: Kh?i t?o d? li?u m?u
G?i API ð? t?o d? li?u m?u:
```bash
POST https://localhost:5001/api/seed/seed-data
```

## ?? Tài li?u API

Xem file [API_DOCUMENTATION.md](./API_DOCUMENTATION.md) ð? bi?t chi ti?t v? t?t c? endpoints.

### Quick Start - Test API

1. **Kh?i t?o d? li?u:**
```bash
curl -X POST https://localhost:5001/api/seed/seed-data
```

2. **Ðãng nh?p:**
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"phone":"0123456789","password":"123456"}'
```

3. **Xem l?ch h?c hôm nay:**
```bash
curl https://localhost:5001/api/schedule/user/1/today
```

4. **Xem t?ng k?t ði?m:**
```bash
curl https://localhost:5001/api/grade/user/1/summary
```

## ?? Tài kho?n test

| STT | Phone | Password | Name | Role |
|-----|-------|----------|------|------|
| 1 | 0123456789 | 123456 | Nguy?n Vãn An | Student |
| 2 | 0987654321 | 123456 | Tr?n Th? B?nh | Student |
| 3 | 0111222333 | 123456 | Lê Vãn Cý?ng | Student |
| 4 | 0444555666 | 123456 | Ph?m Th? Dung | Student |
| 5 | 0777888999 | admin123 | Nguy?n Vãn Giáo | Teacher |

## ?? Database Schema

### B?ng chính:
- **Users**: Thông tin ngý?i dùng (sinh viên, giáo viên)
- **Subjects**: Danh sách môn h?c
- **Semesters**: Danh sách k? h?c
- **Slots**: Khung gi? h?c (slot 1-6)
- **Schedules**: L?ch h?c chi ti?t
- **Grades**: Ði?m s? và k?t qu? h?c t?p
- **News**: Tin t?c thông báo
- **Attendance**: Ði?m danh (chýa s? d?ng)

### M?i quan h?:
- User 1-N Schedule (m?t user có nhi?u l?ch h?c)
- User 1-N Grade (m?t user có nhi?u ði?m)
- Subject 1-N Schedule (m?t môn h?c có nhi?u bu?i h?c)
- Subject 1-N Grade (m?t môn h?c có nhi?u ði?m c?a các sinh viên)
- Semester 1-N Grade (m?t k? h?c có nhi?u ði?m)
- Slot 1-N Schedule (m?t slot có nhi?u bu?i h?c)

## ??? Security Notes

**?? Lýu ?**: API hi?n t?i ðý?c thi?t k? cho m?c ðích h?c t?p/demo:
- Không có JWT authentication
- Password không ðý?c hash
- Không có rate limiting
- Không có input validation nghiêm ng?t

Ð?i v?i production, c?n b? sung:
- JWT Token authentication
- Password hashing (bcrypt, Argon2)
- Input validation & sanitization
- Rate limiting
- CORS configuration
- Logging & monitoring

## ?? Tích h?p Android

API ðý?c thi?t k? ð? d? dàng tích h?p v?i ?ng d?ng Android:

```java
// Ví d? Retrofit interface
public interface FuSchoolAPI {
    @POST("auth/login")
    Call<LoginResponse> login(@Body LoginRequest request);
    
    @GET("schedule/user/{userId}/today")
    Call<List<ScheduleDto>> getTodaySchedule(@Path("userId") int userId);
    
    @GET("grade/user/{userId}/summary")
    Call<GradeSummary> getGradeSummary(@Path("userId") int userId);
}
```

## ?? Contributing

1. Fork d? án
2. T?o feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push branch (`git push origin feature/AmazingFeature`)
5. T?o Pull Request

## ?? License

D? án ðý?c phát tri?n cho m?c ðích giáo d?c t?i FPT University.

## ?? Liên h?

- Email: support@fpt.edu.vn
- Website: https://fpt.edu.vn

---

**Happy Coding! ??**