using PhoneShop.Core.Interfaces;
using PhoneShop.Core.Interfaces.Repositories;
using PhoneShop.Infrastructure.Data;
using PhoneShop.Infrastructure.Repositories;

namespace PhoneShop.Infrastructure.UnitOfWork;

/// <summary>
/// UnitOfWork: quản lý tất cả repository, đảm bảo mọi thay đổi
/// được commit trong 1 transaction duy nhất.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _ctx;

    private IProductRepository? _products;
    private ICategoryRepository? _categories;
    private ICustomerRepository? _customers;
    private IOrderRepository? _orders;

    public UnitOfWork(AppDbContext ctx) => _ctx = ctx;

    // Lazy init: chỉ tạo repository khi cần (tối ưu memory)
    public IProductRepository Products
        => _products ??= new ProductRepository(_ctx);

    public ICategoryRepository Categories
        => _categories ??= new CategoryRepository(_ctx);

    public ICustomerRepository Customers
        => _customers ??= new CustomerRepository(_ctx);

    public IOrderRepository Orders
        => _orders ??= new OrderRepository(_ctx);

    public async Task<int> SaveChangesAsync()
        => await _ctx.SaveChangesAsync();

    public void Dispose() => _ctx.Dispose();
}
