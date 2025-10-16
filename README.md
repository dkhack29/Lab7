# Lab7 - ASP.NET Core Web API với Conventional và Attribute Routing

## 📋 Mô tả dự án
Dự án Lab7 là một ứng dụng Web API được xây dựng bằng ASP.NET Core, thực hiện quản lý học sinh và sản phẩm với hai loại routing khác nhau: Conventional Routing và Attribute Routing.

## 🎯 Mục tiêu
- Hiểu và thực hành Conventional Routing trong ASP.NET Core
- Hiểu và thực hành Attribute Routing trong ASP.NET Core
- Xây dựng API RESTful hoàn chỉnh với CRUD operations
- Sử dụng Postman để test API

## 🛠️ Công nghệ sử dụng
- **Framework:** ASP.NET Core 9.0
- **Language:** C# 5
- **API Testing:** Postman
- **IDE:** Visual Studio Code / Visual Studio

## 📁 Cấu trúc dự án
```
Lab7/
├── Controllers/
│   ├── ProductsController.cs    # Controller quản lý sản phẩm
│   └── StudentsController.cs    # Controller quản lý học sinh
├── Models/
│   ├── Product.cs              # Model sản phẩm
│   └── Student.cs              # Model học sinh
├── Properties/
│   └── launchSettings.json     # Cấu hình launch
├── Program.cs                  # Entry point và cấu hình routing
└── Lab7.csproj                 # Project file
```

## 🚀 Cách tạo dự án

### Bước 1: Tạo Models
1. Tạo thư mục `Models` trong project
2. Tạo file `Product.cs` với các thuộc tính: Id, Name, Price, Description, Category, CreatedDate
3. Thêm Data Annotations cho validation (Required, StringLength, Range, EmailAddress)
4. Tạo file `Student.cs` với các thuộc tính: Id, Name, Age, Email, Class, CreatedDate
5. Thêm validation attributes tương tự

### Bước 2: Tạo Controllers

#### Tạo ProductsController:
1. Tạo file `Controllers/ProductsController.cs`
2. Kế thừa từ `ControllerBase`
3. Tạo static list để lưu trữ dữ liệu mẫu
4. Implement các methods:
   - `Index()` - GET /products (Conventional Routing)
   - `Details(int id)` - GET /products/Details/{id} (Conventional Routing)
   - `Search([FromQuery] string name)` - GET /api/products/search (Attribute Routing)
   - `Create([FromBody] Product product)` - POST /api/products (Attribute Routing)
   - `Update(int id, [FromBody] Product product)` - PUT /api/products/{id} (Attribute Routing)
   - `Delete(int id)` - DELETE /api/products/{id} (Attribute Routing)

#### Tạo StudentsController:
1. Tạo file `Controllers/StudentsController.cs`
2. Thêm attributes: `[ApiController]`, `[Route("api/[controller]")]`
3. Kế thừa từ `ControllerBase`
4. Tạo static list để lưu trữ dữ liệu mẫu
5. Implement các methods với Attribute Routing:
   - `GetAllStudents()` - GET /api/students
   - `GetStudentById(int id)` - GET /api/students/{id}
   - `AddStudent([FromBody] Student student)` - POST /api/students
   - `UpdateStudent(int id, [FromBody] Student student)` - PUT /api/students/{id}
   - `DeleteStudent(int id)` - DELETE /api/students/{id}

### Bước 33: Cấu hình Program.cs
1. Thêm `builder.Services.AddControllers()`
2. Cấu hình Conventional Routing cho Products:
   - Sử dụng `app.MapControllerRoute()`
   - Pattern: `"products/{action=Index}/{id?}"`
   - Defaults: `{ controller = "Products" }`
3. Thêm `app.MapControllers()` cho Attribute Routing
4. Cấu hình middleware: `UseHttpsRedirection()`, `UseAuthorization()`

## 🧪 Cách kiểm tra API bằng Postman

### Bước 1: Cài đặt Postman
1. Truy cập: https://www.postman.com/downloads/
2. Tải và cài đặt Postman Desktop App
3. Tạo tài khoản miễn phí (khuyến nghị)

### Bước 2: Tạo Collection
1. Mở Postman
2. Click **"New"** → **"Collection"**
3. Đặt tên: **"Lab7 API Test"**
4. Click **"Create"**

### Bước 3: Tạo Folder cho từng loại API
1. Right-click Collection → **"Add Folder"**
2. Tạo 2 folder:
   - **"Products API"** - Test API sản phẩm
   - **"Students API"** - Test API học sinh

### Bước 4: Test Products API

#### 4.1. Conventional Routing - Lấy tất cả sản phẩm
1. Tạo request mới trong folder "Products API"
2. Đặt tên: `[GET] Lấy tất cả sản phẩm (Conventional)`
3. Cấu hình:
   - **Method:** `GET`
   - **URL:** `http://localhost:5224/products`
4. Click **"Send"**
5. **Kết quả mong đợi:** Status 200, danh sách 3 sản phẩm

#### 4.2. Conventional Routing - Lấy sản phẩm theo ID
1. Tạo request mới: `[GET] Lấy sản phẩm theo ID (Conventional)`
2. Cấu hình:
   - **Method:** `GET`
   - **URL:** `http://localhost:5224/products/Details/1`
3. Click **"Send"**
4. **Kết quả mong đợi:** Status 200, thông tin iPhone 15

#### 4.3. Attribute Routing - Tìm kiếm sản phẩm
1. Tạo request mới: `[GET] Tìm kiếm sản phẩm (Attribute)`
2. Cấu hình:
   - **Method:** `GET`
   - **URL:** `http://localhost:5224/api/products/search?name=iPhone`
3. Click **"Send"**
4. **Kết quả mong đợi:** Status 200, sản phẩm có tên chứa "iPhone"

#### 4.4. Attribute Routing - Thêm sản phẩm mới
1. Tạo request mới: `[POST] Thêm sản phẩm mới (Attribute)`
2. Cấu hình:
   - **Method:** `POST`
   - **URL:** `http://localhost:5224/api/products`
   - **Headers:** 
     - Key: `Content-Type`
     - Value: `application/json`
   - **Body:** Chọn **"raw"** → **"JSON"**, nhập dữ liệu sản phẩm mới
3. Click **"Send"**
4. **Kết quả mong đợi:** Status 201, sản phẩm mới với ID = 4

#### 4.5. Attribute Routing - Cập nhật sản phẩm
1. Tạo request mới: `[PUT] Cập nhật sản phẩm (Attribute)`
2. Cấu hình:
   - **Method:** `PUT`
   - **URL:** `http://localhost:5224/api/products/1`
   - **Headers:** `Content-Type: application/json`
   - **Body:** JSON với dữ liệu cập nhật
3. Click **"Send"**
4. **Kết quả mong đợi:** Status 204 No Content

#### 4.6. Attribute Routing - Xóa sản phẩm
1. Tạo request mới: `[DELETE] Xóa sản phẩm (Attribute)`
2. Cấu hình:
   - **Method:** `DELETE`
   - **URL:** `http://localhost:5224/api/products/3`
3. Click **"Send"**
4. **Kết quả mong đợi:** Status 204 No Content

### Bước 5: Test Students API

#### 5.1. Lấy tất cả học sinh
1. Tạo request mới trong folder "Students API"
2. Đặt tên: `[GET] Lấy tất cả học sinh`
3. Cấu hình:
   - **Method:** `GET`
   - **URL:** `http://localhost:5224/api/students`
4. Click **"Send"**

#### 5.2. Lấy học sinh theo ID
1. Tạo request mới: `[GET] Lấy học sinh theo ID`
2. Cấu hình:
   - **Method:** `GET`
   - **URL:** `http://localhost:5224/api/students/1`
3. Click **"Send"**

#### 5.3. Thêm học sinh mới
1. Tạo request mới: `[POST] Thêm học sinh mới`
2. Cấu hình:
   - **Method:** `POST`
   - **URL:** `http://localhost:5224/api/students`
   - **Headers:** `Content-Type: application/json`
   - **Body:** JSON với dữ liệu học sinh mới
3. Click **"Send"**

#### 5.4. Cập nhật học sinh
1. Tạo request mới: `[PUT] Cập nhật học sinh`
2. Cấu hình:
   - **Method:** `PUT`
   - **URL:** `http://localhost:5224/api/students/1`
   - **Headers:** `Content-Type: application/json`
   - **Body:** JSON với dữ liệu cập nhật
3. Click **"Send"**

#### 5.5. Xóa học sinh
1. Tạo request mới: `[DELETE] Xóa học sinh`
2. Cấu hình:
   - **Method:** `DELETE`
   - **URL:** `http://localhost:5224/api/students/3`
3. Click **"Send"**

## 🚀 Cách chạy ứng dụng

### Bước 1: Build project
1. Mở terminal trong thư mục project
2. Chạy lệnh: `dotnet build`
3. Kiểm tra không có lỗi

### Bước 2: Chạy ứng dụng
1. Chạy lệnh: `dotnet run`
2. Ứng dụng sẽ chạy trên: `http://localhost:5224`
3. Giữ terminal mở để ứng dụng tiếp tục chạy

### Bước 3: Kiểm tra ứng dụng
1. Mở browser và truy cập: `http://localhost:5224/products`
2. Hoặc sử dụng Postman để test các API endpoints

## 📊 API Endpoints

### Products API
| Method | URL | Mô tả | Routing Type |
|--------|-----|-------|--------------|
| GET | `/products` | Lấy tất cả sản phẩm | Conventional |
| GET | `/products/Details/{id}` | Lấy sản phẩm theo ID | Conventional |
| GET | `/api/products/search?name={keyword}` | Tìm kiếm sản phẩm | Attribute |
| POST | `/api/products` | Thêm sản phẩm mới | Attribute |
| PUT | `/api/products/{id}` | Cập nhật sản phẩm | Attribute |
| DELETE | `/api/products/{id}` | Xóa sản phẩm | Attribute |

### Students API
| Method | URL | Mô tả | Routing Type |
|--------|-----|-------|--------------|
| GET | `/api/students` | Lấy tất cả học sinh | Attribute |
| GET | `/api/students/{id}` | Lấy học sinh theo ID | Attribute |
| POST | `/api/students` | Thêm học sinh mới | Attribute |
| PUT | `/api/students/{id}` | Cập nhật học sinh | Attribute |
| DELETE | `/api/students/{id}` | Xóa học sinh | Attribute |

## 🔍 Kiểm tra kết quả

### Status Codes
- **200 OK** - Thành công
- **201 Created** - Tạo mới thành công
- **204 No Content** - Cập nhật/xóa thành công
- **400 Bad Request** - Dữ liệu không hợp lệ
- **404 Not Found** - Không tìm thấy

### Response Format
- **Content-Type:** `application/json`
- **Encoding:** `utf-8`
- **Structure:** JSON object/array

## 📝 Lưu ý quan trọng

1. **Đảm bảo ứng dụng đang chạy** trước khi test API
2. **Kiểm tra URL** chính xác (localhost:5224)
3. **Sử dụng đúng HTTP Method** cho từng endpoint
4. **Thêm Content-Type header** cho POST/PUT requests
5. **Kiểm tra Response Status** và Body
6. **Lưu Collection** để tái sử dụng
7. **Test theo thứ tự:** GET → POST → PUT → DELETE
8. **Kiểm tra validation** với dữ liệu không hợp lệ

## 🎓 Kết luận

Dự án Lab7 đã hoàn thành việc thực hành:
- ✅ Conventional Routing trong ASP.NET Core
- ✅ Attribute Routing trong ASP.NET Core
- ✅ Xây dựng API RESTful hoàn chỉnh
- ✅ Sử dụng Postman để test API
- ✅ Validation và Error Handling
- ✅ Clean Code và Best Practices

---

**Tác giả:** Đỗ Khánh Duy - SD21203
