namespace HexagonalShop.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Photo { get; set; } = string.Empty;

    public Product() { }

    public Product(int id, string name, decimal price, string photo)
    {
        Id = id;
        Name = name;
        Price = price;
        Photo = photo;
    }
}
