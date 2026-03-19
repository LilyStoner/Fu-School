# FU-School API Documentation

## T?ng quan
API cho ?ng d?ng FU-School - H? th?ng qu?n l? h?c t?p dành cho sinh viên FPT University.

## Base URL
```
http://localhost:5000/api
https://localhost:5001/api
```

## C?u trúc Response chung
T?t c? API ð?u tr? v? d? li?u dý?i format JSON v?i HTTP status code týõng ?ng.

### Success Response
- **200 OK**: Request thành công
- **201 Created**: T?o m?i thành công
- **204 No Content**: C?p nh?t/xóa thành công

### Error Response
- **400 Bad Request**: D? li?u ð?u vào không h?p l?
- **401 Unauthorized**: Chýa xác th?c
- **404 Not Found**: Không t?m th?y tài nguyên
- **500 Internal Server Error**: L?i h? th?ng

---

# ?? Authentication API

## Ðãng nh?p
**POST** `/auth/login`

### Request Body
```json
{
    "phone": "0123456789",
    "password": "123456"
}
```

### Response Success (200)
```json
{
    "success": true,
    "message": "Ðãng nh?p thành công",
    "user": {
        "userId": 1,
        "phone": "0123456789",
        "fullName": "Nguy?n Vãn An",
        "email": "an.nv@fpt.edu.vn",
        "role": "Student"
    }
}
```

### Response Error (200 - v?i success: false)
```json
{
    "success": false,
    "message": "S? ði?n tho?i không t?n t?i",
    "user": null
}
```

---

# ?? Schedule API

## L?y t?t c? l?ch h?c c?a sinh viên
**GET** `/schedule/user/{userId}`

### Response (200)
```json
[
    {
        "scheduleId": 1,
        "date": "2024-09-02",
        "room": "DE-C205",
        "isOnline": false,
        "meetUrl": null,
        "subject": {
            "subjectId": 1,
            "subjectCode": "PRN231",
            "subjectName": "Building Cross-Platform Back-End Application With .NET"
        },
        "slot": {
            "slotId": 1,
            "startTime": "07:30:00",
            "endTime": "09:00:00"
        }
    }
]
```

## L?y l?ch h?c hôm nay
**GET** `/schedule/user/{userId}/today`

### Response (200)
Cùng format nhý trên, ch? l?c theo ngày hôm nay.

## L?y l?ch h?c tu?n này
**GET** `/schedule/user/{userId}/week`

### Response (200)
Cùng format nhý trên, l?c t? th? 2 ð?n Ch? nh?t c?a tu?n hi?n t?i.

## L?y l?ch h?c theo ngày c? th?
**GET** `/schedule/user/{userId}/date/{date}`

### Parameters
- `date`: Ð?nh d?ng YYYY-MM-DD (ví d?: 2024-09-02)

### Response (200)
Cùng format nhý endpoint l?y t?t c? l?ch h?c.

### Response Error (400)
```json
"Ð?nh d?ng ngày không h?p l?. S? d?ng ð?nh d?ng: YYYY-MM-DD"
```

---

# ?? Grades API

## L?y t?t c? ði?m c?a sinh viên
**GET** `/grade/user/{userId}`

### Response (200)
```json
[
    {
        "gradeId": 1,
        "averageScore": 8.5,
        "status": "Passed",
        "subject": {
            "subjectId": 4,
            "subjectCode": "DBI202",
            "subjectName": "Introduction to Databases"
        },
        "semester": {
            "semesterId": 1,
            "semesterName": "Spring 2024",
            "startDate": "2024-01-15",
            "endDate": "2024-05-15"
        }
    }
]
```

## L?y ði?m theo k? h?c
**GET** `/grade/user/{userId}/semester/{semesterId}`

### Response (200)
Cùng format nhý trên, ch? l?c theo k? h?c c? th?.

## T?ng k?t ði?m (GPA)
**GET** `/grade/user/{userId}/summary`

### Response (200)
```json
{
    "overallGPA": 7.96,
    "totalSubjects": 5,
    "passedSubjects": 5,
    "failedSubjects": 0,
    "semesterSummaries": [
        {
            "semesterId": 3,
            "semesterName": "Fall 2024",
            "gpa": 0.0,
            "subjectCount": 3,
            "passedCount": 0,
            "failedCount": 0
        },
        {
            "semesterId": 2,
            "semesterName": "Summer 2024",
            "gpa": 7.15,
            "subjectCount": 2,
            "passedCount": 2,
            "failedCount": 0
        }
    ]
}
```

## L?y danh sách k? h?c
**GET** `/grade/semesters`

### Response (200)
```json
[
    {
        "semesterId": 4,
        "semesterName": "Spring 2025",
        "startDate": "2025-01-13",
        "endDate": "2025-05-13"
    },
    {
        "semesterId": 3,
        "semesterName": "Fall 2024",
        "startDate": "2024-09-01",
        "endDate": "2024-12-20"
    }
]
```

---

# ?? User API

## L?y thông tin ngý?i dùng
**GET** `/user/{userId}`

### Response (200)
```json
{
    "userId": 1,
    "phone": "0123456789",
    "fullName": "Nguy?n Vãn An",
    "email": "an.nv@fpt.edu.vn",
    "role": "Student"
}
```

### Response Error (404)
```json
"Không t?m th?y ngý?i dùng"
```

## C?p nh?t thông tin ngý?i dùng
**PUT** `/user/{userId}`

### Request Body
```json
{
    "fullName": "Nguy?n Vãn An Updated",
    "email": "an.updated@fpt.edu.vn"
}
```

### Response (200)
```json
{
    "message": "C?p nh?t thông tin thành công"
}
```

## Ð?i m?t kh?u
**POST** `/user/{userId}/change-password`

### Request Body
```json
{
    "oldPassword": "123456",
    "newPassword": "newpassword123"
}
```

### Response (200)
```json
{
    "message": "Ð?i m?t kh?u thành công"
}
```

### Response Error (400)
```json
"M?t kh?u c? không chính xác"
```

---

# ?? News API

## L?y t?t c? tin t?c
**GET** `/news`

### Response (200)
```json
[
    {
        "newsId": 1,
        "title": "Thông báo l?ch thi cu?i k? Fall 2024",
        "content": "Kính g?i các sinh viên, trý?ng thông báo l?ch thi cu?i k? Fall 2024 s? di?n ra t? ngày 15/12/2024 ð?n 25/12/2024...",
        "publishDate": "2024-11-01T09:00:00"
    }
]
```

## L?y chi ti?t tin t?c
**GET** `/news/{newsId}`

### Response (200)
Cùng format nhý trên, tr? v? 1 object tin t?c.

### Response Error (404)
```json
"Không t?m th?y tin t?c"
```

## L?y tin t?c m?i nh?t
**GET** `/news/latest/{count}`

### Parameters
- `count`: S? lý?ng tin t?c mu?n l?y (m?c ð?nh: 5)

### Response (200)
Cùng format nhý endpoint l?y t?t c? tin t?c.

---

# ?? Seed Data API

## Thêm d? li?u m?u
**POST** `/seed/seed-data`

### Response (200)
```json
"Seed data thành công!"
```

### Response Error (400)
```json
"D? li?u ð? t?n t?i trong database!"
```

## Xóa t?t c? d? li?u
**POST** `/seed/clear-data`

### Response (200)
```json
"Xóa d? li?u thành công!"
```

---

# ?? Tài kho?n Test

| Lo?i | S? ði?n tho?i | M?t kh?u | Tên |
|-------|---------------|-----------|-----|
| Sinh viên | 0123456789 | 123456 | Nguy?n Vãn An |
| Sinh viên | 0987654321 | 123456 | Tr?n Th? B?nh |
| Sinh viên | 0111222333 | 123456 | Lê Vãn Cý?ng |
| Sinh viên | 0444555666 | 123456 | Ph?m Th? Dung |
| Giáo viên | 0777888999 | admin123 | Nguy?n Vãn Giáo |

---

# ?? Hý?ng d?n s? d?ng

## Bý?c 1: Kh?i t?o d? li?u
```bash
POST /api/seed/seed-data
```

## Bý?c 2: Test ðãng nh?p
```bash
POST /api/auth/login
Content-Type: application/json

{
    "phone": "0123456789",
    "password": "123456"
}
```

## Bý?c 3: S? d?ng userId t? response ð? g?i các API khác
```bash
GET /api/schedule/user/1/today
GET /api/grade/user/1/summary
GET /api/news/latest/3
```

---

# ? Lýu ? k? thu?t

- T?t c? API ð?u s? d?ng HTTP method RESTful
- Content-Type: application/json cho request body
- Timezone: UTC (có th? ði?u ch?nh theo múi gi? VN)
- Date format: ISO 8601 (YYYY-MM-DD ho?c YYYY-MM-DDTHH:mm:ss)
- Authentication: Hi?n t?i chýa có JWT, ch? check login ðõn gi?n

---

# ?? Swagger UI

Khi ch?y ?ng d?ng ? Development mode, có th? truy c?p Swagger UI t?i:
```
http://localhost:5000/swagger
https://localhost:5001/swagger
```