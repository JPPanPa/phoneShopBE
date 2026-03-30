#  PhoneShop

> Project mẫu: Cửa hàng bán điện thoại  
> Stack: **.NET 10 Web API + PostgreSQL + EF Core**  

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
# PhoneShop
bổ sung thêm:

- Repository Pattern
- Unit of Work có transaction
- Dependency Injection tách theo layer
- Inventory history
- Order status transition rule
- Low stock report
- Dashboard report
- Validate nghiệp vụ chặt hơn

## Cấu trúc

- `PhoneShop.Core`: entities, DTOs, interfaces, exceptions
- `PhoneShop.Application`: business services, application DI
- `PhoneShop.Infrastructure`: DbContext, repositories, unit of work, infrastructure DI
- `PhoneShop.API`: controllers, middleware, swagger

## Tính năng chính

### Danh mục
- CRUD danh mục
- Không cho xóa danh mục nếu còn sản phẩm đang hoạt động
- Trả về số lượng sản phẩm theo danh mục

### Sản phẩm
- CRUD sản phẩm
- Soft delete
- Tìm kiếm theo tên/mô tả
- Lọc theo danh mục
- Danh sách sản phẩm sắp hết hàng

### Khách hàng
- CRUD khách hàng
- Kiểm tra trùng số điện thoại
- Kiểm tra trùng email

### Đơn hàng
- Tạo đơn hàng
- Gộp sản phẩm trùng nhau trong cùng đơn
- Kiểm tra tồn kho
- Trừ kho khi tạo đơn
- Hoàn kho khi hủy đơn
- Chặn hủy lặp nhiều lần
- Kiểm soát luồng chuyển trạng thái:
  - Pending -> Confirmed | Cancelled
  - Confirmed -> Shipping | Cancelled
  - Shipping -> Completed

### Kho
- Điều chỉnh tồn kho tăng/giảm
- Lưu lịch sử biến động kho

### Báo cáo
- Dashboard tổng quan
- Báo cáo doanh thu theo ngày

## API mới thêm

- `GET /api/products/low-stock?threshold=5`
- `GET /api/orders/status/{status}`
- `PATCH /api/products/{productId}/inventory/adjust`
- `GET /api/products/{productId}/inventory/history`
- `GET /api/reports/dashboard?lowStockThreshold=5`
- `GET /api/reports/sales-summary?from=2026-03-01&to=2026-03-31`

## Chạy project

1. Tạo database PostgreSQL.
2. Chạy file `database.sql`.
3. Sửa connection string trong `PhoneShop.API/appsettings.json`.
4. Restore package rồi chạy API.
5. Mở Swagger ở `/`.

