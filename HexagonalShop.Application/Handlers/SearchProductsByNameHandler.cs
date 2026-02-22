using HexagonalShop.Application.Queries;
using HexagonalShop.Domain.Entities;
using HexagonalShop.Domain.Interfaces;
using MediatR;

namespace HexagonalShop.Application.Handlers;

public class SearchProductsByNameHandler : IRequestHandler<SearchProductsByNameQuery, IEnumerable<Product>>
{
    private readonly IProductRepository _repository;

    public SearchProductsByNameHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Product>> Handle(SearchProductsByNameQuery request, CancellationToken cancellationToken)
    {
        return await _repository.SearchByNameAsync(request.Name);
    }
}
