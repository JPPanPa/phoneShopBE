using System.Net;
using System.Text.Json;
using PhoneShop.Core.DTOs;
using PhoneShop.Core.Exceptions;

namespace PhoneShop.API.Middleware;

/// <summary>
/// Middleware bắt tất cả exception toàn cục,
/// trả về response chuẩn ApiResponse thay vì lỗi 500 mặc định.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = ex switch
        {
            NotFoundException e      => (HttpStatusCode.NotFound,           e.Message),
            BadRequestException e    => (HttpStatusCode.BadRequest,         e.Message),
            ConflictException e      => (HttpStatusCode.Conflict,           e.Message),
            OutOfStockException e    => (HttpStatusCode.UnprocessableEntity, e.Message),
            _                        => (HttpStatusCode.InternalServerError, "Đã xảy ra lỗi hệ thống.")
        };

        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse<object>.Fail(message);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
