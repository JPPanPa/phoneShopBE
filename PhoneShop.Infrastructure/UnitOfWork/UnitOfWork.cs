using Microsoft.EntityFrameworkCore.Storage;
using PhoneShop.Core.Interfaces;
using PhoneShop.Core.Interfaces.Repositories;
using PhoneShop.Infrastructure.Data;

namespace PhoneShop.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _ctx;
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly ICustomerRepository _customers;
    private readonly IOrderRepository _orders;
    private readonly IInventoryTransactionRepository _inventoryTransactions;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(
        AppDbContext ctx,
        IProductRepository products,
        ICategoryRepository categories,
        ICustomerRepository customers,
        IOrderRepository orders,
        IInventoryTransactionRepository inventoryTransactions)
    {
        _ctx = ctx;
        _products = products;
        _categories = categories;
        _customers = customers;
        _orders = orders;
        _inventoryTransactions = inventoryTransactions;
    }

    public IProductRepository Products => _products;
    public ICategoryRepository Categories => _categories;
    public ICustomerRepository Customers => _customers;
    public IOrderRepository Orders => _orders;
    public IInventoryTransactionRepository InventoryTransactions => _inventoryTransactions;

    public async Task BeginTransactionAsync()
    {
        if (_transaction is not null)
            return;

        _transaction = await _ctx.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction is null)
            return;

        await _transaction.CommitAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction is null)
            return;

        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public Task<int> SaveChangesAsync() => _ctx.SaveChangesAsync();

    public void Dispose()
    {
        _transaction?.Dispose();
        _ctx.Dispose();
    }
}
