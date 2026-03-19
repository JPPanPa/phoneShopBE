using Microsoft.EntityFrameworkCore;
using PhoneShop.API.Middleware;
using PhoneShop.Application.Services;
using PhoneShop.Core.Interfaces;
using PhoneShop.Core.Interfaces.Services;
using PhoneShop.Infrastructure.Data;
using PhoneShop.Infrastructure.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// ===== Database (PostgreSQL + EF Core) =====
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== DI: Unit of Work =====
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ===== DI: Services =====
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// ===== Controllers + Swagger =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "PhoneShop API",
        Version = "v1",
        Description = "API cửa hàng bán điện thoại"
    });
});

// ===== CORS =====
builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p =>
        p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// ===== Middleware pipeline =====
app.UseMiddleware<ExceptionMiddleware>();
app.UseCors();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PhoneShop API v1");
    c.RoutePrefix = string.Empty; // Swagger hiện tại http://localhost:5203/
});

app.UseAuthorization();
app.MapControllers();

app.Run();