using DemoApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoApp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}