namespace DemoApp.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public record ProductInput(string Name, decimal Price, int Quantity);