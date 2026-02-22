using HexagonalShop.Domain.Entities;
using HexagonalShop.Domain.Interfaces;

namespace HexagonalShop.Infrastructure.Repositories;

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();

    public Task<IEnumerable<Product>> GetAllAsync()
        => Task.FromResult<IEnumerable<Product>>(_products.ToList());

    public Task<Product?> GetByIdAsync(int id)
        => Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    public Task<IEnumerable<Product>> SearchByNameAsync(string name)
        => Task.FromResult<IEnumerable<Product>>(
            _products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList());

    public Task AddAsync(Product product)
    {
        _products.Add(product);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is not null) _products.Remove(product);
        return Task.CompletedTask;
    }
}
