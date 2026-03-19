using PhoneShop.Core.Entities;

namespace PhoneShop.Core.Interfaces.Repositories;

//  Generic Repository 
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}

//  Product Repository 
public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId);
    Task<IEnumerable<Product>> SearchAsync(string keyword);
    Task<bool> HasSufficientStockAsync(Guid productId, int quantity);
    Task UpdateStockAsync(Guid productId, int quantity); // trừ tồn kho
}

//  Category Repository 
public interface ICategoryRepository : IRepository<Category>
{
    Task<bool> NameExistsAsync(string name, Guid? excludeId = null);
}

//  Customer Repository 
public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByPhoneAsync(string phone);
    Task<bool> PhoneExistsAsync(string phone, Guid? excludeId = null);
}

//  Order Repository 
public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetOrderWithDetailsAsync(Guid orderId);
    Task<IEnumerable<Order>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<Order>> GetByStatusAsync(string status);
}
