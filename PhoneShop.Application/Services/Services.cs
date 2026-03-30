using PhoneShop.Core.DTOs;
using PhoneShop.Core.Entities;
using PhoneShop.Core.Exceptions;
using PhoneShop.Core.Interfaces;
using PhoneShop.Core.Interfaces.Services;

namespace PhoneShop.Application.Services;

// Dịch vụ xử lý các nghiệp vụ liên quan đến danh mục sản phẩm
public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;
    public CategoryService(IUnitOfWork uow) => _uow = uow;

    public Task<IEnumerable<CategoryDto>> GetAllAsync()
        => _uow.Categories.GetAllWithProductCountAsync();

    public async Task<CategoryDto?> GetByIdAsync(Guid id)
    {
        var c = await _uow.Categories.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Category), id);

        return new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ProductCount = c.Products.Count(p => p.IsActive)
        };
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        if (await _uow.Categories.NameExistsAsync(dto.Name))
            throw new ConflictException($"Danh mục '{dto.Name}' đã tồn tại.");

        var category = new Category
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim()
        };

        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ProductCount = 0
        };
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, UpdateCategoryDto dto)
    {
        var category = await _uow.Categories.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Category), id);

        if (await _uow.Categories.NameExistsAsync(dto.Name, id))
            throw new ConflictException($"Danh mục '{dto.Name}' đã tồn tại.");

        category.Name = dto.Name.Trim();
        category.Description = dto.Description?.Trim();
        _uow.Categories.Update(category);
        await _uow.SaveChangesAsync();

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ProductCount = category.Products.Count(p => p.IsActive)
        };
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await _uow.Categories.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Category), id);

        if (await _uow.Categories.HasActiveProductsAsync(id))
            throw new BadRequestException("Không thể xóa danh mục khi vẫn còn sản phẩm đang hoạt động.");

        _uow.Categories.Delete(category);
        await _uow.SaveChangesAsync();
    }
}

public class ProductService : IProductService
{
    // Dịch vụ xử lý các nghiệp vụ liên quan đến sản phẩm
    private readonly IUnitOfWork _uow;
    public ProductService(IUnitOfWork uow) => _uow = uow;

    private static ProductDto ToDto(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        Stock = p.Stock,
        ImageUrl = p.ImageUrl,
        IsActive = p.IsActive,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.Name ?? string.Empty,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt
    };

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
        => (await _uow.Products.GetAllAsync()).Select(ToDto);

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var product = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);
        return ToDto(product);
    }

    public async Task<IEnumerable<ProductDto>> SearchAsync(string keyword)
        => (await _uow.Products.SearchAsync(keyword.Trim())).Select(ToDto);

    public async Task<IEnumerable<ProductDto>> GetByCategoryAsync(Guid categoryId)
        => (await _uow.Products.GetByCategoryAsync(categoryId)).Select(ToDto);

    public async Task<IEnumerable<ProductDto>> GetLowStockAsync(int threshold)
        => (await _uow.Products.GetLowStockAsync(threshold)).Select(ToDto);

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        _ = await _uow.Categories.GetByIdAsync(dto.CategoryId)
            ?? throw new NotFoundException(nameof(Category), dto.CategoryId);

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            ImageUrl = dto.ImageUrl?.Trim(),
            CategoryId = dto.CategoryId,
            IsActive = true
        };

        await _uow.Products.AddAsync(product);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(product.Id) ?? ToDto(product);
    }

    public async Task<ProductDto> UpdateAsync(Guid id, UpdateProductDto dto)
    {
        var product = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);

        _ = await _uow.Categories.GetByIdAsync(dto.CategoryId)
            ?? throw new NotFoundException(nameof(Category), dto.CategoryId);

        product.Name = dto.Name.Trim();
        product.Description = dto.Description?.Trim();
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.ImageUrl = dto.ImageUrl?.Trim();
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        _uow.Products.Update(product);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(id) ?? ToDto(product);
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        _uow.Products.Update(product);
        await _uow.SaveChangesAsync();
    }
}

public class CustomerService : ICustomerService
{
    // Dịch vụ xử lý các nghiệp vụ liên quan đến khách hàng
    private readonly IUnitOfWork _uow;
    public CustomerService(IUnitOfWork uow) => _uow = uow;

    private static CustomerDto ToDto(Customer c) => new()
    {
        Id = c.Id,
        FullName = c.FullName,
        Phone = c.Phone,
        Email = c.Email,
        Address = c.Address,
        CreatedAt = c.CreatedAt
    };

    public async Task<IEnumerable<CustomerDto>> GetAllAsync()
        => (await _uow.Customers.GetAllAsync()).Select(ToDto);

    public async Task<CustomerDto?> GetByIdAsync(Guid id)
    {
        var customer = await _uow.Customers.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Customer), id);
        return ToDto(customer);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
    {
        if (await _uow.Customers.PhoneExistsAsync(dto.Phone))
            throw new ConflictException($"Số điện thoại '{dto.Phone}' đã được đăng ký.");

        if (!string.IsNullOrWhiteSpace(dto.Email) && await _uow.Customers.EmailExistsAsync(dto.Email))
            throw new ConflictException($"Email '{dto.Email}' đã được sử dụng.");

        var customer = new Customer
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email?.Trim(),
            Address = dto.Address?.Trim()
        };

        await _uow.Customers.AddAsync(customer);
        await _uow.SaveChangesAsync();
        return ToDto(customer);
    }

    public async Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerDto dto)
    {
        var customer = await _uow.Customers.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Customer), id);

        if (await _uow.Customers.PhoneExistsAsync(dto.Phone, id))
            throw new ConflictException($"Số điện thoại '{dto.Phone}' đã được sử dụng.");

        if (!string.IsNullOrWhiteSpace(dto.Email) && await _uow.Customers.EmailExistsAsync(dto.Email, id))
            throw new ConflictException($"Email '{dto.Email}' đã được sử dụng.");

        customer.FullName = dto.FullName.Trim();
        customer.Phone = dto.Phone.Trim();
        customer.Email = dto.Email?.Trim();
        customer.Address = dto.Address?.Trim();

        _uow.Customers.Update(customer);
        await _uow.SaveChangesAsync();
        return ToDto(customer);
    }
}

public class OrderService : IOrderService
{
    // Dịch vụ xử lý các nghiệp vụ liên quan đến đơn hàng
    private readonly IUnitOfWork _uow;
    public OrderService(IUnitOfWork uow) => _uow = uow;

    private static readonly IReadOnlyDictionary<string, string[]> AllowedTransitions = new Dictionary<string, string[]>
    {
        [OrderStatuses.Pending] = [OrderStatuses.Confirmed, OrderStatuses.Cancelled],
        [OrderStatuses.Confirmed] = [OrderStatuses.Shipping, OrderStatuses.Cancelled],
        [OrderStatuses.Shipping] = [OrderStatuses.Completed],
        [OrderStatuses.Completed] = [],
        [OrderStatuses.Cancelled] = []
    };

    private static OrderDto ToDto(Order order) => new()
    {
        Id = order.Id,
        CustomerId = order.CustomerId,
        CustomerName = order.Customer?.FullName ?? string.Empty,
        CustomerPhone = order.Customer?.Phone ?? string.Empty,
        OrderDate = order.OrderDate,
        TotalAmount = order.TotalAmount,
        Status = order.Status,
        Note = order.Note,
        Items = order.OrderItems.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? string.Empty,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            Subtotal = i.Subtotal
        }).ToList()
    };

    public async Task<IEnumerable<OrderDto>> GetAllAsync()
        => (await _uow.Orders.GetAllAsync()).Select(ToDto);

    public async Task<OrderDto?> GetByIdAsync(Guid id)
    {
        var order = await _uow.Orders.GetOrderWithDetailsAsync(id)
            ?? throw new NotFoundException(nameof(Order), id);
        return ToDto(order);
    }

    public async Task<IEnumerable<OrderDto>> GetByCustomerAsync(Guid customerId)
        => (await _uow.Orders.GetByCustomerAsync(customerId)).Select(ToDto);

    public async Task<IEnumerable<OrderDto>> GetByStatusAsync(string status)
        => (await _uow.Orders.GetByStatusAsync(status)).Select(ToDto);

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
    {
        _ = await _uow.Customers.GetByIdAsync(dto.CustomerId)
            ?? throw new NotFoundException(nameof(Customer), dto.CustomerId);

        var normalizedItems = dto.Items
            .GroupBy(x => x.ProductId)
            .Select(g => new CreateOrderItemDto
            {
                ProductId = g.Key,
                Quantity = g.Sum(x => x.Quantity)
            })
            .ToList();

        if (normalizedItems.Count == 0)
            throw new BadRequestException("Đơn hàng phải có ít nhất 1 sản phẩm hợp lệ.");

        var order = new Order
        {
            CustomerId = dto.CustomerId,
            Note = dto.Note?.Trim(),
            Status = OrderStatuses.Pending
        };

        var orderItems = new List<OrderItem>();
        decimal total = 0;

        await _uow.BeginTransactionAsync();
        try
        {
            foreach (var itemDto in normalizedItems)
            {
                var product = await _uow.Products.GetByIdAsync(itemDto.ProductId)
                    ?? throw new NotFoundException(nameof(Product), itemDto.ProductId);

                if (!product.IsActive)
                    throw new BadRequestException($"Sản phẩm '{product.Name}' đã ngừng kinh doanh.");

                if (!await _uow.Products.HasSufficientStockAsync(itemDto.ProductId, itemDto.Quantity))
                    throw new OutOfStockException(product.Name);

                var stockBefore = product.Stock;
                await _uow.Products.UpdateStockAsync(product.Id, -itemDto.Quantity);

                orderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.Price
                });

                total += itemDto.Quantity * product.Price;

                await _uow.InventoryTransactions.AddAsync(new InventoryTransaction
                {
                    ProductId = product.Id,
                    QuantityChange = -itemDto.Quantity,
                    StockBefore = stockBefore,
                    StockAfter = stockBefore - itemDto.Quantity,
                    TransactionType = InventoryTransactionTypes.OrderCreated,
                    ReferenceId = order.Id,
                    Note = $"Tạo đơn hàng {order.Id}"
                });
            }

            order.TotalAmount = total;
            order.OrderItems = orderItems;

            await _uow.Orders.AddAsync(order);
            await _uow.SaveChangesAsync();
            await _uow.CommitTransactionAsync();
        }
        catch
        {
            await _uow.RollbackTransactionAsync();
            throw;
        }

        return await GetByIdAsync(order.Id) ?? ToDto(order);
    }

    public async Task<OrderDto> UpdateStatusAsync(Guid id, string status)
    {
        var order = await _uow.Orders.GetOrderWithDetailsAsync(id)
            ?? throw new NotFoundException(nameof(Order), id);

        if (!OrderStatuses.All.Contains(status))
            throw new BadRequestException($"Trạng thái '{status}' không hợp lệ.");

        if (order.Status == status)
            throw new BadRequestException("Đơn hàng đã ở trạng thái này.");

        if (!AllowedTransitions.TryGetValue(order.Status, out var nextStatuses) || !nextStatuses.Contains(status))
            throw new BadRequestException($"Không thể chuyển trạng thái từ '{order.Status}' sang '{status}'.");

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        _uow.Orders.Update(order);
        await _uow.SaveChangesAsync();
        return ToDto(order);
    }

    public async Task CancelAsync(Guid id)
    {
        var order = await _uow.Orders.GetOrderWithDetailsAsync(id)
            ?? throw new NotFoundException(nameof(Order), id);

        if (order.Status == OrderStatuses.Completed)
            throw new BadRequestException("Không thể hủy đơn hàng đã hoàn thành.");

        if (order.Status == OrderStatuses.Cancelled)
            throw new BadRequestException("Đơn hàng đã bị hủy trước đó.");

        await _uow.BeginTransactionAsync();
        try
        {
            foreach (var item in order.OrderItems)
            {
                var product = await _uow.Products.GetByIdAsync(item.ProductId)
                    ?? throw new NotFoundException(nameof(Product), item.ProductId);

                var stockBefore = product.Stock;
                await _uow.Products.UpdateStockAsync(product.Id, item.Quantity);

                await _uow.InventoryTransactions.AddAsync(new InventoryTransaction
                {
                    ProductId = product.Id,
                    QuantityChange = item.Quantity,
                    StockBefore = stockBefore,
                    StockAfter = stockBefore + item.Quantity,
                    TransactionType = InventoryTransactionTypes.OrderCancelled,
                    ReferenceId = order.Id,
                    Note = $"Hủy đơn hàng {order.Id}"
                });
            }

            order.Status = OrderStatuses.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;
            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();
            await _uow.CommitTransactionAsync();
        }
        catch
        {
            await _uow.RollbackTransactionAsync();
            throw;
        }
    }
}

public class InventoryService : IInventoryService
{
    // Dịch vụ xử lý các nghiệp vụ tồn kho và điều chỉnh lượng hàng
    private readonly IUnitOfWork _uow;
    public InventoryService(IUnitOfWork uow) => _uow = uow;

    public async Task<ProductDto> AdjustStockAsync(Guid productId, StockAdjustmentDto dto)
    {
        var product = await _uow.Products.GetByIdAsync(productId)
            ?? throw new NotFoundException(nameof(Product), productId);

        var action = dto.Action.Trim().ToLowerInvariant();
        if (action is not ("increase" or "decrease"))
            throw new BadRequestException("Action chỉ chấp nhận increase hoặc decrease.");

        var stockBefore = product.Stock;
        var delta = action == "increase" ? dto.Quantity : -dto.Quantity;

        if (stockBefore + delta < 0)
            throw new BadRequestException("Không thể giảm tồn kho xuống dưới 0.");

        await _uow.BeginTransactionAsync();
        try
        {
            await _uow.Products.UpdateStockAsync(productId, delta);

            await _uow.InventoryTransactions.AddAsync(new InventoryTransaction
            {
                ProductId = productId,
                QuantityChange = delta,
                StockBefore = stockBefore,
                StockAfter = stockBefore + delta,
                TransactionType = InventoryTransactionTypes.StockAdjustment,
                Note = dto.Note
            });

            await _uow.SaveChangesAsync();
            await _uow.CommitTransactionAsync();
        }
        catch
        {
            await _uow.RollbackTransactionAsync();
            throw;
        }

        var updated = await _uow.Products.GetByIdAsync(productId)
            ?? throw new NotFoundException(nameof(Product), productId);

        return new ProductDto
        {
            Id = updated.Id,
            Name = updated.Name,
            Description = updated.Description,
            Price = updated.Price,
            Stock = updated.Stock,
            ImageUrl = updated.ImageUrl,
            IsActive = updated.IsActive,
            CategoryId = updated.CategoryId,
            CategoryName = updated.Category?.Name ?? string.Empty,
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt
        };
    }

    public async Task<IEnumerable<InventoryTransactionDto>> GetHistoryByProductAsync(Guid productId)
    {
        _ = await _uow.Products.GetByIdAsync(productId)
            ?? throw new NotFoundException(nameof(Product), productId);

        var list = await _uow.InventoryTransactions.GetByProductAsync(productId);
        return list.Select(x => new InventoryTransactionDto
        {
            Id = x.Id,
            ProductId = x.ProductId,
            ProductName = x.Product?.Name ?? string.Empty,
            QuantityChange = x.QuantityChange,
            StockBefore = x.StockBefore,
            StockAfter = x.StockAfter,
            TransactionType = x.TransactionType,
            Note = x.Note,
            ReferenceId = x.ReferenceId,
            CreatedAt = x.CreatedAt
        });
    }
}

public class ReportService : IReportService
{
    // Dịch vụ tạo báo cáo tổng quan và thống kê
    private readonly IUnitOfWork _uow;
    public ReportService(IUnitOfWork uow) => _uow = uow;

    public async Task<DashboardSummaryDto> GetDashboardAsync(int lowStockThreshold)
    {
        var products = (await _uow.Products.GetAllAsync()).ToList();
        var customers = (await _uow.Customers.GetAllAsync()).ToList();
        var orders = (await _uow.Orders.GetAllAsync()).ToList();
        var lowStock = (await _uow.Products.GetLowStockAsync(lowStockThreshold)).ToList();

        return new DashboardSummaryDto
        {
            TotalProducts = products.Count,
            ActiveProducts = products.Count(x => x.IsActive),
            TotalCustomers = customers.Count,
            TotalOrders = orders.Count,
            PendingOrders = orders.Count(x => x.Status == OrderStatuses.Pending),
            TotalRevenue = orders.Where(x => x.Status == OrderStatuses.Completed).Sum(x => x.TotalAmount),
            LowStockProducts = lowStock.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name ?? string.Empty,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
        };
    }

    public Task<IEnumerable<SalesSummaryDto>> GetSalesSummaryAsync(DateTime? from, DateTime? to)
        => _uow.Orders.GetSalesSummaryAsync(from, to);
}
