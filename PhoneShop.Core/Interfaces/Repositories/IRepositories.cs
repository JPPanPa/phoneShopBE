using PhoneShop.Core.DTOs;
using PhoneShop.Core.Entities;

namespace PhoneShop.Core.Interfaces.Repositories;

/// Giao diện repository chung cho các thao tác CRUD cơ bản.
public interface IRepository<T> where T : class
{
    /// Lấy thực thể theo khóa chính.
    Task<T?> GetByIdAsync(Guid id);

    /// Lấy tất cả các thực thể của kiểu tương ứng.
    Task<IEnumerable<T>> GetAllAsync();

    Task AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);
}

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId);
    Task<IEnumerable<Product>> SearchAsync(string keyword);
    Task<IEnumerable<Product>> GetLowStockAsync(int threshold);
    Task<bool> HasSufficientStockAsync(Guid productId, int quantity);
    Task UpdateStockAsync(Guid productId, int quantityDelta);
}

/// Giao diện repository cho các thao tác riêng của danh mục.
public interface ICategoryRepository : IRepository<Category>
{
    Task<bool> NameExistsAsync(string name, Guid? excludeId = null);
    Task<bool> HasActiveProductsAsync(Guid categoryId);
    Task<IEnumerable<CategoryDto>> GetAllWithProductCountAsync();
}

/// Giao diện repository cho các thao tác riêng của khách hàng.
public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByPhoneAsync(string phone);
    Task<bool> PhoneExistsAsync(string phone, Guid? excludeId = null);
    Task<bool> EmailExistsAsync(string email, Guid? excludeId = null);
}

/// Giao diện repository cho các thao tác riêng của đơn hàng.
public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetOrderWithDetailsAsync(Guid orderId);
    Task<IEnumerable<Order>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<Order>> GetByStatusAsync(string status);
    Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime? from, DateTime? to);
    Task<IEnumerable<SalesSummaryDto>> GetSalesSummaryAsync(DateTime? from, DateTime? to);
}


/// Giao diện repository cho các thao tác giao dịch tồn kho.
public interface IInventoryTransactionRepository : IRepository<InventoryTransaction>
{
    Task<IEnumerable<InventoryTransaction>> GetByProductAsync(Guid productId);
}
