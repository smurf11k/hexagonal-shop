using System.Text.Json;
using HexagonalShop.Domain.Entities;
using HexagonalShop.Domain.Interfaces;

namespace HexagonalShop.Infrastructure.Proxy;

public class FakeStoreProductProxy : IProductProxy
{
    private readonly HttpClient _httpClient;
    private const string ApiUrl = "https://fakestoreapi.com/products";

    public FakeStoreProductProxy(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Product>> FetchProductsFromExternalApiAsync()
    {
        try
        {
            var response = await _httpClient.GetStringAsync(ApiUrl);
            var items = JsonSerializer.Deserialize<List<FakeStoreItem>>(response,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (items is null) return Enumerable.Empty<Product>();

            return items.Select((item, index) => new Product
            {
                Id = item.Id,
                Name = item.Title ?? "Unknown",
                Price = (decimal)(item.Price ?? 0),
                Photo = item.Image ?? string.Empty
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Proxy Error] Failed to fetch products: {ex.Message}");
            return Enumerable.Empty<Product>();
        }
    }

    private class FakeStoreItem
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public double? Price { get; set; }
        public string? Image { get; set; }
    }
}
