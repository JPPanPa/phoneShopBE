using Microsoft.AspNetCore.Mvc;
using PhoneShop.Core.DTOs;
using PhoneShop.Core.Interfaces.Services;

namespace PhoneShop.API.Controllers;

// Controller quản lý các danh mục sản phẩm
[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;
    public CategoriesController(ICategoryService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(ApiResponse<IEnumerable<CategoryDto>>.Ok(await _service.GetAllAsync()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(ApiResponse<CategoryDto>.Ok((await _service.GetByIdAsync(id))!));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var data = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id }, ApiResponse<CategoryDto>.Ok(data, "Tạo danh mục thành công"));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryDto dto)
        => Ok(ApiResponse<CategoryDto>.Ok(await _service.UpdateAsync(id, dto), "Cập nhật thành công"));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Đã xóa", "Xóa thành công"));
    }
}

// Controller quản lý các sản phẩm và truy vấn liên quan đến sản phẩm
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    public ProductsController(IProductService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(await _service.GetAllAsync()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(ApiResponse<ProductDto>.Ok((await _service.GetByIdAsync(id))!));

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(ApiResponse<string>.Fail("Từ khóa không được để trống"));

        return Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(await _service.SearchAsync(keyword)));
    }

    [HttpGet("category/{categoryId:guid}")]
    public async Task<IActionResult> GetByCategory(Guid categoryId)
        => Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(await _service.GetByCategoryAsync(categoryId)));

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 5)
        => Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(await _service.GetLowStockAsync(threshold)));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var data = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id }, ApiResponse<ProductDto>.Ok(data, "Tạo sản phẩm thành công"));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto dto)
        => Ok(ApiResponse<ProductDto>.Ok(await _service.UpdateAsync(id, dto), "Cập nhật thành công"));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Đã xóa", "Xóa thành công"));
    }
}

// Controller quản lý khách hàng
[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;
    public CustomersController(ICustomerService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(ApiResponse<IEnumerable<CustomerDto>>.Ok(await _service.GetAllAsync()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(ApiResponse<CustomerDto>.Ok((await _service.GetByIdAsync(id))!));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto)
    {
        var data = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id }, ApiResponse<CustomerDto>.Ok(data, "Tạo khách hàng thành công"));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerDto dto)
        => Ok(ApiResponse<CustomerDto>.Ok(await _service.UpdateAsync(id, dto), "Cập nhật thành công"));
}

// Controller quản lý đơn hàng và trạng thái đơn hàng
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    public OrdersController(IOrderService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(await _service.GetAllAsync()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(ApiResponse<OrderDto>.Ok((await _service.GetByIdAsync(id))!));

    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetByCustomer(Guid customerId)
        => Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(await _service.GetByCustomerAsync(customerId)));

    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(string status)
        => Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(await _service.GetByStatusAsync(status)));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        var data = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id }, ApiResponse<OrderDto>.Ok(data, "Đặt hàng thành công"));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto dto)
        => Ok(ApiResponse<OrderDto>.Ok(await _service.UpdateStatusAsync(id, dto.Status), "Cập nhật trạng thái thành công"));

    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await _service.CancelAsync(id);
        return Ok(ApiResponse<string>.Ok("Đã hủy", "Hủy đơn hàng thành công"));
    }
}

// Controller quản lý tồn kho cho từng sản phẩm
[ApiController]
[Route("api/products/{productId:guid}/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _service;
    public InventoryController(IInventoryService service) => _service = service;

    [HttpPatch("adjust")]
    public async Task<IActionResult> AdjustStock(Guid productId, [FromBody] StockAdjustmentDto dto)
        => Ok(ApiResponse<ProductDto>.Ok(await _service.AdjustStockAsync(productId, dto), "Điều chỉnh tồn kho thành công"));

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(Guid productId)
        => Ok(ApiResponse<IEnumerable<InventoryTransactionDto>>.Ok(await _service.GetHistoryByProductAsync(productId)));
}

// Controller cung cấp các báo cáo tổng quan và doanh số
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;
    public ReportsController(IReportService service) => _service = service;

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard([FromQuery] int lowStockThreshold = 5)
        => Ok(ApiResponse<DashboardSummaryDto>.Ok(await _service.GetDashboardAsync(lowStockThreshold)));

    [HttpGet("sales-summary")]
    public async Task<IActionResult> SalesSummary([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        => Ok(ApiResponse<IEnumerable<SalesSummaryDto>>.Ok(await _service.GetSalesSummaryAsync(from, to)));
}
