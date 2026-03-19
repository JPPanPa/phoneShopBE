using Microsoft.EntityFrameworkCore;
using PhoneShop.Core.Entities;
using PhoneShop.Core.Interfaces.Repositories;
using PhoneShop.Infrastructure.Data;

namespace PhoneShop.Infrastructure.Repositories;

//  Generic Repository 
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _ctx;
    protected readonly DbSet<T> _set;

    public Repository(AppDbContext ctx)
    {
        _ctx = ctx;
        _set = ctx.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id) => await _set.FindAsync(id);
    public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public void Update(T entity) => _set.Update(entity);
    public void Delete(T entity) => _set.Remove(entity);
}

//  Category Repository 
public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null)
        => await _ctx.Categories.AnyAsync(c =>
            c.Name.ToLower() == name.ToLower() &&
            (excludeId == null || c.Id != excludeId));
}

//  Product Repository 
public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId)
        => await _ctx.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId && p.IsActive)
            .ToListAsync();

    public async Task<IEnumerable<Product>> SearchAsync(string keyword)
        => await _ctx.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive &&
                        (p.Name.ToLower().Contains(keyword.ToLower()) ||
                         (p.Description != null && p.Description.ToLower().Contains(keyword.ToLower()))))
            .ToListAsync();

    public async Task<bool> HasSufficientStockAsync(Guid productId, int quantity)
    {
        var product = await _ctx.Products.FindAsync(productId);
        return product != null && product.Stock >= quantity;
    }

    public async Task UpdateStockAsync(Guid productId, int quantity)
    {
        var product = await _ctx.Products.FindAsync(productId);
        if (product != null)
        {
            product.Stock -= quantity;
            product.UpdatedAt = DateTime.UtcNow;
        }
    }

    public new async Task<IEnumerable<Product>> GetAllAsync()
        => await _ctx.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .ToListAsync();

    public new async Task<Product?> GetByIdAsync(Guid id)
        => await _ctx.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
}

//  Customer Repository 
public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<Customer?> GetByPhoneAsync(string phone)
        => await _ctx.Customers.FirstOrDefaultAsync(c => c.Phone == phone);

    public async Task<bool> PhoneExistsAsync(string phone, Guid? excludeId = null)
        => await _ctx.Customers.AnyAsync(c =>
            c.Phone == phone &&
            (excludeId == null || c.Id != excludeId));
}

//  Order Repository 
public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<Order?> GetOrderWithDetailsAsync(Guid orderId)
        => await _ctx.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);

    public async Task<IEnumerable<Order>> GetByCustomerAsync(Guid customerId)
        => await _ctx.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<IEnumerable<Order>> GetByStatusAsync(string status)
        => await _ctx.Orders
            .Include(o => o.Customer)
            .Where(o => o.Status == status)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public new async Task<IEnumerable<Order>> GetAllAsync()
        => await _ctx.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
}
