using Microsoft.AspNetCore.Mvc;
using PhoneShop.Core.DTOs;
using PhoneShop.Core.Interfaces.Services;

namespace PhoneShop.API.Controllers;

//  CATEGORIES CONTROLLER 
[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;
    public CategoriesController(ICategoryService service) => _service = service;

    /// <summary>Lấy tất cả danh mục</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _service.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<CategoryDto>>.Ok(data));
    }

    /// <summary>Lấy danh mục theo ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var data = await _service.GetByIdAsync(id);
        return Ok(ApiResponse<CategoryDto>.Ok(data!));
    }

    /// <summary>Tạo danh mục mới</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var data = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id },
            ApiResponse<CategoryDto>.Ok(data, "Tạo danh mục thành công"));
    }

    /// <summary>Cập nhật danh mục</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryDto dto)
    {
        var data = await _service.UpdateAsync(id, dto);
        return Ok(ApiResponse<CategoryDto>.Ok(data, "Cập nhật thành công"));
    }

    /// <summary>Xóa danh mục</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Đã xóa", "Xóa thành công"));
    }
}

//  PRODUCTS CONTROLLER 
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    public ProductsController(IProductService service) => _service = service;

    /// <summary>Lấy tất cả sản phẩm</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(await _service.GetAllAsync()));

    /// <summary>Lấy sản phẩm theo ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(ApiResponse<ProductDto>.Ok((await _service.GetByIdAsync(id))!));

    /// <summary>Tìm kiếm sản phẩm theo tên/mô tả</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(ApiResponse<string>.Fail("Từ khóa không được để trống"));
        var data = await _service.SearchAsync(keyword);
        return Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(data));
    }

    /// <summary>Lấy sản phẩm theo danh mục</summary>
    [HttpGet("category/{categoryId:guid}")]
    public async Task<IActionResult> GetByCategory(Guid categoryId)
        => Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(await _service.GetByCategoryAsync(categoryId)));

    /// <summary>Tạo sản phẩm mới</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var data = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id },
            ApiResponse<ProductDto>.Ok(data, "Tạo sản phẩm thành công"));
    }

    /// <summary>Cập nhật sản phẩm</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto dto)
        => Ok(ApiResponse<ProductDto>.Ok(await _service.UpdateAsync(id, dto), "Cập nhật thành công"));

    /// <summary>Xóa sản phẩm (soft delete)</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<string>.Ok("Đã xóa", "Xóa thành công"));
    }
}

//  CUSTOMERS CONTROLLER 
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
        return CreatedAtAction(nameof(GetById), new { id = data.Id },
            ApiResponse<CustomerDto>.Ok(data, "Tạo khách hàng thành công"));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerDto dto)
        => Ok(ApiResponse<CustomerDto>.Ok(await _service.UpdateAsync(id, dto), "Cập nhật thành công"));
}

//  ORDERS CONTROLLER 
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    public OrdersController(IOrderService service) => _service = service;

    /// <summary>Lấy tất cả đơn hàng</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(await _service.GetAllAsync()));

    /// <summary>Lấy đơn hàng theo ID (kèm chi tiết)</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(ApiResponse<OrderDto>.Ok((await _service.GetByIdAsync(id))!));

    /// <summary>Lấy đơn hàng theo khách hàng</summary>
    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetByCustomer(Guid customerId)
        => Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(await _service.GetByCustomerAsync(customerId)));

    /// <summary>Tạo đơn hàng mới</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        var data = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id },
            ApiResponse<OrderDto>.Ok(data, "Đặt hàng thành công"));
    }

    /// <summary>Cập nhật trạng thái đơn hàng</summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto dto)
        => Ok(ApiResponse<OrderDto>.Ok(await _service.UpdateStatusAsync(id, dto.Status), "Cập nhật trạng thái thành công"));

    /// <summary>Hủy đơn hàng</summary>
    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await _service.CancelAsync(id);
        return Ok(ApiResponse<string>.Ok("Đã hủy", "Hủy đơn hàng thành công"));
    }
}
