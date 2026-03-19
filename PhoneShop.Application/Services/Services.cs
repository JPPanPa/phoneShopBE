using PhoneShop.Core.DTOs;
using PhoneShop.Core.Entities;
using PhoneShop.Core.Exceptions;
using PhoneShop.Core.Interfaces;
using PhoneShop.Core.Interfaces.Services;

namespace PhoneShop.Application.Services;

//  CATEGORY SERVICE 
public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;
    public CategoryService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var list = await _uow.Categories.GetAllAsync();
        return list.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ProductCount = c.Products.Count
        });
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid id)
    {
        var c = await _uow.Categories.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Category), id);
        return new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description };
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        if (await _uow.Categories.NameExistsAsync(dto.Name))
            throw new ConflictException($"Danh mục '{dto.Name}' đã tồn tại.");

        var category = new Category { Name = dto.Name, Description = dto.Description };
        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();

        return new CategoryDto { Id = category.Id, Name = category.Name, Description = category.Description };
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, UpdateCategoryDto dto)
    {
        var category = await _uow.Categories.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Category), id);

        if (await _uow.Categories.NameExistsAsync(dto.Name, id))
            throw new ConflictException($"Danh mục '{dto.Name}' đã tồn tại.");

        category.Name = dto.Name;
        category.Description = dto.Description;
        _uow.Categories.Update(category);
        await _uow.SaveChangesAsync();

        return new CategoryDto { Id = category.Id, Name = category.Name, Description = category.Description };
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await _uow.Categories.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Category), id);
        _uow.Categories.Delete(category);
        await _uow.SaveChangesAsync();
    }
}

//  PRODUCT SERVICE 
public class ProductService : IProductService
{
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
        var p = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);
        return ToDto(p);
    }

    public async Task<IEnumerable<ProductDto>> SearchAsync(string keyword)
        => (await _uow.Products.SearchAsync(keyword)).Select(ToDto);

    public async Task<IEnumerable<ProductDto>> GetByCategoryAsync(Guid categoryId)
        => (await _uow.Products.GetByCategoryAsync(categoryId)).Select(ToDto);

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        _ = await _uow.Categories.GetByIdAsync(dto.CategoryId)
            ?? throw new NotFoundException(nameof(Category), dto.CategoryId);

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            ImageUrl = dto.ImageUrl,
            CategoryId = dto.CategoryId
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

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.ImageUrl = dto.ImageUrl;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        _uow.Products.Update(product);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(product.Id) ?? ToDto(product);
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);
        // Soft delete
        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        _uow.Products.Update(product);
        await _uow.SaveChangesAsync();
    }
}

//  CUSTOMER SERVICE 
public class CustomerService : ICustomerService
{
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
        var c = await _uow.Customers.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Customer), id);
        return ToDto(c);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
    {
        if (await _uow.Customers.PhoneExistsAsync(dto.Phone))
            throw new ConflictException($"Số điện thoại '{dto.Phone}' đã được đăng ký.");

        var customer = new Customer
        {
            FullName = dto.FullName,
            Phone = dto.Phone,
            Email = dto.Email,
            Address = dto.Address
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

        customer.FullName = dto.FullName;
        customer.Phone = dto.Phone;
        customer.Email = dto.Email;
        customer.Address = dto.Address;

        _uow.Customers.Update(customer);
        await _uow.SaveChangesAsync();
        return ToDto(customer);
    }
}

//  ORDER SERVICE 
public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;
    public OrderService(IUnitOfWork uow) => _uow = uow;

    private static OrderDto ToDto(Order o) => new()
    {
        Id = o.Id,
        CustomerId = o.CustomerId,
        CustomerName = o.Customer?.FullName ?? string.Empty,
        CustomerPhone = o.Customer?.Phone ?? string.Empty,
        OrderDate = o.OrderDate,
        TotalAmount = o.TotalAmount,
        Status = o.Status,
        Note = o.Note,
        Items = o.OrderItems.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? string.Empty,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            Subtotal = i.Quantity * i.UnitPrice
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

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
    {
        // Kiểm tra khách hàng
        _ = await _uow.Customers.GetByIdAsync(dto.CustomerId)
            ?? throw new NotFoundException(nameof(Customer), dto.CustomerId);

        var order = new Order
        {
            CustomerId = dto.CustomerId,
            Note = dto.Note,
            Status = "Pending"
        };

        decimal total = 0;
        var items = new List<OrderItem>();

        foreach (var itemDto in dto.Items)
        {
            var product = await _uow.Products.GetByIdAsync(itemDto.ProductId)
                ?? throw new NotFoundException(nameof(Product), itemDto.ProductId);

            if (!await _uow.Products.HasSufficientStockAsync(itemDto.ProductId, itemDto.Quantity))
                throw new OutOfStockException(product.Name);

            var item = new OrderItem
            {
                OrderId = order.Id,
                ProductId = itemDto.ProductId,
                Quantity = itemDto.Quantity,
                UnitPrice = product.Price
            };
            items.Add(item);
            total += item.Quantity * item.UnitPrice;

            // Trừ tồn kho
            await _uow.Products.UpdateStockAsync(itemDto.ProductId, itemDto.Quantity);
        }

        order.TotalAmount = total;
        order.OrderItems = items;

        await _uow.Orders.AddAsync(order);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(order.Id) ?? ToDto(order);
    }

    public async Task<OrderDto> UpdateStatusAsync(Guid id, string status)
    {
        var order = await _uow.Orders.GetOrderWithDetailsAsync(id)
            ?? throw new NotFoundException(nameof(Order), id);

        var validStatuses = new[] { "Pending", "Confirmed", "Shipping", "Completed", "Cancelled" };
        if (!validStatuses.Contains(status))
            throw new BadRequestException($"Trạng thái '{status}' không hợp lệ.");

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

        if (order.Status == "Completed")
            throw new BadRequestException("Không thể hủy đơn hàng đã hoàn thành.");

        // Hoàn lại tồn kho
        foreach (var item in order.OrderItems)
        {
            var product = await _uow.Products.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                product.Stock += item.Quantity;
                _uow.Products.Update(product);
            }
        }

        order.Status = "Cancelled";
        order.UpdatedAt = DateTime.UtcNow;
        _uow.Orders.Update(order);
        await _uow.SaveChangesAsync();
    }
}
