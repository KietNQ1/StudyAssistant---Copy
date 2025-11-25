# 📚 TOPICS API - CRUD OPERATIONS GUIDE

**Phát triển bởi**: Huan Nguyen  
**Ngày**: 2025-11-13  
**Version**: 1.0

---

## 🎯 **TỔNG QUAN**

Topics API cung cấp đầy đủ CRUD operations cho quản lý chủ đề (topics) trong hệ thống Study Assistant. API hỗ trợ cấu trúc hierarchical (parent-child topics) và tích hợp với hệ thống authentication.

---

## 🏗️ **KIẾN TRÚC**

### **Clean Architecture Pattern**
```
TopicsController → TopicsService → ApplicationDbContext → Database
```

### **Các thành phần chính:**
- **DTOs**: CreateTopicDto, UpdateTopicDto, TopicResponseDto
- **Service**: TopicsService (business logic)
- **Controller**: TopicsController (API endpoints)
- **Model**: Topic (entity model)

---

## 🔑 **AUTHENTICATION**

⚠️ **Tất cả endpoints yêu cầu JWT Authentication**

```http
Authorization: Bearer YOUR_JWT_TOKEN_HERE
```

**User Security**: API tự động kiểm tra quyền truy cập qua `UserId` từ JWT claims.

---

## 🚀 **API ENDPOINTS**

### **Base URL**: `http://localhost:5159/api/Topics`

| Method | Endpoint | Mô tả |
|--------|----------|--------|
| GET | `/by-course/{courseId}` | Lấy tất cả topics của course |
| GET | `/{id}` | Lấy topic theo ID |
| POST | `/` | Tạo topic mới |
| PUT | `/{id}` | Cập nhật topic |
| DELETE | `/{id}` | Xóa topic |
| POST | `/{id}/complete` | Đánh dấu topic hoàn thành |

---

## 📝 **CHI TIẾT API**

### **1. Lấy Topics theo Course ID**
```http
GET /api/Topics/by-course/{courseId}
Authorization: Bearer {jwt}
```

**Response:**
```json
[
  {
    "id": 1,
    "courseId": 1,
    "parentTopicId": null,
    "title": "Introduction to Programming",
    "description": "Basic programming concepts",
    "content": "This topic covers variables...",
    "orderIndex": 1,
    "estimatedTimeMinutes": 60,
    "isCompleted": false,
    "courseName": "C# Programming Course",
    "parentTopicTitle": null,
    "childTopics": [
      {
        "id": 2,
        "title": "Variables and Data Types",
        "...": "..."
      }
    ]
  }
]
```

### **2. Lấy Topic theo ID**
```http
GET /api/Topics/{id}
Authorization: Bearer {jwt}
```

### **3. Tạo Topic mới**
```http
POST /api/Topics
Authorization: Bearer {jwt}
Content-Type: application/json

{
  "courseId": 1,
  "parentTopicId": null,
  "title": "Introduction to Programming",
  "description": "Basic programming concepts",
  "content": "This topic covers variables, data types, and basic syntax.",
  "orderIndex": 1,
  "estimatedTimeMinutes": 60
}
```

**Validation Rules:**
- `courseId`: Required, phải thuộc về user
- `parentTopicId`: Optional, nếu có thì phải cùng course
- `title`: Required, max 255 characters
- `orderIndex`: Để sắp xếp thứ tự topics
- `estimatedTimeMinutes`: Thời gian học dự kiến

### **4. Cập nhật Topic**
```http
PUT /api/Topics/{id}
Authorization: Bearer {jwt}
Content-Type: application/json

{
  "title": "Updated Topic Title",
  "description": "Updated description",
  "content": "Updated content for the topic.",
  "orderIndex": 2,
  "estimatedTimeMinutes": 45,
  "isCompleted": true
}
```

### **5. Xóa Topic**
```http
DELETE /api/Topics/{id}
Authorization: Bearer {jwt}
```

⚠️ **Lưu ý**: Không thể xóa topic nếu còn child topics. Phải xóa child topics trước.

### **6. Đánh dấu hoàn thành**
```http
POST /api/Topics/{id}/complete
Authorization: Bearer {jwt}
```

**Response:**
```json
{
  "message": "Topic marked as completed"
}
```

---

## 🔒 **BẢO MẬT & PHÂN QUYỀN**

### **Security Features:**
- ✅ JWT Authentication required cho tất cả endpoints
- ✅ User chỉ có thể truy cập topics của courses mình sở hữu
- ✅ Validation ParentTopic phải cùng Course
- ✅ Business logic validation trong service layer

### **Error Handling:**
- `401 Unauthorized`: Không có JWT hoặc JWT không hợp lệ
- `403 Forbidden`: Không có quyền truy cập resource
- `404 Not Found`: Topic không tồn tại
- `400 Bad Request`: Validation lỗi hoặc business rule vi phạm
- `500 Internal Server Error`: Lỗi hệ thống

---

## 📊 **SWAGGER TESTING**

### **Truy cập Swagger UI:**
```
http://localhost:5159/swagger
```

### **Các bước test:**

1. **Khởi động ứng dụng:**
   ```bash
   cd StudyAssistant
   dotnet run --environment Development --urls "http://localhost:5159"
   ```

2. **Mở Swagger UI trong browser:**
   ```
   http://localhost:5159/swagger
   ```

3. **Thêm JWT Token:**
   - Click "Authorize" 
   - Nhập: `Bearer YOUR_JWT_TOKEN`

4. **Test các endpoint theo thứ tự:**
   - Tạo Course trước (nếu chưa có)
   - Tạo Topic cho Course đó
   - Test các CRUD operations

---

## 🗂️ **DATA FLOW & BUSINESS LOGIC**

### **Create Topic Flow:**
```
1. Validate DTO (title required, etc.)
2. Check user có quyền truy cập Course
3. Nếu có ParentTopicId: validate parent cùng course
4. Tạo Topic entity
5. Save to database
6. Return TopicResponseDto
```

### **Hierarchical Structure:**
- Topics có thể có parent-child relationship
- ParentTopicId = null → root topic
- ParentTopicId != null → child topic
- Không thể xóa parent nếu còn child topics

### **Security Flow:**
```
1. JWT → Extract UserId
2. Course access check: Course.UserId == RequestUserId
3. Topic access check: Topic.Course.UserId == RequestUserId
```

---

## 📁 **FILE STRUCTURE**

```
StudyAssistant/
├── Controllers/
│   └── TopicsController.cs       # API endpoints
├── Services/
│   └── TopicsService.cs          # Business logic
├── DTOs/
│   └── Topics/
│       ├── CreateTopicDto.cs     # Create request DTO
│       ├── UpdateTopicDto.cs     # Update request DTO
│       └── TopicResponseDto.cs   # Response DTO
├── Models/
│   └── LearningContent/
│       └── Topic.cs              # Entity model
└── TopicsApi.http                # HTTP test file
```

---

## 🔧 **TECHNICAL DETAILS**

### **Dependencies:**
- ASP.NET Core 8.0
- Entity Framework Core
- Microsoft.AspNetCore.Authorization

### **Logging:**
- Tất cả operations được log với ILogger
- Info logs cho successful operations
- Warning logs cho validation failures
- Error logs cho exceptions

### **Performance:**
- Include navigation properties khi cần thiết
- Async/await pattern cho database operations
- Efficient querying với EF Core

---

## 🧪 **TEST EXAMPLES**

### **Complete Test Scenario:**

1. **Tạo Parent Topic:**
```json
POST /api/Topics
{
  "courseId": 1,
  "title": "Programming Fundamentals",
  "orderIndex": 1,
  "estimatedTimeMinutes": 120
}
```

2. **Tạo Child Topic:**
```json
POST /api/Topics
{
  "courseId": 1,
  "parentTopicId": 1,
  "title": "Variables and Data Types",
  "orderIndex": 1,
  "estimatedTimeMinutes": 30
}
```

3. **Lấy tất cả Topics:**
```http
GET /api/Topics/by-course/1
```

4. **Cập nhật Topic:**
```json
PUT /api/Topics/2
{
  "title": "Advanced Variables",
  "isCompleted": true
}
```

5. **Mark as Completed:**
```http
POST /api/Topics/1/complete
```

---

## 📈 **NEXT STEPS**

### **Có thể mở rộng:**
- [ ] Topic progress tracking chi tiết
- [ ] Topic dependencies (phải hoàn thành topic A trước topic B)
- [ ] Topic difficulty levels
- [ ] Topic tags/categories
- [ ] Topic prerequisites
- [ ] Bulk operations (create/update multiple topics)

### **Integration với features khác:**
- [ ] Quiz system (tạo quiz cho topic)
- [ ] Document system (attach documents to topics)
- [ ] Progress tracking (track time spent on topic)
- [ ] AI Chat (chat về topic cụ thể)

---

## ✅ **HOÀN THÀNH**

✅ **CRUD Operations**: Create, Read, Update, Delete  
✅ **Hierarchical Structure**: Parent-child topics  
✅ **Authentication & Authorization**: JWT + User access control  
✅ **Validation**: DTOs with proper validation  
✅ **Error Handling**: Comprehensive error responses  
✅ **Documentation**: API guide & Swagger  
✅ **Testing**: HTTP test file + Swagger UI  
✅ **Clean Architecture**: Proper separation of concerns  

---

**🎉 Topics API đã sẵn sàng sử dụng! Bạn có thể test ngay bằng Swagger UI tại `http://localhost:5159/swagger`**

---
**Developed with ❤️ for Study Assistant Project**