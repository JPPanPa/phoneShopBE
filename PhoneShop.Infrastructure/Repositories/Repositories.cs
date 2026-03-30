using Microsoft.EntityFrameworkCore;
using PhoneShop.Core.DTOs;
using PhoneShop.Core.Entities;
using PhoneShop.Core.Interfaces.Repositories;
using PhoneShop.Infrastructure.Data;

namespace PhoneShop.Infrastructure.Repositories;

// Repository cơ bản dùng chung cho mọi entity.
// Cung cấp các phương thức CRUD đơn giản và tái sử dụng DbContext.
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext Ctx;
    protected readonly DbSet<T> Set;

    public Repository(AppDbContext ctx)
    {
        Ctx = ctx;
        Set = ctx.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id) => await Set.FindAsync(id);
    public virtual async Task<IEnumerable<T>> GetAllAsync() => await Set.ToListAsync();
    public async Task AddAsync(T entity) => await Set.AddAsync(entity);
    public void Update(T entity) => Set.Update(entity);
    public void Delete(T entity) => Set.Remove(entity);
}

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    // Repository dành riêng cho Category, mở rộng chức năng tìm kiếm và kiểm tra ràng buộc.
    public CategoryRepository(AppDbContext ctx) : base(ctx) { }

    public override async Task<Category?> GetByIdAsync(Guid id)
        => await Ctx.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

    public override async Task<IEnumerable<Category>> GetAllAsync()
        => await Ctx.Categories
            .Include(c => c.Products)
            .OrderBy(c => c.Name)
            .ToListAsync();

    public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null)
        => await Ctx.Categories.AnyAsync(c =>
            c.Name.ToLower() == name.Trim().ToLower() &&
            (excludeId == null || c.Id != excludeId));

    public async Task<bool> HasActiveProductsAsync(Guid categoryId)
        => await Ctx.Products.AnyAsync(p => p.CategoryId == categoryId && p.IsActive);

    public async Task<IEnumerable<CategoryDto>> GetAllWithProductCountAsync()
        => await Ctx.Categories
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ProductCount = c.Products.Count(p => p.IsActive)
            })
            .OrderBy(c => c.Name)
            .ToListAsync();
}

public class ProductRepository : Repository<Product>, IProductRepository
{
    // Repository dành cho Product, xử lý tìm kiếm, lọc và cập nhật tồn kho.
    public ProductRepository(AppDbContext ctx) : base(ctx) { }

    public override async Task<Product?> GetByIdAsync(Guid id)
        => await Ctx.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

    public override async Task<IEnumerable<Product>> GetAllAsync()
        => await Ctx.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId)
        => await Ctx.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId && p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Product>> SearchAsync(string keyword)
    {
        var normalized = keyword.Trim().ToLower();
        return await Ctx.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive &&
                        (p.Name.ToLower().Contains(normalized) ||
                         (p.Description != null && p.Description.ToLower().Contains(normalized))))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetLowStockAsync(int threshold)
        => await Ctx.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.Stock <= threshold)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Name)
            .ToListAsync();

    public async Task<bool> HasSufficientStockAsync(Guid productId, int quantity)
    {
        var product = await Ctx.Products.FindAsync(productId);
        return product is not null && product.Stock >= quantity;
    }

    public async Task UpdateStockAsync(Guid productId, int quantityDelta)
    {
        var product = await Ctx.Products.FindAsync(productId);
        if (product is null)
            return;

        product.Stock += quantityDelta;
        product.UpdatedAt = DateTime.UtcNow;
    }
}

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    // Repository dành cho Customer, xử lý kiểm tra trùng số điện thoại và email.
    public CustomerRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<Customer?> GetByPhoneAsync(string phone)
        => await Ctx.Customers.FirstOrDefaultAsync(c => c.Phone == phone);

    public async Task<bool> PhoneExistsAsync(string phone, Guid? excludeId = null)
        => await Ctx.Customers.AnyAsync(c =>
            c.Phone == phone.Trim() && (excludeId == null || c.Id != excludeId));

    public async Task<bool> EmailExistsAsync(string email, Guid? excludeId = null)
        => await Ctx.Customers.AnyAsync(c =>
            c.Email != null && c.Email.ToLower() == email.Trim().ToLower() &&
            (excludeId == null || c.Id != excludeId));
}

public class OrderRepository : Repository<Order>, IOrderRepository
{
    // Repository dành cho Order, lấy đơn hàng kèm chi tiết và báo cáo doanh thu.
    public OrderRepository(AppDbContext ctx) : base(ctx) { }

    public override async Task<IEnumerable<Order>> GetAllAsync()
        => await Ctx.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<Order?> GetOrderWithDetailsAsync(Guid orderId)
        => await Ctx.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);

    public async Task<IEnumerable<Order>> GetByCustomerAsync(Guid customerId)
        => await Ctx.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<IEnumerable<Order>> GetByStatusAsync(string status)
        => await Ctx.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .Where(o => o.Status == status)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime? from, DateTime? to)
    {
        var query = Ctx.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .AsQueryable();

        if (from.HasValue)
            query = query.Where(o => o.OrderDate >= from.Value);
        if (to.HasValue)
            query = query.Where(o => o.OrderDate <= to.Value);

        return await query.OrderByDescending(o => o.OrderDate).ToListAsync();
    }

    public async Task<IEnumerable<SalesSummaryDto>> GetSalesSummaryAsync(DateTime? from, DateTime? to)
    {
        var query = Ctx.Orders.Where(o => o.Status == OrderStatuses.Completed).AsQueryable();

        if (from.HasValue)
            query = query.Where(o => o.OrderDate >= from.Value);
        if (to.HasValue)
            query = query.Where(o => o.OrderDate <= to.Value);

        return await query
            .GroupBy(o => o.OrderDate.Date)
            .Select(g => new SalesSummaryDto
            {
                Date = g.Key,
                OrderCount = g.Count(),
                Revenue = g.Sum(x => x.TotalAmount)
            })
            .OrderBy(x => x.Date)
            .ToListAsync();
    }
}

public class InventoryTransactionRepository : Repository<InventoryTransaction>, IInventoryTransactionRepository
{
    // Repository dành cho lịch sử giao dịch tồn kho.
    public InventoryTransactionRepository(AppDbContext ctx) : base(ctx) { }

    public override async Task<IEnumerable<InventoryTransaction>> GetAllAsync()
        => await Ctx.InventoryTransactions
            .Include(x => x.Product)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<InventoryTransaction>> GetByProductAsync(Guid productId)
        => await Ctx.InventoryTransactions
            .Include(x => x.Product)
            .Where(x => x.ProductId == productId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
}
