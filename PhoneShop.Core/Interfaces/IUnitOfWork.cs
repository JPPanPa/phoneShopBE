using PhoneShop.Core.Interfaces.Repositories;

namespace PhoneShop.Core.Interfaces;

/// <summary>
/// Unit of Work: gom tất cả repository lại, đảm bảo transaction nhất quán.
/// Mọi thao tác DB đều commit một lần qua SaveChangesAsync().
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    ICustomerRepository Customers { get; }
    IOrderRepository Orders { get; }

    Task<int> SaveChangesAsync();
}
