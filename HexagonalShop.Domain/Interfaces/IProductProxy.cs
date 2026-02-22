using HexagonalShop.Domain.Entities;

namespace HexagonalShop.Domain.Interfaces;

public interface IProductProxy
{
    Task<IEnumerable<Product>> FetchProductsFromExternalApiAsync();
}
