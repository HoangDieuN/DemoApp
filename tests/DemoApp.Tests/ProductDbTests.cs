using DemoApp.Api.Data;
using DemoApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoApp.Tests;

public class ProductDbTests
{
    private static AppDbContext NewDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    [Fact]
    public async Task Create_Then_Read()
    {
        using var db = NewDb();
        db.Products.Add(new Product { Name = "Laptop", Price = 10, Quantity = 2 });
        await db.SaveChangesAsync();
        Assert.Equal("Laptop", (await db.Products.SingleAsync()).Name);
    }

    [Fact]
    public async Task Delete_Removes_Row()
    {
        using var db = NewDb();
        var p = new Product { Name = "A", Price = 1, Quantity = 1 };
        db.Products.Add(p);
        await db.SaveChangesAsync();
        db.Products.Remove(p);
        await db.SaveChangesAsync();
        Assert.Empty(db.Products);
    }
}