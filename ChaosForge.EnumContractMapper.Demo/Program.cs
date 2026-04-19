using ChaosForge.EnumContractMapper.Demo.Data;
using ChaosForge.EnumContractMapper.Demo.Dtos;
using ChaosForge.EnumContractMapper.Demo.Entities;
using ChaosForge.EnumContractMapper.Demo.Enums;
using ChaosForge.EnumContractMapper.Demo.Extensions;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.AddEnumContractMapperConverters());

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

var logger = app.Logger;

// Log 4xx/5xx responses
app.Use(async (context, next) =>
{
    await next();
    if (context.Response.StatusCode >= 400)
    {
        logger.LogWarning("Request {Method} {Path} returned {StatusCode}",
            context.Request.Method, context.Request.Path, context.Response.StatusCode);
    }
});

// Auto-migrate on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    logger.LogInformation("Applying database migrations...");
    db.Database.Migrate();
    logger.LogInformation("Database migrations applied");
}

// --- Orders endpoints ---

app.MapGet("/api/orders", async (AppDbContext db) =>
{
    logger.LogInformation("Fetching all orders");
    List<Order> orders = await db.Orders.ToListAsync();
    logger.LogInformation("Returned {Count} orders", orders.Count);
    return orders.Select(u => u.ToResponseDto()).ToList();
});

app.MapGet("/api/orders/{id:int}", async (int id, AppDbContext db) =>
{
    logger.LogInformation("Fetching order {OrderId}", id);
    var order = await db.Orders.FindAsync(id);
    if (order is null)
    {
        logger.LogWarning("Order {OrderId} not found", id);
        return Results.NotFound();
    }
    return Results.Ok(order.ToResponseDto());
});

app.MapPost("/api/orders", async (OrderRequestDto orderRequestDto, AppDbContext db) =>
{
    Order order = orderRequestDto.ToOrder();
    order.CreatedAt = DateTime.UtcNow;
    try
    {

        db.Orders.Add(order);
        await db.SaveChangesAsync();
        logger.LogInformation("Order {OrderId} created", order.Id);
        return Results.Created($"/api/orders/{order.Id}", order.ToResponseDto());
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to create order");
        return Results.Problem(ex.Message, statusCode: 500);
    }
});

// --- Enum metadata endpoints ---

app.MapGet("/api/enums/order-statuses", () =>
    Enum.GetValues<OrderStatus>()
        .Select(s => new EnumOrderStatusResponseDto
        {
            StatusId = s, 
            Value = s.ToString(), 
            Description = s.EnumDescription()
        }));

app.MapGet("/api/enums/priorities", () =>
    Enum.GetValues<Priority>()
        .Select(p => new EnumPriorityStatusResponseDto
        {
            PriorityId = p,
            ToStringValue = p.ToString(), 
            EnumDescription = p.EnumDescription(),
            Description = p
        }));

app.Run();
