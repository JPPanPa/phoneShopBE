using PhoneShop.API.Middleware;
using PhoneShop.Application.Extensions;
using PhoneShop.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký DI: tầng hạ tầng, DB, UnitOfWork và repositories
builder.Services.AddInfrastructure(builder.Configuration);

// Đăng ký DI: dịch vụ ứng dụng và logic nghiệp vụ
builder.Services.AddApplication();

// Đăng ký controller, OpenAPI và Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "PhoneShop API",
        Version = "v1",
        Description = "API cửa hàng bán điện thoại với Repository, Unit of Work, DI, Inventory và Reporting"
    });
});

// Cấu hình CORS cho phép mọi nguồn, header và phương thức
builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// Middleware bắt lỗi toàn cục và trả về ApiResponse chuẩn
app.UseMiddleware<ExceptionMiddleware>();

// Kích hoạt CORS
app.UseCors();

// Bật Swagger và giao diện người dùng Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PhoneShop API v1");
    c.RoutePrefix = string.Empty;
});

app.UseAuthorization();
app.MapControllers();
app.Run();
