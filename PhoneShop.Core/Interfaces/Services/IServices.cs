using PhoneShop.Core.DTOs;

namespace PhoneShop.Core.Interfaces.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<ProductDto>> SearchAsync(string keyword);
    Task<IEnumerable<ProductDto>> GetByCategoryAsync(Guid categoryId);
    Task<IEnumerable<ProductDto>> GetLowStockAsync(int threshold);
    Task<ProductDto> CreateAsync(CreateProductDto dto);
    Task<ProductDto> UpdateAsync(Guid id, UpdateProductDto dto);
    Task DeleteAsync(Guid id);
}

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(Guid id);
    Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
    Task<CategoryDto> UpdateAsync(Guid id, UpdateCategoryDto dto);
    Task DeleteAsync(Guid id);
}

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetAllAsync();
    Task<CustomerDto?> GetByIdAsync(Guid id);
    Task<CustomerDto> CreateAsync(CreateCustomerDto dto);
    Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerDto dto);
}

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetAllAsync();
    Task<OrderDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<OrderDto>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<OrderDto>> GetByStatusAsync(string status);
    Task<OrderDto> CreateAsync(CreateOrderDto dto);
    Task<OrderDto> UpdateStatusAsync(Guid id, string status);
    Task CancelAsync(Guid id);
}

public interface IInventoryService
{
    Task<ProductDto> AdjustStockAsync(Guid productId, StockAdjustmentDto dto);
    Task<IEnumerable<InventoryTransactionDto>> GetHistoryByProductAsync(Guid productId);
}

public interface IReportService
{
    Task<DashboardSummaryDto> GetDashboardAsync(int lowStockThreshold);
    Task<IEnumerable<SalesSummaryDto>> GetSalesSummaryAsync(DateTime? from, DateTime? to);
}
