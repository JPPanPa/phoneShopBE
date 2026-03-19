#  PhoneShop

> Project mẫu: Cửa hàng bán điện thoại  
> Stack: **.NET 10 Web API + PostgreSQL + EF Core**  
> Design Patterns: **Repository Pattern, Dependency Injection**

---

## Cấu trúc project

```
PhoneShop/
│
├── PhoneShop.Core/                  # Tầng Domain (không phụ thuộc gì)
│   ├── Entities/                    # Entity: Product, Category, Order, Customer, OrderItem
│   ├── Interfaces/
│   │   ├── Repositories/            # IRepository<T>, IProductRepository,...
│   │   ├── Services/                # IProductService, IOrderService,...
│   │   └── IUnitOfWork.cs           # Unit of Work interface
│   ├── DTOs/                        # Data Transfer Objects + ApiResponse<T>
│   └── Exceptions/                  # NotFoundException, ConflictException,...
│
├── PhoneShop.Infrastructure/        # Tầng Infrastructure (EF Core, PostgreSQL)
│   ├── Data/
│   │   └── AppDbContext.cs          # EF Core DbContext + cấu hình bảng
│   ├── Repositories/
│   │   └── Repositories.cs          # Implement Repository<T> + các repo cụ thể
│   └── UnitOfWork/
│       └── UnitOfWork.cs            # Implement IUnitOfWork
│
├── PhoneShop.Application/           # Tầng Application (business logic)
│   └── Services/
│       └── Services.cs              # CategoryService, ProductService, OrderService,...
│
├── PhoneShop.API/                   # Tầng Presentation (API)
│   ├── Controllers/
│   │   └── Controllers.cs           # CategoriesController, ProductsController,...
│   ├── Middleware/
│   │   └── ExceptionMiddleware.cs   # Global error handler
│   ├── Program.cs                   # Entry point + DI registration
│   └── appsettings.json
│
└── database.sql                     # Script tạo DB + seed data
```

---

## Hướng dẫn chạy

### 1. Tạo Database PostgreSQL
Sau đó chạy file `database.sql` trong pgAdmin hoặc psql:


### 2. Cập nhật Connection String

Mở `PhoneShop.API/appsettings.json`, sửa:

```json
"DefaultConnection
```

### 3. Cài NuGet packages

```bash
dotnet add PhoneShop.Infrastructure package Microsoft.EntityFrameworkCore
dotnet add PhoneShop.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add PhoneShop.API package Swashbuckle.AspNetCore
```

### 4. Chạy project

```bash
cd PhoneShop.API
dotnet run
```
Mở Swagger
---

## API Endpoints

### Categories
| Method | URL | Mô tả |
|--------|-----|-------|
| GET    | /api/categories | Lấy tất cả danh mục |
| GET    | /api/categories/{id} | Lấy danh mục theo ID |
| POST   | /api/categories | Tạo danh mục |
| PUT    | /api/categories/{id} | Cập nhật danh mục |
| DELETE | /api/categories/{id} | Xóa danh mục |

### Products
| Method | URL | Mô tả |
|--------|-----|-------|
| GET    | /api/products | Lấy tất cả sản phẩm |
| GET    | /api/products/{id} | Lấy sản phẩm theo ID |
| GET    | /api/products/search?keyword=iphone | Tìm kiếm |
| GET    | /api/products/category/{categoryId} | Theo danh mục |
| POST   | /api/products | Tạo sản phẩm |
| PUT    | /api/products/{id} | Cập nhật sản phẩm |
| DELETE | /api/products/{id} | Xóa (soft delete) |

### Customers
| Method | URL | Mô tả |
|--------|-----|-------|
| GET    | /api/customers | Lấy tất cả khách hàng |
| GET    | /api/customers/{id} | Lấy theo ID |
| POST   | /api/customers | Tạo khách hàng |
| PUT    | /api/customers/{id} | Cập nhật |

### Orders
| Method | URL | Mô tả |
|--------|-----|-------|
| GET    | /api/orders | Lấy tất cả đơn hàng |
| GET    | /api/orders/{id} | Lấy đơn hàng + chi tiết |
| GET    | /api/orders/customer/{customerId} | Đơn theo khách |
| POST   | /api/orders | Tạo đơn hàng mới |
| PATCH  | /api/orders/{id}/status | Cập nhật trạng thái |
| PATCH  | /api/orders/{id}/cancel | Hủy đơn |

---

## Design Patterns giải thích

### Repository Pattern
- Mỗi entity có một repository riêng (IProductRepository, IOrderRepository,...)
- `Repository<T>` là generic base, các repo cụ thể kế thừa và mở rộng thêm

### Unit of Work
- `IUnitOfWork` gom tất cả repository
- Mọi thay đổi DB đều commit 1 lần qua `SaveChangesAsync()`
- Đảm bảo tính nhất quán (transaction): ví dụ khi tạo Order phải đồng thời trừ stock và lưu order_items

---

##  Trạng thái đơn hàng

```
Pending → Confirmed → Shipping → Completed
                ↓
           Cancelled (trước khi Completed)
```