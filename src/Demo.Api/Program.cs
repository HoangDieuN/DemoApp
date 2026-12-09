using DemoApp.Api.Data;
using DemoApp.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Tự tạo bảng khi khởi động (thử lại vài lần để chờ DB sẵn sàng)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    for (var i = 0; i < 10; i++)
    {
        try { db.Database.EnsureCreated(); break; }
        catch when (i < 9) { Thread.Sleep(2000); }
    }
}

if (app.Environment.IsDevelopment()) app.MapOpenApi();

var api = app.MapGroup("/api/products");

api.MapGet("/", async (AppDbContext db) =>
    await db.Products.OrderBy(p => p.Id).ToListAsync());

api.MapGet("/{id:int}", async (int id, AppDbContext db) =>
    await db.Products.FindAsync(id) is { } p ? Results.Ok(p) : Results.NotFound());

api.MapPost("/", async (ProductInput input, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.Name)) return Results.BadRequest("Name is required");
    var p = new Product { Name = input.Name.Trim(), Price = input.Price, Quantity = input.Quantity };
    db.Products.Add(p);
    await db.SaveChangesAsync();
    return Results.Created($"/api/products/{p.Id}", p);
});

api.MapPut("/{id:int}", async (int id, ProductInput input, AppDbContext db) =>
{
    var p = await db.Products.FindAsync(id);
    if (p is null) return Results.NotFound();
    if (string.IsNullOrWhiteSpace(input.Name)) return Results.BadRequest("Name is required");
    p.Name = input.Name.Trim();
    p.Price = input.Price;
    p.Quantity = input.Quantity;
    await db.SaveChangesAsync();
    return Results.Ok(p);
});

api.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
{
    var p = await db.Products.FindAsync(id);
    if (p is null) return Results.NotFound();
    db.Products.Remove(p);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();