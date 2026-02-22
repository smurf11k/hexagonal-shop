using HexagonalShop.Domain.Entities;
using MediatR;

namespace HexagonalShop.Application.Queries;

public record SearchProductsByNameQuery(string Name) : IRequest<IEnumerable<Product>>;
